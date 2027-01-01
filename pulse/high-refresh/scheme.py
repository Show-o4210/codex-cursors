"""Install one user-scoped Windows cursor scheme, preserving the pre-existing scheme."""
from pathlib import Path
import json, os, sys, shutil, winreg as reg, time, hashlib, ctypes as c
from check import names,files,match,verify,u

key=r'Control Panel\Cursors'
scheme='Codex Pulse Native'
dest=Path(os.environ['LOCALAPPDATA'])/'CodexPulse'/'Native'
here=Path(__file__).resolve().parent
backup=here/'previous.json'
roles=['','Scheme Source',*names]
def read():
    with reg.OpenKey(reg.HKEY_CURRENT_USER,key) as k:
        return {n:list(reg.QueryValueEx(k,n)) for n in roles}
def setting(name):
    with reg.OpenKey(reg.HKEY_CURRENT_USER,key+r'\Schemes') as k:
        try:return reg.QueryValueEx(k,name)
        except FileNotFoundError:return None
def save():
    if backup.exists():raise FileExistsError(backup)
    original=read()
    if not original[''][0] or original[''][0]==scheme or setting(scheme):raise RuntimeError('Unexpected existing scheme')
    if not all(Path(os.path.expandvars(original[n][0])).is_file() for n in names):raise RuntimeError('Previous scheme missing a cursor file')
    with backup.open('x',encoding='utf8') as f:
        json.dump({'previous':original,'saved':setting(original[''][0])},f,ensure_ascii=False,indent=2)
    print('Backed up',original[''][0],backup)
def write(values):
    with reg.OpenKey(reg.HKEY_CURRENT_USER,key,0,reg.KEY_SET_VALUE) as k:
        for n in roles:
            value,kind=values[n]
            reg.SetValueEx(k,n,0,kind,value)
        reg.FlushKey(k)
    if not u.SystemParametersInfoW(0x57,0,None,2):raise c.WinError()
    time.sleep(.3)
    if read()!=values:raise RuntimeError('Registry verification failed')
def previous():
    data=json.loads(backup.read_text(encoding='utf8'))
    old=data['previous']
    if data['saved']!=list(setting(old[''][0]) or []):raise RuntimeError('Previous saved scheme changed')
    return old
def new_settings():
    cfg={'':[scheme,reg.REG_SZ],'Scheme Source':[1,reg.REG_DWORD]}
    cfg.update({n:[str(dest/f),reg.REG_EXPAND_SZ] for n,f in zip(names,files)})
    return cfg
def install():
    old=previous()
    if read()!=old or setting(scheme) is not None or dest.exists():
        raise RuntimeError('State changed or destination already exists')
    verify(here/'Native')
    dest.mkdir(parents=True,exist_ok=False)
    for f in files:
        copy=shutil.copyfile(here/'Native'/f,dest/f)
        if Path(copy).read_bytes()!=(here/'Native'/f).read_bytes():raise IOError(f)
    cfg=new_settings()
    encoded=','.join(cfg[n][0] for n in names)
    if read()!=old:raise RuntimeError('Scheme changed')
    with reg.OpenKey(reg.HKEY_CURRENT_USER,key+r'\Schemes',0,reg.KEY_SET_VALUE) as k:
        reg.SetValueEx(k,scheme,0,reg.REG_EXPAND_SZ,encoded)
    try:
        write(cfg)
        if setting(scheme)!=(encoded,reg.REG_EXPAND_SZ):raise RuntimeError('Scheme verification failed')
        issues=match(dest)
        if set(issues)-{'Pin','Person'}:raise RuntimeError(str(issues))
        print('Applied',scheme,'to current user. Previous scheme preserved:',previous()[''][0])
    except BaseException:
        print('Verification failed; restoring previous settings')
        write(old)
        raise
def check():
    if read()!=new_settings():raise RuntimeError('Different current scheme')
    print('Previous scheme intact:',previous()[''][0])
    print('Current scheme:',scheme)
    if set(match(dest))-{'Pin','Person'}:raise RuntimeError('Mismatch')
if __name__=='__main__':
    action=sys.argv[1]
    if action=='backup':save()
    elif action=='install':install()
    elif action=='check':check()
    elif action=='restore':
        if read()!=new_settings():raise RuntimeError('Active settings have changed')
        write(previous())
        print('Restored',read()[''][0])
    else:raise ValueError(action)
