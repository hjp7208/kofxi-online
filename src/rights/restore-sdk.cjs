'use strict'
// Inputs are the extracted core and deps-inputs produced by the serial SDK builder.
const fs=require('fs'),p=require('path'),ok=require('assert/strict')
const [root,build,mode]=process.argv.slice(2)
ok(mode==='--restore'||mode==='--check')
const digest=f=>require('crypto').hash('sha256',fs.readFileSync(f))
const read=f=>JSON.parse(fs.readFileSync(p.join(root,f)))
ok.equal(digest(p.join(root,'inputs.json')),'b36101cebbb16f26ce3b1fa27f276cd8720c9510d2d572ee34e901be7d79ebb0')
ok.equal(digest(p.join(root,'LINKS.json')),'3f3c74941f985c3a4ed0e04a01db461735ad7ec9634ae4f5721ea0c16ef82bef')
const pins=read('inputs.json'),links=read('LINKS.json').runtimeImports
const spec={
 'kddockwidgets-qt6':[16,'KDDockWidgets-2.2.3/build/lib/Release'],
 jpeg:[3,'libjpeg-turbo-3.1.0/build'],libwebp:[9,'libwebp-1.5.0/build'],
 freetype:[7,'freetype-2.13.3/build-with-hb'],SDL3:[10,'SDL3-3.2.14/build'],
 lz4:[4,'lz4/build-dir'],libpng16:[2,'lpng1648/build'],zlib:[1,'zlib-1.3.1/build'],
 zstd:[8,'zstd-1.5.7/build/lib'],plutosvg:[18,'plutosvg-0.0.6/build'],plutovg:[17,'plutovg-0.0.13/build']
}
for(const k of ['Core','Gui','Widgets'])spec['Qt6'+k]=[11,'qtbase-everywhere-src-6.9.0/build/lib']
ok.deepEqual(links.map(x=>x.input).sort(),Object.keys(spec).map(k=>'v05-baseline-replay/deps/lib/'+k+'.lib').sort())
const dir=p.resolve(root,'v05-baseline-replay/deps/lib')
if(mode==='--restore')ok(!fs.existsSync(dir),'use a fresh core extraction')
const rows=links.map(({input,dll,importRecords})=>{
 const file=p.basename(input),[step,folder]=spec[p.basename(file,'.lib')]
 const src=folder+'/'+file, expected=pins[input]
 ok.equal(digest(p.join(build,src)),expected,src)
 return {src,input,dll,step,expected,importRecords}
})
if(mode==='--restore')fs.mkdirSync(dir,{recursive:true})
console.log('Recipe\tBuildOutput\tCoreInput\tTarget\tRecords\tSHA256')
for(const r of rows){
 const f=p.join(root,r.input)
 if(mode==='--restore')fs.copyFileSync(p.join(build,r.src),f,fs.constants.COPYFILE_EXCL)
 ok.equal(digest(f),r.expected,r.input)
 console.log(['dep-'+String(r.step).padStart(2,'0')+'.cmd',r.src,r.input,r.dll,r.importRecords,r.expected].join('\t'))
}
