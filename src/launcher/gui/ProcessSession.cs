using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace KofXiOnline
{
    internal sealed class OnlineSession : IOnlineSession
    {
        private readonly bool loopback;
        private int running;

        public OnlineSession() : this(false) { }
        internal OnlineSession(bool loopback) { this.loopback = loopback; }

        public Task<OnlineResult> RunAsync(OnlineRequest request, IProgress<OnlineEvent> events,
            CancellationToken cancellation)
        {
            if (cancellation.IsCancellationRequested)
                return Task.FromResult(Result(OnlineOutcome.Cancelled, null, "온라인 실행을 취소했습니다."));
            if (Interlocked.CompareExchange(ref running, 1, 0) != 0)
                return Task.FromResult(Result(OnlineOutcome.Failed, "busy", "이 세션이 이미 실행 중입니다."));
            try
            {
                var launch = Prepare(request);
                return Task.Run(() =>
                {
                    try { return Run(launch, events, cancellation); }
                    finally { Interlocked.Exchange(ref running, 0); }
                });
            }
            catch (Exception error)
            {
                Interlocked.Exchange(ref running, 0);
                if (!(error is ArgumentException || error is IOException ||
                    error is UnauthorizedAccessException || error is NotSupportedException)) throw;
                return Task.FromResult(Result(OnlineOutcome.Failed, error is RequestError ? ((RequestError)error).Kind : "request",
                    error is RequestError ? error.Message : "온라인 실행 경로를 확인하세요."));
            }
        }

        private sealed class Launch
        {
            public ProcessStartInfo StartInfo;
            public string Json;
            public OnlineRole Role;
            public int[] LocalOptions;
#if VS_MODES
            public VsMode? Mode;
            public int[] Rules;
#endif
        }

        private sealed class RequestError : ArgumentException
        {
            public readonly string Kind;
            public RequestError(string message, string kind = "request") : base(message) { Kind = kind; }
        }

        private static readonly Regex Code = new Regex(
            @"\A[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}\z",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private Launch Prepare(OnlineRequest request)
        {
            if (request == null) throw new RequestError("온라인 실행 요청을 입력하세요.");
            var node = QrEnvironment.FindNode();
            if (!String.Equals(request.NodePath, node, StringComparison.OrdinalIgnoreCase))
                throw new RequestError("Node 실행 파일 경로를 확인하세요.", "start");
            var directory = AbsolutePath(request.InstallDirectory);
            RequireFile(node, "Node 실행 파일 경로를 확인하세요.");
            RequireFile(Path.Combine(directory, "live.cjs"), "온라인 설치 폴더에서 live.cjs를 찾을 수 없습니다.");
            RequireFile(Path.Combine(directory, "paths.json"), "온라인 설치 폴더에서 paths.json을 찾을 수 없습니다.");
            var json = new Dictionary<string, object>();
            if(request.PipeName!=null)json.Add("returnPipe",request.PipeName);
#if VS_MODES
            if (!SupportsModes(directory))
                throw new RequestError("VS 모드 지원 패키지를 확인하세요.", "vs-mode-unsupported");
            if (request.Role == OnlineRole.Join && (request.VsMode.HasValue || request.Rules != null))
                throw new RequestError("참가자는 방 설정을 덮어쓸 수 없습니다.", "vs-guest-override");
            if (request.Role == OnlineRole.Host)
            {
                if (!request.VsMode.HasValue || !Enum.IsDefined(typeof(VsMode), request.VsMode.Value))
                    throw new RequestError("대전 모드를 확인하세요.", "vs-mode-invalid");
                if (!BattleRules.Valid(request.Rules))
                    throw new RequestError("방의 전투 설정을 확인하세요.", "vs-room-invalid");
                json.Add("vsMode", VsModeWire.Encode(request.VsMode.Value));
            }
            if (request.LocalOptions == null || request.LocalOptions.Length != 11 ||
                (request.LocalOptions[10] != 0 && (request.Role != OnlineRole.Join || request.LocalOptions[10] != 1)))
                throw new RequestError("개인 설정의 Load Type을 확인하세요.", "vs-room-invalid");
#endif
            if(request.HudPosition!=null){
                if(request.HudPosition!="bottom" && request.HudPosition!="top" && request.HudPosition!="off")
                    throw new RequestError("GRAPHIC SETTING에서 NETPLAY HUD POSITION을 확인하세요.");
                json.Add("hudPosition",request.HudPosition);
            }
            if(request.LocalOptions!=null)json.Add("localOptions",request.LocalOptions);
            if(request.Rules!=null){
                if(request.Role!=OnlineRole.Host || !BattleRules.Valid(request.Rules))
                    throw new RequestError("전투 설정을 확인하세요.");
                json.Add("rules",request.Rules);
            }
            if(request.ApprovalFile!=null){
#if AUTO_CARD
                json.Add("roomInput",request.ApprovalFile);
                if(request.Role==OnlineRole.Join)json.Add("approval",request.ApprovalFile);
#else
                if(request.Role!=OnlineRole.Join)throw new RequestError("참가 요청을 확인하세요.");
                json.Add("approval",request.ApprovalFile);
#endif
            }
            if (!string.IsNullOrEmpty(request.NetplayIso))
            {
                var iso = AbsolutePath(request.NetplayIso);
                RequireFile(iso, "온라인 대전 ISO 경로를 확인하세요.");
                json.Add("iso", iso);
            }
            var start = new ProcessStartInfo
            {
                FileName = node,
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            QrEnvironment.NodeEnvironment(start);
            bool personal=!String.IsNullOrEmpty(request.LocalMap);
            if(personal)
            {
                if((request.Input!=OnlineInput.Keyboard && request.Input!=OnlineInput.WinMM) ||
                    request.Deadzone<0 || request.Deadzone>100 ||
                    (request.Input==OnlineInput.WinMM && (String.IsNullOrEmpty(request.PadId) ||
                     !request.PadSlot.HasValue || request.PadSlot<0 || request.PadSlot>15)))
                    throw new RequestError("입력 장치 설정을 확인하세요.");
                json.Add("profile",new {map=request.LocalMap,slot=request.PadSlot??-1,id=request.PadId??"",zone=request.Deadzone});
            }
            if (request.Role == OnlineRole.Host)
            {
                if (!request.Port.HasValue || request.Port.Value < 1 || request.Port.Value > 65535 ||
                    (!personal && request.Input != OnlineInput.Keyboard) ||
                    (request.Input==OnlineInput.Keyboard && request.PadSlot.HasValue) ||
                    !string.IsNullOrEmpty(request.Endpoint) || !string.IsNullOrEmpty(request.RoomCode))
                    throw new RequestError("호스트 입력 장치와 1~65535 사이의 포트를 확인하세요.");
                json.Add("port", request.Port.Value);
                if(request.PrivateAgain){if(!Code.IsMatch(request.NextKey??"")) throw new RequestError("session");json.Add("code",request.NextKey);}
                start.Arguments = "--no-addons --no-global-search-paths live.cjs host --launcher --dx11" + (loopback ? " --bind=127.0.0.1" : "");
            }
            else if (request.Role == OnlineRole.Join)
            {
                string endpoint = (request.Endpoint ?? "").Trim();
                var parts = endpoint.Split(':');
                int port;
                if (request.Port.HasValue || parts.Length != 2 || !IsIpv4(parts[0]) ||
                    parts[0] == "0.0.0.0" || (loopback && parts[0] != "127.0.0.1") ||
                    !Regex.IsMatch(parts[1], @"\A[0-9]{1,5}\z") ||
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out port) ||
                    port < 1 || port > 65535 || !Code.IsMatch(request.RoomCode ?? ""))
                    throw new RequestError("참가에는 호스트 IPv4:포트와 UUID 형식의 방 코드가 필요합니다.");
                json.Add("endpoint", endpoint);
                json.Add("code", request.RoomCode);
                if (request.Input == OnlineInput.Keyboard && !request.PadSlot.HasValue)
                    json.Add("input", "keyboard");
                else if (request.Input == OnlineInput.WinMM && (!request.PadSlot.HasValue || request.PadSlot.Value >= 0))
                {
                    if (request.PadSlot.HasValue) json.Add("slot", request.PadSlot.Value);
                }
                else throw new RequestError("참가 입력 장치와 패드 슬롯을 확인하세요.");
                start.Arguments = "--no-addons --no-global-search-paths live.cjs join --launcher --dx11";
            }
            else throw new RequestError("온라인 역할을 확인하세요.");
            return new Launch { StartInfo = start, Role = request.Role,
#if VS_MODES
                Mode = request.VsMode, Rules = request.Rules == null ? null : (int[])request.Rules.Clone(),
#endif
                LocalOptions = request.LocalOptions == null ? null : (int[])request.LocalOptions.Clone(),
                Json = new JavaScriptSerializer().Serialize(json) };
        }

        private static string AbsolutePath(string value)
        {
            if (string.IsNullOrEmpty(value) || !Regex.IsMatch(value, @"\A(?:[A-Za-z]:[\\/]|\\\\[^\\]+\\[^\\]+)"))
                throw new RequestError("Node, 온라인 설치 폴더, 대전 ISO에는 절대 경로를 사용하세요.");
            return Path.GetFullPath(value);
        }

#if VS_MODES
        private static bool SupportsModes(string directory)
        {
            const string contract = "pad60-v1/vs-room-v1.cjs";
            var manifest = Path.Combine(directory,"manifest.json");
            if (!File.Exists(Path.Combine(directory,contract)) || !File.Exists(manifest)) return false;
            try
            {
                var data = new JavaScriptSerializer().DeserializeObject(File.ReadAllText(manifest)) as Dictionary<string,object>;
                object value;
                if (data == null || !data.TryGetValue("files",out value)) return false;
                var files = value as Dictionary<string,object>;
                return files != null && files.TryGetValue(contract,out value) &&
                    Regex.IsMatch(value as string ?? "", @"\A[a-f0-9]{64}\z");
            }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
        }
#endif

        private static void RequireFile(string path, string message)
        {
            if (!File.Exists(path)) throw new RequestError(message);
        }

        private static bool IsIpv4(string address)
        {
            return address.Split('.').Length == 4 && address.Split('.').All(part =>
                Regex.IsMatch(part, @"\A(?:0|[1-9][0-9]{0,2})\z") && int.Parse(part, CultureInfo.InvariantCulture) <= 255);
        }

        private static OnlineResult Run(Launch launch, IProgress<OnlineEvent> events, CancellationToken cancellation)
        {
            if (cancellation.IsCancellationRequested)
                return Result(OnlineOutcome.Cancelled, null, "온라인 실행을 취소했습니다.");
            var output = new OnlineSessionOutput(launch.StartInfo.WorkingDirectory, launch.Role, events, launch.LocalOptions
#if VS_MODES
                , launch.Mode, launch.Rules
#endif
                );
            try
            {
                using (var runtime = QrEnvironment.LockNode(launch.StartInfo.FileName))
                {
                if (runtime == null) return Result(OnlineOutcome.Failed, "start", "Node 실행 파일과 Windows 실행 환경을 확인하세요.");
                if (cancellation.IsCancellationRequested) return Result(OnlineOutcome.Cancelled, null, "온라인 실행을 취소했습니다.");
                using (var job = new OnlineProcessJob())
                using (var process = new Process { StartInfo = launch.StartInfo })
                {
                    process.OutputDataReceived += (sender, args) => output.ReadStdout(args.Data);
                    process.ErrorDataReceived += (sender, args) => output.ReadStderr(args.Data);
                    if (!process.Start()) return Result(OnlineOutcome.Failed, "start", "Node를 시작할 수 없습니다.");
                    try { job.Assign(process); }
                    catch (Win32Exception)
                    {
                        // Node is still waiting for stdin, so the core has not been invoked.
                        bool stopped;
                        try
                        {
                            if (!process.HasExited) process.Kill();
                            stopped = process.WaitForExit(5000);
                        }
                        catch (Win32Exception) { stopped = process.HasExited; }
                        return stopped
                            ? Result(OnlineOutcome.Failed, "start", "Node 프로세스를 작업에 연결하지 못했습니다.")
                            : Result(OnlineOutcome.CleanupUnconfirmed, "cleanup", "Node 종료를 확인하지 못했습니다.");
                    }
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    bool writeFailed = false;
                    if (!cancellation.IsCancellationRequested)
                    {
                        try
                        {
                            byte[] line = Encoding.UTF8.GetBytes(launch.Json + "\n");
                            using (var input = process.StandardInput.BaseStream)
                                input.Write(line, 0, line.Length);
                        }
                        catch (IOException) { writeFailed = true; }
                    }
                    while (!writeFailed && !cancellation.IsCancellationRequested
#if VS_MODES
                        && output.ProtocolFailure == null
#endif
                        && !process.WaitForExit(100)) { }
                    if (!job.StopAndConfirm() || !process.WaitForExit(5000))
                        {
                            var failure=output.UnconfirmedStop();
                            if(cancellation.IsCancellationRequested)output.NoteCancellation(false);
                            return failure;
                        }
                    process.WaitForExit(); // Join the asynchronous stdout and stderr readers.
                    if (cancellation.IsCancellationRequested)
                        return output.Finish(Result(OnlineOutcome.Cancelled, null, "온라인 실행을 취소했습니다."), process.ExitCode);
                    if (writeFailed && process.ExitCode == 0)
                        return output.Finish(Result(OnlineOutcome.Failed, "stdin", "Node에 실행 요청을 전달하지 못했습니다."), process.ExitCode);
#if TIMING_AUTO
                    var completed = output.Finish(null, process.ExitCode);
                    if (completed.Outcome == OnlineOutcome.Completed)
                        TimingQueue.Register(completed.ReportPath);
                    return completed;
#else
                    return output.Finish(null, process.ExitCode);
#endif
                }
                }
            }
            catch (Win32Exception)
            {
                return Result(OnlineOutcome.Failed, "start", "Node 실행 파일과 Windows 실행 환경을 확인하세요.");
            }
        }

        internal static OnlineResult Result(OnlineOutcome outcome, string kind, string message)
        {
            return new OnlineResult { Outcome = outcome, FailureKind = kind, Message = message };
        }
    }
}
