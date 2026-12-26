const assert=require('node:assert/strict');

// The snapshot for the first speculative frame starts a new restorable suffix.
module.exports=async function match({local,initialRemote,readMask,exchange,core,confirm,isEnd,onRepair=()=>{},depth=4,onWait=()=>{},finishInputs,skipKnownCheckpoint=false,onKnownStep=()=>{}}){
  const normalCore=core;
  if(process.env.KOFXI_TEST_REPLAY_CHECKPOINTS)core=require('./replay-checkpoints.cjs')(core);
  assert(Number.isInteger(depth) && depth>=1 && depth<=4);
  const pending=[], remote=1-local;
  let confirmedRemote=initialRemote, frame=0, last, failure;
  function submit(n,mask,padding=false){
    const entry={frame:n,mask};
    entry.arrival=exchange(n,mask,known=>{entry.actual=known;}).then(packet=>{
      if(!padding)assert.equal(packet.masks[local],mask);
      entry.actual=packet.masks[remote];
    }).catch(error=>{failure=error;});
    return entry;
  }
  async function advance(entry,prediction,executor=core){
    const masks=local===0?[entry.mask,prediction]:[prediction,entry.mask];
    entry.used=prediction;
    entry.state=await executor.step(entry.frame,masks);
  }
  async function synchronize(){
    if(failure)throw failure;
    let prediction=confirmedRemote;
    const mismatch=pending.findIndex(entry=>{
      prediction=entry.actual??prediction;
      return entry.used!==prediction;
    });
    if(mismatch>=0){
      const first=pending[mismatch], age=pending.length-1-mismatch;
      await core.restore(first.frame-1,age);
      try{
        prediction=mismatch?pending[mismatch-1].used:confirmedRemote;
        // Only the settled prefix can lose its intermediate snapshots. Keep a
        // contiguous suffix for late input and a confirmed end before overshoot.
        let retainSuffix=!process.env.KOFXI_TEST_SKIP_CONFIRMED_RESAVE ||
          pending.slice(0,mismatch).some(e=>e.actual!==e.used || isEnd(e.state));
        for(const entry of pending.slice(mismatch)){
          retainSuffix ||= entry.actual===undefined;
          if(entry!==first && retainSuffix)await core.save(entry.frame-1);
          prediction=entry.actual??prediction;
          await advance(entry,prediction);
          retainSuffix ||= isEnd(entry.state);
        }
      }finally{await core.resume();}
      onRepair(first.frame,age+1);
      // More inputs can arrive during replay, including for earlier steps.
      return synchronize();
    }
    while(pending.length && pending[0].actual!==undefined){
      const entry=pending.shift();
      confirmedRemote=entry.actual;
      last=entry.state;
      confirm(entry.frame,last,local===0?[entry.mask,entry.actual]:[entry.actual,entry.mask]);
      if(isEnd(last)){
        if(pending.length){
          await core.restore(entry.frame,pending.length-1);
          await core.resume();
        }
        // Both peers drain through the same sequence even if one speculated
        // past the confirmed end. Padding never enters the emulator.
        for(let n=frame+1;n<=entry.frame+depth-1;n++)pending.push(submit(n,0,true));
        if(finishInputs)await finishInputs(entry.frame+depth-1);
        await Promise.all(pending.map(e=>e.arrival));
        if(failure)throw failure;
        return true;
      }
    }
    return false;
  }
  for(;;){
    if(await synchronize())return last;
    if(pending.length===depth || (pending.length && isEnd(pending.at(-1).state))){
      const begin=performance.now();
      const reason=pending.length===depth?'window':'result';
      await pending[0].arrival;
      onWait({frame:pending[0].frame,reason,ms:performance.now()-begin});
      continue;
    }
    const entry=submit(++frame,await readMask());
    if(skipKnownCheckpoint && pending.length===0 && entry.actual!==undefined){
      // No unresolved input can invalidate this step. Do not append it to
      // the previous snapshot's replay history. A later prediction saves anew.
      pending.push(entry);
      await advance(entry,entry.actual,normalCore);
      onKnownStep();
      continue;
    }
    await core.save(frame-1,pending.length===0);
    if(failure)throw failure;
    const prior=pending.at(-1);
    pending.push(entry);
    await advance(entry,entry.actual??prior?.actual??prior?.used??confirmedRemote);
  }
};
