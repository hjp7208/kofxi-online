const stream=(()=>{const module={exports:{}};
'use strict';
const assert=require('node:assert/strict');
const {setTimeout:wait}=require('node:timers/promises');

const limit=8, maxActions=4;
const streamed=s=>s==='member'||s==='leader'||s==='order';
const integer=n=>Number.isSafeInteger(n)&&n>=0;
const frame=us=>Math.floor(us*59.94/1e6);
const clock=()=>performance.now();
function directions(mask){
  let d=mask&15;
  if((d&3)===3)d&=12;
  if((d&12)===12)d&=3;
  return d;
}
function legacy(stage,edge){
  if(stage==='open')return edge&0x1f00;
  if(stage==='vote')return [1,2].includes(edge&3)?edge&3:(edge&0x800?0x2000:0);
  return 0;
}
function check(condition,code){
  if(!condition)throw Object.assign(new Error(code),{code});
}
function button(stage,mask){
  const b=mask&0xf00,m=mask&0x3000;
  if(stage==='leader')return b;
  if(stage==='order')return b&0x700;
  if(!b||(b&(b-1)))return 0;
  if(stage==='member')return m===0x3000?0:b|m;
  // Selection stages handled above.
  return b===2048?0:b;
}

// Only changes and a final snapshot cross the wire. No pulse/repeat field.
// Changes [sample,us,frame,direction,pressed,released,buttonWithModifier].
// Snapshot [sample,us,frame,direction,buttonWithModifier].
function create(source,side,{now=clock,sleep=wait}={}){
  assert(side==='A'||side==='B');
  const port=side==='A'?0:1,origin=now();
  let stage='',previous,blocked=0,stopped=false,error,seq=0,sample=0,us=0;
  let d=0,b=0,sentD=0,sentB=0,queue=[],lastSnapshot;
  function reset(){
    queue=[];d=b=sentD=sentB=0;blocked=previous??0;lastSnapshot=[sample,us,frame(us),0,0];
  }
  function change(nextD,nextB){
    if(nextD===d&&nextB===b)return;
    check(queue.length<limit,'MENU_STREAM_OVERFLOW');
    queue.push([sample,us,frame(us),nextD,nextD&~d,d&~nextD,nextB]);
    d=nextD;b=nextB;
  }
  function collect(value){
    ++sample;us=Math.round((now()-origin)*1000);
    if(value.disconnected){
      previous=undefined;queue=[];d=sentD;b=sentB;
      if(streamed(stage))change(0,0);
      return;
    }
    const mask=value.masks[port];
    assert(integer(mask)&&mask<=0x3f0f&&!(mask&0xf0),'Invalid menu sample');
    if(previous===undefined)blocked=mask;
    const edge=mask&~(previous??mask);
    previous=mask;
    blocked&=mask;
    if(!streamed(stage)){
      const k=legacy(stage,edge);
      if(k){
        check(queue.length<limit,'MENU_STREAM_OVERFLOW');
        queue.push(k);
      }
      return;
    }
    // Never turn the release of one of several buttons into a confirmation.
    if(stage==='leader'||stage==='order'){
      const fresh=mask&~blocked;
      change(stage==='order'?0:fresh&3,button(stage,fresh));
      return;
    }
    const candidate=button(stage,mask);
    const nextB=(candidate&edge&0xf00)?candidate:((mask&b&0xf00)?b:0);
    change(stage==='order'?0:directions(mask)&~blocked,nextB);
  }
  const task=(async()=>{
    while(!stopped){
      const item=await source.next();
      if(stopped)return;
      assert(!item.done,'Menu input reader ended');
      collect(item.value);
      await sleep(8);
    }
  })().catch(e=>{error=e;});
  return {
    check(){if(error)throw error;},
    due(){return queue.length>0||!!d&&lastSnapshot?.[0]!==sample;},
    take(next,ready,duplex=false){
      if(error)throw error;
      assert(!stopped);
      if(next!==stage){stage=next;reset();return 0;}
      if(!ready){
        if(streamed(stage))reset();
        return 0;
      }
      if(!streamed(stage))return queue.shift()??0;
      const at=Math.round((now()-origin)*1000);
      if(queue.length&&!(frame(at-queue[0][1])<=16))throw Object.assign(Error('MENU_STREAM_STALE'),{code:'MENU_STREAM_STALE',
      stale:[['member','leader','order'].indexOf(stage)+1,1,at-queue[0][1],queue.length]});
      if(stage==='member'&&!duplex)return [++seq,stage,lastSnapshot.slice(),[]];
      // A stalled reader is not evidence that a direction is still held.
      // Freeze only the unchanged snapshot. Never delay a release or an edge.
      if(stage==='member'&&d&&!queue.length&&lastSnapshot&&frame(at-us)>=8)
        return [++seq,stage,lastSnapshot.slice(),[]];
      lastSnapshot=[sample,us,frame(us),d,b];
      const packet=[++seq,stage,lastSnapshot.slice(),queue];
      sentD=d;sentB=b;queue=[];
      return packet;
    },
    async close(){stopped=true;await task;await source.return();}
  };
}

function state(){
  return {seq:0,sample:0,us:0,d:0,b:0,start:0,repeat:16,stage:'',offset:undefined,abandoned:false};
}
function stamp(s,n,us,f){
  assert(integer(n)&&integer(us)&&integer(f)&&f===frame(us));
  assert(n>=s.sample&&us>=s.us);
  if(n===s.sample)assert.equal(us,s.us);
  // The first sample may be immediate. Subsequent reads sleep 8 ms.
  // Leave timer rounding margin, but reject fabricated same-instant edges.
  else assert(us-s.us>=6000*(n-Math.max(1,s.sample)));
}
function decode(s,p,wall){
  const [seq,name,end,rows]=p;
  assert(p.length===4&&seq===s.seq+1&&streamed(name));
  assert(Array.isArray(end)&&end.length===5&&Array.isArray(rows)&&rows.length<=limit);
  const [n,us,f,d,b]=end;
  stamp(s,n,us,f);
  // Anchor once against elapsed menu time, never the slowest arrival.
  // A late first sample cannot tighten the budget below the pair origin.
  // Positive initial skew allows a peer whose reader started earlier.
  if(n>0){ // Before the first read, [0,0,0,0,0] has no clock information.
    const offset=us-wall;
    s.offset??=Math.max(0,offset);
    assert(frame(offset-s.offset)<=8,'Menu clock advanced too quickly');
  }
  assert(!s.stage||s.stage===name);
  s.stage=name;s.seq=seq;
  const actions=[];
  for(const row of rows){
    assert(Array.isArray(row)&&row.length===7);
    const [id,t,k,dir,down,up,key]=row;
    stamp(s,id,t,k);
    assert(id>s.sample&&id<=n&&t<=us&&frame(us-t)<=16);
    assert(integer(dir)&&(name==='leader'?dir<=3:name==='order'?dir===0:dir===directions(dir)));
    assert(down===(dir&~s.d)&&up===(s.d&~dir));
    assert(integer(key)&&key===button(name,key));
    assert(dir!==s.d||key!==s.b);
    if(name==='leader'||name==='order'){
      const press=key&~s.b;
      const code=name==='leader'?(press?256:down&-down):press;
      if(code)actions.push({code,stamp:t,id});
      s.d=dir;s.b=key;s.sample=id;s.us=t;
      continue;
    }
    assert(!key||key===s.b||!(key&s.b&0xf00));
    const attack=key!==s.b?key:0;
    // Every validated row changes direction or attack state. Both attack
    // edges restart the native 16-frame delay, without a fresh move.
    if(!dir||down)s.abandoned=false;
    s.start=t;s.repeat=16;
    let action=attack;
    if(name==='member'&&down)action|=dir;

    if(action)actions.push(action);
    s.d=dir;s.b=key;s.sample=id;s.us=t;
  }
  stamp(s,n,us,f);
  assert(d===s.d&&b===s.b,'Menu snapshot differs from changes');
  s.sample=n;s.us=us;
  if(name==='member'&&d&&!s.abandoned){
    const age=frame(us-s.start);
    if(age>=s.repeat){
      // Coalesce missed periods. Never append a delayed repeat to a real press.
      if(!actions.length)actions.push(d);
      s.repeat=16+8*(1+Math.floor((age-16)/8));
    }
  }
  check(actions.length<=maxActions,'MENU_STREAM_OVERFLOW');
  return actions;
}

// Outer menuState binds the exchange to game, role and tick. Even abandoned
// batches advance the wire sequence, but never carry held keys to a new stage.
function pair({now=clock}={}){
  const origin=now();
  let ports=[state(),state()];
  function resolve(stage,packets,same){
    assert(Array.isArray(packets)&&packets.length===2&&typeof same==='boolean');
    const wall=Math.round((now()-origin)*1000);
    const next=ports.map(s=>({...s}));
    const batches=packets.map((p,i)=>{
      if(!Array.isArray(p)){
        assert(integer(p)&&p<=0x2000);
        if(same&&streamed(stage))assert.equal(p,0);
        next[i].d=next[i].b=0;next[i].stage='';next[i].abandoned=false;
        return [];
      }
      assert(!same||p[1]===stage);
      return decode(next[i],p,wall);
    });
    ports=next;
    if(!same){
      // A discarded press cannot later start moving by repeat alone.
      for(const s of ports)if(s.d)s.abandoned=true;
      return [];
    }
    if(!streamed(stage))return packets.some(Boolean)?[packets]:[];
    // Same display: numeric zero is neutral only for its own port.
    const [a,b]=batches;
    return Array.from({length:Math.max(a.length,b.length)},(_,i)=>[a[i]??0,b[i]??0]);
  }
  resolve.one=(stage,p,i)=>{
    assert(p[1]===stage);
    const next={...ports[i]};
    const actions=decode(next,p,Math.round((now()-origin)*1000));
    ports[i]=next;
    return actions;
  };
  return resolve;
}
module.exports={create,pair};

return module.exports;})();
const assert=require('node:assert/strict');
const {setTimeout:sleep}=require('node:timers/promises');
const {liveKeyboardCommands,liveWinmmCommands,usesKeyboard}=require('./local_pad.cjs');
const {padMask}=require('./live-match.cjs');

