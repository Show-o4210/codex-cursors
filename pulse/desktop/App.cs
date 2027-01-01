using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal sealed class App : Form {
    readonly Tune tune;
    readonly Button start = new Button();
    readonly CheckBox black = new CheckBox();
    readonly Label note = new Label();
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
    readonly Stopwatch time=Stopwatch.StartNew();
    readonly Motion motion=new Motion();
    readonly Bitmap arrow,disc;
    readonly Rectangle example;
    Halo halo;
    Arrows arrows;
    bool inExample;

    internal App(Tune settings) {
        tune=settings;
        Font=new Font("Microsoft YaHei UI",10);
        Text="Codex Pulse";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        MaximizeBox=false;
        AutoScaleMode=AutoScaleMode.None;
        BackColor=Color.FromArgb(28,29,33);
        ForeColor=Color.FromArgb(229,233,240);
        DoubleBuffered=true;
        ClientSize=new Size(440,394);
        using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("arrow.png"))
        using(Bitmap image=new Bitmap(s)) arrow=new Bitmap(image);
        disc=Halo.MakeDisk(146,40);
        black.SetBounds(22,204,401,28);
        black.Text="同时临时替换系统的正常选择箭头";
        black.Checked=true;
        black.CheckedChanged+=delegate{Message();};
        note.SetBounds(24,241,396,71);
        note.ForeColor=Color.FromArgb(181,190,205);
        start.SetBounds(22,323,396,49);
        start.Text="开启桌面效果";
        start.BackColor=Color.FromArgb(157,203,252);
        start.ForeColor=Color.FromArgb(19,35,55);
        start.FlatStyle=FlatStyle.Flat;
        start.FlatAppearance.BorderSize=0;
        start.Click+=delegate{ if(halo==null) EnableDesktop(); else StopDesktop(); };
        Controls.AddRange(new Control[]{black,note,start});
        float ratio;
        using(Graphics graphics=CreateGraphics()) ratio=graphics.DpiX/96f;
        Scale(new SizeF(ratio,ratio));
        example=new Rectangle(0,0,ClientSize.Width,(int)Math.Round(190*ratio));
        Message();
        MouseDown+=delegate(object sender,MouseEventArgs e) {
            inExample=e.Button==MouseButtons.Left && example.Contains(e.Location);
        };
        MouseUp+=delegate{inExample=false;};
        MouseCaptureChanged+=delegate{inExample=false;};
        timer.Interval=15;
        timer.Tick+=delegate{Tick();};
        timer.Start();
    }
    void Message() {
        note.Text=halo!=null ?
            "正在运行。可以最小化此窗口。点击下方按钮或关闭窗口即可停止桌面效果。" :
            (black.Checked ? "点击开启后，正常箭头和蓝色光盘会随左键收缩。停止时恢复原箭头。不会写入鼠标方案。" :
             "只显示跟随鼠标的蓝色光盘，按左键时收缩。保留当前系统箭头。");
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        if(arrow==null || !e.ClipRectangle.IntersectsWith(example)) return;
        Graphics g=e.Graphics;
        g.SetClip(example);
        g.Clear(Color.FromArgb(23,24,26));
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
        double scale=motion.Scale>0 ? motion.Scale:1;
        int cx=example.Width/2,cy=(int)Math.Round(example.Height*.447);
        float r=(float)(146*motion.Sigma/40);
        int w=(int)Math.Round(2*r);
        if(w>0) using(var alpha=new ImageAttributes()) {
            ColorMatrix cm=new ColorMatrix();
            cm.Matrix33=(float)motion.Alpha;
            alpha.SetColorMatrix(cm);
            g.DrawImage(disc,new Rectangle(cx-w/2,cy-w/2,w,w),0,0,disc.Width,disc.Height,GraphicsUnit.Pixel,alpha);
        }
        g.DrawImage(arrow,cx-(float)(11*scale),cy-(float)(12.5*scale),(float)(32*scale),(float)(32*scale));
        TextRenderer.DrawText(g,halo==null?"按住此处，试试收缩与回弹":"桌面效果已开启",
            Font,new Rectangle(0,example.Height*3/4,example.Width,example.Height/4),Color.FromArgb(167,179,199),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
    }
    void EnableDesktop() {
        try {
            halo=new Halo(tune);
            if(black.Checked) {arrows=new Arrows(tune);arrows.Begin();}
            black.Enabled=false;
            start.Text="停止桌面效果";
            Message();
        } catch(Exception ex) {Fail(ex);}
    }
    void StopDesktop() {
        if(halo==null && arrows==null) return;
        if(halo!=null) {halo.Dispose();halo=null;}
        if(arrows!=null) {arrows.Dispose();arrows=null;}
        black.Enabled=true;
        start.Text="开启桌面效果";
        Message();
    }
    void Fail(Exception ex) {
        StopDesktop();
        MessageBox.Show(this,"无法开启桌面效果。\n"+ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    void Tick() {
        bool click=halo==null?inExample:(Control.MouseButtons&MouseButtons.Left)!=0;
        motion.Step(tune,time.Elapsed.TotalMilliseconds,click);
        if(WindowState!=FormWindowState.Minimized) Invalidate(example);
        if(halo==null) return;
        try {
            Win.CursorState c=new Win.CursorState();
            c.size=Marshal.SizeOf(c);
            if(!Win.GetCursorInfo(ref c) || (c.flags&1)==0) {
                if(halo.Visible) halo.Hide();
                if(arrows!=null) arrows.Set(1);
                return;
            }
            if(arrows!=null) arrows.Set(c.cursor==Win.NormalHandle()?motion.Scale:1);
            halo.Render(c.point,motion);
        } catch(Exception ex) {Fail(ex);}
    }
    protected override void OnFormClosing(FormClosingEventArgs e) {
        timer.Stop(); StopDesktop();
        base.OnFormClosing(e);
    }
    protected override void Dispose(bool disposing) {
        if(disposing) {
            timer.Dispose();
            StopDesktop();
            if(disc!=null)disc.Dispose();
            if(arrow!=null)arrow.Dispose();
        }
        base.Dispose(disposing);
    }

    // This path never calls Begin, SetSystemCursor, or the desktop render loop.
    static int Check(Tune t,string screenshot) {
        var m=new Motion();
        m.Step(t,0,false);
        if(Math.Abs(m.Sigma-t.spread)>.01 || m.Scale!=1) return 2;
        m.Step(t,300,true);m.Step(t,399,true);
        if(Math.Abs(m.Scale-(1-t.shrink*.01))>.00001) return 3;
        m.Step(t,410,false);m.Step(t,999,false);
        if(m.Scale!=1) return 4;
        using(var a=new Arrows(t)){}
        using(var disk=Halo.MakeDisk(128,t.spread)) {
            if(disk.GetPixel(127,127).A<250 || disk.GetPixel(0,0).A>3)return 5;
        }
        using(var window=new Halo(t)) {
            window.Render(new Point(-1500,-1400),m,false);
            if(window.Visible)return 6;
        }
        using(var app=new App(t)) {
            app.timer.Stop();
            app.motion.Step(t,0,false);
            using(var bitmap=new Bitmap(app.Width,app.Height)) {
                app.DrawToBitmap(bitmap,new Rectangle(0,0,app.Width,app.Height));
                // A hidden form doesn't paint its child windows in WM_PRINT.
                var offset=app.PointToScreen(Point.Empty);
                foreach(Control child in app.Controls) {
                    var box=child.Bounds;
                    box.Offset(offset.X-app.Left,offset.Y-app.Top);
                    child.DrawToBitmap(bitmap,box);
                }
                if(screenshot!=null) bitmap.Save(screenshot,ImageFormat.Png);
            }
        }
        return 0;
    }
    [STAThread]
    static int Main(string[] args) {
        var t=new Tune(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Pulse.ini"));
        Win.SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length>=1 && args[0]=="--check")return Check(t,args.Length==2?args[1]:null);
        bool first;
        using(var unique=new Mutex(true,@"Local\CodexPulseDesktopLocal",out first)) {
            if(!first) {MessageBox.Show("Codex Pulse 已经在运行，请从任务栏打开。");return 0;}
            using(var app=new App(t)) {
                try {Application.Run(app);}
                finally {app.StopDesktop();}
            }
        }
        return 0;
    }
}
