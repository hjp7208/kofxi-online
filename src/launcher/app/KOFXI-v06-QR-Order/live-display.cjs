const fs = require('node:fs');
const path = require('node:path');
const os = require('node:os');
const {execFileSync} = require('node:child_process');

// Values supported by this core's GSOptions::AspectRatioNames.
const aspects = ['Stretch', 'Auto 4:3/3:2', '4:3', '16:9', '10:7'];

function documentsDirectory() {
  // Follow the Windows Documents known folder, including OneDrive redirection.
  const win=process.env.SystemRoot;
  if(typeof win!=='string'||!/^[a-z]:[\\/]/i.test(win))throw Error('Missing Windows system directory');
  const shell=path.join(win,'System32','WindowsPowerShell','v1.0','powershell.exe');
  try {
    const dir = execFileSync(shell, ['-NoProfile', '-NonInteractive', '-Command',
      "[Console]::OutputEncoding=[Text.Encoding]::UTF8; [Environment]::GetFolderPath('MyDocuments')"],
      {encoding:'utf8', windowsHide:true, timeout:5000}).trim();
    if (path.isAbsolute(dir)) return dir;
  } catch {
    // PowerShell may be unavailable on a restricted installation.
  }
  return path.join(os.homedir(), 'Documents');
}

function graphicsValue(key,value){
  const allowed={
    upscale_multiplier:[1,2],
    filter:[0,1,2,3],
    maxanisotropy:[0,2,4,8,16]
  };
  if(!Object.hasOwn(allowed,key)||!/^\d+(?:\.0+)?$/.test(value))return undefined;
  const number=Number(value);
  return allowed[key].includes(number)?number:undefined;
}

function readDisplay(ini) {
  const settings = {};
  let section = '';
  for (const line of ini.split(/\r?\n/)) {
    const text = line.trim();
    if (text.startsWith('[')) {
      section = text.toLowerCase();
      continue;
    }
    const i = text.indexOf('=');
    if (i < 1) continue;
    const key = text.slice(0, i).trim().toLowerCase();
    const value = text.slice(i+1).trim().toLowerCase();
    if (section === '[emucore/gs]') {
      const number = graphicsValue(key,value);
      if (number !== undefined) settings[key] = number;
    }
    if (section === '[emucore/gs]' && key === 'aspectratio') {
      const aspect = aspects.find(item => item.toLowerCase() === value);
      if (aspect) settings.aspect = aspect;
    } else if (section === '[ui]' && key === 'startfullscreen') {
      if (['true','yes','on','1'].includes(value)) settings.fullscreen = true;
      if (['false','no','off','0'].includes(value)) settings.fullscreen = false;
    }
  }
  return settings;
}

function loadDisplay(emulator, documents = documentsDirectory) {
  if(emulator==='')return {};
  if(typeof emulator!=='string'||!path.isAbsolute(emulator))throw Error('Invalid displaySource');
  const folder = path.dirname(emulator);
  // Bundled copies and previous battle runs are not the player's PCSX2 install.
  const bundled = /\/(?:xi-caster-feasibility\/runtime-\d+|KOFXI-[^/]+\/(?:prepared\/)?runtime|runs\/[AB]-[^/]+\/runtime)$/i
    .test(folder.replaceAll('\\','/'));
  const txt = path.join(folder, 'portable.txt');
  try {
    let root;
    if (!bundled && (fs.existsSync(txt) || fs.existsSync(path.join(folder,'portable.ini')))) {
      const relative = fs.existsSync(txt) ? fs.readFileSync(txt,'utf8').trim() : '';
      root = path.join(folder, relative);
    } else {
      root = path.join(documents(), 'PCSX2');
    }
    return readDisplay(fs.readFileSync(path.join(root, 'inis', 'PCSX2.ini'), 'utf8'));
  } catch {
    return {};
  }
}

function liveRenderer(args) {
  if (args.includes('--vulkan') && args.includes('--dx11'))
    throw new Error('렌더러는 --dx11 또는 --vulkan 중 하나만 선택하세요.');
  return args.includes('--vulkan') ? 'vulkan' : 'dx11';
}

