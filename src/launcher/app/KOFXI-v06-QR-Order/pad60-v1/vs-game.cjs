'use strict';
const assert = require('node:assert/strict');
const wire = require('./vs-room-v1.cjs');
const modeAddress = 0x9e9780;
const ids = Object.freeze({arcade:1,team:5,single:3});
const teams = [0x9bdb50,0x9bdd98];

function actualMode(expected,word) {
  if (!Number.isInteger(word) || word<0 || word>0xffffffff) throw Error('VS_MODE_MISMATCH');
  const actual = wire.modes.find(name=>ids[name]===(word&255));
  if (!actual) throw Error('VS_MODE_MISMATCH');
  wire.readback(expected,actual);
  return actual;
}
async function check(read,link,battle,phase) {
  const checks=battle.modeChecks;
  if (!Array.isArray(checks) || phase!==(checks.length?'game-'+checks.length:'member'))
    throw Error('VS_ROOM_INVALID');
  const actual=actualMode(battle.vsMode,await read(modeAddress));
  await link.agree('vs-mode-'+phase,actual);
  checks.push({phase,actual});
}

// The first 29 columns and the Arcade digest are unchanged. For new modes the
// same PINE reply contains mode and slot counts on save, restore and replay.
function decoder(mode,decode) {
  if (mode==='arcade') return decode;
  return row=>{
    const vsMode=actualMode(mode,row[29]);
    const counts=row.slice(30,32).map(word=>(word>>>8)&255);
    assert.deepEqual(counts,mode==='single'?[1,1]:[3,3],'VS_MODE_MISMATCH');
    return {...decode(row),vsMode,counts};
  };
}

function verifySelection(mode,selection) {
  const roster=require('./qr-roster.cjs');
  if (mode==='arcade') return roster.verifySelection(selection);
  wire.mode(mode);
  const {members,leaders,order}=selection;
  assert.equal(members.length,6);
  assert.equal(order.length,2);
  assert.equal(leaders.length,2);
  for (const i of [0,1]) {
    const single=mode==='single';
    // A SINGLE player has one active slot. Never turn the two unused
    // records into fighters or test them for KO.
    roster.verifyMembers(members.slice(i*3,i*3+(single?1:3)));
    assert.deepEqual([...order[i]].sort(),single?[0]:[0,1,2],'VS_MODE_MISMATCH');
    assert(single ? [0,255].includes(leaders[i]) : leaders[i]===255,'VS_MODE_MISMATCH');
  }
}

function winner(result,before) {
  if (result.scene===0x301 && require('./qr-rematch.cjs').drawTransition(result,before)) return 'DRAW';
  assert.equal(result.scene,0x308,'Expected VS result');
  const [a,b]=result.score.map((value,i)=>value-before[i]);
  if (a===1 && b===0) return 'P1';
  if (b===1 && a===0) return 'P2';
  throw Error('VS_MODE_MISMATCH');
}

// Validate the native selection record before allowing REMATCH. The Arcade
// ORDER SELECT flag repair must not write into a Team or Single record.
function snapshot(mode,bytes,game) {
  const n=mode==='single'?1:3;
  assert.equal(bytes.length,64);
  actualMode(mode,bytes[0]);
  assert.equal(bytes[1],1,'Missing selection snapshot');
  assert.equal(bytes[2],0,'Pending rematch transition');
  assert.equal(bytes[3],mode==='single'?1:2,'VS_MODE_MISMATCH');
  for (const [p,off] of [4,34].entries()) {
    assert.equal(bytes[off+26],n,'Wrong participant count');
    assert.equal(bytes[off+24],game.leaders[p],'Leader mismatch');
    assert(bytes[off+25]&1,'Unconfirmed member record');
    for (let i=0;i<n;i++) {
      const slot=off+8*i;
      assert.equal(bytes[slot],game.initial.teams[p*3+i],'Roster mismatch');
      assert(bytes.subarray(slot,slot+3).equals(bytes.subarray(slot+3,slot+6)),'Roster copy mismatch');
      assert.equal(bytes[slot+6],game.order[p][i],'Order mismatch');
      assert.equal(bytes[off+8*game.order[p][i]+7]&127,i,'Inverse order mismatch');
    }
  }
  return [];
}

module.exports={ids,modeAddress,teams,actualMode,check,decoder,verifySelection,winner,snapshot};
