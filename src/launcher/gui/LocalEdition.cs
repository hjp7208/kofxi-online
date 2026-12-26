// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using F=KofXiOnline.PackageFiles;
namespace KofXiOnline {
 internal static class LocalEdition {
    internal const string Name="KOFXI-JP-v0.3.3-qr.iso";
    internal const string Hash="61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8";
    internal const string MenuHash="3c8b0d6e986815a747755b8fac0b33c05244b66a6aec6c6f9a0e4c6eb8b0883b";
    internal const string BiosHash="3b377ce5f7bb8d880260851867a5452b59149aeb8bb189c5df41e3bace7b8e09";
    internal const string Missing="Online play requires the verified v0.3.3 QR image. Select it in ISO SETTINGS or place KOFXI-JP-v0.3.3-qr.iso beside the original ISO.";
    internal const string Pending="Settings are available. Complete local setup to use the original menu. QR is optional.";
    internal const string Later="Set up the original menu and BIOS now? Choose No to install settings only. QR is optional.";
    internal const string Ready="Local files verified. Restart the launcher.";
    internal static string Source(string root){return Path.Combine(root,"source.txt");}
    internal static string Paths(string root){return Path.Combine(root,F.Folder,"paths.json");}
    internal static string Marker(string root){return Path.Combine(root,"setup.pending");}
    internal static bool Deferred(string root){
        return !File.Exists(Paths(root)) && File.Exists(Marker(root)) && Local(Marker(root)) &&
            new FileInfo(Marker(root)).Length==10 && File.ReadAllText(Marker(root))=="KXI-LOCAL1";
    }
    internal static bool Local(string file){
        try{
            if(String.IsNullOrWhiteSpace(file)||file.Length<3||file[1]!=':'||file[2]!='\\'||file.IndexOf(':',2)>=0||
               Path.GetFullPath(file)!=file || new DriveInfo(file.Substring(0,3)).DriveType==DriveType.Network)return false;
            for(string part=file;part!=null;part=Path.GetDirectoryName(part))
                if((File.GetAttributes(part)&FileAttributes.ReparsePoint)!=0)return false;
            return File.Exists(file);
        }catch(Exception){return false;}
    }
    internal const long Size=2540208128L;
    internal static bool Valid(string path,QrImageCache cache=null){
        if(cache!=null)return cache.Valid(path);
        try{
            if(!Local(path)||new FileInfo(path).Length!=Size)return false;
            F.Check(path,Hash);return true;
        }catch(Exception){return false;}
    }
    // A user-selected image is never silently substituted with a different file.
    internal static string Resolve(string root,string manual,QrImageCache cache=null){
        if(!String.IsNullOrWhiteSpace(manual))return Valid(manual,cache)?manual:null;
        var file=Paths(root);
        if(!Local(file)||new FileInfo(file).Length>65536)return null;
        var map=new JavaScriptSerializer{MaxJsonLength=65536,RecursionLimit=4}.Deserialize<Dictionary<string,string>>(File.ReadAllText(file));
        string configured;
        if(!map.TryGetValue("iso",out configured))return null;
        if(!String.IsNullOrEmpty(configured)&&Local(configured))return Valid(configured,cache)?configured:null;
        string source=Source(root);
        var menu=Local(source)&&new FileInfo(source).Length<4096?File.ReadAllText(source).Trim():null;
        return Nearby(menu,root,cache);
    }
    internal static string Nearby(string menu,string root,QrImageCache cache=null){
        var dirs=new List<string>();
        if(Local(menu))dirs.Add(Path.GetDirectoryName(menu));
        dirs.Add(root);var parent=Directory.GetParent(root.TrimEnd('\\'));
        if(parent!=null)dirs.Add(parent.FullName);
        foreach(var dir in dirs.Distinct(StringComparer.OrdinalIgnoreCase)){
            string path=Path.Combine(dir,Name);
            if(Valid(path,cache))return path;
        }
        return null;
    }
    static string SelectFile(IWin32Window owner,string title,string filter){
        using(var box=new OpenFileDialog{Title=Messages.Current(title),Filter=filter,CheckFileExists=true,RestoreDirectory=true}){
            if(box.ShowDialog(owner)!=DialogResult.OK)throw new OperationCanceledException();
            if(!Local(box.FileName))throw new InvalidDataException();
            return box.FileName;
        }
    }
    static void AddText(string file,string text){
        var staged=file+"."+Guid.NewGuid().ToString("N")+".new";
        using(var f=new FileStream(staged,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var w=new StreamWriter(f,new System.Text.UTF8Encoding(false)))w.Write(text);
        File.Move(staged,file);
    }
    internal static void Attach(string root,string menu,string bios,string display){
        if(!Deferred(root)||!Local(menu)||!Local(bios)||display==null||(display!=""&&(!Local(display)||!GameFiles.IsEmulator(display))))throw new InvalidDataException();
        F.Verify(root);
        F.Check(menu,MenuHash);F.Check(bios,BiosHash);
        if(display!="")using(var r=new BinaryReader(File.OpenRead(display))){
            if(r.BaseStream.Length>268435456 || r.ReadUInt16()!=0x5a4d)throw new InvalidDataException();
            r.BaseStream.Position=60;r.BaseStream.Position=r.ReadUInt32();
            if(r.ReadUInt32()!=0x4550||r.ReadUInt16()!=0x8664||System.Diagnostics.FileVersionInfo.GetVersionInfo(display).ProductName!="PCSX2")throw new InvalidDataException();
        }
        string iso=Nearby(menu,root)??"";
        if(File.Exists(Source(root))){
            if(!Local(Source(root))||new FileInfo(Source(root)).Length>4096||File.ReadAllText(Source(root))!=menu)throw new InvalidDataException();
        }else AddText(Source(root),menu);
        AddText(Paths(root),new JavaScriptSerializer().Serialize(new{iso=iso,bios=bios,displaySource=display}));
    }
    internal static void Configure(Form owner){
        try{
            var dirs=new[]{F.Root,Path.GetDirectoryName(F.Root.TrimEnd((char)92))};
            var menu=HostChecks.Discover(dirs,false)??SelectFile(owner,"Japanese original menu ISO","ISO|*.iso");
            var bios=HostChecks.Discover(new[]{Path.GetDirectoryName(menu),F.Root,dirs[1],Path.Combine(F.Root,"bios")},true)??SelectFile(owner,"PS2 BIOS","BIOS|*.bin;*.rom|All|*.*");
            const string exe="";
            owner.UseWaitCursor=true;Attach(F.Root,menu,bios,exe);
            MessageBox.Show(owner,Messages.Current(Ready));owner.Close();
        }catch(OperationCanceledException){}catch(Exception){MessageBox.Show(owner,F.Hint("assets"));}
        finally{if(!owner.IsDisposed)owner.UseWaitCursor=false;}
    }
 }
}
