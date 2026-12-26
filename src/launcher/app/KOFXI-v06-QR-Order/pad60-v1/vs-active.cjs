'use strict';
// QR 0x130C10 / 0x130C68 / 0x130CA8. The restored scene has passed
// the menu-to-battle copy. Only Single populates the first-to threshold.
const assert=require('node:assert/strict');
const wire=require('./vs-room-v1.cjs');
const {ids}=require('./vs-game.cjs');
const types={arcade:0,single:1,team:2};

function plan(report){
  const {vsMode:mode,rules,loadType,signature}=report.battle;
  if(signature!==wire.signature(report.identity,{vsMode:mode,rules,loadType}))throw Error('VS_ROOM_INVALID');
  const indices=mode==='single'?[0,3,4]:[0,3];
  const target=indices.map(i=>rules[i]);
  const active=indices.map((_,i)=>0x92f35b+i);
  const addresses=[0x9e9780,0x9bdab0,0x9bdab1,0x92f35a,...indices.map(i=>0x9cb270+i),...active];
  const query=Buffer.alloc(5*addresses.length);
  addresses.forEach((addr,i)=>query.writeUInt32LE(addr,5*i+1)); // PINE Read8
  async function read(send,scene){
    const data=await send(query);
    assert.equal(data.length,addresses.length,'Short VS rule read');
    const [id,low,high,type]=data;
    if(id!==ids[mode] || (low|(high<<8))!==scene || type!==types[mode])throw Error('VS_MODE_MISMATCH');
    assert.deepEqual([...data.subarray(4,4+target.length)],target,'VS room options not applied');
    const values=[...data.subarray(4+target.length)];
    assert(values.every((v,i)=>v<=(i===2?2:1)),'Unexpected active VS layout');
    return values;
  }
  return {read,mode,target,active};
}
async function apply(send,report){
  assert(!report.activeEntry && report.battle.modeChecks?.length===0,'VS already started');
  const {read,mode,target,active}=plan(report);
  const before=await read(send,0x301);
  const writes=[];
  for(const [i,address] of active.entries()){
    if(before[i]===target[i])continue;
    const cmd=Buffer.alloc(6);
    cmd[0]=4; // PINE Write8
    cmd.writeUInt32LE(address,1);
    cmd[5]=target[i];
    writes.push(cmd);
  }
  if(writes.length)await send(Buffer.concat(writes));
  const after=await read(send,0x301);
  assert.deepEqual(after,target,'VS entry readback mismatch');
  report.activeEntry={mode,before,after,writes:writes.length};
  return report.activeEntry;
}
async function check(send,link,report,phase){
  const {read,mode,target}=plan(report);
  assert.equal(report.activeEntry?.mode,mode,'Missing VS entry');
  const prior=report.activeChecks??=[];
  assert.equal(phase,prior.length?'game-'+prior.length:'member','VS phase order');
  const values=await read(send,phase==='member'?0x301:0x303);
  assert.deepEqual(values,target,'VS active settings changed at '+phase);
  await link.agree('vs-active-v1-'+phase,[mode,...values]);
  prior.push({phase,values});
}
module.exports={apply,check};
