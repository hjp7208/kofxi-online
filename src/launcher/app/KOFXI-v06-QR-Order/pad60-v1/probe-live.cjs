const fs = require('node:fs'), path = require('node:path'), net = require('node:net');
const cp = require('node:child_process'), crypto = require('node:crypto');
const dir=__dirname;
const qr=process.env.KOFXI_QR==='1'?require('./qr-edition.cjs'):null;
const home=process.env.KOFXI_HOME;
const instance={home,runtime:path.join(home,'runtime'),states:path.join(home,'states'),host:'127.0.0.1',port:process.env.KOFXI_PINE_SIDE==='A'?28233:28234,emulatorLog:path.join(home,'runtime/logs/emulog.txt')};
const {runtime, host, port, emulatorLog} = instance;
const box = 0x3a6800;
const arcade=process.argv[2]==='--arcade-vs',v3=arcade&&process.argv.includes('--v3');
if(!home||!v3||!process.argv.includes('--replay')||process.env.KOFXI_LIVE_SUMMARY!=='1'||process.env.KOFXI_LAUNCHER_UI!=='1'||!process.env.KOFXI_DIRECT_PORT)throw Error('Launcher session required');
const sleep = ms => new Promise(r => setTimeout(r, ms));
const assert = (v, m) => { if (!v) throw Error(m); };
let socket, child, pending, received = Buffer.alloc(0), identified = false;
const report={time:new Date().toISOString(),port,instance,test:'arcade-vs',memoryCards:'empty-private',stage:'prepare',cases:[]};
const emulator=new AbortController();
let publishedDirectionPair=false;
function publishDirections(hook,delay,entry){
  assert(identified&&arcade&&v3&&qr&&process.env.KOFXI_MEMBER_START==='1'&&
    process.env.U6_PAIR==='1'&&hook===qr.relocate(0x3a628c)&&hook===0x3a728c&&
    delay===0x8d030014&&entry===0x080e99d0&&!publishedDirectionPair,
    'Unexpected direction pair');
  const b=Buffer.alloc(18);
  b[0]=b[9]=6;
  b.writeUInt32LE(hook+4,1);b.writeUInt32LE(delay,5);
  b.writeUInt32LE(hook,10);b.writeUInt32LE(entry,14);
  publishedDirectionPair=true;
  return sendPacket(b).then(reply=>assert(Buffer.isBuffer(reply)&&reply.length===0,'Direction pair response'));
}
function sendPacket(payload) {
  return new Promise((resolve,reject)=>{
    emulator.signal.throwIfAborted();
    assert(!pending,'Concurrent request');
    pending={resolve,reject,timer:setTimeout(()=>socket.destroy(Error('PINE timeout')),3000)};
    const packet=Buffer.alloc(4+payload.length);
    packet.writeUInt32LE(packet.length);
    payload.copy(packet,4);
    socket.write(packet);
  });
}
function request(op, address, value) {
  return new Promise((resolve, reject) => {
    emulator.signal.throwIfAborted();
    assert(!pending, 'Concurrent request');
    assert(op!==9 && op!==10,'Disk slots disabled in cold profile');
    const payload=Buffer.alloc(address===undefined?1:value===undefined?5:9);
    payload[0]=op;
    if(address!==undefined)payload.writeUInt32LE(address,1);
    if (value !== undefined) payload.writeUInt32LE(value >>> 0, 5);
    pending = { resolve, reject, timer: setTimeout(() => socket.destroy(Error('PINE response timeout')), 3000) };
    const packet = Buffer.alloc(payload.length + 4); packet.writeUInt32LE(packet.length); payload.copy(packet, 4);
    socket.write(packet);
  });
}
async function read(a) { const b = await request(2, a); assert(b.length === 4, 'Read size'); return b.readUInt32LE(); }
async function write(off, value) {
  const rearm = (arcade) && [20,24,28].includes(off) && value === 0;
  assert(identified && (rearm || (arcade && [384,388,404,408].includes(off)) || [16,64,68,72,76,80,84,88,92].includes(off)), 'Write outside host mailbox');
  await request(6, box + off, value);
}
async function waitFor(fn, label, ms = 3000, interval = 20) {
  const end = Date.now() + ms;
  do { if (await fn()) return; await sleep(interval); } while (Date.now() < end);
  throw Error('Timeout: ' + label);
}

