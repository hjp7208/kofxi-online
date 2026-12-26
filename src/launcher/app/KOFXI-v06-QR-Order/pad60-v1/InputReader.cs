namespace KofXiOnline
{
    // This class and InputState.cs are compiled together by the private QR reader.
    public sealed class PersonalReader
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern System.IntPtr GetForegroundWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(System.IntPtr window,out uint owner);
        readonly InputMap map;
        readonly int slot,zone,pid;
        readonly string id;
        readonly bool battle;
        ControllerInfo pad;
        readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
        long scan;
        bool recovering, multiple;
        internal void Select(System.Collections.Generic.List<ControllerInfo> devices)
        {
            var matches=devices.FindAll(c=>!string.IsNullOrEmpty(id) && c.Id==id);
            int expected=pad==null?slot:pad.Slot;
            var exact=matches.Find(c=>c.Slot==expected);
            if(matches.Count>1)multiple=true;
            if(exact==null || recovering)
            {
                recovering=true;
                pad=matches.Count==1 && (!multiple || exact!=null) ? matches[0] : null;
            }
            else pad=exact;
        }
        internal int Recover(int mask)
        {
            if(mask<0){recovering=true;pad=null;return -1;}
            if(!recovering)return mask;
            if(mask!=0)return -1;
            recovering=false;
            return 0;
        }
        internal int ActiveSlot {get{return pad==null?-1:pad.Slot;}}

        public PersonalReader(string saved,int slot,string id,int zone,int pid,bool battle)
        {
            this.slot=slot;this.zone=zone;this.pid=pid;this.id=id;this.battle=battle;
            map=new InputMap(saved,slot>=0);
            if(slot< -1 || slot>15 || zone<0 || zone>100 || pid<=0 ||
                saved!=map.Serialize() || map.HasCommand) throw new System.ArgumentException("Invalid input settings");
        }

        public int Read()
        {
            if(slot<0)
            {
                uint owner;
                var window=GetForegroundWindow();
                GetWindowThreadProcessId(window,out owner);
                if(owner!=pid)return 0;
                int value=map.OnlineMask(map.Held(InputPreview.KeyHeld),battle);
                return GetForegroundWindow()==window ? value : 0;
            }
            if(clock.ElapsedMilliseconds>=scan)
            {
                scan=clock.ElapsedMilliseconds+750;
                Select(InputPreview.Controllers("Controller"));
            }
            if(pad==null)return -1;
            System.Drawing.PointF? point;
            var bits=InputPreview.Pad(pad,zone,out point);
            if(!bits.HasValue)return Recover(-1);
            // Also gate physical buttons which do not produce a menu action.
            if(recovering && bits.Value!=0)return -1;
            return Recover(map.OnlineMask(map.Held(code=>(bits.Value & (1UL<<(code-1)))!=0),battle));
        }
    }
}
