'use strict';
// Embedded by the launcher. No network sockets, game processes or configuration writes.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');

async function inspect(root, override, release, documents, negotiate=false) {
  root = path.resolve(root);
  let stage = 'manifest', file = path.join(root, 'manifest.json');
  const digest = data => crypto.createHash('sha256').update(data).digest('hex');
  async function check(name, hash, kind) {
    stage = kind;
    file = name;
    const sha = crypto.createHash('sha256');
    for await (const chunk of fs.createReadStream(file)) sha.update(chunk);
    const actual=sha.digest('hex');
    if (actual !== hash && !(negotiate && kind==='iso')) throw Error('SHA256');
    return actual;
  }
  try {
    const raw = fs.readFileSync(file);
    if (digest(raw) !== release.sha256.manifest) throw Error('SHA256');
    const m = JSON.parse(raw);
    if (m.version !== 1 || Object.keys(m.files).length !== release.fileCount ||
        m.save !== release.save || ['bios','iso','elf','core'].some(k => m[k] !== release.sha256[k]))
      throw Error('manifest');
    for (const [key, hash] of Object.entries(m.files)) {
      const name = path.resolve(root, key);
      if (!name.startsWith(root + path.sep)) throw Error('path');
      await check(name, hash, key === m.save ? 'save' : key === 'runtime/pcsx2-qt.exe' ? 'core' : 'install');
    }
    stage = 'paths';
    file = path.join(root, 'paths.json');
    const assets = JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,''));
    const iso = override || assets.iso;
    if (![iso,assets.bios].every(v => typeof v === 'string' && path.isAbsolute(v)) ||
        !(assets.displaySource==='' || (typeof assets.displaySource==='string' && path.isAbsolute(assets.displaySource))))
      throw Error('paths');
    await check(assets.bios, m.bios, 'bios');
    const selected=await check(iso, m.iso, 'iso');
    if(selected!==m.iso){
      if(!m.files['iso-match.cjs'] || !fs.statSync(iso).size)throw Error('SHA256');
      return {ok:true,comparisonOnly:true,iso,sha256:selected};
    }

    // Use the verified installation's own ELF patcher and display/profile rules.
    stage = 'elf';
    const qr = require(path.join(root,'pad60-v1/qr-edition.cjs'));
    const elf = qr.readLocal(iso);
    if (digest(elf) !== m.elf) throw Error('elf');

    stage = 'profile';
    file = path.join(root,'profile.ini');
    const profile = require(path.join(root,'live-input.cjs')).launcherInputOnly(
      fs.readFileSync(file,'utf8').replace(/^(OpenPauseMenu|TogglePause)[ \t]*=[^\r\n]*/gm,'$1 ='));
    const display = require(path.join(root,'live-display.cjs'));
    let general = false;
    const settings = display.loadDisplay(assets.displaySource, () => { general = true; return documents; });
    let ini='';
    if(assets.displaySource!==''){
    const folder = path.dirname(assets.displaySource);
    try {
      const txt = path.join(folder,'portable.txt');
      const base = general ? path.join(documents,'PCSX2') :
        path.join(folder,fs.existsSync(txt) ? fs.readFileSync(txt,'utf8').trim() : '');
      ini = path.join(base,'inis','PCSX2.ini');
    } catch { ini = path.join(folder,'portable.txt'); }
    }
    const actual = display.readDisplay(display.lockDisplay(display.applyDisplay(profile,settings,
      {renderer:'dx11',hideMessages:true})));
    const identity = digest(JSON.stringify([m,digest(profile),'live-qr-1-2-4-05']));
    return {ok:true, node:process.version, iso, bios:assets.bios, source:assets.displaySource,
      ini, aspect:actual.aspect, fullscreen:actual.fullscreen, defaults:Object.keys(settings).length<2,
      identity, core:m.core, save:m.save??'Cold boot', files:release.fileCount};
  } catch (error) {
    return {ok:false, stage, file, reason:error.code || (error.message==='SHA256'?'SHA256':'invalid')};
  }
}
module.exports = {inspect};
