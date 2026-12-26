const assert=require('node:assert/strict');
// Use the next mailbox word after the two direction flags (+96/+100).
// Re-arming at a result must not write to the page containing the menu code.
const qr=process.env.KOFXI_QR==='1'?require('./qr-edition.cjs'):null;
const gateSite=qr?qr.relocate(0x3a61c8):0x3a61c8;
const targetWord=0x3a6980+104;
const jump=address=>0x08000000+(address>>>2);
const ins=(op,rs,rt,imm)=>((op<<26)|(rs<<21)|(rt<<16)|(imm&65535))>>>0;
function displaced(site){
  assert(qr,'QR loader required');
  return [qr.loaderWord(site),qr.loaderWord(site+4)];
}
function loaderGateFix(firstUpdate){
  // The clock helper returns a 25-bit game tick. Keep both timestamps in
  // guest time and correct only the decoder's private s0 baseline.
  const mem=0x43c0, gate=0x3a4400, decoder=qr?0x3a6500:0x3a4680;
  const sp=29,p=8,x=9,y=10,v=2;
  const hi=(r,n)=>ins(15,0,r,n),lw=(r,b,d)=>ins(35,b,r,d),sw=(r,b,d)=>ins(43,b,r,d);
  function assemble(build){
    const words=[],labels=new Map(),refs=[];
    const emit=(...w)=>words.push(...w);
    const branch=(op,a,b,label)=>{refs.push([words.length,label]);emit(ins(op,a,b,0),0)};
    build(emit,branch,name=>labels.set(name,words.length));
    for(const [i,label] of refs){assert.ok(labels.has(label));words[i]|=(labels.get(label)-i-1)&65535}
    return words.map(w=>w>>>0);
  }
  const inState7=(emit,branch,skip)=>{
    emit(hi(x,0x9c),ins(37,x,x,0xdab0),ins(9,0,y,0x308));branch(5,x,y,skip);
    emit(hi(x,0x9b),ins(36,x,x,0x4130),ins(9,0,y,7));branch(5,x,y,skip);
  };
  if(firstUpdate!==undefined){
    assert(Number.isInteger(firstUpdate)&&firstUpdate>0&&firstUpdate<=0xffffffff);
    const body=assemble((emit,branch,label)=>{
      emit(0x7faa0020,0x7fbf0030,hi(p,0x3a),ins(13,p,p,0x6980));
      emit(lw(x,p,0),ins(9,0,y,2));branch(5,x,y,'normal');
      // Mode 2 supplies neutral battle input but never waits during loading.
      emit(lw(x,p,76),lw(y,p,targetWord-0x3a6980));branch(5,x,y,'run');
      emit(ins(9,0,x,1),sw(x,p,0));
      label('normal');emit(jump(gateSite+16),0);
      label('run');emit(jump(gateSite+52),0);
    });
    return [{site:gateSite,addr:gate,orig:[0x7faa0020,0x7fbf0030],body}];
  }
  const gateBody=assemble((emit,branch,label)=>{
    // t0..t2 and ra have already been saved by the frame gate. The clock
    // also uses scalar HI/LO and the integer registers below.
    const keep=[1,2,3,4,5,6,7,11,12,13,14,15,16,17,18,24,25];
    const size=(keep.length+1)*16;
    emit(0x7faa0020,0x7fbf0030); // Displaced gate prologue, outside its live polling loop.
    inState7(emit,branch,'normal');
    emit(hi(p,0x3a),ins(13,p,p,0x6980),lw(x,p,0));branch(4,x,0,'normal');
    emit(lw(x,p,4),lw(y,p,8));branch(5,x,y,'normal');
    emit(ins(9,sp,sp,-size),...keep.map((r,i)=>ins(31,sp,r,i*16)),
      x<<11|16,y<<11|18,ins(63,sp,x,size-16),ins(63,sp,y,size-8));
    const clock=jump(0x19f600)+0x04000000;
    emit(clock,0,hi(p,0x3a),sw(v,p,mem),ins(13,p,p,0x6980),ins(9,0,x,1),sw(x,p,12));
    label('wait');
    emit(lw(x,p,0));branch(4,x,0,'exit');
    emit(lw(x,p,4),lw(y,p,8));branch(4,x,y,'wait');
    label('exit');
    emit(clock,0,hi(p,0x3a),lw(x,p,mem),v<<21|x<<16|x<<11|35,
      sw(x,p,mem+4),hi(y,0x9c),lw(y,y,0xda28),sw(y,p,mem+8),
      lw(y,p,0x6984),sw(y,p,mem+12),
      ins(55,sp,x,size-16),ins(55,sp,y,size-8),x<<21|17,y<<21|19,
      ...keep.map((r,i)=>ins(30,sp,r,i*16)),ins(9,sp,sp,size),
      ins(13,p,p,0x6980),jump(gateSite+52),0);
    label('normal');emit(jump(gateSite+8),0);
  });
  const decoderBody=assemble((emit,branch,label)=>{
    emit(...displaced(0x19952c),ins(9,sp,sp,-48),...[p,x,y].map((r,i)=>ins(31,sp,r,16*i)));
    inState7(emit,branch,'done');
    emit(hi(x,0x19),ins(13,x,x,0xbff4));branch(5,x,31,'done');
    emit(hi(p,0x3a),lw(x,p,mem+8));branch(5,x,16,'done');
    emit(lw(x,p,mem+12),lw(y,p,0x6984));branch(5,x,y,'done');
    emit(lw(x,p,mem+4),16<<21|x<<16|16<<11|33,
      16<<16|16<<11|7<<6,16<<16|16<<11|7<<6|2,
      lw(y,p,mem+16),ins(9,y,y,1),sw(y,p,mem+16));
    label('done');emit(...[p,x,y].map((r,i)=>ins(30,sp,r,16*i)),jump(0x199534),ins(9,sp,sp,48));
  });
  assert.ok(gate+4*gateBody.length<=(qr?0x3a4600:decoder) && decoder+4*decoderBody.length<=(qr?0x3a66e0:0x3a4800));
  return [{site:gateSite,addr:gate,orig:[0x7faa0020,0x7fbf0030],body:gateBody},
    {site:0x19952c,addr:decoder,orig:displaced(0x19952c),body:decoderBody}];
}

