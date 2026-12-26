'use strict';
// QR only. The stock input mailbox and the existing EE frame gate are the
// only write targets. Never copy a peer's addresses, counters or RNG state.
const assert=require('node:assert/strict');
const BOX=0x3a6800,GATE=BOX+384;
const u32=n=>Number.isInteger(n) && n>=0 && n<=0xffffffff;

async function park({read,write,sendPacket,waitFor,box,report,card=false}){
  assert.equal(box,BOX);
  const log=report.cold={version:1,stage:'park',pulses:0};
  function packet(addresses){
    const b=Buffer.alloc(5*addresses.length);
    addresses.forEach((a,i)=>{b[i*5]=2;b.writeUInt32LE(a,i*5+1);});
    return b;
  }
  async function sample(addresses,expected){
    let query=packet(addresses);
    if(expected!==undefined){
      const gate=Buffer.from([0xf5,0,0,0,0]);
      gate.writeUInt32LE(expected,1);
      query=Buffer.concat([gate,query]);
    }
    const reply=await sendPacket(query);
    assert.equal(reply.length,addresses.length*4,'Cold QR short read');
    return addresses.map((_,i)=>reply.readUInt32LE(4*i));
  }
  const initial=await sample([BOX,BOX+16,GATE,GATE+4,GATE+8,GATE+12,GATE+20,GATE+24,GATE+76]);
  assert.deepEqual(initial,[0x54504e49,0,0,0,0,0,0,0,0],'Cold QR requires a fresh boot');
  let seq=0,current,previous;
  const fields=[GATE,GATE+4,GATE+8,GATE+12,GATE+16,0x9bda70,0x9bdab0,0x415958,0x9e9780,
    BOX+16,BOX+20,GATE+76,0x1dde818,0x1dde800,0x1dde808];
  async function stopped(){
    const row=await sample(fields,seq);
    const [gate,request,ack,waiting,tick,frame,scene,phase,mode,input,done,updates,menu,rowIndex,item]=row;
    assert(gate===1 && request===seq,'Cold QR gate changed');
    if(waiting!==1 || ack!==seq){
      log.pending={request,ack,waiting,tick,frame,scene:scene&65535,phase,input,done};
      return false;
    }
    delete log.pending;
    assert.equal(updates,0,'Unexpected battle update before selection');
    if(current)assert.equal(tick,current.tick+1,'Cold QR skipped frame');
    previous=current;
    current={tick,frame,scene:scene&65535,phase,mode:mode&255,input,done,menu:menu&255,row:rowIndex,item};
    return true;
  }
  await write(384,1);
  const parkStart=Date.now();await waitFor(stopped,'cold boot park',35000,1);log.parkMs=Date.now()-parkStart;
  log.parked={tick:current.tick,frame:current.frame,scene:current.scene};
  let deadline,control;
  async function advance(){
    control?.check();
    assert(Date.now()<deadline,'Cold QR menu timeout');
    await write(388,++seq);
    // The title can run a long native load inside one guest update. The
    // original QR bootstrap allows 35 s for its polls. Do not enqueue another
    // request or bypass the completion counter during that interval.
    if(current.scene===0){
      const start=Date.now();
      await waitFor(stopped,'cold title update',Math.min(35000,deadline-start),1);
      log.longestTitleMs=Math.max(log.longestTitleMs||0,Date.now()-start);
    }else await waitFor(stopped,'cold menu frame',3000,1);
  }
  // The host may wait for a joiner. Stop both before room negotiation,
  // then run only neutral updates on the earlier VM up to the common tick.
  async function align(link,side,kind){
    const tick=current.tick;
    const peers=await link.menuState('qr-cold-'+kind+'-ticks',tick);
    assert(Array.isArray(peers) && peers.length===2 && peers.every(u32),'Invalid cold ticks');
    assert.equal(peers[side==='A'?0:1],tick);
    const target=Math.max(...peers);
    assert(target-Math.min(...peers)<=300,'Cold QR tick gap exceeds guard');
    while(current.tick<target)await advance();
    const proof={tick:current.tick,frame:current.frame,scene:current.scene};
    log[kind]=proof;
    await link.agree('qr-cold-'+kind,proof);
  }
  let targetRow,targetMode;
  const atChoice=()=>current.scene===0x202 && current.menu===2 && current.row===targetRow && current.item===targetMode;
  async function pulse(mask){
    assert.equal(current.input,0,'Cold QR pending input');
    assert(log.pulses<95,'Cold QR menu input limit');
    log.pulses++;
    log.lastMask=mask;
    // Same four native pad polls as qr-seed. Arm last and drain both ports.
    for(const off of [20,24,28])await write(off,0);
    for(const [i,v] of [0,mask,mask,0,0,0,0,0].entries())await write(64+i*4,v);
    await write(16,1);
    for(let n=1;n<=120;n++){
      await advance();
      if(current.input===0 && current.done===1){
        if(current.scene===0x301 || n>=12)return;
      }
    }
    throw Error('Cold QR pad did not drain');
  }
  // Only accept phase 0x20 at the first stopped 0x301 update, directly
  // after the Arcade transition. Later animation is too late to intervene.
  function entryBoundary(){
    return current.scene===0x301 && (current.phase===0x10 ||
      (current.phase===0x20 && previous?.scene===0x300 && previous.mode===targetMode &&
       previous.input===0 && current.frame===previous.frame+1));
  }
  async function proof(){
    assert(entryBoundary(),'Cold QR missed member entry');
    const ptr=0x35bde8,owner=await read(ptr);
    assert(u32(owner) && owner>=0x100000 && owner<=0x1fff000 && owner%4===0,'Cold QR RNG owner');
    const [tick,frame,scene,phase,mode,input,ack,held,updates,ptrAgain,lo,hi,aux0,aux1,unlock,menu,mask1,mask2]=
      await sample([GATE+16,0x9bda70,0x9bdab0,0x415958,0x9e9780,BOX+16,GATE+8,GATE+12,GATE+76,
        ptr,owner+168,owner+172,0x3ab0f0,0x3ab0fc,0x9bec80,0x415a98,GATE+20,GATE+24]);
    assert.deepEqual([ack,held,updates,ptrAgain,input,mask1,mask2],[seq,1,0,owner,0,0,0],'Cold QR unstable entry');
    assert.deepEqual([tick,frame,scene&65535,phase,mode&255],[current.tick,current.frame,0x301,current.phase,targetMode],
      'Cold QR wrong member entry');
    return {tick,frame,scene:scene&65535,phase,mode:mode&255,input,updates,
      rng:[owner,lo,hi],aux:[aux0,aux1],roster:[unlock&65535,menu&65535]};
  }
  async function enter(link,side){
    assert.equal(log.stage,'park');
    assert(side==='A'||side==='B');
    targetRow=(card?['arcade','team','single']:['arcade']).indexOf(report.battle?.vsMode);
    assert(targetRow>=0,'VS_MODE_UNSUPPORTED');
    targetMode=[1,5,3][targetRow];
    log.stage='ready';log.startedAt=performance.now();
    control=link.control;
    deadline=Date.now()+55000;
    await align(link,side,'ready');
    console.log('KOFXI_UI '+JSON.stringify({type:'entryReady'}));
    log.stage='menu';
    while(!atChoice()){
      const {scene,menu,row,item,tick}=current;
      log.lastMenu={scene,menu,row,item,tick};
      assert(![0x301,0x302,0x303,0x308].includes(scene),'Unexpected cold menu transition');
      if(scene===0)await pulse([8,0x80,0x2000][(log.pulses+1)%3]);
      else await pulse(scene===0x202 && menu===2 ? (row!==targetRow?0x40:0x20) : (log.pulses%4===3?8:0x2000));
    }
    await align(link,side,'choice');
    assert(atChoice(),'Cold QR menu changed');
    await link.agree('qr-cold-arcade',[current.menu,current.row,current.item]);
    log.stage='entry';
    await pulse(0x2000);
    for(let i=0;!entryBoundary();i++){
      assert(i<300 && ![0x301,0x302,0x303,0x308].includes(current.scene),'Cold QR missed member entry');
      await advance();
    }
    log.beforeEntry=previous;
    log.entry=await proof();log.menuMs=performance.now()-log.startedAt;
    await link.agree('qr-cold-entry-v1',log.entry);
    log.stage='roster';
  }
  async function release(link){
    assert.equal(log.stage,'roster');
    const final=await proof();
    assert.deepEqual(final,{...log.entry,roster:[0x3f9f,0x3f9f]},'Cold QR entry drift after rules');
    await link.agree('qr-cold-release-v1',final);
    await write(384,0);
    log.stage='released';
  }
  return {enter,release};
}
module.exports={park};
