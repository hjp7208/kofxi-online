'use strict'
// Windows x64. Read a trusted existing Ninja build. Never install or replace DLLs.
const fs=require('node:fs'),p=require('node:path'),cp=require('node:child_process')
const ok=require('node:assert/strict'), hash=b=>require('node:crypto').hash('sha256',b)
const plan=require('./dll7.json')
const [mode,inputs,dest,ninjaPath]=process.argv.slice(2)
ok(process.platform==='win32'&&['--plan','--build'].includes(mode)&&inputs&&dest,
 'node dll7.cjs --plan|--build DEPS_INPUTS NEW_DIRECTORY [NINJA_EXE]')
const root=fs.realpathSync(inputs), out=p.resolve(dest)
const ninja=ninjaPath?fs.realpathSync(ninjaPath):'ninja.exe'
ok(!fs.existsSync(out)&&fs.realpathSync(p.dirname(out))===p.dirname(out))
ok(!out.toLowerCase().startsWith(root.toLowerCase()+p.sep)&&/^[A-Za-z]:\\[ -~]+$/.test(out))
const jobs=[], targets=[]
const sha=f=>hash(fs.readFileSync(f))
const quote=file=>'"'+p.join(out,file)+'"'
const cmd=(tool,args,cwd)=>cp.execFileSync(tool,args,{cwd,encoding:'utf8',windowsHide:true,maxBuffer:96*1024*1024})
function buildPlan(item){
 const dll=p.basename(item.file)
 const sdl=dll==='SDL3.dll',tiff=dll==='qtiff.dll'
 const module=sdl?'SDL3-3.2.14':(tiff?'qtimageformats':dll==='Qt6Svg.dll'?'qtsvg':'qtbase')+'-everywhere-src-6.9.0'
 const name=sdl?'SDL3-shared':tiff?'QTiffPlugin':dll.slice(3,-4)
 const cwd=p.join(root,module,'build')
 const query=(...args)=>cmd(ninja,['-C',cwd,'-t',...args],cwd)
 const rule=(sdl?'C':'CXX')+'_'+(tiff?'MODULE':'SHARED')+'_LIBRARY_LINKER__'+name+'_Release'
 const db=JSON.parse(query('compdb','-x',rule))
 ok.equal(db.length,1,rule)
 const {command,output}=db[0]
 ok.equal(p.basename(output),dll)
 const original=p.resolve(cwd,output)
 ok(original.startsWith(cwd+p.sep))
 const originalSha=sha(original)
 const lines=item.units.length?query('commands',output.replaceAll('\\','/')).split(/\r?\n/):[]
 let link=command.split(/link\.exe"? /i)[1]?.split(' &&')[0]
 ok(link&&!/[@\r\n]|&&/i.test(link),dll)
 for(const path of item.units){
  const input=p.resolve(root,path),unit=p.basename(path)
  ok(input.startsWith(p.join(root,module)+p.sep))
  ok.equal(sha(input),plan.units[path],unit)
  const matches=lines.filter(s=>(s.endsWith('\\'+unit+'"')||s.endsWith('\\'+unit))&&s.includes(' /Fo'))
  ok.equal(matches.length,1,unit)
  const line=matches[0],obj=line.match(/ \/Fo([^ ]+)/)[1]
  const file=line.match(/ -c (.+)$/)[1].replace(/^"|"$/g,'')
  ok.equal(p.relative(cwd,file),p.relative(cwd,input))
  ok.equal(link.split(obj).length,2,unit)
  let args=line.split(/cl\.exe"?/i)[1].replace(/ \/Fo[^ ]+/,' /Fo'+quote(unit+'.obj'))
   .replace(/ \/Fd[^ ]+/,' /Fd'+quote(unit+'.pdb')).replace(' /showIncludes','')
   .replace(/ -c .+$/,' -c "'+p.relative(cwd,input)+'"')
  // Some historical TIFF include paths used a temporary drive alias.
  if(tiff)args=args.replace(/-I([a-z]:\\deps-inputs\\qtimageformats-[^ "]+)/gi,(_,old)=>{
   const actual=p.join(root,old.slice(old.toLowerCase().indexOf('qtimageformats-')))
   ok(actual.startsWith(cwd+p.sep))
   return '-I"'+actual+'"'
  })
  ok(!/[\r\n@]|\/FC\b|\/Fa\b/i.test(args)&&args.includes('/Fo'+quote(unit+'.obj')))
  jobs.push({cwd,tool:'cl.exe',file:unit+'.obj',args:args+' /d1trimfile:"'+root+'\\\\"'})
  link=link.replace(obj,quote(unit+'.obj'))
 }
 link=link.replace(/\/(out|implib|pdb):(\S+)/gi,(_,k,v)=>'/'+k+':'+quote(p.basename(v)))
 ok(link.includes('/out:'+quote(dll))&&link.includes('/dll')&&!/\/(map|ilk|ltcgout):/i.test(link))
 link+=' /MANIFEST:EMBED /PDBALTPATH:'+p.basename(dll,'.dll')+'.pdb'
 jobs.push({cwd,tool:'link.exe',file:dll,args:link})
 targets.push({dll,original,originalSha,item})
}
for(const item of plan.dlls)buildPlan(item)
ok.equal(targets.length,7)
ok.equal(new Set(jobs.map(j=>j.file)).size,17)
ok.equal(jobs.length,17)
function abi(file){
 const dump=opt=>cmd('dumpbin.exe',['/nologo',opt,file],out)
 const names=Array.from(dump('/exports').matchAll(/^\s*(\d+)\s+[0-9A-F]+\s+[0-9A-F]+\s+(\S+)/gm),m=>m[1]+':'+m[2])
 const deps=dump('/dependents').split(/\r?\n/).map(x=>x.trim()).filter(x=>/^[^\\/:]+\.dll$/i.test(x)).sort()
 ok(names.length&&deps.length)
 return {names,deps}
}
fs.mkdirSync(out)
const put=(f,b)=>fs.writeFileSync(p.join(out,f),b,{flag:'wx'})
const rsp=j=>j.file.replace(/\.obj$/,'')+'.rsp'
for(const j of jobs)put(rsp(j),j.args)
put('plan.json',JSON.stringify(jobs.map(j=>({tool:j.tool,rsp:rsp(j),digest:hash(j.args)})),null,2))
console.log('17 commands. Historical SDK hashes:',targets.filter(t=>t.originalSha===t.item.original).length,'/ 7')
if(mode==='--plan')process.exit(0)
const env={...process.env,TEMP:out,TMP:out,CL:'',_CL_:'',LINK:'',_LINK_:''}
const summary=[]
for(const job of jobs){
 const {tool,cwd,file}=job,target=p.join(out,file),response=p.join(out,rsp(job))
 ok.equal(sha(response),hash(job.args))
 ok(!fs.existsSync(target))
 const r=cp.spawnSync(tool,['@'+response],{cwd,env,windowsHide:true,encoding:'buffer'})
 put(rsp(job)+'.log',Buffer.concat([r.stdout||Buffer.alloc(0),r.stderr||Buffer.alloc(0)]))
 ok.equal(r.status,0,file)
 ok(fs.statSync(target).size>0)
 if(tool==='cl.exe')continue
 const t=targets.find(t=>t.dll===file),before=abi(t.original),after=abi(target)
 ok.deepEqual(after,before,file)
 ok.equal(sha(t.original),t.originalSha)
 const b=fs.readFileSync(target)
 for(const s of [b.toString('latin1'),b.toString('utf16le'),b.subarray(1).toString('utf16le')]){
  ok(!/[a-z]:[\\/](users|documents and settings)[\\/]/i.test(s),file+' profile path')
  for(const path of [root,out])ok(!s.toLowerCase().replaceAll('/','\\').includes(path.toLowerCase()),file+' local path')
 }
 summary.push({file:t.item.file,original:t.originalSha,rebuilt:hash(b),releaseEqual:hash(b)===t.item.release,exports:after.names.length,dependencies:after.deps.length})
 console.log(file,'ABI OK')
}
put('result.json',JSON.stringify(summary,null,2))
