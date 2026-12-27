#define ISO_DIAGNOSTICS
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace KofXiOnline
{
    internal sealed class OnlineSessionOutput
    {
        private const string EventPrefix = "KOFXI_UI ";
        private const string ReportPrefix = "경기 기록 ";
        private readonly string runs;
        private readonly OnlineRole role;
        private readonly IProgress<OnlineEvent> events;
        private readonly object reportLock = new object();
        private string reportPath;
        private bool conflictingPaths;
        private volatile string errorKind;
        private string earliest;
        private readonly LocalDiagnostics.Cancellation cancellationLog;
        private volatile string lastEvent;
        internal void NoteCancellation(bool confirmed) {
            string path; bool conflict;
            lock(reportLock){ path=reportPath; conflict=conflictingPaths; }
            cancellationLog.Record(path,conflict,lastEvent,lastQualityGame,earliest ?? errorKind ?? protocolFailure,confirmed);
        }
        internal OnlineResult UnconfirmedStop()
        {
            var result=OnlineSession.Result(OnlineOutcome.CleanupUnconfirmed,"cleanup","세션 프로세스 종료를 확인하지 못했습니다.");
            result.FirstIssue=earliest ?? errorKind ?? protocolFailure;
            return result;
        }
        private int[] offeredRules;
        private int? offeredLoad;
        private bool accepted;
        private int lastQualityGame;
        private readonly int[] localOptions;
#if VS_MODES
        private readonly VsMode? requestedMode;
        private readonly int[] requestedRules;
        private VsMode? offeredMode;
        private bool entryReady;
        private volatile string protocolFailure;
        internal string ProtocolFailure { get { return protocolFailure; } }
#endif

        public OnlineSessionOutput(string directory, OnlineRole role, IProgress<OnlineEvent> events, int[] localOptions=null
#if VS_MODES
            , VsMode? requestedMode=null, int[] requestedRules=null
#endif
            )
        {
#if VS_MODES
            this.requestedMode = requestedMode;
            this.requestedRules = requestedRules;
#endif
            runs = Path.Combine(directory, "runs");
            this.role = role;
            cancellationLog=new LocalDiagnostics.Cancellation(runs,role);
            this.events = events;
            this.localOptions = localOptions==null ? null : (int[])localOptions.Clone();
        }

        public void ReadStdout(string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            if (!line.StartsWith(EventPrefix, StringComparison.Ordinal))
            {
                if (line[0] == '{')
                    SetReportPath(Text(Parse(line), "reportPath"));
                return;
            }
            var data = Parse(line.Substring(EventPrefix.Length));
            OnlineEvent update;
            switch (Text(data, "type"))
            {
                #if VS_MODES
                case "entryReady":
                    if (!accepted || entryReady || protocolFailure != null) return;
                    entryReady=true;
                    update=new OnlineEvent { Kind=OnlineEventKind.EntryReady };
                    break;
#endif
                case "room":
                    var code = Text(data, "code");
                    var port = Int(data, "port");
                    Guid room;
                    if (role != OnlineRole.Host || !Guid.TryParseExact(code, "D", out room) ||
                        !port.HasValue || port.Value < 1 || port.Value > 65535) return;
                    update = new OnlineEvent { Kind = OnlineEventKind.Room, RoomCode = code, Port = port };
                    break;
                case "rules":
#if VS_MODES
                case "rulesAccepted":
                    update = ReadOffer(data, Text(data,"type") == "rulesAccepted");
                    if (update == null) return;
                    break;
#else
                    var raw=Array(data,"rules");
                    if(raw==null || raw.Length!=11)return;
                    int[] rules=System.Array.ConvertAll(raw,x=>x is int ? (int)x : -1);
                    if(!BattleRules.Valid(rules) || offeredRules!=null)return;
                    if(localOptions!=null){
                        var load=Int(data,"loadType");
                        if(localOptions.Length!=11 || load!=0 ||
                            (role==OnlineRole.Host && localOptions[10]!=load))return;
                        offeredLoad=load;
                        localOptions[10]=load.Value;
                    }
                    offeredRules=rules;
                    update=new OnlineEvent { Kind=OnlineEventKind.Rules,Rules=(int[])rules.Clone(),LoadType=offeredLoad };
                    break;
                case "rulesAccepted":
                    if(offeredRules==null)return;
                    accepted=true;
                    update=new OnlineEvent { Kind=OnlineEventKind.RulesAccepted };
                    break;
#endif
                case "connected":
                    update = new OnlineEvent { Kind = OnlineEventKind.Connected };
                    break;
                case "udpQuality":
                    if (!accepted || data.Count != 5) return;
#if VS_MODES
                    if (protocolFailure != null) return;
#endif
                    int qGame = Int(data,"game") ?? -1, qCount = Int(data,"replies") ?? -1;
                    int qMedian = Int(data,"medianUs") ?? -2, qSpread = Int(data,"spreadUs") ?? -2;
                    if (qGame != lastQualityGame + 1 || qGame > 1500000 || qCount < 0 || qCount > 32 ||
                        (qCount == 0 ? qMedian != -1 : qMedian < 1 || qMedian > 1500000) ||
                        (qCount < 2 ? qSpread != -1 : qSpread < 0 || qSpread > 1500000 - qMedian)) return;
                    lastQualityGame = qGame;
                    update = new OnlineEvent { Kind = OnlineEventKind.UdpQuality,
                        QualityGame = qGame, QualityReplies = qCount,
                        QualityMedianUs = qMedian, QualitySpreadUs = qSpread };
                    break;
                case "network":
#if VS_MODES
                    if (!accepted || protocolFailure != null)
                    {
                        if (protocolFailure != null) return;
                        update = Reject("vs-room-invalid");
                        break;
                    }
#endif
                    update = new OnlineEvent
                    {
                        Kind = OnlineEventKind.Network,
                        RttMs = Number(data, "rttMs"),
                        DelayFrames = Int(data, "delay"),
                        WindowFrames = Int(data, "window"),
                        FixedDelay = Value(data, "fixed") as bool?
                    };
                    break;
                case "error":
                    if(errorKind==null)errorKind = Classify(Text(data, "message"));
                    System.Threading.Interlocked.CompareExchange(ref earliest,errorKind,null);
                    update = new OnlineEvent { Kind = OnlineEventKind.Error, DisplayCode=errorKind, Message = Message(errorKind) };
                    break;
                default:
                    return;
            }
            if(update.Kind!=OnlineEventKind.Error)lastEvent=update.Kind.ToString();
            if (events != null) events.Report(update);
        }

        public void ReadStderr(string line)
        {
            if (line != null && line.StartsWith(ReportPrefix, StringComparison.Ordinal))
                SetReportPath(line.Substring(ReportPrefix.Length));
        }

#if VS_MODES
        private OnlineEvent Reject(string kind)
        {
            System.Threading.Interlocked.CompareExchange(ref earliest,kind,null);
            protocolFailure = kind;
            return new OnlineEvent { Kind = OnlineEventKind.Error, DisplayCode=kind, Message = Message(kind) };
        }

        private OnlineEvent ReadOffer(Dictionary<string,object> data, bool approval)
        {
            if (protocolFailure != null) return null;
            foreach (var key in data.Keys)
                if (key != "type" && key != "vsMode" && key != "rules" && key != "loadType")
                    return Reject("vs-room-invalid");
            VsMode mode;
            try { mode = VsModeWire.Decode(Text(data,"vsMode")); }
            catch (ArgumentException) { return Reject("vs-mode-invalid"); }
            if (approval && !offeredMode.HasValue || !approval && offeredMode.HasValue || accepted)
                return Reject("vs-room-invalid");
            if ((requestedMode.HasValue && requestedMode != mode) || (approval && offeredMode != mode))
                return Reject("vs-mode-mismatch");
            if (approval)
            {
                if ((data.ContainsKey("rules") && !Matches(offeredRules, Array(data,"rules"))) ||
                    Int(data,"loadType") != offeredLoad)
                    return Reject("vs-room-invalid");
                accepted = true;
            }
            else
            {
                var raw = Array(data,"rules");
                if (raw == null || raw.Length != 11) return Reject("vs-room-invalid");
                var rules = System.Array.ConvertAll(raw, x => x is int ? (int)x : -1);
                var load = Int(data,"loadType");
                if (!BattleRules.Valid(rules) || load != 0 || localOptions == null ||
                    localOptions.Length != 11 || (role == OnlineRole.Host &&
                    (!Matches(requestedRules,raw) || localOptions[10] != load)))
                    return Reject("vs-room-invalid");
                offeredMode = mode;
                offeredRules = rules;
                offeredLoad = load;
                localOptions[10] = load.Value;
            }
            return new OnlineEvent { Kind = approval ? OnlineEventKind.RulesAccepted : OnlineEventKind.Rules,
                VsMode = mode, Rules = (int[])offeredRules.Clone(), LoadType = offeredLoad };
        }

        private static bool Matches(int[] values, object[] actual)
        {
            return values != null && EqualArrays(System.Array.ConvertAll(values,x => (object)x),actual);
        }

        private string BattleFailure(Dictionary<string,object> report)
        {
            var battle = Object(report,"battle");
            var games = Array(report,"games");
            var peers = Array(report,"both");
            var identity = Text(report,"identity");
            if (!accepted || !offeredMode.HasValue || games == null || games.Length == 0 ||
                peers == null || peers.Length != 2 || !Regex.IsMatch(identity ?? "", @"\A[a-f0-9]{64}\z"))
                return "vs-room-invalid";
            var mode = VsModeWire.Encode(offeredMode.Value);
            var json = new JavaScriptSerializer().Serialize(new object[]{identity,"vs-room-v1",mode,offeredRules,offeredLoad});
            string signature;
            using (var sha = System.Security.Cryptography.SHA256.Create())
                signature = BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(json))).Replace("-","").ToLowerInvariant();
            foreach (var block in new[]{battle,Object(peers[0] as Dictionary<string,object>,"battle"),
                Object(peers[1] as Dictionary<string,object>,"battle")})
            {
                if (block == null) return "vs-room-invalid";
                if (Text(block,"vsMode") != mode) return "vs-mode-mismatch";
                if (Text(block,"signature") != signature || Int(block,"loadType") != offeredLoad ||
                    !VerifiedBytes(report,block,"rules",offeredRules)) return "vs-room-invalid";
                var checks = Array(block,"modeChecks");
                if (checks == null || checks.Length != games.Length+1) return "vs-mode-mismatch";
                for (int i=0; i<checks.Length; i++)
                {
                    var check = checks[i] as Dictionary<string,object>;
                    if (Text(check,"phase") != (i==0 ? "member" : "game-"+i) || Text(check,"actual") != mode)
                        return "vs-mode-mismatch";
                }
            }
            return null;
        }
