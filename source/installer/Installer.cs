// Breath of Fire IV HD mod: installer and uninstaller. Changes nothing in BOF4.exe and no game data.
// Next to it (or one folder up) lie the downloads as they are, not unzipped: "BoF4 HD Mod 1.0 - Part 1.zip" and "... Part 2.zip" (all of a version) and/or "BoF4 HD Mod 1.1 - Update.zip" (only what changed since 1.0). The names may differ, what counts is hd_mod_files.txt inside. Every zip holds the full list of its version:
// "# version 1.0", then crc32 <tab> name. The newest list counts; a file is taken from the zip whose own list has the same check sum. Files that are already right are left alone.
// Command line (for tests): /install "<game folder>" [/size 1920x1080]   /uninstall "<game folder>"
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing; using System.IO; using System.IO.Compression; using System.Linq; using System.Reflection; using System.Text; using System.Threading; using System.Windows.Forms; using Microsoft.Win32;
[assembly:AssemblyTitle("Breath of Fire IV HD Mod Installer")][assembly:AssemblyProduct("Breath of Fire IV HD Mod")][assembly:AssemblyVersion("1.0.0.0")][assembly:AssemblyFileVersion("1.0.0.0")]
class Stop:Exception{ public Stop(string s):base(s){} }
static class Mod {
  public const string List="hd_mod_files.txt"; const int Build=0x3e390787;
  static string Here{ get{ return AppDomain.CurrentDomain.BaseDirectory; } }
  public class Pack { public string path; public Version ver; public Dictionary<string,uint> list; }
  static List<Pack> packs; public static string Bad;
  public static List<Pack> Packs(){ if(packs!=null) return packs; packs=new List<Pack>(); var up=Path.GetDirectoryName(Here.TrimEnd('\\')); var L=new List<string>{Here}; if(up!=null) L.Add(up);
    foreach(var f in L.SelectMany(d=>{ try{ return Directory.GetFiles(d,"*.zip"); }catch{ return new string[0]; } }).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase)) try{ using(var z=ZipFile.OpenRead(f)){ var e=z.GetEntry(List); if(e==null) continue; using(var r=new StreamReader(e.Open())){ var t=r.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries); packs.Add(new Pack{path=f,ver=Ver(t),list=Read(t)}); } } }catch(Exception){ if(Path.GetFileName(f).StartsWith("BoF4 HD Mod",StringComparison.OrdinalIgnoreCase)) Bad="\""+Path.GetFileName(f)+"\" cannot be opened. The download is not complete or damaged; please download it again."; }
    packs=packs.OrderByDescending(p=>p.ver).ToList(); return packs; }
  static Version Ver(IEnumerable<string> t){ var s=t.FirstOrDefault(x=>x.StartsWith("# version ")); Version v; return s!=null&&Version.TryParse(s.Substring(10).Trim(),out v)?v:new Version(0,0); }
  public static Version New{ get{ var p=Packs().FirstOrDefault(); return p==null?null:p.ver; } }
  public static Version Now(string d){ try{ return Ver(File.ReadAllLines(Path.Combine(d,List))); }catch{ return new Version(0,0); } }
  public static bool Whole(string d){ try{ return !File.ReadLines(Path.Combine(d,List)).Any(x=>x.StartsWith("00000000\t")); }catch{ return false; } }
  public static string Missing(){ int n=Packs().Count; if(Bad!=null) return Bad; return n>0?null:"The mod files are not here. Download all the Part files and put the zip files next to this program (do not unzip them)."; }
  static uint Crc(string f,byte[] b){ uint c=0xffffffff; int k; using(var i=File.OpenRead(f)) while((k=i.Read(b,0,b.Length))>0) for(int q=0;q<k;q++) c=T[(c^b[q])&255]^(c>>8); return ~c; }
  static uint[] T=Enumerable.Range(0,256).Select(i=>{ uint c=(uint)i; for(int k=0;k<8;k++) c=(c&1)!=0?0xedb88320^(c>>1):c>>1; return c; }).ToArray();
  public static string Find(){
    var L=new List<string>{ AppDomain.CurrentDomain.BaseDirectory };
    foreach(var v in new[]{RegistryView.Registry32,RegistryView.Registry64}) try{ using(var b=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,v)) using(var k=b.OpenSubKey(@"SOFTWARE\GOG.com\Games\1587885678")) if(k!=null) L.Add(k.GetValue("path") as string); }catch{}
    L.Add(@"C:\GOG Games\Breath of Fire IV"); return L.FirstOrDefault(d=>!string.IsNullOrEmpty(d)&&Check(d)==null)??""; }
  public static string Check(string d){                      // null = this is the right game
    try{ var e=Path.Combine(d,"BOF4.exe"); if(!File.Exists(e)) return "There is no BOF4.exe in this folder."; if(!Directory.Exists(Path.Combine(d,"DAT"))) return "The DAT folder of the game is missing next to BOF4.exe.";
      var h=new byte[4096]; using(var f=new FileStream(e,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)) f.Read(h,0,4096); int p=BitConverter.ToInt32(h,60); if(p<0||p>4000||BitConverter.ToInt32(h,p)!=0x4550||BitConverter.ToInt32(h,p+8)!=Build) return "This is another version of the game. The HD mod works with the English version from GOG.";
      return null; }catch(Exception x){ return "The folder cannot be read: "+x.Message; } }
  static bool Ours(string f){ return File.Exists(f)&&new FileInfo(f).Length<65536&&Encoding.ASCII.GetString(File.ReadAllBytes(f)).Contains("bof4hd"); }
  public static bool Installed(string d){ return File.Exists(Path.Combine(d,List)); }
  static void Closed(string d){ foreach(var p in Process.GetProcessesByName("BOF4")){ string f=null; try{ f=p.MainModule.FileName; }catch{} if(f==null||string.Equals(Path.GetDirectoryName(f),Path.GetFullPath(d).TrimEnd('\\'),StringComparison.OrdinalIgnoreCase)) throw new Stop("Breath of Fire IV is running. Close the game and try again."); } }
  public static bool CanWrite(string d){ try{ var t=Path.Combine(d,"hd_mod_test.tmp"); File.WriteAllText(t,"x"); File.Delete(t); return true; }catch(UnauthorizedAccessException){ return false; } }
  static void NoLink(string d){ var h=Path.Combine(d,"HD"); if(Directory.Exists(h)&&(File.GetAttributes(h)&FileAttributes.ReparsePoint)!=0) throw new Stop("The HD folder in this game is a link to another folder. Nothing was changed."); }
  public static int[] Size(string d){ try{ var b=File.ReadAllBytes(Path.Combine(d,"bof4.cfg")); if(b.Length==256) return new[]{(int)BitConverter.ToUInt16(b,4),(int)BitConverter.ToUInt16(b,6)}; }catch{} return null; }
  static void SetSize(string d,int w,int h){ var f=Path.Combine(d,"bof4.cfg"); var b=File.ReadAllBytes(f); if(b.Length!=256) return; BitConverter.GetBytes((ushort)w).CopyTo(b,4); BitConverter.GetBytes((ushort)h).CopyTo(b,6); File.WriteAllBytes(f+".new",b); Swap(f+".new",f); }
  static void Swap(string a,string b){ if(File.Exists(b)){ File.SetAttributes(b,FileAttributes.Normal); File.Delete(b); } File.Move(a,b); }
  static string Safe(string root,string n){ var p=Path.GetFullPath(Path.Combine(root,n.Replace('/','\\'))); if(!p.StartsWith(root+"\\",StringComparison.OrdinalIgnoreCase)) throw new Stop("Unexpected file name in the pack: "+n); return p; }
  // the list: first lines "# ..." (settings), then  crc32 <tab> name
  static Dictionary<string,uint> Read(IEnumerable<string> L){ var r=new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase); foreach(var s in L){ if(s.Length<10||s[0]=='#') continue; r[s.Substring(9)]=Convert.ToUInt32(s.Substring(0,8),16); } return r; }
  public static void Install(string d,int[] size,Action<int,string> say,Func<bool> cancel){
    d=Path.GetFullPath(d).TrimEnd('\\'); var e=Check(d); if(e!=null) throw new Stop(e); Closed(d); NoLink(d); var miss=Missing(); if(miss!=null) throw new Stop(miss);
    string dd=Path.Combine(d,"ddraw.dll"),gog=Path.Combine(d,"ddraw_gog.dll"),lst=Path.Combine(d,List);
    if(!File.Exists(gog)&&(!File.Exists(dd)||Ours(dd))) throw new Stop("GOG's ddraw.dll is missing in the game folder. In GOG Galaxy use \"Manage installation > Verify / Repair\" (or install the game again), then start this installer again.");
    var top=Packs()[0]; var W=top.list; var old=File.Exists(lst)?File.ReadAllLines(lst):new string[0]; var O=Read(old); var was0=Ver(old); var buf=new byte[1<<17];
    if(was0>top.ver) throw new Stop("Version "+was0+" of the HD mod is installed, these files are version "+top.ver+". Nothing was changed.");
    // what is to do: files that are already right stay. Same version = repair, then every file is read and compared
    bool check=was0==top.ver&&Whole(d); var todo=new List<string>(); int cn=0;
    foreach(var w in W){ var f=Safe(d,w.Key); if(cancel()) throw new Stop("Stopped. Nothing was changed."); uint o; bool known=O.TryGetValue(w.Key,out o)&&o!=0; if(++cn%20==0) say((int)(cn*1000L/W.Count),"Checking "+w.Key);
      bool right=File.Exists(f)&&(w.Key!="ddraw.dll"||Ours(f))&&(known&&!check?o==w.Value:Crc(f,buf)==w.Value); if(!right) todo.Add(w.Key); }
    var from=new Dictionary<string,Pack>(StringComparer.OrdinalIgnoreCase); foreach(var n in todo){ uint v; var p=Packs().FirstOrDefault(q=>q.list.TryGetValue(n,out v)&&v==W[n]&&Has(q,n)); if(p==null){ throw new Stop("A Part file of the mod is missing. Download all the Part files and put the zip files next to this program (do not unzip them)."); } from[n]=p; }
    var Z=new Dictionary<Pack,ZipArchive>(); try{ foreach(var p in from.Values.Distinct()) Z[p]=ZipFile.OpenRead(p.path); var E=from.ToDictionary(x=>x.Key,x=>Z[x.Value].GetEntry(x.Key),StringComparer.OrdinalIgnoreCase);
      long all=Math.Max(1,E.Values.Sum(x=>x.Length)),have=0; foreach(var n in todo){ var f=Safe(d,n); if(File.Exists(f)) have+=new FileInfo(f).Length; }
      long free=new DriveInfo(Path.GetPathRoot(d)).AvailableFreeSpace; if(free+have<all+300000000) throw new Stop(string.Format("Not enough free space on drive {0} The mod needs {1:0.0} GB, {2:0.0} GB are free.",Path.GetPathRoot(d),all/1e9,free/1e9));
      long done=0; var set=old.Where(s=>s.StartsWith("# size ")).ToList(); var not=new HashSet<string>(todo,StringComparer.OrdinalIgnoreCase);
      // remember what will be there BEFORE copying (00000000 = not copied yet), so that a stopped installation can go on or be taken out again
      File.WriteAllLines(lst,new[]{"# version "+top.ver}.Concat(set).Concat(W.Select(n=>(not.Contains(n.Key)?"00000000":n.Value.ToString("x8"))+"\t"+n.Key)).Concat(O.Where(n=>!W.ContainsKey(n.Key)).Select(n=>"00000000\t"+n.Key)));
      foreach(var n in todo.OrderBy(x=>x=="ddraw.dll"?2:x=="bof4hd.dll"?1:0)){                           // the two dlls last: until then a new game is as it was
        if(cancel()) throw new Stop("Stopped. Start the installer again to finish, or press Uninstall to remove the mod.");
        var f=Safe(d,n); var en=E[n]; Directory.CreateDirectory(Path.GetDirectoryName(f)); uint c=0xffffffff; int k;
        try{ using(var i=en.Open()) using(var o=File.Create(f+".new")) while((k=i.Read(buf,0,buf.Length))>0){ for(int q=0;q<k;q++) c=T[(c^buf[q])&255]^(c>>8); o.Write(buf,0,k); } }catch(InvalidDataException){ c=~W[n]^1; }
        if(~c!=W[n]){ File.Delete(f+".new"); throw new Stop("The download is damaged ("+n+"). Please download it again."); }
        if(n=="ddraw.dll"&&File.Exists(dd)&&!Ours(dd)){ if(File.Exists(gog)) File.Delete(gog); File.Move(dd,gog); }
        Swap(f+".new",f); done+=en.Length; say((int)(done*1000/all),"Copying "+n); }
      foreach(var n in O.Keys.Where(n=>!W.ContainsKey(n))){ var f=Safe(d,n); if(File.Exists(f)) File.Delete(f); }
      var ini=Path.Combine(d,"smooth.ini"); if(!File.Exists(ini)) File.WriteAllText(ini,"speed=100\r\nfps=60\r\n");
      var was=Size(d); if(size!=null&&was!=null&&(was[0]!=size[0]||was[1]!=size[1])){ if(set.Count==0) set.Add("# size "+was[0]+"x"+was[1]); SetSize(d,size[0],size[1]); }
      File.WriteAllLines(lst,new[]{"# version "+top.ver}.Concat(set).Concat(W.Select(n=>n.Value.ToString("x8")+"\t"+n.Key))); Last=todo.Count; }finally{ foreach(var z in Z.Values) z.Dispose(); } }
  public static int Last; static Dictionary<Pack,HashSet<string>> names=new Dictionary<Pack,HashSet<string>>();
  static bool Has(Pack p,string n){ HashSet<string> h; if(!names.TryGetValue(p,out h)) using(var z=ZipFile.OpenRead(p.path)) names[p]=h=new HashSet<string>(z.Entries.Select(e=>e.FullName),StringComparer.OrdinalIgnoreCase); return h.Contains(n); }
  public static void Uninstall(string d,Action<int,string> say){
    d=Path.GetFullPath(d).TrimEnd('\\'); var e=Check(d); if(e!=null) throw new Stop(e); Closed(d); NoLink(d); var lst=Path.Combine(d,List); if(!File.Exists(lst)) throw new Stop("The HD mod is not installed in this folder (or it was copied by hand; the READ ME says how to remove it then).");
    string dd=Path.Combine(d,"ddraw.dll"),gog=Path.Combine(d,"ddraw_gog.dll"); var text=File.ReadAllLines(lst); var L=Read(text).Keys.ToList();
    if(File.Exists(gog)){ if(Ours(dd)||!File.Exists(dd)) Swap(gog,dd); else File.Delete(gog); }                // GOG's own file back first
    int i=0; foreach(var n in L){ if(++i%50==0) say(i*1000/L.Count,"Removing "+n); if(n=="ddraw.dll") continue; var f=Safe(d,n); foreach(var g in new[]{f,f+".new"}) if(File.Exists(g)){ File.SetAttributes(g,FileAttributes.Normal); File.Delete(g); } }
    var half=dd+".new"; if(File.Exists(half)) File.Delete(half);
    foreach(var x in new[]{"smooth.ini","hd.log"}) if(File.Exists(Path.Combine(d,x))) File.Delete(Path.Combine(d,x));
    foreach(var q in L.Select(n=>Path.GetDirectoryName(n.Replace('/','\\'))).Where(n=>n!="").SelectMany(Up).Distinct().OrderByDescending(n=>n.Length)){ var p=Path.Combine(d,q); if(Directory.Exists(p)&&!Directory.EnumerateFileSystemEntries(p).Any()) Directory.Delete(p); }
    var s=text.FirstOrDefault(t=>t.StartsWith("# size ")); if(s!=null&&Size(d)!=null){ var v=s.Substring(7).Split('x'); SetSize(d,int.Parse(v[0]),int.Parse(v[1])); }
    File.Delete(lst); }
  static IEnumerable<string> Up(string p){ while(!string.IsNullOrEmpty(p)){ yield return p; p=Path.GetDirectoryName(p); } }
}
class Btn:Button { protected override void OnPaint(PaintEventArgs e){ base.OnPaint(e); if(Enabled) return; var r=ClientRectangle; r.Inflate(-2,-2); using(var b=new SolidBrush(BackColor)) e.Graphics.FillRectangle(b,r); TextRenderer.DrawText(e.Graphics,Text,Font,r,Color.FromArgb(120,130,130)); } }
class Win:Form {
  static Color Back=Color.FromArgb(18,38,42),Gold=Color.FromArgb(222,190,120),Dark=Color.FromArgb(10,24,27);
  TextBox path=new TextBox(); Label state=new Label(),info=new Label(); ComboBox size=new ComboBox(); ProgressBar bar=new ProgressBar(); Button go,un,pick; bool busy,stop;
  Button B(string t,int x,int y,int w,int h,EventHandler f){ var b=new Btn{Text=t,Left=x,Top=y,Width=w,Height=h,FlatStyle=FlatStyle.Flat,BackColor=Dark,ForeColor=Gold}; b.FlatAppearance.BorderColor=Gold; b.Click+=f; Controls.Add(b); return b; }
  public Win(string start){
    Text="Breath of Fire IV HD Mod"+(Mod.New==null?"":" "+Mod.New); ClientSize=new Size(620,430); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false; StartPosition=FormStartPosition.CenterScreen; BackColor=Back; ForeColor=Color.White; Font=new Font("Segoe UI",10); AutoScaleMode=AutoScaleMode.None; try{ Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath); }catch{}
    var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png"); if(s!=null) Controls.Add(new PictureBox{Image=Image.FromStream(s),SizeMode=PictureBoxSizeMode.Zoom,Bounds=new Rectangle(20,14,84,84)});
    Controls.Add(new Label{Text="Breath of Fire IV HD Mod",Font=new Font("Georgia",18,FontStyle.Bold),ForeColor=Gold,Bounds=new Rectangle(116,20,490,36)});
    Controls.Add(new Label{Text="New art, menus and smooth motion. Your saves and BOF4.exe stay the same.",ForeColor=Color.Gainsboro,Bounds=new Rectangle(118,60,490,24)});
    Controls.Add(new Label{Text="Game folder (the one with BOF4.exe):",Bounds=new Rectangle(20,116,400,22)});
    path.SetBounds(20,140,470,26); path.BackColor=Dark; path.ForeColor=Color.White; path.BorderStyle=BorderStyle.FixedSingle; Controls.Add(path); pick=B("Browse...",500,138,100,30,(a,b)=>{ using(var o=new OpenFileDialog{Filter="BOF4.exe|BOF4.exe",Title="Choose BOF4.exe in the game folder"}) if(o.ShowDialog(this)==DialogResult.OK) path.Text=Path.GetDirectoryName(o.FileName); });
    Controls.Add(new Label{Text="Picture size of the game:",Bounds=new Rectangle(20,182,180,22)}); size.SetBounds(200,179,290,28); size.DropDownStyle=ComboBoxStyle.DropDownList; size.BackColor=Dark; size.ForeColor=Color.White; size.FlatStyle=FlatStyle.Flat; Controls.Add(size);
    info.SetBounds(20,218,580,46); info.ForeColor=Color.Gainsboro; Controls.Add(info);
    go=B("Install",20,272,280,44,(a,b)=>Run(true)); un=B("Uninstall",320,272,280,44,(a,b)=>{ if(busy){ stop=true; un.Enabled=false; } else Run(false); }); go.Font=un.Font=new Font("Segoe UI",12,FontStyle.Bold);
    bar.SetBounds(20,328,580,14); bar.Maximum=1000; Controls.Add(bar); state.SetBounds(20,346,580,22); state.AutoEllipsis=true; Controls.Add(state);
    Controls.Add(new Label{Text="Support me at:",Bounds=new Rectangle(20,389,110,22)}); int x=132; foreach(var l in new[]{"YouTube|https://www.youtube.com/@bigbear3928","Discord|https://discord.gg/zfyQtXWPjG","Patreon|https://www.patreon.com/11930076/join"}){ var u=l.Split('|')[1]; B(l.Split('|')[0],x,384,110,30,(a,b)=>{ try{ Process.Start(u); }catch{} }); x+=120; }
    path.TextChanged+=(a,b)=>Look(); path.Text=string.IsNullOrEmpty(start)?Mod.Find():start; if(path.Text=="") Look();
    FormClosing+=(a,b)=>{ if(busy){ b.Cancel=true; state.Text="Please wait, or press Stop first."; } }; }
  void Look(){ var d=path.Text.Trim(); var e=d==""?"The game was not found by itself. Press Browse and choose BOF4.exe.":Mod.Check(d); bool ins=e==null&&Mod.Installed(d),pack=Mod.Missing()==null; var was=ins?Mod.Now(d):null; var now=e==null?Mod.Size(d):null; size.Items.Clear();
    size.Items.Add(now==null?"leave as it is":"leave as it is ("+now[0]+" x "+now[1]+")"); if(now!=null){ var r=Screen.PrimaryScreen.Bounds; foreach(var m in new[]{new[]{1280,960},new[]{1440,1080},new[]{1920,1080},new[]{1920,1440},new[]{2560,1440}}) if(m[0]<=r.Width&&m[1]<=r.Height) size.Items.Add(m[0]+" x "+m[1]); } size.SelectedIndex=0;
    if(now!=null&&now[1]<960) for(int i=1;i<size.Items.Count;i++) if(size.Items[i].ToString()=="1440 x 1080"||size.Items[i].ToString()=="1280 x 960") size.SelectedIndex=i;
    info.Text=e??(!pack?Mod.Missing()+(ins?" (Uninstall works without it.)":""):ins?(was>Mod.New?"Version "+was+" is installed here. These files are older ("+Mod.New+").":was<Mod.New?"Installed: version "+was+". Update to "+Mod.New+": only new and changed files are copied.":Mod.Whole(d)?"Version "+was+" is installed here. Repair checks every file and puts back what is missing.":"The installation was stopped before the end. Press Finish to go on."):"Game found. Needs about 7 GB. 1440 x 1080 keeps the original shape, 1920 x 1080 fills a wide screen."); go.Enabled=e==null&&pack&&!(ins&&was>Mod.New); go.Text=!ins||!pack?"Install":was<Mod.New?"Update to "+Mod.New:Mod.Whole(d)?"Repair":"Finish"; un.Enabled=ins; un.Text="Uninstall"; }
  void Run(bool install){ var d=path.Text.Trim(); int[] sz=null; if(size.SelectedIndex>0) sz=size.SelectedItem.ToString().Split('x').Select(v=>int.Parse(v.Trim())).ToArray();
    if(!Mod.CanWrite(d)){ if(MessageBox.Show(this,"Windows protects this folder. The installer has to start again as administrator.","Breath of Fire IV HD Mod",MessageBoxButtons.OKCancel)==DialogResult.OK) try{ Process.Start(new ProcessStartInfo(Application.ExecutablePath,"/folder \""+d.TrimEnd('\\')+"\""){Verb="runas",UseShellExecute=true}); Close(); }catch{ } return; }
    if(!install&&MessageBox.Show(this,"Remove the HD mod from\n"+d+" ?\n\nThe game and your saves stay.","Uninstall",MessageBoxButtons.YesNo)!=DialogResult.Yes) return;
    busy=true; stop=false; go.Enabled=pick.Enabled=path.Enabled=size.Enabled=false; un.Text=install?"Stop":"Uninstall"; un.Enabled=install; int last=0;
    new Thread(()=>{ string msg; bool ok=false; try{ Action<int,string> say=(p,t)=>{ if(Environment.TickCount-last<100) return; last=Environment.TickCount; BeginInvoke((Action)(()=>{ bar.Value=Math.Min(1000,p); state.Text=t; })); }; if(install) Mod.Install(d,sz,say,()=>stop); else Mod.Uninstall(d,say); ok=true; msg=install?"Done. Start the game as usual. F6 changes the smoothness, F7 the game speed.":"The HD mod is removed. The game is as before."; }catch(Stop x){ msg=x.Message; }catch(Exception x){ msg="It did not work: "+x.Message; }
      BeginInvoke((Action)(()=>{ busy=false; pick.Enabled=path.Enabled=size.Enabled=true; Look(); bar.Value=ok?1000:0; state.Text=ok?"Finished.":"Not finished."; MessageBox.Show(this,msg,"Breath of Fire IV HD Mod",MessageBoxButtons.OK,ok?MessageBoxIcon.Information:MessageBoxIcon.Warning); })); }){IsBackground=true}.Start(); }
  [STAThread] static int Main(string[] a){
    if(a.Length>1&&(a[0]=="/install"||a[0]=="/uninstall")){ var log=Path.Combine(Path.GetTempPath(),"bof4 hd installer.log"); try{ int[] s=a.Length>3&&a[2]=="/size"?a[3].Split('x').Select(int.Parse).ToArray():null; if(a[0]=="/install") Mod.Install(a[1],s,(p,t)=>{},()=>false); else Mod.Uninstall(a[1],(p,t)=>{}); File.WriteAllText(log,a[0]=="/install"?"ok "+Mod.Last+" files copied":"ok"); return 0; }catch(Exception x){ File.WriteAllText(log,x is Stop?x.Message:x.ToString()); return 1; } }
    Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Win(a.Length>1&&a[0]=="/folder"?a[1]:null)); return 0; }
}
