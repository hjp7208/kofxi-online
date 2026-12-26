'use strict';
// Run every closer. Keep the first exception, even if several cleanup steps fail.
async function finish(primary, steps) {
  let first=primary;
  for(const [phase,close] of steps){
    try { await close(); }
    catch(error) {
      if(!first)first=error;
      if(first && typeof first==='object' && Object.isExtensible(first))
        (first.closeFailures??=[]).push(phase);
    }
  }
  if(!primary && first)throw first;
}
function category(e) {
  const s=String(e?.message||'');
  if(/MENU_STREAM_STALE|MENU_STREAM_OVERFLOW/.test(s))return 'menu-delay';
  if(e?.m0Guard || /Gate (initial release|member polls|mode mismatch|still parked)/.test(s))return 'menu-start';
  if(/Invalid menu|menu header|menu payload|Unexpected direction|Order changed|menu close/i.test(s))return 'menu-order';
  if(/PINE|diagnostic ELF|PCSX2/i.test(s))return 'emulator';
  if(/reader|controller/i.test(s))return 'controller';
  return null;
}
module.exports={finish,category};

function mark(report,game,phase){
 if(report.firstFailure)return;
 report.location={game,phase};
}
function first(report,error,origin){
 if(report.firstFailure)return report.firstFailure;
 const {game:localGame,phase}=report.location||{game:0,phase:report.stage||'startup'};
 const game=error?.game??localGame;
 const graph=game>0?report.games?.[game-1]:null;
 const frame=error?.frame??graph?.frames??0;
 if(error)Object.defineProperty(report,'firstCause',{value:error});
 return report.firstFailure={game,frame,phase,localGame,origin,
   lastChecked:graph?.sync?.checked??0,networkGame:graph?.network?game:null,
   loadGame:report.cold?.preview?.game===game?game:null};
}
Object.assign(module.exports,{mark,first});
