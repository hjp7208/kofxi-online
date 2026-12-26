const {createInterface} = require('node:readline');
const assert = require('node:assert/strict');
module.exports = async function open(report,port=28225,{bindInputs=require('./battle-udp.cjs'),signal}={}) {
  report.forcedDelay=false;
  const side = process.env.KOFXI_PINE_SIDE;
  let session = process.env.KOFXI_PINE_RUN;
  const host = process.env.KOFXI_HOST;
  const direct=process.env.KOFXI_DIRECT_PORT?require('./direct-ip.cjs'):null;
  assert(direct,'Direct lobby required');
  if(direct)port=direct.portNumber(process.env.KOFXI_DIRECT_PORT);
  let battle;
  let socket;
    socket=await direct.control(side,host,port,session,signal);
    session=socket.exportKeyingMaterial(32,'kofxi-direct-session-v1').toString('hex');
  if(direct&&process.env.KOFXI_LIVE_AUTO==='1'){
    socket=continuity(socket,(key,abort)=>direct.control(side,host,port,key,abort),side,report,signal);
    socket.issueTicket();
  }
  socket.once('close',()=>{battle?.close()});
  socket.setNoDelay(true);
  const reader=createInterface({input:socket});
  const control=direct && process.env.KOFXI_LIVE_AUTO==='1' ? require('./live-control.cjs')({
    reader,socket,session,side,report,stopInputs:error=>battle?.close(error)
  }) : null;
  function fail(error){if(control)control.abort(error);else socket.destroy(error);}
  // Give the UDP retransmission timer (15s) priority over control inactivity.
  const idleMs=control ? 17000 : 15000;
  socket.setTimeout(idleMs,()=>fail(Error('Peer input timeout')));
  if(control && signal){
    const onExit=()=>control.abort(signal.reason);
    if(signal.aborted)onExit();
    else signal.addEventListener('abort',onExit,{once:true});
    socket.once('close',()=>signal.removeEventListener('abort',onExit));
  }
  const lines=control??reader[Symbol.asyncIterator]();
  report.exchange={side,host,port,frames:0};
  report.exchange.localAddress=socket.localAddress;
  report.exchange.peerAddress=socket.remoteAddress;
  const agree=async (kind,value)=>{
    control?.check();
    socket.write(JSON.stringify([session,side,kind,value])+'\n');
    const item=await lines.next();
    assert.ok(!item.done,'Peer disconnected');
    const peer=JSON.parse(item.value);
    assert.deepEqual(peer.slice(0,3),[session,side==='A'?'B':'A',kind]);
    if(kind==='identity' && process.env.KOFXI_LAUNCHER_UI) {
      assert.equal(typeof peer[3],'string','상대 실행 구성 응답이 올바르지 않습니다.');
      assert(peer.length===4 && peer[3]===value,'상대와 실행 구성이 다릅니다. 양쪽의 ISO, 시작 상태, 런처 버전과 자동 조절·입력 지연 설정을 확인하세요.');
    }else assert.deepEqual(peer,[session,side==='A'?'B':'A',kind,value]);
  };
  try {
      await agree('identity',report.identity);
    socket.setTimeout(idleMs);
    const key=direct && socket.exportKeyingMaterial(32,'kofxi-direct-udp-v1');
    const directOptions=direct && {side,key,port,remoteAddress:socket.remoteAddress,tag:data=>direct.tag(key,data)};
    battle=await bindInputs(socket.localAddress,session,side,fail,undefined,directOptions);
      const peerPort=await battle.discover(agree);
      battle.connect(socket.remoteAddress,peerPort);
      report.exchange.direct={localUdpPort:battle.port,peerUdpPort:peerPort};
  } catch(error) {
    if(control)throw control.abort(error);
    battle?.close(); socket.destroy(); throw error;
  }
  const wire=report.exchange.wire={columns:['ordinal','seq','inputRequested','inputReady','writeStart','writeReturned','writeCallback','dataCallback','lineReady','inputProcessed'],rows:[]};
  wire.transport='udp-v1';
  let ordinal=0;
  wire.columns.push('p1Mask','p2Mask','lastRxBeforeGap','firstRxAfterGap');
  const link={continuity:socket,agree,control,ping:()=>battle.ping(),hudPing:signal=>battle.ping(true,signal),
    beginIndependentMenu(){
      assert(process.env.KOFXI_TEST_PAIR_FREE_MENU);
      socket.setTimeout(60000);
    },
    async settleInputs(game,graph,proof) {
      control.check();
      const {frames,digest,network,sync}=graph;
      const {delay,window}=network;
      assert(direct && !socket.pending() && Number.isSafeInteger(game) && game>0 &&
        Number.isSafeInteger(frames) && frames>0 && sync.game===game && sync.checked===frames &&
        proof.game===game && proof.frames===frames && (delay===1 || delay===2) && window===4 &&
        [digest,proof.hash].every(v=>typeof v==='string' && /^[a-f0-9]{64}$/.test(v)),
        'Missing confirmed input proof');
      const last=frames+window-1+delay;
      assert.equal(wire.rows.length,proof.base+last,'Wrong final UDP input count');
      // Tail rows can contain real sampled inputs as well as drain padding.
      // Bind their actual contents, without transmitting masks or using them in game.
      const tail=require('node:crypto').createHash('sha256').update('u6-udp-tail-v1');
      for(let n=frames+1;n<=last;n++){
        const r=wire.rows[proof.base+n-1];
        assert(r && r[1]===n && r[9]>=0 && Number.isInteger(r[10]) && Number.isInteger(r[11]),
          'Missing final UDP delivery');
        tail.update(JSON.stringify([n,r[10],r[11]]));
      }
      const receipt=[game,frames,digest,proof.hash,delay,window,last,tail.digest('hex')];
      return battle.receipt(game,last,async()=>{
        await agree('live-udp-receipt-v1',receipt);
        control.check();
      });
    },
    async beginMatch(next) {
      await agree('finish-match',next-1);
      battle.beginMatch(next);
      if(process.env.KOFXI_COMPACT_LOG==='1' && process.env.KOFXI_MANUAL_MENU==='1')
        await require('./match-history.cjs').archiveMatch(report);
      await agree('begin-match',next);
    },
    async probeInput(seq,mask) {
      const row=Array(10).fill(-1);
      const result=await battle.inputs(seq,mask,0,row);
      result.receivedAt=row[7];
      socket.setTimeout(idleMs);
      return result;
    },
    async menuState(frame,state) {
      if(frame==='completed-games'&&control)return completedGames(socket,lines,session,side,state,control,idleMs);
      control?.check();
      socket.write(JSON.stringify([session,side,'menu',frame,state])+'\n');
      const item=await lines.next();
      assert.ok(!item.done,'Peer disconnected in rematch');
      const [id,from,type,n,peer]=JSON.parse(item.value);
      assert.deepEqual([id,from,type,n],[session,side==='A'?'B':'A','menu',frame]);
      return side==='A'?[state,peer]:[peer,state];
    },
    async inputs(seq,mask,vote,inputRequested,inputReady,onRemote) {
      control?.check();
      const row=[++ordinal,seq,inputRequested,inputReady,performance.now(),-1,-1,-1,-1,-1];
      wire.rows.push(row);
      const result=await battle.inputs(seq,mask,vote,row,onRemote);
      if(process.env.KOFXI_TEST_CORE_PACE==='1')result.timing=row;
      socket.setTimeout(idleMs);
      report.exchange.frames++;
      return result;
    },
    async timings(rows) {
      const peerRows=[];
      for(let i=0;i<rows.length;i+=150) {
        const batch=rows.slice(i,i+150);
        socket.write(JSON.stringify([session,'timings',side,i,batch])+'\n');
        const item=await lines.next();
        assert.ok(!item.done,'Peer disconnected during timing transfer');
        const [id,type,from,start,peer]=JSON.parse(item.value);
        assert.deepEqual([id,type,from,start],[session,'timings',side==='A'?'B':'A',i]);
        assert.ok(Array.isArray(peer) && peer.length===batch.length);
        peer.forEach((row,j)=>assert.ok(Array.isArray(row) && row.length===batch[j].length && row[0]===i+j+1 && row.every(Number.isFinite)));
        peerRows.push(...peer);
      }
      return peerRows;
    },
    close(){battle.close();if(control)control.close();else socket.end();}
  };
  return (function installMenuDuplex(link,lines,socket,session,side,assert){
  const control=link.control,peer=side==='A'?'B':'A';
  const kind='menu-duplex-v1',maxBytes=8192;
  const read=lines.next.bind(lines);
  let owner=null,busy=false,legacyRead=false,epoch=0;

  // Lock before any write, including while a legacy exchange awaits its reply.
  for(const name of ['agree','menuState','timings','beginMatch','settleInputs']){
    const original=link[name];
    link[name]=async function(...args){
      assert(!owner&&!busy&&!legacyRead,'Menu control busy');
      busy=true;
      try{return await original.apply(this,args);}
      finally{busy=false;}
    };
  }
  const begin=link.beginIndependentMenu;
  link.beginIndependentMenu=function(...args){
    assert(!owner&&!busy&&!legacyRead,'Menu control busy');
    return begin.apply(this,args);
  };
  if(control){
    control.next=function(){
      assert(!owner&&!legacyRead,'Menu control busy');
      const pending=read();
      legacyRead=true;
      return pending.finally(()=>{legacyRead=false;});
    };
  }
  link.menuDuplex=function(tag){
    assert(control&&control===lines&&(side==='A'||side==='B'),'Expected live control');
    control.check();
    assert(!owner&&!busy&&!legacyRead,'Menu control busy');
    assert(typeof tag==='string'&&tag.length>=1&&tag.length<=128&&!/[\x00-\x1f\x7f]/.test(tag),'Invalid menu tag');
    const generation=++epoch;
    assert(Number.isSafeInteger(generation));
    let tx=0,rx=0,sentEnd=false,receivedEnd=false,reading=false;
    const token={};
    owner=token;
    function check(){
      assert(owner===token,'Inactive menu channel');
      control.check();
    }
    return {
      send(packet){
        check();
        assert(!sentEnd,'Menu output ended');
        assert(packet===null||Array.isArray(packet),'Invalid menu packet');
        assert(Number.isSafeInteger(tx+1));
        const line=JSON.stringify([session,side,kind,tag,generation,tx+1,packet]);
        assert(Buffer.byteLength(line)<=maxBytes,'Menu record too large');
        assert(packet===null||Array.isArray(JSON.parse(line)[6]),'Invalid serialized menu packet');
        assert(socket.writable&&!socket.destroyed,'Menu socket closed');
        assert(socket.writableLength+Buffer.byteLength(line)+1<=65536,'Menu write backlog');
        // A false return still means accepted by Node. Never resend the frame.
        try{socket.write(line+'\n');}
        catch(error){throw control.abort(error);}
        tx++;
        sentEnd=packet===null;
      },
      async receive(){
        check();
        assert(!receivedEnd&&!reading,'Menu input ended or busy');
        reading=true;
        try{
          const item=await read();
          check();
          assert(!item.done,'Peer disconnected during menu');
          assert(typeof item.value==='string'&&Buffer.byteLength(item.value)<=maxBytes,'Menu record too large');
          const row=JSON.parse(item.value);
          assert(Array.isArray(row)&&row.length===7&&row[0]===session&&row[1]===peer&&
            row[2]===kind&&row[3]===tag&&row[4]===generation&&
            Number.isSafeInteger(row[5])&&row[5]===rx+1,'Invalid menu header or sequence');
          const packet=row[6];
          assert(packet===null||Array.isArray(packet),'Invalid menu payload');
          rx++;
          receivedEnd=packet===null;
          return packet;
        }catch(error){throw control.abort(error);}
        finally{reading=false;}
      },
      close(){
        check();
        assert(sentEnd&&receivedEnd&&!reading,'Incomplete menu close');
        owner=null;
      }
    };
  };
  return link;
})(link,lines,socket,session,side,assert);
};

