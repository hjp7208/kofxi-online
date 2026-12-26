"""Run with Python 3.10+ in a fresh development directory, using the current inputs only."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
import zipfile

def sha(b):
    return hashlib.sha256(b).hexdigest()

def put(p,b):
    p.parent.mkdir(parents=True,exist_ok=True)
    with p.open('xb') as f:
        f.write(b)

def pack(p,items):
    with zipfile.ZipFile(p,'x',zipfile.ZIP_DEFLATED) as z:
        for k,b in sorted(items.items()):
            z.writestr(k,b)

def readzip(path):
    with zipfile.ZipFile(path) as z:
        names=z.namelist()
        assert len(names)==len(set(s.casefold() for s in names))
        assert all(not any(part in ('','.','..') for part in k.split('/')) and ':' not in k and '\\' not in k for k in names)
        return {k:z.read(k) for k in names}

def assemble(src,payload,qr,out,guide):
    if not __debug__:
        raise ValueError('Assertions required')
    out.mkdir()
    engine=payload/'Engine'
    runtime=payload/'KOFXI-v06-QR-Order/runtime'
    core=runtime/'pcsx2-qt.exe'
    node=engine/'node.exe'
    assert sha(node.read_bytes())=='14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5'
    pin='dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa'
    assert sha(core.read_bytes())==pin
    pieces=readzip(qr)
    assert len(pieces)==24 and all(s.startswith('QR-P086/') for s in pieces)
    for listing,count in [('INCLUDED.sha256',23),('SHA256SUMS.txt',22)]:
        lines=pieces['QR-P086/'+listing].decode().splitlines()
        assert len(lines)==count
        for line in lines:
            h,k=line.split(None,1)
            assert sha(pieces['QR-P086/'+k])==h
    assert sha(pieces['QR-P086/SHA256SUMS.txt']).encode() in (src/'Install.in.cs').read_bytes()
    build=out/'managed'
    env=dict(__import__('os').environ)
    for k in list(env):
        if k.upper().startswith('NODE_'): del env[k]
    subprocess.run([node,'--no-addons','--no-global-search-paths',src/'assemble.cjs',payload,build,core,pin,engine,runtime],env=env,check=True)
    subprocess.run([node,'--no-addons','--no-global-search-paths',src/'verify-input.cjs',build,pin],env=env,check=True)
    subprocess.run(['powershell.exe','-NoProfile','-ExecutionPolicy','RemoteSigned','-File',src/'compile.ps1','-OutDir',build],check=True)
    play=build/'Play'
    files={'Play/'+k:v for k,v in pieces.items()}
    for p in (play/'payload').rglob('*'):
        if p.is_file(): files[p.relative_to(build).as_posix()]=p.read_bytes()
    files['Play/Setup.exe']=(play/'Setup.exe').read_bytes()
    files['README-KO.md']=guide.read_bytes()
    files['CRT-TERMS.txt']=(src.parent/'rights/CRT-TERMS.txt').read_bytes()
    assert files['Play/payload/KXI-NOTICES.txt'].startswith(files['CRT-TERMS.txt']+b'\r\n\r\n')
    pack(out/'Setup.zip',files)

if __name__=='__main__':
    if len(sys.argv)!=6: raise SystemExit('assemble.py launcher Play/payload QR-P086.zip NEW_OUTPUT README-KO.md')
    assemble(*(Path(k).resolve() for k in sys.argv[1:]))
