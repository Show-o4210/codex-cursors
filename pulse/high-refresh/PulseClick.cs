// WinForms notification-area helper. Only samples the primary mouse button.
// SOFT adds a separate non-interactive glow, leaving the cursor with Windows.
using System;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

enum Pose { Idle, Down, Up }

sealed partial class Motion {
#if SMOOTH
    internal const int PressMs=117, ReturnMs=317;
#else
    internal const int PressMs=86, ReturnMs=240;
#endif
    readonly Action<int,Pose> show;
    public int Role=-1;
    public Pose State=Pose.Idle;
    long since;
    bool wasPressed;
    public Motion(Action<int,Pose> apply) { show=apply; }
    void Change(int role,Pose stage,long now) {
        show(role,stage);
        Role=stage==Pose.Idle ? -1 : role;
        State=stage;
        since=now;
    }
    public void Reset() {
        if(Role>=0) Change(Role,Pose.Idle,0);
    }
    public void Step(bool pressed,int role,long now) {
        bool edge=pressed && !wasPressed;
        wasPressed=pressed;
        if(Role>=0 && role!=Role) Reset();
        if(edge && role>=0) {
            if(State!=Pose.Down) Change(role,Pose.Down,now);
#if !SMOOTH
            else since=now;
#endif
        }
        // A tap shorter than the compression still reaches the pressed pose.
        if(State==Pose.Down && !pressed && now-since>=PressMs) Change(Role,Pose.Up,now);
        if(State==Pose.Up && now-since>=ReturnMs) Reset();
    }
}