function memory(sendPacket){
  async function read(addresses){
    const b=Buffer.alloc(addresses.length*5);
    addresses.forEach((a,i)=>{b[i*5]=2;b.writeUInt32LE(a,i*5+1)});
    const r=await sendPacket(b);assert.equal(r.length,addresses.length*4);
    return addresses.map((_,i)=>r.readUInt32LE(i*4));
  }
  async function write(a,values){
    const b=Buffer.alloc(values.length*9);
    values.forEach((v,i)=>{b[9*i]=6;b.writeUInt32LE(a+4*i,9*i+1);b.writeUInt32LE(v,9*i+5)});
    return await sendPacket(b);
  }
  const range=(a,n)=>Array.from({length:n},(_,i)=>a+4*i);
  return {read,write,range};
}

let publishedLoaderPair=false;
module.exports=async function open(sendPacket,firstUpdate,manual=false){
  const {read,write,range}=memory(sendPacket);
  async function installLoaderGateFix(){
    for(const t of loaderGateFix(firstUpdate)){
      if(firstUpdate!==undefined){
        assert(t.addr+t.body.length*4<=targetWord);
        if((await read([t.site]))[0]===jump(t.addr)){
          assert.deepEqual(await read([t.site,t.site+4]),[jump(t.addr),0]);
          assert.deepEqual(await read(range(t.addr,t.body.length)),t.body);
          await write(targetWord,[firstUpdate]);
          return;
        }
        assert.deepEqual(await read([targetWord]),[0]);
      }
      const pair=process.env.U6_PAIR==='1';
      if(pair){
        assert(qr&&manual&&process.env.KOFXI_MEMBER_START==='1'&&firstUpdate===1&&
          t.site===0x3a71c8&&jump(t.addr)===0x080e9100&&!publishedLoaderPair,'Unexpected loader pair');
        assert.deepEqual(t.orig,[0x7faa0020,0x7fbf0030]);
      }
      assert.deepEqual(await read([t.site,t.site+4]),t.orig);
      assert.ok((await read(range(t.addr,t.body.length))).every(v=>v===0));
      if(firstUpdate!==undefined)await write(targetWord,[firstUpdate]);
      await write(t.addr,t.body);assert.deepEqual(await read(range(t.addr,t.body.length)),t.body);
      if(pair)publishedLoaderPair=true;
      const reply=await write(t.site,[jump(t.addr),0]);
      if(pair){
        assert(Buffer.isBuffer(reply)&&reply.length===0,'Loader pair response');
        assert.deepEqual(await read([t.site,t.site+4]),[jump(t.addr),0]);
      }
    }
  }
  if(manual){
    // Keep 4db6's mutual REMATCH shortcut and its interactive select routes intact.
    assert(firstUpdate!==undefined);
    assert.deepEqual(await read([0x19dd5c,0x3a3e0c,0x13a868]),
      [0x19dd5c,0x3a3e0c,0x13a868].map(qr.loaderWord),'Unexpected 4db6 order route');
  }
  await installLoaderGateFix();
};

