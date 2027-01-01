from inspect_cursor import spec, u, g, HANDLE, UINT, c, Path
import hashlib, struct

names=['Arrow','Help','AppStarting','Wait','Crosshair','IBeam','NWPen','No','SizeNS','SizeWE','SizeNWSE','SizeNESW','SizeAll','UpArrow','Hand','Pin','Person']
ids=[32512,32651,32650,32514,32515,32513,32631,32648,32645,32644,32642,32643,32646,32516,32649,32671,32672]
files=[n.lower()+('.ani' if n in ['Arrow','AppStarting','Wait'] else '.cur') for n in names]

u.DrawIconEx.argtypes=[HANDLE,c.c_int,c.c_int,HANDLE,c.c_int,c.c_int,UINT,HANDLE,UINT]
g.CreateCompatibleDC.argtypes=[HANDLE]
g.CreateCompatibleDC.restype=HANDLE
g.CreateBitmap.restype=HANDLE
g.SelectObject.restype=HANDLE
g.SelectObject.argtypes=[HANDLE,HANDLE]
g.GetBitmapBits.argtypes=[HANDLE,c.c_int,c.c_void_p]
g.DeleteDC.argtypes=[HANDLE]
g.PatBlt.argtypes=[HANDLE,c.c_int,c.c_int,c.c_int,c.c_int,c.c_ulong]
def render(pointer,n,frames):
    dc=g.CreateCompatibleDC(None)
    image=g.CreateBitmap(n,n,1,32,None)
    prev=g.SelectObject(dc,image)
    try:
        raw=c.create_string_buffer(4*n*n)
        results=[]
        for idx in frames:
            if not g.PatBlt(dc,0,0,n,n,0x42):raise c.WinError()
            if not u.DrawIconEx(dc,0,0,pointer,n,n,idx,None,3):raise c.WinError()
            if g.GetBitmapBits(image,len(raw),raw)!=len(raw):raise c.WinError()
            results.append(raw.raw)
        return results
    finally:
        g.SelectObject(dc,prev);g.DeleteObject(image);g.DeleteDC(dc)

def verify(folder):
    for name,f in zip(names,files):
        path=folder/f
        data=path.read_bytes()
        steps={'Arrow':42,'AppStarting':30,'Wait':30}.get(name,1)
        pos=76 if steps>1 else 0
        assert steps==1 or struct.unpack_from('<I',data,24)[0]==steps
        for i in range(struct.unpack_from('<H',data,pos+4)[0]):
            n,fx,fy=struct.unpack_from('<BxxxHH',data,pos+6+i*16)
            p=u.LoadImageW(None,str(path.resolve()),2,n,n,16)
            if not p:raise ValueError((name,n,'load'))
            try:
                assert spec(p)==(n,fx,fy),(name,spec(p),n,fx,fy)
                frames=render(p,n,range(steps))
                assert all(any(frame) for frame in frames)
                if steps>1: assert len(set(frames))>=steps//2,(name,n,len(set(frames)))
            finally: u.DestroyCursor(p)
        print(f'{f} verified {steps} frames at all sizes')
def match(folder):
    issues=[]
    for name,f,num in zip(names,files,ids):
        actual=u.LoadCursorW(None,num)
        result=spec(actual)
        if not result:
            print(name,'unavailable')
            continue
        n=result[0]
        expected=u.LoadImageW(None,str((folder/f).resolve()),2,n,n,16)
        try:
            seq={'Arrow':[0,10,21,32,41],'Wait':[0,10,29],'AppStarting':[0,10,29]}.get(name,[0])
            try:ok=result==spec(expected) and render(actual,n,seq)==render(expected,n,seq)
            except OSError:ok=False
            print(name,result,'matches' if ok else 'different; expected '+str(spec(expected)))
            if not ok:issues.append(name)
        finally:u.DestroyCursor(expected)
    return issues
if __name__=='__main__':verify(Path(__file__).resolve().parent/'Native')
