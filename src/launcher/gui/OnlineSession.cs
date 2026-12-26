using System;
using System.Threading;
using System.Threading.Tasks;

namespace KofXiOnline
{
    // P0 contract. This object is local to the launcher, never serialize it wholesale.
    internal enum OnlineRole { Host, Join }
    internal enum OnlineInput { Keyboard, WinMM }
#if VS_MODES
    // Phase 4 candidates only. Numeric game IDs belong to the core adapter.
    internal enum VsMode { Arcade, Team, Single }
    internal static class VsModeWire
    {
        internal static string Encode(VsMode mode)
        {
            switch (mode)
            {
                case VsMode.Arcade: return "arcade";
                case VsMode.Team: return "team";
                case VsMode.Single: return "single";
                default: throw new ArgumentOutOfRangeException("mode");
            }
        }

        internal static VsMode Decode(string value)
        {
            switch (value)
            {
                case "arcade": return VsMode.Arcade;
                case "team": return VsMode.Team;
                case "single": return VsMode.Single;
                default: throw new ArgumentException("Invalid vsMode");
            }
        }
    }
#endif
    internal sealed class OnlineRequest
    {
        internal string PipeName,NextKey;
        internal bool PrivateAgain;
#if VS_MODES
        public VsMode? VsMode { get; set; } // Required for Host, null for Join.
#endif
        public string NodePath { get; set; }
        public string InstallDirectory { get; set; }
        internal bool CompareOnly;
        public string NetplayIso { get; set; }
        public string HudPosition { get; set; }
        public OnlineRole Role { get; set; }
        public OnlineInput Input { get; set; }
        public int? PadSlot { get; set; }
        public string LocalMap { get; set; }
        public string PadId { get; set; }
        public int Deadzone { get; set; }
        public int[] LocalOptions { get; set; }
        public int[] Rules { get; set; }
        public string ApprovalFile { get; set; }
        public int? Port { get; set; }
        public string Endpoint { get; set; }
        public string RoomCode { get; set; } // Secret. Join only.
    }

    internal enum OnlineEventKind { Room, Connected, Network, Error, Rules, RulesAccepted, UdpQuality, EntryReady }
    internal sealed class OnlineEvent
    {
        internal string DisplayCode;
#if VS_MODES
        public VsMode? VsMode { get; set; } // Rules and RulesAccepted only.
#endif
        public OnlineEventKind Kind { get; set; }
        public int? LoadType { get; set; }
        public int[] Rules { get; set; }
        public string Physical { get; set; }
        public string RoomCode { get; set; } // Secret. Room only.
        public int? Port { get; set; }
        public int QualityGame, QualityReplies, QualityMedianUs, QualitySpreadUs;
        public double? RttMs { get; set; }
        public int? DelayFrames { get; set; }
        public int? WindowFrames { get; set; }
        public bool? FixedDelay { get; set; }
        public string Message { get; set; }
    }

    internal enum OnlineOutcome { Completed, Cancelled, Failed, CleanupUnconfirmed }
    internal sealed class OnlineResult
    {
        public OnlineOutcome Outcome { get; set; }
        public int? ExitCode { get; set; }
        public int? FailureGame { get; set; }
        public int? FailureFrame { get; set; }
        public int? LastFrame { get; set; }
        public string ReportPath { get; set; }
        public string FirstIssue { get; set; }
        public string FailureKind { get; set; }
        public string Message { get; set; }
    }

    internal interface IOnlineSession
    {
        Task<OnlineResult> RunAsync(OnlineRequest request, IProgress<OnlineEvent> events,
            CancellationToken cancellation);
    }
}
