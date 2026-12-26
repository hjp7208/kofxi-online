'use strict';
const assert=require('node:assert/strict');

// A tied time-out in Arcade VS can bypass the result scene entirely.
// Consume the first confirmed member-select frame, never a predicted result.
function drawTransition(result,previousScore){
  return result.scene===0x301 && result.timer===0 &&
    result.score[0]===previousScore[0] && result.score[1]===previousScore[1];
}

const header=0x3a4240;
const records=[4,34];
function validateArcade(snapshot,game){
  assert(Buffer.isBuffer(snapshot)&&snapshot.length===64,'Invalid selection record');
  const h=snapshot.readUInt32LE();
  assert.equal(h,0x101,'Unexpected QR Arcade VS header '+h.toString(16));
  const {order,leaders}=game,members=game.initial.teams;
  assert.equal(order.length,2);
  assert.equal(leaders.length,2);
  require('./qr-roster.cjs').verifySelection({order,leaders,members});
  const flags=[];
  for(const [port,off] of records.entries()){
    assert.equal(snapshot[off+26],3,'Incomplete team');
    assert.equal(snapshot[off+24],leaders[port],'Leader mismatch');
    for(let i=0;i<3;i++){
      const slot=off+8*i;
      assert.equal(snapshot[slot],members[3*port+i],'Roster mismatch');
      assert(snapshot.subarray(slot,slot+3).equals(snapshot.subarray(slot+3,slot+6)),'Roster copy mismatch');
      assert.equal(snapshot[slot+6],order[port][i],'Order mismatch');
      assert.equal(snapshot[off+8*order[port][i]+7]&127,i,'Inverse order mismatch');
    }
    const flag=snapshot[off+25];
    assert((flag&1)||flag===2,'Unrecognized selection flags');
    flags.push(flag);
  }
  return flags;
}
function completionBytes(snapshot,game,route='rematch'){
  assert(route==='leader'||route==='rematch');
  const flags=validateArcade(snapshot,game);
  return route==='rematch'?records.filter((_,i)=>flags[i]===2).map(off=>off+25):[];
}
async function prepareRematch(sendPacket,link,game,mode,route='rematch'){
  assert(route==='rematch'||(mode==='arcade'&&route==='leader'));
  const request=Buffer.alloc(5*16);
  for(let i=0;i<16;i++){
    request[i*5]=2;
    request.writeUInt32LE(header+4*i,5*i+1);
  }
  const before=await sendPacket(request);
  const changes=mode==='arcade'?completionBytes(before,game,route):require('./vs-game.cjs').snapshot(mode,before,game);
  await link.agree('qr-rematch-snapshot',before.toString('hex'));
  if(changes.length){
    const expected=Buffer.from(before);
    const writes=Buffer.alloc(6*changes.length);
    for(const [i,off] of changes.entries()){
      writes[6*i]=4; // PINE Write8, local snapshot only
      writes.writeUInt32LE(header+off,6*i+1);
      writes[6*i+5]=expected[off]|=1;
    }
    const after=await sendPacket(Buffer.concat([writes,request]));
    assert(after.equals(expected),'QR rematch snapshot readback failed');
    await link.agree('qr-rematch-ready',after.toString('hex'));
  }
  return {route,verified:true,before:records.map(off=>before[off+25]),repaired:changes.length};
}
module.exports={drawTransition,completionBytes,prepareRematch};
