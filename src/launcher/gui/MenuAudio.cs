using System;
using System.IO;
using System.Runtime.InteropServices;

internal enum MenuCue { Move, Select, Cancel, Match }

internal sealed class MenuAudio : IDisposable
{
    [DllImport("winmm.dll",EntryPoint="PlaySoundW")]
    static extern bool PlaySound(IntPtr sound,IntPtr module,uint flags);
    [DllImport("winmm.dll")] static extern uint waveOutGetNumDevs();

    const string Lib="SDL2.dll";
    const CallingConvention C=CallingConvention.Cdecl;
    const uint Audio=0x10;
    [UnmanagedFunctionPointer(C)]
    delegate void Fill(IntPtr userdata,IntPtr buffer,int bytes);
    [StructLayout(LayoutKind.Sequential)]
    struct Spec
    {
        public int frequency;
        public ushort format;
        public byte channels,silence;
        public ushort frames,padding;
        public uint size;
        public IntPtr callback,userdata;
    }
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_InitSubSystem(uint flags);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_QuitSubSystem(uint flags);
    [DllImport(Lib,CallingConvention=C)] static extern uint SDL_OpenAudioDevice(IntPtr name,int capture,ref Spec desired,IntPtr obtained,int changes);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_PauseAudioDevice(uint id,int pause);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_GetAudioDeviceStatus(uint id);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_CloseAudioDevice(uint id);

    struct Voice { public short[] data; public int position,level; }
    readonly Voice[] voices=new Voice[12];
    readonly short[] output=new short[512];
    readonly Fill callback;
    uint device;
    bool initialized,usingFallback;
    readonly System.Diagnostics.Stopwatch retry=new System.Diagnostics.Stopwatch();
    public bool Unavailable { get; private set; }
    readonly IntPtr[,] sounds=new IntPtr[4,8];
    const int Rate=12000, OutputRate=48000;
    readonly short[][] samples;

