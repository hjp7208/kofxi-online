'use strict';
const assert=require('node:assert/strict');
async function reconcile({link,state}){
  const peers=await link.menuState('opening-neutral-v1',state);
  assert.equal(peers.length,2);
  for(const peer of peers)assert.deepEqual(peer,state,'Opening neutral mismatch');
  return null;
}
module.exports={reconcile};
