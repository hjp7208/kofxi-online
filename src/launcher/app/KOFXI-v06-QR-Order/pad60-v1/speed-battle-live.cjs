const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const {execFileSync} = require('node:child_process');
const {gzipSync, gunzipSync} = require('node:zlib');

const targetHz = 59.94;
const periodMs = 1000 / targetHz;
async function waitUntil(deadline) {
  const remaining = deadline - performance.now();
  if (remaining > 2) await new Promise(resolve => setTimeout(resolve, remaining - 1.5));
  while (performance.now() < deadline) await new Promise(resolve => setImmediate(resolve));
}

module.exports = async function play({sendPacket, read, write, sleep, waitFor, box, report, installDirections, signal}) {
  const qr=process.env.KOFXI_QR==='1'?require('./qr-edition.cjs'):null;
  const vs=require('./vs-game.cjs');
  let vsMode;
  const base = box + 384, teams = [0x9bdb50,0x9bdd98];
  const addresses = [base+8,base+12,base+76,base+52,base+56,base+60,base+64,0x9bdab0,0x9bda60,
    ...teams.map(t=>t+20),...teams,...teams.flatMap(t=>[0,1,2].map(i=>t+0x150+32*i)),
    ...teams.flatMap(t=>[0,1,2].map(i=>t+0x154+32*i)),0x9b4130];
  let rngOwner;
  let sample = Buffer.alloc(5*addresses.length);
  addresses.forEach((a,i)=>{sample[i*5]=2;sample.writeUInt32LE(a,i*5+1)});
  async function values() {
    const b=await sendPacket(sample);
    return addresses.map((_,i)=>b.readUInt32LE(4*i));
  }
  function counters(buf,offset){
    return [0,8,16,24].map(n=>Number(buf.readBigUInt64LE(offset+n))/1000);
  }
  // Same parked read, no additional request or checkpoint columns.
  const logicalSample=Buffer.alloc(30);
  [28,32,36,40,96,100].forEach((off,i)=>{
    logicalSample[5*i]=2;logicalSample.writeUInt32LE(base+off,5*i+1);
  });
  let firstProfile;
  let savedCount=0;
  const sampledSaves=new Map();
  const hud=process.env.KOFXI_MATCH_HUD==='1'?require('./match-hud.cjs')(sendPacket):null;
  async function step(seq,masks,profile=false,checkpoint,paceUnits) {
    const start=performance.now();
    const p=Buffer.alloc(27);
    [[20,masks[0]],[24,masks[1]],[4,seq]].forEach(([off,v],i)=>{
      p[9*i]=6;p.writeUInt32LE(base+off,9*i+1);p.writeUInt32LE(v,9*i+5);
    });
    let request=profile?Buffer.concat([Buffer.from([0xf0]),p]):p;
    if(checkpoint){
      request=Buffer.concat([Buffer.from([0xf2,2]),sample,request]);
    }
    if(paceUnits!==undefined){
      // Append after the checkpoint sample, before publishing masks and sequence.
      assert(Number.isInteger(paceUnits)&&paceUnits>=0&&paceUnits<=200);
      request=Buffer.concat([request.subarray(0,-p.length),Buffer.from([0xf4,paceUnits]),p]);
    }
    if(hud)request=hud.attach(request);
    let initial=await sendPacket(request);
    const ack=performance.now();
    if(checkpoint){
      savedCount++;
      if(checkpoint.measure){
        checkpoint.measurement={begin:start,end:ack};
        sampledSaves.set(savedCount,checkpoint.measurement);
      }
      // The core sampled this snapshot before either mask or the next sequence was written.
      assert.deepEqual(addresses.map((_,i)=>initial.readUInt32LE(4*i)),checkpoint.previous);
      initial=initial.subarray(addresses.length*4);
    }
    // The PINE thread can wait up to 20 ms for this exact sequence before
    // sampling. Keep the same sequence and completion checks on every reply.
    let packet=profile?Buffer.concat([sample,Buffer.from([0xf0])]):sample;
    if(process.env.KOFXI_GATE_WAIT==='1' && !profile){
      const gate=Buffer.alloc(5);
      gate[0]=0xf5;
      gate.writeUInt32LE(seq,1);
      packet=Buffer.concat([gate,packet]);
    }
    const auditLogical=!profile && process.env.KOFXI_MANUAL_MENU==='1';
    if(auditLogical)packet=Buffer.concat([packet,logicalSample]);
    const deadline=performance.now()+5000;
    do {
      const payload=await sendPacket(packet);
      const row=addresses.map((_,i)=>payload.readUInt32LE(i*4));
      if(row[0]===seq && row[1]===1){
        if(auditLogical){
          const at=addresses.length*4;
          assert.equal(payload.length,at+24,'Logical sample size');
          Object.defineProperty(row,'logicalProof',{value:[0,4,8,12,16,20].map(n=>payload.readUInt32LE(at+n))});
        }
        if(profile){
          const end=performance.now();
          const base=counters(initial,0);
          const [ee,iop,vu0,vu1]=counters(payload,addresses.length*4).map((n,i)=>n-base[i]);
          firstProfile={ackMs:ack-start,readyMs:end-ack,ee,iop,vu0,vu1};
        }
        return row;
      }
      await new Promise(resolve=>setImmediate(resolve));
    } while(performance.now()<deadline);
    const vmStatus=(await sendPacket(Buffer.from([15]))).readUInt32LE();
    report.frameTimeout={...report.location,seq,vmStatus};
    if(vmStatus===1)throw Error('PCSX2 일시정지가 5초 프레임 대기 한도를 넘겼습니다. 요청 번호 '+seq);
    throw Error('Gate timeout at '+seq+' (VM status '+vmStatus+')');
  }
  const log=report.instance.emulatorLog, offset=fs.statSync(log).size;
  const identity=qr?qr.localIdentity(fs.readFileSync(path.join(report.instance.home,'probe.elf'))):null;
  async function verifyEdition(){
    const words=[];
    for(const address of [0x3a4ad4,0x3a5174])words.push(await read(address));
    assert.deepEqual(words,qr ? identity.editionWords : [0x0c0558e4,0x0c04e588],'Unexpected REMATCH code');
    return words;
  }
  const verifyQr=()=>qr.checkLayout(fs.readFileSync(path.join(report.instance.home,'probe.elf')),sendPacket);
  const mark=(game,phase)=>require('./failure.cjs').mark(report,game,phase);
  mark(1,'boot');
  report.bootEdition=await verifyEdition();
  if(qr)report.bootWords=await verifyQr();
  const opening=process.env.KOFXI_MEMBER_START==='1';
  const manual=process.env.KOFXI_MANUAL_MENU==='1';
  const side=process.env.KOFXI_PINE_SIDE, local=side==='A'?0:1;
  const baseline=process.env.KOFXI_BASELINE==='1';
  const solo=Boolean(process.env.KOFXI_TEST_SOLO);
  const connect=()=>require('./pair-live.cjs')(report,28235,{signal});
  let link,intro,primary;
  try {
  const games=report.games=[];
  if(!opening || !qr || !manual || solo || baseline)throw Error('VS_MODE_UNSUPPORTED');
  if(opening){
    const cold=await require('./cold-entry.cjs').park({card:true,read,write,sendPacket,waitFor,box,report});
    mark(1,'pair');link=await connect();
    link.beginIndependentMenu();
    // Both VMs must be ready before either starts the native selection intro.
    mark(1,'rules');await require('./battle-rules.cjs').negotiate(link,side,report);
    vsMode=require('./vs-room-v1.cjs').mode(report.battle?.vsMode);
    if(!Array.isArray(report.battle.modeChecks)||report.battle.modeChecks.length)throw Error('VS_ROOM_INVALID');
    assert(Object.hasOwn(vs.ids,vsMode),'VS_MODE_UNSUPPORTED');
    mark(1,'entry');await cold.enter(link,side);
    await link.agree('qr-member-entry-v2',0x301);
    const phase=async()=> (await read(0x9bdab0)&65535)===0x301 ? await read(0x415958) : null;
    await waitFor(async()=>await phase()===report.cold.entry.phase,'QR member entry',30000);
    const started=performance.now();
    const roster=require('./qr-roster.cjs');
    await require('../empty-card.cjs').prepareRoster(report,read,sendPacket);
    await roster.restrict(read,sendPacket,vsMode);
    await require('./battle-rules.cjs').apply(sendPacket,report);
    await require('./vs-active.cjs').apply(sendPacket,report);
    // Keep the entry parked until both hosts have applied the approved settings.
    const startupBytes=fs.readFileSync(log),startupLog=startupBytes.toString('utf8');
    const policy=startupLog.split(/\r?\n/).filter(line=>line.includes('QR FastTimer ')).at(-1);
    if(policy)report.cold.timerPolicy=/QR FastTimer (running=1 |already active)/.test(policy);
    mark(1,'entry-pace');await proveEntry(report.cold,sendPacket,startupBytes,offset);
    await cold.release(link);
    const polls=await read(box+52);
    await waitFor(async()=>((await read(box+52)-polls)>>>0)>=3,'QR first entry polls',3000,4);
    // The entry may already be animating (0x30) by the third poll.
    const revealPhase=await phase();
    assert(revealPhase!==null && revealPhase!==0x11,'QR intro skipped');
    await sendPacket(Buffer.from([0xf7,2]));
    const revealMs=performance.now()-started;
    // Let the game animate the entry. Accept menu inputs only when both cursors are ready.
    await waitFor(async()=>await phase()===0x11,'QR member select',30000);
    report.memberEntry={scene:0x301,entry:report.cold.entry.phase,ready:0x11,revealPhase,revealMs,elapsedMs:performance.now()-started};
  }else await waitFor(async()=>await read(base+12)===1 && await read(base+76)===1,'first neutral update',30000);
  report.restoredEdition=await verifyEdition();
  if(qr){
    assert(!fs.readFileSync(log).subarray(offset).includes('Failed to read ELF being loaded'));
    assert.equal(await read(0x1a1910),identity.main);
    report.restoredWords=await verifyQr();
    report.restoredAux=[await read(0x3ab0f0),await read(0x3ab0fc)];
  }
  await installDirections();
  if(opening){
    report.rosterMask=await require('./qr-roster.cjs').restrict(read,sendPacket,vsMode);
    await require('./battle-rules.cjs').check(sendPacket,link,report,'member');
    await vs.check(read,link,report.battle,'member');
    await require('./vs-active.cjs').check(sendPacket,link,report,'member');
    await link.agree('qr-cold-member-ready-v1',[report.memberEntry.scene,report.memberEntry.ready,report.rosterMask]);
    report.cold.readyMs=performance.now()-report.cold.startedAt;
    delete report.cold.startedAt;
    report.cold.fromMatchMs=Date.now()-Number(process.env.KOFXI_MATCHED_AT);
    report.cold.rosterMask=report.rosterMask;report.cold.stage='member';
    if(process.env.KOFXI_SYNC_LABEL==='1')intro=require('./match-hud.cjs').introLabel();
    const clock=async()=>Number((await sendPacket(Buffer.from([0xf3]))).readBigUInt64LE())/1000;
    await require('./free-menu.cjs')({report,box,sendPacket,clock,handoff:true,link,manual,side,intro,opening});
    assert(report.openingMenu.firstNeutralUpdate);
  }
  let raw = await values();
  let seq = raw[0];
  for (let i = 0; i < 900 && raw[2] === 0; i++) raw = await step(++seq, [0, 0]);
  assert.equal(raw[2], 1);
  assert.equal(raw[7] & 65535, 0x303);
  if(!opening)assert.equal(raw[13 + (raw[11] >>> 24)] & 255, 47);
  rngOwner = await read(0x35bde8);
  assert.ok(rngOwner >= 0x100000 && rngOwner < 0x1fff000 && rngOwner % 4 === 0);
  const rngIndex=addresses.length;
  addresses.push(0x35bde8, rngOwner + 0xa8, rngOwner + 0xac);
  if(vsMode!=='arcade'){
    assert.equal(addresses.length,29);
    addresses.push(vs.modeAddress,...vs.teams.map(t=>t+4));
  }
  sample = Buffer.alloc(5 * addresses.length);
  addresses.forEach((address, i) => { sample[i*5] = 2; sample.writeUInt32LE(address, i*5+1); });

  const av = Boolean(process.env.KOFXI_TRACE_AV);
  const sharedLog = process.env.KOFXI_TEST_REUSE_LOG === '1' ? fs.openSync(log, 'r') : null;
  try {
  async function command(op, slot, marker, age=0) {
    const measured = slot === 98 && marker === 'restore';
    const begin = performance.now();
    const shared = sharedLog !== null && measured;
    const fd = shared ? sharedLog : fs.openSync(log, 'r');
    const opened = performance.now();
    let offset = fs.fstatSync(fd).size;
    let tail = '';
    const pattern = new RegExp('KOFXI '+marker+' ([01]) ([0-9]+[.][0-9]+)\\r?\\n');
    try {
      const preferUser = Boolean(process.env.KOFXI_TEST_EE_BOUNDARY) &&
        (marker==='save' || (slot===98 && marker==='restore'));
      const synchronous = preferUser || (slot===98 && Boolean(process.env.KOFXI_TEST_BOUNDARY_ACK));
      const sent = performance.now();
      assert(synchronous,"Cold QR requires memory checkpoints");
      const reply = await sendPacket(Buffer.concat([Buffer.from([preferUser?0xf2:0xf1, age ? 2+age : marker==='save'?2:Number(marker==='resume')]),sample]));
      const received = performance.now();
      const deadline = performance.now() + 15000;
      const bytes = Buffer.alloc(4096);
      while (!pattern.test(tail)) {
        const n = fs.readSync(fd, bytes, 0, bytes.length, offset);
        offset += n;
        tail += bytes.toString('utf8', 0, n);
        if (performance.now() > deadline) throw Error('Timeout: '+marker+' '+tail.slice(-500));
        if (!n) await new Promise(resolve => setImmediate(resolve));
      }
      const [,ok,elapsed] = tail.match(pattern);
      assert.equal(ok, '1', marker);
      if(marker==='save')savedCount++;
      const boundary = tail.match(/KOFXI boundary [01] (-?\d+) (-?\d+)/);
      const times=tail.match(/KOFXI boundary_times ([\d.]+) ([\d.]+) ([\d.]+) ([\d.]+) (-?\d+) (-?\d+)/);
      let boundaryMs;
      if(process.env.KOFXI_TEST_BOUNDARY_TIMING && (marker==='restore'||marker==='resume')){
        assert.ok(times && boundary,'Missing boundary trace');
        const [fenceLog,video,audio,log,videoBytes,audioBytes]=times.slice(1).map(Number);
        assert.ok(videoBytes>=0 && audioBytes>=0,'Trace writer failed');
        assert.deepEqual([videoBytes,audioBytes],boundary.slice(1).map(Number),'Writer byte counts differ');
        boundaryMs={fenceLog,video,audio,log};
      }
      const row = synchronous ? addresses.map((_,i)=>reply.readUInt32LE(4*i)) : await values();
      assert.equal(row[1], 1);
      let phases;
      if(marker==='restore') {
        const line=tail.match(/KOFXI phases ([0-9. ]+)/);
        assert.ok(line,'missing restore phase timings');
        const times=line[1].trim().split(/ +/).map(Number);
        const keys=['prep','copy','devices','post','tracking','caches','internals','gs','spu'];
        assert.equal(times.length,keys.length);
        phases=Object.fromEntries(keys.map((name,i)=>[name,times[i]]));
      }
      const limiterMs=marker==='resume'?Number(tail.match(/KOFXI limiter ([0-9.]+)/)[1]):undefined;
      const epoch=tail.match(/KOFXI output_epoch (\d+)/)?.[1];
      const keepEE=tail.match(/KOFXI keep_ee ([01])/);
      const waitParts = (measured || marker === 'resume') ? {
        open: opened-begin, prepare: sent-opened,
        ackOutsideCore: received-sent-Number(elapsed),
        dispatch: Number(tail.match(/KOFXI dispatch [01] ([0-9.]+)/)?.[1]),
        fence: Number(tail.match(/KOFXI fence [01] ([0-9.]+)/)?.[1]),
        readParse: performance.now()-received
      } : undefined;
      return {row, waitParts, keptEE:keepEE?Number(keepEE[1]):undefined, phases, limiterMs, epoch, coreMs:Number(elapsed), boundary:boundary?.slice(1).map(Number),boundaryMs};
    } finally { if (!shared) fs.closeSync(fd); }
  }
  if(process.env.KOFXI_TEST_PRIME_CHECKPOINTS){
    const starting=await values(), started=performance.now(), saves=[];
    // In the free-menu pair, prime the four rollback slots at the parked origin.
    // Advancing the intro here and reloading makes the rehearsal visible twice.
    const parked=Boolean(process.env.KOFXI_TEST_PAIR_FREE_MENU);
    assert(parked,'Cold QR requires a parked opening');
    for(let n=1;n<=4;n++)saves.push((await command(9,99,'save')).coreMs);
    assert.deepEqual(await values(),starting);
    await sendPacket(Buffer.from([0xf2,6]));
    for(const age of [0,3,4,5])await assert.rejects(sendPacket(Buffer.from([0xf2,age])),/PINE rejected/);
    report.checkpointPreparation={parked,ms:performance.now()-started,saves};
  }
  const isolation=report.isolation={};
  assert(link,'Missing paired session');
  const assertEqualState=async(kind,state)=>{
    const hash=require('node:crypto').createHash('sha256').update(JSON.stringify(state)).digest('hex');
    const peers=await link.menuState(kind,hash);
    if(peers[0]!==peers[1]){
      const detail=await link.menuState(kind,state);
      report.divergence={kind,peers:detail};
      throw Error('Confirmed state divergence '+kind);
    }
  };
    let previousScore=[0,0];
    if(manual)assert(!solo && !baseline && process.env.KOFXI_TEST_PAIR_FREE_MENU);
    const gameCount=Infinity;
    for(let game=1;game<=gameCount;game++){
      raw=await values();
      mark(game,'neutral');const zero=raw[0];
      const updates=raw[2];
      
      const fields=vs.decoder(vsMode,require('./frame-state.cjs').decodeState(zero,updates));
      let state=fields(raw), graph=report.games[game-1]={frames:0,corrections:[],initial:state};
      if(manual){
        graph.leaders=raw.slice(11,13).map(team=>(team>>>8)&255);
        graph.order=[];
        for(const team of teams){
          const slots=await read(team+0x28);
          graph.order.push(vsMode==='single'?[slots&255]:[slots&255,(slots>>>8)&255,(slots>>>16)&255]);
        }
      }
      if(opening && game===1){
        const selection={members:state.teams,leaders:graph.leaders,order:graph.order,stage:(await read(0x92f340))&255};
        vs.verifySelection(vsMode,selection);
        await link.agree('qr-opening-selection-v1',selection);
        Object.assign(report.openingMenu,selection);
        assert(report.openingMenu.firstNeutralUpdate && raw[2]===1,'Opening not parked');
        const sync=await require('./opening-sync.cjs').reconcile({link,side,state,read,sendPacket});
        if(sync){
          raw=await values();
          assert.deepEqual(fields(raw),{...state,rng:sync.target},'Opening readback differs');
          state=graph.initial=fields(raw);
          report.openingSync=sync;
        }
      }
      if(game>1 && !solo && process.env.KOFXI_TEST_PAIR_FREE_MENU){
        assert(report.freeMenu.firstNeutralUpdate && raw[1]===1,'Rematch not parked');
        if(manual){
          const {order,leaders}=graph;
          const members=state.teams;
          if(opening)vs.verifySelection(vsMode,{members,leaders,order});
          Object.assign(report.freeMenu,{order,leaders,members});
          await link.agree('manual-selection-'+game,{members,leaders,order});
          if(report.freeMenu.route!=='member'){
            assert.deepEqual(members,games[game-2].initial.teams,'Roster changed without MEMBER SELECT');
          }
          if(report.freeMenu.route==='rematch'){
            assert.deepEqual(leaders,games[game-2].leaders,'Leader changed without LEADER SELECT');
            assert.deepEqual(order,games[game-2].order,'REMATCH changed the previous order');
          }
        }
        if(report.freeMenu.barrier){
          const run=report.freeMenu;
          mark(game,'intro-neutral');await link.agree('intro-neutral-'+game,[run.previewTiming.updates,state]);
          run.barrier.intro=true;
        }
        const sync=report.rematchSync=await require('./rematch-sync.cjs').synchronize({
          origin:games[game-2].result.rng,state,link,side,read,sendPacket,
          previous:games[game-2].result,route:manual?report.freeMenu.route:undefined,game
        });
        if(manual)report.freeMenu.sync=sync;
        raw=await values();
        assert.deepEqual(fields(raw),{...state,rng:sync.target},'Rematch readback differs');
        state=graph.initial=fields(raw);
      }
      mark(game,'battle-check');await require('./battle-rules.cjs').check(sendPacket,link,report,'game-'+game);
      await vs.check(read,link,report.battle,'game-'+game);
      await require('./vs-active.cjs').check(sendPacket,link,report,'game-'+game);
      if(manual){
        const row=report.cold.loads?.at(-1);
        assert(row && row.status==='parked' && row.game===game && report.cold.loads.length===game,'Missing current map');
        assert.equal((await read(0x92f340))&255,row.end.stage,'Stage drift');
        assert.equal(await read(0x1dc0388),0,'Loader restarted');
        assert.equal(raw[1],1);
        assert.equal(state.scene,0x303);
        assert.deepEqual(state.masks,[0,0]);
        assert.deepEqual(state.rng,row.end.rng,'Preview RNG drift');
      }
      await assertEqualState(game+'-initial',state);
      if(manual)report.cold.loads.at(-1).status='verified';
      mark(game,'network');raw=await require('./live-match.cjs').play({pid:report.pid,game,side,local,link,graph,zero,initial:raw,fields,step,command,hud,intro,mark,onFirst:e=>require('./failure.cjs').first(report,e,side),
        runtime:report.instance.runtime,clock:async()=>Number((await sendPacket(Buffer.from([0xf3]))).readBigUInt64LE())});
      assert.deepEqual(graph.initial.score,previousScore,'Starting VS score changed');
      const delta=graph.score.map((v,i)=>v-previousScore[i]);
      if(graph.winner==='DRAW'){
        assert(qr && manual && require('./qr-rematch.cjs').drawTransition(graph.result,previousScore));
      }else{
        assert.ok(delta.join()==='1,0' || delta.join()==='0,1');
        assert.equal(graph.winner,delta[0]===1?'P1':'P2');
      }
      previousScore=graph.score;
      assert.ok(graph.winner,'Missing result');
      mark(game,'postgame');if(game<gameCount){
        // Seed all four slots before clearing so an empty-slot test cannot pass vacuously.
        for(let i=0;i<4;i++)await command(9,99,'save');
        await sendPacket(Buffer.from([0xf2,6]));
        for(const request of [0,3,4,5])await assert.rejects(sendPacket(Buffer.from([0xf2,request])),/PINE rejected/);
        isolation.rejectedAges=[0,1,2,3];
        {
          mark(game,'result-menu');if(!solo)link.beginIndependentMenu();
          const clock=async()=>Number((await sendPacket(Buffer.from([0xf3]))).readBigUInt64LE())/1000;
          if(manual && process.env.KOFXI_SYNC_LABEL==='1')intro=require('./match-hud.cjs').introLabel();
          const outcome=await require('./free-menu.cjs')({report,box,sendPacket,clock,handoff:true,link:solo?undefined:link,manual,side,intro});
          if(manual && outcome==='exit')break;
        }
        await write(16,0);
        const ptr=await read(0x35bde8);
        assert.ok(ptr>=0x100000 && ptr<0x1fff000 && ptr%4===0);
        addresses.splice(rngIndex+1,2,ptr+168,ptr+172);
        addresses.forEach((a,i)=>sample.writeUInt32LE(a,5*i+1));
        mark(game+1,'match-init');await link.beginMatch(game+1);
      }
    }
    report.comparisons=games.map(g=>({frames:g.frames,ko:g.ko,digest:g.digest,referenceMatch:g.referenceMatch,metrics:g.metrics,corrections:g.corrections.length,winner:g.winner,score:g.score}));
    mark(games.length,'completion');report.both=await link.menuState('completed-games',{games:report.comparisons});
    for(let game=0;game<games.length;game++){
      const [a,b]=report.both.map(p=>p.games[game]);
      assert.deepEqual([a.frames,a.ko,a.winner,a.score],[b.frames,b.ko,b.winner,b.score]);
    }
    await link.agree('finished',true);
    report.success=true;
  }catch(e){primary=e;require('./failure.cjs').first(report,e,side);throw e;}finally{
    await require('./failure.cjs').finish(primary,[['log',()=>{if(sharedLog!==null)fs.closeSync(sharedLog);}],['opening-saves',()=>{
    // Recover the original core-only timing for the opening diagnostics after play.
    // No log read sits between a checkpoint and its associated input.
    if(sampledSaves.size){
      const fd=fs.openSync(log,'r');
      try{
        let ordinal=0,pos=offset,partial='';
        const chunk=Buffer.alloc(16384);
        while(sampledSaves.size){
          const n=fs.readSync(fd,chunk,0,chunk.length,pos);
          if(!n)break;
          pos+=n;
          const lines=(partial+chunk.toString('utf8',0,n)).split('\n');
          partial=lines.pop();
          for(const line of lines){
            const save=line.match(/KOFXI save 1 ([\d.]+)\s*$/);
            if(!save)continue;
            const measurement=sampledSaves.get(++ordinal);
            if(measurement){
              measurement.coreMs=Number(save[1]);
              sampledSaves.delete(ordinal);
            }
          }
        }
      }finally{fs.closeSync(fd);}
    }
    }]]);
  }
  }catch(error){
    primary=error;
    require('./failure.cjs').first(report,error,side);
    try{primary=link?.control?.abort(error)??error;}finally{throw primary;}
  }finally{
    await require('./failure.cjs').finish(primary,[['intro',()=>intro?.finish()],['link',()=>link?.close()]]);
  }
};


