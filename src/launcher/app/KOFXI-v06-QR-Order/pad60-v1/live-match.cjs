const assert=require('node:assert/strict');
const crypto=require('node:crypto');
const {digest}=require('./frame-state.cjs');
const runMatch=require('./live-rollback.cjs');
const {liveKeyboardCommands,liveWinmmCommands,usesKeyboard}=require('./local_pad.cjs');

function padMask({pov,buttons}){
  const directions=[1,9,8,10,2,6,4,5];
  const dir=pov===65535?0:directions[Math.round(pov/4500)%8];
  assert.ok(Number.isInteger(dir)&&Number.isInteger(buttons));
  return dir|((buttons&3)<<8)|((buttons&4)<<9)|((buttons&8)<<7)|((buttons&16)<<9)|((buttons&32)<<7);
}
module.exports.padMask=padMask;
module.exports.play=async function({game,side,local,link,graph,zero,initial,fields,step,command,pid,clock,hud,intro,mark,onFirst}){
  assert(process.env.KOFXI_LOCAL_INPUT && usesKeyboard(side) && process.env.KOFXI_MANUAL_MENU==='1','Expected launcher profile');
  let primary;
  const liveAuto=process.env.KOFXI_LIVE_AUTO==='1',qrMenu=process.env.KOFXI_QR==='1';
  assert(liveAuto&&qrMenu);
  const sync=link.control?.sync;
  const keyboard=true,source=liveKeyboardCommands(pid,Number.MAX_SAFE_INTEGER,undefined,side,true);
  const hashes=crypto.createHash('sha256');
  let start=performance.now();
  let index=0;
  const checkpoints=new Map();
  let previous=initial, pendingSave=null;
  function remember(frame,row){
    checkpoints.set(frame,fields(row));
    if(process.env.KOFXI_TEST_REPLAY_CHECKPOINTS){
      if(checkpoints.size>4)checkpoints.delete(checkpoints.keys().next().value);
    }else checkpoints.delete(frame-4);
  }
  let replay=false, boundary, restoreMs, keptEE;
  let timing;
  async function clockSample(){
    let best;
    for(let i=0;i<8;i++){
      const t=performance.now(), us=await clock(), end=performance.now();
      if(!best || end-t<best.rtt)best={rtt:end-t,offset:us/1000-(end+t)/2};
    }
    return best;
  }
  graph.clockStart=await clockSample();
  let normalDone, gateDone;
function consumptionAudit(graph,game,zero,initial){
  const issued=new WeakMap();
  const {screenMask}=require('./directions.cjs');
  const hooked=true;
  const port=()=>({current:0,exact:0,mirrored:0,unchanged:0,changedWhileIdle:0,
    idleBeforeFirst:0,idleAfterLast:0,interiorIdle:0,maxIdle:0,first:0,last:0,logicalCurrent:0});
  const a=graph.inputConsumption={version:2,hooked,checked:0,confirmedNormal:0,confirmedReplay:0,
    normalSteps:0,replaySteps:0,bothIdle:0,oneIdle:0,ports:[port(),port()],complete:false};
  let prior=initial;
  function fail(reason,frame,player=0){
    a.failure={reason,frame,player};
    throw Object.assign(new Error('Input consumption '+reason+' at '+frame+' port '+player),{game,frame});
  }
  const valid=m=>Number.isInteger(m)&&m>=0&&(m&0x3f0f)===m;
  function step(frame,masks,row,previous,replay){
    if(!Number.isSafeInteger(frame)||frame<=0||previous[0]!==zero+frame-1||
       row[0]!==zero+frame||row[1]!==1||issued.has(row))fail('step order',frame);
    if(!replay&&frame!==a.normalSteps+1)fail('normal order',frame);
    if(replay&&frame>a.normalSteps)fail('replay ahead',frame);
    if(!Array.isArray(masks)||masks.length!==2||!valid(masks[0])||!valid(masks[1]))fail('issued masks',frame);
    if(!row.logicalProof||row.logicalProof.length!==6)fail('missing logical sample',frame);
    issued.set(row,{frame,replay,p1:masks[0],p2:masks[1]});
    if(replay)a.replaySteps++;else a.normalSteps++;
  }
  function confirm(frame,row,accepted){
    if(frame!==a.checked+1)fail('confirmation order',frame);
    const r=issued.get(row);
    if(!r||r.frame!==frame||row[0]!==zero+frame||row[1]!==1)fail('missing execution',frame);
    if(!Array.isArray(accepted)||accepted.length!==2||accepted[0]!==r.p1||accepted[1]!==r.p2)
      fail('accepted masks',frame);
    const q=row.logicalProof;
    let idle=0;
    for(let i=0;i<2;i++){
      const p=a.ports[i],expected=accepted[i],seq=row[3+i],got=row[5+i]&65535;
      const old=prior[3+i],last=prior[5+i]&65535;
      if(!Number.isInteger(seq)||!Number.isInteger(row[5+i])||!Number.isInteger(q[i])||
         !Number.isInteger(q[i+2])||seq<old||seq>row[0]||q[i+2]>row[0])fail('sequence',frame,i+1);
      // +96/+100 store native flags at the very invocation that wrote +28/+32.
      const flags=q[4+i];
      if(!Number.isInteger(flags)||flags<0||flags>65535)fail('direction flags',frame,i+1);
      const logical=hooked?screenMask(expected,flags):expected;
      if(q[i+2]===row[0]){
        if(q[i]!==logical)fail('logical mask',frame,i+1);
        p.logicalCurrent++;
      }
      if(seq===old){
        if(got!==last)fail('stale mask changed',frame,i+1);
        idle++;p.unchanged++;
        if(expected!==(i?a.lastP2:a.lastP1))p.changedWhileIdle++;
        if(!p.first)p.idleBeforeFirst++;
        else p.idleAfterLast++;
        p.maxIdle=Math.max(p.maxIdle,p.first?p.idleAfterLast:p.idleBeforeFirst);
        continue;
      }
      if(seq!==row[0])fail('late consumption',frame,i+1);
      if(q[i+2]!==seq)fail('missing logical publication',frame,i+1);
      if(got!==q[i])fail('consumed mask',frame,i+1);
      if(logical===expected)p.exact++;else {p.firstMirrored??=frame;p.mirrored++;}
      p.current++;p.first ||= frame;p.last=frame;
      p.interiorIdle+=p.idleAfterLast;p.idleAfterLast=0;
    }
    if(idle===2)a.bothIdle++;
    if(idle===1)a.oneIdle++;
    if(r.replay)a.confirmedReplay++;else a.confirmedNormal++;
    a.checked++;prior=row;issued.delete(row);
    a.lastP1=accepted[0];a.lastP2=accepted[1];
  }
  // Input values never belong in the report, even on failure.
  Object.defineProperties(a,{lastP1:{writable:true,value:0},lastP2:{writable:true,value:0}});
  function finish(frames,finalRow){
    if(!frames||frames!==a.checked||prior!==finalRow||a.confirmedNormal+a.confirmedReplay!==frames||
       a.normalSteps<frames||a.replaySteps!==graph.replaySteps||graph.confirmations.length!==frames)
      fail('incomplete confirmations',a.checked+1);
    for(const [i,p] of a.ports.entries()){
      if(p.current+p.unchanged!==frames||p.exact+p.mirrored!==p.current||
         p.unchanged!==p.idleBeforeFirst+p.interiorIdle+p.idleAfterLast)fail('accounting',frames,i+1);
      if(!p.current)fail('no consumption observed',frames,i+1);
    }
    a.speculativeTail=a.normalSteps-frames;
    a.complete=true;
  }
  return {step,confirm,finish};
}
  const inputAudit=consumptionAudit(graph,game,zero,initial);
  const produced=new WeakMap();
  graph.confirmations=[];
  graph.outputChecks=0;
  // Includes any checkpoint prefix executed before the first corrected input.
  graph.replaySteps=0;
  async function readMask(){
    const sample=await source.next();
    assert(!sample.done,'Input reader ended');

    const mask=sample.value.masks[local];
    return keyboard && !process.env.KOFXI_LOCAL_INPUT?(mask&0xf0f)|((mask&16)<<9)|((mask&64)<<6):mask;
  }
  try{
    const adaptive=process.env.KOFXI_AUTO_NETWORK==='1';assert(adaptive&&sync&&process.env.KOFXI_DIRECT_PORT);
    let buffered,pacer;
    if(adaptive){
      // Between clock sampling and the first core request only the overlay
      // uses PINE. RTT probes and input warm-up use independent transports.
      intro?.startPreparation();
      const network=require('./network-profile.cjs');
      const fixed=false;
      graph.network=await network.measureRtt(link,'auto',game);
      if(process.env.KOFXI_LAUNCHER_UI) {
        const {delay,window,clockRttMs}=graph.network;
        console.log('KOFXI_UI '+JSON.stringify({type:'network',delay,window,rttMs:graph.network.rttMs??clockRttMs??null,fixed}));
      }
      graph.inputWaits=[];
      hud?.begin(graph.network,graph.initial.timer,process.env.KOFXI_DIRECT_PORT && !fixed ? link.hudPing : null);
      if(source){
        const begin=performance.now();
        const warmup=await source.next();
        assert(!warmup.done && warmup.value.seq===1,'Missing input reader warm-up sample');
        graph.inputStartup={begin,readerReady:performance.now()};
      }
      if(liveAuto)graph.sync=sync.start(game);
      await link.agree('start-input-stream',game);
      link.continuity.beginRound(game);
      if(graph.inputStartup)graph.inputStartup.startAgreed=performance.now();
      if(process.env.KOFXI_TEST_CORE_PACE==='1'){
        const {delay,window,rttMs}=graph.network;
        assert((delay===1 || (liveAuto && delay===2))&&window===4&&Number.isFinite(rttMs));
        const cap=process.env.KOFXI_PACING==='on'?0.5:0;
        pacer=require('./pace.cjs').makePacer({rttMs,cap});
        graph.pacing={cap,commands:[]};
      }
      buffered=await network.bufferedInputs(graph.network.delay,readMask,link,local,pacer,liveAuto);
      if(intro)await intro.finish();
      start=performance.now();
    }
    mark?.(game,'battle');const play=runMatch; const raw=await play({local,initialRemote:initial[5+1-local]&65535,readMask:buffered?.readMask || readMask,
      // Validated with the host's live 1F/4F input stream only.
      skipKnownCheckpoint:local===0 && liveAuto &&
graph.network?.delay===1 && graph.network.window===4,
      onKnownStep:()=>{graph.skippedKnownSaves=(graph.skippedKnownSaves??0)+1;},
      depth:graph.network?.window,finishInputs:buffered?.finishInputs,onWait:event=>graph.inputWaits?.push(event),
      exchange:buffered?.exchange || (async(frame,mask)=>{
        const t=performance.now(),packet=await link.inputs(frame,mask,0,t,t);
        return packet;
      }),
      core:{
        async save(frame){
          assert.equal(pendingSave,null);
          if(!replay && process.env.KOFXI_TEST_EE_BOUNDARY){
            assert.equal(previous[0],zero+frame);
            pendingSave=frame;
            return;
          }
          const begin=performance.now();const r=await command(9,99,'save');
          if(game===1 && frame>=39 && frame<85)(graph.openingSaves??=[]).push({frame:frame+1,replay,begin,end:performance.now(),coreMs:r.coreMs});
          if(replay){timing.saveMs+=performance.now()-begin;timing.saves++;}assert.equal(r.row[0],zero+frame);
          remember(frame,r.row);},
        async restore(frame,age){assert.equal(pendingSave,null);const request=performance.now();const r=await command(10,98,'restore',age);assert.equal(r.row[0],zero+frame);
          assert.deepEqual(fields(r.row),checkpoints.get(frame));boundary=r.boundary;restoreMs=r.coreMs;keptEE=r.keptEE;assert.equal(boundary.length,2);replay=true;
          previous=r.row;
          if(process.env.KOFXI_TEST_REPLAY_CHECKPOINTS)for(const n of checkpoints.keys())if(n>frame)checkpoints.delete(n);
          timing={begin:await clock(),saveMs:0,stepMs:0,saves:0,request,normalDone,gateDone,epoch:null};},
        async resume(){timing.end=await clock();const r=await command(9,98,'resume');timing.epoch=Number(r.epoch)/10000;assert.deepEqual(r.boundary,boundary);graph.outputChecks++;replay=false;},
        async step(frame,masks){if(link.continuity.pending())await link.continuity.pending();link.control.check();const begin=performance.now();
          const checkpoint=pendingSave===null?undefined:{previous,measure:game===1 && frame>=40 && frame<=85};
          if(checkpoint)assert.equal(frame,pendingSave+1);
          let paceUnits;
          if(pacer){
            paceUnits=replay?0:Math.round(pacer.delay(begin)*200);
            if(!replay)graph.pacing.commands.push(paceUnits/200);
          }
          const r=await step(zero+frame,masks,false,checkpoint,paceUnits);
          const ready=performance.now();produced.set(r,{ready,replay});
          if(checkpoint){

            remember(pendingSave,previous);
            pendingSave=null;
            if(checkpoint.measure)(graph.openingSaves??=[]).push(Object.assign(checkpoint.measurement,{frame,replay}));
          }
          inputAudit.step(frame,masks,r,previous,replay);
          previous=r;
          if(replay){
            graph.replaySteps++;
            timing.stepMs+=ready-begin;
          }else {normalDone=ready;gateDone=performance.now();}
          return r;}
      },
      isEnd:row=>(row[7]&65535)===0x308 || (qrMenu && (row[7]&65535)===0x301),
      onRepair:(frame,depth)=>{
        graph.corrections.push({frame,depth,restoreMs,keptEE,submit:boundary[0],...timing});
        hud?.repair(depth);
      },
      confirm(frame,row,acceptedMasks){
        link.control?.check();
        const committed=performance.now();
        const state=fields(row);
        inputAudit.confirm(frame,row,acceptedMasks);
        hud?.confirmTimer(state.timer);
        graph.confirmations.push({frame,updates:state.updates,committed,...produced.get(row)});
        assert.equal(state.frame,frame);

        const hash=digest(state);
        hashes.update(hash);
        link.continuity.commit(frame,hash,acceptedMasks);sync?.confirm(frame,hash,state);
        if(state.vsMode==='single'){
          // An intermediate round KO is not the match result.
          if([0,3].some(i=>state.hp[i]<0))graph.ko??=frame;
          else if(state.scene===0x303 && state.timer>0)delete graph.ko;
        }else if(!graph.ko && [0,3].some(i=>state.hp.slice(i,i+3).every(h=>h<0)))graph.ko=frame;
        graph.frames=frame;
      }
    });
    mark?.(game,'final-confirm');graph.metrics={elapsedMs:performance.now()-start};
    inputAudit.finish(graph.frames,raw);
    graph.clockEnd=await clockSample();
    graph.digest=hashes.digest('hex');
    const inputProof=link.continuity.endRound(game,graph.frames);sync?.flush();
    if(hud)await hud.hide();
    await link.agree('live-confirmed-'+game,[graph.frames,graph.digest]);
    sync.finish(graph.frames);
    mark?.(game,'udp-receipt');graph.sync.udp=await link.settleInputs(game,graph,inputProof);

    graph.result=fields(raw);
    graph.score=graph.result.score;

    graph.winner=require('./vs-game.cjs').winner(graph.result,graph.initial.score);
    return raw;
  }catch(e){primary=e;onFirst?.(e);throw e;}finally{await require('./failure.cjs').finish(primary,[['rtt',()=>hud?.stopRtt?.()],['input',()=>source.return()]]);}
};




