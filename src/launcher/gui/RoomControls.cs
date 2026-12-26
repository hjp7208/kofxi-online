#if AUTO_CARD
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KofXiOnline
{
    internal sealed partial class Launcher
    {
        sealed class RoomControls : IDisposable
        {
            readonly Launcher form;
            readonly OnlineRequest request;
            readonly Timer timer=new Timer { Interval=500 };
            readonly ComboBox device=new ComboBox { Name="RoomDevice",DropDownStyle=ComboBoxStyle.DropDownList };
            readonly Button keys;
            readonly Label error;
            Launcher editor;
            ControllerInfo missing;
            bool disposed;
            internal bool Confirmed { get; private set; }

            internal RoomControls(Launcher owner,OnlineRequest session)
            {
                form=owner;
                request=session;
                device.AccessibleName=form.T("Input device","入力デバイス","입력 장치");
                form.TextLabel(device.AccessibleName,Muted);
                device.Width=22*form.Font.Height;
                form.StyleChoice(device);
                form.content.Controls.Add(device);
                keys=form.ActionButton(form.T("KEY SETTINGS","キー設定","키 설정"),Edit,false);
                error=form.TextLabel("",Accent);
                RefreshDevices(true);
                timer.Tick+=delegate {
                    if(editor==null && !device.DroppedDown)RefreshDevices(false);
                };
                timer.Start();
            }

            void RefreshDevices(bool initial)
            {
                var prefs=form.preferences;
                var pads=form.RoomPads();
                var previous=device.SelectedItem as ControllerInfo;
                if(initial)missing=null;
                if(!initial && device.SelectedIndex<0)previous=missing;
                if(initial && prefs.ControllerSelected && !string.IsNullOrEmpty(prefs.PadId))
                    missing=new ControllerInfo(prefs.PadSlot,prefs.PadId,"");
                if(!initial && pads.Select(p=>Tuple.Create(p.Slot,p.Id,p.DisplayName)).SequenceEqual(
                    device.Items.OfType<ControllerInfo>().Select(p=>Tuple.Create(p.Slot,p.Id,p.DisplayName))))return;
                bool keyboard=initial ? !prefs.ControllerSelected : device.SelectedIndex==0;
                int chosen=initial ? ControllerInfo.Choose(pads,prefs.PadId,prefs.PadSlot) :
                    pads.FindIndex(p=>previous!=null && p.Slot==previous.Slot && p.Id==previous.Id);
                if(!initial)missing=keyboard?null:previous;
            device.BeginUpdate();
                try {
                    device.Items.Clear();
                    device.Items.Add(form.T("Keyboard","キーボード","키보드"));
                    device.Items.AddRange(pads.ToArray());
                    device.SelectedIndex=keyboard ? 0 : chosen<0 ? -1 : chosen+1;
                } finally { device.EndUpdate(); }
                error.Text=device.SelectedIndex<0 ? form.T("Select an input device.","入力デバイスを選択してください。","입력 장치를 선택하세요.") : "";
            }

            void SelectDevice()
            {
                var pad=device.SelectedItem as ControllerInfo;
                var prefs=form.preferences;
                prefs.ControllerSelected=pad!=null;
                if(pad!=null)PadBook.Activate(prefs,pad);
            }

            void Edit()
            {
                if(disposed || Confirmed || editor!=null)return;
                if(device.SelectedIndex>=0)SelectDevice();
                using(var child=new Launcher(form.preferences,true)){
                    editor=child;
                    child.StartPosition=FormStartPosition.CenterParent;
                    child.OpenInputs(true);
                    child.FitDialog();
                    try { child.ShowDialog(form); }
                    finally { editor=null; }
                }
                if(!disposed)RefreshDevices(true);
            }

            internal void Prompt(Button accept,Label details)
            {
                details.Text=form.T("Confirm settings","設定の確認","설정 확인");
                // The modal loop still blocks menu input. Detach its owner before raising
                // this window so Windows does not raise the whole launcher group.
                form.Owner=null;
                if(form.WindowState==FormWindowState.Minimized)form.WindowState=FormWindowState.Normal;
                form.FitDialog();
                form.CenterToScreen();
                // Raise once, even if PCSX2 currently owns the foreground.
                form.TopMost=true;
                try { form.BringToFront(); form.Activate(); }
                finally { form.TopMost=false; }
                accept.Focus();
            }

            internal void Toggle(Button button,Label details)
            {
                if(disposed || editor!=null)return;
                if(Confirmed)
                {
                    // If the two peers have already claimed this vote, launch is underway.
                    try { File.Move(request.ApprovalFile+".ready",request.ApprovalFile); }
                    catch(FileNotFoundException) { return; }
                    Confirmed=false;
                    device.Enabled=keys.Enabled=true;
                    RefreshDevices(false);
                    timer.Start();
                    button.Text=form.T("Accept settings","同意する","설정 동의");
                    details.Text=form.T("Confirm settings","設定の確認","설정 확인");
                }
                else if(Confirm())
                {
                    button.Text=form.T("Cancel ready","準備を解除","준비 취소");
                    details.Text=form.T("Ready · Waiting for opponent…","準備完了 · 相手の確認待ち…","준비 완료 · 상대방 확인 대기 중…");
                }
            }

            bool Confirm()
            {
                if(disposed || Confirmed || editor!=null)return false;
                RefreshDevices(false);
                if(device.SelectedIndex<0){device.Focus();return false;}
                SelectDevice();
                if(!form.PersonalInput(request,error))return false;
                var json=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new {
                    map=request.LocalMap,slot=request.PadSlot??-1,id=request.PadId??"",zone=request.Deadzone
                });
                File.WriteAllText(request.ApprovalFile,json);
                File.Move(request.ApprovalFile,request.ApprovalFile+".ready");
                Confirmed=true;
                timer.Stop();
                error.Text="";
                device.Enabled=keys.Enabled=false;
                return true;
            }

            [DllImport("user32.dll")]
            static extern bool SetForegroundWindow(IntPtr handle);
            internal void FocusGame()
            {
                var root=Path.GetFullPath(Path.Combine(request.InstallDirectory,"runs"))+Path.DirectorySeparatorChar;
                var side=request.Role==OnlineRole.Host ? "A-" : "B-";
                foreach(var game in Process.GetProcessesByName("pcsx2-qt"))
                using(game){
                    try {
                        if(game.MainWindowHandle!=IntPtr.Zero && game.MainModule.FileName.StartsWith(root+side,StringComparison.OrdinalIgnoreCase))
                            SetForegroundWindow(game.MainWindowHandle);
                    } catch(InvalidOperationException){} catch(System.ComponentModel.Win32Exception){}
                }
            }

            public void Dispose()
            {
                disposed=true;
                timer.Dispose();
                if(editor!=null)editor.Close();
                device.Enabled=keys.Enabled=false;
            }
        }
    }
}
#endif
