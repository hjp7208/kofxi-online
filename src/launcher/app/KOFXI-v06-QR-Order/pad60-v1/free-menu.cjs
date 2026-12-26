const assert=require('node:assert/strict');
const sleep=ms=>new Promise(r=>setTimeout(r,ms));
module.exports=async function({report,box,sendPacket,clock,handoff=false,link,manual=false,side,intro,opening=false}){
  assert(manual && link && process.env.KOFXI_LOCAL_INPUT,'Missing personal input');
  const diag=opening&&manual?createMenuDiag(report,link):null;
  const run={inputs:[],markers:[],vsMode:report.battle.vsMode};
  if(opening)report.openingMenu=run;
  else report.freeMenu=run;
  const syncEnabled=manual && process.env.KOFXI_SYNC_LABEL==='1';
  if(syncEnabled)assert(intro,'Missing rematch display controller');
  assert(syncEnabled && report.battle.loadType===0 && handoff,'Online normal loading required');
  const number=report.games.length+1;
  const mark=(g,name)=>{
    run.toGame=g;
    if(report.cold.preview?.game!==g)report.cold.preview=null;
    require('./failure.cjs').mark(report,g,name);
  };
  run.fromGame=number-1;
  if(opening)mark(number,'selection-opening');
  else if(report.games.at(-1)?.winner==='DRAW')mark(number,'selection-draw');
  const log=report.cold.loads??=[];
  const contract=()=>[number,run.vsMode,opening?'opening':run.draw?'draw-member':run.route,0];
  let armed=false;
  let finishPreview,mapGate,watch;
  const snapshot=async()=>{
    const addr=[0x92f340,0x92f348,0x1dc0388,0x1dc03e0,0x3a66e0,0x3a66e4,0x35bde8];
    const read=async a=>{
      const q=Buffer.alloc(5*a.length);
      a.forEach((v,i)=>{q[i*5]=2;q.writeUInt32LE(v,i*5+1)});
      const b=await sendPacket(q);
      assert.equal(b.length,a.length*4);
      return a.map((_,i)=>b.readUInt32LE(i*4));
    };
    const [id,flags,active,phase,updates,held,ptr]=await read(addr);
    assert(ptr>=0x100000&&ptr<=0x1fff000&&ptr%4===0,'Preview RNG owner');
    const rng=await read([0x35bde8,ptr+168,ptr+172,addr[0],addr[2]]);
    assert.deepEqual(rng.splice(3),[id,active],'Map changed during read');
    assert.equal(rng[0],ptr,'Preview RNG owner changed');
    return {stage:id&255,flags:flags&65535,active,phase:phase&255,updates,held,rng};
  };
  const emit=async(label)=>{
    rng?.mark(label);run.markers.push({label,t:await clock()});
    const preview=(run.route==='rematch'||run.vsMode==='single') ? label==='order-confirmed' : label==='order';
    if(preview && !finishPreview){
      assert(!armed && log.length===number-1 && (!log.length||log.at(-1).status==='verified'),'Invalid loading generation');
      mark(number,'map-arm');
      armed=true;
      assert(({arcade:['member','leader','rematch'],team:['member','order','rematch'],single:['member','rematch']})[run.vsMode].includes(run.route));
      watch={game:number,route:run.route,path:contract()[2],status:'arming'};
      log.push(watch);
      report.cold.preview=watch;
      mapGate=await require('./loader.cjs').armMap(sendPacket);
      run.barrier={simple:false};
      finishPreview=await require('./loader.cjs').alignPreview(sendPacket,true);
      watch.status='waiting';mark(number,'map-wait');
    }
  };
  async function publish(writes){
    const packet=Buffer.alloc(9*writes.length);
    writes.forEach(([off,value],i)=>{
      packet[i*9]=6;packet.writeUInt32LE(box+off,i*9+1);packet.writeUInt32LE(value,i*9+5);
    });
    await sendPacket(packet);
  }
  let rng;
  try{

    const addresses=[0x9bdab0,0x9b4130,0x3a4100,0x3a4104,box+384+76,0x9bda60,box+384+12];
    if(manual)addresses.push(0x3a4240,0x9bdb50+0x50,0x9bdd98+0x50,
      0x415958,0x4158c0,0x4158b0,box+384+44,box+384+48);
    rng=await require('./menu-rng.cjs')(sendPacket,report,manual?run:null);
    const mapIndex=syncEnabled?addresses.push(0x3a47f0)-1:-1;
    if(rng)addresses.push(...rng.addresses);
    const pkt=Buffer.alloc(5*addresses.length);
    addresses.forEach((a,i)=>{pkt[i*5]=2;pkt.writeUInt32LE(a,i*5+1);});
    let observeFirst;
    const extended=diag?.extend(pkt,box);
    let watchUntil;
    const state=async()=>{
      if(watchUntil && performance.now()>watchUntil){
        watch.timeout=await snapshot();
        assert.fail('Ice Festival preview timeout');
      }
      if(observeFirst){const proof=observeFirst;observeFirst=null;await proof();}const sample=diag?.active();const b=await sendPacket(sample?extended:pkt);const r=addresses.map((_,i)=>b.readUInt32LE(i*4));if(sample)diag.observe(r,b,addresses.length*4);if(rng)rng.record(r[0],r[1],r[2],r[4],r.slice(-4));return r;};
    const initial=await state();
    const qrMenu=manual && process.env.KOFXI_QR==='1';
    const game=report.games.at(-1);
    const draw=qrMenu && game?.winner==='DRAW';
    assert.equal(initial[0]&65535,opening||draw?0x301:0x308);
    if(opening){
      assert(qrMenu && handoff && !game && initial[4]===0 && initial[10]===0x11,'Invalid QR member start');
      Object.assign(run,{route:'member',outcome:'start'});
    }
    if(draw){

      assert(require('./qr-rematch.cjs').drawTransition(game.result,game.initial.score));
      await link.agree('qr-draw-member',[game.frames,game.digest,game.score]);
      Object.assign(run,{draw:true,route:'member',outcome:'rematch'});
    }
    diag?.stage(2);
    if(handoff)await require('./loader.cjs')(sendPacket,initial[4]+1,manual);
    const release=[16,20,24,28,76,92,404,408].map(offset=>[offset,0]);

    if(manual && !opening)(report.manualMenus??=[]).push(run);
    if(opening)await link.agree('qr-member-ready-v1',[initial[4],initial[10]]);
    else if(link)await link.agree('rematch-release-v1',[game.digest,'manual']);
    // Only the initial handoff needs a fresh neutral release proof.
    if(opening){
      release.push([384,2]);
      observeFirst=await firstRelease({box,report,run,link,diag,sendPacket,release,sleep});
    }else if(link){
      assert(handoff);
      const seq=Buffer.alloc(5);seq[0]=2;seq.writeUInt32LE(box+392,1);
      const last=(await sendPacket(seq)).readUInt32LE();
      release.push([384,2],[388,last+1]);
    }else release.push([384,0]);
    if(!opening)await emit(draw?'draw':'result');
    await publish(release);diag?.stage(3);
    if(manual){
      const outcome=await require('./manual-menu.cjs').play({
        sendPacket,diag,state,initial,link,publish,emit,clock,run,side,pid:report.pid,game:report.games.length,mapIndex,intro,
        onFirst:e=>require('./failure.cjs').first(report,e,side),
        prepareRematch:qrMenu?async()=>{
          mark(number,'selection-'+run.route);
          if(run.route==='rematch'||(run.vsMode==='arcade'&&run.route==='leader')){
            run.snapshot=await require('./qr-rematch.cjs').prepareRematch(sendPacket,link,game,run.vsMode,run.route);
          }
        }:undefined,
        releaseMap:async()=>{
          assert.equal(watch?.status,'waiting','Unexpected map release');
          mark(number,'map-agree');
          const entry=watch.entry=await snapshot();
          assert(entry.stage<=16,'Unknown map');
          assert.equal(entry.active,1,'Map loader inactive');
          watch.profile=entry.stage===3?'ice':[0,1,4,5,6,7].includes(entry.stage)?'pause':'native';
          assert(entry.stage===3?entry.updates<=300:!entry.updates&&!entry.held,'Invalid map counters');
          watch.status='active';
          await link.agree('qr-preview-stage-'+number,[...contract(),entry.stage,entry.active,watch.profile]);
          const check=await snapshot();
          assert.deepEqual([check.stage,check.active,check.rng[0]],[entry.stage,1,entry.rng[0]],'Map gate changed');
          assert(check.updates>=entry.updates&&check.held>=entry.held,'Preview regressed');
          watch.release=check;
          watch.status='releasing';mark(number,'map-release');
          run.barrier.holds=await mapGate.release();
          if(entry.stage===3)watchUntil=performance.now()+15000;
        },
        introSignal:async(visible)=>{
          await sendPacket(Buffer.from([0xf7,Number(visible)]));
          (run.signals??=[]).push({visible,t:await clock()});
        }
      });
      if(outcome==='exit')assert(!armed && !mapGate && !finishPreview);
      else assert(armed && finishPreview && mapGate && watch.status==='releasing','Incomplete map handshake');
      if(mapGate)run.barrier.totalHolds=await mapGate.finish();
      if(finishPreview){
        assert(run.firstNeutralUpdate);
        if(mapGate){
          assert(watch,'Missing map release');
          mark(number,'preview-end');
          const end=watch.end=await snapshot();
          assert.equal(end.stage,watch.entry.stage,'Stage changed after map release');
          assert.equal(end.active,0,'Loader still active');
          assert.equal(end.updates,end.stage===3?300:0,'Stage preview count');
          assert.equal(end.rng[0],watch.entry.rng[0]);
          assert(end.updates>=watch.release.updates&&end.held>=watch.release.held);
          if(end.stage!==3)assert.equal(end.held,0);
          watch.status='neutral';
          await link.agree('qr-preview-end-'+number,[...contract(),end.stage,end.active,end.updates,end.rng]);
        }
        run.previewTiming=await finishPreview();
        assert.deepEqual(run.previewTiming,{updates:watch.end.updates,held:watch.end.held});
        watch.status='parked';
      }
      return outcome;
    }
    throw Error('Manual menu required');
  }catch(e){diag?.fail(e);throw e;}
};