static partial class Native {
#if SMOOTH || FLUID
    internal const int Canvas=64;
#else
    internal const int Canvas=192;
#endif
    internal static readonly string[] Names={"Arrow","Help","AppStarting","Wait","Crosshair","IBeam","NWPen","No","SizeNS","SizeWE","SizeNWSE","SizeNESW","SizeAll","UpArrow","Hand","Pin","Person"};
    static readonly int[] Ids={32512,32651,32650,32514,32515,32513,32631,32648,32645,32644,32642,32643,32646,32516,32649,32671,32672};
    static readonly string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CodexPulse","Native");
    static readonly string motion=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Motion");
    [StructLayout(LayoutKind.Sequential)] struct CursorState {
        public int size, flags;
        public IntPtr handle;
        public Point pt;
    }
    [StructLayout(LayoutKind.Sequential)] struct CursorImage {
        public int kind,x,y;
        public IntPtr mask,color;
    }
    [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
    [DllImport("user32.dll",SetLastError=true)] static extern bool GetCursorInfo(ref CursorState info);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int mouseButton);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr LoadCursor(IntPtr instance,IntPtr name);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr LoadImage(IntPtr inst,string name,int kind,int w,int h,int flags);
    [DllImport("user32.dll",SetLastError=true)] static extern bool SetSystemCursor(IntPtr image,int id);
    [DllImport("user32.dll",SetLastError=true)] static extern bool GetIconInfo(IntPtr image,out CursorImage info);
    [DllImport("user32.dll")] static extern bool DestroyCursor(IntPtr image);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr image);
    [DllImport("gdi32.dll")] static extern int GetBitmapBits(IntPtr bitmap,int length,byte[] buffer);

    static readonly byte[] bits=new byte[192*192*4];
    static readonly ulong[,] keys=new ulong[Names.Length,3];
    static readonly IntPtr[] handles=new IntPtr[Names.Length];
    internal static bool Supports(int index) {return index>=0 && index<Names.Length && index!=2 && index!=3;}
    internal static bool Pressed() {return GetAsyncKeyState(1)<0;}
    static IntPtr SystemHandle(int i) {return LoadCursor(IntPtr.Zero,new IntPtr(Ids[i]));}
    internal static int Current(out Point point) {
        point=Point.Empty;
        CursorState state=new CursorState();
        state.size=Marshal.SizeOf(state);
        if(!GetCursorInfo(ref state) || (state.flags&1)==0 || state.handle==IntPtr.Zero)return -1;
        point=state.pt;
        return Array.IndexOf(handles,state.handle);
    }
    static string InstalledFile(int i) {
        return Path.Combine(root,Names[i].ToLowerInvariant()+((i==0 || i==2 || i==3)?".ani":".cur"));
    }
    static string FileFor(int i,Pose stage) {
        string name=Names[i].ToLowerInvariant();
#if SOFT
        if(stage==Pose.Idle)return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Core",name+((i==2 || i==3)?".ani":".cur"));
#else
        if(stage==Pose.Idle)return InstalledFile(i);
#endif
        return Path.Combine(motion,name+(stage==Pose.Down?"-down.ani":"-up.ani"));
    }
    internal static bool Selected() {
        using(var k=Registry.CurrentUser.OpenSubKey(@"Control Panel\Cursors")) {
            if(k==null || (string)k.GetValue("")!="Codex Pulse Native")return false;
            for(int i=0;i<Names.Length;i++)
                if(!String.Equals((string)k.GetValue(Names[i]),InstalledFile(i),StringComparison.OrdinalIgnoreCase))return false;
        }
        return true;
    }
    static IntPtr Load(int i,Pose stage,int size) {
        return LoadFile(FileFor(i,stage),size);
    }
    static IntPtr LoadFile(string file,int size) {
        IntPtr p=LoadImage(IntPtr.Zero,file,2,size,size,0x10);
        if(p==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error(),file);
        return p;
    }
    // Inspect the cursor bitmap itself. No desktop pixels or click coordinates.
    static ulong Shape(IntPtr handle) {
        CursorImage img;
        if(!GetIconInfo(handle,out img))return 0;
        try {
            int len=GetBitmapBits(img.color,bits.Length,bits);
            if(len<4)return 0;
            ulong value=(ulong)(len+img.x*1024+img.y);
            unchecked {for(int k=0;k<len;k+=13)value=(value^bits[k])*1099511628211UL;}
            return value;
        } finally {
            DeleteObject(img.color);DeleteObject(img.mask);
        }
    }
    static ulong FileKey(int i,Pose stage,int size) {
        IntPtr p=Load(i,stage,size);
        try{return Shape(p);} finally{DestroyCursor(p);}
    }
    internal static void Prepare() {
        if(!Selected())throw new InvalidOperationException("未选择 Codex Pulse Native。");
#if SMOOTH
        InitCache();
#endif
        for(int i=0;i<Names.Length;i++) {
            handles[i]=SystemHandle(i);
#if FLUID
            if(Supports(i))ReadFrames(i);
            keys[i,0]=FileKey(i,Pose.Idle,Canvas);
            if(keys[i,0]==0)throw new InvalidDataException(Names[i]);
#else
            for(int j=0;j<(Supports(i)?3:1);j++) {
#if SMOOTH
                keys[i,j]=Warm(i,(Pose)j);
#else
                keys[i,j]=FileKey(i,(Pose)j,Canvas);
#endif
                if(keys[i,j]==0)throw new InvalidDataException(Names[i]);
            }
#endif
        }
    }
    static void Replace(int role,Pose stage) {
        // LR_LOADFROMFILE without LR_SHARED hands an unshared handle to Windows.
#if SMOOTH
        Submit(role,Take(role,stage));
#elif FLUID
        Submit(role,Load(role,stage,Canvas));
#else
        ReplaceFile(role,FileFor(role,stage));
#endif
    }
    static void ReplaceFile(int role,string path) {
        Submit(role,LoadFile(path,192));
    }
    static void Submit(int role,IntPtr image) {
        if(!SetSystemCursor(image,Ids[role]))throw new Win32Exception();
        handles[role]=SystemHandle(role);
    }
    internal static bool Is(int role,Pose stage) {
        return Shape(SystemHandle(role))==keys[role,(int)stage];
    }
    internal static void ResumeNativeSize() {
        if(!Selected())return;
        int n=SystemInformation.CursorSize.Width;
        for(int i=0;i<Names.Length;i++) {
            ulong actual=Shape(SystemHandle(i));
            if(actual==keys[i,0])continue;
            bool interrupted=Supports(i) && (actual==keys[i,1] || actual==keys[i,2]);
            // Never displace an unrelated pointer owned by another program.
            if(interrupted || (n>0 && n<192 && actual==FileKey(i,Pose.Idle,n)))
                Replace(i,Pose.Idle);
        }
    }
    internal static void Apply(int i,Pose stage) {
        if(!Supports(i) || !Selected())return;
        ulong current=Shape(SystemHandle(i));
        if(current==keys[i,(int)stage])return;
        if(current!=keys[i,0] && current!=keys[i,1] && current!=keys[i,2])return;
        Replace(i,stage);
    }
}

