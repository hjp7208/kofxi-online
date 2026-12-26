'use strict';
// 8 MiB PS2 folder card. PCSX2 reconstructs FAT and the empty root on mount.
const fs=require('node:fs'),path=require('node:path');
const assert=require('node:assert/strict');
function format(){
  const page=Buffer.alloc(8192);
  page.write('Sony PS2 Memory Card Format 1.2.0.0',0,'ascii');
  page.writeUInt16LE(512,40);
  page.writeUInt16LE(2,42);
  page.writeUInt16LE(16,44);
  page[47]=0xff;
  page.writeUInt32LE(8192,48);
  page.writeUInt32LE(41,52);
  page.writeUInt32LE(8135,56);
  page.writeUInt32LE(1023,64);
  page.writeUInt32LE(1022,68);
  page.writeUInt32LE(8,80);
  page.fill(0xff,208,336);
  page[336]=2;
  page[337]=0x2b;
  page.writeUInt32LE(1024,340);
  page.writeUInt32LE(256,344);
  page.writeUInt32LE(8,348);
  page.writeUInt32LE(0xffffffff,352);
  page.writeUInt32LE(8001,368);
  page.fill(0xff,380);
  return page;
}
function checkFresh(rt){
 const root=path.join(rt,'memcards'),card=path.join(root,'KOFXI-JP-test.ps2');
 for(const dir of [root,card]){
  const st=fs.lstatSync(dir);
  assert(st.isDirectory()&&!st.isSymbolicLink()&&fs.realpathSync(dir)===path.resolve(dir));
 }
 assert.deepEqual(fs.readdirSync(card),['_pcsx2_superblock']);
 const f=path.join(card,'_pcsx2_superblock'),st=fs.lstatSync(f),expected=format();
 assert(st.isFile()&&!st.isSymbolicLink()&&st.nlink===1&&st.size===expected.length);
 assert(fs.readFileSync(f).equals(expected));
}
function create(rt){
  const parent=path.join(rt,"memcards");
  assert(fs.realpathSync(parent)===path.resolve(parent)&&!fs.lstatSync(parent).isSymbolicLink());
  const folder=path.join(rt,'memcards','KOFXI-JP-test.ps2');
  fs.mkdirSync(folder);
  fs.writeFileSync(path.join(folder,'_pcsx2_superblock'),format(),{flag:'wx'});
}
// Called once after both instances prove identical cold entry. Never persist
// unlocks, and never accept a non-empty or partially unlocked card here.
async function prepareRoster(report,read,send){
  const cold=report.cold;
  assert.equal(report.memoryCards,'empty-private');
  assert.equal(cold.stage,'roster');
  assert.equal(cold.entry.scene,0x301);
  assert.equal(cold.entry.input,0);
  assert.equal(cold.entry.updates,0);
  assert.deepEqual(cold.entry.roster,[0,0]);
  const vs=require('./pad60-v1/vs-game.cjs');
  vs.actualMode(report.battle.vsMode,await read(vs.modeAddress));
  assert.equal((await read(0x9bdab0))&65535,0x301);
  assert.equal(await read(0x415958),cold.entry.phase);
  assert.equal(await read(0x3a6980),1);
  assert.equal(await read(0x3a698c),1);
  assert.equal((await read(0x9ba210))&0x60,0);
  const addresses=[0x9bec80,0x415a98];
  const packet=Buffer.alloc(14);
  for(const [i,address] of addresses.entries()){
    assert.equal((await read(address))&65535,0,'Expected empty online roster');
    packet[i*7]=5;
    packet.writeUInt32LE(address,i*7+1);
    packet.writeUInt16LE(0x3f9f,i*7+5);
  }
  await send(packet);
  for(const address of addresses)assert.equal((await read(address))&65535,0x3f9f);
  cold.card='empty-private';
}
module.exports={checkFresh,format,create,prepareRoster};
