'use strict';
const assert=require('node:assert/strict');

// QR Arcade VS reads the unlock word on entry, then uses its menu copy.
// Bits 5/6 correspond to IDs 38/39. Keep all seven console fighters (7..13).
const unlock=0x9bec80, menu=0x415a98, override=0x9ba210;
const blocked=0x60, allowed=0x3fff & ~blocked;
async function restrict(read,sendPacket,mode){
  const vs=require('./vs-game.cjs');
  vs.actualMode(mode,await read(vs.modeAddress));
  assert.equal((await read(0x9bdab0))&65535,0x301,'Expected MEMBER SELECT');
  assert.equal((await read(override))&blocked,0,'Unexpected boss override');
  const writes=[];
  for(const address of [unlock,menu]){
    const word=(await read(address))&65535;
    assert(word===0x3fff || word===allowed,'Unexpected QR unlock mask');
    if(word===allowed)continue;
    const packet=Buffer.alloc(6);
    packet[0]=4; // Write8 only the low byte in the portable instance.
    packet.writeUInt32LE(address,1);
    packet[5]=allowed&255;
    writes.push(packet);
  }
  if(writes.length)await sendPacket(Buffer.concat(writes));
  for(const address of [unlock,menu])assert.equal((await read(address))&65535,allowed,'QR roster readback');
  return allowed;
}

function verifyMembers(members){
  for(const id of members)assert(Number.isInteger(id) && ((id>=0 && id<=37) || (id>=41 && id<=47)),
    '온라인 대전에서 허용되지 않은 캐릭터 ID '+id);
}
function verifySelection({members,leaders,order}){
  assert.equal(members.length,6);
  verifyMembers(members);
  for(const p of [0,1]){
    assert([0,1,2].includes(leaders[p]),'Invalid leader');
    assert.deepEqual([...order[p]].sort(),[0,1,2],'Invalid order');
  }
}
module.exports={restrict,verifySelection,verifyMembers};
