"""Validate locally generated files with Win32. No system cursor replacement."""
from pathlib import Path
import sys,ctypes as c
from check import names,files,spec,render,u,verify
from scheme import dest

if not __debug__:raise RuntimeError('Validation requires Python without -O')
root=Path(__file__).resolve().parent
native=root/'Native'
app=root/'Soft'
size=64
verify(native)
count=0
def check_idle(p,n,target):
    global count
    h=u.LoadImageW(None,str(p),2,size,size,16)
    assert h and spec(h)==target,p
    try:
        shots=render(h,size,range(n))
        assert all(any(frame) for frame in shots)
        if n>1:assert len(set(shots))>=n//2,p
        for fr in shots:
            alpha=fr[3::4]
            # A 48 px source with a 2 px margin for interpolation on rebound.
            low,high=size//2-27,size//2+27
            assert not any(alpha[:low*size]) and not any(alpha[high*size:]),p
            for i in range(low*size,high*size,size):
                assert not any(alpha[i:i+low]) and not any(alpha[i+high:i+size]),p
        count+=n
        return shots
    finally:u.DestroyCursor(h)

make=u.CreateIconFromResourceEx
make.restype=c.c_void_p
make.argtypes=[c.c_char_p,c.c_uint,c.c_int,c.c_uint,c.c_int,c.c_int,c.c_uint]
resources=[]
for name,src in zip(names,files):
    cursor=native/src
    registered=u.LoadImageW(None,str(cursor),2,192,192,16)
    assert registered,src
    _,x,y=spec(registered,True)
    target=(64,x-64,y-64)
    spinner=name in ('Wait','AppStarting')
    core=app/'Core'/('arrow.cur' if name=='Arrow' else src)
    resources.extend([cursor,core])
    idle=check_idle(core,30 if spinner else 1,target)
    if spinner:continue
    path=app/'Frames'/(name.lower()+'.frames')
    resources.append(path)
    data=path.read_bytes()
    length=44+64*64*4+64*8
    assert len(data)==71*length
    areas=[]
    for j in range(71):
        chunk=data[j*length:(j+1)*length]
        h=make(chunk,length,False,0x30000,64,64,0)
        assert h and spec(h)==target,(name,spec(h),target)
        try:
            frame=render(h,size,[0])[0]
            if j==58:assert frame==idle[0],name
            alpha=frame[3::4]
            assert not any(alpha[:5*64]) and not any(alpha[59*64:])
            assert all(not any(alpha[i:i+5]) and not any(alpha[i+59:i+64]) for i in range(0,4096,64))
            areas.append(sum(alpha))
        finally:u.DestroyCursor(h)
        count+=1
    assert areas[0]<areas[58]<areas[-1]
    if name=='Arrow':
        print('Arrow: %d distinct size levels, hotspot %s'%(len(set(areas)),target[1:]))
        assert areas==sorted(areas)

assert len(resources)==49 and count==1140
if '--installed' in sys.argv:
    for path in resources:
        assert path.read_bytes()==(dest.parent/path.relative_to(root)).read_bytes(),path
    print('49 resources match the local installation')
print('PASS',count,'layered frames, 17 hotspots, 15 neutral poses, transparent margins')
