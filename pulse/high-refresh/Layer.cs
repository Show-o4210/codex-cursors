using System;
using System.IO;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

sealed partial class Motion {
    static double Ease(double t) {return t*t*(3-2*t);}
    internal double Scale(long now) {
#if SMOOTH
        double elapsed=now-since;
        if(State==Pose.Down)return 1-.058*Ease(Math.Min(1,(elapsed*.06+.65)/7.65));
        if(State!=Pose.Up)return 1;
        double step=Math.Min(19,elapsed*.06);
        return step<=10?.942+.067*Ease(step/10):1+.009*(1-Ease((step-10)/9));
#else
        if(State==Pose.Down) return 1-.058*(1-Math.Pow(1-Math.Min(1,(now-since)/86.0),2));
        if(State!=Pose.Up) return 1;
        double t=Math.Min(1,(now-since)/240.0);
        return 1-.058*Math.Cos(1.45*Math.PI*t)*Math.Exp(-3.25*t)*(1-t);
#endif
    }
}

static partial class Native {
    static readonly Point[] offsets=new Point[Names.Length];
    static readonly bool[] active=new bool[Names.Length];
    static readonly ulong[] full=new ulong[Names.Length], compact=new ulong[Names.Length];
    static int tick;
    internal static bool Active(int i){return i>=0 && active[i];}
    internal static Point Offset(int i){return offsets[i];}
    static ulong InstalledKey(int i,int n) {
        IntPtr p=LoadFile(InstalledFile(i),n);
        try{return Shape(p);}finally{DestroyCursor(p);}
    }
    static bool Ours(int i,ulong actual) {
        return actual!=0 && (actual==keys[i,0] || actual==keys[i,1] || actual==keys[i,2]);
    }
    internal static void StartLayer() {
        int n=SystemInformation.CursorSize.Width;
        for(int i=0;i<Names.Length;i++) {
            full[i]=InstalledKey(i,192);
            compact[i]=n>0 && n<192?InstalledKey(i,n):full[i];
            IntPtr p=Load(i,Pose.Idle,Canvas);
            try {
                CursorImage info;
                if(!GetIconInfo(p,out info))throw new Win32Exception();
                offsets[i]=new Point(Canvas/2-info.x,Canvas/2-info.y);
                DeleteObject(info.mask);DeleteObject(info.color);
            } finally {DestroyCursor(p);}
            if(full[i]==0 || compact[i]==0 || full[i]==keys[i,0])throw new InvalidDataException(Names[i]);
        }
        if(!Selected())throw new InvalidOperationException("指针方案已变更。");
        for(int i=0;i<Names.Length;i++) Refresh(i,true);
        if(!active[0])throw new InvalidOperationException("当前箭头不匹配，已保留用户指针。");
    }
    static void Refresh(int i,bool starting) {
        handles[i]=SystemHandle(i);
        ulong image=Shape(handles[i]);
        active[i]=Ours(i,image);
        // Skip any custom cursor that another application has installed.
        if(image==full[i] || image==compact[i] || (starting && active[i] && image!=keys[i,0])) {
            Replace(i,Pose.Idle);
            active[i]=Is(i,Pose.Idle);
            if(!active[i]) {
                if(Selected())ReplaceFile(i,InstalledFile(i));
                throw new InvalidDataException(Names[i]);
            }
        }
    }
    internal static void RefreshRoles() {
        // Sample a few shapes per second, including the standard arrow.
        int i=tick++%Names.Length;
        Refresh(i,false);
        if(i!=0) Refresh(0,false);
    }
    internal static void RestoreRegistered() {
        if(!Selected())return;
        Exception error=null;
        for(int i=0;i<Names.Length;i++) {
            try {
                if(active[i] && Ours(i,Shape(SystemHandle(i))))ReplaceFile(i,InstalledFile(i));
            } catch(Exception e) {error=e;}
            active[i]=false;
        }
        if(error!=null)throw error;
    }
}

