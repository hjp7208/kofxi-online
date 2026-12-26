const assert = require('node:assert/strict');
const {setTimeout: sleep} = require('node:timers/promises');
const period = 1000 / 59.94;

function percentile(sorted, fraction) {
  return sorted[Math.ceil(sorted.length * fraction) - 1];
}

function select(directions) {
  const typical = Math.max(...directions.map(d => d.p50Ms));
  const tail = Math.max(...directions.map(d => d.p99Ms));
  const delay = Math.min(2, Math.max(0, Math.ceil(typical / period) - 1));
  const required = Math.ceil(tail / period) - delay;
  return {delay, window: Math.max(1, Math.min(4, required)), exceedsCapacity: required > 4};
}

async function measure(link, local) {
  // Estimate the difference between monotonic clocks from the shortest control
  // exchange. All input measurements below use the actual battle UDP socket.
  let best;
  for (let i = 0; i < 8; i++) {
    const start = performance.now();
    await link.menuState('clock-request-' + i, null);
    const [, remote] = await link.menuState('clock-reply-' + i, performance.now());
    const end = performance.now();
    if (!local && (!best || end-start < best.rtt))
      best = {rtt:end-start, offset:remote - (start+end)/2};
  }
  const [clock] = await link.menuState('clock-model', best ?? null);
  assert(Number.isFinite(clock.offset) && Number.isFinite(clock.rtt));
  const arrivals = [];
  const sentLate = [];
  for (let block = 0; block <= 16; block++) {
    // Drain each train to stay below the reliable transport's 16-packet window.
    const [epoch] = await link.menuState('probe-start-' + block,
      local ? null : performance.now() + Math.max(150, clock.rtt * 2));
    const start = epoch + (local ? clock.offset : 0);
    const jobs = [];
    for (let i = 0; i < 12; i++) {
      const deadline = start + i * period;
      while (performance.now() < deadline) await sleep(Math.max(1, deadline-performance.now()));
      const seq = block * 12 + i + 1;
      const sent = performance.now();
      const job = link.probeInput(seq, seq % 2 ? 1 : 2).then(({receivedAt,masks}) => {
        assert.deepEqual(masks,[seq % 2 ? 1 : 2,seq % 2 ? 1 : 2]);
        return {receivedAt, deadline, sendSlip:sent-deadline};
      });
      job.catch(()=>{}); // Join all outstanding jobs at the end of the train.
      jobs.push(job);
    }
    let contiguous = -Infinity;
    for (const s of await Promise.all(jobs)) {
      contiguous = Math.max(contiguous,s.receivedAt);
      if (block) {
        arrivals.push(Math.max(0,contiguous-s.deadline));
        sentLate.push(s.sendSlip);
      }
    }
  }
  const sorted = [...arrivals].sort((a,b)=>a-b);
  const localStats = {samples:sorted.length, p50Ms:percentile(sorted,0.5),
    p99Ms:percentile(sorted,0.99), maxMs:sorted.at(-1),
    maxSendSlipMs:Math.max(...sentLate)};
  const directions = await link.menuState('udp-deadlines-v1',localStats);
  for (const d of directions)
    assert(d.samples===192 && Number.isFinite(d.maxMs) && 0<=d.p50Ms && d.p50Ms<=d.p99Ms && d.p99Ms<=d.maxMs);
  const settings = select(directions);
  await link.agree('udp-settings-v1',settings);
  console.log('UDP 사전 측정 완료 · 입력 지연 '+settings.delay+'F · 롤백 창 '+settings.window+'F');
  return {...settings, directions, periodMs:period, clockRttMs:clock.rtt, localSamplesMs:arrivals};
}

function liveSettings(rttMs) {
  assert(Number.isFinite(rttMs) && rttMs>=0);
  return {delay:rttMs<64?1:2,window:4};
}

