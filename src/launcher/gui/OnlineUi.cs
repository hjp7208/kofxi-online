#define ISO_DIAGNOSTICS
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KofXiOnline
{
    internal sealed partial class Launcher
    {
        // Each attempt owns one session. Tests supply a loopback-only adapter.
        internal Func<IOnlineSession> SessionFactory { get; set; }
        internal Func<OnlineRequest,string,CancellationToken,Task<string>> CheckEnvironment=QrEnvironment.Check;
        CancellationTokenSource active;
        bool closeAfterCancel;
        internal bool ReturnFromMatch { get; private set; }

        internal void FinishMatch()
        {
            if(!Modal) { Home(); return; }
            ReturnFromMatch=true;
            DialogResult=DialogResult.OK;
        }

        internal string DiscoveredImage;
        OnlineRequest Request(OnlineRole role)
        {
            return new OnlineRequest {
#if HUD_POSITION
                HudPosition=preferences.HudPosition,
#endif
#if PERSONAL_OPTIONS
                LocalOptions=PersonalOptions.Encode(GameOptionValues("SoundOptions"),GameOptionValues("GraphicOptions")),
#endif
                Role=role, NodePath=QrEnvironment.FindNode(), InstallDirectory=QrEnvironment.FindInstall(preferences.QrFolder),
                NetplayIso=String.IsNullOrWhiteSpace(preferences.NetplayIso)?DiscoveredImage:preferences.NetplayIso, Input=OnlineInput.Keyboard
            };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if(active!=null)
            {
                e.Cancel=true;
                closeAfterCancel=true;
                active.Cancel();
                return;
            }
            base.OnFormClosing(e);
        }

        void AddCheckButton(TextBox folder,TextBox iso)
        {
            var check=ActionButton(T("Check netplay files","ネット対戦ファイル確認","대전 파일 검사"),null,false);
            var details=TextLabel("",Muted);
            details.UseMnemonic=false;
            folder.TextChanged+=delegate { details.Text=""; };
            iso.TextChanged+=delegate { details.Text=""; };
            check.Click+=delegate {
                var request=Request(OnlineRole.Host);
                request.InstallDirectory=QrEnvironment.FindInstall(folder.Text.Trim().Trim('"'));
                request.NetplayIso=iso.Text.Trim().Trim('"');
                RunOnline(request,true,details);
            };
        }

#if PERSONAL_INPUT
        internal Func<System.Collections.Generic.List<ControllerInfo>> RoomPads=()=>InputPreview.Controllers("Controller");

        bool PersonalInput(OnlineRequest request,Label error)
        {
            bool pad=preferences.ControllerSelected;
            var map=new InputMap(pad ? preferences.ControllerMap : preferences.KeyboardMap,pad);
            if(map.HasCommand || map.Codes.Take(8).Any(k=>k==0))
            {
                error.Text=map.HasCommand ? T("Clear COMMAND in KEY SETTINGS for online play.","オンラインでは COMMAND を解除してください。","온라인에서는 키 설정의 COMMAND 배정을 해제하세요.") :
                    T("Bind directions and LP, LK, SP, SK in KEY SETTINGS.","方向と LP, LK, SP, SK を設定してください。","키 설정에서 방향과 LP, LK, SP, SK를 모두 지정하세요.");
                return false;
            }
            request.Input=OnlineInput.Keyboard;
            request.PadId=null;
            request.PadSlot=null;
            if(pad)
            {
                var pads=RoomPads();
                int index=ControllerInfo.Choose(pads,preferences.PadId,preferences.PadSlot);
#if AUTO_CARD
                if(index>=0 && (pads[index].Id!=preferences.PadId || pads[index].Slot!=preferences.PadSlot))index=-1;
#endif
                if(index<0) { error.Text=T("Select a controller in KEY SETTINGS.","パッドを選択してください。","키 설정에서 패드를 선택하세요."); return false; }
                request.Input=OnlineInput.WinMM;
                request.PadSlot=pads[index].Slot;
                request.PadId=pads[index].Id;
            }
            request.LocalMap=map.Serialize();
            request.Deadzone=preferences.StickDeadzone;
            return true;
        }
#endif

#if BATTLE_RULES
        void ShowBattleRules(int[] rules,int? loadType=null)
        {
            var values=BattleRules.Decode(rules);
            var table=new TableLayoutPanel {Name="RoomRules",AutoSize=true,ColumnCount=2};
            int row=0;
            Action<string,string> addRow=(name,value)=>
            {
                table.Controls.Add(new Label {AutoSize=true,Text=name,Margin=new Padding(0,1,22,2)},0,row);
                table.Controls.Add(new Label {AutoSize=true,Text=value,AccessibleName=name,Margin=new Padding(0,1,0,2)},1,row);
                row++;
            };
            for(int i=0;i<values.Length;i++){
                if(i==1)continue; // CPU Level remains in the native option block.
                addRow(gameOptionRows["BattleOptions"][i].Split(';')[0],values[i]);
            }
            if(loadType.HasValue)addRow("Load Type",T("Normal (online)","Normal（オンライン固定）","Normal (온라인 고정)"));
            content.Controls.Add(table);
        }
#endif
#if VS_MODES
        // The offline Japanese room has its own preference. Do not reuse it here.
        VsMode selectedOnlineMode=VsMode.Arcade;
        static string ModeTitle(VsMode mode)
        {
            switch(mode){
                case VsMode.Arcade: return "Arcade VS";
                case VsMode.Team: return "Team VS";
                case VsMode.Single: return "Single VS";
                default: throw new ArgumentOutOfRangeException("mode");
            }
        }
#endif
        internal void Host(){HostForm(false);}
        void HostForm(bool again)
        {
            Page("CREATE ROOM",T("CREATE ROOM","部屋を作成","방 생성"),Online);
            TextLabel(QrEnvironment.Edition,TextColor);
#if VS_MODES
#if VS_ARCADE_ONLY
            var onlineModes=new[]{VsMode.Arcade};
#else
            var onlineModes=new[]{VsMode.Arcade,VsMode.Team,VsMode.Single};
#endif
            var modeName=T("Match mode","対戦モード","대전 모드");
            TextLabel(modeName,Muted);
            var onlineMode=new ComboBox {Name="OnlineVsMode",AccessibleName=modeName,
                DropDownStyle=ComboBoxStyle.DropDownList,Width=160};
            onlineMode.Items.AddRange(onlineModes.Select(ModeTitle).ToArray());
            onlineMode.SelectedIndex=Array.IndexOf(onlineModes,selectedOnlineMode);
            onlineMode.Enabled=onlineModes.Length>1;
            StyleChoice(onlineMode);
            if(plainDialog)
            {
                onlineMode.Font=Font;
                onlineMode.MinimumSize=new System.Drawing.Size(Math.Max(160,Font.Height*9),onlineMode.PreferredHeight);
                onlineMode.Margin=new Padding(3,3,3,Math.Max(5,Font.Height/3));
            }
            content.Controls.Add(onlineMode);
#endif
#if AUTO_CARD
            TextLabel("1P",Muted);
#else
#if VS_MODES
            TextLabel("1P · "+
#else
            TextLabel("Arcade VS · 1P · "+
#endif
#if PERSONAL_INPUT
                (preferences.ControllerSelected ? T("Controller","コントローラー","패드") : T("Keyboard","キーボード","키보드")),
#else
                T("Keyboard","キーボード","키보드"),
#endif
                Muted);
#endif
            TextLabel(T("TCP / UDP port","TCP / UDP ポート","TCP / UDP 포트"),Muted);
            var port=new NumericUpDown { Minimum=1,Maximum=65535,Value=hostPort,Width=120 };
            content.Controls.Add(port);
            var hostError=TextLabel("",Accent);
            if(again)port.Enabled=false;
            if(!again&&ticket!=null&&lastEndpoint==null&&lastPort==hostPort)ActionButton(T("New session with last guest","前のゲストと新規対戦","직전 게스트와 새 세션"),delegate{HostForm(true);},false);
#if BATTLE_RULES
            var hostRules=BattleRules.Encode(GameOptionValues("BattleOptions"));
#if PERSONAL_OPTIONS
            const int hostLoad=0;
            ShowBattleRules(hostRules,hostLoad);
#else
            ShowBattleRules(hostRules);
#endif
#endif
            AcceptButton=ActionButton(T("Create Room","部屋を作成","방 생성"),delegate {
                hostPort=(int)port.Value;
                var request=Request(OnlineRole.Host);
#if VS_MODES
                if(onlineMode.SelectedIndex<0){onlineMode.Focus();return;}
                selectedOnlineMode=onlineModes[onlineMode.SelectedIndex];
                request.VsMode=selectedOnlineMode;
#endif
#if PERSONAL_OPTIONS
                request.LocalOptions[10]=hostLoad;
#endif
#if BATTLE_RULES
                request.Rules=(int[])hostRules.Clone();
#endif
#if PERSONAL_INPUT
#if !AUTO_CARD
                if(!PersonalInput(request,hostError))return;
#endif
#else
                if(preferences.ControllerSelected)
                {
                    hostError.Text=T("Select Keyboard in KEY SETTINGS to host.","ホストはキーボードを選択してください。","호스트는 키 설정에서 키보드를 선택하세요.");
                    return;
                }
#endif
                request.Port=hostPort;
                if(again){if(ticket==null||lastEndpoint!=null||lastPort!=hostPort)return;request.NextKey=ticket;request.PrivateAgain=true;}
                preferences.LastPort=hostPort;preferences.LastMode=(int)selectedOnlineMode;
                hostError.Text=SavePreferences();if(hostError.Text.Length!=0)return;
                RunOnline(request,false,null);
            },true);
#if TIMING_AUTO || VS_LOCAL || LOCAL_TEST_UI
            if(plainDialog)
            {
                TextLabel(T("Local test only · Japanese menu ISO","ローカル専用 · 日本版 ISO","로컬 시험 전용 · 메뉴용 일본판 ISO"),Muted);
                var mode=new ComboBox { Name="LocalVsMode",DropDownStyle=ComboBoxStyle.DropDownList, Width=160 };
                mode.Items.AddRange(JapaneseRoom.Modes);
                mode.SelectedIndex=Math.Max(0,Math.Min(2,preferences.RoomMode));
                content.Controls.Add(mode);
                var error=TextLabel("",Accent);
                ActionButton(T("Local test","ローカルテスト","로컬 시험"),delegate {
                    preferences.RoomMode=mode.SelectedIndex;
                    error.Text=SavePreferences();
                    if(error.Text.Length==0) LocalRoom();
                },false);
            }
#endif
        }

        void JoinRoom()
        {
            Page("JOIN LOBBY",T("JOIN LOBBY","部屋に参加","방 참가"),Online);
#if VS_MODES
            TextLabel(QrEnvironment.Edition+" · 2P",TextColor);
            TextLabel(T("Review the host's mode before accepting.","同意する前に対戦モードを確認してください。","동의하기 전에 호스트가 정한 대전 모드를 확인하세요."),Muted);
#else
            TextLabel(QrEnvironment.Edition+" · Arcade VS · 2P",TextColor);
#endif
            var code=Field(T("Invitation code","招待コード","초대코드"),"",false);
            code.UseSystemPasswordChar=true;
#if !AUTO_CARD
            TextLabel(preferences.ControllerSelected ? T("Controller","コントローラー","패드") : T("Keyboard","キーボード","키보드"),Muted);
#endif
            var error=TextLabel("",Accent);
            InviteTools(code,error);
            AcceptButton=ActionButton(T("Join","参加","참가"),delegate {
                var request=Request(OnlineRole.Join);
                string endpoint,room;
                if(!Invitation.TryDecode(code.Text.Trim(),out endpoint,out room))
                {
                    error.Text=T("Invalid invitation code. Copy it again.","招待コードを再度コピーしてください。","초대코드가 올바르지 않습니다. 다시 복사하세요.");
                    code.Focus(); code.SelectAll(); return;
                }
                request.Endpoint=endpoint;
                Remember(code.Text);request.RoomCode=room;
#if PERSONAL_INPUT
#if !AUTO_CARD
                if(!PersonalInput(request,error))return;
#endif
#else
                if(preferences.ControllerSelected)
                {
                    var devices=InputPreview.Controllers("Controller");
                    int index=ControllerInfo.Choose(devices,preferences.PadId,preferences.PadSlot);
                    if(index<0) { error.Text=T("Select a controller in KEY SETTINGS.","キー設定でパッドを選択してください。","키 설정에서 패드를 선택하세요."); return; }
                    request.Input=OnlineInput.WinMM;
                    request.PadSlot=devices[index].Slot;
                }
#endif
                code.Clear();
                RunOnline(request,false,null);
            },true);
            ArrangeActions(true);
        }

        static string SafeText(string text)
        {
            return Regex.Replace(text??"","(?i)KOFXI-[a-z0-9_-]{35}|[a-f0-9]{8}-(?:[a-f0-9]{4}-){3}[a-f0-9]{12}","[hidden]");
        }

        string FailureSummary(OnlineResult result)
        {
            string explanation;
            switch(result.FailureKind)
            {
#if ISO_MATCH
#if ISO_DIAGNOSTICS
                case "iso-timeout": explanation=T("Join attempt timed out. Retry with the current invitation.","参加がタイムアウトしました。現在の招待コードで再試行してください。","참가 시도 시간이 만료됐습니다. 현재 방의 초대코드로 다시 참가하세요."); break;
                case "iso-auth": explanation=T("Room authentication failed. Check the current invitation.","部屋の認証失敗。現在の招待コードを確認してください。","방 인증에 실패했습니다. 현재 방의 초대코드를 확인하세요."); break;
                case "iso-connection": explanation=T("ISO check connection failed. Check host and port.","照合接続失敗。ホストとポートを確認してください。","ISO 비교 연결 실패. 호스트 수신 대기와 포트를 확인하세요."); break;
                case "iso-protocol": explanation=T("Incomplete or invalid ISO exchange. Check both versions.","照合通信エラー。両方のバージョンを確認してください。","ISO 비교 통신이 불완전하거나 잘못됐습니다. 양쪽 버전을 확인하세요."); break;
#endif
                case "iso-mismatch": explanation=T("ISO contents differ. Select the same edition on both PCs.","ISO が一致しません。同じ版を選択してください。","ISO 내용이 다릅니다. 양쪽에서 같은 판본을 선택하세요."); break;
                case "iso-entry-unsupported": explanation=T("ISOs match, but this edition is incompatible with the QR core. Select v0.3.3 QR in ISO SETTINGS on both PCs.","ISO は一致しましたが、QR コアには非対応です。両方の ISO 設定で v0.3.3 QR を選択してください。","양쪽 ISO는 같지만 이 판본은 QR 코어와 호환되지 않습니다. 양쪽 ISO 설정에서 대전용 v0.3.3 QR을 선택하세요."); break;
                case "iso-match-failed": explanation=T("ISO check failed. Check the versions and retry with the current invitation if the host is still waiting.","ISO 照合失敗。バージョンを確認し、待機中の部屋の招待コードで再試行してください。","ISO 비교 실패. 양쪽 버전을 확인하고 호스트가 대기 중이면 현재 초대코드로 다시 참가하세요."); break;
#endif
#if VS_MODES
                case "vs-mode-invalid":
                case "vs-room-invalid": explanation=T("Invalid room settings. Create a new room.","部屋の設定を確認して作り直してください。","방 설정을 확인하고 새 방을 만드세요."); break;
                case "vs-guest-override": explanation=T("Only the host can set the match mode.","対戦モードはホストが指定します。","대전 모드는 호스트만 지정할 수 있습니다."); break;
                case "vs-mode-unsupported": explanation=T("This build cannot start the selected mode. Try Arcade VS.","このモードは未対応です。Arcade VS を選んでください。","이 버전에서는 선택한 모드를 시작할 수 없습니다. Arcade VS를 선택하세요."); break;
                case "vs-mode-mismatch": explanation=T("Mode verification failed. Check both online packages.","対戦モードが一致しません。両方のバージョンを確認してください。","대전 모드가 일치하지 않습니다. 양쪽 온라인 패키지를 확인하세요."); break;
#endif
                case "desync": explanation=T("Confirmed game states differ. Keep both reports.","確定状態が一致しません。両者の記録を保存してください。","확정 전투 상태가 다릅니다. 양쪽 경기 기록을 보관하세요."); break;
                case "rematch-rng": explanation=T("Rematch random states differ.","再戦時の乱数が一致しません。","재대전 시작 난수 상태가 다릅니다."); break;
                case "udp-samples": explanation=T("Both PCs need 24 of 32 UDP replies. Check UDP and retry.","両側でUDP応答が32回中24回必要です。UDP通信を確認してください。","양쪽 모두 UDP 32회 중 24회 이상 응답이 필요합니다. UDP 연결을 확인하고 다시 시도하세요."); break;
                case "input-timeout": explanation=T("Input timed out. Check UDP access on both PCs before retrying.","入力待ちが時間切れです。両側のUDP通信を確認して再試行してください。","입력 대기가 만료됐습니다. 양쪽 UDP 통신을 확인하고 다시 시도하세요."); break;
                case "sync-timeout": explanation=T("State check timed out. Check both PCs for stalls and connectivity.","状態確認が時間切れです。両側の動作停止と通信を確認してください。","상태 대조가 지연됐습니다. 양쪽 PC의 멈춤과 연결 상태를 확인하세요."); break;
                case "timeout": explanation=T("Peer response timed out.","応答がタイムアウトしました。","상대 응답 대기 시간이 지났습니다."); break;
                case "local-options": explanation=T("Check SOUND SETTING and GRAPHIC SETTING.","サウンドとグラフィックの設定を確認してください。","사운드와 그래픽 설정을 확인하세요."); break;
                case "peer-build": explanation=T("Use the same online package, game ISO and shared profile, then create a new room.",
                    "オンラインパッケージ、対戦 ISO、共通プロファイルを揃えて新しい部屋で再接続してください。",
                    "양쪽의 온라인 패키지, 대전 ISO와 공통 프로필을 일치시킨 뒤 새 방에서 다시 연결하세요."); break;
                case "rules": explanation=T("Battle settings could not be verified. Check both builds.","対戦設定が一致しません。両方のバージョンを確認してください。","전투 설정 대조 실패. 양쪽의 실행기 버전을 확인하세요."); break;
                case "approval-timeout": explanation=T("Guest approval timed out.","設定の確認時間が過ぎました。","게스트 설정 확인 시간이 만료됐습니다."); break;
                case "disconnect": explanation=T("Connection lost. Check the room and TCP port. Rejoin with the active code.","切断されました。部屋とTCPポートを確認し、有効なコードで再参加してください。","연결이 끊겼습니다. 방과 TCP 포트를 확인하고 유효한 코드로 다시 참가하세요."); break;
                case "route": explanation=T("No network route. Check IPv4 access and the host address.","接続経路がありません。IPv4 とホストのアドレスを確認してください。","연결 경로가 없습니다. IPv4 연결과 호스트 주소를 확인하세요."); break;
                case "port-in-use": explanation=T("Room or PINE port already in use.","対戦または PINE ポートが使用中です。","대전 또는 PINE 포트가 사용 중입니다."); break;
                case "cleanup": explanation=T("Check running game processes before retrying.","再試行前にプロセスの終了を確認してください。","다시 시도하기 전에 게임 프로세스 종료를 확인하세요."); break;
                case "menu-delay": explanation=T("Selection input late. Check the connection and create a new room.","選択入力が遅れました。接続を確認し、新しい部屋を作成してください。","선택 입력이 늦어 동기화를 중단했습니다. 연결을 확인하고 새 방을 만들어 주세요."); break;
                case "menu-start": explanation=T("Selection did not start. Check game exit and reopen the room.","選択画面が開始できません。終了後に部屋を作り直してください。","선택 화면의 입력 처리가 시작되지 않았습니다. 게임 종료를 확인하고 새 방을 만들어 주세요."); break;
                case "menu-order": explanation=T("Selection mismatch. Check both versions before reconnecting.","選択順が不一致です。両者のバージョンを確認してください。","선택 순서가 다릅니다. 양쪽 버전을 확인하고 다시 접속해 주세요."); break;
                case "emulator": explanation=T("Game stopped responding. Check game exit and installation.","ゲーム応答なし。終了とファイルを確認してください。","게임 응답이 중단됐습니다. PCSX2 종료 여부와 설치 파일을 확인해 주세요."); break;
                case "controller": explanation=PackageFiles.Hint("device"); break;
                case "session": explanation=T("Session stopped. Check versions and keep the log.","対戦中断。バージョンを確認し、ログを保存してください。","세션이 중단됐습니다. 양쪽 버전을 확인하고 해당 경기의 process.json을 보존해 주세요."); break;
                case "report": explanation=T("Verification failed. Keep the log.","結果を確認できません。ログを保存してください。","종료 결과를 검증하지 못했습니다. 경기 기록을 보존해 주세요."); break;
                default: explanation=Messages.Failure(result.FailureKind,result.Message); break;
            }
            string where=result.FailureGame>0 ? T("Match ","対戦 ","경기 ")+result.FailureGame+
                (result.FailureFrame>=0 ? " · "+result.FailureFrame+"F" : "")+"\n" : "";
            if(result.LastFrame.HasValue && result.FailureFrame!=result.LastFrame)
                where+=T("Last recorded frame ","最後の記録フレーム ","종료 직전 기록 ")+result.LastFrame+"F\n";
            if(!String.IsNullOrEmpty(result.FirstIssue) && result.FirstIssue!=result.FailureKind)
                where=T("First error · ","最初のエラー · ","최초 오류 · ")+result.FirstIssue+"\n"+where;
            return Messages.Current(result.Outcome==OnlineOutcome.CleanupUnconfirmed?"Cleanup unconfirmed":"Failed")+" · "+result.FailureKind+"\n"+where+explanation;
        }

        void CopyValue(string value,Label status)
        {
            try { Clipboard.SetText(value); status.Text=T("Copied.","コピーしました。","복사했습니다."); }
            catch(System.Runtime.InteropServices.ExternalException) { status.Text=T("Copy failed.","コピー失敗","복사 실패"); }
        }

        async void RunOnline(OnlineRequest request,bool checkOnly,Label details)
        {
            if(active!=null) return;
            bool host=request.Role==OnlineRole.Host;
            var cts=new CancellationTokenSource();
            active=cts;
            var priorBack=backAction;
            var priorAccept=AcceptButton;
            bool completed=false, cleanupUnconfirmed=false;
            var notice=new MatchNotice();
            NextRoom channel=null;
#if AUTO_CARD
            RoomControls room=null;
#endif
            var frozen=content.Controls.Cast<Control>().Where(c=>c.Enabled && c!=details).ToList();
#if VS_MODES
            Label modeLabel=null;
            VsMode? offeredMode=null;
#endif
            if(!checkOnly)
            {
                Page("SESSION",host ? "CREATE ROOM" : "JOIN LOBBY",null);
#if VS_MODES
                TextLabel(QrEnvironment.Edition,TextColor);
                modeLabel=TextLabel(host ? ModeTitle(request.VsMode.Value) : T("Waiting for host settings","設定を受信中","호스트 설정 수신 중"),Accent);
                modeLabel.Name="RoomVsMode";
#else
                TextLabel(QrEnvironment.Edition+" · Arcade VS",TextColor);
#endif
                details=TextLabel("",Muted);
                details.UseMnemonic=false;
            }
            else foreach(var c in frozen) c.Enabled=false;
            details.Text=T("Checking files…","ファイルを確認中…","파일 검사 중…");
            var cancel=ActionButton(T("Cancel","キャンセル","취소"),delegate { cts.Cancel(); },false);
            backAction=delegate { cts.Cancel(); };
            AcceptButton=null;
            using(var timeout=new CancellationTokenSource(TimeSpan.FromMinutes(2)))
            using(var check=CancellationTokenSource.CreateLinkedTokenSource(timeout.Token,cts.Token))
            try
            {
                request.CompareOnly=checkOnly;
                var info=await CheckEnvironment(request,preferences.Language,check.Token);
                check.Token.ThrowIfCancellationRequested();
                timeout.CancelAfter(Timeout.Infinite);
                if(checkOnly)
                {
                    details.Text=info;
                    return;
                }
                details.Text=host ? T("Preparing…","準備中…","준비 중…") : T("Connecting…","接続中…","연결 중…");
                int match=0,qualityMatch=0;
                var quality=TextLabel("",TextColor);
                var network=TextLabel("",Muted);
                var copyStatus=TextLabel("",Muted);
                TextBox invitation=null;
                Guid roomId=Guid.Empty;
#if BATTLE_RULES
                Button acceptRules=null;
                bool offered=false;
#if AUTO_CARD
                request.ApprovalFile=System.IO.Path.GetTempFileName();
                int inviteStart=content.Controls.Count;
                ticket=null;lastEndpoint=null;
                try{channel=new NextRoom();request.PipeName=channel.Name;}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
#else
                if(!host)request.ApprovalFile=System.IO.Path.GetTempFileName();
#endif
#endif
                Button copyCode=null;
                var progress=new Progress<OnlineEvent>(ev=>{
                    if(active!=cts || cts.IsCancellationRequested || details.IsDisposed) return;
                    switch(ev.Kind)
                    {
                        case OnlineEventKind.Room:
                            if(!host || invitation!=null || !Guid.TryParseExact(ev.RoomCode,"D",out roomId) || roomId==Guid.Empty) return;
                            if(request.PrivateAgain){details.Text=T("Waiting for last guest","前のゲストを待機中","직전 게스트 대기 중");break;}
                            details.Text=T("Waiting for connection","接続待ち","연결 대기 중");
#if VS_LOCAL
                            var address=Field("IPv4:Port","127.0.0.1:"+(ev.Port??request.Port),true);
#else
                            var address=Field("IPv4:Port",PreferredLocalAddress()+":"+(ev.Port??request.Port),false);
                            TextLabel(T("Outside your LAN, share your public IPv4 and forwarded port.","外部には公開 IPv4 と転送ポートを共有してください。","외부 참가자에게는 공인 IPv4와 포트 포워딩한 번호를 공유하세요."),Muted);
#endif
                            invitation=Field(T("Invitation code","招待コード","초대코드"),"",true);
                            invitation.UseSystemPasswordChar=true;
                            copyCode=ActionButton(T("Copy invitation code","招待コードをコピー","초대코드 복사"),delegate {
                                if(active==cts && !cts.IsCancellationRequested && invitation.TextLength>0)
                                    CopyValue(invitation.Text,copyStatus);
                            },false);
                            Action refresh=delegate {
                                if(roomId==Guid.Empty)return;
                                string endpoint=address.Text.Trim();
                                bool valid=IsEndpoint(endpoint);
                                invitation.Text=valid ? Invitation.Encode(endpoint,roomId) : "";
                                copyCode.Enabled=valid;
                                copyStatus.Text=valid ? "" : T("Check IPv4 and port.","アドレスを確認してください。","IPv4와 포트를 확인하세요.");
                            };
                            address.TextChanged+=delegate { refresh(); };
                            NetworkTools(address,(ev.Port??request.Port).Value,copyStatus);
                            refresh();
                            break;
#if BATTLE_RULES
                        case OnlineEventKind.Rules:
#if VS_MODES
                            if(offered || !ev.VsMode.HasValue || !Enum.IsDefined(typeof(VsMode),ev.VsMode.Value)
                                || (host && request.VsMode!=ev.VsMode) || !BattleRules.Valid(ev.Rules)
                                || ev.LoadType!=0){cts.Cancel();return;}
                            offeredMode=ev.VsMode;
                            modeLabel.Text=ModeTitle(offeredMode.Value);
#endif
                            if(offered || !BattleRules.Valid(ev.Rules))return;
                            offered=true;
                            // The authenticated room offer has passed both protocol and UI validation.
                            // No vote or game start is needed to announce this join.
                            notice.Notify(ev.Kind,!checkOnly,preferences.LauncherSoundLevel);
#if AUTO_CARD
                            if(host)foreach(Control item in content.Controls.Cast<Control>().Skip(inviteStart))item.Visible=false;
                            copyStatus.Text="";
                            room=new RoomControls(this,request);
                            ShowBattleRules(ev.Rules,ev.LoadType);
                            acceptRules=ActionButton(T("Accept settings","同意する","설정 동의"),delegate {
                                try {
                                    room.Toggle(acceptRules,details);
                                } catch(System.IO.IOException){cts.Cancel();}
                                  catch(UnauthorizedAccessException){cts.Cancel();}
                            },true);
                            room.Prompt(acceptRules,details);
#else
                            details.Text=host ? T("Waiting for guest approval","対戦相手の確認待ち","게스트 확인 대기 중") :
                                T("Review host settings · 45 seconds","対戦設定を確認 · 45秒","호스트 전투 설정 확인 · 45초");
                            ShowBattleRules(ev.Rules,ev.LoadType);
                            if(!host){
                                acceptRules=ActionButton(T("Accept settings","同意する","설정 동의"),delegate {
                                    try {
                                        using(var stream=System.IO.File.Open(request.ApprovalFile,System.IO.FileMode.Open,System.IO.FileAccess.Write,System.IO.FileShare.Read))
                                            stream.WriteByte(1);
                                        acceptRules.Enabled=false;
                                        details.Text=T("Verifying settings…","設定を確認中…","설정 대조 중…");
                                    } catch(System.IO.IOException){cts.Cancel();}
                                      catch(UnauthorizedAccessException){cts.Cancel();}
                                },true);
                                Activate();
                                acceptRules.Focus();
                            }
#endif
                            break;
                        case OnlineEventKind.RulesAccepted:
#if VS_MODES
                            if(!offeredMode.HasValue || offeredMode!=ev.VsMode){cts.Cancel();return;}
#endif
#if AUTO_CARD
                            if(room==null || !room.Confirmed){cts.Cancel();return;}

                            acceptRules.Text=T("Ready","準備完了","준비 완료");
                            room.FocusGame();
#endif
                            details.Text=T("Settings agreed · Waiting for both","設定一致 · 双方の準備待ち","설정 일치 · 양측 준비 대기");
                            if(acceptRules!=null)acceptRules.Enabled=false;
                            break;
#endif
                        case OnlineEventKind.EntryReady:
                            details.Text=T("Both ready · Starting","双方準備完了 · 開始","양측 준비 완료 · 시작 중");
                            break;
                        case OnlineEventKind.Connected:
                            details.Text=T("Connected","接続済み","연결됨"); break;
                        case OnlineEventKind.UdpQuality:
                            if (ev.QualityGame != match + 1) break; qualityMatch=match+1;
                            network.Text="";
                            string qRtt=ev.QualityMedianUs<0 ? "—" : (ev.QualityMedianUs/1000.0).ToString("0.##")+" ms";
                            string qDelta=ev.QualitySpreadUs<0 ? "—" : (ev.QualitySpreadUs/1000.0).ToString("0.##")+" ms";
                            string qAdvice=ev.QualityReplies==0 ? T("No sample. Check UDP access.","応答なし。UDP通信を確認。","응답 없음. UDP 통신을 확인하세요.") : ev.QualityReplies<24 ?
                                T("Few replies. Check UDP and congestion.","応答不足。UDPと混雑を確認。","표본 부족. UDP 통신과 회선 혼잡을 확인하세요.") :
                                ev.QualityMedianUs>66700 ?
                                T("High RTT. Try a nearer peer.","高遅延。近い相手で確認。","지연이 높습니다. 가까운 상대와 비교해 보세요.") :
                                ev.QualityReplies<32 || ev.QualitySpreadUs>=16684 ?
                                T("Unstable sample. Pause downloads.","ばらつきあり。ダウンロードを一時停止。","편차 또는 미수신. 다운로드를 잠시 멈춰 보세요.") :
                                T("Stable during this short check.","今回の短い測定では安定しています。","이번 짧은 측정에서는 안정적입니다.");
                            quality.Text=T("Local UDP pre-check · Match ","この端末のUDP事前測定 · 対戦 ","이 PC의 UDP 사전 측정 · 경기 ")+ev.QualityGame+
                                "  ·  "+T("No reply ","未受信 ","미수신 ")+(32-ev.QualityReplies)+"/32"+
                                "\nRTT P50 "+qRtt+"  ·  "+T("Spread","ばらつき","편차")+" (P90−P50) "+qDelta+"\n"+qAdvice;
                            break;
                        case OnlineEventKind.Network:
                            details.Text=T("Match ","対戦 ","경기 ")+(++match)+T(" · Network measured"," · 回線測定済み"," · 회선 측정 완료");
                            network.Text=T("Match ","対戦 ","경기 ")+match+" · "+T("Agreed RTT ","合意RTT ","합의 RTT ")+(ev.RttMs.HasValue ? ev.RttMs.Value.ToString("0.##")+" ms" : "—")+
                                "  ·  "+T("Delay","遅延","입력 지연")+" "+(ev.DelayFrames.HasValue ? ev.DelayFrames+"F" : "—")+"  ·  "+T("Rollback","ロールバック","롤백 창")+" "+(ev.WindowFrames.HasValue ? ev.WindowFrames+"F" : "—")+
                                (ev.FixedDelay==true ? Messages.Current(" (fixed)") : "");
                            break;
                        case OnlineEventKind.Error: notice.Stop(); details.Text=SafeText(FailureSummary(new OnlineResult {Outcome=OnlineOutcome.Failed, FailureKind=ev.DisplayCode, Message=ev.Message})); break;
                    }
                });
                OnlineResult result;
                try { result=await SessionFactory().RunAsync(request,progress,cts.Token); }
                finally
                {
                    roomId=Guid.Empty;
                    request.RoomCode=null;
                    if(invitation!=null) { invitation.Clear(); copyCode.Enabled=false; }
#if BATTLE_RULES
                    if(acceptRules!=null)acceptRules.Dispose();
#if AUTO_CARD
                    if(request.ApprovalFile!=null){
                        foreach(var suffix in new[]{".ready",".locked"})
                        try { System.IO.File.Delete(request.ApprovalFile+suffix); }
                        catch(System.IO.IOException){} catch(UnauthorizedAccessException){}
                    }
#endif
                    if(request.ApprovalFile!=null){
                        try { System.IO.File.Delete(request.ApprovalFile); }
                        catch(System.IO.IOException){} catch(UnauthorizedAccessException){}
                    }
#endif
                }
                completed=result.Outcome==OnlineOutcome.Completed;
                if(!completed){
                    if(result.FailureGame!=match)network.Text="";
                    if(result.FailureGame!=qualityMatch)quality.Text="";
                }
                if(completed){memoryCode=null;if(channel!=null){ticket=channel.Ticket;lastPort=request.Port??0;lastEndpoint=request.Endpoint;}}
                cleanupUnconfirmed=result.Outcome==OnlineOutcome.CleanupUnconfirmed;
                string summary=completed ? T("Completed","終了","대전 완료") :
                    result.Outcome==OnlineOutcome.Cancelled ? T("Cancelled","キャンセル","취소됨")+(String.IsNullOrEmpty(result.FirstIssue)?"":" · "+result.FirstIssue) :
                    FailureSummary(result);
                copyStatus.Text="";
                details.Text=SafeText(summary);
                if(!completed && !checkOnly)ActionButton(T("Error details","エラー詳細","오류 상세"),delegate{if(active==null)DiagnosticPage(result);},false);
            }
            catch(Exception ex)
            {
                details.Text=cts.IsCancellationRequested ? T("Cancelled","キャンセル","취소됨") :
                    timeout.IsCancellationRequested ? T("File check timed out.","確認時間超過","파일 검사 시간 초과") : SafeText(Messages.Detail(ex));
            }
            finally
            {
#if AUTO_CARD
                if(room!=null)room.Dispose();
#endif
                if(channel!=null)channel.Dispose();
                request.NextKey=null;active=null;
                cts.Dispose();
                cancel.Dispose();
                if(checkOnly)
                {
                    foreach(var c in frozen) c.Enabled=true;
                    backAction=priorBack;
                    AcceptButton=priorAccept;
                }
                else
                {
                    backAction=Home;
                    if(!cleanupUnconfirmed) ActionButton(!completed ? T("Retry (review)","再試行（確認）","다시 시도 (확인)") : host ? "CREATE ROOM" : "JOIN LOBBY",host ? (Action)Host : JoinRoom,false);
                }
                if(closeAfterCancel) { closeAfterCancel=false; Close(); }
                else if(completed && (Modal || !plainDialog)) FinishMatch();
            }
        }
    }
}
