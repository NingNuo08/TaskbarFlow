using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace TaskbarFlow {
internal static class W {
    [StructLayout(LayoutKind.Sequential)] internal struct R {public int L,T,Rt,B; public Rectangle Rect {get{return Rectangle.FromLTRB(L,T,Rt,B);}}}
    [StructLayout(LayoutKind.Sequential)]internal struct Pt {public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]internal struct MI {public int Size;public R Screen,Work;public int Flags;}
    [StructLayout(LayoutKind.Sequential)]internal struct Appbar {public int Size;public IntPtr H;public uint Callback,Edge;public R Rect;public IntPtr Param;}
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]internal struct Os {public int Size,Major,Minor,Build,Platform;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string SP;}
    internal delegate bool WindowEnum(IntPtr h,IntPtr d);
    [DllImport("user32.dll")]internal static extern bool EnumWindows(WindowEnum cb,IntPtr data);
    [DllImport("user32.dll")]internal static extern bool EnumChildWindows(IntPtr parent,WindowEnum cb,IntPtr data);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="GetClassNameW",ExactSpelling=true)]internal static extern int GetClassName(IntPtr h,StringBuilder s,int n);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]internal static extern int GetWindowText(IntPtr h,StringBuilder s,int n);
    [DllImport("user32.dll")]internal static extern bool GetWindowRect(IntPtr h,out R r);
    [DllImport("user32.dll")]internal static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")]internal static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")]internal static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="FindWindowW",ExactSpelling=true)]internal static extern IntPtr FindWindow(string cls,string title);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="FindWindowExW",ExactSpelling=true)]internal static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string title);
    [DllImport("user32.dll")]internal static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")]internal static extern IntPtr MonitorFromRect(ref R rect,int flags);
    [DllImport("user32.dll")]internal static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")]internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]internal static extern IntPtr GetAncestor(IntPtr h,uint flag);
    [DllImport("user32.dll")]internal static extern bool GetCursorPos(out Pt p);
    [DllImport("user32.dll")]internal static extern IntPtr WindowFromPoint(Pt p);
    [DllImport("user32.dll")]internal static extern IntPtr MonitorFromWindow(IntPtr h,int flags);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="GetMonitorInfoW",ExactSpelling=true)]internal static extern bool GetMonitorInfo(IntPtr mon,ref MI mi);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]internal static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
    [DllImport("user32.dll",ExactSpelling=true)]internal static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
    [DllImport("shell32.dll")]internal static extern UIntPtr SHAppBarMessage(uint m,ref Appbar data);
    [DllImport("dwmapi.dll",EntryPoint="DwmGetWindowAttribute")]internal static extern int GetCloak(IntPtr h,int a,out int v,int size);
    [DllImport("dwmapi.dll",EntryPoint="DwmGetWindowAttribute")]internal static extern int GetFrame(IntPtr h,int a,out R v,int size);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="SystemParametersInfoW",ExactSpelling=true,SetLastError=true)]internal static extern bool GetSpi(uint action,uint u,out int val,uint flags);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="SystemParametersInfoW",ExactSpelling=true,SetLastError=true)]internal static extern bool SetSpi(uint action,uint u,IntPtr val,uint flags);
    [DllImport("ntdll.dll")]internal static extern int RtlGetVersion(ref Os os);
    [DllImport("user32.dll")]internal static extern bool SetProcessDpiAwarenessContext(IntPtr ctx);
    [DllImport("user32.dll")]internal static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]internal static extern bool SetForegroundWindow(IntPtr h);
    internal static int Build(){var v=new Os();v.Size=Marshal.SizeOf(typeof(Os));return RtlGetVersion(ref v)==0?v.Build:Environment.OSVersion.Version.Build;}
    internal static string Class(IntPtr h){if(h==IntPtr.Zero)return "";var b=new StringBuilder(160);GetClassName(h,b,b.Capacity);return b.ToString();}
    internal static string Title(IntPtr h){var b=new StringBuilder(512);GetWindowText(h,b,b.Capacity);return b.ToString();}
    internal static bool Desktop(string c){return c=="Progman"||c=="WorkerW";}
    [DllImport("kernel32.dll",SetLastError=true)]static extern IntPtr OpenProcess(uint access,bool inherit,uint id);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,EntryPoint="QueryFullProcessImageNameW",ExactSpelling=true,SetLastError=true)]static extern bool QueryFullProcessImageName(IntPtr process,uint flags,StringBuilder name,ref uint length);
    [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);
    internal static string Proc(IntPtr h){
        uint id=Owner(h);if(id==0)return "";
        IntPtr ph=OpenProcess(0x1000,false,id);
        if(ph!=IntPtr.Zero){try{var b=new StringBuilder(32768);uint len=(uint)b.Capacity;if(QueryFullProcessImageName(ph,0,b,ref len))return Path.GetFileNameWithoutExtension(b.ToString());}finally{CloseHandle(ph);}}
        try{using(var p=Process.GetProcessById((int)id))return p.ProcessName??"";}catch{return "";}
    }
    internal static bool IsShellPopup(string c,string proc){return c=="TaskListThumbnailWnd"||c=="NotifyIconOverflowWindow"||c=="TopLevelWindowForOverflowXamlIsland"||c=="MultitaskingViewFrame"||c=="TaskSwitcherWnd"||c=="XamlExplorerHostIslandWindow"||proc=="StartMenuExperienceHost"||proc=="SearchHost"||proc=="SearchApp"||proc=="ShellExperienceHost";}
    internal static bool Visible(IntPtr h){if(h==IntPtr.Zero||!IsWindowVisible(h)||IsIconic(h))return false;int cloaked;return GetCloak(h,14,out cloaked,4)!=0||cloaked==0;}
    internal static bool Frame(IntPtr h,out Rectangle r){R q;if(GetFrame(h,9,out q,16)==0||GetWindowRect(h,out q)){r=q.Rect;return r.Width>0&&r.Height>0;}r=Rectangle.Empty;return false;}
    internal static bool MutexExists(string name){try{using(Mutex m=Mutex.OpenExisting(name)){return true;}}catch(WaitHandleCannotBeOpenedException){return false;}catch(UnauthorizedAccessException){return true;}}
    internal static bool Auto(){var a=new Appbar{Size=Marshal.SizeOf(typeof(Appbar)),H=FindWindow("Shell_TrayWnd",null)};return (SHAppBarMessage(4,ref a).ToUInt64()&1)!=0;}
    internal static void Auto(bool b){
        var a=new Appbar{Size=Marshal.SizeOf(typeof(Appbar)),H=FindWindow("Shell_TrayWnd",null)};
        long f=(long)SHAppBarMessage(4,ref a).ToUInt64();if(((f&1)!=0)==b)return;
        if(a.H==IntPtr.Zero)a.H=FindWindowEx(IntPtr.Zero,IntPtr.Zero,"Shell_TrayWnd",null);
        if(a.H==IntPtr.Zero){IntPtr h=IntPtr.Zero;EnumWindows(delegate(IntPtr p,IntPtr d){if(Class(p)=="Shell_TrayWnd"&&(Owner(p)==Owner(GetShellWindow())&&Owner(p)!=0||ExplorerName(Proc(p)))){h=p;return false;}return true;},IntPtr.Zero);a.H=h;}
        if(a.H==IntPtr.Zero){R rect;if(!TryAppbarRect(out rect))throw new InvalidOperationException(L.S("Windows 任务栏尚不可用。","The Windows taskbar is not available yet."));throw new InvalidOperationException(L.S("Windows 已返回任务栏位置，但尚未提供其主窗口句柄。不能确认自动隐藏设置。","Windows returned a taskbar rectangle but no main window handle yet; auto-hide cannot be confirmed."));}
        a.Param=new IntPtr(b?f|1:f&~1L);SHAppBarMessage(10,ref a);
    }
    internal static bool Animation(){int v;if(!GetSpi(0x1002,0,out v,0))throw new InvalidOperationException(L.S("无法读取 Windows 动画设置。","Could not read the Windows animation setting."));return v!=0;}
    internal static void Animation(bool b){if(!SetSpi(0x1003,0,b?new IntPtr(1):IntPtr.Zero,3))throw new InvalidOperationException(L.S("Windows 未接受动画设置。","Windows did not accept the animation setting."));}
    internal static uint Owner(IntPtr h){uint id=0;if(h!=IntPtr.Zero)GetWindowThreadProcessId(h,out id);return id;}
    internal static bool TryAppbarRect(out R r){var a=new Appbar{Size=Marshal.SizeOf(typeof(Appbar))};bool success=SHAppBarMessage(5,ref a).ToUInt64()!=0;r=a.Rect;return success&&r.Rect.Width>0&&r.Rect.Height>0;}
    internal static bool ExplorerName(string name){return String.Equals(name,"explorer",StringComparison.OrdinalIgnoreCase)||String.Equals(name,"explorer.exe",StringComparison.OrdinalIgnoreCase);}
    internal static bool TrustTaskbar(uint shell,uint primary,uint candidate,string name,bool directPrimary,bool confirmedPosition){
        if(candidate==0)return false;
        if((shell!=0&&shell==candidate)||(primary!=0&&primary==candidate))return true;
        return ExplorerName(name)||(String.IsNullOrEmpty(name)&&directPrimary&&confirmedPosition);
    }
    internal static bool IsBar(string c){return c=="Shell_TrayWnd"||c=="Shell_SecondaryTrayWnd";}
    // Explorer keeps injected appearance DLLs loaded until it exits. Restarting the shell is the only way to unload them.
    internal static bool RestartExplorer(int timeoutMs){
        IntPtr tray=FindWindow("Shell_TrayWnd",null);uint oldPid=Owner(tray);if(oldPid==0)return false;
        try{using(var p=Process.GetProcessById((int)oldPid)){p.Kill();p.WaitForExit(6000);}}catch{return false;}
        var sw=Stopwatch.StartNew();bool launched=false;
        while(sw.ElapsedMilliseconds<timeoutMs){
            System.Threading.Thread.Sleep(200);
            IntPtr t=FindWindow("Shell_TrayWnd",null);uint pid=Owner(t);
            if(t!=IntPtr.Zero&&pid!=0&&pid!=oldPid&&IsWindowVisible(t))return true;
            if(!launched&&sw.ElapsedMilliseconds>=2500){launched=true;try{Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"));}catch{}}
        }
        return false;
    }
}
internal sealed class Bar {
    public IntPtr Handle,Monitor;public Rectangle Screen;public bool Shown;public Rectangle Slot;public Rectangle Actual;
    public bool GeometryOnly;public bool Verified;
    public static List<Bar> Scan(){string ignore;return Scan(out ignore);}
    public static List<Bar> Scan(out string report){
        var bars=new List<Bar>();var candidate=new HashSet<IntPtr>();var direct=new HashSet<IntPtr>();
        IntPtr primary=W.FindWindow("Shell_TrayWnd",null);
        if(primary!=IntPtr.Zero){candidate.Add(primary);direct.Add(primary);}
        foreach(string cn in new[]{"Shell_TrayWnd","Shell_SecondaryTrayWnd"}){
            IntPtr after=IntPtr.Zero;
            for(int i=0;i<64;i++){IntPtr h=W.FindWindowEx(IntPtr.Zero,after,cn,null);if(h==IntPtr.Zero||h==after)break;candidate.Add(h);direct.Add(h);after=h;}
        }
        bool enumOk=W.EnumWindows(delegate(IntPtr h,IntPtr d){if(W.IsBar(W.Class(h)))candidate.Add(h);return true;},IntPtr.Zero);
        uint shell=W.Owner(W.GetShellWindow()),primaryOwner=0;W.R appbar;bool hasAppbar=W.TryAppbarRect(out appbar);
        var detail=new StringBuilder();int rejected=0;
        if(primary!=IntPtr.Zero){
            uint owner=W.Owner(primary);string name=W.Proc(primary);W.R probe;
            bool geometry=hasAppbar&&W.GetWindowRect(primary,out probe)&&Model.Intersects(probe.Rect,appbar.Rect);
            if(W.TrustTaskbar(shell,0,owner,name,true,geometry))primaryOwner=owner;
        }
        foreach(IntPtr h in candidate){
            string cls=W.Class(h),name=W.Proc(h);uint owner=W.Owner(h);
            bool trusted=W.IsBar(cls)&&W.TrustTaskbar(shell,primaryOwner,owner,name,false,false);
            var b=new Bar{Handle=h,Verified=trusted};
            if(!trusted){rejected++;detail.Append(" class=").Append(cls).Append(" owner=").Append(owner==0?"unavailable":owner==shell?"shell":owner==primaryOwner?"primary":W.ExplorerName(name)?"explorer":"unconfirmed").Append(";");continue;}
            if(b.Read())bars.Add(b);else {rejected++;detail.Append(" trusted handle geometry unavailable;");}
        }
        if(!bars.Any(b=>W.Class(b.Handle)=="Shell_TrayWnd")&&hasAppbar){
            // The public shell API confirms a real primary taskbar even if HWND/name/rect queries fail.
            var b=new Bar{Handle=IntPtr.Zero,GeometryOnly=true,Verified=false};
            if(b.Read()&&!bars.Any(other=>other.Monitor==b.Monitor&&Model.Intersects(other.Slot,b.Slot)))bars.Add(b);
        }
        report=String.Format("EnumWindows={0}; class candidates={1}; direct handles={2}; owner rejections/rect failures={3}; ABM_GETTASKBARPOS={4}; geometry-only={5}",enumOk,candidate.Count,direct.Count,rejected,hasAppbar,bars.Count(b=>b.GeometryOnly))+detail.ToString();
        return bars;
    }
    public bool Read(){
        W.R r;
        if(GeometryOnly){if(!W.TryAppbarRect(out r))return false;Monitor=W.MonitorFromRect(ref r,2);}
        else{
            if(!W.IsWindow(Handle)||!W.IsBar(W.Class(Handle))||!W.GetWindowRect(Handle,out r))return false;
            Monitor=W.MonitorFromWindow(Handle,2);if(Monitor==IntPtr.Zero)Monitor=W.MonitorFromRect(ref r,2);
        }
        Actual=r.Rect;if(Actual.Width<=0||Actual.Height<=0)return false;
        var mi=new W.MI{Size=Marshal.SizeOf(typeof(W.MI))};if(Monitor==IntPtr.Zero||!W.GetMonitorInfo(Monitor,ref mi)){
            var sc=System.Windows.Forms.Screen.FromRectangle(Actual); Screen=sc.Bounds;
        }else Screen=mi.Screen.Rect;
        if(Screen.Width<=0||Screen.Height<=0)return false;
        Slot=Model.Docked(Actual,Screen);
        Shown=GeometryOnly?!W.Auto():Math.Abs(Actual.Left-Slot.Left)<=2&&Math.Abs(Actual.Top-Slot.Top)<=2;return true;
    }
}
internal interface ISystemBridge {
    string Running {get;} string Rendering {get;}string RuntimeDetail {get;} bool Startup {get;set;}bool Animations{get;set;}bool AutoHide{get;}
    string SnapshotDetails();int BuildNumber{get;}int Bars{get;} void Tick(Preferences p);void Configure(Preferences p,bool restart);void Stop(Preferences p);void OpenDependencies();void RefreshLook();
    bool NeedsExplorerRestart{get;} bool RepairSuggested{get;} bool RestartExplorerAndRetry(Preferences p);
}
internal sealed class FakeBridge : ISystemBridge {
    public string Running{get{return L.S("模拟任务栏 • 界面测试","Simulated taskbar • UI test");}}public string Rendering{get;private set;}public string RuntimeDetail{get{return L.S("模拟系统，不更改真实设置","Simulated system; real settings are not changed");}}public bool Startup{get;set;}public bool Animations{get;set;}public bool AutoHide{get;set;}public int BuildNumber{get{return 26100;}}public int Bars{get{return 2;}}public string SnapshotDetails(){return "Simulated: no personal window data.";}public string LastJson;public int ConfigureCount;
    public bool NeedsExplorerRestart{get;set;}public bool RepairSuggested{get;set;}public int RepairCount;
    public void Tick(Preferences p){}public void Configure(Preferences p,bool restart){LastJson=Json.Compact(p.Engine);ConfigureCount++;Rendering=p.Appearance?L.S("运行中","Running"):L.S("已暂停","Paused");}public void Stop(Preferences p){}public void OpenDependencies(){}public void RefreshLook(){}
    public bool RestartExplorerAndRetry(Preferences p){RepairCount++;NeedsExplorerRestart=false;RepairSuggested=false;Configure(p,true);return true;}
}
internal sealed class WindowsBridge : ISystemBridge {
    readonly string root,session; readonly AppearanceService renderer;readonly ClassicRenderer classic;
    bool? original; string previousMode="";int count;long fallbackSince;bool? fallbackDesired;bool oldApp;bool adaptiveFallback,forceScan;string discovery="not yet scanned",fallbackReason=""; readonly Dictionary<IntPtr,PendingVisibility> pending=new Dictionary<IntPtr,PendingVisibility>(); readonly int build; List<Bar> bars=new List<Bar>();string status=L.S("正在连接 Explorer","Connecting to Explorer");
    readonly Dictionary<IntPtr,HashSet<IntPtr>> retained=new Dictionary<IntPtr,HashSet<IntPtr>>();
    readonly Dictionary<IntPtr,long> lastCommand=new Dictionary<IntPtr,long>(); readonly Stopwatch watch=Stopwatch.StartNew();
    sealed class PendingVisibility{public bool Want;public long Since;}
    internal static bool PrivateMessageTimedOut(long started,long now){return now>=started&&now-started>=2300;}
    IntPtr lastFocus;string focusProcess="";
    public WindowsBridge(string rootDir){root=rootDir;session=Path.Combine(root,"visibility-session.json");build=W.Build();renderer=new AppearanceService(root,build);classic=new ClassicRenderer();
        if(File.Exists(session)){try{var m=Json.Parse(Files.Read(session));if(m.ContainsKey("was_auto")&&m["was_auto"] is bool)original=(bool)m["was_auto"];}catch{}}
    }
    public int BuildNumber{get{return build;}}public int Bars{get{return bars.Count;}}public string Running{get{return status;}}public string Rendering{get{return build>=22000?renderer.State:classic.State;}}public string RuntimeDetail{get{return build>=22000?renderer.Detail:L.S("经典任务栏由主进程处理；不需要 WinUI 2 运行库。","Classic taskbar is handled in-process; no WinUI 2 runtime needed.");}}
    public bool NeedsExplorerRestart{get{return build>=22000&&renderer.Blocked;}}
    public bool RepairSuggested{get{return build>=22000&&renderer.RepairSuggested;}}
    public bool RestartExplorerAndRetry(Preferences p){
        if(build<22000)return false;
        renderer.Stop();
        if(!W.RestartExplorer(12000))return false;
        Configure(p,true);
        return !renderer.Blocked&&!renderer.RepairSuggested;
    }
    public string SnapshotDetails(){
       var lines=new List<string>{"Dynamic visibility details (no window titles/process paths):","Mode: "+previousMode,"Was auto-hide before control: "+(original.HasValue?original.Value.ToString():"not owned"),"External SmartTaskbar detected: "+oldApp,"Discovery: "+discovery,"Adaptive compatibility: "+adaptiveFallback+"; "+fallbackReason};int i=0;
       foreach(var b in bars){int n=0;HashSet<IntPtr> hs;if(retained.TryGetValue(b.Handle,out hs))n=hs.Count;
         lines.Add(String.Format("Screen {0}: display={1}; bar={2}; docked target={3}; fully shown={4}; remembered occluders={5}",++i,b.Screen,b.Actual,b.Slot,b.Shown,n));}
       return String.Join(Environment.NewLine,lines.ToArray());
    }
    public bool Startup{
      get{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")){var s=k==null?null:k.GetValue("TaskbarFlow") as string;return String.Equals(s,StartupCommand(),StringComparison.OrdinalIgnoreCase);}}
      set{using(var k=Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")){if(value)k.SetValue("TaskbarFlow",StartupCommand(),RegistryValueKind.String);else k.DeleteValue("TaskbarFlow",false);}}
    }
    internal static string LoginCommandFor(string path){if(String.IsNullOrWhiteSpace(path)||path.IndexOf('"')>=0)throw new ArgumentException(L.S("启动路径无效。","Invalid startup path."));return ((char)34)+path+((char)34)+" --tray";}
    string StartupCommand(){return LoginCommandFor(System.Windows.Forms.Application.ExecutablePath);}
    public bool Animations{get{return W.Animation();}set{W.Animation(value);}}public bool AutoHide{get{return W.Auto();}}
    void Own(bool value){if(!original.HasValue){original=W.Auto();Files.Write(session,Json.Pretty(Json.MapOf("was_auto",original.Value)));}W.Auto(value);}
    void Release(string behavior){if(!original.HasValue)return;if(behavior=="restore")W.Auto(original.Value);if(behavior=="show")W.Auto(false);original=null;if(File.Exists(session))File.Delete(session);}
    public void Configure(Preferences p,bool restart){if(restart||previousMode!=p.Mode){lastCommand.Clear();retained.Clear();pending.Clear();fallbackDesired=null;adaptiveFallback=false;fallbackReason="";count=0;previousMode=p.Mode;}
        if(p.Mode=="system")Release("restore");
        if(build>=22000)renderer.Configure(p,restart);else classic.Configure(p,restart);Tick(p);}
    public void OpenDependencies(){string d=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Runtime");if(!Directory.Exists(d))throw new IOException(L.S("请完整解压 ZIP；未找到 Runtime 文件夹。","Extract the full ZIP first; the Runtime folder was not found."));Process.Start(new ProcessStartInfo(d){UseShellExecute=true});}
    public void RefreshLook(){if(build>=22000)renderer.Refresh();else classic.Invalidate();}
    public void Tick(Preferences p){
      if(forceScan){forceScan=false;count=0;}
      if(count%8==0){
        bars=Bar.Scan(out discovery);if(bars.Any(b=>b.GeometryOnly)){adaptiveFallback=true;fallbackReason=L.S("使用系统确认的任务栏位置","using the system-confirmed taskbar position");}var handles=new HashSet<IntPtr>(bars.Select(b=>b.Handle));foreach(var k in lastCommand.Keys.ToArray())if(!handles.Contains(k))lastCommand.Remove(k);
        foreach(var k in retained.Keys.ToArray())if(!handles.Contains(k))retained.Remove(k);
        foreach(var k in pending.Keys.ToArray())if(!handles.Contains(k))pending.Remove(k);
        if(count%48==0)oldApp=W.MutexExists("{959d3545-aa5c-42a8-a327-6e2c079daa94}")||OtherSmartRunning();
        if(bars.Count>0&&!oldApp&&p.Mode!="system"&&!(p.Mode=="smart"&&(p.Compat||adaptiveFallback)))Own(p.Mode!="shown");
        if(build>=22000)renderer.Check(p);
      }
      if(build<22000&&count%4==0)classic.Tick(p,bars);
      count=(count+1)%8000;
      if(oldApp){status=L.S("原 SmartTaskbar 正在运行，显隐已让出","Original SmartTaskbar is running; visibility yielded");return;}
      if(bars.Count==0){forceScan=true;status=L.S("尚未找到 Windows 任务栏；可在设置中保存诊断快照","Windows taskbar not found yet; save a diagnostics snapshot in Settings");return;}
      if(p.Mode!="smart"){status=Model.ModeNames[Array.IndexOf(Model.Modes,p.Mode)];return;}
      W.Pt pt;bool havePt=W.GetCursorPos(out pt);IntPtr mouse=havePt?W.WindowFromPoint(pt):IntPtr.Zero,mroot=mouse!=IntPtr.Zero?W.GetAncestor(mouse,2):IntPtr.Zero;
      string mc=W.Class(mroot);IntPtr fg=W.GetForegroundWindow();string fc=W.Class(fg);
      if(fg!=lastFocus){focusProcess=W.Proc(fg);lastFocus=fg;}
      bool desk=W.Desktop(fc),popup=W.IsShellPopup(fc,focusProcess);
      IntPtr fm=W.MonitorFromWindow(fg,2);Rectangle fr=Rectangle.Empty;bool valid=W.Visible(fg)&&W.Frame(fg,out fr);
      bool compat=p.Compat||adaptiveFallback;int show=0,hide=0,hold=0,readable=0;
      foreach(Bar b in bars){
        if(!b.Read()){forceScan=true;continue;}readable++;
        bool on=(b.Handle!=IntPtr.Zero&&(mouse==b.Handle||mroot==b.Handle))||(havePt&&b.Actual.Contains(pt.X,pt.Y));
        bool same=fm==b.Monitor,intersect=valid&&(Model.Intersects(fr,b.Slot)||(compat&&same&&W.IsZoomed(fg)));
        HashSet<IntPtr> cache;if(!retained.TryGetValue(b.Handle,out cache)){cache=new HashSet<IntPtr>();retained[b.Handle]=cache;}
        if(!p.Less||desk)cache.Clear();
        if(p.Less&&same&&valid&&intersect&&!W.IsBar(fc)&&!popup&&!desk&&((long)fr.Width*fr.Height)*3>(long)b.Screen.Width*b.Screen.Height)cache.Add(fg);
        if(cache.Count>128)cache.Clear();
        cache.RemoveWhere(k=>{Rectangle q;return !W.Visible(k)||W.MonitorFromWindow(k,2)!=b.Monitor||!W.Frame(k,out q)||!Model.Intersects(q,b.Slot);});
        int dir=Model.Decide(on,(popup||W.IsBar(fc))&&same||mc=="TaskListThumbnailWnd"&&W.MonitorFromWindow(mroot,2)==b.Monitor,desk,same,valid,intersect,p.Less&&cache.Count>0);
        if(dir<0){hold++;pending.Remove(b.Handle);continue;}if(dir==1)show++;else hide++;
        if(compat||!b.Verified){pending.Remove(b.Handle);continue;}
        bool desired=dir==1;if(desired==b.Shown){pending.Remove(b.Handle);continue;}
        long now=watch.ElapsedMilliseconds,lt;PendingVisibility qv;
        if(!pending.TryGetValue(b.Handle,out qv)||qv.Want!=desired){pending[b.Handle]=new PendingVisibility{Want=desired,Since=now};}
        else if(PrivateMessageTimedOut(qv.Since,now)){adaptiveFallback=true;fallbackReason=L.S("Explorer 未响应该显隐消息","Explorer did not respond to the visibility message");pending.Clear();break;}
        if(lastCommand.TryGetValue(b.Handle,out lt)&&now-lt<240)continue;
        if(!W.PostMessage(b.Handle,0x05D1,dir==1?new IntPtr(1):IntPtr.Zero,dir==1?b.Monitor:IntPtr.Zero)){adaptiveFallback=true;fallbackReason=L.S("Explorer 拒绝显隐消息","Explorer rejected the visibility message");pending.Clear();break;}lastCommand[b.Handle]=now;
      }
      if(readable==0){status=L.S("已发现任务栏，等待有效边框定位","Taskbar found; waiting for a valid rectangle");return;}
      if(adaptiveFallback&&!compat){fallbackDesired=null;status=L.S("已自动切换到系统兼容模式；","Automatically switched to system compatibility mode; ")+fallbackReason;return;}
      if(compat){
        if(hold>0){fallbackDesired=null;status=L.S("系统兼容模式：保持当前状态","System compatibility mode: holding current state");return;}
        bool target=hide>0;long now=watch.ElapsedMilliseconds;
        if(!fallbackDesired.HasValue||fallbackDesired.Value!=target){fallbackDesired=target;fallbackSince=now;}
        else if(now-fallbackSince>=360)Own(target);
        status=(W.Auto()!=target?L.S("系统兼容模式：等待 Windows 应用","System compatibility mode: waiting for Windows to apply"):target?L.S("系统兼容模式：自动隐藏","System compatibility mode: auto-hide"):L.S("系统兼容模式：显示","System compatibility mode: show"))+(adaptiveFallback?L.S("（"," (")+fallbackReason+L.S("）",")"):"");return;
      }
      status=L.F("智能避让：显示 {0} · 避让 {1} · 悬停 {2}","Smart auto-hide: show {0} · hide {1} · hold {2}",show,hide,hold);
    }
    static bool OtherSmartRunning(){foreach(string name in new[]{"SmartTaskbar","SmartTaskbar.Win10"}){var a=Process.GetProcessesByName(name);try{if(a.Length>0)return true;}finally{foreach(var p in a)p.Dispose();}}return false;}
    public void Stop(Preferences p){try{if(build>=22000)renderer.Stop();else classic.Stop();}finally{if(!oldApp)Release(p.OnExit);}}
}
}
