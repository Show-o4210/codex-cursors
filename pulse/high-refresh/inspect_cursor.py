import ctypes as c, os, struct
from ctypes.wintypes import HANDLE, DWORD, BOOL, UINT, HBITMAP
from pathlib import Path
u=c.WinDLL('user32',use_last_error=True)
g=c.WinDLL('gdi32',use_last_error=True)
u.SetProcessDPIAware()
u.LoadCursorW.restype=HANDLE
u.LoadCursorW.argtypes=[HANDLE,HANDLE]
u.LoadImageW.restype=HANDLE
u.LoadImageW.argtypes=[HANDLE,c.c_wchar_p,UINT,c.c_int,c.c_int,UINT]
u.LoadCursorFromFileW.restype=HANDLE
u.LoadCursorFromFileW.argtypes=[c.c_wchar_p]
u.DestroyCursor.argtypes=[HANDLE]
class Info(c.Structure):
    _fields_=[('icon',BOOL),('x',DWORD),('y',DWORD),('mask',HBITMAP),('img',HBITMAP)]
class Bitmap(c.Structure):
    _fields_=[('type',c.c_long),('w',c.c_long),('h',c.c_long),('stride',c.c_long),('planes',c.c_ushort),('bpp',c.c_ushort),('data',c.c_void_p)]
u.GetIconInfo.argtypes=[HANDLE,c.POINTER(Info)]
g.GetObjectW.argtypes=[HANDLE,c.c_int,c.c_void_p]
g.DeleteObject.argtypes=[HANDLE]
def spec(cursor,free=False):
    if not cursor: return None
    info=Info()
    bmp=Bitmap()
    try:
        if not u.GetIconInfo(cursor,c.byref(info)): return None
        if not g.GetObjectW(info.img or info.mask,c.sizeof(bmp),c.byref(bmp)):return None
        return (bmp.w,info.x,info.y)
    finally:
        g.DeleteObject(info.mask);g.DeleteObject(info.img)
        if free:u.DestroyCursor(cursor)
