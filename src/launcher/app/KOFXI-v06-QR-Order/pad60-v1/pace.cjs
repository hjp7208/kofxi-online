// Estimate how far we lead from the latest ordered remote inputs. Only use
// timestamps that have already arrived on this peer, never the input masks.
const frameMs=1000/59.94;
function makePacer({rttMs,cap,trigger=12,target=7,history=5}){
  const samples=[];
  let active=false,last=-Infinity;
  function observe(sent,received,ordered){
    if(ordered-last>frameMs*5){samples.length=0;active=false;}
    last=ordered;
    samples.push(received-sent-rttMs/2);
    if(samples.length>history)samples.shift();
  }
  function delay(now){
    if(!cap||samples.length<history||now-last>frameMs*2||now<last)return 0;
    const lead=samples.toSorted((a,b)=>a-b)[history>>1];
    if(lead>=trigger)active=true;
    if(lead<=target)active=false;
    return active?Math.min(cap,(lead-target)/8):0;
  }
  return {observe,delay};
}
module.exports={makePacer,frameMs};