async function measureRtt(link,live1f=false,game) {
  await link.agree('udp-rtt-start-v1',32);
  const jobs=[];
  for(let i=0;i<32;i++){
    jobs.push(link.ping());
    await sleep(period);
  }
  const times=(await Promise.all(jobs)).filter(Number.isFinite).sort((a,b)=>a-b);
  (function announce(times,game){
 if(!process.env.KOFXI_LAUNCHER_UI||!Number.isSafeInteger(game)||game<1)return;
 const n=times.length;
 const at=f=>Math.round(times[Math.ceil(n*f)-1]*1000);
 const medianUs=n?at(.5):-1,spreadUs=n>1?at(.9)-medianUs:-1;
 console.log('KOFXI_UI '+JSON.stringify({type:'udpQuality',game,replies:n,medianUs,spreadUs}));
})(times,game);
  const directions=await link.menuState('udp-rtt-medians-v1',{
    samples:times.length,p50Ms:times.length?percentile(times,.5):null
  });
  assert(directions.length===2 && directions.every(d=>Number.isInteger(d.samples) && d.samples>=24 && d.samples<=32 && Number.isFinite(d.p50Ms) && d.p50Ms>=0),'UDP RTT 응답 부족 · 양쪽에서 32회 중 24회 이상 응답이 필요합니다.');
  const rttMs=Math.max(...directions.map(d=>d.p50Ms));
  // Midpoint of the two measured profiles; prefer the larger delay at the boundary.
  const profile=live1f==='auto'?liveSettings(rttMs):{delay:live1f?1:(rttMs<64?0:2),window:4};
  const settings={...profile,rttMs,directions};
  await link.agree('udp-rtt-settings-v1',settings);
  console.log('UDP RTT '+rttMs.toFixed(1)+'ms · 입력 지연 '+settings.delay+'F · 롤백 창 4F');
  return settings;
}

async function bufferedInputs(delay, sample, link, local, pacer, overlapRead = false) {
  const items = new Map();
  let captured = 0, consumed = 0;
  function capture(mask) {
    const seq = ++captured, now = performance.now(), item = {mask};
    function setRemote(value) {
      if (item.remote !== undefined) return;
      item.remote = value;
      item.notify?.(value);
    }
    // At 0F the predictor can run before the async link unwinds. Capture an
    // already paired mask immediately, keeping the promise for completion.
    item.packet = link.inputs(seq,mask,0,now,now,delay===0?setRemote:undefined).then(packet=>{
      if(pacer){
        // Only an ordered packet from this match may affect the next period.
        const row=packet.timing;
        pacer.observe(row[4],row[7],row[9]);
      }
      setRemote(packet.masks[1-local]);
      return packet;
    });
    item.packet.catch(()=>{});
    items.set(seq,item);
  }
  for (let i=0; i<delay; i++) {
    capture(await sample());
    await sleep(period);
  }
  let sampling;
  function take(seq,notify) {
    if (!items.has(seq)) { assert.equal(seq,captured+1); capture(0); }
    const item = items.get(seq);
    items.delete(seq);
    item.notify = notify;
    if (item.remote !== undefined) notify?.(item.remote);
    return item.packet;
  }
  return {
    async readMask() {
      if (overlapRead && delay === 1) {
        // The current mask was sampled one frame ago. Keep at most one read
        // in flight and require it before consuming the next sequence.
        if (sampling) await sampling;
        sampling = Promise.resolve(sample()).then(capture);
        sampling.catch(()=>{}); // observed on the next read or drain
      } else {
        capture(await sample());
      }
      return items.get(++consumed).mask;
    },
    exchange(seq,mask,notify) {
      // End-of-game padding must not take the number of a pending sample.
      if (sampling && seq > captured) return sampling.then(()=>take(seq,notify));
      return take(seq,notify);
    },
    async finishInputs(last) {
      if (sampling) await sampling;
      while (captured < last+delay) capture(0);
      await Promise.all([...items.values()].map(item=>item.packet));
      items.clear();
    }
  };
}

module.exports = {measure, measureRtt, liveSettings, select, bufferedInputs};
