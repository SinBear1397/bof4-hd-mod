"""update.py <game folder with the mod> <out folder> <new version> [first version=1.0]: "BoF4 HD Mod <v> - Update.zip" = every file of the mod that is new or changed since the first version, and the new full list.
One update is enough for everybody: it works on the first version and on every later one."""
import os,sys,zipfile,zlib; from concurrent.futures import ThreadPoolExecutor
H=os.path.dirname(os.path.abspath(__file__))
def files(T):
    F=[os.path.join(r,f).replace('\\','/')[len(T):] for d in('effects','font','pack','sprites') for r,_,fs in os.walk(T+'HD/'+d) for f in sorted(fs)]+['HD/near.txt','bof4hd.dll','ddraw.dll']
    assert not any(f.split('/')[0].lower() in('dat','snd','mov','sav') or f.lower().endswith(('.exe','.cfg','.new')) for f in F); return F
def make(T,base,o,ver):
    old={l[9:]:l[:8] for l in open(base,encoding='utf-8').read().splitlines() if l[0]!='#'}; v0=open(base).readline().split()[2]; k=lambda v:[int(x) for x in v.split('.')]; assert k(ver)>k(v0),'the new version must be higher'
    F=files(T)
    with ThreadPoolExecutor(8) as x: C=list(x.map(lambda n:'%08x'%zlib.crc32(open(T+n,'rb').read()),F))
    ch=[n for n,c in zip(F,C) if old.get(n)!=c]; p=o+'/BoF4 HD Mod %s - Update.zip'%ver; L='\r\n'.join(['# version '+ver]+[c+'\t'+n for n,c in zip(F,C)])+'\r\n'
    with zipfile.ZipFile(p+'.part','w') as z:
        for n in ch: z.writestr(zipfile.ZipInfo(n,(2026,12,30,12,0,0)),open(T+n,'rb').read(),zipfile.ZIP_STORED if n.endswith('.png') else zipfile.ZIP_DEFLATED)
        z.writestr('hd_mod_files.txt',L)
    os.replace(p+'.part',p); open(o+'/files %s.txt'%ver,'w',encoding='utf-8',newline='').write(L); print(p,len(ch),'changed files,',len(set(old)-set(F)),'taken out,',round(os.path.getsize(p)/1e6,1),'MB')
if __name__=='__main__': make(sys.argv[1].replace('\\','/').rstrip('/')+'/',H+'/files %s.txt'%(sys.argv[4] if len(sys.argv)>4 else '1.0'),sys.argv[2],sys.argv[3])