function reader(side,pid){
  return usesKeyboard(side)?liveKeyboardCommands(pid,Number.MAX_SAFE_INTEGER,undefined,side):
    liveWinmmCommands(Number(process.env.KOFXI_PAD_SLOT),Number.MAX_SAFE_INTEGER,undefined,padMask,side);
}

const routesByMode={arcade:['rematch','leader','member','exit'],team:['rematch','order','member','exit'],single:['rematch','member','exit']};
const directions=[1,2,4,8];
const resultActions=0x1f00, logicalCircle=0x800, nativeCircle=0x2000;
const attacks=[256,512,1024,2048];
const paletteKeys=[0x1000,0x2000].flatMap(m=>attacks.map(a=>m|a));
function action(stage,edge,side,held=edge){
  if(stage==='member' && process.env.KOFXI_LOCAL_INPUT){
    const move=directions.find(bit=>edge&bit);
    if(move)return move;
    const button=attacks.find(bit=>edge&bit);
    const modifier=held&0x3000;
    return button && modifier!==0x3000 ? button|modifier : 0;
  }
  if(stage==='open'){
    if(process.env.KOFXI_LOCAL_INPUT)return edge&resultActions;
    // The keyboard reader has not yet mapped D (0x40) to the fifth action.
    // WinMM already uses the combat layout. G/H and the sixth action stay out.
    return usesKeyboard(side) ? (edge&0xf00)|((edge&0x40)<<6) : edge&resultActions;
  }
  if(stage==='member'||stage==='leader'){
    const move=directions.find(bit=>edge&bit);
    if(move)return move;
    if(edge&256)return 0x100;
    if(stage==='member'){
      if(edge&512)return 0x200;
      if(edge&(usesKeyboard(side)?1024:2048))return 0x400;
      if(edge&(usesKeyboard(side)?2048:1024))return 0x800;
    }
  }else if(stage==='order'){
    // The third physical WinMM button maps to the fourth combat bit.
    if(edge&256)return 0x100;
    if(edge&512)return 0x200;
    if(edge&(usesKeyboard(side)?1024:2048))return 0x400;
  }
  if(stage==='vote' && [1,2].includes(edge&3))return edge&3;
  if(stage==='vote' && (edge&logicalCircle))return nativeCircle;
  return 0;
}