sealed class PulseContext : ApplicationContext {
#if SOFT
    readonly GlowLayer layer=new GlowLayer();
#endif
    readonly NotifyIcon tray=new NotifyIcon();
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly ToolStripMenuItem pause=new ToolStripMenuItem("暂停回弹");
    readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
    readonly Stopwatch clock=Stopwatch.StartNew();
#if FLUID
    readonly FluidMotion motion=new FluidMotion();
    readonly FrameClock pacer=new FrameClock();
#else
    readonly Motion motion=new Motion(Native.Apply);
#endif
    readonly EventWaitHandle stop;
    long nextCheck;
    bool closing;
    public PulseContext(EventWaitHandle control) {
        stop=control;
#if !SOFT
        Native.ResumeNativeSize();
#endif
        tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Text="Codex Pulse · 点击回弹";
#if SOFT
        tray.Text="Codex Pulse · 分层柔光";
#endif
        menu.Items.Add(pause);
        menu.Items.Add("退出",null,delegate{ExitThread();});
        pause.Click+=delegate{
            motion.Reset();pause.Checked=!pause.Checked;
            pause.Text=pause.Checked?"继续回弹":"暂停回弹";
            tray.Text=pause.Checked?"Codex Pulse · 已暂停":"Codex Pulse · 点击回弹";
        };
        tray.ContextMenuStrip=menu;
        tray.Visible=true;
        timer.Interval=12;
        timer.Tick+=Tick;
#if FLUID
        Application.Idle+=Animate;
#endif
        timer.Start();
    }
#if FLUID
    void Animate(object sender,EventArgs e) {
        while(!closing && motion.Moving && pacer.WaitForFrame(true)) Tick(sender,e);
    }
#endif
    void Tick(object sender,EventArgs e) {
            try {
#if FLUID
                if(motion.Moving && !pacer.Due)return;
                pacer.Next();
#endif
                long now=clock.ElapsedMilliseconds;
                if(now>=nextCheck) {
                    nextCheck=now+500;
                    if(stop.WaitOne(0) || !Native.Selected()) {ExitThread();return;}
#if SOFT
                    Native.RefreshRoles();
#endif
                }
                Point point;
                bool pressed=!pause.Checked && Native.Pressed();
#if FLUID
                int role=Native.Current(out point);
                motion.Step(pressed,Native.Supports(role) && Native.Active(role)?role:-1,clock.Elapsed.TotalMilliseconds);
                layer.Draw(point,role,motion.Scale,now);
#elif SOFT
                int role=Native.Current(out point);
                motion.Step(pressed,Native.Supports(role)?role:-1,now);
                layer.Draw(point,role,motion.Scale(now),now);
#else
                int role=(pressed || motion.Role>=0)?Native.Current(out point):-1;
                motion.Step(pressed,Native.Supports(role)?role:-1,now);
#endif
            } catch(Exception) {ExitThread();}
    }
    public void Finish(){
        if(closing)return;
        closing=true;
#if FLUID
        Application.Idle-=Animate;
        pacer.Dispose();
#endif
        timer.Stop();
        try{motion.Reset();}
        finally{
#if SOFT
            layer.Dispose();
#endif
            timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();
        }
    }
    protected override void ExitThreadCore(){Finish();base.ExitThreadCore();}
}

