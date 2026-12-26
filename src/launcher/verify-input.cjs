'use strict'
const fs=require('fs'),p=require('path'),ok=require('assert/strict'),orig=require('./base.json')
const root=p.resolve(process.argv[2]),load=f=>fs.readFileSync(p.join(root,f)),sha=b=>require('crypto').hash('sha256',b)
for(const [file,h] of Object.entries(require('./crt.json')))ok.equal(sha(load('Play/payload/KOFXI-v06-QR-Order/runtime/'+file)),h)
const catalog=load('Play/files.sha256').toString().trimEnd().split('\n')
const name='KOFXI-v06-QR-Order/',keys=new Set()
const files=JSON.parse(load('Play/payload/'+name+'manifest.json')).files
for (const row of catalog){
 const k=row.slice(65);ok(!keys.has(k));keys.add(k)
 const b=load('Play/payload/'+k);ok.equal(sha(b),row.slice(0,64))
 if(k.startsWith(name)&&k!==name+'manifest.json')ok.equal(files[k.slice(name.length)],sha(b))
 if(k.endsWith('/pcsx2-qt.exe'))ok.equal(sha(b),process.argv[3])
 else if(k in orig.hold||k in orig.external)ok.equal(sha(b),orig.files[k]||orig.external[k],k)
 else if(k in orig.code){
  const normalized=b.toString().replaceAll(process.argv[3],orig.manifest.core)
  ok(sha(b)===orig.code[k]||sha(Buffer.from(normalized))===orig.code[k],k)
 }
}
ok.equal(catalog.length,193);for(const [k,h] of Object.entries({"Engine/node.exe":"14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5","Engine/NODE-LICENSE.rtf":"ce9f44e0a2c664efcde2c18f1b89a433614afb6d5a7c3e9f5b36b5a25e6132eb"})){ok(keys.has(k));ok.equal(sha(load("Play/payload/"+k)),h)};ok.equal(Object.keys(files).length,185)
for(const f of ['Play/files.sha256','Play/qr-check.cjs','Play/payload/order-pin.json','Install.in.cs','Find5.cs','Play/sources.json']){
 const actual=sha(load(f))
 if(process.argv[4])ok.equal(actual,require(p.resolve(process.argv[4]))[f],f)
 console.log(actual,f)
}
