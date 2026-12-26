'use strict';
const assert=require('node:assert/strict');
const {crc32}=require('node:zlib');
// This profile uses uncompressed PCSX2 2.4 slots. Repoint only the serialized
// host ELF metadata, never guest RAM, so the per-run portable directory works.
module.exports=function localState(bytes,elf){
  const end=bytes.length-22;
  assert.equal(bytes.readUInt32LE(end),0x06054b50);
  const directory=bytes.readUInt32LE(end+16);
  const entries=[];
  for(let p=directory;p<end;){
    assert.equal(bytes.readUInt32LE(p),0x02014b50);
    const n=bytes.readUInt16LE(p+28), off=bytes.readUInt32LE(p+42);
    const name=bytes.toString('utf8',p+46,p+46+n);
    entries.push({p,off,name});
    p+=46+n+bytes.readUInt16LE(p+30)+bytes.readUInt16LE(p+32);
  }
  const {p,off}=entries.find(e=>e.name==='PCSX2 Internal Structures.dat');
  assert.equal(bytes.readUInt32LE(off),0x04034b50);
  assert.equal(bytes.readUInt16LE(p+10),0);
  assert.equal(bytes.readUInt16LE(off+6)&8,0);
  const size=bytes.readUInt32LE(p+20);
  const start=off+30+bytes.readUInt16LE(off+26)+bytes.readUInt16LE(off+28);
  const data=bytes.subarray(start,start+size);
  assert.equal(crc32(data),bytes.readUInt32LE(p+16));
  const from=data.indexOf('host:');
  assert(from>=4);
  const len=data.readUInt32LE(from-4);
  assert(data.toString('utf8',from,from+len).endsWith('\\probe.elf'));
  const file=Buffer.from('host:'+elf);
  const delta=file.length-len;
  const updated=Buffer.concat([data.subarray(0,from),file,data.subarray(from+len)]);
  updated.writeUInt32LE(file.length,from-4);
  const crc=crc32(updated);
  const result=Buffer.concat([bytes.subarray(0,start),updated,bytes.subarray(start+size)]);
  for(const pos of [off+14,p+delta+16]){
    result.writeUInt32LE(crc,pos);
    result.writeUInt32LE(updated.length,pos+4);
    result.writeUInt32LE(updated.length,pos+8);
  }
  for(const entry of entries)if(entry.off>off)
    result.writeUInt32LE(entry.off+delta,entry.p+delta+42);
  result.writeUInt32LE(directory+delta,end+delta+16);
  return result;
};
