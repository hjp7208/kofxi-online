'use strict';
const assert=require('node:assert/strict');
const crypto=require('node:crypto');
const isoName='KOFXI-JP-v0.3.3-qr.iso';
const isoHash='61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8';
const base='be4fe2d704e9503f66dcffafbac8a482fc3247ad1d565dac480c00a14b6e0c51';
const elfSha256='4907b13968cc15ce9aeb9779261aa730415d8befa3d42c464b2c68689353aafc';
const seedCore='46584ad059c8d75980583c5071cdebe45fbfec6504aaf236db6763064788d97a';
const previousCore='bf6f5c1dde39ae146447d05e82baff6142cbb258c89147d9e35e6b33601ce528';
const coreHash='a63457d6d74c001a6a6129e8bf64e514191e32f06b331df563415c0e4beb0b4a';
const hash=b=>crypto.createHash('sha256').update(b).digest('hex');
const offset=addr=>addr-0x100000+256;
const entries=[[0x171bcc,'consume',2],[0x172fa8,'logical',2],[0x1844b0,'fighter_done',2],
  [0x1a194c,'gate',3],[0x1a1a0c,'graphics',3],[0x1a2744,'pre',2],[0x1a2870,'post',2]];
const relocate=addr=>addr+0x1000;
const labels=Object.fromEntries(Object.entries(require('./labels.json').labels).map(([k,v])=>[k,relocate(v)]));
function localIdentity(elf){
  assert(Buffer.isBuffer(elf)&&elf.length===3168728&&hash(elf)===elfSha256,'QR probe mismatch');
  const sites=[0x1a1910,0x3a4ad4,0x3a5174];
  const packed=Buffer.concat(sites.map(a=>elf.subarray(offset(a),offset(a)+4)));
  assert.equal(hash(packed),'3b616baf6d7d7b77f945435461b0c41ac36c04cd987526777a3c4ffedfb9e4c9','QR identity mismatch');
  return Object.freeze({main:packed.readUInt32LE(0),
    editionWords:Object.freeze([packed.readUInt32LE(4),packed.readUInt32LE(8)])});
}

// Move the complete, position-independent producer/gate block together.
// External J/JALs target it by absolute word address. Mailbox stays fixed.
function apply(elf,patch){
  assert.equal(hash(JSON.stringify(patch)),'adf0268f3382bf06b0ccc9e7f4c336cf028d78458c974b04253054176e2e17f5','QR_PROFILE_MISMATCH');
  assert.equal(hash(elf),base,'Wrong v0.3.3 QR executable');
  for(const [start,end] of [[0x3a7000,0x3a7398],[0x3a6800,0x3a69ec]]){
    assert(elf.subarray(offset(start),offset(end)).every(v=>v===0),'Occupied QR scratch region');
  }
  for(const [pos,hex] of patch.patches){
    const addr=pos+0xfff00, bytes=Buffer.from(hex,'hex');
    const moved=addr>=0x3a6000 && addr+bytes.length<=0x3a6398;
    if(!moved)assert((addr>=0x3a6800&&addr+bytes.length<=0x3a6810)||
      entries.some(([site])=>addr>=site&&addr+bytes.length<=site+8),'Unknown probe span');
    bytes.copy(elf,moved?relocate(pos):pos);
  }
  for(const [addr,label,op] of entries){
    const branch=target=>(op<<26)|(target>>>2);
    assert.equal(elf.readUInt32LE(offset(addr)),branch(labels[label]-0x1000));
    elf.writeUInt32LE(branch(labels[label]),offset(addr));
  }
  assert.equal(hash(elf),elfSha256,'QR probe mismatch');
}
// Check both boot and slot restore. Do not compare mutable input counters.
const scratch=[[0x3a43c0,0x3a43d4],[0x3a4400,0x3a4600],[0x3a4700,0x3a47fc],
  [0x3a6400,0x3a66e8],[0x3a6740,0x3a6780],[0x3a69e8,0x3a69ec]];
