using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace KofXiOnline
{
    internal static class QrEnvironment
    {
#if AUTO_CARD
        internal const string Edition="v0.6.0-beta.1 · QR v0.3.3 · Normal";
#elif ISO_MATCH && !VS_ARCADE_ONLY
        internal const string Edition="v0.6 · QR · Arcade / Team / Single VS";
#elif ISO_MATCH
        internal const string Edition="ISO Match Test · Arcade VS";
#elif VS_LOCAL
        internal const string Edition="VS Test · 127.0.0.1 · Muted";
#elif VS_MODES
        internal const string Edition="v0.3.3 QR / DX11 / v0.6 VS Modes";
#elif HUD_POSITION
        internal const string Edition="v0.3.3 QR / DX11 / v0.6 HUD Position";
#elif PERSONAL_OPTIONS
        internal const string Edition="v0.3.3 QR / DX11 / v0.6 Host Load Type";
#elif BATTLE_RULES
        internal const string Edition="v0.3.3 QR / DX11 / v0.6 Battle Settings";
#elif PERSONAL_INPUT
        internal const string Edition="v0.3.3 QR / DX11 / v0.6 Personal Input";
#elif ORDER_SYNC
        internal const string Edition="v0.3.3 QR / RC2.1 HUD / DX11 / v0.6 Order Sync 2";
#else
        internal const string Edition="v0.3.3 QUICK RESET v3 / RC2.1 HUD / DX11";
#endif
        static string Resource(string name)
        {
            using(var r=new StreamReader(typeof(QrEnvironment).Assembly.GetManifestResourceStream(name)))
                return r.ReadToEnd();
        }

        internal static string FindInstall(string saved)
        {
            // Always use the isolated, pinned runtime for this build.
#if ORDER_SYNC
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"KOFXI-v06-QR-Order");
#else
            for(var dir=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);dir!=null;dir=dir.Parent)
                foreach(var relative in new[]{"KOFXI-v05-QR-Live",@".local\v05-qr\KOFXI-v05-QR-Live"})
                {
                    string candidate=Path.Combine(dir.FullName,relative);
                    if(File.Exists(Path.Combine(candidate,"manifest.json"))) return candidate;
                }
            return "";
#endif
        }

        internal static string FindNode()
        {
            return Path.GetFullPath(Path.Combine(PackageFiles.Root,"Engine","node.exe"));
        }

        // Hold a read-only share across process creation and the complete child lifetime.
        internal static FileStream LockNode(string candidate)
        {
            string exe=FindNode();
            if(!String.Equals(candidate,exe,StringComparison.OrdinalIgnoreCase) || !LocalEdition.Local(exe))return null;
            FileStream handle=null;
            try {
                handle=new FileStream(exe,FileMode.Open,FileAccess.Read,FileShare.Read);
                if(handle.Length!=100097864L || PackageFiles.Hash(handle)!="14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5" || !LocalEdition.Local(exe))return null;
                var result=handle;handle=null;return result;
            }
            catch(IOException){return null;}
            catch(UnauthorizedAccessException){return null;}
            finally{if(handle!=null)handle.Dispose();}
        }

        internal static void NodeEnvironment(ProcessStartInfo info)
        {
            var env=info.EnvironmentVariables;
            foreach(string k in env.Keys.Cast<string>().ToArray()){
                string name=k.ToUpperInvariant();
                if(name.StartsWith("NODE_",StringComparison.Ordinal)||name.StartsWith("NPM_",StringComparison.Ordinal)||
                   name.StartsWith("OPENSSL_",StringComparison.Ordinal)||name.StartsWith("UV_",StringComparison.Ordinal)||
                   name=="ICU_DATA"||name=="SSLKEYLOGFILE"||name=="PSMODULEPATH")env.Remove(k);
            }
            string system=Environment.SystemDirectory,windows=Path.GetDirectoryName(system);
            string ps=Path.Combine(system,"WindowsPowerShell","v1.0");
            env["SystemRoot"]=windows;env["windir"]=windows;
            env["ComSpec"]=Path.Combine(system,"cmd.exe");
            env["PATH"]=String.Join(";",new[]{system,windows,Path.Combine(system,"Wbem"),ps});
        }

        internal static string IniPath(string exe)
        {
            string folder=Path.GetDirectoryName(exe);
            string txt=Path.Combine(folder,"portable.txt");
            if(File.Exists(txt)) folder=Path.GetFullPath(Path.Combine(folder,File.ReadAllText(txt).Trim()));
            else if(!File.Exists(Path.Combine(folder,"portable.ini")))
                folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"PCSX2");
            return Path.Combine(folder,"inis","PCSX2.ini");
        }

        internal static string LocalBios(string exe)
        {
            string ini=IniPath(exe), section="", folder="bios", name="";
            if(File.Exists(ini)) foreach(var line in File.ReadLines(ini))
            {
                string s=line.Trim();
                if(s.StartsWith("[")) section=s.ToLowerInvariant();
                int i=s.IndexOf('=');
                if(i<=0 || !s.Substring(0,i).Trim().Equals("bios",StringComparison.OrdinalIgnoreCase)) continue;
                string value=s.Substring(i+1).Trim().Trim('"');
                if(section=="[folders]") folder=value;
                if(section=="[filenames]") name=value;
            }
            string baseDir=Path.GetDirectoryName(Path.GetDirectoryName(ini));
            string biosDir=Path.GetFullPath(Path.Combine(baseDir,folder));
            if(name.Length>0 && File.Exists(Path.Combine(biosDir,name))) return Path.Combine(biosDir,name);
            var files=Directory.Exists(biosDir) ? Directory.GetFiles(biosDir,"*.bin") : new string[0];
            return files.Length==1 ? files[0] : null;
        }

        internal static string Version(string path)
        {
            if(!File.Exists(path)) return "—";
            return FileVersionInfo.GetVersionInfo(path).ProductVersion??"—";
        }

        internal static async Task<string> Check(OnlineRequest request,string language,CancellationToken token)
        {
            Func<string,string,string,string> t=(en,ja,ko)=>LanguageText.Select(language,en,ja,ko);
            string root=request.InstallDirectory;
            if(!Directory.Exists(root) || !File.Exists(Path.Combine(root,"live.cjs")))
                throw new IOException(t("Select the QR installation containing live.cjs in ISO SETTINGS.","ISO設定で live.cjs のある QR フォルダーを選択してください。","ISO 설정에서 live.cjs가 있는 QR 설치 폴더를 선택하세요.")+"\n"+root);
            var node=FindNode();
            if(!String.Equals(node,request.NodePath,StringComparison.OrdinalIgnoreCase))
                throw new IOException(Messages.Get(language,"Check Node.js and the QR installation."));
            if(request.CompareOnly&&String.IsNullOrWhiteSpace(request.NetplayIso)){
                request.NetplayIso=await Task.Run(()=>LocalEdition.Resolve(PackageFiles.Root,null),token);
                if(request.NetplayIso==null)throw new InvalidDataException(Messages.Get(language,LocalEdition.Missing));
            }
            var json=new JavaScriptSerializer();
            var info=new ProcessStartInfo(node,"--no-addons --no-global-search-paths -") {
                WorkingDirectory=root, UseShellExecute=false, CreateNoWindow=true,
                RedirectStandardInput=true, RedirectStandardOutput=true, RedirectStandardError=true,
                StandardOutputEncoding=Encoding.UTF8, StandardErrorEncoding=Encoding.UTF8 };
            NodeEnvironment(info);
            string script=Resource("qr-check.cjs")+"\ninspect(process.cwd(),"+
                json.Serialize(request.NetplayIso)+","+Resource("release.json")+","+
                json.Serialize(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))+
