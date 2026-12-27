using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows.Forms;
using KofXiOnline;
using System.Configuration;
using System.Linq;
using System.Xml;

internal static class DiscArt
{
    static bool Matches(byte[] data, string digest)
    {
        using (var sha = SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant() == digest;
    }

    internal static byte[] ReadPacked(ref string iso, string name, string digest, int sector, int size)
    {
        using (var disc = File.OpenRead(iso))
        using (var reader = new BinaryReader(disc))
        {
            disc.Position = (long)sector * 2048;
            byte[] data = reader.ReadBytes(size);
            if (!Matches(data, digest))
                throw new InvalidDataException("Select the original Japanese SLPS-25660 ISO. Cannot read " + name + " from " + iso);
            return data;
        }
    }

    internal static Bitmap Heading(Bitmap atlas,bool blank=false)
    {
        var image = new Bitmap(318,56);
        using (var g = Graphics.FromImage(image))
        {
            g.DrawImage(atlas,new Rectangle(0,0,54,56),new Rectangle(0,32,62,64),GraphicsUnit.Pixel);
            g.DrawImage(atlas,new Rectangle(53,0,225,56),new Rectangle(blank ? 6 : 0,192,blank ? 1 : 224,64),GraphicsUnit.Pixel);
            g.DrawImage(atlas,new Rectangle(277,0,41,56),new Rectangle(0,96,48,64),GraphicsUnit.Pixel);
        }
        return image;
    }

    internal static Bitmap Emblem(Bitmap atlas)
    {
        var image = new Bitmap(212,212);
        using (var g = Graphics.FromImage(image))
            g.DrawImage(atlas,new Rectangle(12,5,192,192),new Rectangle(64,0,192,192),GraphicsUnit.Pixel);
        image.RotateFlip(RotateFlipType.RotateNoneFlipX);
        return image;
    }
    static byte[] LoadResource(ref string iso, string name, string digest, int sector, int size, int decodedSize)
    {
        byte[] packed = ReadPacked(ref iso, name, digest, sector, size);
        var raw = new byte[decodedSize];
        int pos = 0;
        for (int i = 0; i < packed.Length; i++)
        {
            byte op = packed[i];
            if (op == 0xc0) break;
            if (op < 0xc0) raw[pos++] = op;
            else if (op == 0xc1) raw[pos++] = packed[++i];
            else
            {
                int distance = packed[++i];
                for (int j = 0; j < (op & 63); j++, pos++)
                    raw[pos] = raw[pos - distance];
            }
        }
        if (pos != raw.Length) throw new InvalidDataException("Incomplete menu resource: " + name);
        return raw;
    }

    internal static Bitmap Sprites(ref string iso)
    {
        const int pageSize = 1024 + 256 * 512;
        var raw = LoadResource(ref iso, "SPR00", "c0cb62636012dbe7e4e31a94ce6353781d6803d2caa8c804c1235bad3b243f6a",
            254648, 285067, 15 * pageSize);
        // The heading occupies page 0, and the main menu labels and both fills occupy page 1.
        const int width=7*256; // Includes the menu character grid on page 6.
        var sheet = new Bitmap(width, 512, PixelFormat.Format32bppArgb);
        int[] pixels = new int[width * 512];
        for (int page = 0; page < 7; page++)
        {
            int start = page * pageSize;
            for (int y = 0; y < 512; y++)
                for (int x = 0; x < 256; x++)
                {
                    int p = start + 4 * raw[start + 1024 + y * 256 + x];
                    int alpha = Math.Min(255, raw[p+3] * 4);
                    pixels[y*width + page*256 + x] = Color.FromArgb(alpha, raw[p], raw[p+1], raw[p+2]).ToArgb();
                }
        }
        var bits = sheet.LockBits(new Rectangle(0,0,width,512), ImageLockMode.WriteOnly, sheet.PixelFormat);
        try { Marshal.Copy(pixels, 0, bits.Scan0, pixels.Length); }
        finally { sheet.UnlockBits(bits); }
        return sheet;
    }
}

internal sealed class MenuPreview : Form
{
    static readonly string[] Items = { "NETPLAY", "SPECTATE", "OFFLINE", "SETTINGS", "EXIT" };
    readonly DiscBackground background;
    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint period);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint period);
    readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
    System.Threading.Thread pacing;
    volatile bool stopping;
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern Microsoft.Win32.SafeHandles.SafeWaitHandle CreateWaitableTimerEx(IntPtr attributes,string name,uint flags,uint access);
    [DllImport("kernel32.dll")] static extern bool SetWaitableTimer(Microsoft.Win32.SafeHandles.SafeWaitHandle handle,ref long dueTime,int period,IntPtr completion,IntPtr arg,bool resume);
    bool highResolutionClock;
    int paintPending;
    readonly System.Collections.Generic.Dictionary<string,Bitmap> labels=new System.Collections.Generic.Dictionary<string,Bitmap>();
    readonly Bitmap atlas;
    string[] words=Items;
    readonly Bitmap icon;
    double moveStartTravel;
    double targetTravel;
    long moveStarted;
    double Travel(long milliseconds)
    {
        double progress = Math.Min(1, Math.Max(0, milliseconds-moveStarted) * 60.0 / 6000);
        return moveStartTravel + (targetTravel-moveStartTravel)*progress;
    }
    // Angles are relative to the captured startup pose. The initial outward pass
    // starts outside the subsequent arc; a reversal can occur halfway through a move.
    static double ArcAngle(double travel)
    {
        const double far = 165, near = 14, span = far-near;
        if (travel <= far) return travel;
        double phase = (travel-far) % (2*span);
        return near + Math.Abs(span-phase);
    }
    double Pose(long milliseconds) { return ArcAngle(Travel(milliseconds)); }
    void ScheduleFrames()
    {
        double ticksPerFrame = System.Diagnostics.Stopwatch.Frequency*(1001.0/60000);
        using (var wait = new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
        {
            var timer = CreateWaitableTimerEx(IntPtr.Zero,null,2,0x00100002);
            if (!timer.IsInvalid) wait.SafeWaitHandle=timer;
            while (!stopping)
            {
                long elapsed=clock.ElapsedTicks;
                long tick=(long)(elapsed/ticksPerFrame)+1;
                long due=-Math.Max(1,(long)((tick*ticksPerFrame-elapsed)*10000000/System.Diagnostics.Stopwatch.Frequency));
                if (!timer.IsInvalid && SetWaitableTimer(timer,ref due,0,IntPtr.Zero,IntPtr.Zero,false)) wait.WaitOne();
                else System.Threading.Thread.Sleep(Math.Max(1,(int)(-due/10000)));
                if (stopping || System.Threading.Interlocked.Exchange(ref paintPending,1)!=0) continue;
                try
                {
                    BeginInvoke(new Action(delegate {
                        try {
                            if (!stopping && WindowState!=FormWindowState.Minimized) {
                                background.SetTime(clock.ElapsedTicks);
                                if (gpu==null) canvas.Refresh(); else Present();
                            }
                        } finally { System.Threading.Interlocked.Exchange(ref paintPending,0); }
                    }));
                }
                catch (InvalidOperationException) { break; }
            }
            timer.Dispose();
        }
    }
    // Letter ink in SPR00: ARCade, SINGLE PLAY, NETWORK MATCH, GAME OPTION,
    // GALLERY, CHALLENGE (page 1), EXIT (page 2), and OFF (page 3).
    static Bitmap MakeLabel(Bitmap atlas, string word)
    {
        const string letters = "ANESIGLPOTCYXFBDHKMRUVWJ2";
        Rectangle[] crops = {
            new Rectangle(291,38,17,17), new Rectangle(316,102,16,17),
            new Rectangle(366,102,13,17), new Rectangle(293,102,13,17),
            new Rectangle(308,102,5,17), new Rectangle(334,102,16,17),
            new Rectangle(352,102,12,17), new Rectangle(388,102,13,17),
            new Rectangle(389,390,16,17), new Rectangle(421,390,15,17),
            new Rectangle(293,262,14,17), new Rectangle(463,358,17,17),
            new Rectangle(563,359,15,15), new Rectangle(983,105,10,15),
            new Rectangle(546,39,13,15), new Rectangle(357,38,14,17),
            new Rectangle(463,326,16,17), new Rectangle(546,71,15,15),
            new Rectangle(339,166,18,17), new Rectangle(309,38,15,17),
            new Rectangle(577,103,13,15), new Rectangle(574,231,15,15), new Rectangle(317,326,21,17),
            new Rectangle(1282,73,13,15), new Rectangle(843,425,11,15)
        };
        var glyphs=new Rectangle[word.Length];
        if(word.Length==0) return null;
        int width=-2;
        for(int i=0;i<word.Length;i++)
        {
            char ch=word[i];
            int index=letters.IndexOf(ch);
            if(ch==' ') glyphs[i]=new Rectangle(0,0,8,0);
            else if(index>=0) glyphs[i]=crops[index];
            else if(ch>='!' && ch<='_')
            {
                // SPR00's 16x16 ASCII cells supply the remaining letters, digits and punctuation.
                int x=6*256+(ch%16)*16, y=320+((ch-32)/16)*16;
                int leftEdge=16,rightEdge=-1;
                for(int v=0;v<16;v++) for(int u=0;u<16;u++)
                {
                    var c=atlas.GetPixel(x+u,y+v);
                    if(c.A>0 && c.R>235 && c.G>235 && c.B>235)
                    { leftEdge=Math.Min(leftEdge,u); rightEdge=Math.Max(rightEdge,u); }
                }
                if(rightEdge<leftEdge) return null;
                glyphs[i]=new Rectangle(x+leftEdge,y,rightEdge-leftEdge+1,16);
            }
            else return null;
            width+=glyphs[i].Width+2;
        }
        var result=new Bitmap(width,17);
        int left=0;
        for(int i=0;i<word.Length;i++)
        {
            char ch=word[i];
            Rectangle r=glyphs[i];
            if(ch==' ') { left+=r.Width+2; continue; }
            for(int y=0;y<17;y++) for(int x=0;x<r.Width;x++)
            {
                Color c=atlas.GetPixel(r.X+x,r.Y+y*r.Height/17);
                bool ink=ch=='J' ? c.R>c.G+50 : ch=='F' || ch=='2' ? c.G>c.R+30 :
                    c.R>235 && c.G>235 && c.B>235;
                if(c.A>0 && ink && !(ch=='Y' && y>8 && x<3)) result.SetPixel(left+x,y,Color.White);
            }
            left += r.Width+2;
        }
        return result;
    }
    MenuRenderer gpu;
    readonly Bitmap menuHeading,blankHeading;
    Bitmap currentTitle;
    string currentTitleName;
    long transitionStart;
    float Reveal
    {
        get {
            double t=Math.Min(1,Math.Max(0,(clock.ElapsedMilliseconds-transitionStart)/180.0));
            return (float)(1-(1-t)*(1-t)*(1-t));
        }
    }
    readonly Font hint = new Font("Segoe UI", 13, GraphicsUnit.Pixel);
    int selected;

    readonly Panel canvas=new Panel { Dock=DockStyle.Fill, TabStop=false };
    readonly Launcher pages;
    readonly Preferences preferences;
    static Preferences LoadPreferences(){return Portable.Load();}
    MenuPreview(Bitmap atlas, DiscBackground frames, Bitmap icons, Bitmap heading, Preferences prefs,string iso,bool silent)
    {
        if(!silent)new MenuPad(this,prefs,delegate(Keys k){
                var msg=new Message();
                ProcessCmdKey(ref msg,k);
            });
            preferences=prefs;
#if VS_LOCAL
        silent=true;
#endif
        if(!silent) { audio=new MenuAudio(iso); Launcher.PlayApprovedVoice=audio.Announce; }
        pages=new Launcher(prefs,true) { MenuIso=iso };
        Controls.Add(canvas);
        this.atlas=atlas;
        blankHeading=DiscArt.Heading(atlas,true);
        pages.StartPosition=FormStartPosition.CenterParent;
        pages.ReturnToMenu=delegate { pages.DialogResult=DialogResult.Cancel; };
        canvas.MouseMove+=delegate(object sender,MouseEventArgs e) { OnMouseMove(e); };
        canvas.MouseClick+=delegate(object sender,MouseEventArgs e) { OnMouseClick(e); };
        canvas.Paint+=delegate(object sender,PaintEventArgs e) { PaintMenu(e); };
        background = frames;
        menuHeading = heading;
        icon = icons.Clone(new Rectangle(0,0,212,212), PixelFormat.Format32bppPArgb);
        Shown += delegate {
            try
            {
                gpu = new MenuRenderer();
                try { gpu.Initialize(canvas.Handle,background,icon,MakeOverlay); }
                catch(Exception e) { RecordRender(e,"initialize"); throw; }
                DoubleBuffered=false;
            }
            catch (Exception ex)
            {
                if (gpu != null) gpu.Dispose();
                gpu=null;
                RefreshStatus();
                System.Diagnostics.Debug.WriteLine(ex);
            }
            highResolutionClock = timeBeginPeriod(1) == 0;
            clock.Start();
            pacing = new System.Threading.Thread(ScheduleFrames) { IsBackground = true, Name = "Menu frame pacing" };
            pacing.Start();
        };
        Text = "KOF XI Online | Direct ISO Menu";
        ClientSize = new Size(800, 600);
        MinimumSize = new Size(540, 440);
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(18, 19, 22);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { stopping=true; if (pacing!=null) pacing.Join(); if (highResolutionClock) { timeEndPeriod(1); highResolutionClock=false; } if (gpu!=null) { gpu.Dispose(); gpu=null; } if(audio!=null) { Launcher.PlayApprovedVoice=null; audio.Dispose(); } pages.Dispose(); blankHeading.Dispose(); if(currentTitle!=null) currentTitle.Dispose(); icon.Dispose(); hint.Dispose(); foreach (var label in labels.Values) label.Dispose(); }
        base.Dispose(disposing);
    }
    float ScaleFactor { get { return Math.Min(ClientSize.Width / 640f, ClientSize.Height / 480f); } }
    float LeftMargin { get { return (ClientSize.Width - 640 * ScaleFactor) / 2; } }
    float TopMargin { get { return (ClientSize.Height - 480 * ScaleFactor) / 2; } }

    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr window,int message,IntPtr wParam,IntPtr lParam);
    static bool Orange(Button button)
    {
        using(var image=new Bitmap(button.Width,button.Height))
        {
            button.DrawToBitmap(image,button.ClientRectangle);
            return image.GetPixel(button.Width-24,button.Height/2).ToArgb()==Color.FromArgb(255,179,70).ToArgb();
        }
    }
    
    void PaintMenu(PaintEventArgs e)
    {
        if (gpu != null) { Present(); return; }
        var g = e.Graphics;
        g.TranslateTransform(LeftMargin, TopMargin);
        g.ScaleTransform(ScaleFactor, ScaleFactor);
        g.FillRectangle(Brushes.White, 0, 0, 640, 480);
        g.InterpolationMode = InterpolationMode.Bilinear;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using (var rim = new SolidBrush(Color.FromArgb(129, 177, 133)))
            g.FillRectangle(rim, 22, 22, 596, 436);
        g.DrawImage(background.Get(), new Rectangle(44,44,552,392),
            new Rectangle(44,44,552,392), GraphicsUnit.Pixel);
        var iconState = g.Save();
        g.TranslateTransform(529.5f,113.5f);
        g.RotateTransform((float)(Pose(clock.ElapsedMilliseconds)%360));
        g.DrawImage(icon, new RectangleF(-104.5f,-97.5f,212,212));
        g.Restore(iconState);
        if(Reveal>=1) DrawOverlay(g,selected);
        else using(var overlay=MakeOverlay(selected))
        using(var attributes=new ImageAttributes())
        {
            var fade=new ColorMatrix { Matrix33=Reveal };
            attributes.SetColorMatrix(fade);
            g.DrawImage(overlay,new Rectangle(0,0,640,480),0,0,640,480,GraphicsUnit.Pixel,attributes);
        }
    }
    readonly int renderUi=System.Threading.Thread.CurrentThread.ManagedThreadId;
    void RecordRender(Exception e,string phase)
    {
        try {
            var r=gpu;
            if(r!=null)LocalDiagnostics.Render(e,currentTitleName??"MAIN",phase,selected,renderUi,
                r.Generation,r.Revision,r.Issued,r.Released,
                selected>=0 && selected<r.Slots.Length?r.Slots[selected]:-1,r.Changing);
        } catch(Exception) {}
    }
    void Present()
    {
        try { gpu.Draw(background, selected, Pose(clock.ElapsedMilliseconds), ClientSize,Reveal); }
        catch(Exception e) { RecordRender(e,gpu!=null && gpu.Changing>=0?"draw-during-refresh":validating?"draw-validating":"draw"); throw; }
    }
    Bitmap MakeOverlay(int selection)
    {
        var layer = new Bitmap(640,480,PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(layer))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            DrawOverlay(g,selection);
        }
        return layer;
    }
    void DrawOverlay(Graphics g,int selection)
    {
        bool submenu=currentTitleName!=null;
        g.DrawImage(submenu ? blankHeading : menuHeading,new Rectangle(17,20,318,56),new Rectangle(0,0,318,56),GraphicsUnit.Pixel);
        if(submenu)
        {
            if(currentTitle!=null)
            {
                float scale=Math.Min(24f/currentTitle.Height,260f/currentTitle.Width);
                int w=(int)Math.Round(currentTitle.Width*scale),h=(int)Math.Round(currentTitle.Height*scale);
                g.DrawImage(currentTitle,new Rectangle(17+(318-w)/2,20+(56-h)/2,w,h),0,0,currentTitle.Width,currentTitle.Height,GraphicsUnit.Pixel);
            }
        }
        // The disc frame occupies x=44..46 and x=593..595. Clip the menu
        // to the inside edge so its horizontal rules meet the frame cleanly.
        var fieldState = g.Save();
        g.SetClip(new Rectangle(47, 47, 546, 386), CombineMode.Intersect);
        for (int i = 0; i < words.Length; i++)
        {
            Rectangle row = Row(i);
            bool right = IsRight(i);
            using (var shape = new GraphicsPath())
            using (var fill = new SolidBrush(i == selection ? Color.FromArgb(255, 179, 70) : Color.FromArgb(145, 77, 78, 74)))
            using (var outline = new Pen(Color.FromArgb(63, 59, 57), 2))
            {
                if (right) {
                    shape.AddArc(row.X, row.Y, row.Height, row.Height, 90, 180);
                    shape.AddLine(row.Right+4, row.Top, row.Right+4, row.Bottom);
                } else {
                    shape.AddArc(row.Right-row.Height, row.Y, row.Height, row.Height, 270, 180);
                    shape.AddLine(row.Left-4, row.Bottom, row.Left-4, row.Top);
                }
                shape.CloseFigure();
                g.FillPath(fill, shape);
                g.DrawPath(outline, shape);
                row.Inflate(-16, 0);
                string name=DisplayName(words[i]);
                if(name.Any(c=>c>127))
                {
                    using(var font=new Font(name=="简体中文"?"Microsoft YaHei UI":name=="繁體中文"?"Microsoft JhengHei UI":name=="日本語"?"Yu Gothic UI":"Malgun Gothic",17,FontStyle.Bold,GraphicsUnit.Pixel))
                    using(var format=new StringFormat {Alignment=right?StringAlignment.Far:StringAlignment.Near,LineAlignment=StringAlignment.Center})
                        g.DrawString(name,font,Brushes.White,row,format);
                }
                else
                {
                    Bitmap art;
                    if(!labels.TryGetValue(name,out art)) labels[name]=art=MakeLabel(atlas,name);
                    int width=Math.Min(row.Width,art.Width);
                    g.DrawImage(art,new Rectangle(right ? row.Right-width : row.Left,row.Y+7,width,17));
                }
            }
        }
        g.Restore(fieldState);
        g.DrawString(LanguageText.Select(preferences.Language,"Arrow keys   Move      Enter   Select      Esc   Close","矢印   移動      Enter   決定      Esc   終了","방향키   이동      Enter   선택      Esc   종료"),
            hint, Brushes.Black, new RectangleF(48,435,555,32));
    }
    string DisplayName(string key) { return key=="LANGUAGE" ? "MESSAGE LANGUAGE" : key; }
    bool IsRight(int index) { return words[index]=="EXIT"; }
    Rectangle Row(int index)
    {
        if(IsRight(index)) return new Rectangle(481,396,112,31);
        return new Rectangle(47,214+index*39,244,31);
    }
    // GAME OPTION changes the bar immediately and advances the emblem by six
    // one-degree display frames. Both up and down advance the same travel arc.
    void StepSelectionIcon()
    {
        long now=clock.ElapsedMilliseconds;
        moveStartTravel=Travel(now);
        targetTravel+=6;
        moveStarted=now;
    }
    readonly MenuAudio audio;
    void Sound(MenuCue cue,bool wait=false)
    {
        if(audio==null) return;
        audio.Play(cue,preferences.LauncherSoundLevel,wait);
        RefreshStatus();
    }
    void RefreshStatus()
    {
        string title="KOF XI Online | Direct ISO Menu";
        if(gpu==null) title+=" ("+Messages.Current("Software display")+")";
        if(audio!=null && audio.Unavailable) title+=" ("+Messages.Current("Audio unavailable")+")";
        if(Text!=title) Text=title;
    }
    void SelectItem(int index,bool audible=true)
    {
        int next = (index + words.Length) % words.Length;
        if (next != selected)
        {
            if(audible) Sound(MenuCue.Move);
            StepSelectionIcon();
            selected = next;
        }

        Invalidate();
    }
    void SwitchMenu(string title,int focus)
    {
        background.SetSubmenuView(title!=null);
        currentTitleName=title;
        if(currentTitle!=null) currentTitle.Dispose();
        currentTitle=title==null ? null : MakeLabel(atlas,DisplayName(title));
        switch(title)
        {
            case "NETPLAY": words=new[]{"CREATE ROOM","JOIN LOBBY","BATTLE SETTING","EXIT"}; break;
            case "SETTINGS": words=new[]{"LANGUAGE","ISO SETTINGS","KEY SETTINGS","SOUND SETTING","GRAPHIC SETTING","EXIT"}; break;
            case "LANGUAGE": words=new[]{"ENGLISH","한국어","日本語","简体中文","繁體中文","EXIT"}; break;
            default: words=Items; break;
        }
        selected=focus;
        transitionStart=clock.ElapsedMilliseconds;
        if(gpu!=null) {
            try { gpu.RefreshOverlays(MakeOverlay); }
            catch(Exception e) { RecordRender(e,"switch"); throw; }
        }
        canvas.Invalidate();
    }
    void Back(MenuCue cue=MenuCue.Cancel)
    {
        Sound(cue,currentTitleName==null);
        if(currentTitleName==null) Close();
        else if(currentTitleName=="LANGUAGE") SwitchMenu("SETTINGS",0);
        else SwitchMenu(null,currentTitleName=="SETTINGS" ? 3 : 0);
    }
    readonly QrImageCache qrCache=new QrImageCache(LocalEdition.Size,LocalEdition.Hash);
    bool validating;
    async void Confirm()
    {
        if(validating)return;
        string key=words[selected];
        if(key=="EXIT") { Back(currentTitleName==null ? MenuCue.Cancel : MenuCue.Select); return; }
        Sound(MenuCue.Select);
        if(currentTitleName=="LANGUAGE")
        {
            string previous=preferences.Language;
            preferences.Language=Messages.Codes[selected];
            try { preferences.Save(); PackageFiles.Language=preferences.Language; RefreshStatus(); }
            catch(Exception ex) { preferences.Language=previous; MessageBox.Show(this,Messages.Detail(ex)); return; }
            SwitchMenu("SETTINGS",0);
            return;
        }
        switch(key)
        {
            case "NETPLAY":
                validating=true;UseWaitCursor=true;
                try{
                    pages.DiscoveredImage=null;
                    string chosen=preferences.NetplayIso;
                    string verified=await System.Threading.Tasks.Task.Run(()=>LocalEdition.Resolve(PackageFiles.Root,chosen,qrCache));
                    if(IsDisposed||Disposing)return;
                    if(verified==null)MessageBox.Show(this,Messages.Current(LocalEdition.Missing),Text);
                    else {pages.DiscoveredImage=verified;SwitchMenu(key,0);}
                }catch(Exception){if(!IsDisposed)MessageBox.Show(this,Messages.Current(LocalEdition.Missing),Text);}
                finally{validating=false;if(!IsDisposed)UseWaitCursor=false;}
                return;
            case "SETTINGS": case "LANGUAGE": SwitchMenu(key,0); return;
            case "SPECTATE": pages.Connect(true); break;
            case "OFFLINE": pages.Offline(); break;
            case "CREATE ROOM": pages.Host(); break;
            case "JOIN LOBBY": pages.Connect(false); break;
            case "ISO SETTINGS": pages.IsoSettings(pages.Home); break;
            case "BATTLE SETTING": pages.GameOptions("BattleOptions",DisplayName(key)); break;
            case "SOUND SETTING": pages.GameOptions("SoundOptions",DisplayName(key)); break;
            case "GRAPHIC SETTING": pages.GameOptions("GraphicOptions",DisplayName(key)); break;
            case "KEY SETTINGS": pages.Inputs(); break;
        }
        pages.FitDialog();
        try
        {
            Sound(pages.ShowDialog(this)==DialogResult.OK ? MenuCue.Select : MenuCue.Cancel);
            if(pages.ReturnFromMatch) SwitchMenu(null,0);
        }
        finally
        {
            pages.EndInputDialog();
        }
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys key)
    {
        if(validating)return true;
        switch (key)
        {
            case Keys.Up: SelectItem(selected-1); return true;
            case Keys.Down: SelectItem(selected+1); return true;
            case Keys.Left: if (IsRight(selected)) SelectItem(currentTitleName==null ? words.Length-2 : 0); return true;
            case Keys.Right: if (!IsRight(selected)) SelectItem(words.Length-1); return true;
            case Keys.Enter:
            case Keys.Escape:
                // A held confirmation must not activate another item after the page changes.
                if((msg.LParam.ToInt64() & (1L<<30))==0)
                {
                    if(key==Keys.Enter) Confirm(); else Back();
                }
                return true;
            default: return base.ProcessCmdKey(ref msg, key);
        }
    }
    int Hit(Point p)
    {
        var point = new Point((int)((p.X-LeftMargin)/ScaleFactor), (int)((p.Y-TopMargin)/ScaleFactor));
        for (int i = 0; i < words.Length; i++) if (Row(i).Contains(point)) return i;
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = Hit(e.Location);
        if (i >= 0 && i != selected) SelectItem(i);
    }
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = Hit(e.Location);
        if(validating)return;
        if (e.Button == MouseButtons.Left && i >= 0) { SelectItem(i,false); Confirm(); }
    }
    [STAThread]
    static int Main(string[] args)
    {
        string startup="files";
        if(args.Length!=0 && !(args.Length==2 && args[0]=="--iso"))return 1;
        try
        {
            Application.EnableVisualStyles();
            string requested=args.Length==2?args[1]:null;
            PackageFiles.Verify(PackageFiles.Root);
            startup="profile";
            var prefs=LoadPreferences();
            if(LocalEdition.Deferred(PackageFiles.Root)){
                using(var settings=new Launcher(prefs,false))Application.Run(settings);
                return 0;
            }
            startup="assets";
            if(!File.Exists(Path.Combine(PackageFiles.Root,PackageFiles.Folder,"paths.json")))
                throw new FileNotFoundException("paths.json");
            startup="menu";
            string setting = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "source.txt");
            string iso = requested ?? (File.Exists(setting) ? File.ReadAllText(setting).Trim() : null);
            if (requested==null && !File.Exists(iso))
                using (var picker=new OpenFileDialog { Title=Messages.Current("Select the original Japanese KOF XI menu ISO"), Filter="PS2 disc image|*.iso" })
                {
                    if (picker.ShowDialog()!=DialogResult.OK) return 1;
                    iso=picker.FileName;
                }
            using (var atlas = DiscArt.Sprites(ref iso))
            using (var frames = new DiscBackground(iso))
            using (var icons = DiscArt.Emblem(atlas))
            using (var heading = DiscArt.Heading(atlas))
            using (var menu = new MenuPreview(atlas, frames, icons, heading,prefs,iso,false))
            {
                if (!File.Exists(setting) || File.ReadAllText(setting).Trim()!=iso) File.WriteAllText(setting,iso);
                if(string.IsNullOrWhiteSpace(prefs.Iso)) prefs.Iso=iso;
                prefs.Save(); Application.Run(menu);
            }
            return 0;
        }
        catch (OperationCanceledException) { return 1; }
        catch (Exception ex)
        {
            MessageBox.Show(PackageFiles.Hint(startup)+"\n"+Messages.Detail(ex), "KOF XI Online");
            return 1;
        }
    }
}