'use strict';
// Included in pair-live. UDP and the original confirmed stream keep their own state.
function continuity(raw,open,side,report,signal){
 const check=require('node:assert/strict'),crypto=require('node:crypto');
 const {Duplex}=require('node:stream');
 const address=raw.remoteAddress,local=raw.localAddress;
 const uuid=key=>[key.slice(0,8),key.slice(8,12),key.slice(12,16),key.slice(16,20),key.slice(20)].join('-');
 const derive=label=>uuid(raw.exportKeyingMaterial(16,'kofxi-u6-'+label).toString('hex'));
 let key=derive('restore-1'),current=raw,round=null,repair=null,stopped=false,attempts=0,timeout=0,deadline=0;
 const ticket=derive('new-session-1'),oldExport=raw.exportKeyingMaterial.bind(raw);
 const stream=new Duplex({
  read(){if(!repair)current.resume()},
  write(buf,enc,done){
   if(repair)return done(Error('Session changed during reconnect'));
   current.write(buf);done();
  },
  final(done){stopped=true;current.end();done()},
  destroy(err,done){stopped=true;current.destroy();done(err)}
 });
 Object.assign(stream,{localAddress:local,remoteAddress:address,exportKeyingMaterial:oldExport,
  setNoDelay(){current.setNoDelay(true)},
  setTimeout(ms,cb){timeout=ms;if(cb)stream.once('timeout',cb);current.setTimeout(ms)},
  beginRound(game){check(!round&&!repair);round={game,n:0,base:report.exchange.wire.rows.length,proof:crypto.createHash('sha256').update('u6-confirmed-input-v1')} },
  commit(n,hash,masks){
   check(round&&n===round.n+1&&Array.isArray(masks)&&masks.length===2&&masks.every(m=>Number.isInteger(m)&&m>=0&&m<=65535));
   // Bind the game-accepted masks to the ordered UDP delivery itself.
   const row=report.exchange.wire.rows[round.base+n-1];
   check(row && row[1]===n && row[9]>=0 && row[10]===masks[0] && row[11]===masks[1],
     'Confirmed input differs from UDP delivery');
   round.proof.update(JSON.stringify([n,hash,masks]));round.n=n;
  },
  endRound(game,frames){
   check(!repair && round && round.game===game && round.n===frames && frames>0);
   const proof={game,frames,base:round.base,hash:round.proof.digest('hex')};
   round=null;
   return proof;
  },
  pending(){return repair},
  issueTicket(){
   const name=process.env.KOFXI_RETURN_PIPE;
   if(!/^KxiU6[a-f0-9]{32}$/.test(name||''))return;
   const pipe=require('node:net').connect('\\\\.\\pipe\\'+name);
   pipe.setTimeout(2000,()=>pipe.destroy());
   pipe.on('error',()=>pipe.destroy());pipe.once('connect',()=>pipe.end(ticket));
  }
 });
 function recordFailure(reason,phase){
  if(report.resumeFailure||report.firstFailure)return;
  report.resumeFailure={reason,phase,observedBy:side,game:round?.game??report.location?.game??0,
   frame:round?.n??0,attempt:attempts};
 }
 function attach(s){
  let partial=Buffer.alloc(0),lost=false;
  s.setNoDelay(true);s.setTimeout(timeout);
  s.on('timeout',()=>{if(current===s)stream.emit('timeout')});
  s.on('data',b=>{
   if(stopped||lost||current!==s)return;
   const data=partial.length?Buffer.concat([partial,b]):b;
   const k=data.lastIndexOf(10)+1;
   partial=data.subarray(k);
   if(partial.length>65536)return stream.destroy(Error('Control overflow'));
   if(k&&!stream.push(data.subarray(0,k)))s.pause();
  });
  const fail=()=>{
   if(lost||current!==s)return;
   lost=true;s.destroy();
   if(stopped||stream.destroyed){stream.push(null);return}
   if(!round||!round.n||partial.length||repair||attempts||!stream.checkpoint){
    recordFailure(attempts?'repeat-loss':partial.length?'partial-record':!round?'outside-round':!round.n?'no-confirmation':'no-checkpoint','eligibility');
    return stream.destroy(Error('Peer disconnected'));
   }
   deadline=Date.now()+3000;
   const abort=new AbortController(),timer=setTimeout(()=>{if(!abort.signal.aborted)recordFailure("timeout",step);abort.abort()},3000);
   const quit=()=>abort.abort();signal?.addEventListener('abort',quit,{once:true});
   repair=recover(abort.signal).catch(()=>{stream.destroy(Error('Peer disconnected during verified resume'));throw Error('Peer disconnected')})
    .finally(()=>{clearTimeout(timer);signal?.removeEventListener('abort',quit)});
   repair.catch(()=>{});
  };
  s.on('error',fail);s.once('end',fail);s.once('close',fail);
 }
 function proof(){
  const counts=stream.checkpoint();
  check(round&&round.n>0&&counts&&round.game===counts.game&&!counts.final);
  check(counts.sent===counts.received&&counts.sent===counts.checked&&counts.checked<=round.n&&round.n-counts.checked<60);
  return JSON.stringify(['resume-1',report.identity,report.battle.signature,round.game,round.n,counts.checked,round.proof.copy().digest('hex')]);
 }
 let step="connect";
 async function recover(signal){
  ++attempts;
  let fresh;
  try{
   fresh=await open(key,signal);key=null;
   step="endpoint";
   check(!stopped&&fresh.remoteAddress===address&&fresh.localAddress===local&&fresh.authorized!==undefined);
   const abort=()=>fresh.destroy();signal.addEventListener('abort',abort,{once:true});
   signal.throwIfAborted();
   step="checkpoint";
   const localProof=proof();
   const exchange=async label=>{
    step=label;
    const tx=Buffer.from(JSON.stringify([side,label,localProof])+'\n');
    const want=Buffer.from(JSON.stringify([side==='A'?'B':'A',label,localProof])+'\n');
    fresh.write(tx);
    let pos=0;
    while(pos<want.length){
     const buf=fresh.read(want.length-pos);
     if(buf){
      check(buf.equals(want.subarray(pos,pos+buf.length)));pos+=buf.length;
     }else{
      check(!fresh.destroyed&&!fresh.readableEnded);
      await new Promise((resolve,reject)=>{
       const clear=()=>{fresh.off('readable',read);fresh.off('error',fail);fresh.off('close',fail);fresh.off('end',fail)};
       const read=()=>{clear();resolve()},fail=()=>{clear();reject(Error('Resume interrupted'))};
       fresh.once('readable',read);fresh.once('error',fail);fresh.once('close',fail);fresh.once('end',fail);
      });
     }
    }
    step=label+"-recheck";
    check(!stopped&&Date.now()<deadline&&proof()===localProof&&!signal.aborted);
   };
   await exchange('verify');await exchange('accept');
   signal.removeEventListener('abort',abort);
   current=fresh;repair=null;attach(fresh);fresh.resume();
   report.resume={game:round.game,frame:round.n,verified:true};
  }catch(e){
   const mismatch=e?.code==='ERR_ASSERTION';
   const reason=signal.aborted?'cancelled':step==='connect'?'connection-failed':
     step==='endpoint'?'endpoint-check':step==='checkpoint'?'checkpoint-invalid':
     step.endsWith('-recheck')?(Date.now()>=deadline?'timeout':stopped?'cancelled':'local-state-changed'):
     mismatch?'proof-mismatch':'interrupted';
   recordFailure(reason,step);
   fresh?.destroy();throw e}
 }
 attach(raw);
 return stream;
}

