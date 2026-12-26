const assert = require('node:assert/strict');
const path = require('node:path');
const {spawn}=require('node:child_process');
const {once} = require('node:events');
const {createInterface} = require('node:readline');

const bindings = [[1,1],[2,2],[4,4],[8,8],[0x4000,0x100],[0x1000,0x200],
  [0x8000,0x400],[0x2000,0x800]];
function heldMask(buttons) {
  assert.ok(Number.isInteger(buttons) && buttons >= 0 && buttons <= 0xffff, 'Invalid XInput buttons');
  return bindings.reduce((held,[button,bit]) => (buttons & button) ? held | bit : held, 0);
}
const integerIn = (n,max) => Number.isInteger(n) && n>=0 && n<=max;

// Pull exactly one raw WinMM sample for each requested update.
async function* livePadCommands(slot,count,readSample,decode,side='A',pad) {
  if (!['A','B'].includes(side)) throw Object.assign(Error('Unknown pad role'),{code:'PAD_ROLE_INVALID'});
  assert.ok(integerIn(slot,15) && Number.isSafeInteger(count) && count>0,'Invalid slot or count');
  for (let seq=1;seq<=count;seq++) {
    try {
      const sample=await readSample(seq);
      if (sample==null) throw Object.assign(Error('No fresh WinMM sample'),{code:'PAD_SAMPLE_MISSING'});
      let mask;
      if (pad && sample.disconnected===true) {
        assert.equal(sample.slot,slot);
        if (!pad.waiting) console.error('패드 연결 해제 · 슬롯 '+slot+'에 다시 연결한 뒤 방향키와 버튼을 놓아주세요.');
        pad.waiting=true;
        yield {seq,masks:[0,0],disconnected:true};
        continue;
      }
      if (decode) {
        assert.equal(sample.slot,slot);
        mask=decode(sample);
      } else {
        if (sample.slot!==slot || ![0,1].includes(sample.buttons) || ![65535,27000].includes(sample.pov))
          throw Object.assign(Error('Unexpected WinMM slot, buttons or POV'),{code:'PAD_SAMPLE_INVALID'});
        const buttons=(sample.buttons===1 ? 0x4000 : 0) | (sample.pov===27000 ? 4 : 0);
        mask=heldMask(buttons);
      }
      if (!integerIn(mask,0xffff)) throw Object.assign(Error('Invalid decoded mask'),{code:'PAD_SAMPLE_INVALID'});
      if (pad?.waiting) {
        if (mask===0) {
          pad.waiting=false;
          console.error('패드 입력 복구 · 슬롯 '+slot);
        }
        mask=0;
      }
      yield {seq,masks:side==='A' ? [mask,0] : [0,mask]};
    } catch (error) {
      error.padSeq=seq;
      throw error;
    }
  }
}

async function* streamCommands(script,args,slot,count,onSample,decode,side,pad) {
  assert.ok(integerIn(slot,15) && Number.isSafeInteger(count) && count>0,'Invalid slot or count');
  const win=process.env.SystemRoot;
  if(typeof win!=='string'||!/^[a-z]:[\\/]/i.test(win))throw Error('Missing Windows system directory');
  const shell=path.join(win,'System32','WindowsPowerShell','v1.0','powershell.exe');
  const child=spawn(shell,['-NoProfile','-ExecutionPolicy','RemoteSigned','-File',
    path.join(__dirname,script),...args],
    {windowsHide:true,stdio:['pipe','pipe','inherit']});
  // A dead reader closes stdout too. Keep the original pipe error if it occurs.
  let pipeError;
  child.stdin.on('error',error=>{ pipeError=error; child.kill(); });
  const lines=createInterface({input:child.stdout,crlfDelay:Infinity});
  const replies=lines[Symbol.asyncIterator]();
  try {
    await once(child,'spawn');
    yield* livePadCommands(slot,count,async seq=>{
      let timedOut=false;
      const timer=setTimeout(()=>{timedOut=true;child.kill();},3000);
      try {
        const requestedMs=performance.now();
        child.stdin.write(seq+'\n');
        const line=await replies.next();
        if (timedOut) throw Object.assign(Error('WinMM reader timed out'),{code:'PAD_READ_TIMEOUT'});
        if (pipeError) throw pipeError;
        if (line.done) return null;
        const reply=JSON.parse(line.value);
        assert.equal(reply.seq,seq,'WinMM response sequence mismatch');
        if (reply.error) throw Object.assign(Error(reply.error),{
          code:reply.error.startsWith('PAD_DISCONNECTED:') ? 'PAD_DISCONNECTED' : 'PAD_READ_ERROR'});
        if (onSample) onSample(seq,reply.sample,{requestedMs,receivedMs:performance.now()});
        return reply.sample;
      } finally {
        clearTimeout(timer);
      }
    },decode,side,pad);
  } finally {
    lines.close();
    child.stdin.end();
    if (child.exitCode===null && child.signalCode===null) child.kill();
  }
}
// Menu and battle readers restart within one match process. A held button
// must stay suppressed across that boundary until the same pad goes neutral.
const padStates=new Map();
function liveWinmmCommands(slot,count,onSample,decode,side='A') {
  const key=side+':'+slot;
  if (!padStates.has(key)) padStates.set(key,{waiting:false});
  return streamCommands('read_winmm_pad.ps1',['-Stream','-Slot',String(slot)],slot,count,onSample,decode,side,padStates.get(key));
}
function usesKeyboard(side) {
  return side==='A' || (side==='B' && process.env.KOFXI_JOIN_KEYBOARD==='1');
}
function liveKeyboardCommands(gamePid,count,onSample,side,battle=false) {
  if(process.env.KOFXI_LOCAL_INPUT){
    assert.ok(Number.isSafeInteger(gamePid) && gamePid>0);
    const state=side+':profile';
    if(!padStates.has(state))padStates.set(state,{waiting:false});
    return streamCommands('read-profile.ps1',['-GameProcess',String(gamePid),'-Battle',battle?'1':'0'],
      0,count,onSample,sample=>{
        assert.ok(integerIn(sample.mask,0x3f0f) && (sample.mask & ~0x3f0f)===0,'Invalid logical input');
        return sample.mask;
      },side,padStates.get(state));
  }
  assert.ok(Number.isSafeInteger(gamePid) && gamePid>0,'Missing game process');
  return streamCommands('read_game_keys.ps1',['-GameProcess',String(gamePid)],0,count,onSample,sample=>{
    assert.ok(typeof sample.focused==='boolean' && integerIn(sample.held,0x3fff) &&
      (sample.focused || sample.held===0),'Invalid game-key sample');
    return (sample.held & 15) | ((sample.held & 240)<<4) |
      ((sample.held & 0xf00)>>>4) | (sample.held & 0x3000);
  },side);
}
module.exports={livePadCommands,liveWinmmCommands,liveKeyboardCommands,usesKeyboard};