#if ISO_MATCH
                (request.CompareOnly?",true":",false")+
#endif
                ").then(value=>console.log(JSON.stringify(value)));";
            Dictionary<string,object> result;
            token.ThrowIfCancellationRequested();
            using(var runtime=await Task.Run(()=>LockNode(node),token).ConfigureAwait(false))
            {
            if(runtime==null)throw new IOException(Messages.Get(language,"Check Node.js and the QR installation.")+"\n"+node);
            token.ThrowIfCancellationRequested();
            using(var process=Process.Start(info))
            using(var stop=token.Register(delegate {
                try { if(!process.HasExited) process.Kill(); }
                catch(InvalidOperationException) { }
                catch(System.ComponentModel.Win32Exception) { }
            }))
            {
                var output=process.StandardOutput.ReadToEndAsync();
                var error=process.StandardError.ReadToEndAsync();
                byte[] bytes=Encoding.UTF8.GetBytes(script);
                using(var input=process.StandardInput.BaseStream)
                    await input.WriteAsync(bytes,0,bytes.Length,token).ConfigureAwait(false);
                await Task.WhenAll(output,error).ConfigureAwait(false);
                process.WaitForExit();
                token.ThrowIfCancellationRequested();
                if(process.ExitCode!=0 || String.IsNullOrWhiteSpace(output.Result))
                    throw new IOException(t("Check Node.js and the QR installation.","Node.js と QR を確認してください。","Node.js와 QR 설치 상태를 확인하세요.")+"\n"+request.NodePath+"\n"+root);
                result=json.Deserialize<Dictionary<string,object>>(output.Result);
            }
            }
            if(!(bool)result["ok"])
            {
                string stage=(string)result["stage"];
                string hint=stage=="iso" ? t("Choose the v0.3.3 QR ISO in ISO SETTINGS.","ISO設定で v0.3.3 QR を選択してください。","ISO 설정에서 v0.3.3 QR 대전용 ISO를 지정하세요.") :
#if ORDER_SYNC
                    stage=="manifest" ? t("Select the bundled KOFXI-v06-QR-Order folder in ISO SETTINGS.","ISO設定で同梱の KOFXI-v06-QR-Order を選択してください。","ISO 설정에서 이 실행기와 함께 만든 KOFXI-v06-QR-Order 폴더를 선택하세요.") :
#endif
                    stage=="bios" ? t("Check the BIOS file and paths.json.","BIOS と paths.json を確認してください。","QR용 BIOS 파일과 paths.json의 bios 경로를 확인하세요.") :
                    stage=="paths" ? t("Check iso, bios and displaySource in paths.json.","paths.json のパスを確認してください。","paths.json의 iso, bios, displaySource 절대 경로를 확인하세요.") :
                    t("Restore this file from the verified QR installation.","検証済み QR のファイルを復元してください。","검증된 QR 설치본에서 해당 파일을 복원하세요.");
                throw new InvalidDataException(stage+" · "+result["reason"]+"\n"+result["file"]+"\n"+hint);
            }
