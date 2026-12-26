namespace KofXiOnline {
 using System;
 using System.Linq;
 using System.IO;
 using System.IO.Compression;
 using System.Windows.Forms;
 using System.Diagnostics;
 internal static class Support {
    internal static string Code(string value){
        switch(value){
            case "session":case "report":case "cleanup":case "request":case "udp-samples":
            case "rules":case "local-options":case "disconnect":case "input-timeout":
            case "iso-timeout":case "iso-match-failed":case "iso-auth":case "iso-mismatch":
            case "timeout":case "port":case "vs-mode-invalid":case "vs-room-invalid":
            case "vs-mode-unsupported":case "vs-guest-override":case "process":case "stdin":
            case "startup":case "protocol":case "network":case "cancelled":return value;
            default:return String.IsNullOrEmpty(value)?"none":"other";
        }
    }
    internal static string Summary(OnlineResult r){
        return "KOF XI Online v0.6.0-beta.1 · QR v0.3.3\r\nBuild "+typeof(Support).Module.ModuleVersionId+
          "\r\nResult "+r.Outcome+"\r\nFirst "+Code(r.FirstIssue)+"\r\nFinal "+Code(r.FailureKind)+
          "\r\nGame "+r.FailureGame+"  Frame "+r.FailureFrame+"  Last "+r.LastFrame+"  Exit "+r.ExitCode;
    }
    internal static string Folder(string root,string name){
        string path=Path.Combine(root,name);
        Directory.CreateDirectory(path);
        for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)
            if((d.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        return path;
    }
    internal static string Export(string root,OnlineResult r){
        string file=Path.Combine(Folder(root,"Diagnostics"),"KXI-"+Guid.NewGuid().ToString("N")+".zip");
        using(var s=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var z=new ZipArchive(s,ZipArchiveMode.Create))
        using(var w=new StreamWriter(z.CreateEntry("summary.txt").Open()))w.Write(Summary(r));
        return file;
    }
    internal static string Backup(string root){
        string from=Path.Combine(root,"settings.xml");
        if((File.GetAttributes(from)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        Portable.Read(from,false);
        string path=Path.Combine(Folder(root,"Backups"),"settings-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+".xml");
        File.Copy(from,path,false); Portable.Read(path,false);
        return path;
    }
    internal static void Restore(string root,string path){
        string dir=Folder(root,"Backups");
        if(!String.Equals(Path.GetDirectoryName(Path.GetFullPath(path)),dir,StringComparison.OrdinalIgnoreCase) ||
            !System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(path),@"^settings-\d{8}-\d{6}-[0-9a-f]{8}\.xml$")||
            (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        var old=Portable.Read(path,false);
        var now=Portable.Read(Path.Combine(root,"settings.xml"),false);
        old.Iso=now.Iso;old.NetplayIso=now.NetplayIso;old.Emulator=now.Emulator;old.QrFolder=now.QrFolder;
        Backup(root); Portable.Save(old,root);
    }
 }
 internal sealed partial class Launcher {
    void DiagnosticPage(OnlineResult result){
        Page("TOOLS",T("Error details","エラー詳細","오류 상세"),Home);
        string text=Support.Summary(result);
        TextLabel(SafeText(FailureSummary(result)),TextColor);
        foreach(string line in text.Split(new[]{"\r\n"},StringSplitOptions.None))TextLabel(line,TextColor);
        var status=TextLabel(T("Summary only. No raw logs.","要約のみ。ログなし。","요약만 포함합니다. 원본 로그는 제외됩니다."),Muted);
        Action<Action> safe=fn=>{try{fn();}catch(Exception){status.Text=T("Operation failed","操作に失敗しました","작업 실패");}};
        ActionButton(T("Copy details","詳細をコピー","상세 복사"),delegate{safe(()=>{Clipboard.SetText(text);status.Text=T("Copied","コピーしました","복사 완료");});},false);
        ActionButton(T("Save ZIP","ZIP 保存","ZIP 저장"),delegate{safe(()=>{Support.Export(PackageFiles.Root,result);status.Text=T("Saved in Diagnostics","Diagnostics に保存","Diagnostics에 저장됨");});},false);
        ActionButton(T("Open folder","フォルダーを開く","폴더 열기"),delegate{safe(()=>Process.Start(new ProcessStartInfo(Support.Folder(PackageFiles.Root,"Diagnostics")){UseShellExecute=true}));},false);
        ArrangeActions(false);
    }
    void BackupTools(){
        ActionButton(T("Back up settings","設定を保存","설정 백업"),delegate{
            if(active!=null)return;
            try{Support.Backup(PackageFiles.Root);MessageBox.Show(this,T("Saved in Backups","Backups に保存","Backups에 저장됨"));}
            catch(Exception){MessageBox.Show(this,T("Backup failed","保存失敗","백업 실패"));}
        },false);
        ActionButton(T("Restore settings","設定を復元","설정 복원"),delegate{
            if(active!=null)return;
            try{
                using(var d=new OpenFileDialog{InitialDirectory=Support.Folder(PackageFiles.Root,"Backups"),Filter="Settings|settings-*.xml",RestoreDirectory=true}){
                    if(d.ShowDialog(this)!=DialogResult.OK || MessageBox.Show(this,T("Restore and restart manually? Current settings will be backed up.","現在の設定を保存して復元しますか？再起動が必要です。","현재 설정을 백업하고 복원할까요? 이후 재시작해 주세요."),Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                    Support.Restore(PackageFiles.Root,d.FileName);
                    var restored=Portable.Load();
                    foreach(System.Configuration.SettingsProperty prop in restored.Properties)preferences[prop.Name]=restored[prop.Name];
                    hostPort=preferences.LastPort;selectedOnlineMode=(VsMode)preferences.LastMode;
                    ticket=lastEndpoint=memoryCode=null;
                    MessageBox.Show(this,T("Restart the launcher","再起動してください","런처를 다시 실행하세요."));
                }
            }catch(Exception){MessageBox.Show(this,T("Check the backup in Backups","Backups 内の設定を確認してください","Backups 안의 설정 백업을 확인하세요."));}
        },false);
    }
 }
}
