using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// The two textures, model streams and animation tracks belong to KOF_BG01.BIN.
// The disc digest in the constructor pins the offsets to the supported revision.
internal sealed class DiscBackground : IDisposable
{
    readonly byte[] data;
    int I(int p) { return BitConverter.ToInt32(data,p); }
    int S(int p) { return BitConverter.ToUInt16(data,p); }
    float F(int p) { return BitConverter.ToSingle(data,p); }
    readonly int[] pixels=new int[640*480];

    [StructLayout(LayoutKind.Sequential)] struct Vertex { public float x,y; public uint rgba; public float u,v; }
    sealed class Mesh
    {
        public int node, opacity, texture;
        public Vertex[] vertices;
        public float[] x,y,z;
        public byte[] alpha;
    }
    readonly float focal,eyeX,eyeY,eyeZ,pitchSin,pitchCos;
    // The Japanese ELF builds the screen distance with lui/ori before passing
    // it to the projection setup. Read the constant, never execute disc code.
    static float ReadFocal(string iso)
    {
        using(var disc=File.OpenRead(iso))
        using(var reader=new BinaryReader(disc))
        {
            disc.Position=1228545L*2048+0x20b370;
            uint upper=reader.ReadUInt32();
            reader.ReadUInt32();
            uint lower=reader.ReadUInt32();
            reader.ReadUInt32();
            if((upper>>16)!=0x3c02 || (lower>>16)!=0x3442 || reader.ReadUInt32()!=0x44826000)
                throw new InvalidDataException("Camera projection instructions differ in SLPS_256.60: "+iso);
            float distance=BitConverter.ToSingle(BitConverter.GetBytes((upper<<16)|(lower&65535)),0);
            if(!(distance>0 && distance<65536)) throw new InvalidDataException("Invalid camera distance: "+iso);
            return distance;
        }
    }
    readonly Mesh[] meshes;
    readonly int[][] textures = new int[2][];
    public int Number { get; private set; }
    const int settingsEntryFrames=100, settingsReturnFrames=118;
    int viewFrames=1;
    int viewStart;
    float viewFrom,viewTo;
    float ViewBlend()
    {
        float t=Math.Min(1,Math.Max(0,(Number-viewStart)/(float)viewFrames));
        return viewFrom+(viewTo-viewFrom)*t*t*(3-2*t);
    }
    public bool SubmenuView { get { return viewTo==1; } }
    public void SetSubmenuView(bool active)
    {
        float target=active ? 1 : 0;
        if(target==viewTo) return;
        viewFrom=ViewBlend();
        viewStart=Number;
        viewTo=target;
        int duration=target>viewFrom ? settingsEntryFrames : settingsReturnFrames;
        viewFrames=Math.Max(1,(int)Math.Round(duration*Math.Abs(viewTo-viewFrom)));
    }
    public void Advance() { Number++; }
    public void SetTime(long ticks)
    {
        Number=(int)(ticks*(60000.0/1001)/System.Diagnostics.Stopwatch.Frequency);
    }
    public DiscBackground(string iso)
    {
        data=DiscArt.ReadPacked(ref iso,"KOF_BG01.BIN","8b45bafca751b6e5e319e8747daf664ef6b469d985aaf44fc92c859072345dd3",253536,494768);
        focal=ReadFocal(iso);
        const int rig=276480, target=283280, eye=283680;
        float targetY=F(rig+212)+F(target+212), targetZ=F(rig+216)+F(target+216);
        eyeX=F(rig+208)+F(target+208)+F(eye+208);
        eyeY=targetY+F(eye+212);
        eyeZ=targetZ+F(eye+216);
        float dy=targetY-eyeY, dz=eyeZ-targetZ;
        float length=(float)Math.Sqrt(dy*dy+dz*dz);
        pitchSin=dy/length; pitchCos=dz/length;
        textures[0]=Texture(false);
        textures[1]=Texture(true);
        meshes=new Mesh[] {

            ReadMesh(39264,288484),ReadMesh(156544,323020),ReadMesh(148672,311252),
            ReadMesh(101664,0),ReadMesh(49472,0),
            ReadMesh(96480,300252),ReadMesh(169600,345788),ReadMesh(164416,334788),
            ReadMesh(199328,381428),ReadMesh(187056,369108),ReadMesh(174784,356788),
            ReadMesh(47152,0),ReadMesh(211616,0),
            ReadMesh(234368,0),ReadMesh(248272,0),ReadMesh(262176,0)
        };
    }
    int[] Texture(bool letters)
    {
        int[] pixels=new int[256*256];
        for(int i=0;i<pixels.Length;i++)
        {
            int index;
            if(letters) index=(data[0x70cb0+i/2] >> (4*(i%2))) & 15;
            else { int n=data[0x60cb0+i]; index=(n & ~24) | ((n&8)<<1) | ((n&16)>>1); }
            int p=(letters?0x60c30:0x60430)+4*index;
            int a=data[p+3];
            pixels[i]=(a<<24)|(data[p]<<16)|(data[p+1]<<8)|data[p+2];
        }
        return pixels;
    }
    Mesh ReadMesh(int node,int opacity)
    {
        int count=3*I(node+284);
        string material=System.Text.Encoding.ASCII.GetString(data,node+348,32).TrimEnd((char)0);
        int record=286644;
        while(record<288444 && System.Text.Encoding.ASCII.GetString(data,record,32).TrimEnd((char)0)!=material) record+=100;
        if(record>=288444) throw new InvalidDataException("Unknown material: "+material);
        int texture=I(record+96);
        if(texture<0 || texture>=textures.Length) throw new InvalidDataException("Unknown texture for "+material);
        var m=new Mesh { node=node,opacity=opacity==0?0:opacity+I(opacity+48),texture=texture,
            x=new float[count],y=new float[count],z=new float[count],alpha=new byte[count],vertices=new Vertex[count] };
        int positions=node+I(node+276),uvs=node+I(node+336),colors=node+I(node+344);
        for(int i=0;i<count;i++)
        {
            int p=positions+S(node+I(node+288)+2*i);
            int uv=uvs+16*S(node+I(node+292)+2*i);
            int c=colors+16*S(node+I(node+296)+2*i);
            m.x[i]=F(p); m.y[i]=F(p+4); m.z[i]=F(p+8);
            m.vertices[i].u=I(uv)/16f;
            m.vertices[i].v=I(uv+4)/16f;
            m.vertices[i].rgba=(uint)(I(c+8) | I(c+4)<<8 | I(c)<<16);
            m.alpha[i]=(byte)I(c+12);
        }
        return m;
    }
    [DllImport("MenuBlend.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern void draw_mesh([In,Out] int[] pixels,int[] texture,Vertex[] vertices,int count);
    public IntPtr Upload(IntPtr renderer) { return MenuRenderer.CreateFieldTexture(renderer); }
    int prepared=-1;
    void Render()
    {
        if(prepared==Number) return;
        for(int i=0;i<pixels.Length;i++) pixels[i]=-1;
        int frame=Number%2400;
        float view=ViewBlend();
        float parent=F(872+frame*16);
        foreach(Mesh m in meshes)
        {
            float opacity=m.opacity==0?1:Math.Max(0,Math.Min(1,F(m.opacity+4*frame)));
            if(opacity<=0) continue;
            int n=m.node,track=n+I(n+320)+16*(frame%I(n+308));
            float sx=F(n+176),sy=F(n+180),sz=F(n+184),angle=F(n+200);
            float tx=F(n+208),ty=F(n+212),tz=F(n+216);
            if(n==49472 || n==101664) { sx=F(track); sy=F(track+4); sz=F(track+8); }
            if(n<211616) { angle+=parent; tx+=F(464+208); ty+=F(464+212); tz+=F(464+216); }
            else if(n==211616) angle=F(track+8);
            else { tx=F(track); ty=F(track+4); tz=F(track+8); }
            tx+=F(64+208)-eyeX; ty+=F(64+212)-eyeY; tz+=F(64+216)-eyeZ;
            float cos=(float)Math.Cos(angle),sin=(float)Math.Sin(angle);
            for(int i=0;i<m.vertices.Length;i++)
            {
                float x=m.x[i]*sx,y=m.y[i]*sy;
                float worldX=tx+cos*x-sin*y, worldY=ty+sin*x+cos*y, worldZ=tz+sz*m.z[i];
                float scale=focal/(pitchSin*worldY-pitchCos*worldZ);
                // The 640x448 game surface is centered in the 640x480 menu.
                float px=320+scale*worldX, py=240-scale*(pitchCos*worldY+pitchSin*worldZ);
                // The launcher eases into an angled view of the moving disc.
                m.vertices[i].x=(float)Math.Floor((px-220*view)*16)/16;
                m.vertices[i].y=(float)Math.Floor((py+view*(209-.56f*(py-112)+.13f*(px-520)))*16)/16;
                m.vertices[i].rgba=(m.vertices[i].rgba & 0xffffffu) | ((uint)(m.alpha[i]*opacity)<<24);
            }
            draw_mesh(pixels,textures[m.texture],m.vertices,m.vertices.Length);
        }
        prepared=Number;
    }
    public void Draw(IntPtr renderer,IntPtr texture)
    {
        Render();
        MenuRenderer.CopyField(renderer,texture,pixels);
    }
    Bitmap image;
    public Bitmap Get()
    {
        Render();
        if(image==null) image=new Bitmap(640,480,PixelFormat.Format32bppArgb);
        var bits=image.LockBits(new Rectangle(0,0,640,480),ImageLockMode.WriteOnly,image.PixelFormat);
        try { Marshal.Copy(pixels,0,bits.Scan0,pixels.Length); } finally { image.UnlockBits(bits); }
        using(var g=Graphics.FromImage(image))
        using(var pen=new Pen(Color.FromArgb(246,193,0),3)) g.DrawRectangle(pen,45,45,549,389);
        return image;
    }
    public void Dispose() { if(image!=null) image.Dispose(); }
}