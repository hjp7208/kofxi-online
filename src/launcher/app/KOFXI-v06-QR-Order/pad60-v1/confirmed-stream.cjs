const assert = require('node:assert/strict');

// Only confirmed frames enter the stream. The existing SHA-256 values are
// batched on the authenticated control channel, never on the input path.
const period = 60;
const maxPending = 3;
function confirmedStream(send) {
  let state, batch = [], sent = 0, received = 0, final = false;
  const local = [], remote = [];
  // Retain only the decoded, committed rows. Up to three blocks may be in
  // transit, plus a partial block and context preceding the disputed frame.
  const recent = new Array(period*(maxPending+2));
  function compare() {
    while (local.length && remote.length) {
      const a = local.shift(), b = remote.shift();
      for (let i=0;i<Math.max(a.length,b.length);i++) {
        if (a[i]!==b[i]) {
          const frame=state.checked+1;
          throw Object.assign(Error('전투 상태 불일치 · 경기 '+state.game+' · '+frame+'F'),
            {reason:'desync',game:state.game,frame});
        }
        state.checked++;
      }
      state.blocks++;
    }
    if (local.length>maxPending || remote.length>maxPending)
      throw Object.assign(Error('확정 상태 대조 응답 지연'),{reason:'sync-timeout'});
  }
  function flush() {
    if (!batch.length) return;
    const values=batch;
    batch=[];
    send([state.game,sent+1,Buffer.from(values.join(''),'hex').toString('base64')]);
    local.push(values);
    sent+=values.length;
    compare();
  }
  return {
    checkpoint(){return state&&{game:state.game,checked:state.checked,sent,received,final}},
    start(game) {
      assert(!state && Number.isSafeInteger(game) && game>0);
      state={game,period,checked:0,blocks:0};
      recent.fill(undefined);
      sent=received=0;
      final=false;
      return state;
    },
    confirm(frame,hash,decoded) {
      assert(state && frame===sent+batch.length+1 && hash.length===64);
      if(decoded){
        assert.equal(decoded.frame,frame);
        recent[frame%recent.length]=decoded;
      }
      batch.push(hash);
      if(batch.length===period)flush();
    },
    evidence(game,frame) {
      if(!state || state.game!==game || !Number.isSafeInteger(frame) || frame<1)return null;
      const rows=[];
      for(let i=Math.max(1,frame-period);i<=frame+period;i++){
        const row=recent[i%recent.length];
        if(row?.frame===i)rows.push(row);
      }
      return {game,frame,rows};
    },
    receive([game,first,encoded]) {
      assert(state && state.game===game && first===received+1 && !final,'Invalid confirmation order');
      assert(typeof encoded==='string' && encoded.length<=2560);
      const bytes=Buffer.from(encoded,'base64');
      assert(bytes.length>0 && bytes.length%32===0 && bytes.toString('base64')===encoded);
      const values=bytes.toString('hex').match(/.{64}/g);
      received+=values.length;
      final=values.length<period;
      remote.push(values);
      compare();
    },
    flush,
    finish(frames) {
      // The ordered end-of-game agreement follows both final batches.
      assert(state && frames===state.checked && sent===frames && received===frames && !batch.length,
        'Incomplete confirmed frame comparison');
      state=null;
    }
  };
}
module.exports={confirmedStream};
