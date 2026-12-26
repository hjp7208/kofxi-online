'use strict';
const addresses=[0x9cb268,0x9cb269,0x9cb26a,0x9cb26b,
  0x9cb280,0x9cb281,0x9cb282,0x9cb283,0x9cb284,0x9cb285,0x9cb286];
const max=[1,1,7,7,1,5,1,24,24,1,1];
async function roomLoad(link,host){
  const requested=host?validate(JSON.parse(process.env.KOFXI_LOCAL_OPTIONS))[10]:null;
  if(host&&requested!==0)throw Error('BATTLE_RULES invalid load type');
  const [value,guest]=await link.menuState('arcade-load-v1',requested);
  if(guest!==null || value!==0 || (host&&requested!==value))
    throw Error('BATTLE_RULES invalid load type');
  return value;
}
function validate(values){
  if(!Array.isArray(values)||values.length!==addresses.length||
     !max.every((limit,i)=>Number.isInteger(values[i])&&values[i]<=limit&&
       values[i]>=(i===7||i===8?-24:0)))throw Error('LOCAL_OPTIONS invalid');
  return [...values];
}
async function read(send){
  const packet=Buffer.alloc(5*addresses.length);
  addresses.forEach((address,i)=>packet.writeUInt32LE(address,5*i+1));
  const bytes=await send(packet);
  if(bytes.length!==addresses.length)throw Error('LOCAL_OPTIONS read');
  return Array.from(bytes,(v,i)=>(i===7||i===8)&&v>=128?v-256:v);
}
async function apply(send,report){
  const values=validate(JSON.parse(process.env.KOFXI_LOCAL_OPTIONS));
  const load=report.battle.loadType;
  if(load!==0)throw Error('BATTLE_RULES missing load type');
  values[10]=load;
  report.localOptions={values,original:await read(send),checks:[]};
  const packet=Buffer.alloc(6*addresses.length);
  addresses.forEach((address,i)=>{
    packet[i*6]=4;
    packet.writeUInt32LE(address,i*6+1);
    packet[i*6+5]=values[i]&255;
  });
  await send(packet);
}
async function check(send,report,phase){
  const actual=await read(send);
  report.localOptions.checks.push({phase,actual});
  if(!report.localOptions.values.every((v,i)=>actual[i]===v))throw Error('LOCAL_OPTIONS readback '+phase);
}
module.exports={validate,roomLoad,apply,check};
