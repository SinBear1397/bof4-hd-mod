"""github.py <version> <folder with "BoF4 HD Mod <v> - Part 1.zip" and "Part 2.zip"> <out folder> [parts=4] : the same files in parts under 2 GB, GitHub's limit for a file of a release.
The installer reads any number of zips. About 6 minutes for 7 GB."""
import zipfile,os,glob,sys
v,s,o=sys.argv[1:4]; N=int(sys.argv[4]) if len(sys.argv)>4 else 4; LST='hd_mod_files.txt'
Z=[zipfile.ZipFile(f) for f in sorted(glob.glob(glob.escape(s)+'/BoF4 HD Mod %s - Part *.zip'%v))]; assert len(Z)==2; lst=Z[0].read(LST); assert lst==Z[1].read(LST)
I=[(z,i) for z in Z for i in z.infolist() if i.filename!=LST]; cap=sum(i.compress_size+300 for _,i in I)/N; k=n=0; w=None
for z,i in I:
    if w is None or (n>=cap and k<N):
        if w: w.writestr(LST,lst); w.close()
        k+=1; n=0; w=zipfile.ZipFile(o+'/BoF4-HD-Mod-%s-Part-%d.zip'%(v,k),'w')
    w.writestr(zipfile.ZipInfo(i.filename,i.date_time),z.read(i),i.compress_type); n+=i.compress_size+300
w.writestr(LST,lst); w.close()
for k in range(1,N+1): b=os.path.getsize(o+'/BoF4-HD-Mod-%s-Part-%d.zip'%(v,k)); print(k,b); assert b<2**31-2**24