// Stage 3 creates a temporary 100-particle layer during loading. Its
// recycled particles use the same RNG as the next stage initialization.
// The shorter SLPS-25660 load draws 332 preview updates before 0x1dc0388
// clears. During extra IO waits keep drawing the latest positions without
// advancing them. The loader, final initialization and battle run normally.
module.exports.alignPreview=async function alignPreview(sendPacket,normal=false){
  const {read,write,range}=memory(sendPacket);
  const site=0x153ee8,code=qr?0x3a6400:0x3a4500,count=qr?0x3a66e0:0x3a46d0;
  const original=displaced(site),entry=[jump(code),0];
  const words=[],branches=[],labels={};
  const emit=(...ops)=>words.push(...ops);
  const branch=(op,a,b,to)=>{branches.push([words.length,to]);emit(ins(op,a,b,0),0);};
  const v0=2,v1=3,previewUpdates=300;
  assert(qr,'QR loader required');
  // Only v0/v1 are scratch here. The displaced pair overwrites both.
  emit(ins(15,0,v0,0x93),ins(36,v0,v1,0xf340),ins(9,0,v0,3));
  branch(5,v1,v0,'normal');
  emit(ins(15,0,v0,0x1dc),ins(35,v0,v1,0x388),ins(9,0,v0,1));
  branch(5,v1,v0,'normal');
  emit(ins(15,0,v0,0x3a),ins(35,v0,v1,count),ins(11,v1,v0,previewUpdates));
  branch(4,v0,0,'draw');
  emit(ins(15,0,v0,0x3a),ins(9,v1,v1,1),ins(43,v0,v1,count));
  labels.normal=words.length;
  emit(original[0],jump(site+8),original[1]);
  labels.draw=words.length;
  emit(ins(15,0,v0,0x3a),ins(35,v0,v1,count+4),ins(9,v1,v1,1),
    ins(43,v0,v1,count+4),jump(0x154150),0);
  for(const [i,name] of branches)words[i]=(words[i]|((labels[name]-i-1)&65535))>>>0;
  assert.ok(code+words.length*4<=(qr?0x3a6500:0x3a4600));

  // Restore the verified exit sequence and execute its delay slot once.
  const end=0x320cec,expected=[...displaced(end),qr.loaderWord(end+8)];
  const redirect=[jump(code+words.length*4),0];
  const exitWords=[
    ins(15,0,v0,0x3a),ins(35,v0,v0,count),
    ins(4,v0,0,6),0, // inactive preview
    ins(11,v0,v0,previewUpdates),ins(4,v0,0,3),0,
    jump(0x320d34),0,
    ins(15,0,31,0x32),ins(13,31,31,0xcf8),expected[0],
    jump(0x1a58d0),expected[2]
  ];
  // Only the normal loading path owns the map barrier. Zero may
  // precede the first callback. Retry the native loader, never synthesize an update.
  if(normal){
    const complete=9;
    assert.equal(exitWords.length,14);
    exitWords[2]=ins(4,v0,0,exitWords.length-3);
    const otherwise=()=>exitWords.push(ins(5,v0,0,complete-exitWords.length-1),0);
    exitWords.push(ins(15,0,v0,0x93),ins(36,v0,v0,0xf340),ins(9,v0,v0,-3));
    otherwise();
    exitWords.push(ins(15,0,v0,0x1dc),ins(35,v0,v0,0x388),ins(9,v0,v0,-1));
    otherwise();
    exitWords.push(jump(0x320d34),0);
  }
  words.push(...exitWords);
  assert(code+words.length*4<=0x3a6500);
  const endSite=range(end,3);
  assert.deepEqual(await read([...endSite,0x320d34]),[...expected,qr.loaderWord(0x320d34)],'QR loader exit version');
  const body=range(code,words.length),stats=range(count,2);
  assert.deepEqual(await read([site-4,site,site+4,0x154150]),[qr.loaderWord(site-4),...original,qr.loaderWord(0x154150)],'Unexpected stage callback');
  assert((await read([...body,...stats])).every(v=>v===0),'Preview scratch area in use');
  await write(code,words);
  assert.deepEqual(await read(body),words);
  await write(site,entry);
  assert.deepEqual(await read([site,site+4]),entry);
  await write(end,redirect);
  const installed=[...redirect,expected[2]];
  assert.deepEqual(await read(endSite),installed);
  return async()=>{
    assert.deepEqual(await read(endSite),installed);
    assert.deepEqual(await read(body),words);
    await write(end,expected.slice(0,2));
    assert.deepEqual(await read(endSite),expected);
    assert.deepEqual(await read([site,site+4]),entry);
    await write(site,original);
    assert.deepEqual(await read([site,site+4]),original);
    const [updates,held]=await read(stats);
    await write(code,body.map(()=>0));
    await write(count,[0,0]);
    assert((await read([...body,...stats])).every(v=>v===0));
    assert(updates===previewUpdates||(updates===0&&held===0),'Incomplete Ice Festival preview');
    return {updates,held};
  };
};

