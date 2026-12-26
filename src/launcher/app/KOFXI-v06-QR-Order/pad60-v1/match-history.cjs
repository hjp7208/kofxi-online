'use strict';
// Live package only. The experimental runner keeps full archives in its own module.
const fs=require('node:fs'),path=require('node:path');
function performanceSummary(report,g){
  const c=g.confirmations;
  if(!c?.length || !g.clockStart || !g.clockEnd)return;
  const first=c[0],last=c.at(-1);
  const lo=first.committed+g.clockStart.offset,hi=last.committed+g.clockEnd.offset;
  const result={battleHz:1000*(last.updates-first.updates)/(last.committed-first.committed)};
  try{
    const internal=require('./display-metrics.cjs')(report,g).all.mean;
    const hud=path.join(report.instance.runtime,'hud-rate.csv');
    result.internalFps=internal;
    if(process.env.KOFXI_HUD_PRESENT==='1' || fs.existsSync(hud)){
      const windows=[];
      const data=fs.existsSync(hud)?fs.readFileSync(hud,'utf8'):'';
      for(const row of data.trim().split(/\r?\n/)){
        if(!row)continue;
        const [start,end,count,fps]=row.split(',').map(Number);
        if(start<lo*1000 || end>hi*1000)continue;
        if(!(end-start>=500000 && Number.isInteger(count) && count>=0 &&
            fps===Math.round(count*1000000/(end-start)))){
          result.incomplete=true;
          continue;
        }
        windows.push([start,end,count,fps]);
      }
      result.hudSamples=windows.length;
      if(windows.length){
        result.fps=windows.reduce((sum,w)=>sum+w[3],0)/windows.length;
        result.validPresentHz=windows.reduce((sum,w)=>sum+w[2],0)*1000000/
          windows.reduce((sum,w)=>sum+w[1]-w[0],0);
      }else result.incomplete=true;
    }else result.fps=internal;
    const b=fs.readFileSync(path.join(report.instance.runtime,'present-us.bin'));
    let shortGaps=0,near30ms=0,prev,count=0,excessMs=0,worstMs=0,covered=false;
    for(let i=0;i+8<=b.length;i+=8){
      const t=Number(b.readBigUInt64LE(i))/1000;
      if(t<=lo)covered=true;
      if(prev!==undefined && t>lo){
        const gap=Math.min(hi,t)-Math.max(lo,prev);
        worstMs=Math.max(worstMs,gap);
        if(prev>=lo && t<=hi){
          if(gap<8)shortGaps++;
          if(gap>=29 && gap<=32)near30ms++;
        }
        if(gap>=25.02){count++;excessMs+=gap-16.68;}
      }
      prev=t;
      if(t>=hi)break;
    }
    if(covered && prev>=hi)result.present25={count,excessMs,worstMs,shortGaps,near30ms};
    else result.incomplete=true;
  }catch{result.incomplete=true;}
  return result;
}
function archiveMatch(report){
  const g=report.games.at(-1);
  g.liveStats=performanceSummary(report,g);
  report.exchange.wire.rows=[];
  delete g.confirmations;
  delete g.firstDone;
  if(g.pacing)delete g.pacing.commands;
}
function summarize(p){
  const {time,finished,success,stage,cleanup,termination,divergence,desyncEvidence,frameTimeout,emulatorSha256,identity}=p;
  const clean=s=>s?.replace(/[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}|[0-9a-f]{64}/ig,'[redacted]').slice(0,800);
  const games=(p.games||[]).map((g,i)=>{
    const {frames,ko,winner,score,digest,order,leaders}=g;
    const {delay,window,rttMs}=g.network||{};
    const waits=(g.inputWaits||[]).filter(w=>w.reason==='window');
    const corrections=[0,0,0,0];
    for(const r of g.corrections||[])corrections[r.depth-1]++;
    return {game:i+1,frames,ko,winner,score,digest,order,leaders,initial:{rng:g.initial?.rng,teams:g.initial?.teams},
      network:{delay,window,rttMs},sync:{checked:g.sync?.checked,udp:g.sync?.udp},corrections,replaySteps:g.replaySteps,
      waits:{count:waits.length,ms:waits.reduce((a,w)=>a+w.ms,0)},
      inputConsumption:g.inputConsumption,stats:g.liveStats||performanceSummary(p,g)};
  });
  const manualMenus=(p.manualMenus||[]).map(m=>({outcome:m.outcome,route:m.route,choices:m.choices,snapshot:m.snapshot,fromGame:m.fromGame,toGame:m.toGame,
    firstNeutralUpdate:m.firstNeutralUpdate,sync:{target:m.sync?.target}}));
  const both=p.both?.map(peer=>({battle:peer.battle,games:peer.games.map(({digest,frames,winner,score})=>({digest,frames,winner,score}))}));
  return {resume:p.resume,resumeFailure:p.resumeFailure,battle:p.battle,
    localOptions:p.localOptions,openingSync:p.openingSync,time,finished,success,stage,emulatorSha256,identity,cleanup,error:clean(p.error),cleanupError:clean(p.cleanupError),
    termination,divergence,desyncEvidence,frameTimeout,games,manualMenus,both};
}
module.exports={archiveMatch,summarize};