// Local online probe and loader binding additions, GPL-3.0-or-later.
function localProbe({assert,hash,elfHash,runtimeLabels,apply}){
  const size=3168728,offset=2516060160;
  const patchHash='adf0268f3382bf06b0ccc9e7f4c336cf028d78458c974b04253054176e2e17f5';
  const labelsHash='82797c2f6eb1d27cf91e3a835cad447e9fd15555ea6d0b30822a89231be86dff';
  const sources=[
    `pre:
resume pre 0
addiu sp sp -96
sq t0 sp 0
sq t1 sp 16
sq t2 sp 32
sq t3 sp 48
sq t4 sp 64
sq t5 sp 80
sltiu t1 s3 2
beq t1 zero pre_done
nop
lui t0 zero 0x003a
ori t0 t0 0x6800
lw t1 t0 16
addiu t2 zero 1
bne t1 t2 pre_done
nop
sll t1 s3 2
addu t1 t0 t1
lw t2 t1 24
sltiu t3 t2 4
beq t3 zero pre_done
nop
sll t3 s3 4
sll t2 t2 2
addu t3 t3 t2
addu t3 t0 t3
lw t4 t3 64
xori a0 t4 0xffff
andi a0 a0 0xffff
addiu t2 zero 1
sw t2 t1 32
pre_done:
lq t0 sp 0
lq t1 sp 16
lq t2 sp 32
lq t3 sp 48
lq t4 sp 64
lq t5 sp 80
addiu sp sp 96
j 0x001a274c
nop
post:
addiu sp sp -96
sq t0 sp 0
sq t1 sp 16
sq t2 sp 32
sq t3 sp 48
sq t4 sp 64
sq t5 sp 80
sltiu t1 s3 2
beq t1 zero post_done
nop
lui t0 zero 0x003a
ori t0 t0 0x6800
sll t1 s3 2
addu t1 t0 t1
lw t2 t1 52
addiu t2 t2 1
sw t2 t1 52
lw t2 t1 32
beq t2 zero post_done
nop
sw zero t1 32
lw t2 t1 24
sltiu t3 t2 4
beq t3 zero post_done
nop
sll t3 t2 4
sll t4 t2 3
addu t3 t3 t4
sll t4 s3 6
addu t3 t3 t4
sll t4 s3 5
addu t3 t3 t4
addu t3 t0 t3
addiu t3 t3 128
lw t4 s4 0
sw t4 t3 0
lw t4 s4 4
sw t4 t3 4
lw t4 s4 8
sw t4 t3 8
sw s6 t3 12
lui t4 zero 0x009c
lw t5 t4 -9616
sw t5 t3 16
lui t4 zero 0x009f
lbu t5 t4 -26752
sw t5 t3 20
addiu t2 t2 1
sw t2 t1 24
lw t2 t0 24
lw t3 t0 28
addiu t4 zero 4
bne t2 t4 post_done
nop
bne t3 t4 post_done
nop
addiu t4 zero 1
sw t4 t0 20
sw zero t0 16
post_done:
lq t0 sp 0
lq t1 sp 16
lq t2 sp 32
lq t3 sp 48
lq t4 sp 64
lq t5 sp 80
addiu sp sp 96
resume post 0
resume post 1
j 0x001a2878
nop`,
    `gate:
addiu sp sp -64
sq t0 sp 0
sq t1 sp 16
sq t2 sp 32
sq ra sp 48
lui t0 zero 0x3a
ori t0 t0 0x6980
gate_wait:
lw t1 t0 0
beq t1 zero gate_run
nop
addiu t1 zero 1
sw t1 t0 12
lw t1 t0 4
lw t2 t0 8
beq t1 t2 gate_wait
nop
gate_run:
sw zero t0 12
lq t0 sp 0
lq t1 sp 16
lq t2 sp 32
resume gate 0
nop
sq t0 sp 0
sq t1 sp 16
lui t0 zero 0x3a
ori t0 t0 0x6980
lw t1 t0 16
addiu t1 t1 1
sw t1 t0 16
lw t1 t0 4
sw t1 t0 8
lq t0 sp 0
lq t1 sp 16
lq ra sp 48
addiu sp sp 64
j 0x1a1954
nop

logical:
addiu sp sp -48
sq t0 sp 0
sq t1 sp 16
sq t2 sp 32
lui t0 zero 0x3a
ori t0 t0 0x6980
lw t1 t0 0
beq t1 zero logical_exit
nop
sltiu t1 s7 2
beq t1 zero logical_exit
nop
lw t2 t0 4
sll t1 s7 2
addu t0 t0 t1
lw v1 t0 20
sw v1 t0 28
sw t2 t0 36
lw t1 t0 44
addiu t1 t1 1
sw t1 t0 44
logical_exit:
lq t0 sp 0
lq t1 sp 16
lq t2 sp 32
addiu sp sp 48
j 0x172fb0
resume logical 0

consume:
resume consume 0
addiu sp sp -48
sq t0 sp 0
sq t1 sp 16
sq t2 sp 32
lui t0 zero 0x3a
ori t0 t0 0x6980
lw t1 t0 0
beq t1 zero consume_done
nop
sltiu t1 s1 2
beq t1 zero consume_done
nop
addiu t1 zero 1
bne s0 t1 consume_done
nop
lw t2 t0 4
sll t1 s1 2
addu t0 t0 t1
sw t2 t0 52
sw v0 t0 60
sw ra t0 68
lui t1 zero 0x3a
lw t2 t1 0x69cc
addiu t2 t2 1
sw t2 t0 84
consume_done:
lq t0 sp 0
lq t1 sp 16
lq t2 sp 32
addiu sp sp 48
j 0x171bd4
resume consume 1

fighter_done:
resume fighter_done 0
addiu sp sp -32
sq t0 sp 0
sq t1 sp 16
lui t0 zero 0x3a
lw t1 t0 0x69cc
addiu t1 t1 1
sw t1 t0 0x69cc
lq t0 sp 0
lq t1 sp 16
j 0x1844b8
addiu sp sp 32

graphics:
addiu sp sp -32
sq t0 sp 0
sq t1 sp 16
lui t0 zero 0x3a
lw t1 t0 0x69d0
addiu t1 t1 1
sw t1 t0 0x69d0
lq t0 sp 0
lq t1 sp 16
resume graphics 0
addiu sp sp 32`
  ];
  const sites=[
    ['consume',0x171bcc,2,2],['logical',0x172fa8,2,1],['fighter_done',0x1844b0,2,1],
    ['gate',0x1a194c,3,1],['graphics',0x1a1a0c,3,1],['pre',0x1a2744,2,1],['post',0x1a2870,2,2]
  ];
  const base=0x3a6000, relocated=0x3a7000, mailbox=0x3a6800, pos=a=>a-0xfff00;
  function assemble(elf){
    const registers='zero at v0 v1 a0 a1 a2 a3 t0 t1 t2 t3 t4 t5 t6 t7 s0 s1 s2 s3 s4 s5 s6 s7 t8 t9 k0 k1 gp sp fp ra'.split(' ');
    const reg=s=>{const n=registers.indexOf(s);assert(n>=0);return n};
    const lines=[],labels=Object.create(null),used=new Set();
    for(const source of sources){
      for(const raw of source.split(/\r?\n/)){
        const l=raw.split('#')[0].trim();
        if(!l)continue;
        if(l.endsWith(':')){
          const id=l.slice(0,-1);
          assert(/^[a-z_]+$/.test(id)&&!(id in labels));labels[id]=base+4*lines.length;
        }else lines.push(l.split(/\s+/));
      }
    }
    assert.equal(lines.length,230);
    const code=Buffer.alloc(lines.length*4);
    const r={or:37,xor:38,addu:33},imm={addiu:9,lui:15,ori:13,lw:35,sw:43,lq:30,sq:31,andi:12,xori:14,sltiu:11,lbu:36};
    for(const [i,args] of lines.entries()){
      const [op,a,b,c]=args;
      assert.equal(args.length,op==='nop'?1:op==='j'?2:op==='resume'?3:4);
      let word;
      if(op==='resume'){
        const [,address,,count]=sites.find(x=>x[0]===a);
        assert(/^[01]$/.test(b)&&Number(b)<count&&!used.has(a+b));used.add(a+b);
        word=elf.readUInt32LE(pos(address)+4*Number(b));
        if(a==='post'&&b==='0'){
          assert.equal(word&63,45);word=(word&~63)|33; // DADDU -> ADDU
        }else if(a==='graphics'){
          assert.equal(word>>>26,3);word=(word&0x03ffffff)|(2<<26); // tail-call
        }
      }else if(op==='nop')word=0;
      else if(op==='j'){
        assert(Number.isInteger(+a)&&+a>0&&+a<0x10000000&&(+a&3)===0);
        word=(2<<26)|(+a>>>2);
      }else if(Object.hasOwn(r,op))word=(reg(b)<<21)|(reg(c)<<16)|(reg(a)<<11)|r[op];
      else if(op==='sll'){
        assert(Number.isInteger(+c)&&+c>=0&&+c<32);word=(reg(b)<<16)|(reg(a)<<11)|(+c<<6);
      }else if(op==='beq'||op==='bne'){
        const delta=(labels[c]-base)/4-i-1;
        assert(Number.isInteger(delta)&&delta>=-32768&&delta<=32767);
        word=((op==='beq'?4:5)<<26)|(reg(a)<<21)|(reg(b)<<16)|(delta&65535);
      }else{
        assert(Object.hasOwn(imm,op)&&Number.isInteger(+c)&&+c>=-32768&&+c<=65535);
        word=(imm[op]<<26)|(reg(b)<<21)|(reg(a)<<16)|(+c&65535);
      }
      code.writeUInt32LE(word>>>0,4*i);
    }
    assert.equal(used.size,9);
    return {labels,code};
  }
  function probeBytes(elf){
    assert(Buffer.isBuffer(elf)&&elf.length===size&&hash(elf)===elfHash,'Wrong v0.3.3 QR executable');
    const {labels,code}=assemble(elf);
    const patches=[];
    function diff(addr,before,after){
      assert.equal(before.length,after.length);
      for(let i=0;i<before.length;){
        if(before[i]===after[i]){i++;continue}
        const start=i++;
        while(i<before.length&&before[i]!==after[i])i++;
        patches.push([pos(addr)+start,after.subarray(start,i).toString('hex')]);
      }
    }
    for(const [name,address,opcode,count] of sites){
      const bytes=Buffer.alloc(count*4);
      bytes.writeUInt32LE((opcode<<26)|(labels[name]>>>2));
      diff(address,elf.subarray(pos(address),pos(address)+bytes.length),bytes);
    }
    // The historical block must never be written at 0x3a6000 on the QR image.
    for(const [lo,hi] of [[relocated,relocated+code.length],[mailbox,0x3a69ec]])
      assert(elf.subarray(pos(lo),pos(hi)).every(v=>v===0));
    diff(base,Buffer.alloc(code.length),code);
    const header=Buffer.alloc(16);
    [0x54504e49,1,0x140,0x20261127].forEach((w,i)=>header.writeUInt32LE(w,i*4));
    diff(mailbox,Buffer.alloc(header.length),header);
    assert.equal(patches.length,202);
    assert.equal(patches.reduce((n,x)=>n+x[1].length/2,0),691);
    const p=Buffer.from(JSON.stringify({
      base:'dc5668b735db63eaab9720f753a32cbe48350370e90d7ae3e34b7bf0c8e038d7',
      size,offset,patches
    }));
    const l=Buffer.from((JSON.stringify({labels},null,2)+'\n').replace(/\n/g,'\r\n'));
    assert.equal(hash(p),patchHash,'QR_PROFILE_MISMATCH');
    assert.equal(hash(l),labelsHash,'QR_PROFILE_MISMATCH');
    assert.equal(Object.keys(runtimeLabels).length,Object.keys(labels).length);
    for(const [k,v] of Object.entries(labels))assert.equal(runtimeLabels[k],v+relocated-base);
    return p;
  }
  function readLocal(iso){
    // The caller has already verified the ISO. Check the extracted ELF independently.
    const fs=require('node:fs'),elf=Buffer.alloc(size),fd=fs.openSync(iso,'r');
    try{
      const stat=fs.fstatSync(fd);
      assert(stat.isFile()&&stat.size===2540208128,'Wrong QR size');
      assert.equal(fs.readSync(fd,elf,0,size,offset),size,'Short QR read');
    }finally{fs.closeSync(fd)}
    apply(elf,JSON.parse(probeBytes(elf)));
    return elf;
  }
  return Object.freeze({readLocal,probeBytes});
}
const {readLocal,probeBytes}=localProbe({assert,hash,elfHash:base,runtimeLabels:labels,apply});
const loaderSites=Object.freeze([0x19952c,0x199530,0x153ee8,0x153eec,0x320cec,0x320cf0,0x320cf4,
  0x320d34,0x153ee4,0x154150,0x320ba4,0x320ba8,0x19dd5c,0x3a3e0c,0x13a868]);
