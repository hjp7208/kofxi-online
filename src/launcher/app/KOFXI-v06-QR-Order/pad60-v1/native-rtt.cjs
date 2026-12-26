'use strict';

// Only the next battle step may consume a sample. Never issue a PINE request
// from an asynchronous UDP callback.
module.exports = function nativeRtt(timers = globalThis, now = () => performance.now()) {
  let probe, active, interval, first, pending;

  function stop() {
    timers.clearImmediate(first);
    timers.clearInterval(interval);
    active?.abort();
    active = probe = first = interval = pending = undefined;
  }

  function begin(read, position) {
    stop();
    if (position !== 'off' && typeof read === 'function') probe = read;
  }

  function show() {
    if (!probe || active) return;
    active = new AbortController();
    const {signal} = active;
    let busy = false;
    pending = 0xffff;
    async function tick() {
      if (signal.aborted || busy) return;
      busy = true;
      const start = now();
      try {
        const ms = await probe(signal);
        if (!signal.aborted && Number.isFinite(ms) && ms >= 0 && ms <= 1500 && now() - start <= 1500)
          pending = Math.round(ms);
      } catch {
        // Missing samples age out in the native HUD, independently of gameplay.
      } finally {
        busy = false;
      }
    }
    first = timers.setImmediate(tick);
    interval = timers.setInterval(tick, 1000);
    interval.unref?.();
  }

  function take() {
    if (pending === undefined) return;
    const bytes = Buffer.alloc(3);
    bytes[0] = 0xf8;
    bytes.writeUInt16LE(pending, 1);
    pending = undefined;
    return bytes;
  }

  return {begin, show, stop, take};
};
