const assert = require('node:assert/strict');

// PCSX2 still needs two connected virtual pads for the game and the paired
// menu protocol. Only the launcher supplies inputs, including menu polls.
function launcherInputOnly(profile) {
  const newline = profile.includes('\r\n') ? '\r\n' : '\n';
  const sources = ['Keyboard','Mouse','SDL','DInput','XInput'];
  const required = new Set(['inputsources','pad1','pad2']);
  const out = [];
  let section = '';
  for (const line of profile.split(/\r?\n/)) {
    const header = line.trim().match(/^\[([^\]]+)\]$/);
    if (header) {
      section = header[1].toLowerCase();
      required.delete(section);
      out.push(line);
      if (section === 'inputsources') {
        for (const name of sources) out.push(name+' = false');
      } else if (/^pad[1-8]$/.test(section)) {
        const connected = section === 'pad1' || section === 'pad2';
        out.push('Type = '+(connected ? 'DualShock2' : 'None'));
        if (connected) out.push('Start =', 'Select =');
      }
      continue;
    }
    // Drop all bindings, including duplicate keys, analog axes and macros.
    // Keyboard events can reach Qt even when external pad sources are off.
    if (section === 'inputsources' || /^pad[1-8]$/.test(section)) continue;
    if (section === 'hotkeys') {
      const key = line.match(/^\s*(\w+)\s*=/);
      if (key) out.push(key[1]+' =');
      continue;
    }
    out.push(line);
  }
  assert.equal(required.size,0,'대전용 프로필의 입력 설정 누락 · '+[...required].join(', '));
  return out.join(newline);
}

module.exports = {launcherInputOnly};
