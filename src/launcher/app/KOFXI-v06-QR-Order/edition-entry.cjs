'use strict';
// C 5-4. Read-only SLPS-25660 identification. No launch, patch port or ISO writes.
const fs=require('node:fs/promises');
const crypto=require('node:crypto');
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const size=2540208128,offset=2516060160,elfSize=3168728;
const editions=[
  ['jp','3c8b0d6e986815a747755b8fac0b33c05244b66a6aec6c6f9a0e4c6eb8b0883b','ab4aa3eb485b88dec565f6aeda4de3d47d7c7ec9e0c6304ee4befad6b4ebe4bd'],
  ['mge17','24d4f08fae33f4c88e48e799b9885173feac6f8e875ddd0e55708b53d9006b74','c5e40f8dc99b564105fff40570a739ebed840da3daf951d93138c1a99fb2b5b1'],
  ['v03-r1','cbb66a9158d20ce844e469e14610b268c9f90abe22e2a4198515b9f904db83fe','dce9bfc7d2ec29fd5a8a1080ab07c4ec1c8fc2c5f630a2d47bb56cf056c9bf8e'],
  ['v03-4db6','92565080c97b9f5bc8458dc69f9e77bd96fecdc0dba9f8d32590acb9d4d68adf','dc5668b735db63eaab9720f753a32cbe48350370e90d7ae3e34b7bf0c8e038d7'],
  ['v03-3b0a','f2bc563a3bb61aeda700b0eebdb5b9a6885b28f35944bd501b9d8ec294d1ac96','6c381673d7b7a25342e1c6ee78424f2e15cb4b548bf3f29956f4efc768ed9496'],
  ['qr','61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8','be4fe2d704e9503f66dcffafbac8a482fc3247ad1d565dac480c00a14b6e0c51']
];
const [,qrIso,qrBase]=editions.find(([id])=>id==='qr');
const qrProbe='4907b13968cc15ce9aeb9779261aa730415d8befa3d42c464b2c68689353aafc';
const qrCore='a63457d6d74c001a6a6129e8bf64e514191e32f06b331df563415c0e4beb0b4a';
const qrPatch='adf0268f3382bf06b0ccc9e7f4c336cf028d78458c974b04253054176e2e17f5';

// Fixed layout verified in all six discs. The complete root record pins both
// SYSTEM.CNF;1 and SLPS_256.60;1, including extents, lengths and file flags.
// Do not interpret an arbitrary byte range in a different disc as its boot ELF.
const layout=[
  [16*2048,2048,'f6d45f4fd80e27297cd20e74de159a06b64e23557bcbdda0a487d4662f236c43'],
  [261*2048,836,'cd3b4f18aa6e5b1d06e497ac80072457cc86b15e2a840d5a2c277197bf001812'],
  [1230093*2048,77,'707581be07582e6ead8b63c3c659ff47afdc3034fe2154a2e5cb05e5dc25984f'],
  [offset,256,'eb52a9109046ae47ea77be50d1e602260567ebfab95db717e281e8211581c281']
];
function requireMatch(ok,code='ISO_ENTRY_UNSUPPORTED'){
  if(!ok)throw Object.assign(Error(code),{code});
}

// The full digest and ELF must come from the same bytes, even if the source
// changes while a room is waiting. Keep the ELF private until accepted.
async function scan(file){
  const fd=await fs.open(file,'r');
  try{
    const before=await fd.stat({bigint:true});
    requireMatch(before.isFile() && before.size===BigInt(size));
    const digest=crypto.createHash('sha256'),block=Buffer.alloc(4*1024*1024);
    const parts=layout.map(([start,length])=>[start,Buffer.alloc(length)]);
    const elf=Buffer.alloc(elfSize);
    parts.push([offset,elf]);
    for(let pos=0;pos<size;){
      const {bytesRead}=await fd.read(block,0,Math.min(block.length,size-pos),pos);
      requireMatch(bytesRead>0,'ISO_CHANGED');
      digest.update(block.subarray(0,bytesRead));
      for(const [start,target] of parts){
        const lo=Math.max(pos,start),hi=Math.min(pos+bytesRead,start+target.length);
        if(lo<hi)block.copy(target,lo-start,lo-pos,hi-pos);
      }
      pos+=bytesRead;
    }
    const after=await fs.stat(file,{bigint:true});
    requireMatch(['dev','ino','size','mtimeNs','ctimeNs'].every(k=>before[k]===after[k]),'ISO_CHANGED');
    requireMatch(layout.every(([, ,expected],i)=>hash(parts[i][1])===expected));
    const sha256=digest.digest('hex'),elfSha256=hash(elf);
    const edition=editions.find(([,iso,base])=>iso===sha256 && base===elfSha256)?.[0]??'unknown';
    const sameQrElf=elfSha256===qrBase;
    return {elf,info:{edition,sha256,elfSha256,sameQrElf,qrEligible:edition==='qr' && sameQrElf}};
  }finally{
    await fd.close();
  }
}

async function inspectIso(file){
  return (await scan(file)).info;
}

// Reports are diagnostic only. Never use a report or a remote ELF hash as
// authority to patch a different local ISO.
function compare(left,right){
  const valid=s=>typeof s==='string' && /^[0-9a-f]{64}$/.test(s);
  requireMatch([left,right].every(x=>valid(x?.sha256)&&valid(x?.elfSha256)));
  return {sameIso:left.sha256===right.sha256,sameElf:left.elfSha256===right.elfSha256};
}

// Construct the patch from the same scan that verified the negotiated ISO.
// Caller keeps installation/BIOS, room, QR runtime layout and roster checks.
async function prepareQr(file,agreedSha256,qr,patchBytes){
  const {elf,info}=await scan(file);
  requireMatch(info.sha256===agreedSha256,'ISO_MISMATCH');
  requireMatch(info.qrEligible);
  requireMatch(typeof qr?.probeBytes==='function','QR_PROFILE_MISMATCH');
  const produced=qr.probeBytes(elf);
  requireMatch(Buffer.isBuffer(produced) && hash(produced)===qrPatch,'QR_PROFILE_MISMATCH');
  if(arguments.length>3)requireMatch(Buffer.isBuffer(patchBytes)&&patchBytes.equals(produced),'QR_PROFILE_MISMATCH');
  patchBytes=produced;
  requireMatch(qr?.isoHash===qrIso && qr.base===qrBase && qr.elfSha256===qrProbe &&
    qr.coreHash===qrCore && typeof qr.checkLayout==='function' && typeof qr.apply==='function' &&
    Buffer.isBuffer(patchBytes) && hash(patchBytes)===qrPatch,'QR_PROFILE_MISMATCH');
  const patch=JSON.parse(patchBytes);
  requireMatch(patch.offset===offset && patch.size===elfSize,'QR_PROFILE_MISMATCH');
  qr.apply(elf,patch);
  requireMatch(hash(elf)===qrProbe,'QR_PROBE_MISMATCH');
  return {info,elf};
}
module.exports={inspectIso,compare,prepareQr};
