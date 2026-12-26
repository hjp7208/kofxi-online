'use strict';
// Shared by the phase 4 adapters. Does not load an emulator or open a socket.
const {createHash}=require('node:crypto');
const modes=Object.freeze(['arcade','team','single']);
const limits=[1,7,5,1,2,7,7,1,1,1,1];
function check(ok,code='VS_ROOM_INVALID'){
  if(!ok)throw new Error(code);
}
function mode(value){
  check(modes.includes(value),'VS_MODE_INVALID');
  return value;
}
function requestMode(side,request){
  check(request && typeof request==='object' && !Array.isArray(request));
  if(side==='A'){
    check(Object.hasOwn(request,'vsMode'),'VS_MODE_INVALID');
    return mode(request.vsMode);
  }
  check(side==='B' && !Object.hasOwn(request,'vsMode') && !Object.hasOwn(request,'rules')
    && !Object.hasOwn(request,'loadType'),'VS_GUEST_OVERRIDE');
  return null;
}
function room(offer){
  check(offer && typeof offer==='object' && Object.keys(offer).sort().join(',')==='loadType,rules,vsMode');
  const {vsMode,rules,loadType}=offer;
  mode(vsMode);
  check(Array.isArray(rules) && rules.length===limits.length &&
    limits.every((max,i)=>Number.isInteger(rules[i]) && rules[i]>=0 && rules[i]<=max));
  check(loadType===0);
  return Object.freeze({vsMode,rules:Object.freeze([...rules]),loadType});
}
function signature(identity,offer){
  check(typeof identity==='string' && /^[a-f0-9]{64}$/.test(identity));
  const {vsMode,rules,loadType}=room(offer);
  return createHash('sha256').update(JSON.stringify([identity,'vs-room-v1',vsMode,rules,loadType])).digest('hex');
}
function readback(expected,actual){
  check(mode(expected)===mode(actual),'VS_MODE_MISMATCH');
}
module.exports=Object.freeze({modes,mode,requestMode,room,signature,readback});
