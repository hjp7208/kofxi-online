'use strict';
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const cp=require('node:child_process'),crypto=require('node:crypto'),net=require('node:net');
const root=__dirname,join=(...f)=>path.join(root,...f);
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const biosName='ps2-0200j-20040614-100905.bin';
const args=process.argv.slice(3),mode=process.argv[2],ui=args.includes('--launcher');
function emit(type,data){if(ui)console.log('KOFXI_UI '+JSON.stringify({type,...data}));}
function cleanEnv(source){
  return Object.fromEntries(Object.entries(source).filter(([k])=>!/^(U6_|KOFXI_|AUTO_TRIAL_|REC[0-9]+_|M[0-9]+[A-Z]*_|P[0-9]+[A-Z]*_|M5D_|NODE_OPTIONS$|NODE_PATH$)/i.test(k)));
}
function flags(){
  const env=cleanEnv(process.env);env.U6_PAIR='1';env.U6_EECLEAR='1';env.U6_EETRACE='0';env.U6_CAUSE='0';env.U6_SLOW='1';
  env.KOFXI_HUD_PRESENT='1';
  Object.assign(env,{"KOFXI_QR_WRITE_MAP":"1","KOFXI_QR_SPU_CLOCK":"1","KOFXI_QR_IOP_KEEP":"1","KOFXI_QR_POST_GS":"1","KOFXI_QR_SAVE_EE":"1"});
  if(require('./live-display.cjs').liveRenderer(args)==='dx11')Object.assign(env,{"KOFXI_QR_GPU_SLOT":"1","KOFXI_PD_COMPARE":"1","KOFXI_QR_LATE_SAMPLE":"1"});
  for(const k of ['QR','GATE_WAIT','MATCH_HUD','COMPACT_LOG','AUTO_NETWORK','LIVE_AUTO','SYNC_LABEL',
    'MANUAL_MENU','MEMBER_START','LAUNCHER_UI','TRACE_AV','LIVE_SUMMARY'])env['KOFXI_'+k]='1';
  for(const k of ['SECOND_WAIT','CORE_PACE','GATE_CLOCK','LOGICAL_CLOCK','REUSE_SETTLED_2F','HOLD_RESTORE_IMAGE','FIRST_VALID_CATCHUP','REBUILD_DISPLAY',
    'SCANOUT_ONLY','FRAME_BUDGET','BOUNDARY_TIMING','TRACE_COUNTERS','TAIL','BOUNDARY_ACK','FAST_1F',
    'EE_BOUNDARY','MEMORY_CHECKPOINT','RAW','REUSE_LOG','WAKE_SAVE','STATUS_FPS','CADENCE','GAME_IMAGE',
    'OLDER_EE','SKIP_CONFIRMED_RESAVE','DEFER_DUPLICATE','PRIME_CHECKPOINTS','REPLAY_CHECKPOINTS','PAIR_FREE_MENU'])
    env['KOFXI_TEST_'+k]='1';
  return Object.assign(env,{KOFXI_PACING:'on',KOFXI_TEST_WINDOW:'4',KOFXI_BASELINE:'0'});
}
async function checkFile(file,expected,label){
  const h=crypto.createHash('sha256');
  for await(const chunk of fs.createReadStream(file))h.update(chunk);
  if(h.digest('hex')!==expected)throw Error(label+' SHA-256 불일치');
}
async function preflight(request){
  const m=require('./manifest.json'),assets=require('./paths.json');
  assert.equal(m.version,1);
  const expectedCore='a63457d6d74c001a6a6129e8bf64e514191e32f06b331df563415c0e4beb0b4a';
  assert.equal(m.files['runtime/pcsx2-qt.exe'],expectedCore);
  assert(!Object.hasOwn(m,'save') && !Object.keys(m.files).some(n=>/\.p2s$/i.test(n)),'Expected QR cold profile');
  assert(Object.hasOwn(m.files,'pad60-v1/cold-entry.cjs'),'Missing QR cold adapter');
  assert.equal(m.bios,'3b377ce5f7bb8d880260851867a5452b59149aeb8bb189c5df41e3bace7b8e09');
  for(const [file,expected] of Object.entries(m.files)){
    assert(path.resolve(root,file).startsWith(root+path.sep));
    await checkFile(join(file),expected,file);
  }
  const qr=require('./pad60-v1/qr-edition.cjs');
  assert.deepEqual([m.core,m.iso,m.elf],[qr.coreHash,qr.isoHash,qr.elfSha256]);
  const iso=fs.realpathSync(request?.iso||assets.iso),bios=fs.realpathSync(assets.bios);
  await checkFile(bios,m.bios,'BIOS');

  const digest=crypto.createHash('sha256');
  for await(const chunk of fs.createReadStream(iso))digest.update(chunk);
  const sha256=digest.digest('hex');
  if(sha256!==qr.isoHash)throw Error('ISO_ENTRY_UNSUPPORTED');
  const elf=qr.readLocal(iso);
  assert.equal(hash(elf),qr.elfSha256);
  const display=require('./live-display.cjs'),renderer=display.liveRenderer(args);
  const profile=require('./live-input.cjs').launcherInputOnly(fs.readFileSync(join('profile.ini'),'utf8')
    .replace(/^(OpenPauseMenu|TogglePause)[ \t]*=[^\r\n]*/gm,'$1 ='));
  const ini=display.lockDisplay(display.applyDisplay(profile,display.loadDisplay(assets.displaySource),{renderer,hideMessages:true}));
  const identity=hash(JSON.stringify([m,hash(profile),'live-qr-1-2-4-05']));
  console.error('v0.3.3 QR · 코어·메뉴 진입·BIOS·ISO·ELF 검증 완료 · '+renderer);
  return {m,elf,iso,bios,ini,identity,sha256};
}
function validate(p){
  assert(p.success && !p.cleanupError && p.cleanup?.processExited && p.cleanup.portReleased,p.error||p.cleanupError||'대전 종료 확인 실패');
  assert(p.games.length && p.games.length===p.manualMenus.length && p.both?.length===2);
  require('./pad60-v1/battle-rules.cjs').verifyBattle(p);
  const expectedMode=require('./pad60-v1/vs-game.cjs').ids[p.battle.vsMode];
  assert(expectedMode && p.cold?.version===1 && p.cold.stage==='member' &&
    p.cold.entry?.scene===0x301 && (p.cold.entry.phase===16 ||
      (p.cold.entry.phase===32 && p.cold.beforeEntry?.scene===0x300 &&
       p.cold.beforeEntry.mode===expectedMode && p.cold.beforeEntry.input===0 &&
       p.cold.beforeEntry.tick+1===p.cold.entry.tick && p.cold.beforeEntry.frame+1===p.cold.entry.frame)) &&
    p.cold.entry.mode===expectedMode &&
    p.cold.entry.input===0 && p.cold.entry.updates===0,'Missing QR cold proof');
  for(const peer of p.both)assert.equal(peer.games.length,p.games.length);
  for(const [i,g] of p.games.entries()){
    const {delay,window,rttMs}=g.network;
    assert.deepEqual({delay,window},require('./pad60-v1/network-profile.cjs').liveSettings(rttMs));
    assert(g.frames>0 && g.sync.checked===g.frames && /^[a-f0-9]{64}$/.test(g.digest));
    assert(['P1','P2','DRAW'].includes(g.winner) && Array.isArray(g.score) && g.score.length===2);
    for(const peer of p.both)for(const k of ['frames','digest','winner','score'])assert.deepEqual(peer.games[i][k],g[k]);
    const menu=p.manualMenus[i];
    assert.equal(menu.outcome,i+1===p.games.length?'exit':'rematch');
    if(menu.outcome==='rematch'){
      assert.equal(menu.firstNeutralUpdate,true);
      assert(Array.isArray(menu.sync.target) && menu.sync.target.length===3);
      assert.deepEqual(p.games[i+1].initial.rng,menu.sync.target);
    }
  }
}
function release(runs,home){
  assert.equal(path.dirname(fs.realpathSync(home)),runs);
  assert.match(path.basename(home),/^[AB]-[A-Za-z0-9]{6}$/);
  for(const f of ['states','runtime','probe.elf']){
    const item=path.join(home,f);
    if(!fs.existsSync(item))continue;
    assert.equal(fs.realpathSync(item),item);
    fs.rmSync(item,{recursive:true,maxRetries:4,retryDelay:150});
  }
}
async function run(){
  assert.equal(path.relative(path.resolve(root,'..','Engine','node.exe'),process.execPath),'','Unexpected Node runtime');
  assert(['host','join','check'].includes(mode),'실전 모드만 지원합니다.');
  for(const arg of args)assert(['--vulkan','--dx11','--launcher','--direct','--live-auto'].includes(arg)||
    (mode==='host' && arg.startsWith('--bind=') && net.isIPv4(arg.slice(7))),'지원하지 않는 옵션');
  const io=require('node:readline/promises').createInterface({input:process.stdin,output:process.stderr});
  const side=mode==='host'?'A':'B',env=flags();
  let a,primary;
  try{
    const request=ui && mode!=='check'?JSON.parse(await io.question('')):{};
    env.KOFXI_FAST_ENTRY='1';
    if(request.returnPipe){assert(/^KxiU6[a-f0-9]{32}$/.test(request.returnPipe));env.KOFXI_RETURN_PIPE=request.returnPipe;}
    env.KOFXI_HUD_POSITION=require('./hud-config.cjs')(request);
    a=await preflight(request);
    if(mode==='check')return;
    if(ui && request.roomInput){
      assert(path.isAbsolute(request.roomInput));
      env.KOFXI_ROOM_INPUT=request.roomInput;
    }else if(ui){
      const p=request.profile;
      assert(p && typeof p.map==='string' && /^ps2:[0-9,]{1,96}$/.test(p.map) &&
        Number.isInteger(p.slot) && p.slot>=-1 && p.slot<=15 &&
        Number.isInteger(p.zone) && p.zone>=0 && p.zone<=100 && typeof p.id==='string' && p.id.length<=512,
        'Invalid local input profile');
      env.KOFXI_LOCAL_INPUT=JSON.stringify(p);
    }
    
    if(!ui)throw Error('BATTLE_RULES launcher required');
    env.KOFXI_LOCAL_OPTIONS=JSON.stringify(require('./pad60-v1/personal-options.cjs').validate(request.localOptions));
    const room=require('./pad60-v1/battle-rules.cjs').requestRoom(side,request,
      a.m.files['pad60-v1/speed-battle-live.cjs'],'fef16c383f4bb6942f357f09214cb6282d1b931c9bc8312e133f73bab0e54341');
    if(room)env.KOFXI_VS_ROOM=JSON.stringify(room);
    else {
      if(typeof request.approval!=='string'||!path.isAbsolute(request.approval))throw Error('BATTLE_RULES missing approval');
      env.KOFXI_APPROVAL=request.approval;
    }
    const direct=require('./pad60-v1/direct-ip.cjs');
    const target=side==='A'?{host:args.find(x=>x.startsWith('--bind='))?.slice(7)||'0.0.0.0',
      port:direct.portNumber(request.port??((await io.question('TCP·UDP 포트 [28225] ')).trim()||'28225'))}:
      direct.endpoint(request.endpoint??await io.question('호스트 IPv4:포트 '));
    const code=request.code??(side==='A'?crypto.randomUUID():(await io.question('방 코드 ')).trim());
    if(!/^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i.test(code))throw Error('방 코드 형식 오류');
    if(side==='A'){
      if(ui)emit('room',{code,port:target.port});
      else console.log('포트 %d · 방 코드 %s',target.port,code);
    }else if(ui || request.input==='keyboard')env.KOFXI_JOIN_KEYBOARD='1';
    else{
      const win=process.env.SystemRoot;
      if(typeof win!=='string'||!/^[a-z]:[\\/]/i.test(win))throw Error('Missing Windows system directory');
      const shell=path.join(win,'System32','WindowsPowerShell','v1.0','powershell.exe');
      const {slots}=JSON.parse(cp.execFileSync(shell,['-NoProfile','-ExecutionPolicy','RemoteSigned',
        '-File',join('pad60-v1/read_winmm_pad.ps1')],{env,encoding:'utf8',windowsHide:true}));
      const slot=request.slot??slots[0];
      assert(slots.includes(slot),'참가 패드를 연결한 뒤 다시 시도하세요.');
      env.KOFXI_PAD_SLOT=String(slot);
    }
    try{
      const agreed=await require('./iso-match.cjs').match({
        side,host:target.host,port:target.port,room:code,sha256:a.sha256,timeoutMs:side==='A'?null:120000,keepWaiting:true
      });
      assert.equal(agreed,a.sha256);
    }catch(error){
      throw Error(['ISO_MISMATCH','ISO_AUTH','ISO_PROTOCOL','ISO_CONNECTION','ISO_TIMEOUT','EADDRINUSE'].includes(error.code)?error.code:'ISO_MATCH_FAILED');
    }
    if(!a.elf)throw Error('ISO_ENTRY_UNSUPPORTED');
    env.KOFXI_MATCHED_AT=String(Date.now());
    // A user can replace a file while waiting in the room.
    const verified=await require('./edition-entry.cjs').prepareQr(a.iso,a.sha256,
      require('./pad60-v1/qr-edition.cjs'));
    assert(verified.elf.equals(a.elf),'QR_PROBE_MISMATCH');
    console.error('ISO peer SHA-256 OK');
    Object.assign(env,{KOFXI_HOST:target.host,KOFXI_DIRECT_PORT:String(target.port),KOFXI_PINE_RUN:code,KOFXI_PINE_SIDE:side});
  }finally{io.close();}
  const runs=join('runs');
  fs.mkdirSync(runs,{recursive:true});
  assert.equal(fs.realpathSync(runs),runs);
  const home=fs.mkdtempSync(path.join(runs,side+'-')),file=path.join(home,'process.json');
  const rt=path.join(home,'runtime'),states=path.join(home,'states');
  let started=false,p;
  try{
    for(const dir of [states,rt,...['inis','bios','memcards'].map(n=>path.join(rt,n))])fs.mkdirSync(dir);
    for(const f of Object.keys(a.m.files).filter(f=>f.startsWith('runtime/'))){
      const to=path.join(home,f);
      fs.mkdirSync(path.dirname(to),{recursive:true});
      fs.copyFileSync(join(f),to,fs.constants.COPYFILE_EXCL);
    }
    fs.copyFileSync(a.bios,path.join(rt,'bios',biosName));
    const ini=a.ini.replace('PINESlot = 28111','PINESlot = '+(side==='A'?28233:28234))
      .replace('Savestates = sstates',()=>'Savestates = '+states).replace(/^([\w]+_Enable) = true\r?$/gm,'$1 = false');
    require('./empty-card.cjs').create(rt);
    const cardIni=ini.replace('McdFolderAutoManage = true','McdFolderAutoManage = false')
      .replace(/^Slot1_Enable = false/m,'Slot1_Enable = true')
      .replace('ManuallySetRealTimeClock = false','ManuallySetRealTimeClock = true');
    for(const setting of ['McdFolderAutoManage = false','MemoryCards = memcards','Slot1_Enable = true','Slot1_Filename = KOFXI-JP-test.ps2'])
      assert(cardIni.split(/\r?\n/).includes(setting),'Unexpected test card configuration');
    fs.writeFileSync(path.join(rt,'inis/PCSX2.ini'),cardIni);
    fs.writeFileSync(path.join(rt,'portable.ini'),'');
    fs.writeFileSync(path.join(home,'probe.elf'),a.elf);
    Object.assign(env,{KOFXI_HOME:home,KOFXI_ISO:a.iso,KOFXI_IDENTITY:a.identity});
    require('./empty-card.cjs').checkFresh(rt);
    const child=cp.spawnSync(process.execPath,['--no-addons','--no-global-search-paths',join('pad60-v1/probe-live.cjs'),'--arcade-vs','--v3','--replay'],
      {cwd:root,env,stdio:'inherit',windowsHide:true});
    started=Boolean(child.pid);
    if(child.error)throw child.error;
    p=JSON.parse(fs.readFileSync(file));
    if(!p.success)throw Error(p.failureClass||'session');
    validate(p);
    assert.equal(child.status,0);
    console.log('양쪽 확정 상태 일치 · '+p.games.length+'경기 종료');
  }catch(error){
    primary=error;
    if(!fs.existsSync(file))fs.writeFileSync(file,JSON.stringify({success:false,stage:'startup',code:error.code||'FAILED'}));
    else if(p?.success){p.success=false;p.validationFailed=true;p.failureClass='report';fs.writeFileSync(file,JSON.stringify(p));}
    throw error;
  }finally{
    if(!started || p?.cleanup?.processExited || (p && !p.cleanup && p.stage==='prepare'))await require('./pad60-v1/failure.cjs').finish(primary,[['release',()=>release(runs,home)]]);
    else console.error('종료 확인 보류 · 실행 폴더 보존 '+home);
    console.error('경기 기록 '+file);
  }
}
module.exports={run,flags,validate,release};
if(require.main===module)run().catch(e=>{if(ui)emit('error',{message:e.message});console.error(e.message);process.exitCode=1;});
