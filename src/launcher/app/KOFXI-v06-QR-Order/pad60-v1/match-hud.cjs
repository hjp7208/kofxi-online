const assert=require('node:assert/strict');

// Local PINE messages only. A correction may replay a checkpoint prefix,
// so use the repair event's logical depth, not the number of core steps.
module.exports=function matchHud(sendPacket){
  let packets, pending, openingTimer;
  const rtt = require('./native-rtt.cjs')();
  return {
    begin({delay,window},timer,probe){
      rtt.begin(probe, process.env.KOFXI_HUD_POSITION);
      assert(Number.isInteger(delay) && delay>=0 && delay<=99);
      assert(Number.isInteger(window) && window>=1 && window<=4);
      assert(Number.isInteger(timer) && timer>0);
      packets=Array.from({length:window+1},(_,depth)=>Buffer.from([0xf6,delay,window,depth]));
      openingTimer=timer;
      pending=null;
    },
    confirmTimer(timer){
      // During READY the game's timer slides through the top of the screen.
      if(openingTimer!==null && timer<openingTimer){
        openingTimer=null;
        pending=packets[0];
        rtt.show();
      }
    },
    repair(depth){
      assert(Number.isInteger(depth) && depth>0 && depth<packets.length);
      if(openingTimer===null)pending=packets[depth];
    },
    attach(request){
      if (request[0] === 0xf5) return request;
      const sample = rtt.take();
      if (!pending && !sample) return request;
      const combined = Buffer.concat([pending, sample, request].filter(Boolean));
      pending=null;
      return combined;
    },
    stopRtt: rtt.stop,
    async hide(){
      rtt.stop();
      packets=pending=openingTimer=null;
      await sendPacket(Buffer.from([0xf6,0,0,0]));
    }
  };
};

// The same black frame spans both the peer wait and network/input preparation.
// Poll between menu requests. Only arm a timer while startup has exclusive use
// of PINE, then drain the last command before the first battle request.
module.exports.introLabel=function introLabel(now=()=>performance.now()){
  let signal,deadline,timer,pending,visible=false;
  async function show(){
    visible=true;
    await signal(true);
  }
  function schedule(){
    const ms=deadline-now();
    if(ms>0)timer=setTimeout(schedule,Math.ceil(ms));
    else pending=show().catch(error=>error);
  }
  return {
    async poll(parkedAt,send){
      if(!signal){signal=send;deadline=parkedAt+500;}
      if(!visible && now()>=deadline)await show();
    },
    startPreparation(){
      if(signal && !visible)schedule();
    },
    async finish(){
      clearTimeout(timer);
      const error=await pending;
      pending=undefined;
      const hide=visible && signal;
      signal=undefined;
      visible=false;
      if(hide)await hide(false);
      if(error)throw error;
    }
  };
};
