// Speed and in-between pictures. The game works in steps of 32 ms and everything in it counts these steps, so the steps stay as they are:
// speed = the clock the game reads runs faster (GetTickCount in its import table, at the same time exact instead of in steps of 15 ms);
// smooth = the drawing commands of a frame are kept, matched with those of the frame before, and pictures half way between are shown first.
using System; using System.IO; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Drawing; using System.Drawing.Imaging; using System.Text;
using P=System.IntPtr;
public static unsafe partial class Hd {
  [DllImport("winmm")] static extern uint timeBeginPeriod(uint n); [DllImport("user32")] static extern short GetAsyncKeyState(int k); [DllImport("user32")] static extern P GetForegroundWindow(); [DllImport("user32")] static extern uint GetWindowThreadProcessId(P w,out uint p); [DllImport("kernel32")] static extern uint GetCurrentProcessId();
  [UnmanagedFunctionPointer(S)] delegate uint Fc(); static Fc clock; static double cBase,cAt; static int speed=100,fps=60; static bool clocked;
  static string Ini=Path.Combine(Dir,"smooth.ini"); static readonly int[] Speeds={100,125,150,200,300}, Rates={30,60,120};
  static double Now(){ return sw.Elapsed.TotalMilliseconds; }
  static double Game(){ return cBase+(Now()-cAt)*speed/100; }
  static void SetSpeed(int v){ cBase=Game(); cAt=Now(); speed=v; }
  static void StartClock(){ if(clocked) return; clocked=true; try{ if(File.Exists(Ini)) foreach(var l in File.ReadAllLines(Ini)){ var q=l.Split('='); int v; if(q.Length==2&&int.TryParse(q[1].Trim(),out v)){ if(q[0].Trim()=="fps"&&Array.IndexOf(Rates,v)>=0) fps=v; if(q[0].Trim()=="speed"&&Array.IndexOf(Speeds,v)>=0) speed=v; } }
      byte* c=(byte*)0x60c55d; if(c[-2]!=0x8b||c[-1]!=0x2d||*(uint*)c!=0x8be074){ L("other BOF4.exe: no speed, no in-between pictures"); fps=30; speed=100; return; }
      timeBeginPeriod(1); cBase=(uint)Environment.TickCount; cAt=Now(); clock=()=>(uint)(long)Game(); keep.Add(clock); uint o; VirtualProtect((P)0x8be074,(P)4,4,out o); *(P*)0x8be074=Marshal.GetFunctionPointerForDelegate(clock); VirtualProtect((P)0x8be074,(P)4,o,out o); timed=true; L("speed "+speed+"%, "+fps+" pictures a second"); }catch(Exception e){ L("clock "+e.Message); } }
  static bool timed; static int k6,k7; static string note; static double noteEnd;
  static void Keys(){ if(!timed) return; int a=GetAsyncKeyState(0x75)&0x8000,b=GetAsyncKeyState(0x76)&0x8000; if((a!=0&&k6==0)||(b!=0&&k7==0)){ uint p; GetWindowThreadProcessId(GetForegroundWindow(),out p); if(p==GetCurrentProcessId()){ if(b!=0&&k7==0) Choose(Speeds[(Array.IndexOf(Speeds,speed)+1)%Speeds.Length],fps); else Choose(speed,Rates[(Array.IndexOf(Rates,fps)+1)%Rates.Length]); } } k6=a; k7=b; }
  static void Choose(int s,int f){ bool n=s!=speed; if(n) SetSpeed(s); fps=f; note=n?"Speed "+s+"%":f==30?"Smooth: off":"Smooth: "+f+" FPS"; noteEnd=Now()+1800; L(note); try{ File.WriteAllText(Ini,"speed=100\r\nfps="+f+"\r\n"); }catch(Exception){} }
  // --- the kept frame
  struct Op { public byte k; public int a,b,c,v,n; public P s,t; public string key; public bool small; public int m; public bool f; public float x,y; }                     // f: moves as a whole by x,y; k: 0 begin 1 end 2 clear 3 viewport 4 render state 5 stage state 6 texture 7 draw 8 target; m = the draw it was matched with
  class List { public Op[] o=new Op[4096]; public int n; public float[] v=new float[1<<17]; public int vn,draws; }
  static List A=new List(),B=new List(); static bool replaying,broken; static HashSet<P> usedS=new HashSet<P>(),targets=new HashSet<P>(); static int nBroken; static Dictionary<long,int> st=new Dictionary<long,int>(),st0=new Dictionary<long,int>(); static P texNow; static string keyNow; static bool smallNow;
  static F1 beginS,endS; static F7 clearS; static F2 viewS; static F3 stateS,targetS,setS; static F4 stageS; static F6 drawS; static F5 lockS;
  [UnmanagedFunctionPointer(S)] delegate int F7(P a,P b,P c,P d,P e,P f,P g);
  static void Add(ref Op o){ if(B.n==B.o.Length) Array.Resize(ref B.o,B.n*2); if(B.n==0){ st0=new Dictionary<long,int>(st); } B.o[B.n++]=o; }
  static bool Hold{ get{ return timed&&!replaying&&!broken; } }
  static void HookSmooth(P d){ setS=At<F3>(d,35); drawS=At<F6>(d,25);
    beginS=Hook<F1>(d,5,a=>{ if(!Hold) return beginS(a); var o=new Op{k=0}; Add(ref o); return 0; });
    endS=Hook<F1>(d,6,a=>{ if(!Hold) return endS(a); var o=new Op{k=1}; Add(ref o); return 0; });
    clearS=Hook<F7>(d,10,(a,n,r,f,c,z,w)=>{ if(!Hold||n!=P.Zero){ Flush(); return clearS(a,n,r,f,c,z,w); } var o=new Op{k=2,a=(int)f,b=(int)c,c=(int)z,v=(int)w}; Add(ref o); return 0; });
    viewS=Hook<F2>(d,13,(a,p)=>{ if(!Hold) return viewS(a,p); var o=new Op{k=3,v=B.vn}; Room2(6); for(int i=0;i<6;i++) fixed(float* q=&B.v[B.vn+i]) *(uint*)q=((uint*)p)[i]; B.vn+=6; Add(ref o); return 0; });
    targetS=Hook<F3>(d,8,(a,s,f)=>{ if(!Hold) return targetS(a,s,f); targets.Add(s); var o=new Op{k=8,s=s,a=(int)f}; Add(ref o); return 0; });
    stateS=Hook<F3>(d,20,(a,t,v)=>{ if(!Hold){ if(!replaying) st[(int)t]=(int)v; return stateS(a,t,v); } var o=new Op{k=4,a=(int)t,b=(int)v}; Add(ref o); st[(int)t]=(int)v; return 0; });
    stageS=Hook<F4>(d,37,(a,g,t,v)=>{ long q=(long)((int)g+1)<<32|(uint)(int)t; if(!Hold){ if(!replaying) st[q]=(int)v; return stageS(a,g,t,v); } var o=new Op{k=5,a=(int)g,b=(int)t,c=(int)v}; Add(ref o); st[q]=(int)v; return 0; }); }
  static void Room2(int n){ if(B.vn+n>B.v.Length) Array.Resize(ref B.v,B.v.Length*2); }
  // the hooks for textures and drawing call these two instead of the device
  static int SetT(P a,P n,P s){ if(!Hold||n!=P.Zero){ if(n==P.Zero&&!replaying) texNow=s; return setS(a,n,s); } if(s!=P.Zero) usedS.Add(s); var o=new Op{k=6,s=s}; Add(ref o); texNow=s; return 0; }
  static int Draw(P a,P t,P f,P v,P n,P z){ if(!Hold) return drawS(a,t,f,v,n,z); int c=(int)n; if((int)f!=0x1c4||c<1||c>4096){ Flush(); return drawS(a,t,f,v,n,z); }
    Room2(c*8); var o=new Op{k=7,a=(int)t,b=(int)z,n=c,v=B.vn,s=texNow,t=curS,key=cur!=null?cur.key:null,small=cur!=null&&cur.w<256,m=-1}; if(curS!=P.Zero) usedS.Add(curS); Marshal.Copy(v,B.v,B.vn,c*8); B.vn+=c*8; Add(ref o); B.draws++; return 0; }
  // something wants the finished picture or changes a texture in the middle of a frame: draw what is kept, this frame gets no in-between picture
  static void Flush(){ if(B.n==0||replaying||broken) return; Restore(); Play(1,1); broken=true; nBroken++; }
  static void FlushBlt(P a,P b){ if(B.draws>0&&!replaying&&(tex.ContainsKey(a)?usedS.Contains(a)||targets.Contains(b):b!=P.Zero||targets.Contains(a))) Flush(); }
  // pictures the add-on throws away may still be in the kept frame: they go when it has been shown
  static List<P> gone=new List<P>(); static void Drop(P s){ if(B.n>0&&!broken) gone.Add(s); else release(s); }
  static void Restore(){ replaying=true; try{ foreach(var p in st0){ int g=(int)(p.Key>>32); if(g==0) stateS(dev,(P)(int)p.Key,(P)p.Value); else stageS(dev,(P)(g-1),(P)(int)(uint)p.Key,(P)p.Value); } setS(dev,P.Zero,P.Zero); }finally{ replaying=false; } }
  static float[] mv=new float[4096*8];
  static void Play(int i,int k){ replaying=true; try{ for(int x=0;x<B.n;x++){ var o=B.o[x]; switch(o.k){
        case 0: beginS(dev); break; case 1: endS(dev); break; case 2: clearS(dev,P.Zero,P.Zero,(P)o.a,(P)o.b,(P)o.c,(P)o.v); break;
        case 3: fixed(float* q=&B.v[o.v]) viewS(dev,(P)q); break; case 4: stateS(dev,(P)o.a,(P)o.b); break; case 5: stageS(dev,(P)o.a,(P)o.b,(P)o.c); break; case 6: setS(dev,P.Zero,o.s); break; case 8: targetS(dev,o.s,(P)o.a); break;
        case 7: if(i==k){ fixed(float* q=&B.v[o.v]) drawS(dev,(P)o.a,(P)0x1c4,(P)q,(P)o.n,(P)o.b); } else { Between(o,(float)i/k); fixed(float* q=mv) drawS(dev,(P)o.a,(P)0x1c4,(P)q,(P)o.n,(P)o.b); } break; } } }finally{ replaying=false; } }
  static void Between(Op o,float f){ int n=o.n*8; fixed(float* b=&B.v[o.v]) fixed(float* r=mv){ for(int j=0;j<n;j++) ((uint*)r)[j]=((uint*)b)[j];
      if(o.m>=0){ fixed(float* a=&A.v[A.o[o.m].v]){ if(o.f) for(int j=0;j<n;j+=8){ r[j]-=o.x*(1-f); r[j+1]-=o.y*(1-f); }
          else for(int j=0;j<n;j+=8){ for(int c=0;c<4;c++) r[j+c]=a[j+c]+(b[j+c]-a[j+c])*f; byte* p=(byte*)(a+j+4),q=(byte*)(b+j+4),e=(byte*)(r+j+4); for(int c=0;c<8;c++) e[c]=(byte)(p[c]+(q[c]-p[c])*f+.5f); } } }
      else if(!o.small&&corner.Count>0){ float u=0,w=0; int g=0; PointF d; for(int j=0;j<n;j+=8) if(corner.TryGetValue(Spot2(b[j],b[j+1]),out d)){ u+=d.X; w+=d.Y; g++; } if(g>0) for(int j=0;j<n;j+=8){ if(!corner.TryGetValue(Spot2(b[j],b[j+1]),out d)) d=new PointF(u/g,w/g); r[j]-=d.X*(1-f); r[j+1]-=d.Y*(1-f); } }
    } }
  // A figure = one small shape, or strips of one picture that lie below each other (towns cut people into strips, at places that change as they walk): they move as one.
  class Fig { public int i,n,cn; public float l,r,t,b; public P s; public string key; public bool used; }
  static Fig[] Figures(List q){ var g=new Fig[q.n]; var all=new List<Fig>(); for(int i=0;i<q.n;i++) if(q.o[i].k==7&&q.o[i].small&&q.o[i].n<=8){ float l=1e9f,r=-1e9f,t=1e9f,b=-1e9f; for(int j=0,v=q.o[i].v;j<q.o[i].n;j++,v+=8){ l=Math.Min(l,q.v[v]); r=Math.Max(r,q.v[v]); t=Math.Min(t,q.v[v+1]); b=Math.Max(b,q.v[v+1]); }
      Fig f=null; foreach(var e in all) if(e.s==q.o[i].t&&e.key==q.o[i].key&&Math.Abs(e.l-l)<.6f&&Math.Abs(e.r-r)<.6f&&(Math.Abs(e.t-b)<1.5f||Math.Abs(e.b-t)<1.5f)){ f=e; break; }
      if(f==null) all.Add(f=new Fig{i=i,cn=q.o[i].n,l=l,r=r,t=t,b=b,s=q.o[i].t,key=q.o[i].key}); else{ f.t=Math.Min(f.t,t); f.b=Math.Max(f.b,b); } f.n++; g[i]=f; } return g; }
  // the next picture of a figure is larger or smaller: it only went somewhere when both of its edges did (else it hops up and down while it stands)
  static float Went(float p,float q){ return p*q<=0?0:Math.Abs(p)<Math.Abs(q)?p:q; }
  // which shape of the frame before is this one? same picture, same piece of it, and the nearest place
  static Dictionary<long,List<int>> sig=new Dictionary<long,List<int>>(); static List<List<int>> spare=new List<List<int>>(); static int spareN;
  static long Sig(List l,ref Op o){ long h=o.key!=null?o.key.GetHashCode():o.t==P.Zero?7:(long)o.t; h=h*31+o.n; h=h*31+o.a; if(!o.small) fixed(float* v=&l.v[o.v]) for(int i=0;i<o.n;i++) h=h*1000003+((int*)v)[i*8+6]*31L+((int*)v)[i*8+7]; return h; }
  static int Match(){ sig.Clear(); spareN=0; var used=new bool[A.n]; Fig[] fa=Figures(A),fb=Figures(B); for(int i=0;i<A.n;i++) if(A.o[i].k==7){ long h=Sig(A,ref A.o[i]); List<int> l; if(!sig.TryGetValue(h,out l)){ if(spareN==spare.Count) spare.Add(new List<int>()); l=spare[spareN++]; l.Clear(); sig[h]=l; } l.Add(i); }
    int ok=0; float lim=160; for(int i=0;i<B.n;i++) if(B.o[i].k==7){ B.o[i].m=-1; B.o[i].f=false; if(fb[i]!=null&&fb[i].n>1) continue; List<int> l; if(!sig.TryGetValue(Sig(B,ref B.o[i]),out l)) continue; int best=-1; float bd=1e9f; fixed(float* b=&B.v[B.o[i].v]) foreach(int c in l) if(!used[c]) fixed(float* a=&A.v[A.o[c].v]){ float w=0,z=0; for(int j=0;j<B.o[i].n&&w<bd;j++){ float e=Math.Max(Math.Abs(a[j*8]-b[j*8]),Math.Abs(a[j*8+1]-b[j*8+1])); if(e>w) w=e; } z=Math.Abs(c-i)*.0001f; if(w+z<bd){ bd=w+z; best=c; } } if(best>=0&&bd<lim){ used[best]=true; B.o[i].m=best; ok++; } }
    // figures that show their next picture: the same figure is the nearest one that is left
    for(int i=0;i<A.n;i++) if(used[i]&&fa[i]!=null) fa[i].used=true; var to=new Dictionary<Fig,Fig>();
    for(int same=1;same>=0;same--) for(int i=0;i<B.n;i++){ var g=fb[i]; if(g==null||B.o[i].m>=0||to.ContainsKey(g)) continue; Fig best=null; float bd=same==1?lim:60; for(int c=0;c<A.n;c++){ var h=fa[c]; if(h==null||h.i!=c||h.used||h.cn!=g.cn||(h.key==g.key&&h.s==g.s)!=(same==1)) continue; float e=Math.Abs((h.l+h.r-g.l-g.r)/2)+Math.Abs(h.b-g.b); if(e<bd){ bd=e; best=h; } } if(best!=null){ best.used=true; to[g]=best; } }
    for(int i=0;i<B.n;i++){ var g=fb[i]; if(g==null) continue; Fig h; if(B.o[i].m<0){ if(!to.TryGetValue(g,out h)) continue; B.o[i].m=h.i; ok++; } else h=fa[B.o[i].m]; if(h!=null&&(h.key!=g.key||h.s!=g.s||h.n>1||g.n>1)){ B.o[i].f=true; B.o[i].x=Went(g.l-h.l,g.r-h.r); B.o[i].y=Went(g.t-h.t,g.b-h.b);/*D*/ } }
    // a piece of ground that was not there before moves with the pieces it touches, else a gap opens
    corner.Clear(); bool open=false; for(int i=0;i<B.n&&!open;i++) open=B.o[i].k==7&&B.o[i].m<0; if(open&&ok>0) for(int i=0;i<B.n;i++) if(B.o[i].k==7&&B.o[i].m>=0&&!B.o[i].small) for(int j=0;j<B.o[i].n;j++){ int b=B.o[i].v+j*8,a=A.o[B.o[i].m].v+j*8; corner[Spot2(B.v[b],B.v[b+1])]=new PointF(B.v[b]-A.v[a],B.v[b+1]-A.v[a+1]); }
    return ok; }
  static Dictionary<long,PointF> corner=new Dictionary<long,PointF>(); static long Spot2(float x,float y){ return (long)Math.Round(x*2)*1000003L+(long)Math.Round(y*2); }
  static double lastShown; static int nFlip,nMid,nSkip,nCut; static double nStart,tMatch,tPlay; static string trio;
  static void WaitTill(double t){ for(;;){ double r=t-Now(); if(r<=0) return; if(r>2) System.Threading.Thread.Sleep(1); else System.Threading.Thread.SpinWait(50); } }
  static void Show(Func<int> flipNow){ if(!timed) return; nFlip++;
    if(!broken&&B.n>0){ double t=Now(); int tick=((int*)0x952998)[*(int*)0xb409b8&3]*Math.Max(1,*(int*)0xb50978); double per=tick*100.0/speed; int k=Math.Max(1,(int)Math.Ceiling(per*fps/1000-.1)); if(fps==30||k>4) k=1;
      double left=((int)(*(uint*)0xb40984-(uint)(long)Game()))*100.0/speed;                       // time until the game wants to start its next step
      if(k>1&&(A.draws==0||B.draws<8)) k=1; if(k>1&&left<per*.45){ nSkip++; k=1; }
      if(k>1){ int m=Match(); if(m<B.draws*.5){ nCut++; k=1; } } tMatch+=Now()-t;
      double step=k>1?Math.Min(per/k,(left-5)/(k-1)):0; 
      for(int i=1;i<=k;i++){ if(i>1) Restore(); double u=Now(); Play(i,k); tPlay+=Now()-u; Note(); if(trio!=null) Shot(trio+"_"+i+"of"+k+".png"); if(i<k){ int r=flipNow(); double at=Now(); nMid++; WaitTill(Math.Max(at,t+step*i)); } } trio=null; } else Note();
    if(nFlip==150){ L("smooth: "+(nFlip+nMid)*1000/(int)Math.Max(1,Now()-nStart)+" pictures a second, steps "+nFlip*1000/(int)Math.Max(1,Now()-nStart)+", late "+nSkip+", cuts "+nCut+", broken "+nBroken+", match "+(tMatch/nFlip).ToString("0.0")+" draw "+(tPlay/nFlip).ToString("0.0")+" ms"); nFlip=nMid=nSkip=nCut=nBroken=0; tMatch=tPlay=0; nStart=Now(); } }
  static void Done(){ var x=A; A=B; B=x; if(broken){ A.n=0; A.draws=0; } B.n=B.vn=B.draws=0; broken=false; usedS.Clear(); foreach(var s in gone) release(s); gone.Clear(); }
  // a short note in the corner when a key was pressed
  static P noteS; static string noteT;
  static void Note(){ if(note==null) return; if(Now()>noteEnd){ note=null; return; } try{ if(noteT!=note){ using(var b=new Bitmap(512,64,PixelFormat.Format32bppArgb)) using(var g=Graphics.FromImage(b)) using(var f=new Font("Segoe UI",30,FontStyle.Bold,GraphicsUnit.Pixel)){ g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit; g.Clear(Color.FromArgb(170,20,16,12)); g.DrawString(note,f,Brushes.White,14,10); var h=new Hq(); Upload(b,h,"note"); if(h.s==P.Zero) return; if(noteS!=P.Zero){ release(noteS); used-=512*64*4; } noteS=h.s; noteT=note; } }
      replaying=true; int[] ks={27,19,20,14,7,15}, vs={1,5,6,0,0,0}; var old=new uint[6]; for(int i=0;i<6;i++){ fixed(uint* q=&old[i]) At<F3>(dev,21)(dev,(P)ks[i],(P)q); stateS(dev,(P)ks[i],(P)vs[i]); } setS(dev,P.Zero,noteS); float* v=stackalloc float[32]; for(int i=0;i<4;i++){ v[i*8]=i==1||i==2?552:40; v[i*8+1]=i>1?104:40; v[i*8+2]=.01f; v[i*8+3]=1; ((uint*)v)[i*8+4]=0xffffffff; ((uint*)v)[i*8+5]=0; v[i*8+6]=i==1||i==2?1:0; v[i*8+7]=i>1?1:0; }
      beginS(dev); drawS(dev,(P)6,(P)0x1c4,(P)v,(P)4,P.Zero); endS(dev); for(int i=0;i<6;i++) stateS(dev,(P)ks[i],(P)(int)old[i]); setS(dev,P.Zero,texNow); }catch(Exception e){ L("note "+e.Message); note=null; }finally{ replaying=false; } }
}