#if ISO_MATCH
            if(result.ContainsKey("comparisonOnly")&&!request.CompareOnly)throw new InvalidDataException(Messages.Get(language,LocalEdition.Missing));
            if(result.ContainsKey("comparisonOnly"))
                return t("ISO comparison only. This build cannot start this edition.",
                    "ISO 照合のみ。この版は起動できません。","ISO 비교만 가능합니다. 이 판본은 아직 대전을 시작할 수 없습니다.")+
                    "\n"+result["iso"]+"\nSHA-256 "+result["sha256"];
#endif
            string source=(string)result["source"];
            return Edition+" · "+result["files"]+" OK · Node "+result["node"]+
                "\n"+t("Online core","対戦コア","온라인 코어")+"  "+((string)result["core"]).Substring(0,16)+"…  "+Path.Combine(root,"runtime","pcsx2-qt.exe")+
                "\nISO  "+result["iso"]+"\nBIOS  "+result["bios"]+"\n"+result["save"]+
                "\n"+t("Display source","画面設定の参照元","화면 설정 출처")+(source==""?"  —":"  PCSX2 "+Version(source)+"  "+source+"\n"+result["ini"])+
                "\n"+result["aspect"]+" · "+((object.Equals(result["fullscreen"],true))?Messages.Get(language,"Fullscreen"):Messages.Get(language,"Windowed"))+
                (object.Equals(result["defaults"],true)?t(" (includes defaults)"," (既定値あり)"," (기본값 포함)"):"");
        }
    }
}
