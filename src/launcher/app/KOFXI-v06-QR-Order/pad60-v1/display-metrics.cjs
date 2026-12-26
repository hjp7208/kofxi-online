const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');

module.exports=function displayMetrics(report,g){
  const csv=fs.readFileSync(path.join(report.instance.runtime,'status-fps.csv'),'utf8');
  const samples=csv.trim().split(/\r?\n/).map(line=>line.split(',').map(Number));
  function measure(from){
    const first=g.confirmations[from], last=g.confirmations.at(-1);
    const lo=first.committed+g.clockStart.offset, hi=last.committed+g.clockEnd.offset;
    const fps=samples.filter(r=>r[0]/1000>=lo && r[0]/1000<=hi).map(r=>r[1]).sort((a,b)=>a-b);
    assert(fps.length>0);
    const n=fps.length;
    return {samples:n,mean:fps.reduce((s,x)=>s+x,0)/n,below55:fps.filter(x=>x<55).length,below59:fps.filter(x=>x<59).length,above61:fps.filter(x=>x>61).length,median:(fps[(n-1)>>1]+fps[n>>1])/2,min:fps[0],max:fps.at(-1),
      near60:fps.filter(f=>f>=59 && f<=61).length,
      battleHz:1000*(last.updates-first.updates)/(last.committed-first.committed)};
  }
  return {all:measure(0),from60:g.confirmations.length>60?measure(59):null};
};
