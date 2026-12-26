using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using KofXiOnline;
using F=KofXiOnline.PackageFiles;

internal static partial class InstallPlay {
    // Data-only discovery. Never load assemblies from discovered installations.
    const string DisplayHash="44de542e9a2ed936abdf7282a387051939f345daec50e64bbb14eecf468ffc82";
    static readonly HashSet<string> Editions=new HashSet<string>{"d1942c2ea18af56ebc367dd2f6ee6cc28eadca53972e64cb519463afa6c41a6a",
        "dfc6650e3debb216b9733e0cf094391db077e81b7bf12b6be31effd4c3486c9c",
        "effbdd012e9e006ea63f263efcaef70765367a90c10d153bff669a7356432c04",
        "50ecf7cfc93b8bb62a5921e88763651d4a3f554df4efb2cd7a83346de9a12c55",
        "00d9a76166e099a6e7fa206ff627712aa9bd0e3f943f983ca9711be6d082ac43",
        "02f51a101d78b0b750c567e9d5c2afd3351acfcb9f2ec3aead3057961ad5983e",
        "0b4863afca2e378144aa9f36ee409f86927941d532d48c08c2e20bad39fa54f7",
        "1f0bbc4f2403e3dd27068b68cbe22758d8a71291deabc75f2252c450dcb7c18c",
        "219b80866a5e4e95d904796708e015e99b176d7b1b5f83a00d2d59ed2310805f",
        "230671cbd756f690f2715d61ef512e1ff401cd5a3f7b31da65a3b16d7bee3c1b",
        "2f4e289761abc031b9b17b58766ebcd0fd2c7c2c1ff8e3d76b0ef49f6bc08a4e",
        "3d5c8533ae07ddd81d92da9d4c794142a97c6dfccb85714595d3df3aa520777e",
        "417b8ae17eeacac00ea4c9d04d7e36bd77c947d6adf47637a98a561fee4b929f",
        "46d2604432358fd650aa68ad2540a1f86c793d466fff199a0866825ab93ffdf2",
        "6b604693ba7e78598ec2f63d99f1691485773489381cb01848771390be40f6fd",
        "72ea2ee89a6f18a27407f750ff392a694ecc149b1b99226bc33c25ac1a7a7d24",
        "75c92522140953757ae0f0f56ce9785209b07f5455f1184f3d07fda27bca6a96",
        "7f25c3b48131475bf667ba11418511211a844e235e435e953c551b0f6192bd74",
        "8698993d0a3c03eb0e21aa4f32d2bd8fef263285edbd3bbd18287f31301059a9",
        "8bda4c7a48fcb4d0f0e396587f4d3765df84f19a669e06b6d0e64584b8649064",
        "919becbae52c73a52e580b88827216950ff762203d7ecaf2659ad3b7cbb325c0",
        "9232793efba02f1d8ee55bbb7e7179b5bce265a5c9b4f1f93fd20677482fd5ec",
        "961948b7a89c9010e599835826feae4fd8dd0963ec4a91404ea1fd67ddb0e82c",
        "a8f6dc1937d33d7ea05a108c97987ec6ffb686dd71ad987319d7adcb3b0e8388",
        "add8ba8321988911a7d498aeb3aab0e3ae1af517ba1212bf47ad6e6f4cb6d2c0",
        "bbe1e42a43522d1773721aab1a4c011c7f72559d3de97dedddb56d560bf4d600",
        "bf14deb0bc67b637d9853b5f1b17e3fa6705981afaa9b88035eb65349bee779b",
        "c4ae9ab6cfc7d160f5fdbf630fb5e5f46b0a72341e4127938818b924c5399769",
        "c9dab602336a5bf7c8f6b09f4951720ab6731fd58f6ac490bb1c89fccad87f88",
        "dbbaf4467d3d507f513bef531f0d2a14f43749451066d8d5fa3f948f3ffa0bd2",
        "fa0bf534e2653863dc75835c1fe30a6ba80d27fe2913f2913aa2c5e3603cacf8",
        "53a3ea3be9775bcc852cdc251fa0c1938715f11f88502f719a162f2e5e181c90",
        "fd0142745e7d86d659db70a348d83439234a8e75d009639664d44128a06d65f5",
        "8dc465c35dad37e5db5f85b75d93eabe966522ab761f4f8d5e4ce8f0725b235b",
        "0ad2b0d2b495516b0bc08f8839ed0273bf909c13aa8a431c89af0f99f56d0db1",
    };
    internal sealed class Found {
        public string Offline,AltOnline,AltDisplay;
        public string Profile,Menu,Online,Bios,Display,Pin;
        public long Used;
        public bool Broken,Conflict;
    }
    static bool LocalFile(string path,long max) {
        try {
            Local(path);
            if(path.IndexOf(':',2)>=0)return false;
            Safe(path);
            var file=new FileInfo(path);
            return file.Exists && file.Length>0 && file.Length<=max;
        }catch(Exception){return false;}
    }
    static bool Valid(string file,string pin,Dictionary<string,string> cache) {
        if(!LocalFile(file,8589934592L))return false;
        try {
            string hash;
            if(!cache.TryGetValue(file,out hash))cache[file]=hash=Digest(file);
            return hash==pin;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
    static bool DisplayFile(string file) {
        if(!LocalFile(file,268435456)||!GameFiles.IsEmulator(file))return false;
        try {
            using(var r=new BinaryReader(File.OpenRead(file))){
                if(r.ReadUInt16()!=0x5a4d)return false;
                r.BaseStream.Position=60;
                r.BaseStream.Position=r.ReadUInt32();
                return r.ReadUInt32()==0x4550 && r.ReadUInt16()==0x8664 &&
                    System.Diagnostics.FileVersionInfo.GetVersionInfo(file).ProductName=="PCSX2";
            }
        }catch(Exception){return false;}
    }
    static string[] Children(string path) {
        try {
            Local(path);Safe(path);
            return Directory.EnumerateDirectories(path).Take(512).ToArray();
        }catch(Exception){return new string[0];}
    }
    static IEnumerable<string> Standard(string parent){
        yield return parent;
        yield return F.Root.TrimEnd('\\');
        var container=Directory.GetParent(F.Root.TrimEnd('\\'));
        if(container!=null)yield return container.FullName;
        var user=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if(!String.IsNullOrWhiteSpace(user))yield return Path.Combine(user,"Downloads");
        yield return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        yield return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        yield return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        yield return user;
        yield return Path.GetPathRoot(parent);
        if(!String.IsNullOrWhiteSpace(user))yield return Path.GetPathRoot(user);
    }
    static IEnumerable<string> Places(string root){
        yield return root;
        yield return Path.Combine(root,"Play");yield return Path.Combine(root,"Local");
        foreach(string child in Children(root)) {
            var name=Path.GetFileName(child);
            if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^(KXI|KOF|QR\d|u6-|Play$|Local$)",System.Text.RegularExpressions.RegexOptions.IgnoreCase))continue;
            yield return child;
            foreach(var sub in new[]{"Play","Local","Timing"})yield return Path.Combine(child,sub);
            if(name.StartsWith("KOF",StringComparison.OrdinalIgnoreCase))
                foreach(var inner in Children(child)){
                    var tag=Path.GetFileName(inner);
                    if(tag.StartsWith("KXI-",StringComparison.OrdinalIgnoreCase))yield return inner;
                    if(tag.StartsWith("QR",StringComparison.OrdinalIgnoreCase))yield return Path.Combine(inner,"Play");
                }
        }
    }
    static long Activity(string dir,string file){
        long time=File.GetLastWriteTimeUtc(file).Ticks;
        var runs=Path.Combine(dir,F.Folder,"runs");
        foreach(string run in Children(runs)){
            string summary=Path.Combine(run,"process.json");
            if(LocalFile(summary,16777216))time=Math.Max(time,File.GetLastWriteTimeUtc(summary).Ticks);
        }
        return time;
    }
    static void ReadPaths(string dir,Found x){
        var source=Path.Combine(dir,"source.txt");
        if(LocalFile(source,4096))x.Menu=File.ReadAllText(source).Trim();
        var file=Path.Combine(dir,F.Folder,"paths.json");
        if(!LocalFile(file,65536))return;
        var d=new JavaScriptSerializer{MaxJsonLength=65536,RecursionLimit=4}.Deserialize<Dictionary<string,string>>(File.ReadAllText(file));
        d.TryGetValue("iso",out x.Online);d.TryGetValue("bios",out x.Bios);d.TryGetValue("displaySource",out x.Display);
    }
    // Reuse the launcher's own option lists. Avoid silent per-field fallback.
    static void CheckOptions(Preferences prefs){
        var lists=Launcher.InstallOptions;
        foreach(var pair in lists){
            var text=(string)prefs[pair.Key];
            if(String.IsNullOrEmpty(text))continue;
            var values=text.Split('|');
            if(values.Length!=pair.Value.Length)throw new InvalidDataException("options");
            for(int i=0;i<values.Length;i++)
                if(!pair.Value[i].Split(';')[1].Split('|').Contains(values[i]))throw new InvalidDataException("option");
        }
    }
    static Found Find(string[] roots){
        var found=new List<Found>();
        var cache=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(var dir in roots.Where(v=>!String.IsNullOrEmpty(v)).Distinct(StringComparer.OrdinalIgnoreCase)
            .SelectMany(Places).Distinct(StringComparer.OrdinalIgnoreCase)){
            try{
                var gui=Path.Combine(dir,F.Menu);
                if(!LocalFile(gui,33554432))continue;
                string approved=Digest(gui);
                if(approved!=GuiDigest && !Editions.Contains(approved))continue;
                var item=new Found();
                try{ReadPaths(dir,item);}catch(Exception){item.Broken=true;}
                var profile=Path.Combine(dir,"settings.xml");
                if(LocalFile(profile,1048576)){
                    try{
                        var pin=Digest(profile);
                        var p=Portable.Read(profile,false);CheckOptions(p);
                        F.Check(profile,pin);
                        item.Used=Activity(dir,profile);
                        item.Profile=profile;item.Pin=pin;
                        if(String.IsNullOrEmpty(item.Menu))item.Menu=p.Iso;
                        if(String.IsNullOrEmpty(item.Online))item.Online=p.NetplayIso;
                        if(String.IsNullOrEmpty(item.Display))item.Display=p.Emulator;
                        if(!String.IsNullOrEmpty(p.Iso)&&p.Iso!=item.Menu)item.Offline=p.Iso;
                        item.AltOnline=p.NetplayIso;item.AltDisplay=p.Emulator;
                    }catch(Exception){item.Broken=true;}
                }else item.Broken=true;
                found.Add(item);
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        var ordered=found.OrderByDescending(x=>x.Used).ToList();
        var best=ordered.FirstOrDefault()??new Found();
        best.Conflict=ordered.Any(x=>x.Used==best.Used && (x.Pin!=best.Pin ||
              x.Menu!=best.Menu || x.Online!=best.Online || x.Display!=best.Display || x.Bios!=best.Bios));
        best.Menu=ordered.SelectMany(x=>new[]{x.Menu,x.Offline}).FirstOrDefault(v=>Valid(v,Japanese,cache));
        best.Online=ordered.SelectMany(x=>new[]{x.Online,x.AltOnline}).FirstOrDefault(v=>Valid(v,IsoDigest,cache));
        best.Bios=ordered.Select(x=>x.Bios).FirstOrDefault(v=>Valid(v,BiosDigest,cache));
        best.Display=ordered.SelectMany(x=>new[]{x.Display,x.AltDisplay})
            .FirstOrDefault(v=>Valid(v,DisplayHash,cache)&&DisplayFile(v));
        return best;
    }
    static Found Choose(string parent){
        var x=Find(Standard(parent).ToArray());
        if(x.Profile==null||x.Conflict){
            var choice=MessageBox.Show(F.T("No unique compatible settings. Choose a settings file? No uses defaults.",
                "設定を特定できません。設定ファイルを選びますか？「いいえ」で初期設定を使用します。",
                "호환 설정을 하나로 정할 수 없습니다. 설정 파일을 선택할까요? 아니요를 누르면 기본값을 사용합니다."),
                "KOF XI Online",MessageBoxButtons.YesNoCancel);
            if(choice==DialogResult.Cancel)throw new OperationCanceledException();
            x.Profile=null;x.Pin=null;
            if(choice==DialogResult.Yes){
                stage="profile";
                var profile=Pick(F.T("Settings or backup","設定またはバックアップ","설정 또는 백업"),"Settings|settings.xml;settings.previous;settings.initial;user.config");
                Local(profile);Safe(profile);CheckOptions(Portable.Read(profile,true));
                var manual=new Found();
                try{ReadPaths(Path.GetDirectoryName(profile),manual);}catch(Exception){}
                var cache=new Dictionary<string,string>();
                if(Valid(manual.Menu,Japanese,cache))x.Menu=manual.Menu;
                if(Valid(manual.Online,IsoDigest,cache))x.Online=manual.Online;
                if(Valid(manual.Bios,BiosDigest,cache))x.Bios=manual.Bios;
                if(Valid(manual.Display,DisplayHash,cache)&&DisplayFile(manual.Display))x.Display=manual.Display;
                x.Profile=profile;x.Pin=Digest(profile);
            }
        }
        stage="assets";
        if(x.Profile!=null && !explicitLanguage)F.Language=Portable.Read(x.Profile,true).Language;
        var places=new[]{parent,F.Root,Path.Combine(parent,"games"),Path.Combine(F.Root,"games")};
        if(x.Menu==null)x.Menu=HostChecks.Discover(places,false);
        if(x.Bios==null)x.Bios=HostChecks.Discover(places.Concat(new[]{Path.GetDirectoryName(x.Menu),Path.Combine(parent,"bios"),Path.Combine(F.Root,"bios")}),true);
        if(x.Menu==null||x.Bios==null){
            var answer=MessageBox.Show(Messages.Current(LocalEdition.Later),"KOF XI Online",MessageBoxButtons.YesNoCancel);
            if(answer==DialogResult.Cancel)throw new OperationCanceledException();
            if(answer==DialogResult.No)return new Found{Profile=x.Profile,Pin=x.Pin};
        }
        if(x.Menu==null)x.Menu=Pick(F.T("Japanese original menu ISO","日本版オリジナル ISO","메뉴용 일본판 원본 ISO"),"ISO|*.iso");
        if(x.Online==null)x.Online=LocalEdition.Nearby(x.Menu,parent);
        if(x.Bios==null)x.Bios=Pick("PS2 BIOS","BIOS|*.bin;*.rom|All|*.*");
        if(x.Display!=null)F.Check(x.Display,DisplayHash);
        return x;
    }
}
namespace KofXiOnline {
    internal sealed partial class Launcher {
        internal static Dictionary<string,string[]> InstallOptions { get { return gameOptionRows; } }
    }
}