#endif

        private void SetReportPath(string path)
        {
            if (string.IsNullOrEmpty(path) ||
                !path.StartsWith(runs + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return;
            string side = role == OnlineRole.Host ? "A" : "B";
            if (!Regex.IsMatch(path.Substring(runs.Length + 1),
                @"\A" + side + @"-[A-Za-z0-9]{6}\\process\.json\z")) return;
            lock (reportLock)
            {
                if (reportPath != null && !string.Equals(reportPath, path, StringComparison.OrdinalIgnoreCase))
                    conflictingPaths = true;
                reportPath = path;
            }
        }

        public OnlineResult Finish(OnlineResult result, int exitCode)
        {
            string path = conflictingPaths ? null : reportPath;
            var report = ReadReport(path);
            var cleanup = Object(report, "cleanup");
#if VS_MODES
            string vsFailure = protocolFailure;
            if (vsFailure == null && exitCode == 0 && errorKind == null && result == null)
                vsFailure = BattleFailure(report);
#endif
            if (result == null)
            {
                if (!string.IsNullOrEmpty(Text(report, "cleanupError")) ||
                    (cleanup != null && !Clean(cleanup)))
                    result = OnlineSession.Result(OnlineOutcome.CleanupUnconfirmed, "cleanup", "코어 종료 또는 포트 해제를 확인하지 못했습니다.");
#if VS_MODES
                else if (vsFailure != null)
                    result = OnlineSession.Result(OnlineOutcome.Failed, vsFailure, Message(vsFailure));
#endif
                else if (exitCode == 0 && errorKind == null && Clean(cleanup) && IsComplete(report) && VerifiedRules(report) && VerifiedLocalOptions(report))
                    result = OnlineSession.Result(OnlineOutcome.Completed, null, "온라인 대전을 종료했습니다.");
                else
                {
                    var termination=Object(report,"termination");
                    string reason = Text(termination, "reason");
                    var reported=Classify(Text(report,"error"));
                    var localFailure = Text(report,"failureClass");
                    if (localFailure=="report" || localFailure=="menu-delay" || localFailure=="menu-order" || localFailure=="menu-start" || localFailure=="emulator" || localFailure=="controller") reported=localFailure;
                    string kind = reported=="udp-samples" || reported=="peer-build" || reported=="local-options" || reported=="rules" || reported=="approval-timeout" ? reported :
                        (reported=="report" || reported.StartsWith("menu-",StringComparison.Ordinal) || reported=="controller" || reported=="emulator") ? reported :
                        KnownReason(reason) ?? (errorKind=="session" ? null : errorKind) ?? reported;
                    if (exitCode == 0 && errorKind == null) kind = !VerifiedRules(report) ? "rules" : !VerifiedLocalOptions(report) ? "local-options" : "report";
#if VS_MODES
                    if (reported.StartsWith("vs-",StringComparison.Ordinal)) kind = reported;
                    else if (errorKind != null && errorKind.StartsWith("vs-",StringComparison.Ordinal)) kind = errorKind;
#endif
                    result = OnlineSession.Result(OnlineOutcome.Failed, kind, Message(kind));
                    result.FailureGame=Int(termination,"game");
                    result.FailureFrame=Int(termination,"frame");
                    var games=Array(report,"games");
                    if(games!=null && result.FailureGame>0 && result.FailureGame<=games.Length)
                        result.LastFrame=Int(games[result.FailureGame.Value-1] as Dictionary<string,object>,"frames");
                }
            }
            if(result.Outcome!=OnlineOutcome.Completed && report!=null){
                var fault=Object(report,"firstFailure");
                if(fault!=null && Int(fault,"game")>0 && Int(fault,"frame")>=0){
                    result.FailureGame=Int(fault,"game");
                    result.FailureFrame=Int(fault,"frame");
                    var priorGames=Array(report,"games");
                    result.LastFrame=(priorGames!=null && result.FailureGame<=priorGames.Length)
                        ? Int(priorGames[result.FailureGame.Value-1] as Dictionary<string,object>,"frames") : (int?)null;
                }
            }
            string first = earliest ?? errorKind ?? protocolFailure;
            if(first==null && !String.IsNullOrEmpty(Text(report,"error")))first=Classify(Text(report,"error"));
            if(result.Outcome==OnlineOutcome.Cancelled &&
               (!string.IsNullOrEmpty(Text(report,"cleanupError")) || (cleanup!=null && !Clean(cleanup)))) {
                result.Outcome=OnlineOutcome.CleanupUnconfirmed;
                result.FailureKind="cleanup";
            }
            if(result.Outcome!=OnlineOutcome.Completed)result.FirstIssue=first;
            result.ExitCode = exitCode;
            result.ReportPath = report == null ? null : path;
            if(result.Outcome==OnlineOutcome.Cancelled && report==null)NoteCancellation(true);
            return result;
        }

        private bool VerifiedRules(Dictionary<string,object> report)
        {
#if BATTLE_RULES
            if(offeredRules==null)return false;
#else
            if(offeredRules==null)return !accepted && Object(report,"battle")==null;
#endif
            var battle=Object(report,"battle");
            if(localOptions!=null && (!offeredLoad.HasValue || Int(battle,"loadType")!=offeredLoad))return false;
            if(!accepted)return false;
            return VerifiedBytes(report,battle,"rules",offeredRules);
        }

        private bool VerifiedLocalOptions(Dictionary<string,object> report)
        {
            if(localOptions==null)return Object(report,"localOptions")==null;
            return VerifiedBytes(report,Object(report,"localOptions"),"values",localOptions);
        }

        private static bool VerifiedBytes(Dictionary<string,object> report,Dictionary<string,object> block,string field,int[] values)
        {
            var checks=Array(block,"checks");
            var games=Array(report,"games");
            if(checks==null || games==null || checks.Length!=games.Length+1)return false;
            var expected=System.Array.ConvertAll(values,x=>(object)x);
            if(!EqualArrays(expected,Array(block,field)))return false;
            for(int i=0;i<checks.Length;i++){
                var check=checks[i] as Dictionary<string,object>;
                if(Text(check,"phase")!=(i==0?"member":"game-"+i) ||
                    !EqualArrays(expected,Array(check,"actual")))return false;
            }
            return true;
        }

        private static bool Clean(Dictionary<string, object> cleanup)
        {
            return IsTrue(cleanup, "processExited") && IsTrue(cleanup, "portReleased");
        }

        private static Dictionary<string, object> ReadReport(string path)
        {
            if (path == null) return null;
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists || file.Length > 16 * 1024 * 1024 ||
                    IsLink(file.Attributes) || IsLink(file.Directory.Attributes) || IsLink(file.Directory.Parent.Attributes))
                    return null;
                return Parse(File.ReadAllText(path), 16 * 1024 * 1024);
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private static bool IsLink(FileAttributes attributes)
        {
            return (attributes & FileAttributes.ReparsePoint) != 0;
        }

        private static bool IsComplete(Dictionary<string, object> report)
        {
            var games = Array(report, "games");
            var menus = Array(report, "manualMenus");
            var peers = Array(report, "both");
            if (!IsTrue(report, "success") || games == null || games.Length == 0 ||
                menus == null || menus.Length != games.Length || peers == null || peers.Length != 2) return false;
            var host = Array(peers[0] as Dictionary<string, object>, "games");
            var join = Array(peers[1] as Dictionary<string, object>, "games");
            if (host == null || join == null || host.Length != games.Length || join.Length != games.Length) return false;
            for (int i = 0; i < games.Length; i++)
            {
                var game = games[i] as Dictionary<string, object>;
                var menu = menus[i] as Dictionary<string, object>;
                var frames = Int(game, "frames");
                string digest = Text(game, "digest");
                string winner = Text(game, "winner");
                var score = Array(game, "score");
                if (!frames.HasValue || frames.Value <= 0 || Int(Object(game, "sync"), "checked") != frames ||
                    !Regex.IsMatch(digest ?? "", @"\A[a-f0-9]{64}\z") ||
                    (winner != "P1" && winner != "P2" && winner != "DRAW") ||
                    score == null || score.Length != 2 ||
                    !SameGame(game, host[i]) || !SameGame(game, join[i])) return false;
                if (i == games.Length - 1)
                {
                    if (Text(menu, "outcome") != "exit") return false;
                    continue;
                }
                var rng = Array(Object(menu, "sync"), "target");
                if (Text(menu, "outcome") != "rematch" || !IsTrue(menu, "firstNeutralUpdate") ||
                    rng == null || rng.Length != 3 ||
                    !EqualArrays(rng, Array(Object(games[i + 1] as Dictionary<string, object>, "initial"), "rng")))
                    return false;
            }
            return true;
        }

        private static bool SameGame(Dictionary<string, object> game, object other)
        {
            var peer = other as Dictionary<string, object>;
            return Int(game, "frames") == Int(peer, "frames") && Text(game, "digest") == Text(peer, "digest") &&
                Text(game, "winner") == Text(peer, "winner") && EqualArrays(Array(game, "score"), Array(peer, "score"));
        }

        private static bool EqualArrays(object[] first, object[] second)
        {
            if (first == null || second == null || first.Length != second.Length) return false;
            for (int i = 0; i < first.Length; i++)
                if (!Equals(first[i], second[i])) return false;
            return true;
        }

        private static string KnownReason(string value)
        {
            switch (value)
            {
                case "input-timeout": case "disconnect": case "desync": case "rematch-rng":
                case "sync-timeout": case "timeout": case "emulator": case "controller": return value;
                default: return null;
            }
        }

        private static string Classify(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "session";
            if(raw.Contains("UDP RTT 응답 부족")) return "udp-samples";
            if(raw.Contains("MENU_STREAM_STALE") || raw.Contains("MENU_STREAM_OVERFLOW")) return "menu-delay";
            if(raw.Contains("Gate initial release") || raw.Contains("Gate member polls")) return "menu-start";
            if(raw.Contains("Invalid menu") || raw.Contains("Unexpected direction")) return "menu-order";
#if ISO_MATCH
#if ISO_DIAGNOSTICS
            var iso = Regex.Match(raw, @"\bISO_(?:MISMATCH|ENTRY_UNSUPPORTED|MATCH_FAILED|TIMEOUT|AUTH|CONNECTION|PROTOCOL)\b");
#else
            var iso = Regex.Match(raw, @"\bISO_(?:MISMATCH|ENTRY_UNSUPPORTED|MATCH_FAILED)\b");
#endif
            if (iso.Success) return iso.Value.ToLowerInvariant().Replace('_','-');
#endif
#if VS_MODES
            var vs = Regex.Match(raw, @"\bVS_(?:MODE_INVALID|GUEST_OVERRIDE|ROOM_INVALID|MODE_UNSUPPORTED|MODE_MISMATCH)\b");
            if (vs.Success) return vs.Value.ToLowerInvariant().Replace('_','-');
#endif
            if (raw.Contains("상대와 실행 구성이 다릅니다")) return "peer-build";
            if (raw.Contains("LOCAL_OPTIONS")) return "local-options";
            if (raw.Contains("BATTLE_RULES approval timeout")) return "approval-timeout";
            if (raw.Contains("BATTLE_RULES") || raw.Contains("arcade-rules") || raw.Contains("arcade-readback")) return "rules";
            if (Regex.IsMatch(raw, "EADDRINUSE|address already in use", RegexOptions.IgnoreCase)) return "port-in-use";
            if (Regex.IsMatch(raw, "EHOSTUNREACH|ENETUNREACH", RegexOptions.IgnoreCase)) return "route";
            if (Regex.IsMatch(raw, "ECONN|EPIPE|disconnect|연결 종료", RegexOptions.IgnoreCase)) return "disconnect";
            if (Regex.IsMatch(raw, "UDP input timeout|UDP 입력 시간 초과", RegexOptions.IgnoreCase)) return "input-timeout";
            if (Regex.IsMatch(raw, "desync|전투 상태 불일치", RegexOptions.IgnoreCase)) return "desync";
            if (Regex.IsMatch(raw, "timeout|timed out|시간 초과", RegexOptions.IgnoreCase)) return "timeout";
            if (Regex.IsMatch(raw, "SHA-256|ENOENT|ELF|BIOS", RegexOptions.IgnoreCase)) return "assets";
            if (Regex.IsMatch(raw, "PCSX2|PINE", RegexOptions.IgnoreCase)) return "emulator";
            if (Regex.IsMatch(raw, "패드|WinMM|controller", RegexOptions.IgnoreCase)) return "controller";
            return "session";
        }

        private static string Message(string kind)
        {
            switch (kind)
            {
#if ISO_MATCH
                case "iso-mismatch": return "대전 ISO 내용이 다릅니다. 양쪽에서 같은 판본을 선택하세요.";
                case "iso-entry-unsupported": return "현재 빌드에서는 QR 판본으로만 대전을 시작할 수 있습니다.";
                case "iso-match-failed": return "ISO 비교 실패. 양쪽 버전을 확인하고 호스트가 대기 중이면 현재 초대코드로 다시 참가하세요.";
#endif
                case "port-in-use": return "온라인 또는 PINE 포트가 이미 사용 중입니다.";
                case "peer-build": return "양쪽의 온라인 패키지, 대전 ISO와 공통 프로필을 일치시킨 뒤 새 방에서 다시 연결하세요.";
                case "local-options": return "개인 사운드 또는 그래픽 설정을 확인하세요.";
                case "rules": return "양쪽 전투 설정 또는 게임 적용값이 일치하지 않습니다.";
                case "approval-timeout": return "게스트 설정 확인 시간이 만료됐습니다.";
                case "assets": return "온라인 설치본, 대전 ISO, BIOS 및 시작 세이브를 확인하세요.";
                case "disconnect": return "상대와 연결이 끊겼거나 호스트에 연결할 수 없습니다.";
                case "input-timeout": return "UDP 입력 대기 시간이 지났습니다.";
                case "desync": return "확정 전투 상태가 일치하지 않습니다.";
                case "rematch-rng": return "재대전 시작 상태가 일치하지 않습니다.";
                case "sync-timeout": return "전투 상태 대조 시간이 지났습니다.";
                case "timeout": return "상대 응답 대기 시간이 지났습니다.";
                case "emulator": return "온라인 PCSX2 실행 또는 PINE 연결에 실패했습니다.";
                case "controller": return "참가 패드 연결과 슬롯을 확인하세요.";
                case "report": return "정상 종료 기준을 충족하는 경기 기록을 확인하지 못했습니다.";
                default: return "온라인 코어 실행 중 오류가 발생했습니다.";
            }
        }

        private static Dictionary<string, object> Parse(string json, int limit = 65536)
        {
            if (json.Length > limit) return null;
            try
            {
                return new JavaScriptSerializer { MaxJsonLength = limit }.DeserializeObject(json) as Dictionary<string, object>;
            }
            catch (ArgumentException) { return null; }
            catch (InvalidOperationException) { return null; }
        }

        private static object Value(Dictionary<string, object> data, string key)
        {
            object value;
            return data != null && data.TryGetValue(key, out value) ? value : null;
        }

        private static Dictionary<string, object> Object(Dictionary<string, object> data, string key)
        { return Value(data, key) as Dictionary<string, object>; }
        private static object[] Array(Dictionary<string, object> data, string key)
        { return Value(data, key) as object[]; }
        private static string Text(Dictionary<string, object> data, string key)
        { return Value(data, key) as string; }
        private static int? Int(Dictionary<string, object> data, string key)
        { return Value(data, key) as int?; }
        private static bool IsTrue(Dictionary<string, object> data, string key)
        { return (Value(data, key) as bool?) == true; }

        private static double? Number(Dictionary<string, object> data, string key)
        {
            object value = Value(data, key);
            if (!(value is int || value is decimal || value is double || value is long)) return null;
            double number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            return !double.IsNaN(number) && !double.IsInfinity(number) ? (double?)number : null;
        }
    }
}
