// Compile with the .NET Framework C# compiler. No hooks, background service,
// network, registry writes, or automatic activation at startup.
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Tune {
    internal double light=42, spread=33, depth=9.5, period=2.8, shrink=5.8, release=240;
    internal Tune(string path) {
        if(!File.Exists(path) || new FileInfo(path).Length>4096) return;
        foreach(string line in File.ReadAllLines(path)) {
            string[] pair=line.Split('=');
            double n;
            if(pair.Length!=2 || !Double.TryParse(pair[1],NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,out n) || Double.IsNaN(n) || Double.IsInfinity(n)) continue;
            switch(pair[0]) {
                case "light": if(n>=0 && n<=80) light=n; break;
                case "spread": if(n>=16 && n<=55) spread=n; break;
                case "depth": if(n>=0 && n<=25) depth=n; break;
                case "period": if(n>=1 && n<=6) period=n; break;
                case "shrink": if(n>=0 && n<=16) shrink=n; break;
                case "release": if(n>=100 && n<=500) release=n; break;
            }
        }
    }
}

internal sealed class Motion {
    bool down;
    double start=-1000, origin, held;
    internal double Scale, Sigma, Alpha;
    internal void Step(Tune p,double ms,bool pressed) {
        if(pressed!=down && (pressed || ms-start>=86)) {
            origin=held;
            if(down && ms-start>=86) origin=1;
            start=ms;
            down=pressed;
        }
        double t=Math.Min(1,(ms-start)/(down?86:p.release));
        held=down ? 1-(1-origin)*Math.Pow(1-t,3) : origin*Math.Cos(t*Math.PI*1.45)*Math.Exp(-5.2*t)*(1-t);
        double wave=Math.Sin(ms*Math.PI*.002/p.period)*p.depth*.01;
        Scale=1-held*p.shrink*.01;
        Sigma=p.spread*Scale*(1+wave*.37);
        Alpha=p.light*.01*(1+wave);
    }
}

internal static class Win {
    internal const int Normal=32512;
    [StructLayout(LayoutKind.Sequential)] internal struct CursorState {
        public int size, flags;
        public IntPtr cursor;
        public Point point;
    }
    [StructLayout(LayoutKind.Sequential)] internal struct IconInfo {
        public int isIcon,hotX,hotY;
        public IntPtr mask,color;
    }
    [StructLayout(LayoutKind.Sequential,Pack=1)] internal struct Blend {
        public byte op, flags, opacity, format;
    }
    [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] internal static extern bool GetCursorInfo(ref CursorState state);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern IntPtr LoadCursor(IntPtr instance, IntPtr name);
    [DllImport("user32.dll",SetLastError=true)] internal static extern IntPtr CreateIconIndirect(ref IconInfo input);
    [DllImport("user32.dll",SetLastError=true)] internal static extern bool SetSystemCursor(IntPtr cursor,int id);
    [DllImport("user32.dll",SetLastError=true)] internal static extern IntPtr CopyIcon(IntPtr cursor);
    [DllImport("user32.dll")] internal static extern bool DestroyCursor(IntPtr cursor);
    [DllImport("user32.dll",SetLastError=true)] internal static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr screen,
        ref Point pos,ref Size size,IntPtr dc,ref Point src,int color,ref Blend blend,int flags);
    [DllImport("gdi32.dll")] internal static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] internal static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] internal static extern IntPtr CreateBitmap(int w,int h,uint planes,uint bits,IntPtr data);
    [DllImport("gdi32.dll")] internal static extern IntPtr SelectObject(IntPtr dc,IntPtr item);
    [DllImport("gdi32.dll")] internal static extern bool DeleteObject(IntPtr obj);
    internal static IntPtr NormalHandle() {return LoadCursor(IntPtr.Zero,new IntPtr(Normal));}
}

