const assert = require('node:assert/strict');
const dgram = require('node:dgram');
const {once} = require('node:events');

const retryMs = 20, timeoutMs = 15000, windowSize = 16;
const validMask = n => Number.isInteger(n) && n >= 0 && (n & 0x3f0f) === n;
const validVote = n => [0,1,2].includes(n);

module.exports = async function bindInputs(address, session, side, onFailure,trace,direct) {
  const socket = dgram.createSocket('udp4');
  const listening = once(socket,'listening');
  socket.bind(direct && side==='A'?direct.port:0,address);
  try {await listening;} catch(e){socket.close();throw e;}
  const port = socket.address().port;
  const outgoing = new Map(), incoming = new Map(), waiting = new Map();
  let match = 1, matchKey = session;
  let issued = 0, received = 0, delivered = 0, peer, timer, failure;
  let lastDatagram=-1, lastGap=[-1,-1];
  const probes = new Map();
  let nextProbe = 0, displayId = 2**40;
  const displayProbe = id => Number.isSafeInteger(id) && id > 2**40;

  // A cumulative receipt is only valid after every request, including
  // padding, has paired with its authenticated in-order remote input.
  let finishing=false, sealed=false;
  function complete(game,last){
    if(failure)throw failure;
    assert(direct && peer && game===match && Number.isSafeInteger(last) && last>0 &&
      last===issued && received===last && delivered===last && !incoming.size && !waiting.size,
      'Incomplete final UDP input');
    let i=last-outgoing.size;
    for(const [id,r] of outgoing){
      assert(id===++i && r.seq===id && r.data[0]===id,'Non-contiguous final UDP ACK');
      if(performance.now()-r.start>timeoutMs)throw Error('UDP input timeout at '+r.seq);
    }
  }
  function close(error = Error('Battle input channel closed')) {
    if (failure) return;
    failure = error;
    clearInterval(timer);
    for (const finish of probes.values()) finish(null);
    socket.close();
    for (const job of waiting.values()) job.reject(error);
    waiting.clear();
    outgoing.clear();
    incoming.clear();
  }
  function fail(error) {
    if (failure) return;
    close(error);
    onFailure(error);
  }
  socket.on('error',fail);
  function sendProbe(kind,id) {
    const payload=Buffer.from(JSON.stringify([matchKey,side,kind,id]));
    const msg=direct?Buffer.concat([direct.tag(payload),payload]):payload;
    socket.send(msg,peer.port,peer.address,error=>{if(error && !displayProbe(id))fail(error);});
  }
  function ping(display = false, signal) {
    assert(peer && !failure);
    const id=display ? ++displayId : ++nextProbe, start=performance.now();
    return new Promise(resolve=>{
      const timeout=setTimeout(()=>finish(null),1500);
      function finish(value) {
        clearTimeout(timeout);
        signal?.removeEventListener('abort', cancel);
        probes.delete(id);
        resolve(value);
      }
      function cancel() { finish(null); }
      if (signal?.aborted) return cancel();
      signal?.addEventListener('abort', cancel, {once:true});
      probes.set(id,at=>finish(at===null?null:at-start));
      sendProbe('rtt-ping',id);
    });
  }
  function send(records,reason='input') {
    const packet=[matchKey,side,received,records.map(r=>r.data)];
    if(trace)packet.push(trace.send(reason,records));
    const payload = Buffer.from(JSON.stringify(packet));
    const msg = direct?Buffer.concat([direct.tag(payload),payload]):payload;
    const firstWrites = records.filter(r=>r.row[6]<0);
    socket.send(msg,peer.port,peer.address,error=>{
      if (error) return fail(error);
      if(trace)trace.sent(packet[4]);
      for (const r of firstWrites) if (r.row[6]<0) r.row[6]=performance.now();
    });
  }
  function drain() {
    while (waiting.has(delivered+1) && incoming.has(delivered+1)) {
      const id = ++delivered, job = waiting.get(id), remote = incoming.get(id);
      const [,seq,mask,vote] = remote.data;
      assert.equal(seq,job.seq,'Battle input sequence mismatch');
      if (vote && job.vote) assert.equal(vote,job.vote,'Winner mismatch');
      waiting.delete(id);
      incoming.delete(id);
      const masks = side==='A'?[job.mask,mask]:[mask,job.mask];
      job.row[7]=remote.at;
      job.row[8]=remote.ready;
      job.row[9]=performance.now();
      job.row.push(...masks,...remote.gap);
      job.resolve({masks,winner:vote && job.vote});
      // Publish only validated, in-order inputs, including a release to zero.
      job.onRemote?.(mask);
    }
  }
  socket.on('message',(msg,from)=>{
    if(direct){
      if(!peer || from.address!==peer.address || from.port!==peer.port || msg.length<17 || msg.length>1416)return;
      const body=msg.subarray(16);
      if(!require('node:crypto').timingSafeEqual(msg.subarray(0,16),direct.tag(body)))return;
      msg=body;
    }
    if (!peer || failure || msg.length>1400 || from.address!==peer.address || from.port!==peer.port) return;
    const at=performance.now();
    let packet;
    try {packet=JSON.parse(msg)} catch {return}
    if (!Array.isArray(packet)) return;
    const [key,sender,ack,records]=packet;
    if (key!==matchKey || sender!==(side==='A'?'B':'A')) return;
    if (ack==='rtt-ping' || ack==='rtt-pong') {
      if (!Number.isSafeInteger(records) || records<1) return;
      if (ack==='rtt-ping') sendProbe('rtt-pong',records);
      else probes.get(records)?.(at);
      return;
    }
    if (!Number.isSafeInteger(ack) ||
        ack<0 || ack>issued || !Array.isArray(records) || records.length>windowSize) return;
    for (const r of records) {
      if (!Array.isArray(r) || r.length!==4) return;
      const [id,seq,mask,vote]=r;
      if (!Number.isSafeInteger(id) || id<1 || id>delivered+windowSize ||
          !Number.isSafeInteger(seq) || seq<1 || !validMask(mask) || !validVote(vote)) return;
    }
    try {
      if(trace)trace.receive(packet[4],at);
      if(lastDatagram>=0 && at-lastDatagram>=40) lastGap=[lastDatagram,at];
      lastDatagram=at;
      if(finishing)assert(records.every(r=>r[0]<=issued),'Unexpected input after final UDP sequence');
      for (const id of outgoing.keys()) if (id<=ack) outgoing.delete(id);
      for (const data of records) {
        const id=data[0];
        if (id<=delivered) continue;
        const saved=incoming.get(id);
        if (saved) assert.deepEqual(saved.data,data,'Conflicting duplicate input');
        else incoming.set(id,{data,at,ready:performance.now(),gap:lastGap});
      }
      while (incoming.has(received+1)) received++;
      if (records.length) send([],'ack'); // A lost ACK is repeated on duplicate data.
      drain();
    } catch(error) {fail(error)}
  });
  return {port,close,ping,
    discover:direct?(agree)=>require('./direct-ip.cjs').discover(socket,direct,agree):undefined,
    async receipt(game,last,agreeFinal) {
      assert(!finishing && !sealed,'Duplicate final UDP receipt');
      complete(game,last);
      finishing=true;
      const pending=outgoing.size;
      // Keep the normal retry and timeout active until the authenticated
      // peer explicitly attests to the same complete transcript.
      await agreeFinal();
      complete(game,last);
      const viaControl=outgoing.size;
      outgoing.clear();
      sealed=true;
      return {last,pending,viaControl};
    },
    beginMatch(next) {
      assert.ok(!failure && !waiting.size && !incoming.size && next===match+1,'Unsettled battle transition');
      assert(sealed && !outgoing.size,'Missing final UDP receipt');
      finishing=sealed=false;
      match=next;
      matchKey=session+'/'+match;
      issued=received=delivered=0;
      lastDatagram=-1;
      lastGap=[-1,-1];
    },
    connect(address,port) {
      assert.ok(Number.isInteger(port) && port>0 && port<=65535);
      peer={address,port};
      timer=setInterval(()=>{
        const now=performance.now();
        for (const jobs of [outgoing,waiting]) {
          const oldest=jobs.values().next().value;
          if (oldest && now-oldest.start>timeoutMs) return fail(Error('UDP input timeout at '+oldest.seq));
        }
        if (outgoing.size) send([...outgoing.values()],'retry');
      },retryMs);
    },
    async inputs(seq,mask,vote,row,onRemote) {
      if (failure) throw failure;
      assert.ok(peer && validMask(mask) && validVote(vote));
      assert(!finishing && seq===issued+1 && vote===0,'Invalid online UDP sequence');
      assert.ok(outgoing.size<windowSize && waiting.size<windowSize,'Battle input window exceeded');
      const id=++issued, start=performance.now();
      const record={seq,start,row,data:[id,seq,mask,vote]};
      return new Promise((resolve,reject)=>{
        outgoing.set(id,record);
        waiting.set(id,{seq,start,row,mask,vote,resolve,reject,onRemote});
        send([...outgoing.values()]);
        row[5]=performance.now();
        try {drain()} catch(error) {fail(error)}
      });
    }
  };
};