// Only replace existing lines in the local copy. No text from the user's INI
// is spliced into the shared profile or sent to the other player.
function applyDisplay(profile, display, {renderer = 'dx11', hideMessages = false} = {}) {
  if (renderer !== 'dx11' && renderer !== 'vulkan') throw new Error('지원하지 않는 렌더러입니다.');
  let section = '';
  let changed = false;
  let messageKeys = 0;
  const local = profile.replace(/^[^\r\n]+/gm, line => {
    const text = line.trim();
    if (text.startsWith('[')) section = text;
    // None applies to PCSX2 notifications only. The match HUD is a separate overlay.
    if (hideMessages && section === '[EmuCore/GS]' && /^OsdMessagesPos\s*=/.test(text)) {
      messageKeys++;
      return 'OsdMessagesPos = 0';
    }
    // GSRendererType in the 2.4.0 core. Keep the shared profile unmodified.
    if (section === '[EmuCore/GS]' && /^Renderer\s*=/.test(text)) {
      if (changed || !/^Renderer\s*=\s*(?:-1|3|14)$/.test(text))
        throw new Error('대전 프로필의 렌더러 설정을 확인하세요.');
      changed = true;
      return renderer === 'dx11' ? 'Renderer = 3' : 'Renderer = 14';
    }
    if (section === '[UI]' && /^StartFullscreen\s*=/.test(text) && typeof display.fullscreen === 'boolean')
      return 'StartFullscreen = '+display.fullscreen;
    if (section === '[EmuCore/GS]') {
      const name = text.split('=',1)[0].trim();
      const key = name.toLowerCase();
      if (Object.hasOwn(display,key)) {
        const number = graphicsValue(key,String(display[key]));
        if (number !== undefined) return name+' = '+number;
      }
    }
    if (section === '[EmuCore/GS]' && /^AspectRatio\s*=/.test(text) && aspects.includes(display.aspect))
      return 'AspectRatio = '+display.aspect;
    return line;
  });
  if (!changed) throw new Error('대전 프로필에서 렌더러 설정을 찾지 못했습니다.');
  if (hideMessages && messageKeys !== 1) throw new Error('대전 프로필의 알림 설정을 확인하세요.');
  return local;
}

// PCSX2's resize lock alone still allows changes through the main menu.
// Use a separate game window for the lifetime of this live session.
function lockDisplay(profile) {
  const ui = new Map([
    ['DisableWindowResize', 'true'],
    ['DoubleClickTogglesFullscreen', 'false'],
    ['RenderToSeparateWindow', 'true'],
    ['HideMainWindowWhenRunning', 'true']
  ]);
  const hotkeys = new Set([
    'ToggleFullscreen', 'CycleAspectRatio', 'ZoomIn', 'ZoomOut',
    'ToggleSoftwareRendering', 'IncreaseUpscaleMultiplier', 'DecreaseUpscaleMultiplier'
  ]);
  const newline = profile.includes('\r\n') ? '\r\n' : '\n';
  const lines = profile.split(/\r?\n/);
  const missing = new Set(ui.keys());
  let section = '', uiStart = -1, geometry = '', hasDisplayGeometry = false;
  for (let i = 0; i < lines.length; i++) {
    const text = lines[i].trim();
    if (text.startsWith('[')) {
      section = text;
      if (section === '[UI]') uiStart = i;
      continue;
    }
    const separator = text.indexOf('=');
    if (separator < 1) continue;
    const key = text.slice(0, separator).trim();
    if (section === '[UI]') {
      if (key === 'MainWindowGeometry') geometry = text.slice(separator+1).trim();
      if (key === 'DisplayWindowGeometry') hasDisplayGeometry = true;
      if (ui.has(key)) {
        lines[i] = key+' = '+ui.get(key);
        missing.delete(key);
      }
    } else if (section === '[Hotkeys]' && hotkeys.has(key)) {
      lines[i] = key+' =';
    }
  }
  if (uiStart < 0) throw new Error('대전용 프로필의 [UI] 섹션이 없습니다.');
  const extra = Array.from(missing, key => key+' = '+ui.get(key));
  // Preserve the launcher's initial window dimensions instead of falling back
  // to PCSX2's 640x480 default for a new separate window.
  if (geometry && !hasDisplayGeometry)
    extra.push('DisplayWindowGeometry = '+geometry);
  lines.splice(uiStart+1, 0, ...extra);
  return lines.join(newline);
}

module.exports = {readDisplay, loadDisplay, applyDisplay, lockDisplay, liveRenderer};
