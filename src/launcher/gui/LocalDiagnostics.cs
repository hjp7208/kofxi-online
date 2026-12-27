using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace KofXiOnline {
 internal static class LocalDiagnostics {
    static int renderFailures;
    static void Save(string name,object data){
        string folder=Support.Folder(PackageFiles.Root,"Diagnostics");
        byte[] bytes=System.Text.Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(data));
        using(var f=new FileStream(Path.Combine(folder,name+".json"),FileMode.CreateNew,FileAccess.Write,FileShare.None))
            f.Write(bytes,0,bytes.Length);
    }
    // No paths, arguments, error messages or symbol source locations.
    internal static void Render(Exception error,string menu,string phase,int slot,int ui,int renderer,
                                 int revision,int issued,int released,int current,int changing){
        try {
            string api=error.Data["kxi.sdl"] as string;
            if(api==null || Interlocked.Increment(ref renderFailures)>4)return;
            var trace=new StackTrace(error,false);
            var frames=new List<string>();
            for(int i=0;i<Math.Min(24,trace.FrameCount);i++){
                var method=trace.GetFrame(i).GetMethod();
                if(method!=null && method.DeclaringType!=null)frames.Add(method.DeclaringType.Name+"."+method.Name);
            }
            Save("render-"+Guid.NewGuid().ToString("N"),new {
                version=1,utc=DateTime.UtcNow.ToString("O"),api,menu,phase,slot,ui,
                thread=Thread.CurrentThread.ManagedThreadId,renderer,revision,issued,released,current,changing,
                exception=error.GetType().Name,frames
            });
        }catch(Exception){ /* Never replace the SDL exception. */ }
    }

    internal sealed class Cancellation {
        readonly string runs,side;
        readonly string id=Guid.NewGuid().ToString("N");
        readonly HashSet<string> prior;
        int requested;

        public Cancellation(string folder,OnlineRole role){
            runs=folder;
            side=role==OnlineRole.Host?"A":"B";
            try {prior=new HashSet<string>(Directories(),StringComparer.OrdinalIgnoreCase);}
            catch(Exception){prior=null;}
        }
        IEnumerable<string> Directories(){
            if(!Directory.Exists(runs))yield break;
            if((File.GetAttributes(runs)&FileAttributes.ReparsePoint)!=0)throw new IOException();
            foreach(string path in Directory.EnumerateDirectories(runs,side+"-*")){
                if(Regex.IsMatch(Path.GetFileName(path),@"\A[AB]-[A-Za-z0-9]{6}\z"))yield return path;
            }
        }
        static bool Missing(string path){
            try {File.GetAttributes(path);return false;}
            catch(FileNotFoundException){return true;}
            catch(DirectoryNotFoundException){return true;}
        }
        public void Record(string reported,bool conflict,string phase,int game,string first,bool confirmed){
            if(conflict || Interlocked.Exchange(ref requested,1)!=0)return;
            try {
                string path=reported;
                if(path==null){
                    if(prior==null)return;
                    foreach(string dir in Directories()){
                        if(prior.Contains(dir))continue;
                        if(path!=null)return; // Cannot attribute concurrent runs safely.
                        path=Path.Combine(dir,"process.json");
                    }
                }
                if(path!=null && !Missing(path))return;
                string run=path==null?null:Path.GetFileName(Path.GetDirectoryName(path));
                var data=new {
                    version=1,utc=DateTime.UtcNow.ToString("O"),session=id,side,run,
                    lastObservedEvent=phase,lastQualityGame=game>0?(int?)game:null,
                    localCancellation=true,exitConfirmed=confirmed,reportAbsentAtObservation=true,
                    // Only Classify/Reject tokens reach this method, never raw lines.
                    firstIssue=first
                };
                if(path==null || Missing(path))Save("cancel-"+id,data);
            }catch(Exception){ /* Best effort after the existing session cleanup. */ }
        }
    }
 }
}
