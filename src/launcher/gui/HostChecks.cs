// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
namespace KofXiOnline {
 internal static class HostChecks {
    internal const string Notice="Missing Windows components. Check Visual C++ x64, .NET Framework 4.8 and Windows PowerShell before playing.";
    internal static bool X64(string name){
        try{
            using(var reader=new BinaryReader(File.OpenRead(name))){
                if(reader.ReadUInt16()!=0x5a4d)return false;
                reader.BaseStream.Position=60;
                reader.BaseStream.Position=reader.ReadUInt32();
                return reader.ReadUInt32()==0x4550 && reader.ReadUInt16()==0x8664;
            }
        }catch{return false;}
    }
    internal static string Warning(string installedRoot){
        var missing=new List<string>();
        var system=Environment.SystemDirectory;
        foreach(string name in new[]{"msvcp140.dll","msvcp140_1.dll","msvcp140_2.dll","vcruntime140.dll","vcruntime140_1.dll","d3d11.dll",@"WindowsPowerShell\v1.0\powershell.exe"})
            if(!X64(Path.Combine(name.StartsWith("msvcp") || name.StartsWith("vcruntime") ? Path.Combine(installedRoot,PackageFiles.Folder,"runtime") : system,name)))missing.Add(name);
        try{
            if(Convert.ToInt32(Microsoft.Win32.Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release",0))<528040)missing.Add(".NET 4.8");
        }catch{missing.Add(".NET 4.8");}
        return missing.Count==0?"":"\n\n"+Messages.Current(Notice)+"\n"+String.Join(", ",missing);
    }
    internal static string Discover(IEnumerable<string> dirs,bool bios){
        string pin=bios?LocalEdition.BiosHash:LocalEdition.MenuHash;
        int budget=bios?32:3;
        foreach(string dir in dirs.Where(x=>!String.IsNullOrEmpty(x)).Distinct(StringComparer.OrdinalIgnoreCase)){
            try{
                if(dir.Length<=3 || dir[1]!=':'||dir[2]!='\\'||new DriveInfo(dir.Substring(0,3)).DriveType==DriveType.Network)continue;
                bool skip=false;
                for(var part=dir;part!=null;part=Path.GetDirectoryName(part))
                    if((File.GetAttributes(part)&FileAttributes.ReparsePoint)!=0){skip=true;break;}
                if(skip)continue;
                foreach(var f in Directory.EnumerateFiles(dir).Take(128)){
                    var ext=Path.GetExtension(f).ToLowerInvariant();
                    if((bios?ext!=".bin"&&ext!=".rom":ext!=".iso")||!LocalEdition.Local(f))continue;
                    if(String.Equals(Path.GetFileName(f),LocalEdition.Name,StringComparison.OrdinalIgnoreCase))continue;
                    long n=new FileInfo(f).Length;
                    if(bios?n<=0||n>16777216:n!=2540208128L)continue;
                    if(--budget<0)return null;
                    try{PackageFiles.Check(f,pin);return f;}catch(IOException){}catch(InvalidDataException){}catch(UnauthorizedAccessException){}
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
        }
        return null;
    }
 }
}
