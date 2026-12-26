const assert=require('node:assert/strict');

// The two PRNG words are little-endian. Only recognize a short forward
// trajectory from the previous confirmed result, never an arbitrary seed.
function distance(start,end){
  for(const words of [start,end]){
    assert(Array.isArray(words) && words.length===3 &&
      words.every(v=>Number.isInteger(v) && v>=0 && v<=0xffffffff),'Malformed RNG state');
  }
  assert.equal(end[0],start[0],'RNG owner changed');
  const value=r=>BigInt(r[1])+(BigInt(r[2])<<32n);
  const target=value(end);
  let current=value(start);
  for(let n=0;n<=4096;n++){
    if(current===target)return n;
    current=BigInt.asUintN(64,current*6364136223846793005n+1n);
  }
  throw Error('Unrecognized rematch RNG sequence');
}

async function synchronize({origin,state,link,side,read,sendPacket,previous,route,game}){
  assert.equal(state.frame,0);
  assert.equal(state.scene,0x303);
  assert.deepEqual(state.masks,[0,0]);
  const {rng,...battle}=state;
  const steps=distance(origin,rng);
  const peers=await link.menuState('rematch-neutral-v1',{battle,rng,steps});
  assert.equal(peers.length,2);
  for(const p of peers){
    assert.deepEqual(p.battle,battle,'Rematch order or battle state differs');
    assert.equal(p.steps,distance(origin,p.rng));
  }
  assert.deepEqual(peers[side==='A'?0:1].rng,rng);
  const [a,b]=peers;
  // A timeout followed by the native REMATCH path reproduced a divergence
  // at frame 91 even with identical neutral rows after PRNG advancement.
  // Stop before changing either generator or accepting frame-one input.
  if(route==='rematch' && previous?.timer===0 && a.steps!==b.steps){
    throw Object.assign(Error('재대전 시작 중단 · 타임 오버 후 로딩 난수 불일치 · A '+a.steps+'회 / B '+b.steps+'회'),{
      reason:'rematch-rng',game,frame:0,
      transition:{route,origin,before:peers.map(p=>p.rng),steps:[a.steps,b.steps]}
    });
  }
  assert(Math.abs(a.steps-b.steps)<=64,'Rematch RNG gap exceeds guard');
  assert.equal(a.steps,b.steps,'Rematch RNG steps differ');
  assert.deepEqual(a.rng,b.rng,'Rematch RNG mismatch');
  const target=a;
  return {before:peers.map(p=>p.rng),steps:peers.map(p=>p.steps),target:target.rng,advanced:target.steps-steps};
}
module.exports={distance,synchronize};
