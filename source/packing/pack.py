"""pack.py <game folder with the mod> <out folder> <version> [small] : "BoF4 HD Mod <v> - Part 1.zip" and "Part 2.zip" (each under 5 GB, a limit Nexus had) from that game folder: HD folder, the two dlls, smooth.ini and the list with check sums. No other file of the game."""
import os,sys,zipfile,zlib
T=sys.argv[1].replace('\\','/').rstrip('/')+'/'; o=sys.argv[2]; ver=sys.argv[3]; small='small' in sys.argv; F=[]
for d in('effects','font','pack','sprites'):
    n=0
    for r,_,fs in os.walk(T+'HD/'+d):
        for f in sorted(fs):
            p=os.path.join(r,f).replace('\\','/'); n+=1
            if not small or n<=30: F.append(p[len(T):])
F+=['HD/near.txt','bof4hd.dll','ddraw.dll']; assert not any(f.split('/')[0].lower() in('dat','snd','mov','sav') or f.lower().endswith(('.exe','.cfg')) for f in F); L=['# version '+ver]
two=lambda n:n.startswith('HD/pack/')                       # part 2 = maps, battlefields, menus; part 1 = the rest and the list of all files
Z=[zipfile.ZipFile(o+'/BoF4 HD Mod %s - Part %d.zip.part'%(ver,i),'w',allowZip64=True) for i in(1,2)]
for n in F:
    b=open(T+n,'rb').read(); L.append('%08x\t%s'%(zlib.crc32(b),n)); Z[two(n)].writestr(zipfile.ZipInfo(n,(2026,12,30,12,0,0)),b,zipfile.ZIP_STORED if n.endswith('.png') else zipfile.ZIP_DEFLATED)
for z in Z: z.writestr('hd_mod_files.txt','\r\n'.join(L)+'\r\n')
for i,z in enumerate(Z): z.close(); p=o+'/BoF4 HD Mod %s - Part %d.zip'%(ver,i+1); os.replace(p+'.part',p); print(p,round(os.path.getsize(p)/1e9,2),'GB'); assert os.path.getsize(p)<4.9e9
print(len(F),'files')

open(o+'/files %s.txt'%ver,'w',encoding='utf-8',newline='').write('\r\n'.join(L)+'\r\n')   # keep next to update.py: updates are made against it
