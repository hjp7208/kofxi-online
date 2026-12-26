const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const net = require('node:net');
const tls = require('node:tls');
const {once} = require('node:events');
const {setTimeout: pause} = require('node:timers/promises');

function portNumber(value) {
  assert(/^\d{1,5}$/.test(value) && Number(value)>0 && Number(value)<=65535, '포트는 1~65535 사이로 입력하세요.');
  return Number(value);
}
function endpoint(value) {
  const parts=value.trim().split(':');
  assert(parts.length===2 && net.isIPv4(parts[0]) && parts[0]!=='0.0.0.0', '호스트 IPv4:포트를 입력하세요.');
  return {host:parts[0], port:portNumber(parts[1])};
}

async function control(side,host,port,code,signal) {
  signal?.throwIfAborted();
  assert(/^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i.test(code),'방 코드 형식이 올바르지 않습니다.');
  const key=Buffer.from(code.replaceAll('-',''),'hex');
  // Restrict both ends to PSK-only TLS. The room code is never sent to the peer.
  const options={minVersion:'TLSv1.2',maxVersion:'TLSv1.2',ciphers:'PSK-AES128-GCM-SHA256'};
  if(side==='A'){
    const server=tls.createServer({...options,handshakeTimeout:8000,
      pskCallback:(_socket,identity)=>identity==='kofxi-direct-v1'?key:null});
    const timer=setTimeout(()=>server.emit('error',Error('참가 대기 시간이 지났습니다.')),1800000);
    try {
      const accepted=once(server,'secureConnection',{signal});
      server.listen(port,host);
      const [socket]=await accepted;
      return socket;
    } catch(error) { throw signal?.reason??error; }
    finally { clearTimeout(timer);server.close(); }
  }
  const deadline=Date.now()+30000;
  for(;;){
    signal?.throwIfAborted();
    // PSK authentication uses the shared room code without a certificate chain.
    const socket=tls.connect({...options,host,port,rejectUnauthorized:false,
      pskCallback:()=>({identity:'kofxi-direct-v1',psk:key})});
    const timer=setTimeout(()=>socket.destroy(Error('호스트 TCP 연결 시간 초과')),8000);
    try {await once(socket,'secureConnect',{signal});return socket;}
    catch(e){socket.destroy();signal?.throwIfAborted();if(e.code!=='ECONNREFUSED'||Date.now()>=deadline)throw e;}
    finally {clearTimeout(timer);}
    await pause(250);
  }
}
function tag(key,data) {
  return crypto.createHmac('sha256',key).update(data).digest().subarray(0,16);
}

// B initiates on the same socket that will send inputs. A learns the NAT-mapped
// source port. Keep answering retries until both peers confirm over TCP.
async function discover(socket,{side,key,remoteAddress,port},agree) {
  const hello=tag(key,'direct-hello'), ack=tag(key,'direct-ack');
  let peerPort,interval,timeout,handle,closed;
  try {
    await new Promise((resolve,reject)=>{
      const send=(message,to)=>socket.send(message,to,remoteAddress,e=>{if(e)reject(e)});
      handle=(msg,from)=>{
        if(from.address!==remoteAddress)return;
        if(side==='A' && msg.equals(hello) && (!peerPort || from.port===peerPort)){
          peerPort=from.port;send(ack,peerPort);resolve();
        }else if(side==='B' && from.port===port && msg.equals(ack)){
          peerPort=port;resolve();
        }
      };
      closed=()=>reject(Error('UDP socket closed during direct setup'));
      socket.once('close',closed);
      socket.on('message',handle);
      timeout=setTimeout(()=>reject(Error('직접 UDP 응답 시간 초과. 호스트의 UDP 포워딩과 방화벽을 확인하세요.')),12000);
      if(side==='B'){send(hello,port);interval=setInterval(()=>send(hello,port),200);}
    });
    clearInterval(interval);
    await agree('direct-udp-ready',port);
    return peerPort;
  } finally {
    clearTimeout(timeout);clearInterval(interval);socket.off('message',handle);socket.off('close',closed);
  }
}
module.exports={portNumber,endpoint,control,tag,discover};