async function proveEntry(cold,sendPacket,bytes,offset){
 const d=cold.entryPace={version:1,status:'query',offset,bytes:bytes.length}
 const label=/QR entry pacing restored scene=(\d+) tick=(\d+)(?=\r?\n)/
 const found=label.exec(bytes.subarray(offset).toString('utf8'))
 const legacy=label.exec(bytes.toString('utf8').slice(offset))
 d.log=found?(legacy?'present':'byte-offset'):'not-yet-seen'
 if(found)d.logged=[Number(found[1]),Number(found[2])]
 function reject(why){
   d.status=why
   throw Error('Entry pacing was not restored ('+why+')')
 }
 let b
 try{b=await sendPacket(Buffer.from([0xf9]))}catch(error){d.status='transport';throw error}
 if(!Buffer.isBuffer(b)||b.length!==8||b[7]!==0x51)return reject('invalid-receipt')
 d.state=b[6];d.scene=b.readUInt16LE(4);d.tick=b.readUInt32LE()
 if(d.state!==2)return reject(({0:'unobserved',1:'pending',3:'invalid-rate'})[d.state]||'invalid-state')
 if(d.scene!==768&&d.scene!==769)return reject('invalid-scene')
 if(!Number.isSafeInteger(cold.entry.tick)||d.tick>cold.entry.tick||d.tick===0)return reject('invalid-tick')
 if(found&&(d.logged[0]!==d.scene||d.logged[1]!==d.tick))return reject('log-conflict')
 cold.restoredTick=d.tick
 d.status='restored'
}
