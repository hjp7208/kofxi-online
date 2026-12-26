'use strict'
// From an x64 VS developer prompt. All outputs go to a new directory.
const fs=require('fs'), p=require('path'), cp=require('child_process'), assert=require('assert/strict')
const hash=f=>require('crypto').hash('sha256',fs.readFileSync(f))
const [core,prior,out]=process.argv.slice(2).map(x=>p.resolve(x))
assert(process.env.VCToolsVersion.startsWith('14.44.'))
const read=f=>JSON.parse(fs.readFileSync(f))
const source=f=>p.join(core,f), old=f=>p.join(prior,f)
const pins=read(source('inputs.json')), g=read(source('recipe.json'))
const lib='pcsx2-soundtouch.lib', st='v05-av-test-core/3rdparty/soundtouch/'
const units=g.units.filter(x=>x.input.startsWith(st))
assert.equal(units.length,14)
assert.deepEqual(units.map(x=>x.dest),g.lib[lib])
const changes={}
for(const [f,h] of Object.entries(pins)){
  const actual=hash(source(f))
  if(actual!==h){assert(f.startsWith(st),f);changes[f]=actual}
}
const reused=fs.existsSync(old('reuse.json'))?read(old('reuse.json')):{}
const rel=p.relative(out,core).replaceAll('\\','/')+'/'
assert(!/[\s:]/.test(rel),'Use sibling folders with short names')
fs.mkdirSync(out)
process.chdir(out)
fs.mkdirSync('o')
fs.mkdirSync('tmp')
process.env.TEMP=process.env.TMP=p.join(out,'tmp')
const put=(f,b)=>fs.writeFileSync(f,b,{flag:'wx'})
const log=fs.openSync('relink.log','wx')
function run(exe,args,target){
  fs.writeSync(log,[exe,...args].join(' ')+'\n')
  const r=cp.spawnSync(exe,args,{windowsHide:true,stdio:['ignore',log,log]})
  assert.equal(r.status,0,target)
  put(target+'.proof',JSON.stringify({sha:hash(target)}))
}
const copied={}
for(const f of [...g.main,...Object.keys(g.lib).filter(k=>k!==lib)]){
  const expected=reused[f]||read(old(f+'.proof')).sha
  fs.copyFileSync(old(f),f,fs.constants.COPYFILE_EXCL)
  assert.equal(hash(f),expected,f)
  copied[f]=expected
}
put('reuse.json',JSON.stringify(copied))
put('inputs-st.json',JSON.stringify({changes,units}))
for(const u of units){
  const rsp=u.dest+'.rsp'
  put(rsp,g.opts[u.opts].replaceAll('../',rel)+' /d1trimfile:"'+p.dirname(out)+'\\\\"')
  run('cl.exe',['/nologo','/c','@'+rsp,'/Fo'+u.dest,rel+u.input],u.dest)
}
run('lib.exe',['/nologo','/machine:x64','/out:'+lib,...g.lib[lib]],lib)
console.log('SoundTouch archived',hash(lib),'linking',new Date())
put('link.rsp',g.main.join('\n')+'\n'+g.libs.replaceAll('../',rel)+'\n'+g.link+' /MANIFEST:EMBED,ID=1 /MANIFESTINPUT:'+rel+'v05-av-test-core/pcsx2/windows/PCSX2.manifest')
run('link.exe',['/nologo','@link.rsp','/out:pcsx2-qt.exe','/implib:pcsx2-qt.lib','/pdb:pcsx2-qt.pdb','/version:0.0'],'pcsx2-qt.exe')
console.log('linked',hash('pcsx2-qt.exe'),new Date())
