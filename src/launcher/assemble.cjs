'use strict'
// Builds only in a new directory. Inputs are release resources, never an installed profile.
const fs=require('fs'),p=require('path'),ok=require('assert/strict'),sha=b=>require('crypto').hash('sha256',b)
const [inputs,output,coreFile,pin]=process.argv.slice(2)
ok(inputs&&output&&coreFile&&/^[a-f0-9]{64}$/.test(pin),'node assemble.cjs INPUTS NEW_OUT CORE_FILE REVIEWED_SHA256')
const orig=require('./base.json'),name='KOFXI-v06-QR-Order/',source=f=>fs.readFileSync(p.join(__dirname,f))
const out=p.resolve(output),payload='Play/payload/',index={},files={},manifest=orig.manifest,prior=manifest.core,release=orig.pin
ok(!fs.existsSync(out),'New directory required')
const put=(k,b)=>{ok(!k.includes('..')&&!/[:\\]/.test(k)&&!k.startsWith('/'));let file=p.join(out,k);fs.mkdirSync(p.dirname(file),{recursive:true});fs.writeFileSync(file,b,{flag:'wx'})}
function item(k,b){put(payload+k,b);index[k]=sha(b);if(k.startsWith(name))files[k.slice(name.length)]=index[k]}
function checked(k,h){const f=p.resolve(inputs,k);ok(f.startsWith(p.resolve(inputs)+p.sep)&&!fs.lstatSync(f).isSymbolicLink());const b=fs.readFileSync(f);ok.equal(sha(b),h,k);return b}
const core=name+'runtime/pcsx2-qt.exe'
const native=coreFile?fs.readFileSync(coreFile):checked(core,prior)
ok.equal(sha(native),pin||prior)
for(const [k,h] of Object.entries({...orig.external,...orig.hold}))item(k,k===core?native:checked(k,h))
for(const k of Object.keys(orig.code)){
 let b=source('app/'+k);ok.equal(sha(b),orig.code[k],k)
 if(['live.cjs','edition-entry.cjs','pad60-v1/qr-edition.cjs'].includes(k.slice(name.length))){
   const t=b.toString();ok.equal(t.split(prior).length,2);b=Buffer.from(t.replace(prior,sha(native)))
 }
 item(k,b)
}
for(const [k,pin] of Object.entries({"Engine/node.exe":"14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5","Engine/NODE-LICENSE.rtf":"ce9f44e0a2c664efcde2c18f1b89a433614afb6d5a7c3e9f5b36b5a25e6132eb"})){
 const bin=fs.readFileSync(p.join(process.argv[6],p.basename(k)));ok.equal(sha(bin),pin);item(k,bin)
}
item('KXI-NOTICES.txt',source('app/KXI-NOTICES.txt'))
// A valid nonempty ZIP with one inert text member, never a game patch.
item(name+'runtime/resources/patches.zip',source('empty-patches.zip'))
for(const [file,digest] of Object.entries(require('./crt.json'))){
 const b=fs.readFileSync(p.join(process.argv[7],file))
 ok.equal(sha(b),digest,file)
 item(name+'runtime/'+file,b)
}
manifest.files=Object.fromEntries(Object.keys(files).sort().map(k=>[k,files[k]]))
manifest.core=sha(native)
release.fileCount=Object.keys(manifest.files).length
item(name+'manifest.json',JSON.stringify(manifest))
Object.assign(release.sha256,{manifest:index[name+'manifest.json'],launcher:index[name+'live.cjs'],core:sha(native)})
item('order-pin.json',JSON.stringify(release))
const gui={}
for(const k of fs.readdirSync(p.join(__dirname,'gui')).sort()){
 ok(/^[a-zA-Z0-9]+\.cs$/.test(k));const b=source('gui/'+k);gui[k]=sha(b);put('gui/'+k,b)
}
const changed=Object.keys(index).filter(k=>orig.files[k]&&orig.files[k]!==index[k])
const old=changed.filter(k=>k!==name+"runtime/resources/GameIndex.yaml").map(k=>{ok(/^[A-Za-z0-9_. \/+-]+$/.test(k));return '        if(relative=="'+k+'")return "'+orig.files[k]+'";'}).join('\n')
const setup=source('Install.in.cs').toString().replace('@@PIN_UPDATES@@',old)
ok(!setup.includes('@@PIN_UPDATES@@')&&setup.includes('@@GUI@@'))
const catalog=JSON.stringify(gui),find=source('Find5.cs')
put('Install.in.cs',setup);put('Find5.cs',find);put('Play/qr-check.cjs',source('qr-check.cjs'))
put('Play/sources.json',catalog)
put('Play/files.sha256',Object.keys(index).sort().map(k=>index[k]+' '+k+'\n').join(''))
put('candidate.json',JSON.stringify({core:manifest.core,pin:release.sha256.manifest,setup:sha(setup),find:sha(find),sources:sha(catalog),changed,added:Object.keys(index).filter(k=>!orig.files[k]),omitted:orig.omitted},null,2))
console.log('prepared',release.fileCount,Object.keys(index).length,changed,manifest.core)