    public MenuAudio(string iso)
    {
        // Japanese disc, common12.acx entries 34, 53 and 61 (move, accept, cancel).
        int[] offsets={710717568,710840640,710928880};
        int[] lengths={832,8896,4324};
        string[] hashes={
            "2fa0270cc37e6fa00a452398ab3740b2aa314d150ff51a0e93d7911ffa2bcec5",
            "f9a1532272606d48f75f9f0862575120baf3e88ecf1c8f57df6ac0e320418c7b",
            "502fd55e2f0e10aa2abceed63f0eb9440b1e4de8facd9a9d2008e099553c80ba"
        };
        samples=new short[offsets.Length+1][];
        using(var disc=File.OpenRead(iso))
        using(var reader=new BinaryReader(disc))
        using(var sha=System.Security.Cryptography.SHA256.Create())
        {
            for(int i=0;i<offsets.Length;i++)
            {
                disc.Position=offsets[i];
                byte[] adx=reader.ReadBytes(lengths[i]);
                string hash=BitConverter.ToString(sha.ComputeHash(adx)).Replace("-","");
                if(!String.Equals(hash,hashes[i],StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Menu sound differs in "+iso);
                samples[i]=Resample(DecodeAdx(adx));
            }
            try { samples[3]=MatchMix(disc); }
            catch(IOException) { samples[3]=null; }
        }
        callback=Mix;
    }

    // Verified ISO common.acx S58 and S61. No external recordings are loaded.
    static short[] Effect(Stream disc,int offset,int bytes,int count,string digest)
    {
        if(offset > disc.Length-bytes)return null;
        disc.Position=offset;
        byte[] data=new byte[bytes];
        for(int pos=0;pos<bytes;){
            int n=disc.Read(data,pos,bytes-pos);
            if(n<=0)return null;
            pos+=n;
        }
        using(var sha=System.Security.Cryptography.SHA256.Create())
            if(BitConverter.ToString(sha.ComputeHash(data)).Replace("-","")!=digest)return null;
        short[] a=DecodeAdx(data,24000);
        if(a.Length!=count)return null;
        var b=new short[2*a.Length];
        for(int i=0;i<a.Length;i++){
            b[2*i]=a[i];
            b[2*i+1]=(short)((a[i]+a[Math.Min(i+1,a.Length-1)])/2);
        }
        return b;
    }

    static short[] MatchMix(Stream disc)
    {
        var announcement=ReadAnnouncement(disc,ApprovedOffset,ApprovedLength,ApprovedHash);
        if(announcement==null || announcement.Length!=85310)return null;
        var first=Effect(disc,710403732,42250,75005,"514B725B4DBED6E3001B7C1831226CA3517BEFFB01AB4F6B200738168C55C98F");
        var second=Effect(disc,710484280,36994,65637,"817460B3D86C80E49611508D302319301C06AC6EEF4C03B43A2F1533394AD103");
        if(first==null || second==null)return null;
        // Absolute starts in 48 kHz samples. Voice capped at 20% before user level.
        const int secondAt=15360, voiceAt=73727;
        short[] mix=new short[Math.Max(first.Length,Math.Max(secondAt+second.Length,voiceAt+announcement.Length))];
        for(int i=0;i<mix.Length;i++){
            double sum=i<first.Length ? first[i]*0.2256 : 0;
            if(i>=secondAt && i-secondAt<second.Length)sum+=second[i-secondAt]*0.2678;
            if(i>=voiceAt && i-voiceAt<announcement.Length)sum+=announcement[i-voiceAt];
            mix[i]=(short)Math.Round(sum*0.20);
        }
        return mix;
    }

    // User-confirmed preview 01. ANA_DEMO[0] equals ANA_GAME[0]; read once.
    static readonly string ApprovedHash = "AB930A0521084648B42FACC77B34185B3521E370D493E48C1EC611ED96DA3C1B";
    static readonly int ApprovedOffset = 708810824, ApprovedLength = 48046;

    static short[] ReadAnnouncement(Stream disc, int offset, int length, string digest)
    {
        if (digest == null || digest.Length != 64 || offset < 1 || length < 94 ||
            length > 160000 || offset > disc.Length - length) return null;
        disc.Position = offset;
        var data = new byte[length];
        for (int used=0; used<length; )
        {
            int n=disc.Read(data,used,length-used);
            if(n<=0) return null;
            used+=n;
        }
        using(var sha=System.Security.Cryptography.SHA256.Create())
            if(BitConverter.ToString(sha.ComputeHash(data)).Replace("-","")!=digest) return null;
        if(Big16(data,0)!=0x8000 || Big16(data,2)!=36 || data[4]!=3 ||
            data[5]!=18 || data[6]!=4 || data[7]!=2 || Big16(data,8)!=0 ||
            Big16(data,10)!=24000 || Big16(data,16)!=500 || Big16(data,18)!=0x0400 ||
            System.Text.Encoding.ASCII.GetString(data,34,6)!="(c)CRI") return null;
        int nSamples=(Big16(data,12)<<16)|Big16(data,14);
        if(nSamples<1 || nSamples>120000 || 58+36*((nSamples+31)/32)!=length) return null;
        var mixed=new int[nSamples];
        for(int ch=0;ch<2;ch++)
        {
            // Use the same ADX v4 decoder as the three menu sounds.
            var mono=new byte[40+18*((nSamples+31)/32)];
            Buffer.BlockCopy(data,0,mono,0,40);
            mono[7]=1;
            Buffer.BlockCopy(data,24+ch*4,mono,24,4);
            for(int pos=40;pos<mono.Length;pos+=18)
                Buffer.BlockCopy(data,40+(pos-40)*2+ch*18,mono,pos,18);
            var channel=DecodeAdx(mono,24000);
            for(int j=0;j<nSamples;j++) mixed[j]+=channel[j];
        }
        var output=new short[nSamples*2];
        for(int j=0;j<nSamples;j++)
        {

            output[2*j]=(short)(mixed[j]/2);
            output[2*j+1]=(short)((mixed[j]+mixed[Math.Min(j+1,nSamples-1)])/4);
        }
        return output;
    }

    public void Announce(float gain)
    {
        if(samples[3]==null || !(gain>0 && gain<=0.176f)) return;
        Play(MenuCue.Match,(int)Math.Round(gain*40));
    }

    static short[] Resample(short[] source)
    {
        const int factor=OutputRate/Rate;
        var result=new short[source.Length*factor];
        for(int i=0;i<source.Length;i++)
        {
            int a=source[i], b=i+1<source.Length ? source[i+1] : 0;
            for(int j=0;j<factor;j++) result[i*factor+j]=(short)(a+(b-a)*j/factor);
        }
        return result;
    }

    // Mix into a reusable buffer. Never call SDL while holding the voice lock.
    void Mix(IntPtr unused,IntPtr buffer,int bytes)
    {
        for(int offset=0;offset<bytes;offset+=output.Length*2)
        {
            int count=Math.Min(output.Length,(bytes-offset)/2);
            lock(voices)
            {
                for(int i=0;i<count;i++)
                {
                    int sum=0;
                    for(int j=0;j<voices.Length;j++)
                    {
                        var data=voices[j].data;
                        if(data==null) continue;
                        sum+=data[voices[j].position++]*voices[j].level;
                        if(voices[j].position==data.Length) voices[j].data=null;
                    }
                    output[i]=(short)Math.Min(short.MaxValue,Math.Max(short.MinValue,sum/7));
                }
            }
            Marshal.Copy(output,0,IntPtr.Add(buffer,offset),count);
        }
    }

    bool Ready()
    {
        if(device!=0 && SDL_GetAudioDeviceStatus(device)==1) return true;
        if(device!=0) CloseDevice();
        if(retry.IsRunning && retry.ElapsedMilliseconds<5000) return false;
        try
        {
            if(SDL_InitSubSystem(Audio)!=0) return false;
            initialized=true;
            var spec=new Spec { frequency=OutputRate, format=0x8010, channels=1,
                frames=(ushort)output.Length, callback=Marshal.GetFunctionPointerForDelegate(callback) };
            device=SDL_OpenAudioDevice(IntPtr.Zero,0,ref spec,IntPtr.Zero,0);
            if(device!=0) return true;
        }
        catch(DllNotFoundException) {}
        catch(EntryPointNotFoundException) {}
        CloseDevice();
        retry.Restart();
        return false;
    }

    void CloseDevice()
    {
        if(device!=0) SDL_CloseAudioDevice(device);
        if(initialized) SDL_QuitSubSystem(Audio);
        initialized=false;
        device=0;
        Array.Clear(voices,0,voices.Length);
        GC.KeepAlive(callback);
    }

    static int Big16(byte[] b,int p) { return (b[p]<<8)|b[p+1]; }

    // CRI ADX v4, mono, 18-byte blocks and 4-bit signed residuals.
    static short[] DecodeAdx(byte[] data,int sampleRate=Rate)
    {
        int count=(Big16(data,12)<<16)|Big16(data,14);
        var pcm=new short[count];
        double a=Math.Sqrt(2)-Math.Cos(2*Math.PI*Big16(data,16)/sampleRate);
        double b=Math.Sqrt(2)-1;
        double c=(a-Math.Sqrt((a+b)*(a-b)))/b;
        int coef1=(int)(c*8192), coef2=(int)(-c*c*4096);
        int last=(short)Big16(data,24),prev=(short)Big16(data,26);
        int pos=0;
        for(int block=Big16(data,2)+4;pos<count;block+=18)
        {
            int scale=Big16(data,block)+1;
            for(int i=0;i<32 && pos<count;i++)
            {
                int packed=data[block+2+i/2];
                int delta=(i%2==0 ? packed>>4 : packed&15);
                if(delta>=8) delta-=16;
                int value=delta*scale+((coef1*last+coef2*prev)>>12);
                prev=last;
                last=Math.Max(short.MinValue,Math.Min(short.MaxValue,value));
                pcm[pos++]=(short)last;
            }
        }
        return pcm;
    }

    byte[] Wave(MenuCue cue,int level)
    {
        short[] pcm=samples[(int)cue];
        using(var stream=new MemoryStream())
        using(var writer=new BinaryWriter(stream))
        {
            writer.Write(0x46464952); writer.Write(36+pcm.Length*2); writer.Write(0x45564157);
            writer.Write(0x20746d66); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
            writer.Write(OutputRate); writer.Write(OutputRate*2); writer.Write((short)2); writer.Write((short)16);
            writer.Write(0x61746164); writer.Write(pcm.Length*2);
            foreach(short sample in pcm) writer.Write((short)(sample*level/7));
            return stream.ToArray();
        }
    }
    public void Play(MenuCue cue,int level,bool wait=false)
    {
        Unavailable=false;
        if(level<=0) return;
        if(level>7) level=3;
        // Avoid a blocking default-device search on machines with no audio endpoints.
        if(device==0 && waveOutGetNumDevs()==0 && String.IsNullOrEmpty(Environment.GetEnvironmentVariable("SDL_AUDIODRIVER")))
        {
            Unavailable=true;
            return;
        }
        int i=(int)cue;
        if(Ready())
        {
            lock(voices)
            {
                int slot=0;
                for(int j=0;j<voices.Length;j++)
                {
                    if(voices[j].data==null) { slot=j; break; }
                    if(voices[j].position>voices[slot].position) slot=j;
                }
                voices[slot]=new Voice { data=samples[i], level=level };
            }
            SDL_PauseAudioDevice(device,0);
            // Only the final EXIT cue must finish before the window is disposed.
            if(wait) System.Threading.Thread.Sleep(samples[i].Length*1000/OutputRate+60);
            return;
        }
        // Keep the Windows default output usable if SDL cannot open the device.
        usingFallback=true;
        if(sounds[i,level]==IntPtr.Zero)
        {
            byte[] bytes=Wave(cue,level);
            sounds[i,level]=Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes,0,sounds[i,level],bytes.Length);
        }
        Unavailable=!PlaySound(sounds[i,level],IntPtr.Zero,(cue==MenuCue.Match ? 7u : 6u)|(wait ? 0u : 1u));
    }

    public void Dispose()
    {
        CloseDevice();
        if(usingFallback) PlaySound(IntPtr.Zero,IntPtr.Zero,0);
        for(int i=0;i<sounds.GetLength(0);i++) for(int level=1;level<=7;level++)
        {
            Marshal.FreeHGlobal(sounds[i,level]);
            sounds[i,level]=IntPtr.Zero;
        }
    }
}