static class Program {
    const string instance=@"Local\CodexPulseNativeBounce1";
    const string quit=@"Local\CodexPulseNativeBounce1Stop";
    static void Require(bool ok,string name) {if(!ok)throw new InvalidOperationException(name);}
    static void TestTiming() {
        int changes=0;
        var m=new Motion(delegate(int n,Pose p){changes++;});
        m.Step(true,0,0); m.Step(false,0,20);
        Require(m.State==Pose.Down,"tap");
        m.Step(false,0,Motion.PressMs);Require(m.State==Pose.Up,"release");
        m.Step(false,0,Motion.PressMs+Motion.ReturnMs);Require(m.State==Pose.Idle && changes==3,"idle");
        m.Step(true,14,500);m.Step(true,14,4800);Require(m.State==Pose.Down && changes==4,"hold");
        m.Step(false,14,4900);m.Step(true,14,4950);Require(m.State==Pose.Down,"repeat");
        m.Step(true,5,4970);Require(m.State==Pose.Idle,"drag role change");
        m.Step(false,5,5010);m.Step(true,0,5050);m.Reset();
        Require(m.State==Pose.Idle && changes==9,"exit");
        Require(!Native.Supports(2) && !Native.Supports(3),"spinners");
    }
    static void TestTransitions() {
        TestTiming();
        foreach(int role in new int[]{0,14,5}) {
            Require(Native.Is(role,Pose.Idle),"Unexpected initial pointer");
            var m=new Motion(Native.Apply);
            try {
                m.Step(true,role,0);Thread.Sleep(110);
                Require(Native.Is(role,Pose.Down),"press");
                m.Step(true,role,250);Require(Native.Is(role,Pose.Down),"hold");
                m.Step(false,role,310);Thread.Sleep(30);
                Require(Native.Is(role,Pose.Up),"release");
                m.Step(false,role,310+Motion.ReturnMs);Require(Native.Is(role,Pose.Idle),"restore");
                for(int i=0;i<5;i++) {
                    long t=650+i*150;
                    m.Step(true,role,t);m.Step(false,role,t+15);m.Step(false,role,t+Motion.PressMs);
                    Require(Native.Is(role,Pose.Up),"repeat");
                }
                m.Step(true,role,1520);
            } finally {Native.Apply(role,Pose.Idle);}
            Require(Native.Is(role,Pose.Idle),"exit restore");
        }
    }
    [STAThread] static int Main(string[] args) {
        string action=args.Length==0?"":args[0];
        try {
            Native.SetProcessDPIAware();
            if(action=="--timing"){TestTiming();return 0;}
            if(action=="--stop") {
                EventWaitHandle signal;
                if(EventWaitHandle.TryOpenExisting(quit,out signal))using(signal){signal.Set();}
                return 0;
            }
            bool first;
            using(var mutex=new Mutex(true,instance,out first)) {
                if(!first)return 3;
                if(!Native.Selected())return 4;
#if SMOOTH
                try {
#endif
                Native.Prepare();
                if(action=="--check")return 0;
#if SOFT
                try {
                    Native.StartLayer();
#endif
#if FLUID
                if(action=="--desktop-test"){FluidMotion.Test();return 0;}
#else
                if(action=="--desktop-test"){TestTransitions();return 0;}
#endif
                Application.EnableVisualStyles();
                using(var stop=new EventWaitHandle(false,EventResetMode.ManualReset,quit))
                using(var app=new PulseContext(stop)) {
                    try{Application.Run(app);}
                    finally{app.Finish();}
                }
#if SOFT
                } finally {Native.RestoreRegistered();}
#endif
#if SMOOTH
                } finally {Native.FreeCache();}
#endif
            }
            return 0;
        } catch(Exception e) {
            if(action.StartsWith("--") && action!="--login") Console.Error.WriteLine(e.Message);
            else if(action!="--login") MessageBox.Show(e.Message,"Codex Pulse");
            return 1;
        }
    }
}