function createMenuDiag(report,link){
  const d=report.menuDiag=Array(48).fill(-1);
  const t0=performance.now();
  const elapsed=()=>Math.min(0xffffffff,Math.max(0,Math.round((performance.now()-t0)*1000)));
  d[0]=1;d[1]=1;d[6]=d[7]=0;
  function stage(n){
    if(d[2]===-1 && d[1]<10){d[1]=n;d[5]=elapsed();}
  }
  function fail(e){
    if(d[2]!==-1)return;
    const m=typeof e?.message==='string'?e.message:'';
    d[2]=Number.isInteger(e?.m0Guard)&&e.m0Guard>=10&&e.m0Guard<=18?e.m0Guard:m==='Member modifier poll stalled'?1:m==='Menu input reader stalled'?2:
      m==='Member timeout'?3:m==='Invalid menu input'?4:
      /pine|concurrent request|socket closed/i.test(m)?5:
      /peer|remote|abort/i.test(m)?6:m==='Menu input reader ended'?7:
      m==='M0 stop at leader'?8:9;
    d[3]=d[1];d[5]=elapsed();
  }
  function begin(keys){
    if(d[1]!==3 || d[2]!==-1 || !keys.some(k=>k&0xf00))return;
    d[4]=Number(keys.some(k=>k&0x2000))+2*Number(keys.some(k=>k&0x1000));
    stage(4);
    return api;
  }
  function extend(pkt,box){
    const tail=Buffer.alloc(30);
    [box+384,box+388,box+392,box+400,0x9bda70,box+16].forEach((addr,i)=>{
      tail[i*5]=2;tail.writeUInt32LE(addr,i*5+1);
    });
    return Buffer.concat([pkt,tail]);
  }
  function observe(r,b,off){
    const s=d[1],i=s<=3?8:({5:16,6:24,7:32,8:40})[s];
    if(!i || d[2]!==-1)return;
    const flags=(b.readUInt32LE(off)&255)|(r[6]===1?256:0)|
      ((r[0]&65535)===0x301?512:0)|(r[10]===0x11?1024:0)|
      (b.readUInt32LE(off+20)===1?2048:0)|(r[4]!==0?4096:0);
    d[5]=d[i]=elapsed();d[i+1]=flags;
    for(let j=1;j<=4;j++)d[i+1+j]=b.readUInt32LE(off+j*4);
    d[i+6]=r[13];d[i+7]=r[14];
    if(s===6||s===8){
      const count=s===6?6:7;
      d[count]=Math.min(0xffffffff,d[count]+1);
    }
    guard.observe(s,r,b.readUInt32LE(off));
  }
  const guard=openingGuard(link,fail);
  const api={guard,stage,fail,begin,extend,observe,active:()=>d[1]<9&&d[2]===-1};
  return api;
}