async function waitForGuestReady() {
  report.stage = 'guest-ready'; report.readiness = [];
  const deadline = Date.now() + 30000;
  let initial;
  do {
    const status = await request(15);
    const sample = { elapsedMs: 30000 - (deadline - Date.now()), status: status.readUInt32LE(),
      magic: await read(box), p1Polls: await read(box+52), p2Polls: await read(box+56) };
    report.readiness.push(sample);
    assert(sample.magic === 0x54504e49, 'Mailbox overwritten during boot');
    if (!initial) initial = sample;
    if (((sample.p1Polls-initial.p1Polls)>>>0)>=3 && ((sample.p2Polls-initial.p2Polls)>>>0)>=3) return;
    await sleep(500);
  } while (Date.now()<deadline);
  if (report.readiness.at(-1)?.status === 1) {
    throw Error('Timeout: PCSX2 paused before native pad reader became ready');
  }
  throw Error('Timeout: native pad reader readiness');
}
async function connect() {
  const deadline = Date.now() + 60000;
  for (;;) {
    socket = new net.Socket();
    try {
      await new Promise((resolve, reject) => {
        const timer = setTimeout(() => socket.destroy(Error('Connect timeout')), 2000);
        socket.once('connect', () => { clearTimeout(timer); resolve(); });
        socket.once('error', e => { clearTimeout(timer); reject(e); });
        socket.connect(port, host);
      }); break;
    } catch (e) {
      socket.destroy();
      if (e.code !== 'ECONNREFUSED' || Date.now() >= deadline) throw e;
      if (child.exitCode !== null) throw Error('Test emulator exited: ' + child.exitCode);
      await sleep(250);
    }
  }
  const fail = e => { if (pending) { const p = pending; pending = null; clearTimeout(p.timer); p.reject(e); } };
  socket.on('error',e=>{emulator.abort(Error('PINE '+e.message));fail(e);});
  socket.on('close',()=>{emulator.abort(Error('PINE connection closed'));fail(emulator.signal.reason);});
  socket.on('data', data => {
    received = Buffer.concat([received, data]); if (received.length < 4) return;
    const size = received.readUInt32LE();
    if (size < 5 || size > 65536) return socket.destroy(Error('Packet size'));
    if (received.length < size) return;
    const p = pending; pending = null;
    if (!p) return socket.destroy(Error('Unexpected packet'));
    clearTimeout(p.timer); const packet = received.subarray(0, size); received = received.subarray(size);
    if (packet[4]) p.reject(Error('PINE rejected request')); else p.resolve(packet.subarray(5));
  });
}
async function prepare() {
  report.elfSha256=qr?.elfSha256 ?? require('./reference.json').elfSha256;report.identity=process.env.KOFXI_IDENTITY;
  // Require an unused port before starting; never attach to a user's instance.
  await new Promise((resolve, reject) => {
    const server = net.createServer(); server.once('error', reject);
    server.listen(port, host, () => server.close(resolve));
  });
  if (arcade) {
    report.diagnosticDirectory = instance.states || fs.mkdtempSync(path.join(dir, 'vs-scene-'));
  }

}
(async () => {
  try {
    if (arcade) {
      report.test='arcade-vs';
      report.menuVersion = v3 ? 'v3' : 'v2';
    }
    assert(arcade && v3 && instance.home, 'Expected --arcade-vs --v3 --replay and no instance override');
    await prepare();
    report.stage = 'launch';
    fs.mkdirSync(path.dirname(emulatorLog),{recursive:true});
    const args = ['-batch','-portable','-earlyconsolelog','-logfile',emulatorLog];
    if(process.env.KOFXI_LAUNCHER_UI)args.push('-nogui');
    console.log('PCSX2 PINE',host,port,'(60s)',emulatorLog);
    const probeFile=path.join(home,'probe.elf');
    const identity=qr?qr.localIdentity(fs.readFileSync(probeFile)):null;
    args.push('-elf', probeFile);
    args.push(process.env.KOFXI_ISO);
    child = cp.spawn(path.join(runtime, 'pcsx2-qt.exe'), args,
      { cwd: runtime, windowsHide: false, stdio: 'ignore' });
    report.pid=child.pid;
    let spawnError; child.on('error', e => { spawnError = e; });
    const started=Date.now(); await connect(); if (spawnError) throw spawnError;
    console.log('PINE connected in',Date.now()-started,'ms');
    report.stage = 'identify';
    // ELF may not be loaded yet. Read failures here can occur during VM boot.
    await waitFor(async () => {
      try { return await read(box) === 0x54504e49; }
      catch (e) { if (socket.destroyed) throw e; return false; }
    }, 'diagnostic ELF loaded', 30000);
    const build = qr ?? JSON.parse(fs.readFileSync(path.join(dir,'labels.json')));
    assert(await read(0x1a1910) === (qr ? identity.main : 0x0c068874), 'Public build main call changed');
    assert(await read(0x1a2744) === ((2<<26)|(build.labels.pre>>>2)), 'Input hook identity');
    assert(await read(0x1a2870) === ((2<<26)|(build.labels.post>>>2)) && await read(0x1a2874)===0, 'Capture hook identity');
    assert(await read(box+4)===1 && await read(box+8)===0x140 && await read(box+12)===0x20261127, 'Mailbox identity');
    assert(await read(box+16)===0 && await read(box+20)===0 && await read(box+24)===0 && await read(box+28)===0, 'Fresh OFF state');
    await waitForGuestReady(); identified=true; report.stage='input';
    if (arcade) {
      report.version = (await request(8)).subarray(4).toString().replace(/\0+$/, '');
      report.diagnosticCrc = (await request(13)).subarray(4).toString().replace(/\0+$/, '');
      report.emulatorSha256 = crypto.createHash('sha256').update(fs.readFileSync(path.join(runtime,'pcsx2-qt.exe'))).digest('hex');
      for (const [address,label,op] of [[0x1a194c,'gate',3],[0x172fa8,'logical',2],[0x171bcc,'consume',2],[0x1844b0,'fighter_done',2],[0x1a1a0c,'graphics',3]]) {
        assert(await read(address)===((op<<26)|(build.labels[label]>>>2)), 'Unexpected battle hook at '+address.toString(16));
      }
      await require('./speed-battle-live.cjs')({ sendPacket, read, write, waitFor, sleep, box, report,signal:emulator.signal,
        installDirections:()=>require('./directions.cjs').installScreenDirections(read,(addr,word)=>{
          const hook=qr?qr.relocate(0x3a628c):0x3a628c;
          assert(addr===hook || addr===hook+4 || (addr>=0x3a6740 && addr<0x3a6780 && addr%4===0),'Unexpected direction hook');
          if(process.env.U6_PAIR==='1')assert(addr!==hook&&addr!==hook+4,'Single hook write disabled');
          return request(6,addr,word);
        },publishDirections) });
      return;
    }
  } catch (e) { report.success = false; require('./failure.cjs').first(report,e,process.env.KOFXI_PINE_SIDE); report.error = e.message; if(e?.code==='MENU_STREAM_STALE'&&e.stale)report.staleEvidence=e.stale; report.failureClass=require('./failure.cjs').category(e);report.closeFailures=e.closeFailures; process.exitCode = 1; }
  finally {
    if (identified && socket && !socket.destroyed) {
      try { if (arcade && report.cold?.stage!=='roster') await write(384,0); await write(16,0); } catch (e) { report.cleanupError ??= e.message; }
    }
    for(const [phase,close] of [['socket',()=>socket?.destroy()],['child',()=>{ if (child && child.exitCode===null) child.kill(); }]]){
      try{close();}catch(e){report.cleanupError??=e.message;(report.closeFailures??=[]).push(phase);}
    }
    if (report.pid) {
      const cleanup = report.cleanup = {processExited:false,portReleased:false};
      try {
        await waitFor(() => child.exitCode !== null || child.signalCode !== null,'test process exit',5000);
        cleanup.processExited = true;
        await new Promise((resolve,reject) => {
          const server = net.createServer();
          server.once('error',reject);
          server.listen(port,host,() => server.close(resolve));
        });
        cleanup.portReleased = true;
      } catch (e) { report.cleanupError ??= e.message; }
    }
    report.finished = new Date().toISOString();
    const reportPath=path.join(instance.home,'process.json');
    const summary = process.env.KOFXI_LIVE_SUMMARY === '1';
    if (!summary && instance.home && report.pid && report.diagnosticDirectory && fs.existsSync(emulatorLog)) {
      fs.copyFileSync(emulatorLog,path.join(instance.home || report.diagnosticDirectory,'emulog.txt'));
    }
    const compact=process.env.KOFXI_COMPACT_LOG==='1';
    if(compact)report.traceFormat='changes-v1';
    if(compact && !summary)require('./match-history.cjs').restoreHistory(report);
    let output=report;
    if(summary)try{output=require('./match-history.cjs').summarize(report);}catch(e){
      process.exitCode=1;report.success=false;report.error??='Report verification failed';report.failureClass??='report';
      output={success:false,stage:report.stage,cleanup:report.cleanup,cleanupError:report.cleanupError,termination:report.termination,error:report.failureClass,summaryFailed:true};
    }
    if(report.failureClass==='report'&&!report.firstFailure){
      const f=require('./failure.cjs');
      f.mark(report,report.games?.length??0,'summary');f.first(report,null,process.env.KOFXI_PINE_SIDE);
    }
    if(report.cleanupError&&!report.firstFailure){
      const f=require('./failure.cjs');
      f.mark(report,report.games?.length??0,'cleanup');f.first(report,null,process.env.KOFXI_PINE_SIDE);
    }
    if(report.firstFailure)output.firstFailure=report.firstFailure;
    if(summary){
      if(report.resume)output.resume=report.resume;
      if(report.resumeFailure)output.resumeFailure=report.resumeFailure;
      if(output.termination?.reason==='disconnect'){
        const t=output.termination;
        output.termination={...t,origin:'unknown',causeOrigin:'unknown',observedBy:t.observedBy??process.env.KOFXI_PINE_SIDE};
        if(output.firstFailure)output.firstFailure={...output.firstFailure,origin:'unknown'};
      }
    }
    if(report.failureClass)output.failureClass=report.failureClass;
    if(report.closeFailures)output.closeFailures=report.closeFailures;
    if(report.staleEvidence)output.staleEvidence=report.staleEvidence;
    if(summary && report.cold)output.cold=report.cold;
    if(summary && report.activeEntry){
      output.activeEntry=report.activeEntry;
      output.activeChecks=report.activeChecks;
    }
    if(summary)output.eeLog=await (async function countEE(file,exited){
 if(!exited)return {status:'exit-unconfirmed'};
 const fs=require('node:fs');
 try{
  const st=fs.lstatSync(file);
  if(!st.isFile()||st.isSymbolicLink())return {status:'invalid'};
  if(!st.size)return {status:'empty'};
  function slowReport(){
 const out={version:1,thresholdMs:50,first:null,slow:0,invalid:0,omitted:0,peaks:[]}
 let carry='',prev=0
 function processRow(line){
  const pos=line.indexOf('[U6S')
  if(pos<0)return
  const m=line.slice(pos).trimEnd().match(/^\[U6S\] ((?:[0-9]{1,16} ){11}[0-9]{1,16})$/)
  if(!m){out.invalid++;return}
  const row=m[1].split(' ').map(Number)
  const [n,ok,first,hz,start,end,cycles,a,b,q,len,c]=row
  if(!row.every(Number.isSafeInteger)||n<=prev||ok>1||first>1||hz<1||start<1||end<=start||
   a<1||a>1009||b<1||b>1009||q<start||len<1||q>end-len||c>cycles||
   (first&&(!ok||out.first))||(!first&&ok&&!out.first)){out.invalid++;return}
  const ms=1000*(end-start)/hz
  if(!first&&end-start<Math.ceil(hz/20)){out.invalid++;return}
  prev=n
  const value={n,ok,hz,start,end,cycles,from:a,to:b,peakStart:q,peakTicks:len,peakCycles:c,ms}
  if(first)out.first=value
  if(end-start>=Math.ceil(hz/20)){
   out.slow++;out.peaks.push(value)
   out.peaks.sort((x,y)=>y.ms-x.ms||x.n-y.n)
   if(out.peaks.length>16){out.peaks.pop();out.omitted++}
  }
 }
 return {
  add(chunk){
   const s=carry+chunk
   let j=0,i
   while((i=s.indexOf('\n',j))!==-1){processRow(s.slice(j,i));j=i+1}
   carry=s.slice(j)
   if(carry.length>512){
    if(carry.slice(0,-512).includes('[U6S'))out.invalid++
    carry=carry.slice(-512)
   }
  },
  finish(){
   if(carry.includes('[U6S'))out.invalid++
   out.status=out.invalid?'partial':out.first?'observed':'no-calibration'
   return out
  }
 }
}
 const slow=slowReport();let bytes=0,tail='',warnings=0,rebuilds=0;
  const warn='[EE] Impossible block clearing failure',rebuild='KOFXI EE rebuild pc=';
  const overlap=Math.max(warn.length,rebuild.length,96)-1;
  const pace=report.cold?.entryPace;
  let finalStamp=null;
  for await(const chunk of fs.createReadStream(file)){
   bytes+=chunk.length;
   const block=chunk.toString('latin1');slow.add(block);const s=tail+block;
   if(pace&&!finalStamp){
     const hit=/QR entry pacing restored scene=(\d+) tick=(\d+)(?=\r?\n)/.exec(s.slice(Math.max(0,pace.offset-(bytes-chunk.length-tail.length))));
     if(hit)finalStamp=[Number(hit[1]),Number(hit[2])];
   }
   for(const tag of [warn,rebuild]){
    let at=tail.length-tag.length+1;
    while((at=s.indexOf(tag,Math.max(0,at)))>=0){
     if(tag===warn)warnings++;else rebuilds++;
     at+=tag.length;
    }
   }
   tail=s.slice(-overlap);
  }
  const end=fs.lstatSync(file);
  if(st.size!==bytes||end.size!==bytes||end.ino!==st.ino||end.mtimeMs!==st.mtimeMs)return {status:'changed'};
  if(pace){
    pace.finalLog=!finalStamp?'absent':finalStamp[0]!==pace.scene||finalStamp[1]!==pace.tick?'different':
      pace.log==='not-yet-seen'?'late':'matched';
   }
   return {status:'file-counted',bytes,warnings,rebuilds,saveTrace:slow.finish()};
 }catch(e){return {status:e.code==='ENOENT'?'missing':'read-error'};}
})(emulatorLog,report.cleanup?.processExited===true);
    fs.writeFileSync(reportPath, JSON.stringify(output, null, compact?0:2));
    console.log(JSON.stringify({reportPath,success:report.success,error:report.error}));
  }
})();





