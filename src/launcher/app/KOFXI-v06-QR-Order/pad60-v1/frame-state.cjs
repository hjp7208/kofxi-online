const crypto=require('node:crypto');

// Order and signedness are part of the existing JSON digest format. Each
// successful PINE read creates a new row, even on replay of the same frame.
function decodeState(zero,updates){
  let lastRow,decoded;
  return r=>{
    if(lastRow===r)return decoded;
    decoded={
      frame:r[0]-zero,updates:r[2]-updates,consumed:[r[3]-zero,r[4]-zero],
      masks:[r[5]&65535,r[6]&65535],scene:r[7]&65535,timer:r[8]&65535,
      score:[r[9]&65535,r[10]&65535],slots:[r[11]>>>24,r[12]>>>24],
      teams:[r[13]&255,r[14]&255,r[15]&255,r[16]&255,r[17]&255,r[18]&255],
      hp:[r[19]<<16>>16,r[20]<<16>>16,r[21]<<16>>16,r[22]<<16>>16,r[23]<<16>>16,r[24]<<16>>16],
      sub:r[25]&255,rng:[r[26],r[27],r[28]]
    };
    lastRow=r;
    return decoded;
  };
}

const digest=crypto.hash
  ?state=>crypto.hash('sha256',JSON.stringify(state),'hex')
  :state=>crypto.createHash('sha256').update(JSON.stringify(state)).digest('hex');

module.exports={decodeState,digest};