// Temporary launcher-only map-entry barrier, used while parked at the order screen.
module.exports.armMap=async function armMap(sendPacket){
  const {read,write,range}=memory(sendPacket);
  const site=0x320ba4,code=0x3a4700,stats=0x3a47f0;
  const original=displaced(site),entry=[jump(code),0];
  // These preview scripts share the battle RNG. Keep the first normal
  // loader poll, then pause only background updates on extra barrier ticks.
  // The native draw path continues. Never clear a pause owned by the game.
  const released=stats+4,ownsPause=stats+8,stageId=0xf340,flags=0xf348;
  const pause=2,v0=2,v1=3,words=[],refs=[],labels={};
  const emit=(...ops)=>words.push(...ops);
  const branch=(op,label)=>{refs.push([words.length,label]);emit(ins(op,v1,0,0),0);};
  const scratch=()=>emit(ins(15,0,v0,0x3a));
  const stage=()=>emit(ins(15,0,v0,0x93));
  scratch();
  emit(ins(35,v0,v1,released));branch(5,'release');
  emit(ins(35,v0,v1,stats),ins(9,v1,v1,1),ins(43,v0,v1,stats));
  emit(ins(11,v1,v1,2));branch(5,'wait');
  stage();
  // IDs 0–1 (Ruins, Temple) and 4–7 (Beach through The Final Hall).
  // Leave Alley, Ice Festival's particle cap and IDs 8+ untouched.
  emit(ins(36,v0,v1,stageId),ins(11,v1,v1,2));branch(5,'pausePreview');
  emit(ins(36,v0,v1,stageId),ins(9,v1,v1,-4),ins(11,v1,v1,4));branch(4,'wait');
  labels.pausePreview=words.length;
  emit(ins(37,v0,v1,flags),ins(12,v1,v1,pause));branch(5,'wait');
  emit(ins(37,v0,v1,flags),ins(13,v1,v1,pause),ins(41,v0,v1,flags));
  scratch();
  emit(ins(9,0,v1,1),ins(43,v0,v1,ownsPause));
  labels.wait=words.length;
  emit(jump(0x320d34),0);
  labels.release=words.length;
  emit(ins(35,v0,v1,ownsPause));branch(4,'normal');
  stage();
  emit(ins(37,v0,v1,flags),ins(12,v1,v1,~pause),ins(41,v0,v1,flags));
  scratch();
  emit(ins(43,v0,0,ownsPause));
  labels.normal=words.length;
  emit(original[0],0,jump(site+8),0);
  for(const [i,name] of refs)words[i]=(words[i]|(labels[name]-i-1))>>>0;
  assert(code+words.length*4<=stats);
  const storage=[...range(code,words.length),stats,released,ownsPause];
  assert.deepEqual(await read([site,site+4]),original,'Map loader version');
  assert((await read(storage)).every(v=>v===0),'Map scratch in use');
  await write(code,words);
  assert.deepEqual(await read(range(code,words.length)),words);
  await write(site,entry);
  assert.deepEqual(await read([site,site+4]),entry);
  return {
    async release(){
      const [waited,ready]=await read([stats,released]);
      assert(waited>0&&!ready,'Map entry not waiting');
      await write(released,[1]);
      return waited;
    },
    async finish(){
      const [j,n,waited,ready,paused]=await read([site,site+4,stats,released,ownsPause]);
      assert.deepEqual([j,n],entry);assert(waited>0&&ready===1);
      assert.equal(paused,0,'Stage preview still paused by the map barrier');
      await write(site,original);
      assert.deepEqual(await read([site,site+4]),original);
      await write(code,words.map(()=>0));await write(stats,[0,0]);
      assert((await read(storage)).every(v=>v===0));
      return waited;
    }
  };
};
