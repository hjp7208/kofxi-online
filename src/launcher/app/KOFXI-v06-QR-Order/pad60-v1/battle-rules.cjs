'use strict';
const fs=require('node:fs');

const {setTimeout:sleep}=require('node:timers/promises');
const limits=[1,7,5,1,2,7,7,1,1,1,1];
const base=0x9cb270;
function validate(data){
  if(!Array.isArray(data)||data.length!==limits.length||
     !limits.every((max,i)=>Number.isInteger(data[i])&&data[i]>=0&&data[i]<=max))
    throw Error('BATTLE_RULES invalid');
  return [...data];
}
// Inserted into the candidate battle-rules module by session-profile.cjs.
const wire = require('./vs-room-v1.cjs');
const {isDeepStrictEqual} = require('node:util');

function requestRoom(side,request,installedCore,legacyCore) {
  const vsMode = wire.requestMode(side,request);
  if (typeof installedCore !== 'string' || !/^[a-f0-9]{64}$/.test(installedCore) ||
      installedCore === legacyCore) throw Error('VS_MODE_UNSUPPORTED');
  if (side === 'B') return null;
  if (Object.hasOwn(request,'loadType')) throw Error('VS_ROOM_INVALID');
  return wire.room({vsMode,rules:request.rules,loadType:request.localOptions?.[10]});
}

function proof(battle) {
  const {vsMode,rules,loadType,signature,checks,modeChecks} = battle;
  return {vsMode,rules,loadType,signature,checks,modeChecks};
}

function verifyBattle(report) {
  const battle = report.battle;
  if (!battle) throw Error('VS_ROOM_INVALID');
  const {vsMode,rules,loadType} = battle;
  const expected = wire.room({vsMode,rules,loadType});
  if (battle.signature !== wire.signature(report.identity,expected) ||
      !Array.isArray(report.games) || !report.games.length ||
      !Array.isArray(report.both) || report.both.length !== 2)
    throw Error('VS_ROOM_INVALID');
  const phases = ['member', ...report.games.map((_,i) => 'game-' + (i+1))];
  if (!isDeepStrictEqual(battle.checks, phases.map(phase => ({phase,actual:rules}))))
    throw Error('VS_ROOM_INVALID');
  if (!isDeepStrictEqual(battle.modeChecks, phases.map(phase => ({phase,actual:vsMode}))))
    throw Error('VS_MODE_MISMATCH');
  for (const peer of report.both) {
    if (!peer?.battle) throw Error('VS_ROOM_INVALID');
    if (peer.battle.vsMode !== vsMode || !isDeepStrictEqual(peer.battle.modeChecks,battle.modeChecks))
      throw Error('VS_MODE_MISMATCH');
    if (!isDeepStrictEqual(peer.battle,proof(battle))) throw Error('VS_ROOM_INVALID');
  }
}

