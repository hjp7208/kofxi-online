'use strict';

const net = require('node:net');
const {createHmac, randomBytes, timingSafeEqual} = require('node:crypto');
const {once} = require('node:events');
const {setTimeout: pause} = require('node:timers/promises');

const header = Buffer.from('KXI-ISO1');
const helloSize = header.length + 16;
const tagSize = 32;

function failure(code) {
  return Object.assign(new Error(code), {code});
}

function validate({side, host, port, room, sha256, timeoutMs, signal, keepWaiting}) {
  if (side !== 'A' && side !== 'B') throw failure('ISO_INVALID_SIDE');
  if (!net.isIPv4(host) || (side === 'B' && host === '0.0.0.0')) throw failure('ISO_INVALID_HOST');
  if (!Number.isInteger(port) || port < 1 || port > 65535) throw failure('ISO_INVALID_PORT');
  if (typeof room !== 'string' || !/^[a-f0-9]{8}-(?:[a-f0-9]{4}-){3}[a-f0-9]{12}$/i.test(room))
    throw failure('ISO_INVALID_ROOM');
  if (typeof sha256 !== 'string' || !/^[a-f0-9]{64}$/.test(sha256)) throw failure('ISO_INVALID_HASH');
  const persistent = side === 'A' && keepWaiting === true && timeoutMs === null;
  if (!persistent && (!Number.isInteger(timeoutMs) || timeoutMs < 1 || timeoutMs > 2147483647))
    throw failure('ISO_INVALID_TIMEOUT');
  if (signal !== undefined && !(signal instanceof AbortSignal)) throw failure('ISO_INVALID_SIGNAL');
}

async function accept(host, port, signal) {
  const server = net.createServer();
  server.maxConnections = 1;
  server.listen({host, port, exclusive:true});
  try {
    // Drain the asynchronous bind result even if cancellation coincides
    // with EADDRINUSE. Only the wait for a peer is abortable.
    await once(server, 'listening');
    const [socket] = await once(server, 'connection', {signal});
    return socket;
  } finally {
    server.close();
  }
}

// A null room deadline is host-only. The per-socket proof and receipt
// deadlines are independent of the lifetime of the invitation.
async function waitForGuest({host, port, room, sha256, timeoutMs}, signal) {
  const server = net.createServer();
  server.maxConnections = 8;
  const sockets = new Set();
  const proofTimeout = timeoutMs === null ? 3000 : Math.min(3000, Math.ceil(timeoutMs / 2));
  let selected;
  let cancel;
  function closeOthers() {
    for (const socket of sockets) {
      if (socket !== selected) socket.destroy();
    }
  }
  server.listen({host, port, exclusive:true});
  try {
    await once(server, 'listening');
    signal.throwIfAborted();
    return await new Promise((resolve, reject) => {
      cancel = () => reject(signal.reason);
      signal.addEventListener('abort', cancel, {once:true});
      server.once('error', reject);
      server.on('connection', async socket => {
        if (selected || signal.aborted) return socket.destroy();
        sockets.add(socket);
        let timer = setTimeout(() => socket.destroy(), proofTimeout);
        function authenticated() {
          if (selected || socket.destroyed || signal.aborted) throw failure('ISO_CONNECTION');
          clearTimeout(timer);
          selected = socket;
          closeOthers();
          timer = setTimeout(() => socket.destroy(), 3000);
        }
        try {
          const agreed = await exchange(socket, 'A', room, sha256, authenticated);
          if (!signal.aborted && selected === socket) resolve(agreed);
        } catch {
          // A failed guest cannot consume the invitation. The listener
          // remains bound until agreement, explicit cancel or server error.
          if (socket === selected) selected = undefined;
        } finally {
          clearTimeout(timer);
          sockets.delete(socket);
          socket.destroy();
        }
      });
    });
  } finally {
    if (cancel) signal.removeEventListener('abort', cancel);
    if (server.listening) server.close();
    closeOthers();
    selected?.destroy();
  }
}

async function connect(host, port, signal) {
  for (;;) {
    signal.throwIfAborted();
    const socket = net.createConnection({host, port});
    try {
      await once(socket, 'connect', {signal});
      return socket;
    } catch (error) {
      socket.destroy();
      if (error.code !== 'ECONNREFUSED') throw error;
      await pause(100, undefined, {signal});
    }
  }
}