// Sample independently of the network round trip. A held attack at KO,
// or the button used to open the menu, cannot confirm the next screen.
function capture(source,side){
  let stage='',previous,error,stop=false;
  const pending=[];
  const task=(async()=>{
    while(!stop){
      const sample=await source.next();
      assert(!sample.done,'Menu input reader ended');
      if(sample.value.disconnected){
        pending.length=0;previous=undefined;await sleep(8);continue;
      }
      const mask=sample.value.masks[side==='A'?0:1];
      const key=action(stage,mask&~(previous??mask),side,mask);
      previous=mask;
      if(key && pending.length<8)pending.push(key);
      await sleep(8);
    }
  })().catch(e=>{error=e;});
  return {
    take(next,ready){
      if(error)throw error;
      if(next!==stage){pending.length=0;stage=next;}
      return ready?(pending.shift()??0):0;
    },
    async close(){stop=true;await task;await source.return();}
  };
}

function view([word,sub,flags,extra,updates,,parked,header,p1,p2,member,leader,order],origin,route,mode='arcade'){
  const scene=word&65535;
  if(scene===0x308){
    if((flags&255)===1)return ['vote',(flags>>>8)&255,(flags>>>16)&255,flags>>>24,extra&255];
    if((sub&255)===1 && !(flags&255))return ['open'];
    return ['result'];
  }
  // The scene changes before the input tasks are running. A press during
  // that interval used to move the cursor on the faster PC only.
  if(scene===0x301)return [route==='member' && member===0x11?'member':'team'];
  if(scene===0x302){
    if(mode==='single')return ['order-confirmed'];
    if(mode==='team' && route!=='rematch')return [(order&255)===4?'order':'team'];
    // The 4db6 REMATCH screen displays the previous order without taking input.
    if(route==='rematch')return [[4,5].includes((header>>>16)&255)?'order-confirmed':'team'];
    if(route!=='leader' && route!=='member')return ['team'];
    if(!(p1&2)||!(p2&2))return [(leader&255)===0x20?'leader':'team'];
    return [(order&255)===4?'order':'team'];
  }
  assert.equal(scene,0x303,'Unexpected rematch scene '+scene.toString(16));
  if(updates===origin)return ['map'];
  assert.equal(updates,origin+1,'Missed first neutral update');
  return [parked===1?'play':'map'];
}

function decide(display,keys,mode='arcade'){
  const routes=routesByMode[mode];
  assert(routes,'VS_MODE_INVALID');
  const [stage,a,b,lockA,lockB]=display;
  if(stage==='open'){
    assert(keys.length===2 && keys.every(k=>Number.isSafeInteger(k) && k>=0 &&
      k<=resultActions && (k&resultActions)===k),'Invalid opening action');
    return {logical:keys};
  }
  const allowed={vote:[0,1,2,nativeCircle],order:[0,0x100,0x200,0x400],
    member:[0,...directions,...attacks,...paletteKeys],leader:[0,...directions,256]};
  assert(keys.length===2 && keys.every(k=>allowed[stage]?.includes(k)),'Invalid menu input');
  if(stage!=='vote')return {logical:keys};
  const cursors=[a,b],locks=[lockA,lockB];
  assert(cursors.every(r=>Number.isInteger(r)&&r>=0&&r<routes.length) && locks.every(l=>l===0||l===1),'Unexpected result menu layout');
  const native=keys.map((k,i)=>locks[i]?0:k===1?0x10:k===2?0x40:k);
  if(native.every((k,i)=>locks[i]||k===nativeCircle)){
    // Same priority as the game's result handler. Changing members also
    // entails choosing leaders and order, changing leaders entails order.
    const choices=cursors.map(r=>routes[r]);
    const route=routes[Math.max(a,b)];
    return {native,choices,route,outcome:route==='exit'?'exit':'rematch'};
  }
  return {native};
}

// Release locally after each active port has polled the logical mailbox.
// Holding until the next peer exchange would make key repeats depend on RTT.
// 0x132ea0 discards logical L1. 0x132ecc queries held native 0x0400.
async function memberPulse(state,publish,keys,trace){
  if(!keys.some(k=>k&0x2000))return pulse(state,publish,keys,trace);
  const batch=[[16,0],[32,0],[36,0],[20,0],[24,0],[28,0]];
  for(let i=0;i<2;i++)for(let j=0;j<4;j++)
    batch.push([64+i*16+j*4,keys[i]&0x2000?0x400:0]);
  try{
    trace?.stage(5);await publish([...batch,[16,1]]);
    const first=await state(),deadline=performance.now()+2000;trace?.stage(6);
    for(;;){
      if((first[0]&65535)!==0x301||first[10]!==0x11)return;
      await sleep(3);
      const row=await state();
      if(row[0]!==first[0]||row[10]!==0x11)return;
      if(keys.every((k,i)=>!(k&0x2000)||row[13+i]!==first[13+i]))break;
      assert(performance.now()<deadline,'Member modifier poll stalled');
    }
    await pulse(state,publish,keys.map(k=>k&~0x2000),trace);
  }catch(e){trace?.fail(e);throw e;}finally{trace?.stage(9);
    await publish([[16,0],...batch.slice(6).map(([off])=>[off,0]),[404,0],[408,0]]);
  }
}
async function pulse(state,publish,keys,trace){
  const write=(a,b)=>publish([[404,a],[408,b]]);
  trace?.stage(7);await write(...keys);
  try{
    const start=await state();
    const deadline=performance.now()+2000;trace?.stage(8);
    for(;;){
      await sleep(4);
      const row=await state();
      if(row[0]!==start[0] || row[6]===1 || keys.every((key,i)=>!key || row[13+i]!==start[13+i]))return;
      assert(performance.now()<deadline,'Menu input reader stalled');
    }
  }catch(e){trace?.fail(e);throw e;}finally{trace?.stage(9);await write(0,0);}
}