async function negotiate(link,side,report) {
  if (report.battle) throw Error('VS_ROOM_INVALID');
  const host = side === 'A';
  const offer = host ? wire.room(JSON.parse(process.env.KOFXI_VS_ROOM)) : null;
  let pair;
  try {
    pair = await link.menuState('vs-room-v1',offer);
  } catch (error) {
    if (error.code === 'ERR_ASSERTION') throw Error('VS_ROOM_INVALID');
    throw error;
  }
  if (!Array.isArray(pair) || pair.length !== 2) throw Error('VS_ROOM_INVALID');
  if (pair[1] !== null) throw Error('VS_GUEST_OVERRIDE');
  const room = wire.room(pair[0]);
  if (host && !isDeepStrictEqual(room,offer)) throw Error('VS_ROOM_INVALID');
  const signature = wire.signature(report.identity,room);
  const file = process.env.KOFXI_ROOM_INPUT;
  const ready = file && file+'.ready';
  const locked = file && file+'.locked';
  if (file && (!require('node:path').isAbsolute(file) || fs.existsSync(ready) || fs.existsSync(locked) ||
      fs.statSync(file).size !== 0 || (!host && file !== process.env.KOFXI_APPROVAL)))
    throw Error('VS_ROOM_INVALID');
  if (!file && !host && fs.readFileSync(process.env.KOFXI_APPROVAL).length) throw Error('VS_ROOM_INVALID');
  console.log('KOFXI_UI '+JSON.stringify({type:'rules',...room}));
  // Keep the authenticated link active while either player is editing.
  // Only the readiness bits cross the wire. A disconnected peer still times out.
  async function both(phase,value) {
    const votes=await link.menuState(phase,value);
    if (!Array.isArray(votes) || votes.length!==2 || votes[host?0:1]!==value ||
        typeof votes[host?1:0]!=='boolean') throw Error('VS_ROOM_INVALID');
    return votes[0] && votes[1];
  }
  for (;;) {
    link.control?.check();
    let accepted;
    if (file) accepted=fs.existsSync(ready);
    else if (host) accepted=true;
    else {
      const approval=fs.readFileSync(process.env.KOFXI_APPROVAL);
      accepted=approval.length===1 && approval[0]===1;
      if (!accepted && approval.length) throw Error('VS_ROOM_INVALID');
    }
    if (await both('vs-ready-v1',accepted)) {
      // Either the UI withdraws its vote or the adapter claims it, never both.
      let claimed=true;
      if (file) {
        try { fs.renameSync(ready,locked); }
        catch (error) {
          if (error.code!=='ENOENT') throw error;
          claimed=false;
        }
      }
      if (await both('vs-ready-commit-v1',claimed)) break;
      if (file && claimed) fs.renameSync(locked,ready);
    }
    await sleep(300);
  }
  if (file) {
    if (fs.statSync(locked).size>8192) throw Error('VS_ROOM_INVALID');
    const p=JSON.parse(fs.readFileSync(locked,'utf8'));
    if (!p || typeof p.map !== 'string' || !/^ps2:[0-9,]{1,96}$/.test(p.map) ||
        !Number.isInteger(p.slot) || p.slot < -1 || p.slot > 15 ||
        typeof p.id !== 'string' || p.id.length > 512 || (p.slot < 0) !== (p.id === '') ||
        !Number.isInteger(p.zone) || p.zone < 0 || p.zone > 100)
      throw Error('VS_ROOM_INVALID');
    process.env.KOFXI_LOCAL_INPUT=JSON.stringify({map:p.map,slot:p.slot,id:p.id,zone:p.zone});
    fs.unlinkSync(locked);
  }
  try {
    await link.agree('vs-room-accepted-v1',signature);
  } catch (error) {
    if (error.code === 'ERR_ASSERTION') throw Error('VS_ROOM_INVALID');
    throw error;
  }
  report.battle = {...room,signature,checks:[],modeChecks:[]};
  // The existing core exchanges completed-games once, after all rematches.
  const menuState = link.menuState.bind(link);
  link.menuState = (phase,state) => menuState(phase,phase === 'completed-games'
    ? {...state,battle:proof(report.battle)} : state);
  console.log('KOFXI_UI '+JSON.stringify({type:'rulesAccepted',...room}));
}
async function snapshot(send){
  const query=Buffer.alloc(5*limits.length);
  for(let i=0;i<limits.length;i++)query.writeUInt32LE(base+i,5*i+1);
  const bytes=await send(query);
  if(bytes.length!==limits.length)throw Error('BATTLE_RULES read');
  return Array.from(bytes);
}
async function apply(send,report){
  const rules=validate(report.battle.rules);
  report.battle.original=await snapshot(send);
  const writes=Buffer.alloc(6*rules.length);
  rules.forEach((v,i)=>{
    writes[i*6]=4;
    writes.writeUInt32LE(base+i,i*6+1);
    writes[i*6+5]=v;
  });
  await send(writes);
    await require('./personal-options.cjs').apply(send,report);
}
async function check(send,link,report,phase){
  const actual=await snapshot(send);
  report.battle.checks.push({phase,actual});
  if(!validate(report.battle.rules).every((v,i)=>v===actual[i]))throw Error('BATTLE_RULES readback '+phase);
  await link.agree('arcade-readback-'+phase,actual);
    await require('./personal-options.cjs').check(send,report,phase);
}
module.exports={validate,negotiate,apply,check,verifyBattle,requestRoom};