let checkedWords, checking=false;
function loaderWord(site){
  const i=loaderSites.indexOf(site);
  assert(i>=0 && checkedWords && !checking,'QR loader reference unavailable');
  return checkedWords[i];
}
async function checkLayout(elf,send){
  assert(!checking,'Concurrent QR verification');
  checkedWords=undefined;checking=true;
  try{
    assert(Buffer.isBuffer(elf)&&hash(elf)===elfSha256,'QR probe mismatch');
    const words=loaderSites.map(a=>elf.readUInt32LE(offset(a)));
    const packed=Buffer.alloc(words.length*4);
    words.forEach((w,i)=>packed.writeUInt32LE(w,i*4));
    assert.equal(hash(packed),'f5f930f03d95be67bce42aaf886f861483f7e1229c2d26ab2137ab68587c6812','QR loader reference mismatch');
    const count=await verifyMemory(elf,send);
    checkedWords=Object.freeze(words);
    return count;
  }finally{checking=false}
}
async function verifyMemory(elf,send){
  const areas=[...scratch,[0x3a4600,0x3a46dc],[0x3a5d00,0x3a5d94],[0x3a6000,0x3a6288],
    [0x3a7000,0x3a7400],[0x3a7400,0x3a7800],[0x3a6800,0x3a6810],
    ...[...entries.map(e=>e[0]),0x1a1910,0x19952c,0x153ee8,0x320ba4,0x154150,
      0x19dd5c,0x3a3e0c,0x13a868,0x3a4ad4,0x3a5174].map(a=>[a,a+8])];
  const addresses=[];
  for(const [a,end] of areas)for(let x=a;x<end;x+=4)addresses.push(x);
  for(let i=0;i<addresses.length;i+=128){
    const list=addresses.slice(i,i+128),packet=Buffer.alloc(5*list.length);
    list.forEach((x,j)=>{packet[j*5]=2;packet.writeUInt32LE(x,j*5+1);});
    const reply=await send(packet);
    assert.equal(reply.length,list.length*4);
    list.forEach((x,j)=>assert.equal(reply.readUInt32LE(j*4),elf.readUInt32LE(offset(x)),
      'QR memory conflict 0x'+x.toString(16)));
  }
  return addresses.length;
}
module.exports={seedCore,previousCore,coreHash,isoName,isoHash,base,elfSha256,apply,labels,entries,localIdentity,offset,relocate,scratch,checkLayout,loaderWord,readLocal,probeBytes};
