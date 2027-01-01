using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

static partial class Native {
    const int FrameBytes=4+40+64*64*4+64*8;
    static readonly byte[][][] strip=new byte[17][][];
    [DllImport("user32.dll",SetLastError=true)]
    static extern IntPtr CreateIconFromResourceEx(byte[] data,int length,bool icon,int version,int width,int height,uint flags);
    internal static void ReadFrames(int role) {
        string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Frames",Names[role].ToLowerInvariant()+".frames");
        byte[] data=File.ReadAllBytes(path);
        if(data.Length!=FrameBytes*71)throw new InvalidDataException(path);
        strip[role]=new byte[71][];
        for(int j=0;j<71;j++) {
            int p=FrameBytes*j;
            if(BitConverter.ToInt32(data,p+4)!=40 || BitConverter.ToInt32(data,p+8)!=64 ||
               BitConverter.ToInt32(data,p+12)!=128 || BitConverter.ToInt32(data,p+16)!=0x200001)
                throw new InvalidDataException(path);
            strip[role][j]=new byte[FrameBytes];
            Buffer.BlockCopy(data,p,strip[role][j],0,FrameBytes);
        }
    }
    internal static bool Present(int role,int level) {
        // Check for another program taking over before changing a role.
        ulong current=Shape(SystemHandle(role));
        if(!Ours(role,current))return false;
        if(level==58 && current==keys[role,0])return true;
        IntPtr h=CreateIconFromResourceEx(strip[role][level],FrameBytes,false,0x30000,64,64,0);
        if(h==IntPtr.Zero)throw new Win32Exception();
        ulong shape=Shape(h);
        if(shape==0){DestroyCursor(h);throw new InvalidDataException(Names[role]);}
        if(shape==current){DestroyCursor(h);return true;}
        Submit(role,h);
        keys[role,1]=shape;
        return true;
    }
}

// A single timer, armed only during a transition. Avoid changing the machine's
// timer resolution or spinning a CPU core while the desktop is idle.
sealed class FrameClock : IDisposable {
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern IntPtr CreateWaitableTimerEx(IntPtr attr,string name,uint flags,uint access);
    [DllImport("kernel32.dll")] static extern bool SetWaitableTimer(IntPtr handle,ref long due,int period,IntPtr cb,IntPtr arg,bool resume);
    [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr handle,uint timeout);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    [DllImport("user32.dll")] static extern uint MsgWaitForMultipleObjectsEx(uint count,ref IntPtr handle,uint ms,uint mask,uint flags);
    IntPtr timer;
    long next;
    static readonly long period=Stopwatch.Frequency/200;
    public FrameClock() {
        timer=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x100002);
        if(timer==IntPtr.Zero)timer=CreateWaitableTimerEx(IntPtr.Zero,null,0,0x100002);
        if(timer==IntPtr.Zero)throw new Win32Exception();
    }
    public bool Due { get {return Stopwatch.GetTimestamp()>=next;} }
    public void Next() {
        long t=Stopwatch.GetTimestamp();
        next=(next==0 || t-next>period)?t+period:next+period;
    }
    public bool WaitForFrame(bool pump) {
        long remaining=next-Stopwatch.GetTimestamp();
        if(remaining<=0)return true;
        long due=-Math.Max(1,remaining*10000000L/Stopwatch.Frequency);
        if(!SetWaitableTimer(timer,ref due,0,IntPtr.Zero,IntPtr.Zero,false))return false;
        return (pump?MsgWaitForMultipleObjectsEx(1,ref timer,12,0x4ff,4):WaitForSingleObject(timer,12))==0;
    }
    public void Dispose(){if(timer!=IntPtr.Zero)CloseHandle(timer);timer=IntPtr.Zero;}
}

sealed class FluidMotion {
    int role=-1,level=58;
    bool wasPressed,down;
    double start,origin;
    internal bool Moving {get;private set;}
    internal double Scale=1;
    internal void Reset() {
        if(role>=0 && level!=58 && Native.Selected())Native.Present(role,58);
        role=-1;level=58;Moving=false;Scale=1;
    }
    internal void Step(bool pressed,int current,double now) {
        bool edge=pressed && !wasPressed;
        wasPressed=pressed;
        if(role>=0 && current!=role)Reset();
        if(edge && current>=0 && (role<0 || !down) && Native.Selected()) {
            role=current;down=true;start=now;origin=Scale;Moving=true;
        }
        if(role<0)return;
        double elapsed=now-start;
        if(down) {
            double t=Math.Min(1,elapsed/86);
            Scale=.942+(origin-.942)*(1-t)*(1-t);
            if(t>=1) {
                if(pressed)Moving=false;
                else {down=false;Moving=true;start=now;}
            }
        } else {
            if(elapsed>=300){Reset();return;}
            double t=elapsed/300,w=Math.PI*2;
            Scale=1-.058*Math.Exp(-4.8*t)*(Math.Cos(w*t)+4.8/w*Math.Sin(w*t));
        }
        int value=Math.Max(0,Math.Min(70,(int)Math.Round(Scale*1000)-942));
        if(value!=level) {
            if(!Native.Present(role,value)){role=-1;Scale=1;Moving=false;level=58;return;}
            level=value;
        }
    }
    static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);}
    internal static void Test() {
        using(var timer=new FrameClock()) {
            foreach(int i in new int[]{0,14,5}) {
                var m=new FluidMotion();
                var clock=Stopwatch.StartNew();
                var deltas=new List<double>();
                int updates=0,previous=58;
                double last=0;
                Check(Native.Is(i,Pose.Idle),"initial");
                try {
                    do {
                        timer.WaitForFrame(false);timer.Next();
                        double t=clock.Elapsed.TotalMilliseconds;
                        m.Step(t<20,i,t);
                        if(last>0)deltas.Add(t-last);
                        if(m.level!=previous){updates++;previous=m.level;}
                        last=t;
                    } while(m.Moving && last<650);
                    Check(Native.Is(i,Pose.Idle) && !m.Moving,"tap restore");
                    deltas.Sort();
                    Console.WriteLine("{0}: {1} updates, tick median {2:F2} ms, p95 {3:F2} ms",NamesFor(i),updates,deltas[deltas.Count/2],deltas[deltas.Count*95/100]);
                    Check(updates>=15,"insufficient distinct frames");
                    m.Step(true,i,1000);m.Step(true,i,2200);
                    Check(!m.Moving && m.level==0 && !Native.Is(i,Pose.Idle),"hold");
                    m.Step(false,i,2300);m.Step(false,i,2360);
                    double before=m.Scale;
                    m.Step(true,i,2365);
                    Check(Math.Abs(before-m.Scale)<.0001,"continuous repeat");
                    m.Step(true,i,2400);m.Step(true,-1,2410);
                    Check(Native.Is(i,Pose.Idle),"drag exit");
                } finally {m.Reset();}
            }
        }
    }
    static string NamesFor(int i){return Native.Names[i];}
}