// Windows continues to render the native pointer. Only the diffuse light is
// composed here. No screen capture, activation, keyboard or mouse messages.
sealed class GlowLayer : Form {
    const int R=144, N=R*2;
    [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend {
        public byte op,flags,opacity,format;
    }
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr device);
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,int[] header,uint colors,out IntPtr pixels,IntPtr section,uint offset);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr image);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr image);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr screen,
        ref Point pos,ref Size size,IntPtr dc,ref Point src,int color,ref Blend blend,int flags);
    IntPtr dc,bitmap,prior,pixels;
    int lastSigma=-1,lastAlpha=-1;
    Point lastPos;
    readonly int[] frame=new int[N*N];
    readonly double[] threshold=new double[N*N], weights=new double[N];
    static double Fract(double x){return x-Math.Floor(x);}
    internal GlowLayer() {
        FormBorderStyle=FormBorderStyle.None;
        ShowInTaskbar=false;TopMost=true;
        StartPosition=FormStartPosition.Manual;
        Bounds=new Rectangle(-N,-N,N,N);
        dc=CreateCompatibleDC(IntPtr.Zero);
        if(dc==IntPtr.Zero)throw new Win32Exception();
        bitmap=CreateDIBSection(dc,new int[]{40,N,-N,0x200001,0,0,0,0,0,0},0,out pixels,IntPtr.Zero,0);
        if(bitmap==IntPtr.Zero){DeleteDC(dc);dc=IntPtr.Zero;throw new Win32Exception();}
        prior=SelectObject(dc,bitmap);
        for(int y=0;y<N;y++)for(int x=0;x<N;x++)
            threshold[y*N+x]=Fract(52.982*Fract(.06711056*x+.00583715*y));
    }
    protected override CreateParams CreateParams {
        get {
            CreateParams cp=base.CreateParams;
            cp.ExStyle|=0x80000|0x20|0x80|0x08000000;
            return cp;
        }
    }
    protected override bool ShowWithoutActivation {get{return true;}}
    void PaintLight(int sigma,int alpha) {
        double s=sigma/(double)Precision;
        for(int x=0;x<N;x++)weights[x]=Math.Exp(-Math.Pow((x+.5-R)/s,2)*.5);
        for(int y=0;y<N;y++)for(int x=0;x<N;x++){
            int i=y*N+x;
            // Use one shared rounding threshold to keep BGRA premultiplied.
            double a=alpha*weights[y]*weights[x], t=threshold[i];
            frame[i]=((int)(a+t)<<24)|((int)(a*(49.0/255)+t)<<16)|
                      ((int)(a*(154.0/255)+t)<<8)|(int)(a*(251.0/255)+t);
        }
        Marshal.Copy(frame,0,pixels,frame.Length);
    }
#if FLUID
    const int Precision=64;
#else
    const int Precision=4;
#endif
    internal void Draw(Point point,int role,double scale,long now) {
        if(!Native.Active(role)){if(Visible)Hide();return;}
        Point shift=Native.Offset(role);
#if SMOOTH || FLUID
        // Avoid jumping one whole pixel on either side of half-pixel offsets.
        Point dest=new Point(point.X+shift.X-R,point.Y+shift.Y-R);
#else
        Point dest=new Point(point.X+(int)Math.Round(shift.X*scale)-R,point.Y+(int)Math.Round(shift.Y*scale)-R);
#endif
        double wave=Math.Sin(now*Math.PI/1400);
        int strength=role==0?108:role>=4 && role<=6?55:99;
        int sigma=(int)Math.Round(Precision*33*scale*(1+.035*wave));
        int alpha=(int)Math.Round(strength*(1+.095*wave));
        if(sigma!=lastSigma || alpha!=lastAlpha) PaintLight(sigma,alpha);
        else if(Visible && lastPos==dest)return;
        Size size=new Size(N,N);
        Point src=Point.Empty;
        Blend blend=new Blend{opacity=255,format=1};
        if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref dest,ref size,dc,ref src,0,ref blend,2))throw new Win32Exception();
        lastSigma=sigma;lastAlpha=alpha;lastPos=dest;
        if(!Visible)Show();
    }
    protected override void Dispose(bool disposing) {
        if(disposing && dc!=IntPtr.Zero) {
            SelectObject(dc,prior);DeleteObject(bitmap);DeleteDC(dc);dc=IntPtr.Zero;
        }
        base.Dispose(disposing);
    }
}