function openingGuard(link,fail){
  let first,advanced=false,releaseAt;
  const stop=(n,why)=>{
    const e=Object.assign(Error('Gate '+why),{m0Guard:n});
    fail(e);
    link.control?.abort(e);
    throw e;
  };
  function observe(stage,r,mode){
    if(stage<3||stage>8)return;
    if(mode!==2)stop(10,'mode mismatch');
    if(r[6]!==0)stop(11,'still parked');
    if(stage!==3)return;
    if((r[0]&65535)!==0x301||r[10]!==0x11||r[4]!==0)stop(12,'member state changed');
    if(!first)first={a:r[13],b:r[14],at:releaseAt??performance.now()};
    else if(r[13]!==first.a&&r[14]!==first.b)advanced=true;
  }
  function ready(){
    link.control?.check();
    if(!advanced && (!first||performance.now()-first.at>=250))stop(13,'member polls not advancing');
    return advanced;
  }
  function confirm(peers){
    if(!advanced||!Array.isArray(peers)||peers.length!==2||
       !peers.every(v=>Array.isArray(v)&&v.length===3&&v[2]===1))stop(14,'peer not ready');
  }
  return {observe,ready,confirm,stop,set releaseAt(v){releaseAt=v;}};
}

async function firstRelease({box,report,run,link,diag,sendPacket,release,sleep}){
  const guard=diag.guard,stop=guard.stop;
  const at=performance.now();
  const check=()=>{
    link.control?.check();
    if(performance.now()-at>=250)stop(18,'initial release timeout');
  };
  const fail=()=>stop(17,'invalid initial release');
  if(box!==0x3a6800||report.cold?.stage!=='member'||report.games.length||
     report.openingMenu!==run||run.route!=='member'||run.outcome!=='start'||run.inputs.length||
     report.menuDiag[1]!==2||report.menuDiag[4]!==-1||release.length!==9||
     release[8][0]!==384||release[8][1]!==2||
     ![16,20,24,28,76,92,404,408].every((o,i)=>release[i][0]===o&&release[i][1]===0))fail();
  const fields=[box,box+12,0x3a71c8,0x3a71cc,box+488,0x9bdab0,0x415958,box+460,
    box+384,box+388,box+392,box+396,box+400,0x9bda70,box+428,box+432,
    ...[16,32,36,404,408,20,24,28].map(off=>box+off)];
  const pkt=Buffer.alloc(fields.length*5);
  fields.forEach((a,i)=>{pkt[i*5]=2;pkt.writeUInt32LE(a,i*5+1);});
  async function read(before){
    check();
    const b=await sendPacket(pkt);
    check();
    if(b.length!==fields.length*4)fail();
    const [magic,build,hook,delay,target,scene,phase,updates,mode,req,ack,park,tick,frame,a,z,
           armed,inA,inB,keyA,keyB,done,n1,n2]=fields.map((_,i)=>b.readUInt32LE(i*4));
    // A completed cold-start pulse can leave done=1 and both counts=4.
    const drained=before&&done===1&&n1===4&&n2===4;
    if(magic!==0x54504e49||build!==0x20261127||hook!==(0x08000000|(0x3a4400>>>2))||delay!==0||
       target!==1||(scene&65535)!==0x301||phase!==0x11||updates!==0||park>1||
       armed||inA||inB||keyA||keyB||(!drained&&(done||n1||n2)))fail();
    return {mode,req,ack,park,tick,frame,a,z};
  }
  const old=await read(true);
  if(old.req!==old.ack||old.ack===0xffffffff||old.mode>1||old.mode!==old.park||
     old.ack!==report.menuDiag[11]||old.req!==report.menuDiag[10])fail();
  if(old.park){
    const still=await read(true);
    if(!Object.keys(old).every(k=>old[k]===still[k]))fail();
  }
  check();
  const next=old.ack+1;
  // Mode first. Publishing the sequence first could let the old loop run,
  // acknowledge it, and park again before entry switches to mode 2.
  release.push([388,next]);
  const moved=(n,base)=>((n-base)>>>0)>0&&((n-base)>>>0)<0x80000000;
  return async function observeRelease(){
    guard.releaseAt=at;
    for(;;){
      const v=await read(false);
      if(v.mode!==2||v.req!==next||(v.ack!==old.ack&&v.ack!==next))
        stop(18,'initial release mismatch');
      if(v.ack===next&&!v.park&&moved(v.tick,old.tick)&&moved(v.frame,old.frame)&&
         moved(v.a,old.a)&&moved(v.z,old.z))return;
      await sleep(3);
    }
  };
}
