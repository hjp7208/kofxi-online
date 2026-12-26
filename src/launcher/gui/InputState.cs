using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace KofXiOnline
{
    internal sealed class ControllerInfo
    {
        internal readonly int Slot;
        internal readonly string Id;
        internal readonly string Name;
        internal string DisplayName;
        internal uint XMin, XMax, YMin, YMax;

        internal ControllerInfo(int slot, string id, string name)
        {
            Slot = slot;
            Id = id;
            Name = DisplayName = name;
        }

        public override string ToString() { return DisplayName; }

        internal static int Choose(IList<ControllerInfo> devices, string id, int slot)
        {
            if (String.IsNullOrEmpty(id)) return Xbox.First(devices);
            int match = -1;
            for (int i = 0; i < devices.Count; i++)
            {
                if (!String.Equals(devices[i].Id, id, StringComparison.OrdinalIgnoreCase)) continue;
                if (devices[i].Slot == slot) return i;
                if (match != -1) match = -2;
                else match = i;
            }
            return match < 0 ? -1 : match;
        }
    }

    internal static class InputPreview
    {
        private const string RegistrySettings = @"System\CurrentControlSet\Control\MediaResources\Joystick\";
        private const string RegistryOem = @"System\CurrentControlSet\Control\MediaProperties\PrivateProperties\Joystick\OEM\";

        [StructLayout(LayoutKind.Sequential)]
        private struct JoyState
        {
            public uint Size, Flags, X, Y, Z, R, U, V, Buttons, Number, Pov, Reserved1, Reserved2;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct JoyCaps
        {
            public ushort Manufacturer, Product;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            public uint XMin, XMax, YMin, YMax, ZMin, ZMax, ButtonCount, PeriodMin, PeriodMax;
            public uint RMin, RMax, UMin, UMax, VMin, VMax, Caps, MaxAxes, Axes, MaxButtons;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string RegistryKey;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string OemDriver;
        }

        [DllImport("winmm.dll", EntryPoint = "joyGetDevCapsW", ExactSpelling = true)]
        private static extern uint joyGetDevCaps(UIntPtr slot, out JoyCaps caps, uint size);

        [DllImport("winmm.dll")]
        private static extern uint joyGetNumDevs();

        [DllImport("winmm.dll")]
        private static extern uint joyGetPosEx(uint slot, ref JoyState state);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int key);

        private static readonly uint[] Directions = { 1, 9, 8, 10, 2, 6, 4, 5 };

        internal static bool KeyHeld(int key) { return GetAsyncKeyState(key) < 0; }

        static float AxisPercent(uint value,uint min,uint max)
        {
            if(max<=min || value<min || value>max) return 0;
            // Both midpoint codes are neutral on odd ranges, even at 0%.
            long offset=2L*(value-min)-(max-min);
            return Math.Abs(offset)<=1 ? 0 : (float)(offset*100.0/(max-min));
        }

        internal static PointF Position(ControllerInfo pad,uint x,uint y)
        {
            return new PointF(AxisPercent(x,pad.XMin,pad.XMax),AxisPercent(y,pad.YMin,pad.YMax));
        }

        internal static uint StickBits(PointF point,int deadzone)
        {
            double x=point.X,y=point.Y;
            double squared=x*x+y*y;
            if(squared==0 || squared<deadzone*deadzone) return 0;
            // WinMM Y grows downwards. Octant 0 is up, 1 is up-right.
            int sector=(int)Math.Floor(Math.Atan2(x,-y)*4/Math.PI+0.5);
            return Directions[sector & 7];
        }

        internal static ulong PadBits(ControllerInfo pad,uint x,uint y,uint pov,uint buttons,int deadzone)
        {
            return PadBits(Position(pad,x,y),pov,buttons,deadzone);
        }

        internal static uint MergeDirections(uint hat,uint stick)
        {
            uint bits=(hat|stick)&15u;
            if((bits&3)==3)bits&=~3u;
            if((bits&12)==12)bits&=~12u;
            return bits;
        }

        static ulong PadBits(PointF point,uint pov,uint buttons,int deadzone)
        {
            // Keep existing 33..36 bindings for both the hat and the left stick.
            uint direction=pov>=36000 ? 0 : Directions[((pov+2250)/4500)%8];
            direction = MergeDirections(direction,StickBits(point,deadzone));
            return ((ulong)direction<<32) | buttons;
        }

        internal static ulong? Pad(ControllerInfo pad,int deadzone,out PointF? position)
        {
            position=null;
            if(Xbox.Is(pad))return Xbox.Poll(pad.Slot,deadzone,out position);
            // JOY_RETURNX | JOY_RETURNY | JOY_RETURNPOV | JOY_RETURNBUTTONS
            var state = new JoyState { Size = (uint)Marshal.SizeOf(typeof(JoyState)), Flags = 0xC3, Pov=65535 };
            if (joyGetPosEx((uint)pad.Slot, ref state) != 0) return null;
            position=Position(pad,state.X,state.Y);
            return PadBits(position.Value,state.Pov,state.Buttons,deadzone);
        }

        private static string RegistryString(RegistryKey root, string key, string value)
        {
            try
            {
                using (var found = root.OpenSubKey(key))
                    return found == null ? null : found.GetValue(value) as string;
            }
            catch (Exception error)
            {
                if (error is IOException || error is UnauthorizedAccessException ||
                    error is System.Security.SecurityException) return null;
                throw;
            }
        }

        internal static List<ControllerInfo> Controllers(string fallbackName)
        {
            var devices = new List<ControllerInfo>();
            Xbox.Scan(devices);
            for (uint slot = 0, count = Math.Min(16u, joyGetNumDevs()); slot < count; slot++)
            {
                var probe=new JoyState { Size=(uint)Marshal.SizeOf(typeof(JoyState)), Flags=0x80 };
                if(joyGetPosEx(slot,ref probe)!=0) continue;
                JoyCaps caps;
                if (joyGetDevCaps(new UIntPtr(slot), out caps, (uint)Marshal.SizeOf(typeof(JoyCaps))) != 0)
                    caps = default(JoyCaps);
                string oem = String.IsNullOrEmpty(caps.RegistryKey) ? null :
                    RegistryString(Registry.CurrentUser, RegistrySettings + caps.RegistryKey + @"\CurrentJoystickSettings",
                        "Joystick" + (slot + 1) + "OEMName");
                string name = String.IsNullOrEmpty(oem) ? null :
                    RegistryString(Registry.CurrentUser, RegistryOem + oem, "OEMName") ??
                    RegistryString(Registry.LocalMachine, RegistryOem + oem, "OEMName");
                if (String.IsNullOrWhiteSpace(name)) name = caps.Name;
                if (String.IsNullOrWhiteSpace(name)) name = fallbackName;
                string id = String.IsNullOrEmpty(oem) ? caps.Manufacturer + ":" + caps.Product + ":" + name : oem;
                devices.Add(new ControllerInfo((int)slot, id, name+" [WinMM]") {
                    XMin=caps.XMin, XMax=caps.XMax, YMin=caps.YMin, YMax=caps.YMax });
            }
            foreach (var sameName in devices.GroupBy(controller => controller.Name, StringComparer.OrdinalIgnoreCase))
            {
                if (sameName.Count() < 2) continue;
                int number = 1;
                foreach (var controller in sameName) controller.DisplayName += " (" + number++ + ")";
            }
            return devices;
        }
    }

    internal sealed class InputMap
    {
        internal static readonly string[] Actions = { "↑", "↓", "←", "→", "LP", "LK", "SP", "SK", "SELECT", "START" };
        internal static readonly string[] ExtraActions = { "", "LP+LK", "LP+SP", "LK+SK", "SP+SK+BO", "SP+BO", "COMMAND", "Provoke", "BO" };
        internal static readonly string[] ShortcutButtons = { "L1", "R2", "L2", "R1" };
        private const string FormatPrefix = "ps2:";
        private const int ProvokeChoice = 7;
        internal readonly int[] Codes = new int[Actions.Length + ShortcutButtons.Length];
        internal readonly int[] Choices = { ProvokeChoice, 0, 0, 8 };
        // Keep old ps2: physical slots and append R1 only when changed.
        internal static int ChoiceFor(int slot) { return slot==10 ? 3 : slot-11; }

        internal InputMap(string saved, bool controller)
        {
            int[] defaults = controller ? new[] { 33, 34, 35, 36 } : new[] { 38, 40, 37, 39, 90, 88, 67, 86 };
            defaults.CopyTo(Codes, 0);
            bool usesPs2Actions = saved.StartsWith(FormatPrefix, StringComparison.Ordinal);
            string[] fields = (usesPs2Actions ? saved.Substring(FormatPrefix.Length) : saved).Split(',');
            bool hasFixedProvoke = fields.Length == Codes.Length + 2;
            if (!hasFixedProvoke && (!usesPs2Actions || (fields.Length != Codes.Length+3 && fields.Length != Codes.Length+4))) return;
            for (int i = 0; i < Codes.Length; i++)
            {
                int value;
                if (Int32.TryParse(fields[i], out value) && value >= 0 && value <= (controller ? 36 : 254)) Codes[i] = value;
            }
            int firstChoice = hasFixedProvoke ? 1 : 0;
            for (int i = firstChoice; i < fields.Length-Codes.Length+firstChoice; i++)
            {
                int value;
                if (!Int32.TryParse(fields[Codes.Length + i - firstChoice], out value)) continue;
                if (usesPs2Actions && value >= 0 && value < ExtraActions.Length)
                    Choices[i] = value;
                else if (!usesPs2Actions)
                {
                    // Keep equivalent assignments from the first launcher build.
                    Choices[i] = value == 1 || value == 2 ? value : value == 5 ? 3 : 0;
                    if (Choices[i] == 0) Codes[i+11] = 0;
                }
            }
        }

        internal string Serialize() { return FormatPrefix + String.Join(",", Codes) + "," + String.Join(",", Choices.Take(Choices[3]==8?3:4)); }

        // The QR protocol uses logical directions and six action bits.
        // START/SELECT and multi-button shortcuts cannot confirm menu choices.
        static readonly int[] Shortcuts={0,0x300,0x500,0xa00,0x1c00,0x1400,0,0x2000,0x1000};
        internal bool HasCommand
        {
            get { return Enumerable.Range(10,4).Any(i=>Choices[ChoiceFor(i)]==6 && Codes[i]!=0); }
        }

        internal int OnlineMask(int held,bool battle)
        {
            int mask=(held&15) | ((held&240)<<4) | (battle?0:((held&1024)<<2));
            // Menu only: retain the physical L1 slot independently of its battle shortcut.
            if(!battle && (held & (1<<11))!=0) mask|=0x2000;
            if(battle)
                for(int slot=10;slot<14;slot++)
                    if((held & (1<<slot))!=0) mask|=Shortcuts[Choices[ChoiceFor(slot)]];
            return mask;
        }

        internal int Held(Func<int, bool> isHeld)
        {
            int bits = 0;
            for (int i = 0; i < Codes.Length; i++)
                if (Codes[i] != 0 && isHeld(Codes[i]))
                    bits |= 1 << i;
            return bits;
        }
    }

}

