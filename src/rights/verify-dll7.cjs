'use strict'
// Compare in memory only. A normalized comparison never replaces the release SHA-256.
const fs=require('node:fs'),p=require('node:path'),ok=require('node:assert/strict')
const sha=b=>require('node:crypto').hash('sha256',b)
const [runtime,rebuilt]=process.argv.slice(2)
ok(runtime&&rebuilt,'node verify-dll7.cjs RELEASE_RUNTIME NEW_BUILD')
function inspect(raw){
 const b=Buffer.from(raw),u=i=>b.readUInt32LE(i),w=i=>b.readUInt16LE(i)
 const pe=u(60),oh=pe+24,table=oh+w(pe+20)
 ok(u(pe)===0x4550&&w(pe+4)===0x8664&&w(oh)===0x20b)
 let text
 function at(rva){
  for(let i=0;i<w(pe+6);i++){
   const s=table+40*i,offset=rva-u(s+12)
   if(offset>=0&&offset<u(s+16))return u(s+20)+offset
  }
  throw Error('unmapped RVA')
 }
 for(let i=0;i<w(pe+6);i++){
  const s=table+40*i
  if(b.toString('ascii',s,s+6)==='.text\0'){
   ok(!text&&u(s+16)>0&&u(s+20)+u(s+16)<=b.length)
   text=sha(b.subarray(u(s+20),u(s+20)+u(s+16)))
  }
 }
 ok(text)
 const fields=[]
 function skip(i,n){ok(i>0&&i+n<=b.length);fields.push([i,n]);b.fill(0,i,i+n)}
 skip(pe+8,4)
 if(u(oh+112))skip(at(u(oh+112))+4,4)
 if(u(oh+160)){
  const start=at(u(oh+160)),end=start+u(oh+164)
  ok(end<=b.length&&u(oh+164)%28===0)
  for(let i=start;i<end;i+=28){
   skip(i+4,4)
   const r=u(i+24)
   if(u(i+12)===2&&b.toString('ascii',r,r+4)==='RSDS'){
    ok(u(i+16)>=24)
    skip(r+4,20)
   }
  }
 }
 return {text,fields,normalized:sha(b)}
}
const results=[]
for(const entry of require('./dll7.json').dlls){
 const a=fs.readFileSync(p.join(runtime,entry.file))
 ok.equal(sha(a),entry.release,entry.file+' release SHA-256')
 const b=fs.readFileSync(p.join(rebuilt,p.basename(entry.file)))
 const expected=inspect(a),actual=inspect(b)
 ok.deepEqual(actual,expected,entry.file+' differs beyond PE timestamps and RSDS identifiers')
 results.push({file:entry.file,exact:sha(b)===entry.release,text:actual.text,normalized:actual.normalized})
}
ok.equal(results.length,7)
console.log(JSON.stringify(results,null,2))