// The authenticated control channel and its 16 KiB line guard stay in force.
// Exchange exactly one record per side per turn, including asymmetric tails.
async function completedGames(socket,lines,session,side,state,control,idleMs){
 const {createHash}=require('node:crypto')
 const peer=side==='A'?'B':'A', tag='completed-games', block=12000
 const count=state.games.length
 assert(Number.isSafeInteger(count)&&count>0)
 const legacy=(who,s)=>[session,who,'menu',tag,s]
 const exact=(a,b)=>Array.isArray(a)&&a.length===b.length&&b.every((x,i)=>a[i]===x)
 const fingerprint=b=>createHash('sha256').update(b).digest('hex')
 const plain=Buffer.from(JSON.stringify(legacy(side,state)))
 const fragmented=plain.length>16384
 const mine=fingerprint(plain), parts=fragmented?Math.ceil(plain.length/block):0
 const limit=16384*(count+1)
 assert(plain.length<=limit,'Completion data exceeds local match bound')
 const start=performance.now()
 let timer
 function checkPair(packet){
  assert(Array.isArray(packet)&&packet.length===5&&exact(packet.slice(0,4),[session,peer,'menu',tag]),'Completion header')
  const other=packet[4]
  assert(Array.isArray(other?.games)&&other.games.length===count,'Completion count')
  for(let i=0;i<count;i++){
   const a=state.games[i],b=other.games[i]
   assert(a.digest===b?.digest&&typeof a.digest==='string'&&a.frames===b.frames&&a.ko===b.ko&&a.winner===b.winner,'Completion mismatch')
   assert.deepEqual(a.score,b.score)
  }
  return side==='A'?[state,other]:[other,state]
 }
 async function turn(msg){
  control?.check()
  const line=JSON.stringify(msg)
  assert(line.length<=16384&&Buffer.byteLength(line)<=16384,'Completion record too large')
  socket.write(line+'\n')
  const item=await lines.next()
  assert(!item.done,'Completion disconnected')
  assert(Buffer.byteLength(item.value)<=16384,'Completion record too large')
  const m=JSON.parse(item.value)
  assert(Array.isArray(m)&&m[0]===session&&m[1]===peer,'Completion peer')
  return m
 }
 const intro='end-open-v1',part='end-block-v1',receipt='end-receipt-v1'
 try{
  const head=await turn(fragmented?[session,side,intro,count,plain.length,parts,mine]:legacy(side,state))
  const split=head[2]===intro
  if(!fragmented&&!split)return checkPair(head)
  const remain=idleMs-(performance.now()-start)
  assert(remain>0,'Completion timeout')
  timer=setTimeout(()=>control.abort(Error('Completion timeout')),remain)
  const remote=split?head[4]:0, chunks=split?head[5]:0
  if(split){
   assert(head.length===7&&head[3]===count&&Number.isSafeInteger(remote)&&remote>16384&&remote<=limit&&chunks===Math.ceil(remote/block)&&typeof head[6]==='string'&&/^[a-f0-9]{64}$/.test(head[6]),'Completion envelope')
  }else checkPair(head)
  const collected=[]
  for(let i=0;i<Math.max(parts,chunks);i++){
   const data=i<parts?plain.subarray(i*block,(i+1)*block).toString('base64'):null
   const row=await turn([session,side,part,i,data])
   assert(row.length===5&&row[2]===part&&row[3]===i,'Completion sequence')
   if(i>=chunks){assert.equal(row[4],null);continue}
   assert(typeof row[4]==='string')
   const bytes=Buffer.from(row[4],'base64')
   assert(bytes.length===Math.min(block,remote-i*block)&&bytes.toString('base64')===row[4],'Completion block size')
   collected.push(bytes)
  }
  const raw=split?Buffer.concat(collected):Buffer.from(JSON.stringify(head))
  const digest=fingerprint(raw)
  if(split)assert(raw.length===remote&&digest===head[6],'Completion integrity')
  const packet=JSON.parse(raw.toString('utf8'))
  assert(raw.equals(Buffer.from(JSON.stringify(packet))),'Completion encoding')
  const result=checkPair(packet)
  const ack=await turn([session,side,receipt,count,digest])
  assert(exact(ack,[session,peer,receipt,count,mine]),'Completion receipt')
  assert(performance.now()-start<=idleMs,'Completion timeout')
  control.check()
  return result
 }catch(err){throw control.abort(err)}
 finally{clearTimeout(timer)}
}

