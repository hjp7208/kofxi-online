const assert=require('node:assert/strict');
module.exports=async function menuRng(sendPacket,report,run){
  const verbose=Boolean(process.env.KOFXI_TEST_MENU_RNG);
  const trace=run && process.env.KOFXI_LIVE_AUTO==='1';
  if(!verbose && !trace)return null;
  const ptr=0x35bde8;
  const req=Buffer.alloc(5);req[0]=2;req.writeUInt32LE(ptr,1);
  const owner=(await sendPacket(req)).readUInt32LE();
  assert(owner>=0x100000&&owner<=0x1fff000&&owner%4===0);
  const rows=verbose?(report.menuRng=[]):null;
  const phases=trace?(run.rngPhases=[]):null;
  let last;
  return {
    addresses:[ptr,owner+168,owner+172,0x9bda28],
    record(scene,sub,flags,updates,words){
      if(rows)rows.push([scene&65535,sub&255,flags&255,updates,...words]);
      // Reuse the menu poll. No extra requests while fighting or writing inputs.
      if(phases)last=words;
    },
    mark(label){
      if(phases && last)phases.push({label,rng:last[0]===owner?last.slice(0,3):null});
    }
  };
};
