const assert=require('node:assert/strict');
const {confirmedStream}=require('./confirmed-stream.cjs');

function classify(error) {
  if(error.reason)return error.reason;
  if(/udp input timeout/i.test(error.message))return 'input-timeout';
  if(/PINE|PCSX2|Gate /i.test(error.message))return 'emulator';
  if(/input reader|pad reader/i.test(error.message))return 'controller';
  if(/timeout|timed out/i.test(error.message))return 'timeout';
  if(/disconnect|ECONN|EPIPE/i.test(error.message))return 'disconnect';
  return 'session';
}
const reasons={
  'rematch-rng':'타임 오버 후 재대전 로딩 난수 불일치',
  desync:'확정 전투 상태 불일치','sync-timeout':'상태 대조 지연','input-timeout':'UDP 입력 시간 초과',
  timeout:'응답 시간 초과',emulator:'에뮬레이터 응답 중단',controller:'입력 장치 중단',
  disconnect:'연결 종료',session:'대전 진행 오류'
};

// One reader for menu handshakes and asynchronous, ordered battle checks.
// A peer abort carries only a reason code and frame, never a stack or local path.
module.exports=function liveControl({reader,socket,session,side,report,stopInputs}) {
  const peer=side==='A'?'B':'A', queue=[];
  let pending, failure, closing=false;
  function check(){if(failure)throw failure;}
  function write(kind,payload){
    check();
    socket.write(JSON.stringify([session,side,kind,payload])+'\n');
  }
  const sync=confirmedStream(block=>write('confirmed-v1',block));
  socket.checkpoint=()=>sync.checkpoint();
  function abort(error,fromPeer=false,observation="local"){
    if(failure || closing)return failure || error;
    if(report.firstCause && report.firstCause!==error){
      error=report.firstCause;
      fromPeer=report.firstFailure.origin===peer;
    }
    failure=error;
    const detail=require('./failure.cjs').first(report,error,fromPeer?peer:side);
    const reason=classify(error),{game,frame}=detail;
    report.termination={reason,...detail,observedBy:side};
    if(reason==='disconnect' && report.firstCause===error){
      report.termination.observation=observation;
      report.termination.causeOrigin='unknown';
      if(observation==='peer-abort')report.termination.reportedBy=peer;
    }
    if(reason==='desync'){
      report.divergence={kind:'confirmed',game,frame};
      report.desyncEvidence=sync.evidence(game,frame);
    }
    if(reason==='rematch-rng'){
      report.divergence={kind:'rematch-rng',game,frame,...error.transition};
    }
    if(pending){pending.reject(error);pending=null;}
    stopInputs(error);
    if(socket.writable && !fromPeer){
      socket.end(JSON.stringify([session,side,'abort-v1',[reason,game,frame]])+'\n');
      setTimeout(()=>socket.destroy(),1000).unref();
    }else socket.destroy();
    return error;
  }
  reader.on('line',line=>{
    if(failure || closing)return;
    try{
      assert(line.length<=16384,'Control record too large');
      const msg=JSON.parse(line);
      assert(Array.isArray(msg)&&msg[0]===session&&msg[1]===peer,'Invalid peer header');
      if(msg[2]==='confirmed-v1')return sync.receive(msg[3]);
      if(msg[2]==='abort-v1'){
        const [reason,game,frame]=msg[3];
        assert(Object.hasOwn(reasons,reason)&&typeof reason==='string'&&
          [game,frame].every(v=>Number.isSafeInteger(v)&&v>=0));
        return abort(Object.assign(Error('상대 대전 중단 · '+reasons[reason]+' · 경기 '+game+' · '+frame+'F'),
          {reason,game,frame}),true,'peer-abort');
      }
      if(pending){pending.resolve({value:line,done:false});pending=null;}
      else {assert(queue.length<8,'Unexpected control backlog');queue.push(line);}
    }catch(error){abort(error);}
  });
  const lost=()=>abort(Error('Peer disconnected'),true,'transport');
  socket.on('error',lost);
  reader.on('error',lost);
  socket.once('close',lost);
  return {
    sync,check,abort,
    next(){
      check();
      if(queue.length)return Promise.resolve({value:queue.shift(),done:false});
      assert(!pending,'Concurrent control request');
      return new Promise((resolve,reject)=>{pending={resolve,reject};});
    },
    close(){closing=true;if(!failure)socket.end();}
  };
};