// A full, visible arrow is used even if the app stops unexpectedly.
// Only the normal pointer is ever replaced and only after explicit activation.
internal sealed class Arrows : IDisposable {
    readonly IntPtr[] frames = new IntPtr[9];
    IntPtr original;
    int previous=-1;
    readonly double shrink;
    internal Arrows(Tune tune) {
        shrink=tune.shrink;
        try {
            using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("arrow.png"))
            using(Bitmap source=new Bitmap(s)) {
                for(int i=0;i<frames.Length;i++) frames[i]=Create(source,(float)(1-i*.02));
            }
        } catch {Dispose();throw;}
    }
    static IntPtr Create(Bitmap src,float factor) {
        // A 32-physical-pixel canvas at reference size. The rounded tip starts
        // one pixel inside the square. Keep the hotspot still while scaling.
        using(Bitmap bitmap=new Bitmap(32,32,PixelFormat.Format32bppArgb)) {
            using(Graphics g=Graphics.FromImage(bitmap)) {
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                g.DrawImage(src,0f,0f,32f*factor,32f*factor);
            }
            Win.IconInfo info=new Win.IconInfo();
            info.hotX=1; info.hotY=1;
            info.mask=Win.CreateBitmap(32,32,1,1,IntPtr.Zero);
            info.color=bitmap.GetHbitmap(Color.FromArgb(0));
            try {
                IntPtr cursor=Win.CreateIconIndirect(ref info);
                if(cursor==IntPtr.Zero) throw new Win32Exception();
                return cursor;
            } finally {Win.DeleteObject(info.mask);Win.DeleteObject(info.color);}
        }
    }
    static void Replace(IntPtr src) {
        // Windows takes ownership of the supplied copy, never the backup.
        IntPtr copy=Win.CopyIcon(src);
        if(copy==IntPtr.Zero || !Win.SetSystemCursor(copy,Win.Normal)) throw new Win32Exception();
    }
    internal void Begin() {
        original=Win.CopyIcon(Win.NormalHandle());
        if(original==IntPtr.Zero) throw new Win32Exception();
        Set(1);
    }
    internal void Set(double scale) {
        int level=shrink==0?0:Math.Min(8,Math.Max(0,(int)Math.Round((1-scale)*50)));
        if(level==previous) return;
        Replace(frames[level]);
        previous=level;
    }
    public void Dispose() {
        if(original!=IntPtr.Zero) {
            if(previous>=0) Replace(original);
            Win.DestroyCursor(original);
            original=IntPtr.Zero;
        }
        for(int i=0;i<frames.Length;i++) if(frames[i]!=IntPtr.Zero) {
            Win.DestroyCursor(frames[i]);
            frames[i]=IntPtr.Zero;
        }
    }
}

internal sealed class Halo : Form {
    readonly IntPtr dc;
    IntPtr old, handle;
    readonly int radius;
    int lastSigma=-1, lastAlpha=-1;
    Point lastPos;
    internal Halo(Tune tune) {
        radius=(int)Math.Ceiling(tune.spread*3.7);
        FormBorderStyle=FormBorderStyle.None;
        ShowInTaskbar=false;TopMost=true;
        StartPosition=FormStartPosition.Manual;
        Bounds=new Rectangle(-2*radius,-2*radius,2*radius,2*radius);
        dc=Win.CreateCompatibleDC(IntPtr.Zero);
        if(dc==IntPtr.Zero) throw new Win32Exception();
    }
    protected override CreateParams CreateParams {
        get {
            CreateParams cp=base.CreateParams;
            // Layered, mouse-transparent, tool window, no activation.
            cp.ExStyle|=0x80000|0x20|0x80|0x08000000;
            return cp;
        }
    }
    protected override bool ShowWithoutActivation {get{return true;}}
    internal static Bitmap MakeDisk(int r, double sigma) {
        int n=r*2;
        Bitmap b=new Bitmap(n,n,PixelFormat.Format32bppArgb);
        double[] part=new double[n];
        for(int i=0;i<n;i++) part[i]=Math.Exp(-Math.Pow((i+.5-r)/sigma,2)*.5);
        int[] rgba=new int[n*n];
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            rgba[y*n+x]=((int)(255*part[x]*part[y]+.5)<<24)|0x319afb;
        BitmapData bits=b.LockBits(new Rectangle(0,0,n,n),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
        try {Marshal.Copy(rgba,0,bits.Scan0,rgba.Length);}
        finally {b.UnlockBits(bits);}
        return b;
    }
    internal void Render(Point focus,Motion motion,bool show=true) {
        int sigma=(int)Math.Round(motion.Sigma*3);
        int alpha=(int)Math.Round(motion.Alpha*255);
        Point dest=new Point(focus.X+(int)Math.Round(10*motion.Scale)-radius,
                             focus.Y+(int)Math.Round(11.5*motion.Scale)-radius);
        if(Visible && lastAlpha==alpha && lastSigma==sigma && lastPos==dest) return;
        if(sigma!=lastSigma) {
            using(Bitmap b=MakeDisk(radius,sigma/3.0)) {
                IntPtr next=b.GetHbitmap(Color.FromArgb(0));
                IntPtr prior=Win.SelectObject(dc,next);
                if(handle==IntPtr.Zero)old=prior;
                else Win.DeleteObject(handle);
                handle=next;
            }
        }
        Size size=new Size(radius*2,radius*2);
        Point src=Point.Empty;
        Win.Blend blend=new Win.Blend {opacity=(byte)alpha,format=1};
        if(!Win.UpdateLayeredWindow(Handle,IntPtr.Zero,ref dest,ref size,dc,ref src,0,ref blend,2))
            throw new Win32Exception();
        lastSigma=sigma;lastAlpha=alpha;lastPos=dest;
        if(show && !Visible) Show();
    }
    protected override void Dispose(bool disposing) {
        if(disposing && handle!=IntPtr.Zero) {
            Win.SelectObject(dc,old); Win.DeleteObject(handle);
            handle=IntPtr.Zero;
        }
        if(disposing && !IsDisposed) Win.DeleteDC(dc);
        base.Dispose(disposing);
    }
}
