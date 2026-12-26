using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace KofXiOnline
{
    internal sealed class Preferences : ApplicationSettingsBase
    {
        [UserScopedSetting, DefaultSettingValue("28225")] public int LastPort {get{return (int)this["LastPort"];}set{this["LastPort"]=value;}}
        [UserScopedSetting, DefaultSettingValue("0")] public int LastMode {get{return (int)this["LastMode"];}set{this["LastMode"]=value;}}
        public override void Save(){Portable.Save(this,PackageFiles.Root);}
        [UserScopedSetting, DefaultSettingValue("0")]
        public int RoomMode { get { return (int)this["RoomMode"]; } set { this["RoomMode"]=value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string Iso { get { return (string)this["Iso"]; } set { this["Iso"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string NetplayIso { get { return (string)this["NetplayIso"]; } set { this["NetplayIso"]=value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string QrFolder { get { return (string)this["QrFolder"]; } set { this["QrFolder"]=value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string Emulator { get { return (string)this["Emulator"]; } set { this["Emulator"] = value; } }

        [UserScopedSetting, DefaultSettingValue("0")]
        public int PadSlot { get { return (int)this["PadSlot"]; } set { this["PadSlot"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string PadProfiles { get { return (string)this["PadProfiles"]; } set { this["PadProfiles"]=value; } }

        [UserScopedSetting, DefaultSettingValue("")]
            public string PadId { get { return (string)this["PadId"]; } set { this["PadId"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string KeyboardMap { get { return (string)this["KeyboardMap"]; } set { this["KeyboardMap"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string ControllerMap { get { return (string)this["ControllerMap"]; } set { this["ControllerMap"] = value; } }

        [UserScopedSetting, DefaultSettingValue("40")]
        public int StickDeadzone
        {
            get { int n=(int)this["StickDeadzone"]; return n>=0 && n<=100 ? n : 40; }
            set { this["StickDeadzone"]=value; }
        }

        [UserScopedSetting, DefaultSettingValue("false")]
        public bool ControllerSelected { get { return (bool)this["ControllerSelected"]; } set { this["ControllerSelected"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string BattleOptions { get { return (string)this["BattleOptions"]; } set { this["BattleOptions"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string SoundOptions { get { return (string)this["SoundOptions"]; } set { this["SoundOptions"] = value; } }

        [UserScopedSetting, DefaultSettingValue("")]
        public string GraphicOptions { get { return (string)this["GraphicOptions"]; } set { this["GraphicOptions"] = value; } }

#if HUD_POSITION
        [UserScopedSetting, DefaultSettingValue("bottom")]
        public string HudPosition { get { return (string)this["HudPosition"]; } set { this["HudPosition"]=value; } }
#endif

        [UserScopedSetting, DefaultSettingValue("3")]
        public int LauncherSoundLevel { get { return (int)this["LauncherSoundLevel"]; } set { this["LauncherSoundLevel"]=value; } }

        [UserScopedSetting, DefaultSettingValue("en")]
        public string Language { get { return (string)this["Language"]; } set { this["Language"] = value; } }
    }

    internal static class LanguageText
    {
        internal static string Select(string language, string english, string japanese, string korean)
        {
            return Messages.Get(language,english);
        }
    }

    internal static class GameFiles
    {
        internal static void RequireIsoPath(string path, string language)
        {
            if (String.IsNullOrWhiteSpace(path)) throw new InvalidOperationException(LanguageText.Select(language,
                "Choose an offline game ISO in Settings.", "設定でオフライン用のISOを選択してください。", "설정에서 오프라인 게임 ISO를 선택하세요."));
            if (!File.Exists(path)) throw new FileNotFoundException(LanguageText.Select(language,
                "ISO not found. Select the file again in Settings.", "ISOが見つかりません。設定から選び直してください。", "ISO를 찾을 수 없습니다. 설정에서 파일을 다시 선택하세요.") + "\n" + path);
        }

        internal static Process StartOffline(string emulator, string iso)
        {
            if (!IsEmulator(emulator)) throw new FileNotFoundException("PCSX2 executable not found.", emulator);
            return Process.Start(new ProcessStartInfo(emulator, "-- \"" + iso + "\"")
            {
                WorkingDirectory = Path.GetDirectoryName(emulator),
                UseShellExecute = false
            });
        }

        internal static bool IsEmulator(string path)
        {
            return File.Exists(path) && String.Equals(Path.GetFileName(path), "pcsx2-qt.exe", StringComparison.OrdinalIgnoreCase);
        }
    }

    internal sealed class StickPlot : Control
    {
        internal PointF? Position { get; private set; }
        internal int Deadzone { get; private set; }
        readonly Label coords;
        internal StickPlot(Label coordinates)
        {
            coords=coordinates;
            coords.Text="X  —       Y  —";
            DoubleBuffered=true;
            ResizeRedraw=true;
            TabStop=false;
        }
        internal void UpdatePlot(PointF? position,int deadzone)
        {
            if(position==Position && deadzone==Deadzone) return;
            if(position!=Position)
                coords.Text=position.HasValue ? String.Format("X  {0:+0.0;-0.0;0.0}%      Y  {1:+0.0;-0.0;0.0}%",position.Value.X,position.Value.Y) : "X  —       Y  —";
            Position=position;
            Deadzone=deadzone;
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;
            float mid=ClientSize.Width/2f, radius=mid-7f, zone=radius*Deadzone/100f;
            g.TranslateTransform(mid,mid);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.FillEllipse(Brushes.White,-radius,-radius,2*radius,2*radius);
            uint bits=Position.HasValue ? InputPreview.StickBits(Position.Value,Deadzone) : 0;
            for(int i=0;i<8;i++)
            {
                float start=i*45-22.5f;
                double angle=start*Math.PI/180;
                double center=i*Math.PI/4;
                var axis=new PointF((float)Math.Cos(center),(float)Math.Sin(center));
                if(bits!=0 && InputPreview.StickBits(axis,0)==bits)
                    g.FillPie(Brushes.PeachPuff,-radius,-radius,2*radius,2*radius,start,45);
                g.DrawLine(Pens.LightGray,0,0,(float)Math.Cos(angle)*radius,(float)Math.Sin(angle)*radius);
            }
            g.DrawEllipse(Pens.SlateGray,-radius,-radius,2*radius,2*radius);
            using(var shade=new SolidBrush(Color.FromArgb(214,232,251)))
                if(zone>0) g.FillEllipse(shade,-zone,-zone,2*zone,2*zone);
            if(zone>0) g.DrawEllipse(Pens.SteelBlue,-zone,-zone,2*zone,2*zone);
            g.DrawLine(Pens.SlateGray,-3,0,3,0);
            g.DrawLine(Pens.SlateGray,0,-3,0,3);
            if(!Position.HasValue) return;
            var p=Position.Value;
            float scale=radius/(float)Math.Max(100,Math.Sqrt(p.X*p.X+p.Y*p.Y));
            float x=scale*p.X,y=scale*p.Y;
            var color=bits==0 ? Brushes.SteelBlue : Brushes.OrangeRed;
            g.DrawLine(Pens.DarkSlateGray,0,0,x,y);
            g.FillEllipse(color,x-5,y-5,10,10);
            g.DrawEllipse(Pens.White,x-5,y-5,10,10);
        }
    }

    internal sealed partial class Launcher : Form
    {
        internal string MenuIso { get; set; }
        private static readonly Color Background = Color.FromArgb(14, 20, 33);
        private static readonly Color PanelColor = Color.FromArgb(25, 39, 60);
        private static readonly Color TextColor = Color.FromArgb(242, 246, 253);
        private static readonly Color Muted = Color.FromArgb(169, 182, 200);
        private static readonly Color Accent = Color.FromArgb(248, 186, 91);
        private const int DefaultPort = 28225;
        private readonly Preferences preferences;
        private readonly FlowLayoutPanel content;
        private readonly Timer inputTimer = new Timer { Interval = 16 };
        private readonly Font headingFont = new Font("Malgun Gothic", 20, FontStyle.Bold);
        private readonly Font menuFont = new Font("Malgun Gothic", 12, FontStyle.Bold);
        private Action backAction;
        private Action<Keys> captureKey;
        private int hostPort = DefaultPort;
        private Process offlineGame;

        readonly bool plainDialog;
        bool resizeQueued;
        internal Launcher(Preferences preferences, bool plainDialog=false)
        {
#if VS_LOCAL
            SessionFactory=()=>new OnlineSession(true);
#else
            SessionFactory=()=>new OnlineSession();
#endif
            this.preferences = preferences;
            hostPort=preferences.LastPort;selectedOnlineMode=(VsMode)preferences.LastMode;
            this.plainDialog=plainDialog;
            Text = "KOF XI Online";
            Font = new Font("Malgun Gothic", 10);
            BackColor = Background;
            ForeColor = TextColor;
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(720, 560);
            MinimumSize = new Size(540, 600);

            var header = new Panel { Dock = DockStyle.Top, BackColor = PanelColor, Height = 86 };
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                var bounds = header.ClientRectangle;
                if (bounds.Width <= 0 || bounds.Height <= 0) return;
                using (var gradient = new LinearGradientBrush(bounds, PanelColor, Color.FromArgb(11, 23, 44), 12f))
                    e.Graphics.FillRectangle(gradient, bounds);
                using (var line = new SolidBrush(Accent))
                    e.Graphics.FillRectangle(line, 0, bounds.Height - 3, bounds.Width, 3);
            };
            header.Controls.Add(new Label
            {
                AutoSize = true, Location = new Point(34, 20), Text = "KOF XI ONLINE",
                Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = TextColor, BackColor = Color.Transparent
            });
            content = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                AutoScroll = true, Padding = new Padding(34, 20, 34, 20)
            };
            content.SizeChanged += delegate { FitPage(); };
            Controls.Add(content);
            Controls.Add(header);
            if(plainDialog)
            {
                header.Visible=false;
                Font=SystemFonts.MessageBoxFont;
                BackColor=SystemColors.Control;
                ForeColor=SystemColors.ControlText;
                content.Padding=new Padding(12);
                MinimumSize=Size.Empty;
                MaximizeBox=false;
                MinimizeBox=false;
                FormBorderStyle=FormBorderStyle.FixedDialog;
                content.Layout+=delegate { QueueDialogFit(); };
            }
            else Home();
            Shown += delegate
            {
                var first = content.GetNextControl(null, true);
                while (first != null && !first.CanSelect) first = content.GetNextControl(first, true);
                if (first != null) first.Select();
            };
        }

        private string T(string english, string japanese, string korean)
        {
            return Messages.Get(preferences.Language,english);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            SetHovered(null);
            if (captureKey != null)
            {
                captureKey(keyData & Keys.KeyCode);
                return true;
            }
            if (keyData == Keys.Escape && backAction != null)
            {
                backAction();
                return true;
            }
            if (ActiveControl is Button && (keyData == Keys.Up || keyData == Keys.Down))
            {
                if(TopLevel) return content.SelectNextControl(ActiveControl,keyData==Keys.Down,true,false,true);
                Control previous=ActiveControl;
                bool handled=SelectNextControl(previous,keyData==Keys.Down,true,true,true);
                if(handled && ActiveControl!=previous && ItemStepped!=null) ItemStepped();
                return handled;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        void QueueDialogFit()
        {
            if(!Visible || resizeQueued || !IsHandleCreated) return;
            resizeQueued=true;
            BeginInvoke(new Action(delegate {
                try { if(Visible) FitDialog(); }
                finally { resizeQueued=false; }
            }));
        }

        internal void FitDialog()
        {
            if(WindowState==FormWindowState.Minimized)return;
            int height=content.GetPreferredSize(new Size(content.ClientSize.Width,0)).Height;
            if(Visible && plainDialog && MinimizeBox)
            {
                // Count laid-out rows too, including the final button and panel padding.
                int bottom=content.Controls.Cast<Control>().Where(c=>c.Visible)
                    .Select(c=>c.Bottom+c.Margin.Bottom-content.AutoScrollPosition.Y).DefaultIfEmpty(0).Max();
                height=Math.Max(height,bottom+content.Padding.Bottom+2);
            }
            int maxHeight=Screen.FromControl(this).WorkingArea.Height-(Height-ClientSize.Height)-24;
            FitViewport(height,maxHeight);
        }

        private void FitViewport(int height,int maxHeight)
        {
            int wanted=Math.Min(maxHeight,Math.Max(64,height));
            if(plainDialog)
            {
                Size extent=height>wanted ? new Size(0,height) : Size.Empty;
                if(content.AutoScrollMinSize!=extent)content.AutoScrollMinSize=extent;
            }
            if(ClientSize.Height!=wanted) ClientSize=new Size(ClientSize.Width,wanted);
        }

        private void FitPage()
        {
            int width = Math.Max(260, content.ClientSize.Width - (plainDialog ? content.Padding.Horizontal+4 : 82));
            foreach (Control control in content.Controls)
            {
                var label = control as Label;
                if (label != null) label.MaximumSize = new Size(width, 0);
                if(control is TableLayoutPanel && control.Name=="ActionRow")control.Width=width;
                var field = control as TextBox;
                if (field != null) field.Width = width;
                var button = control as Button;
                if (button is MenuRowButton)
                {
                    var art=GetEmbeddedLabel(button.Text);
                    float labelWidth=art==null ? 0 : 17f*art.Width/art.Height;
                    button.Width=Math.Max(1,Math.Min(content.ClientSize.Width-content.Padding.Horizontal,
                        (int)Math.Ceiling(Math.Max(244,labelWidth+32)*EmbeddedScale)));
                }
                else if (button != null && button.Font == menuFont) button.Width = Math.Min(width, 430);
            }
        }

        private void Page(string discTitle,string heading, Action back)
        {
            inputTimer.Stop();
            captureKey = null;
            SetHovered(null);
            if(plainDialog) Text=heading;
            backAction = back;
            AcceptButton = null;
            while (content.Controls.Count > 0) content.Controls[0].Dispose();
            content.AutoScrollMinSize = Size.Empty;
            content.AutoScrollPosition = Point.Empty;
            if(plainDialog)
            {
                MinimizeBox=discTitle=="SESSION";
                int width=discTitle=="SESSION" ? 510 : discTitle=="KEY SETTINGS" ? 552 : discTitle=="SPECTATE" ? 338 : 460;
                ClientSize=new Size((int)Math.Ceiling(width*Font.Height/15.0),ClientSize.Height);
                return;
            }
            if(TopLevel || PageTitleChanged==null)
            {
                TextLabel(heading,TextColor).Font=headingFont;
                if(back!=null) ActionButton(T("‹ Back","‹ 戻る","‹ 뒤로"),back,false);
                return;
            }
            PageTitleChanged(discTitle);
            if(IsHandleCreated && Visible)
                BeginInvoke(new Action(delegate { if(Visible && backAction==back) FocusPage(); }));
        }
        private Label TextLabel(string text, Color color)
        {
            var label = new Label
            {
                AutoSize = true, UseMnemonic=false, Text = text, ForeColor = color,
                MaximumSize = new Size(Math.Max(260, content.ClientSize.Width - 82), 0),
                Margin = new Padding(0, 0, 0, 12)
            };
            if(plainDialog)
            {
                label.ForeColor=SystemColors.ControlText;
                label.Margin=new Padding(0,0,0,4);
                label.Visible=text.Length!=0;
                label.TextChanged+=delegate { label.Visible=label.Text.Length!=0; };
            }
            if(!TopLevel)
            {
                label.BackColor=Color.FromArgb(84,88,76);
                label.ForeColor=Color.White;
                label.Padding=new Padding(9,4,9,4);
                label.Visible=text.Length!=0;
                label.TextChanged+=delegate { label.Visible=label.Text.Length!=0; };
            }
            content.Controls.Add(label);
            return label;
        }

        // Embedded pages keep native Button keyboard/accessibility behavior. The
        // owner-drawn surface and its hit region follow the left-side menu rows.
        private sealed class MenuRowButton : Button
        {
            readonly Launcher page;
            public MenuRowButton(Launcher page)
            {
                this.page=page;
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer,true);
                UpdateOutline();
            }
            GraphicsPath Outline(Rectangle bounds)
            {
                var path=new GraphicsPath();
                int diameter=Math.Min(bounds.Width,bounds.Height);
                if(page!=null && page.exitButton==this)
                {
                    path.AddArc(bounds.Left,bounds.Top,diameter,bounds.Height,90,180);
                    path.AddLine(bounds.Right+3,bounds.Top,bounds.Right+3,bounds.Bottom);
                    path.CloseFigure();
                    return path;
                }
                path.AddArc(bounds.Right-diameter,bounds.Top,diameter,bounds.Height,270,180);
                path.AddLine(bounds.Left,bounds.Bottom,bounds.Left,bounds.Top);
                path.CloseFigure();
                return path;
            }
            void UpdateOutline()
            {
                if(Width<4 || Height<4) return;
                using(var path=Outline(ClientRectangle)) Region=new Region(path);
            }
            protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); UpdateOutline(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                if(Width<4 || Height<4) return;
                bool selected=page.hoveredRow==this || (page.hoveredRow==null && page.ActiveControl==this);
                bool attached=Parent==page.content;
                int left=attached ? -3 : 1;
                var bounds=new Rectangle(left,1,Width-1-left,Height-2);
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                using(var shape=Outline(bounds))
                using(var fill=new SolidBrush(!Enabled ? Color.Gray : selected ? Color.FromArgb(255,179,70) : Color.FromArgb(108,110,103)))
                using(var pen=new Pen(Color.FromArgb(63,59,57),2))
                {
                    e.Graphics.FillPath(fill,shape);
                    e.Graphics.DrawPath(pen,shape);
                }
                float scale=page.EmbeddedScale;
                int inset=attached ? (int)Math.Round(16*scale) : 7;
                var label=new Rectangle(inset,0,Math.Max(1,Width-inset-8),Height);
                var art=page.GetEmbeddedLabel(Text);
                if(art!=null)
                {
                    if(this==page.exitButton)
                    {
                        int inkWidth=Math.Min(label.Width,(int)Math.Round(17f*scale*art.Width/art.Height));
                        label.X=(Width-inkWidth)/2;
                        label.Width=inkWidth;
                    }
                    DrawEmbeddedLabel(e.Graphics,art,label,scale);
                    return;
                }
                bool latin=Text.All(c=>c<=127 || c=='‹');
                float size=Math.Min((latin ? 23f : 18f)*scale,Height*(latin ? .64f : .58f));
                using(var face=new Font(latin ? "Arial Black" : "Malgun Gothic",size,
                    latin ? FontStyle.Regular : FontStyle.Bold,GraphicsUnit.Pixel))
                {
                    TextRenderer.DrawText(e.Graphics,Text,face,label,Enabled ? Color.White : Color.Gainsboro,
                        TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                }
            }
            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if(page.captureKey==null && page.ActiveControl is MenuRowButton && !Focused) Select();
                page.SetHovered(this);
            }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); if(page.hoveredRow==this) page.SetHovered(null); }
            protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); page.SetHovered(null); Invalidate(); }
            protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        }
        MenuRowButton hoveredRow;
        void SetHovered(MenuRowButton next)
        {
            if(hoveredRow==next) return;
            var old=hoveredRow;
            hoveredRow=next;
            if(old!=null && !old.IsDisposed) old.Invalidate();
            if(next!=null) next.Invalidate();
            if(ActiveControl is MenuRowButton) ActiveControl.Invalidate();
        }
        private Button ActionButton(string text, Action action, bool primary)
        {
            Button button=TopLevel ? new Button() : new MenuRowButton(this);
            button.Text=text;
            button.AutoSize=TopLevel;
            button.MinimumSize=new Size(175,39);
            button.Padding=new Padding(12,0,12,0);
            button.Margin=new Padding(0,0,0,10);
            button.BackColor=primary ? Accent : PanelColor;
            button.ForeColor=primary ? Background : TextColor;
            button.TextAlign=ContentAlignment.MiddleLeft;
            button.FlatStyle=FlatStyle.Flat;
            button.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(62, 74, 95);
            if(plainDialog)
            {
                button.FlatStyle=FlatStyle.System;
                button.UseVisualStyleBackColor=true;
                button.ForeColor=SystemColors.ControlText;
                button.Padding=new Padding(4,0,4,0);
                button.MinimumSize=new Size(75,24);
                button.AutoSizeMode=AutoSizeMode.GrowAndShrink;
                button.Margin=new Padding(0,2,0,4);
                button.TextAlign=ContentAlignment.MiddleCenter;
            }
            if (action != null) button.Click += delegate { action(); };
            content.Controls.Add(button);
            if(!TopLevel) FitPage();
            return button;
        }

        private void MenuItem(string text, Action action)
        {
            var button = ActionButton(text, action, false);
            button.Font = menuFont;
            button.AutoSize = false;
            button.Height = 46;
            button.FlatAppearance.MouseOverBackColor = TopLevel ? Color.FromArgb(44, 63, 89) : Color.FromArgb(112,114,60);
            button.GotFocus += delegate { button.FlatAppearance.BorderColor = Accent; button.ForeColor = Accent; };
            button.LostFocus += delegate { button.FlatAppearance.BorderColor = Color.FromArgb(62, 74, 95); button.ForeColor = TextColor; };
            FitPage();
        }

        // Polling still sees held arrows. Only an explicitly opened list should consume them.
        private sealed class BindingChoice : ComboBox
        {
            protected override bool ProcessCmdKey(ref Message message, Keys key)
            {
                if(!DroppedDown && (key==Keys.Down || key==Keys.Up || key==Keys.Left || key==Keys.Right))
                    return true;
                return base.ProcessCmdKey(ref message,key);
            }
        }

        void StyleChoice(ComboBox choice)
        {
            if(TopLevel) return;
            choice.FlatStyle=FlatStyle.Flat;
            choice.BackColor=Color.FloralWhite;
            choice.ForeColor=Color.FromArgb(48,48,41);
        }

        private TextBox Field(string name, string value, bool readOnly)
        {
            var caption=TextLabel(name,Muted);
            var lettering=GetEmbeddedLabel(name);
            if(lettering!=null)
            {
                caption.MinimumSize=new Size((int)Math.Ceiling(lettering.Width*.83*EmbeddedScale)+18,
                    (int)Math.Ceiling(17*EmbeddedScale)+8);
                caption.Paint+=delegate(object sender,PaintEventArgs e) {
                    e.Graphics.Clear(caption.BackColor);
                    DrawEmbeddedLabel(e.Graphics,lettering,new Rectangle(9,0,caption.Width-18,caption.Height),.83f*EmbeddedScale);
                };
            }
            var text = new TextBox
            {
                Text = value, ReadOnly = readOnly, AccessibleName = name, ForeColor = TextColor,
                BackColor = PanelColor, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 0, 0, 12)
            };
            if(!TopLevel)
            {
                text.BackColor=Color.FromArgb(255,250,230);
                text.ForeColor=Color.FromArgb(48,48,41);
                text.BorderStyle=BorderStyle.FixedSingle;

            }
            if(plainDialog)
            {
                text.ForeColor=SystemColors.WindowText;
                text.BackColor=readOnly ? SystemColors.Control : SystemColors.Window;
                text.BorderStyle=BorderStyle.Fixed3D;
                text.Margin=new Padding(0,0,0,6);
            }
            content.Controls.Add(text);
            FitPage();
            return text;
        }

        // The preview hosts the same page controller as a child control. Normal
        // launcher instances keep their own title bar, header and layout.
        internal void Embed(Control host)
        {
            TopLevel=false;
            FormBorderStyle=FormBorderStyle.None;
            MinimumSize=Size.Empty;
            foreach(Control child in Controls)
                if(child!=content) child.Visible=false;
            content.Dock=DockStyle.None;
            exitButton=new MenuRowButton(this) { Text="EXIT", AccessibleName="EXIT", TabIndex=1 };
            exitButton.Click+=delegate { if(backAction!=null) backAction(); };
            Controls.Add(exitButton);
            content.TabIndex=0;
            content.Padding=new Padding(0,12,12,10);
            BackColor=Color.FromArgb(46,62,54);
            content.Layout+=delegate { ShapeEmbeddedPage(); };
            content.Scroll+=delegate { ShapeEmbeddedPage(); };
            host.Controls.Add(this);
            BringToFront();
        }
        MenuRowButton exitButton;
        internal void AnimateEntry(float progress)
        {
            int offset=(int)Math.Round((1-progress)*18*EmbeddedScale);
            if(content.Left==-offset && exitButton.Right==Width+offset) return;
            content.Left=-offset;
            exitButton.Left=Width-exitButton.Width+offset;
            ShapeEmbeddedPage();
        }
        internal Button ExitButton { get { return exitButton; } }
        internal Action<string> PageTitleChanged { get; set; }
        internal Action ItemStepped { get; set; }
        internal void LayoutEmbedded()
        {
            content.Bounds=new Rectangle(0,0,Math.Min(Width,(int)Math.Round(402*EmbeddedScale)),Height);
            int w=(int)Math.Round(112*EmbeddedScale),h=(int)Math.Round(31*EmbeddedScale);
            exitButton.Bounds=new Rectangle(Width-w,Height-h,w,h);
            ShapeEmbeddedPage();
        }
        internal Func<string,Bitmap> EmbeddedLabel { get; set; }
        readonly Dictionary<string,Bitmap> embeddedLabels=new Dictionary<string,Bitmap>();
        Bitmap GetEmbeddedLabel(string text)
        {
            if(EmbeddedLabel==null || String.IsNullOrEmpty(text) || text.Any(c=>c>127 && c!='‹')) return null;
            string word=text.Replace('‹','<').ToUpperInvariant();
            Bitmap art;
            if(!embeddedLabels.TryGetValue(word,out art))
                embeddedLabels[word]=art=EmbeddedLabel(word);
            return art;
        }
        static void DrawEmbeddedLabel(Graphics g,Bitmap art,Rectangle box,float scale)
        {
            if(box.Width<=0 || box.Height<=0) return;
            scale=Math.Min(17f*scale/art.Height,Math.Min((float)box.Width/art.Width,(float)box.Height/art.Height));
            int w=Math.Max(1,(int)Math.Round(art.Width*scale)), h=Math.Max(1,(int)Math.Round(art.Height*scale));
            var state=g.Save();
            g.InterpolationMode=InterpolationMode.Bilinear;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(art,new Rectangle(box.Left,box.Top+(box.Height-h)/2,w,h),0,0,art.Width,art.Height,GraphicsUnit.Pixel);
            g.Restore(state);
        }
        internal float EmbeddedScale { get; set; }
        void ShapeEmbeddedPage()
        {
            var shape=new Region(Rectangle.Empty);
            foreach(Control item in content.Controls)
            {
                if(!item.Visible) continue;
                if(item is MenuRowButton && item.Region!=null)
                {
                    using(var row=item.Region.Clone())
                    {
                        row.Translate(item.Left+content.Left,item.Top+content.Top);
                        shape.Union(row);
                    }
                    continue;
                }
                var bounds=item.Bounds;
                if(item is Label && String.IsNullOrEmpty(item.Text)) continue;
                if(item is TextBox || item is UpDownBase || item is ComboBox) bounds.Inflate(1,1);
                bounds.Offset(content.Location);
                shape.Union(bounds);
            }
            var area=content.ClientRectangle;
            if(content.VerticalScroll.Visible)
                shape.Union(new Rectangle(area.Right,0,SystemInformation.VerticalScrollBarWidth,Height));
            if(content.HorizontalScroll.Visible)
                shape.Union(new Rectangle(0,area.Bottom,Width,SystemInformation.HorizontalScrollBarHeight));
            shape.Intersect(content.Bounds);
            if(exitButton!=null && exitButton.Region!=null)
                using(var footer=exitButton.Region.Clone())
                {
                    footer.Translate(exitButton.Left,exitButton.Top);
                    shape.Union(footer);
                }
            Region=shape;
        }
        internal void FocusPage()
        {
            var selectable=content.Controls.Cast<Control>().Where(c=>c.CanSelect && !(c is TextBox && ((TextBox)c).ReadOnly));
            Control first=selectable.FirstOrDefault();
            if(first!=null) first.Select();
            ShapeEmbeddedPage();
        }

        internal void EndInputDialog()
        {
            ReturnFromMatch=false;
            inputTimer.Stop();
            captureKey=null;
            AcceptButton=null;
            while(content.Controls.Count>0) content.Controls[0].Dispose();
        }
        internal Action ReturnToMenu { get; set; }
        internal void Home()
        {
            if (ReturnToMenu != null) { inputTimer.Stop(); captureKey = null; ReturnToMenu(); return; }
            Page("MAIN MENU", T("MAIN MENU", "メインメニュー", "메인 메뉴"), null);
            if(LocalEdition.Deferred(PackageFiles.Root)){
                TextLabel(Messages.Current(LocalEdition.Pending),Muted);
                MenuItem("Complete local setup",delegate{LocalEdition.Configure(this);});
                MenuItem("SETTINGS",Settings);
                MenuItem("SOUND SETTING",delegate{GameOptions("SoundOptions","SOUND SETTING");});
                MenuItem("GRAPHIC SETTING",delegate{GameOptions("GraphicOptions","GRAPHIC SETTING");});
                MenuItem("EXIT",Close);
                return;
            }
            MenuItem(T("NETPLAY", "ネット対戦", "넷플레이"), Online);
            MenuItem(T("SPECTATE", "観戦", "관전"), delegate { Connect(true); });
            MenuItem(T("OFFLINE", "オフライン", "오프라인"), Offline);
            MenuItem(T("SETTINGS", "設定", "설정"), Settings);
            MenuItem(T("EXIT", "終了", "종료"), Close);
        }

        private void Pick(TextBox box, string filter)
        {
            using (var picker = new OpenFileDialog { Filter = filter, CheckFileExists = true })
                if (picker.ShowDialog(this) == DialogResult.OK) box.Text = picker.FileName;
        }

        internal void Offline()
        {
            Page("OFFLINE", T("OFFLINE", "オフライン", "오프라인"), Home);
            var bundled = OfflinePortable.Text("en", false);
            var emulator = Field(T("PCSX2 executable", "PCSX2の実行ファイル", "PCSX2 실행 파일"), String.IsNullOrWhiteSpace(preferences.Emulator)
                ? bundled : preferences.Emulator, true);
            ActionButton(OfflinePortable.Text("en", true), delegate { emulator.Text = bundled; }, false);
            ActionButton(T("Browse for PCSX2", "PCSX2を選択", "PCSX2 선택"), delegate { Pick(emulator, "PCSX2 (pcsx2-qt.exe)|pcsx2-qt.exe"); }, false);
            ActionButton(T("Export PCSX2 input profile","PCSX2 入力プロファイル出力","PCSX2 입력 프로필 내보내기"),ExportPad,false);
            var launch = ActionButton(T("Start Game", "ゲーム開始", "게임 시작"), null, true);
            var status = TextLabel("", Muted);
            var isoSettings = ActionButton(T("Open ISO Settings", "ISO設定を開く", "ISO 설정 열기"),
                delegate { IsoSettings(Offline); }, false);
            isoSettings.Visible = false;
            EventHandler start = delegate
            {
                if (offlineGame != null && !offlineGame.HasExited)
                {
                    status.Text = T("The game is already running in PCSX2.", "PCSX2でゲームが実行中です。", "PCSX2에서 게임이 이미 실행 중입니다.");
                    return;
                }
                var selectedIso = preferences.Iso;
                var language = preferences.Language;
                try { GameFiles.RequireIsoPath(selectedIso, language); }
                catch (Exception error)
                {
                    status.Text = Messages.Detail(error);
                    isoSettings.Visible = true;
                    return;
                }
                isoSettings.Visible = false;
                bool useBundle = String.Equals(emulator.Text, bundled, StringComparison.Ordinal);
                if (!useBundle && !GameFiles.IsEmulator(emulator.Text))
                {
                    status.Text = T("Choose the installed pcsx2-qt.exe.", "インストール済みのpcsx2-qt.exeを選択してください。", "설치된 pcsx2-qt.exe를 선택하세요.") + "\n" + emulator.Text;
                    return;
                }
                var selectedExe = emulator.Text;
                try
                {
                    if (offlineGame != null) offlineGame.Dispose();
                    offlineGame = null;
                    offlineGame = useBundle ? OfflinePortable.Start(selectedIso) : GameFiles.StartOffline(selectedExe, selectedIso);
                    status.Text = T("Opened in PCSX2.", "PCSX2で起動しました。", "PCSX2에서 실행했습니다.");
                    preferences.Emulator = useBundle ? String.Empty : selectedExe;
                    try { preferences.Save(); }
                    catch (Exception error) { status.Text += "\n" + T("Could not save the path.", "パスを保存できません。", "경로를 저장할 수 없습니다.") + " " + Messages.Detail(error); }
                }
                catch (Exception error)
                {
                    if (status.IsDisposed) return;
                    status.Text = Messages.Detail(error);
                    isoSettings.Visible = error is InvalidDataException || !File.Exists(selectedIso);
                }
            };
            launch.Click += start;
        }

        internal void Online()
        {
            if(TopLevel && ReturnToMenu!=null) { Home(); return; }
            Page("NETPLAY", T("NETPLAY", "ネット対戦", "넷플레이"), Home);
            MenuItem(T("CREATE ROOM", "部屋を作成", "방 생성"), Host);
            MenuItem(TopLevel ? "JOIN ROOM" : "JOIN LOBBY", delegate { Connect(false); });
        }


        private static string PreferredLocalAddress()
        {
            try
            {
                foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (adapter.OperationalStatus != OperationalStatus.Up || adapter.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    var properties = adapter.GetIPProperties();
                    if (properties.GatewayAddresses.Count == 0) continue;
                    foreach (var item in properties.UnicastAddresses)
                        if (item.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(item.Address))
                            return item.Address.ToString();
                }
            }
            catch (NetworkInformationException) { }
            return "";
        }

        private static bool IsIPv4(string value)
        {
            IPAddress ip;
            return IPAddress.TryParse(value, out ip) && ip.AddressFamily == AddressFamily.InterNetwork &&
                ip.ToString() == value && !IPAddress.Any.Equals(ip);
        }

        private static bool IsEndpoint(string value)
        {
            var parts = value.Split(':');
            int port;
            return parts.Length == 2 && IsIPv4(parts[0]) &&
                Int32.TryParse(parts[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out port) &&
                port >= 1 && port <= 65535;
        }

        static readonly string positionValues="0|"+String.Join("|",Enumerable.Range(-24,49).Where(n=>n!=0)
            .Select(n=>n.ToString("+0;-0",System.Globalization.CultureInfo.InvariantCulture)));
        static readonly Dictionary<string,string[]> gameOptionRows=new Dictionary<string,string[]>
        {
            { "BattleOptions", new[]{"System;Arcade|Arrange", "CPU Level;4|5|6|7|8|1|2|3", "Play Time;Normal|Little Fast|Fast|Stop|Slow|Little Slow", "Single Round;2|3|1", "Judgment Indicator;On|Off", "Defense Level 1P;4|5|6|7|8|1|2|3", "Defense Level 2P;4|5|6|7|8|1|2|3", "Power Gauge 1P;Normal|Max", "Power Gauge 2P;Normal|Max", "Skill Gauge 1P;Normal|Max", "Skill Gauge 2P;Normal|Max"} },
            { "SoundOptions", new[]{"Output;Stereo|Monaural", "BGM;Arcade|Arrange", "BGM Level;3|4|5|6|7|0|1|2", "SE Level;3|4|5|6|7|0|1|2"} },
            { "GraphicOptions", new[]{"Screen;Type A|Type B", "Position X;"+positionValues, "Position Y;"+positionValues, "Focus;Normal|Soft", "Character;Type 1|Type 2|Type 3|Type 4|Type 5|Type 6", "Demo Cut;Off|On", "Load Type;Normal|Simple"} }
        };

        string[] GameOptionValues(string section)
        {
            var saved=((string)preferences[section]).Split('|');
            return gameOptionRows[section].Select((row,i)=>{
                var choices=row.Split(';')[1].Split('|');
                return i<saved.Length && choices.Contains(saved[i]) ? saved[i] : choices[0];
            }).ToArray();
        }

        internal void GameOptions(string section,string title)
        {
            Page(title,title,Home);
            var rows=gameOptionRows[section];
            var values=GameOptionValues(section);
#if PERSONAL_OPTIONS
            if(section=="GraphicOptions")
                TextLabel(T("Online matches use Normal. Your saved setting stays unchanged.",
                    "オンライン対戦は Normal 固定です。保存した設定は変わりません。",
                    "온라인 대전은 Normal로 고정됩니다. 저장한 설정은 유지됩니다."),Muted);
#endif
            var table=new TableLayoutPanel { AutoSize=true, ColumnCount=2 };
            content.Controls.Add(table);
            var fields=new List<ComboBox>();
            var optionIndexes=new List<int>();
            int gameFieldCount=rows.Length;
#if HUD_POSITION
            if(section=="GraphicOptions"){
                string current=preferences.HudPosition;
                if(current!="top" && current!="off")current="bottom";
                rows=rows.Concat(new[]{T("NETPLAY HUD POSITION","ネット対戦 HUD 位置","넷플레이 HUD 위치")+";BOTTOM|TOP|OFF"}).ToArray();
                values=values.Concat(new[]{current.ToUpperInvariant()}).ToArray();
            }
#endif
            if(section=="SoundOptions")
            {
                rows=rows.Concat(new[]{T("Launcher SE Level","ランチャー効果音","런처 효과음")+";3|0|1|2|4|5|6|7"}).ToArray();
                int level=preferences.LauncherSoundLevel;
                values=values.Concat(new[]{(level>=0 && level<=7 ? level : 3).ToString()}).ToArray();
            }
            for(int i=0;i<rows.Length;i++)
            {
#if PERSONAL_OPTIONS
                // Leave hidden local options in their original save slots.
                if((section=="BattleOptions" && i==1) || (section=="GraphicOptions" && i==5))continue;
#endif
                var parts=rows[i].Split(';');
                var caption=new Label {
                    Text=parts[0], AutoSize=true, Dock=DockStyle.Fill,
                    TextAlign=ContentAlignment.MiddleLeft, Margin=new Padding(3,3,10,3)
                };
                int row=fields.Count;
                table.Controls.Add(caption,0,row);
                var choice=new ComboBox {
                    DropDownStyle=ComboBoxStyle.DropDownList, AccessibleName=parts[0],
                    Anchor=AnchorStyles.Left, Margin=new Padding(3)
                };
                var choices=parts[1].Split('|');
                choice.Tag=choices[0]; // The game's default is independent of display order.
                int number;
                if(choices.All(v=>int.TryParse(v,out number)))
                    choices=choices.OrderBy(v=>int.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                choice.Items.AddRange(choices);
                choice.SelectedItem=values[i];
                optionIndexes.Add(i);
                fields.Add(choice);
                table.Controls.Add(choice,1,row);
            }
            ActionButton(T("Restore Defaults","初期値に戻す","기본값 복원"),delegate {
                foreach(var field in fields) field.SelectedItem=field.Tag;
            },false);
            var status=TextLabel("",Muted);
            AcceptButton=ActionButton(T("Save","保存","저장"),delegate {
                var previous=preferences[section];
                int oldLauncherLevel=preferences.LauncherSoundLevel;
#if HUD_POSITION
                string oldHud=preferences.HudPosition;
#endif
                for(int i=0;i<fields.Count;i++)values[optionIndexes[i]]=(string)fields[i].SelectedItem;
                preferences[section]=String.Join("|",values.Take(gameFieldCount));
#if HUD_POSITION
                if(section=="GraphicOptions")preferences.HudPosition=values[gameFieldCount].ToLowerInvariant();
#endif
                if(section=="SoundOptions") preferences.LauncherSoundLevel=int.Parse((string)fields[gameFieldCount].SelectedItem);
                var error=SavePreferences();
                if(error.Length==0) { if(Modal) DialogResult=DialogResult.OK; else Home(); }
                else {
                    preferences[section]=previous;
                    preferences.LauncherSoundLevel=oldLauncherLevel;
#if HUD_POSITION
                    preferences.HudPosition=oldHud;
#endif
                    status.Text=error;
                }
            },true);
        }


        internal void Connect(bool spectate)
        {
            if(!spectate) { JoinRoom(); return; }
            Page(spectate ? "SPECTATE" : "JOIN LOBBY", spectate ? T("SPECTATE", "観戦", "관전") : T(TopLevel ? "JOIN ROOM" : "JOIN LOBBY", "部屋に参加", "방 참가"),
                spectate ? (Action)Home : Online);
            TextLabel(T("Spectating is not supported in v0.6.0-beta.1.","v0.6.0-beta.1 は観戦に対応していません。","v0.6.0-beta.1에서는 관전을 지원하지 않습니다."),Muted).Name="SpectateUnavailable";
        }

        internal void Settings()
        {
            if(TopLevel && ReturnToMenu!=null) { Home(); return; }
            Page("SETTINGS", T("SETTINGS", "設定", "설정"), Home);
            MenuItem("Message Language", Languages);
            MenuItem(T("ISO SETTINGS", "ISO設定", "ISO 설정"), delegate { IsoSettings(Settings); });
            MenuItem(T("KEY SETTINGS", "キー設定", "키 설정"), Inputs);
        }

        internal void Languages()
        {
            Page("LANGUAGE", "Message Language", Settings);
            var status = TextLabel("", Accent);
            foreach(string code in Messages.Codes) { var key=code; MenuItem(Messages.Names[Array.IndexOf(Messages.Codes,key)],delegate { SetLanguage(key,status); }); }
        }

        private void SetLanguage(string value, Label status)
        {
            string previous=preferences.Language; preferences.Language = value;
            status.Text = SavePreferences();
            if (status.Text.Length == 0) Settings(); else preferences.Language=previous;
        }

        private string SavePreferences()
        {
            try { preferences.Save(); return ""; }
            catch (Exception error)
            {
                return T("Could not save settings.", "設定を保存できません。", "설정을 저장할 수 없습니다.") + " " + Messages.Detail(error);
            }
        }

        internal void IsoSettings(Action back)
        {
            Page("ISO SETTINGS", T("ISO SETTINGS", "ISO設定", "ISO 설정"), back);
            var offline=IsoPathField(T("Offline game ISO","オフライン用ゲームISO","오프라인 게임 ISO"),preferences.Iso);
            var online=IsoPathField(T("Netplay ISO","ネット対戦用ISO","대전용 ISO"),preferences.NetplayIso);
#if ISO_MATCH
            TextLabel(T("Compare any ISO. Only QR can start a match.","全 ISO を照合できます。対戦開始は QR のみです。","모든 ISO를 비교합니다. 대전 시작은 QR만 가능합니다."),Muted);
#else
            TextLabel(T("QR only. Leave blank to use paths.json.","QR 専用。空欄は paths.json を使用します。","QR 전용입니다. 비워 두면 paths.json의 ISO를 사용합니다."),Muted);
#endif
            var installation=Field(T("QR installation folder","QR フォルダー","QR 설치 폴더"),QrEnvironment.FindInstall(preferences.QrFolder),false);
            ActionButton(T("Browse folder","フォルダーを選択","폴더 선택"),delegate {
                using(var dialog=new FolderBrowserDialog { SelectedPath=installation.Text,ShowNewFolderButton=false })
                    if(dialog.ShowDialog(this)==DialogResult.OK) installation.Text=dialog.SelectedPath;
            },false);
            if(!LocalEdition.Deferred(PackageFiles.Root))AddCheckButton(installation,online);
            if(String.IsNullOrWhiteSpace(preferences.NetplayIso))TextLabel(Messages.Current(LocalEdition.Missing),Muted);
            ActionButton(T("Maintenance / About","保守・バージョン","유지보수 및 버전 정보"),ToolsPage,false);
            var status=TextLabel("",Accent);
            AcceptButton=ActionButton(T("Save","保存","저장"),delegate {
                var paths=new List<string>();
                foreach(var box in new[]{offline,online})
                {
                    string path=box.Text.Trim().Trim('"');
                    if(path.Length>0 && (!File.Exists(path) || !String.Equals(Path.GetExtension(path),".iso",StringComparison.OrdinalIgnoreCase)))
                    {
                        status.Text=box.AccessibleName+" · "+T("Select an existing ISO file.","存在するISOファイルを選択してください。","존재하는 ISO 파일을 선택하세요.")+"\n"+path;
                        box.Focus();
                        return;
                    }
                    paths.Add(path.Length==0 ? "" : Path.GetFullPath(path));
                }
                string folder=installation.Text.Trim().Trim('"');
                if(folder.Length>0 && (!Path.IsPathRooted(folder) || !File.Exists(Path.Combine(folder,"live.cjs"))))
                {
                    status.Text=T("Choose the folder containing live.cjs.","live.cjs のあるフォルダーを選択してください。","live.cjs가 있는 폴더를 지정하세요.")+"\n"+folder;
                    return;
                }
                string oldOffline=preferences.Iso,oldOnline=preferences.NetplayIso,oldFolder=preferences.QrFolder;
                preferences.QrFolder=folder;
                preferences.Iso=paths[0];
                preferences.NetplayIso=paths[1];
                string error=SavePreferences();
                if(error.Length!=0) { preferences.Iso=oldOffline; preferences.NetplayIso=oldOnline; preferences.QrFolder=oldFolder; }
                status.Text=error.Length==0 ? T("ISO paths saved.","ISOのパスを保存しました。","ISO 경로를 저장했습니다.") : error;
            },true);
        }

        TextBox IsoPathField(string caption,string value)
        {
            var box=Field(caption,value,false);
            ActionButton(T("Browse","参照","찾아보기"),delegate { Pick(box,"PS2 ISO (*.iso)|*.iso"); },false);
            return box;
        }

        // Show the Japanese game's button layout independently of the local device.
        private sealed class Ps2Mark : Control
        {
            internal Ps2Mark(string button,int unit)
            {
                AccessibleName="PS2 "+button;
                AccessibleRole=AccessibleRole.StaticText;
                Text=button;
                Size=new Size(Math.Max(22,unit+6),unit+6);
                Margin=Padding.Empty;
                Anchor=AnchorStyles.None;
                TabStop=false;
                SetStyle(ControlStyles.Selectable,false);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g=e.Graphics;
                g.SmoothingMode=SmoothingMode.AntiAlias;
                int x=Width/2,y=Height/2,r=Math.Max(5,Height*3/10);
                bool contrast=SystemInformation.HighContrast;
                using(var pen=new Pen(ForeColor,Math.Max(2f,r/3f))){
                    switch(Text){
                        case "Square":
                            if(!contrast)pen.Color=Color.FromArgb(187,57,139);
                            g.DrawRectangle(pen,x-r,y-r,2*r,2*r); break;
                        case "Cross":
                            if(!contrast)pen.Color=Color.FromArgb(40,100,196);
                            g.DrawLine(pen,x-r,y-r,x+r,y+r);
                            g.DrawLine(pen,x+r,y-r,x-r,y+r); break;
                        case "Triangle":
                            if(!contrast)pen.Color=Color.FromArgb(0,132,102);
                            g.DrawPolygon(pen,new[]{new Point(x,y-r-1),new Point(x-r-1,y+r),new Point(x+r+1,y+r)}); break;
                        case "Circle":
                            if(!contrast)pen.Color=Color.FromArgb(204,56,53);
                            g.DrawEllipse(pen,x-r,y-r,2*r,2*r); break;
                        case "Select":
                            g.FillRectangle(pen.Brush,x-r-1,y-r/2,2*r+2,r); break;
                        case "Start":
                            g.FillPolygon(pen.Brush,new[]{new Point(x-r,y-r),new Point(x+r+1,y),new Point(x-r,y+r)}); break;
                        default:
                            TextRenderer.DrawText(g,Text,Font,ClientRectangle,ForeColor,
                                TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter); break;
                    }
                }
            }
        }

        static string FitKeyLabel(Button b,string full,int code,bool controller)
        {
            if(TextRenderer.MeasureText(full,b.Font).Width<=b.Width-8)return full;
            string compact=full.Replace("ControlKey","Ctrl").Replace("ShiftKey","Shift")
                .Replace("Browser","Web ").Replace("Volume","Vol ").Replace("Media","")
                .Replace("NumPad","Num ").Replace("Backspace","Bksp").Replace("Oem","")
                .Replace("Application","App").Replace("Unassigned","—");
            if(TextRenderer.MeasureText(compact,b.Font).Width<=b.Width-8)return compact;
            return (controller?"Btn ":"VK ")+code;
        }
        internal void Inputs() { OpenInputs(false); }

        void OpenInputs(bool returnToRoom)
        {
            Page("KEY SETTINGS", T("KEY SETTINGS", "キー設定", "키 설정"), returnToRoom ? (Action)Close : Settings);

            var book=new PadBook(preferences);
            ControllerInfo editing=null;
            bool scanning=false;
            var history=new PadHistory();
            var tips=new ToolTip { AutoPopDelay=15000 };
            string help=T("Color: L1 or R1 + attack. Online: no COMMAND, START or SELECT.",
                "色は L1 / R1 ＋攻撃。オンラインは COMMAND・START・SELECT 不可。",
                "컬러는 L1 또는 R1 + 공격. 온라인은 COMMAND·START·SELECT 미지원.");
            var maps = new[] { new InputMap(preferences.KeyboardMap, false), new InputMap(preferences.ControllerMap, true) };
            var device = new BindingChoice { DropDownStyle = ComboBoxStyle.DropDownList, Width = 210 };
            device.Items.Add(T("Keyboard", "キーボード", "키보드"));
            device.Items.Add(T("Controller", "コントローラー", "패드"));
            device.SelectedIndex = preferences.ControllerSelected ? 1 : 0;
            StyleChoice(device);
            content.Controls.Add(device);
            var padLabel = TextLabel(T("Directions: D-pad or left stick", "方向入力は十字キーまたは左スティック", "방향 입력은 십자키 또는 왼쪽 스틱을 사용하세요."), Muted);
            var pads = new BindingChoice { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300, AccessibleName = padLabel.Text };
            StyleChoice(pads);
            content.Controls.Add(pads);
            string caption=T("Left stick deadzone","左スティックのデッドゾーン","왼쪽 스틱 데드존");
            int unit=Font.Height;
            var zoneRow=new Panel { Name="StickDeadzone", Width=32*unit, Height=9*unit, Margin=Padding.Empty };
            var slider=new TrackBar { AccessibleName=caption, Minimum=0, Maximum=100, Value=preferences.StickDeadzone,
                Top=3*unit, Width=19*unit, AutoSize=false, Height=2*unit, TickStyle=TickStyle.None, LargeChange=5 };
            var percent=new NumericUpDown { AccessibleName=caption+" (%)", Maximum=100, Left=12*unit,Top=unit, Width=4*unit, Value=slider.Value };
            var reset=new Button { Text=T("Reset","初期値","초기화"), AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink,
                Left=18*unit, Top=unit, UseVisualStyleBackColor=true, ForeColor=SystemColors.ControlText };
            var coords=new Label { Left=3, Top=5*unit, Width=21*unit, Height=2*unit, TextAlign=ContentAlignment.MiddleLeft };
            var plot=new StickPlot(coords) { Left=23*unit, Size=new Size(9*unit,9*unit), AccessibleName=caption };
            zoneRow.Controls.AddRange(new Control[] {
                new Label { Text=caption, AutoSize=true, Top=unit+4 }, slider, percent,
                new Label { Text="%", AutoSize=true, Left=16*unit, Top=unit+4 }, reset, coords, plot,
                new Label { AutoSize=true, Top=7*unit, ForeColor=Color.SteelBlue,
                    Text="● Deadzone" },
                new Label { AutoSize=true, Top=7*unit, Left=10*unit, ForeColor=Color.OrangeRed,
                    Text="● Active" } });
            plot.UpdatePlot(null,slider.Value);
            slider.ValueChanged+=delegate { percent.Value=slider.Value; plot.UpdatePlot(plot.Position,slider.Value); };
            percent.ValueChanged+=delegate { slider.Value=(int)percent.Value; };
            reset.Click+=delegate { slider.Value=40; };
            content.Controls.Add(zoneRow);
            var connected = new List<ControllerInfo>();
            var scanClock = Stopwatch.StartNew();
            long nextScan = 0;
            var sample = TextLabel("", Accent);
            sample.Name="InputSample";
            var status = TextLabel("", Muted);
            tips.SetToolTip(pads,help);
            tips.SetToolTip(padLabel,help);
            tips.SetToolTip(device,help);
            tips.SetToolTip(sample,help);
            sample.Disposed+=delegate{tips.Dispose();};
            sample.AutoEllipsis=true;
            sample.MaximumSize=new Size(34*unit,unit+5);
            var rows = new TableLayoutPanel { ColumnCount = 6, AutoSize = true };
            rows.Name="Bindings";
            var marks=new Control[14];
            int choiceWidth=Math.Max(92,unit*6);
            int keyWidth=Math.Max(88,unit*11/2);
            int keyHeight=Math.Max(26,unit+10);
            int gap=unit*4;
            for(int side=0;side<2;side++){
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,choiceWidth+6));
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,Math.Max(22,unit+6)));
                rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,keyWidth+6+(side==0?gap:0)));
            }
            content.Controls.Add(rows);
            var buttons = new Button[maps[0].Codes.Length];
            var choices = new ComboBox[InputMap.ShortcutButtons.Length];
            var unset = T("Unassigned", "未設定", "미지정");
            int pending = -1;
            bool released = false;
            int lit=0;
            Action<int> light=delegate(int mask){
                int delta=lit^mask;
                lit=mask;
                for(int j=0;j<buttons.Length;j++){
                    if((delta&(1<<j))==0)continue;
                    bool on=(mask&(1<<j))!=0;
                    Button b=buttons[j];
                    b.FlatStyle=on ? FlatStyle.Flat : plainDialog ? FlatStyle.System : FlatStyle.Flat;
                    b.BackColor=on ? Color.FromArgb(0,102,190) : plainDialog ? SystemColors.Control : PanelColor;
                    b.ForeColor=on ? Color.White : plainDialog ? SystemColors.ControlText : TextColor;
                    b.FlatAppearance.MouseOverBackColor=on ? b.BackColor : Color.Empty;
                    b.FlatAppearance.MouseDownBackColor=on ? b.BackColor : Color.Empty;
                    b.UseVisualStyleBackColor=!on && plainDialog;
                }
            };
            Action refresh = delegate
            {
                light(0);
                var map = maps[device.SelectedIndex];
                bool controller = device.SelectedIndex == 1;
                zoneRow.Visible = padLabel.Visible = pads.Visible = controller;
                for (int i = 0; i < buttons.Length; i++)
                {
                    int code = map.Codes[i];
                    if(marks[i]!=null)marks[i].Visible=!controller;
                    string full=code==0 ? unset : !controller ? (code==(int)Keys.Back?"Backspace":((Keys)code).ToString()) :
                        Xbox.Is(editing) && code<Xbox.Names.Length ? Xbox.Names[code] : code>32 ? InputMap.Actions[code-33] :
                        T("Button", "ボタン", "버튼")+" "+code;
                    buttons[i].Text=FitKeyLabel(buttons[i],full,code,controller);
                    buttons[i].AccessibleName=(i<10?InputMap.Actions[i]:InputMap.ShortcutButtons[InputMap.ChoiceFor(i)])+" "+full;
                    tips.SetToolTip(buttons[i],full+"\n"+help);
                }
                for (int i = 0; i < choices.Length; i++) choices[i].SelectedIndex = map.Choices[i];
            };
            Action<int?> finish = delegate(int? code)
            {
                if (pending >= 0 && code.HasValue) maps[device.SelectedIndex].Codes[pending] = code.Value;
                pending = -1;
                captureKey = null;
                status.Text = "";
                refresh();
            };
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i;
                int column = (i>=10 ? 1-i%2 : i%2) * 3;
                int row = i / 2;
                string name;
                if (i < InputMap.Actions.Length)
                {
                    name = InputMap.Actions[i];
                    rows.Controls.Add(new Label { Text = name, AutoSize = true, Anchor = AnchorStyles.Left,
                        Margin=new Padding(3,4,3,0) }, column, row);
                }
                else
                {
                    int shortcut = InputMap.ChoiceFor(i);
                    name = T("Action", "機能", "기능") + " (" + InputMap.ShortcutButtons[shortcut] + ")";
                    var choice = new BindingChoice { DropDownStyle = ComboBoxStyle.DropDownList,
                        Width = choiceWidth, DropDownWidth = Math.Max(120,unit*8),
                        AccessibleName = name, Margin=new Padding(3,2,3,2) };
                    choice.Anchor=AnchorStyles.Left;
                    StyleChoice(choice);
                    choice.Items.Add(unset);
                    for (int option = 1; option < InputMap.ExtraActions.Length; option++)
                        choice.Items.Add(InputMap.ExtraActions[option]);
                    choice.SelectedIndexChanged += delegate
                    {
                        if (choice.SelectedIndex >= 0) maps[device.SelectedIndex].Choices[shortcut] = choice.SelectedIndex;
                    };
                    tips.SetToolTip(choice,help);
            choices[shortcut] = choice;
                    rows.Controls.Add(choice, column, row);
                }
                if(i>=4){
                    string ps2=JapaneseRoom.Ps2Button(i);
                    marks[i]=new Ps2Mark(ps2,unit);
                    rows.Controls.Add(marks[i],column+1,row);
                    if(i<InputMap.Actions.Length)name+=" (PS2 "+ps2+")";
                }
                Button button=TopLevel ? new Button() : new MenuRowButton(this);
                button.Anchor=AnchorStyles.Left;
                button.Name="Binding"+index; button.Size=new Size(keyWidth,keyHeight); button.UseMnemonic=false; button.FlatStyle=FlatStyle.Flat;
                button.BackColor=PanelColor; button.AccessibleName=name;
                if(plainDialog) { button.FlatStyle=FlatStyle.System; button.UseVisualStyleBackColor=true; }
                if(plainDialog && column==0)
                    button.Margin=new Padding(button.Margin.Left,button.Margin.Top,button.Margin.Right+gap,button.Margin.Bottom);
                tips.SetToolTip(button,help);
            buttons[i] = button;
                rows.Controls.Add(button, column + 2, row);
                button.Click += delegate
                {
                    pending = index;
                    released = false;
                    status.Text = device.SelectedIndex == 0 ?
                        T("Press a key. Esc cancels, Delete clears.", "キーを押してください。Escで取消、Deleteで解除。", "키를 누르세요. Esc 취소, Delete 해제.") :
                        T("Press a controller button. Esc cancels, Delete clears.", "ボタンを押してください。Escで取消、Deleteで解除。", "패드 버튼을 누르세요. Esc 취소, Delete 해제.");
                    captureKey = delegate(Keys key)
                    {
                        if (key == Keys.Escape) finish(null);
                        else if (key == Keys.Delete) finish(0);
                        else if (device.SelectedIndex == 0 && (int)key > 0 && (int)key <= 254) finish((int)key);
                    };
                };
            }
            device.SelectedIndexChanged += delegate { nextScan = 0; history.Clear(); finish(null); };
            Action changePad=delegate{
                var next=pads.SelectedItem as ControllerInfo;
                if(scanning || next==null)return;
                if(editing!=null && editing.Id==next.Id && editing.Slot==next.Slot)return;
                book.Set(editing,maps[1],slider.Value);
                editing=next;
                int zone;
                maps[1]=book.Get(next,out zone);
                slider.Value=zone;
                history.Clear();
                finish(null);
            };
            pads.SelectedIndexChanged+=delegate{changePad();};
            ActionButton(T("Save", "保存", "저장"), delegate
            {
                finish(null);
                var warnings=new List<string>();
                for(int j=0;j<maps.Length;j++){
                    string duplicate=PadBook.Duplicates(maps[j]);
                    if(duplicate.Length>0)warnings.Add(device.Items[j]+" "+T("Duplicate","重複","중복 배정")+" "+duplicate);
                }
                if(maps.Any(m=>m.HasCommand))warnings.Add(help);
                string notice=String.Join("\n",warnings);
                if(notice.Length!=0 && MessageBox.Show(this,notice+"\n"+T("Save anyway?","保存しますか？","저장할까요？"),Text,
                    MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                var oldKeys=new[]{"ControllerSelected","PadSlot","PadId","KeyboardMap","ControllerMap","StickDeadzone","PadProfiles"};
                var old=oldKeys.Select(k=>preferences[k]).ToArray();
                book.Set(editing,maps[1],slider.Value);
                preferences.PadProfiles=book.Pack();
                preferences.ControllerSelected = device.SelectedIndex == 1;
                var selected = pads.SelectedItem as ControllerInfo;
                if (selected != null)
                {
                    preferences.PadSlot = selected.Slot;
                    preferences.PadId = selected.Id;
                }
                preferences.KeyboardMap = maps[0].Serialize();
                if(editing==null || selected!=null || (preferences.PadId==editing.Id && preferences.PadSlot==editing.Slot)){
                    preferences.ControllerMap=maps[1].Serialize();
                    preferences.StickDeadzone=slider.Value;
                }
                
                var error = SavePreferences();
                if(error.Length!=0)for(int j=0;j<old.Length;j++)preferences[oldKeys[j]]=old[j];
                if(returnToRoom && error.Length==0) { DialogResult=DialogResult.OK; return; }
                status.Text = error.Length == 0 ? T("Bindings saved.", "設定を保存しました。", "키 설정을 저장했습니다.") : error;
            }, true);
            EventHandler poll = delegate
            {
                bool controller = device.SelectedIndex == 1;
                if (controller && !pads.DroppedDown && scanClock.ElapsedMilliseconds >= nextScan)
                {
                    nextScan = scanClock.ElapsedMilliseconds + 750;
                    var detected = InputPreview.Controllers(T("Controller", "コントローラー", "패드"));
                    if (!connected.Select(padInfo => Tuple.Create(padInfo.Slot, padInfo.Id, padInfo.DisplayName))
                        .SequenceEqual(detected.Select(padInfo => Tuple.Create(padInfo.Slot, padInfo.Id, padInfo.DisplayName))))
                    {
                        var previous = pads.SelectedItem as ControllerInfo ?? editing;
                        scanning=true;
                        if(pending>=0)finish(null);
                        connected = detected;
                        pads.BeginUpdate();
                        try
                        {
                            pads.Items.Clear();
                            pads.Items.AddRange(connected.ToArray());
                            pads.SelectedIndex = ControllerInfo.Choose(connected, previous == null ? preferences.PadId : previous.Id,
                                previous == null ? preferences.PadSlot : previous.Slot);
                        }
                        finally { pads.EndUpdate(); scanning=false; }
                        changePad();
                    }
                }
                var selected = pads.SelectedItem as ControllerInfo;
                PointF? position=null;
                ulong? pad = controller && selected != null ? InputPreview.Pad(selected,slider.Value,out position) : (ulong?)null;
                if(controller) plot.UpdatePlot(position,slider.Value);
                if(!controller || !pad.HasValue || !ContainsFocus)light(0);
                if (controller && !pad.HasValue)
                {
                    if (pending >= 0) finish(null);
                    string instruction = connected.Count > 0 && selected == null ?
                        T("Select a controller from the list.", "一覧からコントローラーを選択してください。", "목록에서 패드를 선택하세요.") :
                        T("Connect a controller.", "コントローラーを接続してください。", "패드를 연결하세요.");
                    history.Clear();
            if (sample.Text != instruction) sample.Text = instruction;
                    return;
                }
                ulong held = pad.GetValueOrDefault();
                if (controller && pending >= 0 && ContainsFocus)
                {
                    if (held == 0) released = true;
                    else if (released && (held & (held - 1)) == 0)
                    {
                        int code = 1;
                        while ((held >> (code - 1)) != 1) code++;
                        finish(code);
                    }
                }
                int bits = ContainsFocus ? maps[device.SelectedIndex].Held(delegate(int code)
                {
                    return controller ? (held & (1UL << (code - 1))) != 0 : InputPreview.KeyHeld(code);
                }) : 0;
                if(controller&&pad.HasValue&&ContainsFocus)light(bits);
                if(!ContainsFocus)history.Clear();
            var active = new List<string>();
                var map = maps[device.SelectedIndex];
                for (int i = 0; i < map.Codes.Length; i++)
                {
                    if ((bits & (1 << i)) == 0) continue;
                    string action = i < InputMap.Actions.Length ? InputMap.Actions[i] :
                        InputMap.ExtraActions[map.Choices[InputMap.ChoiceFor(i)]];
                    if (action.Length != 0 && !active.Contains(action)) active.Add(action);
                }
                string label = active.Count == 0 ? T("Waiting for input", "入力待ち", "입력 대기") : String.Join("   ", active);
                if(controller && ContainsFocus){
                    string recent=history.Sample(held,Xbox.Is(selected));
                    if(recent.Length>0)label+="   |   "+recent;
                }
            if (sample.Text != label) sample.Text = label;
            };
            inputTimer.Tick += poll;
            sample.Disposed += delegate { inputTimer.Tick -= poll; };
            refresh();
            poll(this, EventArgs.Empty);
            inputTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                inputTimer.Dispose();
                foreach(var art in embeddedLabels.Values) if(art!=null) art.Dispose();
                menuFont.Dispose();
                headingFont.Dispose();
                if (offlineGame != null) offlineGame.Dispose();
            }
        }
    }

}

namespace KofXiOnline
{
    internal sealed class PadBook
    {
        readonly Dictionary<string,string> records=new Dictionary<string,string>();
        static string Key(string id,int slot)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(id))+"."+slot;
        }
        internal PadBook(Preferences prefs)
        {
            foreach(var row in (prefs.PadProfiles??"").Split(';')){
                var parts=row.Split('|');
                if(parts.Length==3)records[parts[0]]=parts[1]+"|"+parts[2];
            }
            if(!String.IsNullOrEmpty(prefs.ControllerMap))
                records[Key(prefs.PadId??"",prefs.PadSlot)]=prefs.StickDeadzone+"|"+prefs.ControllerMap;
        }
        internal void Set(ControllerInfo pad,InputMap map,int zone)
        {
            if(pad!=null)records[Key(pad.Id,pad.Slot)]=zone+"|"+map.Serialize();
        }
        internal string Pack(){return String.Join(";",records.Select(k=>k.Key+"|"+k.Value));}
        internal InputMap Get(ControllerInfo pad,out int zone)
        {
            string record;
            zone=40;
            if(records.TryGetValue(Key(pad.Id,pad.Slot),out record) ||
                (!Xbox.Is(pad) && records.TryGetValue(Key("",pad.Slot),out record))){
                var parts=record.Split('|');
                int n;
                if(Int32.TryParse(parts[0],out n) && n>=0 && n<=100)zone=n;
                return new InputMap(parts[1],true);
            }
            return new InputMap(Xbox.Is(pad)?Xbox.Recommended:"",true);
        }
        internal static void Activate(Preferences prefs,ControllerInfo pad)
        {
            var book=new PadBook(prefs);
            int zone;
            var map=book.Get(pad,out zone);
            book.Set(pad,map,zone);
            prefs.PadProfiles=book.Pack();
            prefs.ControllerMap=map.Serialize();prefs.StickDeadzone=zone;
            prefs.PadSlot=pad.Slot;prefs.PadId=pad.Id;
        }
        internal static string Duplicates(InputMap map)
        {
            return String.Join(", ",Enumerable.Range(0,map.Codes.Length).Where(i=>map.Codes[i]!=0)
                .GroupBy(i=>map.Codes[i]).Where(g=>g.Count()>1)
                .Select(g=>String.Join("/",g.Select(i=>i<10?InputMap.Actions[i]:InputMap.ShortcutButtons[InputMap.ChoiceFor(i)]))));
        }
    }

    internal sealed class PadHistory
    {
        readonly Queue<string> entries=new Queue<string>();
        ulong last;
        internal void Clear(){entries.Clear();last=0;}
        internal string Sample(ulong bits,bool xbox)
        {
            if(bits!=0 && bits!=last){
                var names=new List<string>();
                for(int i=1;i<=36;i++){
                    if((bits&(1UL<<(i-1)))==0)continue;
                    names.Add(i>=33?InputMap.Actions[i-33]:
                        xbox && i<Xbox.Names.Length?Xbox.Names[i]:"#"+i);
                }
                entries.Enqueue(String.Join("+",names));
                while(entries.Count>3)entries.Dequeue();
            }
            last=bits;
            return String.Join(" › ",entries);
        }
    }

    internal sealed class MenuPad : IDisposable
    {
        readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=16};
        readonly Form owner;
        readonly Preferences prefs;
        readonly Action<Keys> send;
        readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
        ControllerInfo pad;
        InputMap map;
        int zone;
        long nextScan;
        bool armed;
        ulong previous;
        internal MenuPad(Form owner,Preferences prefs,Action<Keys> send)
        {
            this.owner=owner;this.prefs=prefs;this.send=send;
            timer.Tick+=Tick;timer.Start();
            owner.Deactivate+=delegate{Reset();};
            owner.Disposed+=delegate{Dispose();};
        }
        void Reset(){armed=false;pad=null;nextScan=0;previous=0;}
        internal static Keys Edge(ulong held,ulong last)
        {
            ulong edge=held&~last;
            if((edge&32)!=0)return Keys.Escape;
            if((edge&16)!=0)return Keys.Enter;
            if((edge&15)==1)return Keys.Up;
            if((edge&15)==2)return Keys.Down;
            if((edge&15)==4)return Keys.Left;
            if((edge&15)==8)return Keys.Right;
            return Keys.None;
        }
        void Tick(object sender,EventArgs args)
        {
            if(Form.ActiveForm!=owner || !owner.ContainsFocus || !owner.Enabled){Reset();return;}
            if(clock.ElapsedMilliseconds>=nextScan){
                nextScan=clock.ElapsedMilliseconds+750;
                var devices=InputPreview.Controllers("Controller");
                int i=ControllerInfo.Choose(devices,prefs.PadId,prefs.PadSlot);
                if(i<0){armed=false;pad=null;return;}
                var current=devices[i];
                if(pad==null || current.Id!=pad.Id || current.Slot!=pad.Slot)armed=false;
                pad=current;map=new PadBook(prefs).Get(pad,out zone);
            }
            if(pad==null)return;
            PointF? point;
            var sample=InputPreview.Pad(pad,zone,out point);
            if(!sample.HasValue){armed=false;pad=null;return;}
            if(!armed){armed=sample.Value==0;previous=0;return;}
            ulong held=Xbox.Is(pad)?(sample.Value>>32)|((sample.Value&3)<<4):
                (ulong)(map.Held(c=>(sample.Value&(1UL<<(c-1)))!=0)&63);
            Keys key=Edge(held,previous);
            previous=held;
            if(key!=Keys.None){
                if(key==Keys.Enter || key==Keys.Escape)armed=false;
                send(key);
            }
        }
        public void Dispose(){timer.Dispose();}
    }
}

namespace KofXiOnline
{
    internal sealed partial class Launcher
    {
        // Only bridge physical PS2 slots. Never enable a second reader in a QR game.
        internal static string PadIni(InputMap map,ControllerInfo pad)
        {
            bool xbox=Xbox.Is(pad);
            string[] names={"","A","B","X","Y","LeftShoulder","RightShoulder","Back","Start","LeftStick","RightStick","+LeftTrigger","+RightTrigger"};
            string[] directions={"Up","Down","Left","Right"};
            string[] axes={"-LeftY","+LeftY","-LeftX","+LeftX"};
            var ini=new System.Text.StringBuilder();
            ini.AppendLine("[InputSources]").AppendLine("SDL = false").AppendLine("XInput = "+(xbox?"true":"false"))
                .AppendLine("DInput = "+(pad!=null&&!xbox?"true":"false")).AppendLine("Keyboard = true")
                .AppendLine("[Pad1]").AppendLine("Type = DualShock2");
            string prefix=xbox?"XInput-"+pad.Slot+"/":"DInput-0/";
            for(int i=0;i<map.Codes.Length;i++){
                int c=map.Codes[i];
                if(c==0)continue;
                string key=JapaneseRoom.Ps2Button(i)+" = ";
                if(pad==null)ini.AppendLine(key+"Keyboard/"+JapaneseRoom.Keyboard(c));
                else if(c>=33){
                    ini.AppendLine(key+prefix+(xbox?"DPad":"Hat0")+directions[c-33]);
                    if(xbox)ini.AppendLine(key+prefix+axes[c-33]);
                }else if(xbox){
                    if(c>=names.Length)throw new InvalidDataException("Check Xbox bindings.");
                    ini.AppendLine(key+prefix+names[c]);
                }else ini.AppendLine(key+prefix+"Button"+(c-1));
            }
            return ini.ToString();
        }
        internal static void WritePadIni(string path,string ini)
        {
            using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var w=new StreamWriter(f,new System.Text.UTF8Encoding(false)))w.Write(ini);
        }
        void ExportPad()
        {
            try{
                ControllerInfo pad=null;
                if(preferences.ControllerSelected){
                    var pads=InputPreview.Controllers("Controller");
                    pad=pads.Find(p=>p.Id==preferences.PadId && p.Slot==preferences.PadSlot);
                    if(pad==null || (!Xbox.Is(pad) && pads.Count!=1))
                        throw new InvalidOperationException(T("Check device. WinMM export requires one pad.","接続を確認してください。WinMM は1台のみ。","패드를 확인하세요. WinMM은 단독 연결 시에만 내보낼 수 있습니다."));
                }
                var ini=PadIni(new InputMap(pad==null?preferences.KeyboardMap:preferences.ControllerMap,pad!=null),pad);
                using(var dialog=new FolderBrowserDialog{
                    Description=T("Select the PCSX2 inputprofiles folder. A new Pad 1 profile will be created.",
                    "PCSX2 の inputprofiles フォルダーに新規作成します。","PCSX2의 inputprofiles 폴더를 선택하세요. 1P 프로필을 새로 만듭니다."),
                    ShowNewFolderButton=false}){
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    string file=Path.Combine(dialog.SelectedPath,"KOFXI-"+Guid.NewGuid().ToString("N").Substring(0,8)+".ini");
                    WritePadIni(file,ini);
                    MessageBox.Show(this,Path.GetFileName(file)+"\n"+T(
                        "Select this profile in PCSX2. Check thresholds and in-game shortcuts separately.",
                        "PCSX2 で選択し、しきい値とゲーム内設定を確認してください。",
                        "PCSX2에서 이 프로필을 선택하세요. 임계값과 게임 내 단축키 설정은 별도입니다."));
                }
            }catch(Exception ex){MessageBox.Show(this,Messages.Detail(ex));}
        }
    }
}

namespace KofXiOnline
{
    internal static class Portable
    {
        const string Current="settings.xml";
        static string Signature(System.Xml.XmlElement element)
        {
            using(var buffer=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(element.InnerXml)))
                return PackageFiles.Hash(buffer);
        }
        static Preferences Defaults()
        {
            var prefs=new Preferences();
            foreach(SettingsProperty prop in prefs.Properties)
                prefs[prop.Name]=System.ComponentModel.TypeDescriptor.GetConverter(prop.PropertyType)
                    .ConvertFromInvariantString((string)prop.DefaultValue);
            return prefs;
        }
        static void Validate(Preferences prefs)
        {
            if(prefs.LastPort<1||prefs.LastPort>65535||prefs.LastMode<0||prefs.LastMode>2||prefs.StickDeadzone!=(int)prefs["StickDeadzone"] || prefs.PadSlot<0 || prefs.PadSlot>15 ||
                prefs.LauncherSoundLevel<0 || prefs.LauncherSoundLevel>7 || prefs.RoomMode<0 || prefs.RoomMode>2 ||
                !new[]{"top","bottom","off"}.Contains(prefs.HudPosition) || !Messages.Codes.Contains(prefs.Language))
                throw new InvalidDataException("settings");
            foreach(bool pad in new[]{false,true}){
                string s=pad?prefs.ControllerMap:prefs.KeyboardMap;
                if(s.Length==0)continue;
                var cells=s.Replace("ps2:","").Split(',');
                if(cells.Length==16 && cells.All(v=>v.Length>0 && v.All(char.IsDigit))){
                    var updated=new InputMap(s,pad).Serialize();
                    if(pad)prefs.ControllerMap=updated;else prefs.KeyboardMap=updated;
                }else if(new InputMap(s,pad).Serialize()!=s)throw new InvalidDataException("map");
            }
            var ids=new HashSet<string>();
            foreach(string v in prefs.PadProfiles.Split(new[]{';'},StringSplitOptions.RemoveEmptyEntries)){
                string[] fields=v.Split('|');
                int zone,slot;
                var key=fields[0].Split('.');
                if(fields.Length!=3 || key.Length!=2 || Convert.FromBase64String(key[0]).Length>2048 ||
                   !ids.Add(fields[0]) || !int.TryParse(key[1],out slot) || slot<0 || slot>15 ||
                   !int.TryParse(fields[1],out zone) || zone<0 || zone>100 ||
                   new InputMap(fields[2],true).Serialize()!=fields[2])throw new InvalidDataException("pad");
            }
        }
        internal static Preferences Read(string path,bool legacy)
        {
            if(String.IsNullOrEmpty(path))return Defaults();
            if(new FileInfo(path).Length>1048576)throw new InvalidDataException("size");
            var doc=new System.Xml.XmlDocument {XmlResolver=null};
            using(var r=System.Xml.XmlReader.Create(path,new System.Xml.XmlReaderSettings{
                DtdProcessing=System.Xml.DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=1048576}))doc.Load(r);
            var node=doc.DocumentElement;
            bool old=legacy && node.Name=="configuration";
            if(!old && (node.Name!="KXI6" || node.GetAttribute("sha256")!=Signature(node)))throw new InvalidDataException("checksum");
            var prefs=Defaults();
            var used=new HashSet<string>();
            foreach(System.Xml.XmlElement e in node.SelectNodes(old?"userSettings/KofXiOnline.Preferences/setting":"setting")){
                string key=e.GetAttribute("name");
                var prop=prefs.Properties[key];
                if(old && prop==null)continue;
                if(prop==null || !used.Add(key) || e["value"]==null)throw new InvalidDataException("field");
                if(key=="Language" && String.IsNullOrWhiteSpace(e["value"].InnerText)){prefs.Language="en";continue;}
                prefs[key]=System.ComponentModel.TypeDescriptor.GetConverter(prop.PropertyType).ConvertFromInvariantString(e["value"].InnerText);
            }
            if(!old&&!used.Contains("LastPort")&&!used.Contains("LastMode")&&used.Count==prefs.Properties.Count-2){used.Add("LastPort");used.Add("LastMode");}
            if(used.Count==0 || (!old && used.Count!=prefs.Properties.Count))throw new InvalidDataException("fields");
            Validate(prefs);
            return prefs;
        }
        internal static Preferences Load()
        {
            var p=Read(Path.Combine(PackageFiles.Root,Current),false);
            PackageFiles.Language=p.Language;
            return p;
        }
        internal static void Save(Preferences prefs,string root)
        {
            Validate(prefs);
            string file=Path.Combine(root,Current),backup=Path.Combine(root,"settings.previous");
            if(File.Exists(backup))backup=Path.Combine(Support.Folder(root,"Backups"),"prior-"+Guid.NewGuid().ToString("N")+".xml");
            if(File.Exists(file)){
                var prior=Read(file,false);
                bool same=prefs.Properties.Cast<SettingsProperty>().All(x=>object.Equals(prior[x.Name],prefs[x.Name]));
                if(same){PackageFiles.Language=prefs.Language;return;}
            }
            var doc=new System.Xml.XmlDocument();
            var node=doc.CreateElement("KXI6");
            doc.AppendChild(node);
            foreach(SettingsProperty prop in prefs.Properties){
                var e=doc.CreateElement("setting");
                e.SetAttribute("name",prop.Name);
                var value=doc.CreateElement("value");
                value.InnerText=System.ComponentModel.TypeDescriptor.GetConverter(prop.PropertyType).ConvertToInvariantString(prefs[prop.Name]);
                e.AppendChild(value);node.AppendChild(e);
            }
            node.SetAttribute("sha256",Signature(node));
            string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
            using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                using(var writer=System.Xml.XmlWriter.Create(stream,new System.Xml.XmlWriterSettings{Indent=false}))doc.Save(writer);
                stream.Flush(true);
            }
            Read(temp,false);
            if(File.Exists(file))File.Replace(temp,file,backup);
            else File.Move(temp,file);
            PackageFiles.Language=prefs.Language;
        }
    }
}

namespace KofXiOnline
{
    internal static class PackageFiles
    {
        internal const string Folder="KOFXI-v06-QR-Order";
        internal const string Menu="KOF XI Direct Menu.exe";
        internal static readonly string Root=System.AppDomain.CurrentDomain.BaseDirectory;
        internal static string Language="en";
        internal static string T(string en,string ja,string ko){return Messages.Get(Language,en);}
        internal static string Hint(string stage)
        {
            switch(stage){
            case "profile":return T("Settings are incomplete. Install in a new folder and import settings.previous.",
                "設定が壊れています。別のフォルダーにインストールし settings.previous を選択してください。",
                "개인 설정이 불완전합니다. 새 폴더에 설치하고 settings.previous를 선택하세요.");
            case "assets":return T("Check the Japanese original ISO and BIOS. Run Setup again.",
                "日本版の原本ISO、BIOS の場所を確認し、Setup を再実行してください。",
                "일본판 원본 ISO와 BIOS 경로를 확인하고 Setup을 다시 실행하세요.");
            case "path":return T("Choose a short, writable local folder. Existing installations are not overwritten.",
                "書き込み可能な短いローカルパスを選択してください。既存の環境は上書きしません。",
                "쓰기 가능한 짧은 로컬 경로를 선택하세요. 기존 설치본은 덮어쓰지 않습니다.");
            case "node":return T("Repair the bundled runtime using Setup.","Setup で内蔵ランタイムを修復してください。","Setup에서 내장 실행 환경을 복구하세요.");
            case "device":return T("Reconnect the same controller, release all buttons and reselect it if its slot changed.",
                "同じパッドを再接続して全ボタンを離し、番号が変わった場合は選び直してください。",
                "같은 패드를 연결하고 버튼과 방향을 모두 놓으세요. 번호가 바뀌면 다시 선택하세요.");
            case "menu":return T("Check the Japanese menu ISO and graphics driver. Keep your existing settings.",
                "日本版メニューISOとグラフィックドライバーを確認してください。設定は保管してください。",
                "일본판 메뉴 ISO와 그래픽 드라이버를 확인하세요. 기존 설정은 보존하세요.");
            default:return T("Installation check failed. Use a clean copy of the same package in a new folder.",
                "ファイルの検証に失敗しました。同じ版を新しいフォルダーに再インストールしてください。",
                "설치 파일 검사가 실패했습니다. 같은 버전의 원본 패키지로 새 폴더에 설치하세요.");
            }
        }
        internal static string Hash(System.IO.Stream stream)
        {
            using(var sha=System.Security.Cryptography.SHA256.Create())
                return System.BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
        }
        internal static void Check(string path,string digest)
        {
            if((System.IO.File.GetAttributes(path)&System.IO.FileAttributes.ReparsePoint)!=0)
                throw new System.IO.InvalidDataException(System.IO.Path.GetFileName(path));
            using(var f=System.IO.File.OpenRead(path))
                if(Hash(f)!=digest)throw new System.IO.InvalidDataException(System.IO.Path.GetFileName(path));
        }
        internal static System.Collections.Generic.Dictionary<string,string> Catalog()
        {
            var data=new System.Collections.Generic.Dictionary<string,string>(System.StringComparer.OrdinalIgnoreCase);
            using(var r=new System.IO.StreamReader(typeof(PackageFiles).Assembly.GetManifestResourceStream("files.sha256"))){
                string row;
                while((row=r.ReadLine())!=null)data.Add(row.Substring(65).Replace('/','\\'),row.Substring(0,64));
            }
            return data;
        }
        internal static void Walk(string dir,string part,System.Collections.Generic.Dictionary<string,string> known)
        {
            if((System.IO.File.GetAttributes(dir)&System.IO.FileAttributes.ReparsePoint)!=0)
                throw new System.IO.InvalidDataException(part);
            foreach(string path in System.IO.Directory.EnumerateFileSystemEntries(dir)){
                string item=part+System.IO.Path.GetFileName(path);
                var attr=System.IO.File.GetAttributes(path);
                if((attr&System.IO.FileAttributes.ReparsePoint)!=0)throw new System.IO.InvalidDataException(item);
                if((attr&System.IO.FileAttributes.Directory)!=0){
                    if(item!=Folder+@"\runs")Walk(path,item+"\\",known);
                }else if(!known.ContainsKey(item) && item!=Menu &&
                    System.Text.RegularExpressions.Regex.IsMatch(item,@"\.(dll|exe|node|cjs|js|mjs|ps1|bat|cmd|config|cs)$|(^|\\)package\.json$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    throw new System.IO.InvalidDataException(item);
            }
        }
        internal static void Verify(string root)
        {
            var known=Catalog();
            Walk(root,"",known);
            foreach(var entry in known)Check(System.IO.Path.Combine(root,entry.Key),entry.Value);
        }
    }
}

namespace KofXiOnline
{
    using System;
    using System.IO;
    using System.Net;
    using System.IO.Pipes;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using System.Linq;

    // Ephemeral, one room attempt. Never sent to disk or a diagnostic sink.
    internal sealed class NextRoom : IDisposable
    {
        readonly NamedPipeServerStream server;
        internal readonly string Name="KxiU6"+Guid.NewGuid().ToString("N");
        volatile string received;
        internal string Ticket {get{return received;}}
        internal NextRoom(){
            var acl=new PipeSecurity();
            acl.SetAccessRuleProtection(true,false);
            acl.AddAccessRule(new PipeAccessRule(System.Security.Principal.WindowsIdentity.GetCurrent().User,
                 PipeAccessRights.FullControl,System.Security.AccessControl.AccessControlType.Allow));
            server=new NamedPipeServerStream(Name,PipeDirection.In,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous,256,256,acl);
            server.BeginWaitForConnection(Receive,null);
        }
        void Receive(IAsyncResult ar){
            try{
                server.EndWaitForConnection(ar);
                var data=new byte[37];int n=0,k;
                while(n<data.Length && (k=server.Read(data,n,data.Length-n))>0)n+=k;
                Guid value;
                if(n==36 && Guid.TryParseExact(System.Text.Encoding.ASCII.GetString(data,0,n),"D",out value)&&value!=Guid.Empty)
                    received=value.ToString("D");
                Array.Clear(data,0,data.Length);
            }catch(IOException){}catch(InvalidOperationException){}
        }
        public void Dispose(){server.Dispose();}
    }
    internal sealed partial class Launcher
    {
        static string memoryCode, ticket, lastEndpoint;
        static int lastPort;
        internal static Func<Task<string>> PublicLookup {get;set;}
        internal static Func<string,int,Task<int>> ProbePorts {get;set;}
        internal static Action<float> PlayApprovedVoice {get;set;}
        internal sealed class MatchNotice {
            bool consumed;
            internal void Stop(){ consumed=true; }
            internal void Notify(OnlineEventKind kind, bool joined, int level){
                if(consumed || !joined || kind!=OnlineEventKind.Rules)return;
                consumed=true;
                Chime(level);
            }
        }
        internal static void Chime(int level){
            var play=PlayApprovedVoice;
            if(play==null || level<=0)return;
            try{play(Math.Min(7,level)*0.025f);}catch(Exception){}
        }
        internal static bool PublicAddress(string address){
            IPAddress ip;
            if(!IsIPv4(address)||!IPAddress.TryParse(address,out ip))return false;
            var a=ip.GetAddressBytes();int x=a[0],y=a[1],z=a[2];
            return x>0&&x<224&&x!=10&&x!=127&&!(x==169&&y==254)&&!(x==172&&y>=16&&y<=31)
                &&!(x==192&&(y==168||y==0&&(z==0||z==2)||y==88&&z==99))&&!(x==100&&y>=64&&y<=127)
                &&!(x==198&&(y==18||y==19||y==51&&z==100))&&!(x==203&&y==0&&z==113);
        }
        internal static string Remember(string text){
            string endpoint,room;
            string value=(text??"").Trim();
            if(value.Length>200||!Invitation.TryDecode(value,out endpoint,out room))return null;
            memoryCode=value;return value;
        }
        void InviteTools(TextBox box,Label message){
            box.TextChanged+=delegate{if(box.TextLength>0)Remember(box.Text);};
            ActionButton(T("Paste code","コード貼付","코드 붙여넣기"),delegate{
                try{
                    string valid=Remember(Clipboard.GetText());
                    if(valid==null){message.Text=T("Invalid invitation.","招待コードが無効です。","올바른 초대코드가 아닙니다.");return;}
                    box.Text=valid;message.Text="";box.Focus();
                }catch(System.Runtime.InteropServices.ExternalException){message.Text=T("Clipboard busy.","クリップボード使用中","클립보드 사용 중");}
            },false);
            if(memoryCode!=null)box.Text=memoryCode;
            ActionButton(T("Forget code","コードを消去","기억한 코드 지우기"),delegate{memoryCode=null;box.Clear();},false);
            if(ticket!=null&&lastEndpoint!=null)ActionButton(T("New session with last host","前のホストと新規対戦","직전 호스트와 새 세션"),delegate{
                if(ticket==null||lastEndpoint==null||active!=null)return;
                var r=Request(OnlineRole.Join);r.Endpoint=lastEndpoint;r.RoomCode=ticket;r.PrivateAgain=true;
                RunOnline(r,false,null);
            },false);
        }
        internal async Task NetworkCheck(TextBox box,int port,Label status,bool probe){
            string original=box.Text;
            try{
                if(PublicLookup==null || (probe&&ProbePorts==null)){
                    status.Text=T("No external checker configured.","外部確認先が未設定です。","외부 확인 서비스 미설정");return;
                }
                var lookup=PublicLookup();
                if(await Task.WhenAny(lookup,Task.Delay(4000))!=lookup)throw new TimeoutException();
                string ip=await lookup;
                if(!PublicAddress(ip))throw new InvalidDataException();
                if(box.IsDisposed||status.IsDisposed||box.Text!=original)return;
                if(!probe){box.Text=ip+":"+port;return;}
                if(original!=ip+":"+port)throw new InvalidDataException();
                var check=ProbePorts(ip,port);
                if(await Task.WhenAny(check,Task.Delay(4000))!=check)throw new TimeoutException();
                int state=await check;
                if(state<0||state>3)throw new InvalidDataException();
                if(!box.IsDisposed&&!status.IsDisposed&&box.Text==original){
                    var ok=T("reply","応答","응답");var unknown=T("unknown","未確認","미확인");
                    status.Text="TCP "+((state&1)!=0?ok:unknown)+" / UDP "+((state&2)!=0?ok:unknown);
                }
            }catch(Exception){if(!status.IsDisposed)status.Text=T("Check unavailable. Verify manually.","手動で確認してください。","자동 확인 불가. 직접 확인하세요.");}
        }
        void NetworkTools(TextBox box,int port,Label status){
            var b=ActionButton(T("Check public IPv4","公開 IPv4 確認","공인 IPv4 확인"),async delegate{await NetworkCheck(box,port,status,false);},false);
            var c=ActionButton(T("External TCP / UDP check","外部 TCP / UDP 確認","외부 TCP / UDP 확인"),async delegate{await NetworkCheck(box,port,status,true);},false);
            b.Enabled=PublicLookup!=null;c.Enabled=b.Enabled&&ProbePorts!=null;
            if(!b.Enabled)TextLabel(T("External service not configured","外部確認先未設定","외부 확인 서비스 미설정"),Muted);
            else b.PerformClick();
        }
        internal static Preferences Factory(Preferences prior){
            var fresh=Portable.Read("",false);
            fresh.Iso=prior.Iso;fresh.Emulator=prior.Emulator;fresh.NetplayIso=prior.NetplayIso;
            fresh.QrFolder=prior.QrFolder;fresh.Language=prior.Language;
            return fresh;
        }
        // Keep native button behavior and tab order. The last join action spans both columns.
        void ArrangeActions(bool join)
        {
            if(!plainDialog || !TopLevel)return;
            var buttons=content.Controls.OfType<Button>().ToArray();
            if(buttons.Length<2)return;
            var defaultButton=AcceptButton;
            content.SuspendLayout();
            try
            {
                int gap=Math.Max(6,Font.Height/2);
                int height=Math.Max(Font.Height*2,buttons.Max(b=>b.PreferredSize.Height)+4);
                int pairCount=join ? 1 : buttons.Length/2;
                for(int n=0;n<buttons.Length;)
                {
                    int count=n<2*pairCount ? 2 : 1;
                    var row=new TableLayoutPanel {
                        Name="ActionRow", RowCount=1, ColumnCount=count, Margin=new Padding(0,gap/2,0,gap/2),
                        Height=height, TabIndex=buttons[n].TabIndex
                    };
                    row.RowStyles.Add(new RowStyle(SizeType.Percent,100));
                    for(int j=0;j<count;j++)
                    {
                        var button=buttons[n++];
                        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/count));
                        button.AutoSize=false;
                        button.Dock=DockStyle.Fill;
                        button.Margin=count==1 ? Padding.Empty :
                            new Padding(j==1 ? gap-gap/2 : 0,0,j==0 ? gap/2 : 0,0);
                        row.Controls.Add(button,j,0);
                    }
                    content.Controls.Add(row);
                }
                AcceptButton=defaultButton;
                FitPage();
            }
            finally { content.ResumeLayout(true); }
        }

        void ToolsPage(){
            Page("TOOLS",T("Maintenance","メンテナンス","유지보수"),delegate{IsoSettings(Home);});
            TextLabel("KOF XI Online v0.6.0-beta.1 · QR v0.3.3",TextColor);
            TextLabel("Build "+typeof(Launcher).Assembly.ManifestModule.ModuleVersionId.ToString("D"),Muted);
            TextLabel(T("Updates disabled · no trusted source","更新先未設定・自動更新無効","신뢰할 업데이트 출처 미설정 · 자동 업데이트 꺼짐"),Muted);
            ActionButton(T("Check for updates","更新確認","최신 버전 확인"),null,false).Enabled=false;
            ActionButton(T("Auto update","自動更新","자동 업데이트"),null,false).Enabled=false;
            ActionButton(T("Repair installation","インストール修復","설치 복구"),delegate{
                MessageBox.Show(this,T("Close the launcher. Run the matching Setup.exe and choose Repair.","終了後、同じ版の Setup.exe で修復を選択してください。","런처를 닫고 같은 판본의 Setup.exe에서 설치 복구를 선택하세요."));
            },false);
            BackupTools();
            ActionButton(T("Reset preferences","設定を初期化","개인 설정 초기화"),delegate{
                if(active!=null||MessageBox.Show(this,T("Reset controls, sound, graphics and room settings? Paths and language stay.","操作・音声・表示・部屋設定を初期化しますか？パスと言語は保持します。","입력·사운드·그래픽·방 설정을 초기화할까요? 경로와 언어는 유지합니다."),
                    Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                try{
                    Support.Backup(PackageFiles.Root);var fresh=Factory(preferences);fresh.Save();
                    foreach(System.Configuration.SettingsProperty prop in fresh.Properties)preferences[prop.Name]=fresh[prop.Name];
                    ticket=lastEndpoint=memoryCode=null;hostPort=DefaultPort;selectedOnlineMode=VsMode.Arcade;
                    MessageBox.Show(this,T("Reset saved. Restart the launcher.","再起動してください。","초기화했습니다. 런처를 다시 실행하세요."));
                }catch(Exception){MessageBox.Show(this,T("Reset failed.","初期化失敗","초기화 실패"));}
            },false);
            ArrangeActions(false);
        }
    }
}

namespace KofXiOnline {
 using System;
 using System.Collections.Generic;
 using System.Security.Cryptography;
 using System.IO;
 using System.Linq;
 using System.Text;
 // Distribution endpoints and a release key are deliberately not configured.
 internal sealed class ReleaseUpdate {
    readonly ECDsa authority;
    readonly string[] owned;
    public ReleaseUpdate(ECDsa key,string[] paths) {
        if(key==null||key.KeySize!=256)throw new InvalidDataException("key");
        authority=key;owned=paths.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        if(owned.Length!=owned.Distinct(StringComparer.OrdinalIgnoreCase).Count()||owned.Length==0)throw new InvalidDataException("inventory");
        foreach(var file in owned){
            if(file.Split('\\').Any(x=>x.Length==0||x=="."||x==".."||x.EndsWith(".")||x.EndsWith(" ")||x.Equals("runs",StringComparison.OrdinalIgnoreCase))||
               file.IndexOfAny(new[]{'/',':','\n','\r','\0'})>=0||
               new[]{"settings.xml","settings.previous","settings.initial","paths.json","source.txt"}.Contains(Path.GetFileName(file),StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException("private entry");
        }
    }
    internal static string Hash(byte[] bytes){using(var stream=new MemoryStream(bytes,false))return PackageFiles.Hash(stream);}
    public byte[] Manifest(long version,IDictionary<string,byte[]> package) {
        if(package.Count!=owned.Length||version<1)throw new InvalidDataException("inventory");
        return Encoding.UTF8.GetBytes("KXI-QR-v06\n"+version.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"+
          string.Join("\n",owned.Select(k=>Hash(package[k])+" "+k)));
    }
    public bool Check(long installed,long version,byte[] manifest,byte[] signature){
        if(manifest.Length>1048576||signature.Length!=64||!authority.VerifyData(manifest,signature,HashAlgorithmName.SHA256)||
            !Encoding.UTF8.GetString(manifest).StartsWith("KXI-QR-v06\n"+version.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n",StringComparison.Ordinal))
            throw new InvalidDataException("untrusted");
        if(version<installed)throw new InvalidDataException("downgrade");
        return version>installed;
    }
    public bool Apply(long installed,long version,byte[] signed,byte[] signature,IDictionary<string,byte[]> package,
                      Func<string,byte[]> read,Action<string,byte[]> replace,Func<bool> valid,bool automatic,bool optedIn){
        if(automatic&&!optedIn)return false;
        if(!Check(installed,version,signed,signature))return false;
        var staged=package.ToDictionary(x=>x.Key,x=>x.Value.ToArray(),StringComparer.Ordinal);
        if(!signed.SequenceEqual(Manifest(version,staged))||!valid())throw new InvalidDataException("preflight");
        var previous=owned.ToDictionary(x=>x,x=>read(x).ToArray());
        var attempted=new Stack<string>();
        try{
            foreach(var file in owned){
                if(staged[file].SequenceEqual(previous[file]))continue;
                attempted.Push(file);replace(file,staged[file]);
                if(!read(file).SequenceEqual(staged[file]))throw new InvalidDataException("commit");
            }
            if(!signed.SequenceEqual(Manifest(version,owned.ToDictionary(x=>x,x=>read(x))))||!valid())throw new InvalidDataException("health");
            return true;
        }catch(Exception original){
            var errors=new List<Exception>{original};
            foreach(string file in attempted)try{
                if(!read(file).SequenceEqual(previous[file]))replace(file,previous[file]);
                if(!read(file).SequenceEqual(previous[file]))throw new IOException("restore");
            }catch(Exception e){errors.Add(e);}
            if(errors.Count>1)throw new AggregateException(errors);
            throw;
        }
    }
 }
}

namespace KofXiOnline {
 using System;
 using System.IO;
 using System.Linq;
 using System.Collections.Generic;
 using System.Security.Cryptography;
 // Offline update host. Not callable from network or command line. No channel is provisioned.
 internal sealed class FolderTransaction {
    readonly string root;
    readonly Dictionary<string,string> original;
    readonly ReleaseUpdate releases;
    readonly Func<bool> idle;
    string journal;
    int serial;
    internal FolderTransaction(string path,ECDsa key,Dictionary<string,string> inventory,Func<bool> exclusive){
        root=Path.GetFullPath(path).TrimEnd('\\');
        if(!Directory.Exists(root)||root.Length<4||root[1]!=':'||new DriveInfo(root.Substring(0,3)).DriveType==DriveType.Network)
            throw new InvalidDataException("root");
        original=new Dictionary<string,string>(inventory,StringComparer.OrdinalIgnoreCase);
        releases=new ReleaseUpdate(key,original.Keys.ToArray());idle=exclusive;
    }
    string Target(string item){
        if(!original.ContainsKey(item))throw new InvalidDataException("unowned");
        var path=Path.GetFullPath(Path.Combine(root,item));
        if(!path.StartsWith(root+"\\",StringComparison.OrdinalIgnoreCase)||!File.Exists(path))throw new InvalidDataException("path");
        for(var part=path;part!=null;part=Path.GetDirectoryName(part)){
            if((File.GetAttributes(part)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("link");
        }
        return path;
    }
    static void WriteNew(string path,byte[] bytes){
        using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes,0,bytes.Length);f.Flush(true);}
    }
    void Swap(string item,byte[] bytes){
        if(!idle())throw new InvalidOperationException("busy");
        string target=Target(item),name=Path.Combine(journal,(++serial).ToString("D6"));
        WriteNew(name+".stage",bytes);
        PackageFiles.Check(name+".stage",ReleaseUpdate.Hash(bytes));
        WriteNew(name+".item",System.Text.Encoding.UTF8.GetBytes(item));
        File.Replace(name+".stage",target,name+".previous");
    }
    internal bool Run(long installed,long version,byte[] manifest,byte[] signature,Dictionary<string,byte[]> package,
                      bool automatic,bool consent,Func<bool> postflight,bool stageOnly){
        if(!consent||!idle())return false;
        if(!releases.Check(installed,version,manifest,signature))return false;
        if(!manifest.SequenceEqual(releases.Manifest(version,package)))throw new InvalidDataException("package");
        foreach(var item in original)PackageFiles.Check(Target(item.Key),item.Value);
        var parent=Directory.GetParent(root);
        if(parent==null)throw new InvalidDataException("root");
        journal=Path.Combine(parent.FullName,".kxi-update-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(journal);
        WriteNew(Path.Combine(journal,"manifest"),manifest);
        WriteNew(Path.Combine(journal,"signature"),signature);
        var overlay=new Dictionary<string,string>();
        Func<string,byte[]> read=k=>File.ReadAllBytes(overlay.ContainsKey(k)?overlay[k]:Target(k));
        Action<string,byte[]> write=Swap;
        if(stageOnly)write=(k,bytes)=>{
            var path=Path.Combine(journal,(++serial).ToString("D6")+".shadow");
            WriteNew(path,bytes);overlay[k]=path;
        };
        bool before=true;
        var done=releases.Apply(installed,version,manifest,signature,package,read,write,delegate{
            if(!idle())return false;
            if(before){before=false;return original.All(e=>ReleaseUpdate.Hash(read(e.Key))==e.Value);}
            return postflight();
        },automatic,consent);
        return done;
    }
 }
}
