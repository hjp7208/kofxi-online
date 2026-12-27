using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

internal sealed class MenuRenderer : IDisposable
{
    const string Lib = "SDL2.dll";
    const CallingConvention C = CallingConvention.Cdecl;
    [StructLayout(LayoutKind.Sequential)]
    struct Rect
    {
        public int x,y,w,h;
        public Rect(int x,int y,int w,int h) { this.x=x; this.y=y; this.w=w; this.h=h; }
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Center { public int x,y; }
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_InitSubSystem(uint flags);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_QuitSubSystem(uint flags);
    [DllImport(Lib,CallingConvention=C)] static extern IntPtr SDL_CreateWindowFrom(IntPtr handle);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_DestroyWindow(IntPtr win);
    [DllImport(Lib,CallingConvention=C)] static extern IntPtr SDL_CreateRenderer(IntPtr win,int index,uint flags);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_DestroyRenderer(IntPtr renderer);
    [DllImport(Lib,CallingConvention=C)] static extern IntPtr SDL_CreateTexture(IntPtr renderer,uint format,int access,int w,int h);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_DestroyTexture(IntPtr texture);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_SetTextureBlendMode(IntPtr texture,int mode);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_SetTextureScaleMode(IntPtr texture,int mode);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_UpdateTexture(IntPtr texture,IntPtr rect,IntPtr pixels,int pitch);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderCopy(IntPtr r,IntPtr t,ref Rect source,ref Rect dest);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderCopyEx(IntPtr r,IntPtr t,ref Rect source,ref Rect dest,double angle,ref Center center,int flip);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_SetRenderDrawColor(IntPtr r,byte red,byte green,byte blue,byte alpha);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderClear(IntPtr r);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderFillRect(IntPtr r,ref Rect rect);
    [DllImport(Lib,CallingConvention=C)] static extern void SDL_RenderPresent(IntPtr r);
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderSetLogicalSize(IntPtr r,int width,int height);
    [DllImport(Lib,CallingConvention=C)] static extern IntPtr SDL_GetError();