namespace KofXiOnline
{
    // XInput has user indexes, not permanent device IDs. Never merge two providers.
    internal static class Xbox
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct State
        {
            internal uint Packet;
            internal ushort Buttons;
            internal byte Left, Right;
            internal short X,Y,RX,RY;
        }
        [DllImport("xinput1_4.dll",EntryPoint="XInputGetState")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        static extern uint GetState(uint index,out State state);
        [DllImport("xinput9_1_0.dll",EntryPoint="XInputGetState")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        static extern uint Legacy(uint index,out State state);
        static readonly int[] Masks={4096,8192,16384,32768,256,512,32,16,64,128};
        internal static readonly string[] Names={"","A","B","X","Y","LB","RB","View","Menu","LS","RS","LT","RT"};
        internal const string Recommended="ps2:33,34,35,36,3,1,4,2,7,8,6,5,12,11,7,2,3";
        static readonly int[] triggers=new int[4];
        static int provider;
        internal static string Id(int slot){return "xinput:"+slot;}
        internal static bool Is(ControllerInfo pad){return pad!=null && pad.Slot>=0 && pad.Slot<4 && pad.Id==Id(pad.Slot);}
        static bool Read(int slot,out State state)
        {
            state=new State();
            if(provider==0){
                try{return GetState((uint)slot,out state)==0;}
                catch(DllNotFoundException){provider=1;}
                catch(EntryPointNotFoundException){provider=1;}
            }
            if(provider==1){
                try{return Legacy((uint)slot,out state)==0;}
                catch(DllNotFoundException){provider=2;}
                catch(EntryPointNotFoundException){provider=2;}
            }
            return false;
        }
        internal static void Scan(List<ControllerInfo> pads)
        {
            for(int i=0;i<4;i++){
                State state;
                if(Read(i,out state))pads.Add(new ControllerInfo(i,Id(i),"Xbox / XInput "+(i+1)));
                else triggers[i]=0;
            }
        }
        static bool On(byte value,int before,int bit){return value>=30 || (value>20 && (before&bit)!=0);}
        static float Axis(short value){return value*100f/(value<0?32768:32767);}
        internal static ulong Decode(State state,int zone,ref int prior,out PointF? position)
        {
            var point=new PointF(Axis(state.X),-Axis(state.Y));
            position=point;
            prior=(On(state.Left,prior,1)?1:0)|(On(state.Right,prior,2)?2:0);
            uint buttons=(uint)prior<<10;
            for(int i=0;i<Masks.Length;i++)if((state.Buttons&Masks[i])!=0)buttons|=1u<<i;
            return buttons|((ulong)(InputPreview.MergeDirections((uint)(state.Buttons&15),InputPreview.StickBits(point,zone)))<<32);
        }
        internal static ulong? Poll(int slot,int zone,out PointF? position)
        {
            State state;
            if(Read(slot,out state))return Decode(state,zone,ref triggers[slot],out position);
            position=null;triggers[slot]=0;return null;
        }
        internal static int First(IList<ControllerInfo> devices)
        {
            if(devices.Count==1)return 0;
            // A single Xbox is commonly listed by both APIs. Retain the legacy
            // listing for saved WinMM bindings, prefer native only on first use.
            int index=-1;
            for(int i=0;i<devices.Count;i++){
                var d=devices[i];
                if(Is(d)){if(index>=0)return -1;index=i;}
                else if(d.Name.IndexOf("Xbox",StringComparison.OrdinalIgnoreCase)<0 &&
                    d.Name.IndexOf("XInput",StringComparison.OrdinalIgnoreCase)<0)return -1;
            }
            return index;
        }
    }
}