// Receipts bind both proofs in host/guest order. The final decision is sent
// only after the peer's receipt has been authenticated.
async function exchange(socket, side, room, sha256, authenticated) {
  const key = Buffer.from(room.replaceAll('-', ''), 'hex');
  const hello = Buffer.concat([header, randomBytes(16)]);
  const peer = side === 'A' ? 'B' : 'A';
  const ordered = (local, remote) => side === 'A' ? [local, remote] : [remote, local];
  const digest = Buffer.from(sha256, 'hex');
  const input = socket[Symbol.asyncIterator]();
  let pending = Buffer.alloc(0);
  async function read(size) {
    while (pending.length < size) {
      const {value, done} = await input.next();
      if (done) throw failure('ISO_PROTOCOL');
      // The peer can be one write ahead while TCP coalesces frames.
      if (pending.length + value.length > size + 2 * tagSize) throw failure('ISO_PROTOCOL');
      pending = Buffer.concat([pending, value]);
    }
    const frame = pending.subarray(0, size);
    pending = pending.subarray(size);
    return frame;
  }

  socket.write(hello);
  const remote = await read(helloSize);
  if (!remote.subarray(0, header.length).equals(header) || remote.equals(hello))
    throw failure('ISO_PROTOCOL');
  const context = Buffer.concat(ordered(hello, remote));
  function tag(label, role, body) {
    return createHmac('sha256', key).update(label).update(role).update(context).update(body).digest();
  }

  const proof = tag('iso', side, digest);
  socket.write(Buffer.concat([proof, tag('room', side, proof)]));
  const received = await read(2 * tagSize);
  const otherProof = received.subarray(0, tagSize);
  if (!timingSafeEqual(received.subarray(tagSize), tag('room', peer, otherProof)))
    throw failure('ISO_AUTH');
  authenticated?.();

  const proofs = Buffer.concat(ordered(proof, otherProof));
  socket.write(tag('receipt', side, proofs));
  const receipt = await read(tagSize);
  if (!timingSafeEqual(receipt, tag('receipt', peer, proofs))) throw failure('ISO_PROTOCOL');

  const equal = timingSafeEqual(otherProof, tag('iso', peer, digest));
  const decision = equal ? 'match' : 'mismatch';
  socket.end(tag(decision, side, proofs));
  const confirmation = await read(tagSize);
  if (!timingSafeEqual(confirmation, tag(decision, peer, proofs)) ||
      pending.length || !(await input.next()).done) throw failure('ISO_PROTOCOL');
  if (!equal) throw failure('ISO_MISMATCH');
  return sha256;
}

async function match({side, host, port, room, sha256, timeoutMs = 30000, signal, keepWaiting = false} = {}) {
  validate({side, host, port, room, sha256, timeoutMs, signal, keepWaiting});
  if (signal?.aborted) throw failure('ISO_CANCELLED');
  const controller = new AbortController();
  const cancel = () => controller.abort(failure('ISO_CANCELLED'));
  const timer = timeoutMs === null ? null : setTimeout(() => controller.abort(failure('ISO_TIMEOUT')), timeoutMs);
  signal?.addEventListener('abort', cancel, {once:true});
  let socket;
  const stop = () => socket.destroy();
  try {
    if (side === 'A' && keepWaiting === true)
      return await waitForGuest({host, port, room, sha256, timeoutMs}, controller.signal);
    socket = side === 'A'
      ? await accept(host, port, controller.signal)
      : await connect(host, port, controller.signal);
    controller.signal.throwIfAborted();
    controller.signal.addEventListener('abort', stop, {once:true});
    return await exchange(socket, side, room, sha256);
  } catch (error) {
    if (controller.signal.aborted) throw controller.signal.reason;
    if (error.code?.startsWith('ISO_')) throw error;
    if (error.code === 'EADDRINUSE') throw failure('EADDRINUSE');
    throw failure('ISO_CONNECTION');
  } finally {
    clearTimeout(timer);
    signal?.removeEventListener('abort', cancel);
    controller.signal.removeEventListener('abort', stop);
    socket?.destroy();
  }
}

module.exports = {match};