    [DllImport(Lib,CallingConvention=C)] static extern int SDL_RenderSetClipRect(IntPtr renderer,ref Rect rect);
    [DllImport(Lib,CallingConvention=C,EntryPoint="SDL_RenderSetClipRect")] static extern int ClearClip(IntPtr renderer,IntPtr rect);
    IntPtr window, renderer, icon;
    IntPtr sceneTexture;
    readonly IntPtr[] overlays = new IntPtr[6];
    bool initialized;
    static int nextRenderer;
    internal readonly int Generation=System.Threading.Interlocked.Increment(ref nextRenderer);
    internal int Revision, Issued, Released, Changing=-1;
    internal readonly int[] Slots=new int[6];
    internal static void Check(int result,string api)
    {
        if (result<0) {
            var error=new InvalidOperationException(Marshal.PtrToStringAnsi(SDL_GetError()));
            try { error.Data["kxi.sdl"]=api; } catch(Exception) {}
            throw error;
        }
    }
    internal static IntPtr Require(IntPtr ptr,string api) { if (ptr==IntPtr.Zero) Check(-1,api); return ptr; }
    public void Initialize(IntPtr handle,DiscBackground scene,Bitmap symbol,Func<int,Bitmap> makeOverlay)
    {
        Check(SDL_InitSubSystem(0x20),"SDL_InitSubSystem");
        initialized=true;
        window=Require(SDL_CreateWindowFrom(handle),"SDL_CreateWindowFrom");
        renderer=Require(SDL_CreateRenderer(window,-1,2),"SDL_CreateRenderer"); // hardware accelerated
        Check(SDL_RenderSetLogicalSize(renderer,640,480),"SDL_RenderSetLogicalSize");
        sceneTexture=scene.Upload(renderer);
        icon=Upload(renderer,symbol);
        RefreshOverlays(makeOverlay);
    }
    internal void RefreshOverlays(Func<int,Bitmap> makeOverlay)
    {
        Revision++;
        for(int i=0;i<overlays.Length;i++) if(overlays[i]!=IntPtr.Zero) {
            Changing=i;
            SDL_DestroyTexture(overlays[i]);
            Released++; Slots[i]=0;
        }
        for(int i=0;i<overlays.Length;i++)
            {
                Changing=i;
                using(var layer=makeOverlay(i)) overlays[i]=Upload(renderer,layer);
                Slots[i]=++Issued;
            }
        Changing=-1;
    }
    internal void RefreshSubmenu(Func<int,Bitmap> makeOverlay)
    {
        Revision++; Changing=5;
        using(var layer=makeOverlay(5))
        {
            IntPtr next=Upload(renderer,layer);
            SDL_DestroyTexture(overlays[5]);
            overlays[5]=next;
            Released++; Slots[5]=++Issued; Changing=-1;
        }
    }
    internal static IntPtr Upload(IntPtr renderer,Bitmap bitmap,int scaleMode=1)
    {
        IntPtr texture=Require(SDL_CreateTexture(renderer,0x16362004,0,bitmap.Width,bitmap.Height),"SDL_CreateTexture"); // ARGB8888
        var bits=bitmap.LockBits(new Rectangle(0,0,bitmap.Width,bitmap.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
        try {
            Check(SDL_UpdateTexture(texture,IntPtr.Zero,bits.Scan0,bits.Stride),"SDL_UpdateTexture");
            Check(SDL_SetTextureBlendMode(texture,1),"SDL_SetTextureBlendMode");
            Check(SDL_SetTextureScaleMode(texture,scaleMode),"SDL_SetTextureScaleMode");
        }
        catch { SDL_DestroyTexture(texture); throw; }
        finally { bitmap.UnlockBits(bits); }
        return texture;
    }
    internal static IntPtr CreateFieldTexture(IntPtr renderer)
    {
        return Require(SDL_CreateTexture(renderer,0x16362004,1,640,480),"SDL_CreateTexture");
    }
    internal static void CopyField(IntPtr renderer,IntPtr texture,int[] pixels)
    {
        var pin=GCHandle.Alloc(pixels,GCHandleType.Pinned);
        try { Check(SDL_UpdateTexture(texture,IntPtr.Zero,pin.AddrOfPinnedObject(),640*4),"SDL_UpdateTexture"); }
        finally { pin.Free(); }
        var field=new Rect(47,47,546,386);
        Check(SDL_RenderCopy(renderer,texture,ref field,ref field),"SDL_RenderCopy");
    }
    internal static void Field(IntPtr renderer,DiscBackground scene,IntPtr texture)
    {
        var border=new Rect(44,44,552,392);
        var field=new Rect(47,47,546,386);
        SDL_SetRenderDrawColor(renderer,246,193,0,255);
        SDL_RenderFillRect(renderer,ref border);
        SDL_SetRenderDrawColor(renderer,255,255,255,255);
        SDL_RenderFillRect(renderer,ref field);
        Check(SDL_RenderSetClipRect(renderer,ref field),"SDL_RenderSetClipRect");
        try { scene.Draw(renderer,texture); } finally { ClearClip(renderer,IntPtr.Zero); }
    }
    [DllImport(Lib,CallingConvention=C)] static extern int SDL_SetTextureAlphaMod(IntPtr texture,byte alpha);
    public void Draw(DiscBackground scene,int selected,double angle,Size size,float reveal)
    {
        if (size.Width<=0 || size.Height<=0) return;
        SDL_SetRenderDrawColor(renderer,18,19,22,255);
        SDL_RenderClear(renderer);
        var full=new Rect(0,0,640,480);
        SDL_SetRenderDrawColor(renderer,255,255,255,255);
        SDL_RenderFillRect(renderer,ref full);
        var rim=new Rect(22,22,596,436);
        SDL_SetRenderDrawColor(renderer,129,177,133,255);
        SDL_RenderFillRect(renderer,ref rim);
        Field(renderer,scene,sceneTexture);
        var source=new Rect(0,0,212,212);
        var destination=new Rect(425,16,212,212);
        var pivot=new Center { x=105,y=98 };
        Check(SDL_RenderCopyEx(renderer,icon,ref source,ref destination,angle%360,ref pivot,0),"SDL_RenderCopyEx");
        Check(SDL_SetTextureAlphaMod(overlays[selected],(byte)Math.Round(255*reveal)),"SDL_SetTextureAlphaMod");
        Check(SDL_RenderCopy(renderer,overlays[selected],ref full,ref full),"SDL_RenderCopy");
        SDL_RenderPresent(renderer);
    }
    public void Dispose()
    {
        if (renderer!=IntPtr.Zero) SDL_DestroyRenderer(renderer); // also releases textures
        if (window!=IntPtr.Zero) SDL_DestroyWindow(window);
        if (initialized) SDL_QuitSubSystem(0x20);
        renderer=window=IntPtr.Zero;
        initialized=false;
    }
}