async function play({sendPacket,diag,state,initial,link,publish,emit,clock,run,side,pid,game,mapIndex,releaseMap,introSignal,intro,prepareRematch,onFirst}){
  const decide=(display,keys)=>module.exports.decide(display,keys,run.vsMode);
  assert(process.env.KOFXI_LOCAL_INPUT && usesKeyboard(side),'Expected launcher profile');
  const input=stream.create(reader(side,pid),side),resolve=stream.pair();
  let firstFailure;
  let last=run.draw?'draw':'result',active='',tick=0,after=0;
  let mapAt,parkedAt,orderArmed=false;
  try{
    for(;;){
      let sample=await state();
      // The neutral exchange gives both ports time to poll. Keep the reader running.
      const guard=diag?.guard;
      const barrier=guard && tick===1;
      if(barrier)while(!guard.ready()){await sleep(4);sample=await state();}
      const display=view(sample,initial[4],run.route,run.vsMode);
      const stage=display[0];
      if(stage==='map' && run.barrier && !run.barrier.simple && !run.barrier.holds){
        const waiting=sample[mapIndex]>0;
        if(waiting)mapAt??=performance.now();
        display.push(waiting?'waiting':'loading');
      }
      if(stage==='play' && run.barrier)parkedAt??=performance.now();
      if(stage!==last){await emit(stage);last=stage;}
      
      const selection=['member','leader','order'].includes(stage);
      if(orderArmed&&stage!=='order')assert.fail('Order changed before neutral entry');
      if(orderArmed)input.check();
      const key=orderArmed?0:input.take(stage,stage===active && (selection||performance.now()>=after),run.m9Confirm===stage);
      const peers=await link.menuState((barrier?'choice-m10-ready-':'choice-m10-')+game+'-'+(++tick),
        barrier?[display,key,1]:[display,key]);
      if(barrier)guard.confirm(peers);
      if(guard&&tick===1&&(!Array.isArray(peers)||peers.length!==2||
         !peers.every(v=>Array.isArray(v)&&v.length===2&&v[1]===0)))guard.stop(14,'first exchange not neutral');
      const same=peers.every(([v])=>JSON.stringify(v)===JSON.stringify(display));
      active=same?stage:'';
      if(same&&['leader','order'].includes(stage)&&run.vsMode==='arcade'&&!run.m9Slots){
        const colors=(()=>{const module={exports:{}};
'use strict';
// QR Arcade VS only. Selection slots, in team order (not battle order).
// Do not change the battle digest. Call only at an agreed menu boundary.
const assert = require('node:assert/strict');
const addresses = Object.freeze([0x9bdb50,0x9bdd98].flatMap(
  base => [0,1,2].map(i => base + 0x150 + 0x20*i)));

function size6(items) {
  assert(Array.isArray(items) && items.length === 6, 'Expected six QR slots');
}

function decode(words) {
  size6(words);
  return Array.from(words, w => {
    assert(Number.isInteger(w) && w >= 0 && w <= 0xffffffff, 'Bad QR slot word');
    // +0x153 is unrelated. Keep unset/transient bytes visible for diagnostics.
    return [w & 255, (w >>> 8) & 255, (w >>> 16) & 255];
  });
}

async function read(sendPacket) {
  const request = Buffer.alloc(5*addresses.length);
  addresses.forEach((addr,i) => {
    request[i*5] = 2; // Read32 only, one PINE packet
    request.writeUInt32LE(addr,i*5+1);
  });
  const b = await sendPacket(request);
  assert(Buffer.isBuffer(b) && b.length === 4*addresses.length, 'Bad QR slot response');
  return decode(addresses.map((_,i) => b.readUInt32LE(i*4)));
}

// Validate *completed* selections at leader/order entry. Never guess colors
// from buttons: the game can resolve a collision by changing the palette.
// Preserve the caller's existing verifySelection, role and order checks.
function verify(rows, members) {
  size6(rows);
  if (members !== undefined) size6(members);
  return Array.from(rows, (row,i) => {
    assert(Array.isArray(row) && row.length === 3, 'Bad QR slot '+i);
    const [id,color,copy] = row;
    assert(Number.isInteger(id) && ((id>=0 && id<=37) || (id>=41 && id<=47)), 'Invalid QR fighter '+i);
    if (members !== undefined) assert.equal(id,members[i],'QR member mismatch '+i);
    assert(Number.isInteger(color) && color>=0 && color<12, 'Invalid QR Arcade palette '+i);
    assert.equal(copy,color,'QR palette copy mismatch '+i);
    return color;
  });
}

function compare(left,right,members) {
  const colors = verify(left,members);
  verify(right,members);
  assert.deepEqual(left,right,'QR member/color mismatch');
  return colors;
}

module.exports = {addresses,decode,read,verify,compare};

return module.exports;})();
        const rows=await colors.read(sendPacket);
        colors.verify(rows);
        await link.agree('m9-leader-colors-'+game,rows);
        run.m9Slots=rows;
      }
      if(same && stage==='map' && display[1]==='waiting'){
        await releaseMap();
        run.barrier.mapWaitMs=performance.now()-mapAt;
      }
      if(stage==='play' && run.barrier){
        run.barrier.introWaitMs=performance.now()-parkedAt;
        await intro.poll(parkedAt,introSignal);
      }
      if(same && stage==='play'){
        assert.equal(run.outcome,game===0?'start':'rematch');
        run.firstNeutralUpdate=true;
        return run.outcome;
      }
      let batch=resolve(stage,peers.map(p=>p[1]),same);
      if(same&&(stage==='leader'||stage==='order')){
        assert(batch.length===0,'Slot input before neutral entry');
        orderArmed=false;
        await selectSlots({stage,side,game,tick,input,resolve,link,sendPacket,state,publish,
          onExit:row=>{
            if(stage==='leader'&&view(row,initial[4],run.route,run.vsMode)[0]==='order'){
              assert.equal(input.take('order',false),0);
              orderArmed=true;
            }
          },
          active:row=>view(row,initial[4],run.route,run.vsMode)[0]===stage,run,assert,sleep});
        active='';run.m9Confirm=null;
        continue;
      }
      const independent=async seed=>{
        const alive=async()=>view(await state(),initial[4],run.route,run.vsMode)[0]===stage;
        const move=async keys=>{
          assert(await alive(),'Selection changed before direction');
          const traceMove=diag?.begin(keys);
          run.inputs.push({stage,keys,display,t:await clock(),direction:true});
          await memberPulse(state,publish,keys,traceMove);
          traceMove?.stage(10);
          // Require a neutral poll before another edge, even in one TCP batch.
          const start=await state(),deadline=performance.now()+2000;
          while(view(start,initial[4],run.route,run.vsMode)[0]===stage){
            await sleep(2);
            const row=await state();
            if(view(row,initial[4],run.route,run.vsMode)[0]!==stage||
               keys.every((key,i)=>!key||row[13+i]!==start[13+i]))break;
            assert(performance.now()<deadline,'Menu neutral poll stalled');
          }
        };
        return (async function directionWindow({input,resolve,link,stage,tick,game,side,move,alive,sleep,assert,seed=[]}){
 const local=side==='A'?0:1,remote=1-local;
 const pipe=link.menuDuplex('dir-'+game+'-'+tick);
 const queue=[[],[]],count=[0,0],last=[0,0],sealed=[false,false];
 for(const row of seed)row.forEach((code,i)=>{
   assert(Number.isInteger(code)&&code>=0&&code<=15&&queue[i].length<8);
   if(code)queue[i].push({code,at:performance.now()});
 });
 let ended=false,peerEnd=false,error;
 function accept(port,packet){
   assert(!sealed[port]&&Array.isArray(packet)&&packet[1]===stage,'Unexpected direction packet');
   const actions=resolve.one(stage,packet,port);
   last[port]=packet[0];
   const pending=queue[port];
   for(const code of actions){
     assert(pending.length<8,'MENU_STREAM_OVERFLOW');
     pending.push({code,at:performance.now()});
     if(code&0xf00)sealed[port]=true;
   }
 }
 const receiver=(async()=>{
   for(;;){
     const packet=await pipe.receive();
     if(packet===null){peerEnd=true;return;}
     accept(remote,packet);
   }
 })().catch(e=>{error=e});
 function direction(q){
   const item=q[0];
   if(!item||!(item.code&15))return 0;
   assert(performance.now()-item.at<17*1001/60,'MENU_STREAM_STALE');
   const key=item.code&15;
   item.code&=~15;
   if(!item.code)q.shift();
   return key;
 }
 let at=performance.now(),heartbeat=at,closing=0;
 for(;;){
   if(error)throw error;
   if(!ended){
     // Flush already sampled edges before sealing in response to a peer.
     if(input.due()||performance.now()-heartbeat>=500){
       heartbeat=performance.now();
       const packet=input.take(stage,true,true);
       accept(local,packet);
       pipe.send(packet);
     }else input.check();
     if(peerEnd||sealed.some(Boolean)||performance.now()-at>50){
       const exit=peerEnd||sealed.some(Boolean)||!await alive();
       at=performance.now();
       if(exit){pipe.send(null);ended=true;closing=performance.now();}
     }
   }
   if(ended&&!peerEnd)assert(performance.now()-closing<2000,'Direction close stalled');
   const keys=queue.map(direction);
   if(keys.some(Boolean)){
     await move(keys);
     keys.forEach((v,i)=>{if(v)count[i]++});
   }else if(peerEnd&&ended)break;
   else await sleep(2);
 }
 await receiver;
 pipe.close();
 const tail=Array.from({length:Math.max(...queue.map(q=>q.length))},(_,i)=>queue.map(q=>q[i]?.code??0));
 if(tail.length&&tail[0].some(k=>k&0xf00))Object.defineProperty(tail,'proof',{value:[last,count,tail.map(r=>r.slice())]});
 else await link.agree('dir-end-'+game+'-'+tick,[last,count,tail]);
 return tail;
})({input,resolve,link,stage,tick,game,side,move,alive,sleep,assert,seed});
      };
      if(same&&stage==='member'&&tick>=2&&!batch.length&&peers.every(p=>Array.isArray(p[1]))){batch=await independent([]);}
      if(batch.proof&&run.vsMode!=='arcade')await link.agree('dir-end-'+game+'-'+tick,batch.proof);
      const expand=keys=>stage==='member'?(function split(keys){
 const mixed=keys.map(k=>Boolean((k&15)&&(k&0xf00)));
 if(!mixed.some(Boolean))return [keys];
 const confirm=keys.map((k,i)=>mixed[i]?k&~15:0);
 Object.defineProperty(confirm,'afterDirection',{value:true});
 return [keys.map((k,i)=>mixed[i]?k&15:k),confirm];
})(keys):[keys];
      const steps=batch.flatMap(expand);
      for(let index=0;index<steps.length;index++){const keys=steps[index];
      if(same && (!run.outcome || ['member','leader','order'].includes(stage)) && keys.some(Boolean)){
        const step=selection?{logical:keys}:decide(display,keys);
        if(selection){
          const current=await state();
          const ready=view(current,initial[4],run.route,run.vsMode)[0]===stage;
          // The previous action could have committed the last slot. Both
          // participants must abandon the same suffix, including at a fade.
          const extend=(exchange,slot)=>{
            const following=exchange.map((item,i)=>item[slot]===null?[]:resolve.one(stage,item[slot],i));
            if(!exchange.every(item=>item[1]))return false;
            const afterCount=Math.max(...following.map(v=>v.length));
            for(let n=0;n<afterCount;n++){
              const next=expand(following.map(v=>v[n]??0));
              assert(steps.length-index-1+next.length<=8,'MENU_STREAM_OVERFLOW');
              steps.push(...next);
            }
            return true;
          };
          const confirming=stage==='member'&&keys.some(k=>k&0xf00)&&run.vsMode==='arcade';
          const lockNeeded=index>0||steps.length>1||run.m9Confirm===stage;
          if(!confirming&&lockNeeded){
            const withCarry=stage==='member'&&run.vsMode==='arcade';
            const extra=withCarry&&ready&&input.due()?input.take(stage,true,true):null;
            const locks=await link.menuState('m9-consume-'+game+'-'+tick+'-'+index,withCarry?[stage,ready,extra]:[stage,ready]);
            assert(Array.isArray(locks)&&locks.length===2&&locks.every(v=>
              Array.isArray(v)&&v.length===(withCarry?3:2)&&v[0]===stage&&typeof v[1]==='boolean'&&(!withCarry||v[1]||v[2]===null)));
            if(withCarry?!extend(locks,2):!locks.every(v=>v[1]))break;
            if(withCarry&&steps.slice(index).every(row=>row.every(k=>!(k&0xf00)))){
              batch=await independent(steps.slice(index));
              steps.splice(index,steps.length-index,...batch.flatMap(expand));
              index--;
              continue;
            }
          }else if(!lockNeeded)assert(ready,'Selection changed before input');
          if(confirming){
            let proof=null;
            if(ready){
            const cursor=(()=>{const module={exports:{}};
              'use strict';
// M9H QR Arcade VS. Read-only, one PINE packet. No raw input, no I/O on import.
const assert = require('node:assert/strict');
const table = 0x35c550, count = 48, stride = 10;
const teams = [0x9bdb50,0x9bdd98];
const state = Object.freeze([
  0x9bdab0,0x415958,0x4159a0,0x415998,0x3a69ac,0x3a69b0,
  ...teams.flatMap(t => [t+0x150,t+0x170,t+0x190])
]);
// Read aligned words for the entire table, including odd-indexed entries.
// Never form a guest address from a cursor or read the next entry as a sentinel.
const grid = Array.from({length:count*stride/4},(_,i)=>table+i*4);
const addresses = Object.freeze([...grid,...state,...state]);
const packet = Buffer.alloc(addresses.length*5);
addresses.forEach((a,i)=>{packet[i*5]=2;packet.writeUInt32LE(a,i*5+1);});

function decode(b) {
  assert(Buffer.isBuffer(b) && b.length===addresses.length*4,'Invalid QR cursor reply');
  const at=grid.length*4, end=at+state.length*4;
  const stable=b.subarray(at,end).equals(b.subarray(end));
  const scene=b.readUInt16LE(end),phase=b.readUInt32LE(end+4);
  const ports=[0,1].map(i=>{
    const id=b[end+8+i],mode=b[end+12+i],poll=b.readUInt32LE(end+16+4*i);
    const selected=[0,1,2].map(j=>b[end+24+12*i+4*j]);
    const index=id*stride;
    const valid=scene===0x301 && phase===0x11 && id<count;
    const x=valid?b.readInt16LE(index+2):null;
    const y=valid?b.readInt16LE(index+4):null;
    return {id,x,y,mode,poll,selected};
  });
  return {scene,phase,ports,stable};
}
async function read(sendPacket) {
  return decode(await sendPacket(Buffer.from(packet)));
}

// Optional diagnostic, not a poll-loop dependency. QR allocates the two CTRL
// tasks in list 12. A different list layout is not a reason to scan EE RAM.
const head=0x9b0030;
function checkTask(t){
  assert(t>=0x9b0be0 && t<0x9b0be0+256*0x34 && (t-0x9b0be0)%0x34===0,'Unexpected QR task address');
}
function taskWords(t) {
  checkTask(t);
  return [4,8,16,20,24,32,36,40].map(off=>t+off);
}
function checkMeta([group,fn,ptr,next,prev,name,mid,last],port,previous) {
  assert(group===12 && fn===0x1325d0 && prev===previous &&
    (name>>>16)===0x5031+port && mid===0x52544320 && (last&65535)===0x4c,
    'Expected QR player CTRL task');
  // Work area allocated by the game at 0x156070 from the pool at 0x92f7c0.
  assert(ptr%4===0 && ptr>=0x92f7c8 && ptr+28<=0x92f7c0+0x80808,'Unexpected QR CTRL area');
  return {ptr,next};
}
async function words(sendPacket,list) {
  const q=Buffer.alloc(list.length*5);
  list.forEach((addr,i)=>{q[i*5]=2;q.writeUInt32LE(addr,i*5+1);});
  const b=await sendPacket(q);
  assert(Buffer.isBuffer(b)&&b.length===list.length*4,'Invalid QR CTRL response');
  return list.map((_,i)=>b.readUInt32LE(4*i));
}
async function readTasks(sendPacket){
  const [scene,phase,a]=await words(sendPacket,[state[0],state[1],head]);
  if((scene&65535)!==0x301 || phase!==0x11)return null;
  const ma=await words(sendPacket,taskWords(a)), left=checkMeta(ma,0,0);
  const b=left.next, mb=await words(sendPacket,taskWords(b)),right=checkMeta(mb,1,a);
  assert(a!==b && Math.abs(left.ptr-right.ptr)>=28,'Overlapping QR cursor tasks');
  const guard=[state[0],state[1],head,...taskWords(a),...taskWords(b)];
  const proof=[scene,phase,a,...ma,...mb];
  const fields=[left,right].flatMap(({ptr})=>[ptr,ptr+4,ptr+12,ptr+20]);
  const row=await words(sendPacket,[...guard,...fields,...fields,...guard]);
  if(!proof.every((v,i)=>row[i]===v && row[row.length-proof.length+i]===v))return null;
  const data=row.slice(guard.length,guard.length+8);
  if(!data.every((v,i)=>row[guard.length+8+i]===v))return null;
  return [0,1].map(i=>{
    const [port,status,preview,xy]=data.slice(i*4,i*4+4);
    assert(port===i,'QR cursor port mismatch');
    return {id:status&65535,count:status>>>16,mode:preview&255,preview:(preview>>>8)&255,
      x:(xy<<16)>>16,y:xy>>16};
  });
}
module.exports={read,decode,addresses,readTasks};

              return module.exports;
            })();
            const until=performance.now()+2000;
            let snap;
            do{
              snap=await cursor.read(sendPacket);
              assert(performance.now()<until,'Cursor read stalled');
            }while(!snap.stable);
            assert(snap.scene===769&&snap.phase===17&&snap.ports.every(p=>p.id<48),'Cursor left member screen');
            proof=[batch.proof??null,snap.ports.map(p=>[p.id,...p.selected]),keys];
            }
            const carry=ready&&input.due()?input.take(stage,true,true):null;
            const commits=await link.menuState('m10-split-'+game+'-'+tick+'-'+index,[stage,ready,proof,carry]);
            assert(Array.isArray(commits)&&commits.length===2);
            for(const item of commits){
              assert(Array.isArray(item)&&item.length===4&&item[0]===stage&&typeof item[1]==='boolean');
              if(!item[1])assert(lockNeeded&&item[2]===null&&item[3]===null,'Unexpected transition');
              else if(ready)assert.deepEqual(item[2],proof,'Cursor or confirmation mismatch');
            }
            if(!extend(commits,3))break;
          }
          run.m9Confirm=keys.some(k=>k&0xf00)?stage:null;
        }
        const trace=stage==='member'?diag?.begin(step.logical):undefined;

        run.inputs.push({stage,keys,display,t:await clock()});
        if(step.outcome){
          await link.agree('manual-decision-'+game,step.choices);
          run.choices=step.choices;
          run.route=step.route;
          run.outcome=step.outcome;
          // Do not load the offline main menu. Normal session cleanup closes
          // both clients once both players have explicitly committed.
          if(run.outcome==='exit')return run.outcome;
          await prepareRematch?.();
        }
        if(step.logical){
          await (stage==='member'?memberPulse:pulse)(state,publish,step.logical,trace);trace?.stage(10);
        }else{
          const [p1,p2]=step.native;
          await publish([[32,0],[36,0],[20,0],[24,3],[28,3],[76,p1],[92,p2],[16,1]]);
        }
        if(!selection)after=performance.now()+55;
        else {
          // Require a neutral poll before another edge, even in one TCP batch.
          const start=await state(),deadline=performance.now()+2000;
          while(view(start,initial[4],run.route,run.vsMode)[0]===stage){
            await sleep(2);
            const row=await state();
            if(view(row,initial[4],run.route,run.vsMode)[0]!==stage||
               keys.every((key,i)=>!key||row[13+i]!==start[13+i]))break;
            assert(performance.now()<deadline,'Menu neutral poll stalled');
          }
        }
      }
      }
      await sleep(selection?2:12);
    }
  }catch(e){firstFailure=e;onFirst?.(e);diag?.fail(e);throw e;}finally{await (async function finish(primary, steps) {
  let first=primary;
  for(const [phase,close] of steps){
    try { await close(); }
    catch(error) {
      if(!first)first=error;
      if(first && typeof first==='object' && Object.isExtensible(first))
        (first.closeFailures??=[]).push(phase);
    }
  }
  if(!primary && first)throw first;
})(firstFailure,[['menu-reader',()=>input.close()]]);}
}
async function selectSlots({stage,side,game,tick,input,resolve,link,sendPacket,state,publish,active,onExit,run,assert,sleep,now=()=>performance.now()}){
  const leader=stage==='leader',local=side==='A'?0:1;
  assert(leader||stage==='order');
  const tag='slots-'+stage+'-'+game+'-'+tick,pipe=link.menuDuplex(tag);
  const q=[[],[]],sent=[[],[]],selection=[[],[]],locks=[false,false];
  const log=run.slotEvents??=[],next=[0,0],last=[null,null];
  let ended=false,error,closedAt,beat=now();
  function accept(i,p){
    assert(Array.isArray(p)&&p[1]===stage);
    const a=resolve.one(stage,p,i);
    for(const {code,stamp,id} of a){
      assert(Number.isInteger(code)&&code>0);
      if(leader)assert([1,2,256].includes(code));
      else assert((code&0x700)===code);
      assert(q[i].length<8,'MENU_STREAM_OVERFLOW');
      q[i].push({code,stamp,id,at:now()});
    }
  }
  const receiver=(async()=>{
    for(;;){
      const p=await pipe.receive();
      if(p===null){ended=true;closedAt=now();return;}
      accept(1-local,p);
    }
  })().catch(e=>{error=e});
  function check(){
    if(error)throw error;
    input.check();
    if(ended)assert(now()-closedAt<2000,'Selection peer transition stalled');
  }
  function pick(i,time){
    const e=q[i][0];
    if(!e)return 0;
    if(committed[i]&&locks[i]){q[i].shift();return 0;}
    if(!(time-e.at<17*1001/60))throw Object.assign(Error('MENU_STREAM_STALE'),{code:'MENU_STREAM_STALE',
      stale:[leader?2:3,i===local?2:3,Math.round((time-e.at)*1000),q[i].length]});
    if(locks[i]){q[i].shift();return 0;} // The game has finished this port.
    // Preserve the observed edge spacing when TCP delivers a burst.
    if(last[i]!==null&&time<next[i]+Math.min(2*1000/59.94,(e.stamp-last[i])/1000))return 0;
    q[i].shift();
    last[i]=e.stamp;next[i]=time;
    sent[i].push(e.id);
    if(leader)return e.code;
    const slot=[0,1,2].find(n=>(e.code&(256<<n))&&!selection[i].includes(n));
    if(slot===undefined)return 0;
    return 256<<slot;
  }
  const clear=()=>publish([[404,0],[408,0]]);
  // Drive each port independently. One press poll plus one neutral poll per tap.
  const port=[null,null],committed=[false,false];
  // Local evidence only. Use the QR task table and the known bounded work pool.
  // Missing or changing task metadata means no cursor measurement.
  async function words(addresses){
    const req=Buffer.alloc(5*addresses.length);
    addresses.forEach((a,i)=>{req[i*5]=2;req.writeUInt32LE(a,i*5+1)});
    const b=await sendPacket(req);assert.equal(b.length,4*addresses.length);
    return addresses.map((_,i)=>b.readUInt32LE(i*4));
  }
  const tasks=[];
  if(leader){
    const table=Array.from({length:256},(_,i)=>0x9b0be0+52*i);
    const fn=await words(table.map(a=>a+8));
    const matches=table.filter((_,i)=>fn[i]===0x137710);
    if(matches.length===2){
      const ptr=await words(matches.map(a=>a+16));
      if(ptr[0]!==ptr[1]&&ptr.every(n=>!(n%4)&&n>=0x92f7c8&&n+4<=0x92f7c0+0x80808))
        matches.forEach((a,i)=>tasks.push([a+8,a+16,ptr[i],a+8,a+16]));
    }
  }
  async function cursor(){
    if(!tasks.length)return null;
    const v=await words(tasks.flat()),out=[null,null];
    for(let i=0;i<2;i++){
      const [fn,ptr,work,f2,p2]=v.slice(5*i,5*i+5),id=work&255,x=work>>>8&255;
      if(fn===0x137710&&f2===fn&&ptr===tasks[i][2]&&p2===ptr&&id<2&&x<3)out[id]=x;
    }
    return out;
  }
  const initialCursor=await cursor();
  async function snapshot(){
    const req=Buffer.alloc(20);
    [0x9bdb50,0x9bdd98,0x9bdb78,0x9bddc0].forEach((addr,i)=>{req[5*i]=2;req.writeUInt32LE(addr,5*i+1)});
    const b=await sendPacket(req);assert.equal(b.length,16);
    return leader?[b[1],b[5]]:[Array.from(b.subarray(8,11)),Array.from(b.subarray(12,15))];
  }
  let row=await state();
  try{
    while(active(row)){
      check();
      if(input.due()||now()-beat>=500){
        const p=input.take(stage,true,true);
        accept(local,p);pipe.send(p);beat=now();
      }
      const writes=[],t=now();
      for(let i=0;i<2;i++){
        locks[i]=leader?!!(row[8+i]&2):selection[i].length===3;
        if(committed[i])assert(locks[i],'Selection lock reverted');
        const current=port[i];
        if(current){
          assert(t<current.until,'Menu input poll stalled');
          if(row[13+i]===current.base&&!(leader&&locks[i]))continue;
          if(current.key){
            current.entry.poll=t;
            current.entry.after=row[13+i];
            if(leader&&!current.confirm)current.entry.cursor=(await cursor())?.[i]??null;
            current.key=0;
            writes.push([404+4*i,0]);
            continue;
          }
          if(current.confirm){
            if(leader&&!locks[i])continue;
            const value=(await snapshot())[i];
            if(!leader){
              const pos=selection[i].length;
              if(value[pos]!==current.slot)continue;
              selection[i].push(current.slot);
              locks[i]=selection[i].length===3;
            }
            if(leader)assert(Number.isInteger(value)&&value>=0&&value<3,'Invalid locked leader');
            if(leader||selection[i].length===3)committed[i]=true;
            current.entry.confirmed=now();current.entry.value=value;
          }
          port[i]=null;
        }
        const key=pick(i,now());
        if(!key)continue;
        const entry={stage,i,key,t,edge:last[i],before:row[13+i]};
        log.push(entry);
        port[i]={key,entry,confirm:!!(key&0xf00),slot:[256,512,1024].indexOf(key)};
        writes.push([404+4*i,key]);
      }
      if(writes.length){
        await publish(writes);
        // Establish the poll baseline *after* the write. A poll racing
        // ahead of the PINE write must never count as consumption.
        row=await state();
        for(const [off] of writes){
          const i=(off-404)/4;
          port[i].base=row[13+i];port[i].until=now()+2000;
        }
      }else{
        await sleep(2);
        row=await state();
      }
    }
    onExit?.(row);
  }finally{await clear();}
  pipe.send(null);
  const deadline=now()+2000;
  while(!ended){check();assert(now()<deadline,'Selection close stalled');await sleep(2);}
  await receiver;check();pipe.close();
  // Do not use the input poll as proof that the game accepted a choice.
  const proof=await snapshot();
  for(let i=0;i<2;i++)if(port[i]?.confirm){
    port[i].entry.confirmed=now();port[i].entry.value=proof[i];
  }
  if(leader)assert(proof.every(n=>n<=2),'Invalid leader');
  else proof.forEach((order,i)=>{
    assert.deepEqual([...order].sort(),[0,1,2]);
    if(port[i]?.confirm)selection[i].push(port[i].slot);
    assert.deepEqual(order.slice(0,selection[i].length),selection[i],'Order not consumed');
  });
  await link.agree(tag+'-final',[sent,proof]);
  (run.slotProof??=[]).push({stage,initialCursor,proof});
}
module.exports={play,action,decide,view,capture};
