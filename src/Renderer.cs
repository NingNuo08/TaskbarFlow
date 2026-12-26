using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
namespace TaskbarFlow {
internal sealed class AppearanceService {
    public const string MutexName="344635E9-9AE4-4E60-B128-D53E25AB70A7";
    public const int ModalDialogGraceMs=2500,StartupTimeoutMs=15000;
    readonly string dir;Process child;IntPtr job;bool tried;string configText="";IntPtr trayWindow;string blocked;int lastProbe,startedAt;bool repairSuggested;
    public string State=L.S("准备外观组件","Preparing appearance engine"),Detail=L.S("Windows 11 原生任务栏引擎。","Windows 11 native taskbar engine.");
    public bool Blocked{get{return blocked!=null;}}
    public bool RepairSuggested{get{return repairSuggested;}}
    public AppearanceService(string data,int version){dir=Path.Combine(data,"renderer-2026.4-x64");}
    public static string Hash(Stream s){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","").ToLowerInvariant();}
    public static bool SameHash(string p,string h){if(!File.Exists(p))return false;using(var s=File.OpenRead(p))return Hash(s)==h;}
    public static string Digest(string name){int i=Array.IndexOf(Assets.Names,name);return i<0?null:Assets.Digests[i];}
    // Explorer keeps injected engine DLLs loaded until it exits. If a loaded ExplorerTAP/ExplorerHooks file differs
    // from the bundled build, the new engine cannot take over and would otherwise pop a modal "restart Explorer" dialog.
    internal static bool StaleModule(string moduleName,string path,out string expected){
        expected=null;
        if(String.Equals(moduleName,"ExplorerTAP.dll",StringComparison.OrdinalIgnoreCase))expected=Digest("ExplorerTAP.dll");
        else if(String.Equals(moduleName,"ExplorerHooks.dll",StringComparison.OrdinalIgnoreCase))expected=Digest("ExplorerHooks.dll");
        else return false;
        if(expected==null)return false;
        try{if(File.Exists(path))using(var s=File.OpenRead(path))return Hash(s)!=expected;}catch{}
        return true;
    }
    public static string ExplorerConflict(){
        try{
            IntPtr tray=W.FindWindow("Shell_TrayWnd",null);uint pid=W.Owner(tray);if(pid==0)return null;
            using(var proc=Process.GetProcessById((int)pid)){
                foreach(ProcessModule m in proc.Modules){
                    string expected;if(StaleModule(m.ModuleName,m.FileName,out expected))return m.FileName;
                }
            }
        }catch{} // The shell process could not be inspected; do not guess.
        return null;
    }
    // True when the engine cannot reach its TrayWindow in reasonable time, or a modal upstream dialog is blocking it.
    internal static bool StartupBlocked(bool modalDialogVisible,long elapsedMs){return (modalDialogVisible&&elapsedMs>=ModalDialogGraceMs)||elapsedMs>=StartupTimeoutMs;}
    static bool HasModalDialog(int pid){
        bool found=false;W.EnumWindows(delegate(IntPtr h,IntPtr d){uint id;W.GetWindowThreadProcessId(h,out id);if(id==(uint)pid&&W.IsWindowVisible(h)&&W.Class(h)=="#32770"){found=true;return false;}return true;},IntPtr.Zero);return found;
    }
    public static void Materialize(string target){
        Directory.CreateDirectory(target);Assembly a=Assembly.GetExecutingAssembly();
        for(int i=0;i<Assets.Names.Length;i++){
            string path=Path.Combine(target,Assets.Names[i].Replace('/',Path.DirectorySeparatorChar));if(SameHash(path,Assets.Digests[i]))continue;
            Directory.CreateDirectory(Path.GetDirectoryName(path));string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{using(Stream rs=a.GetManifestResourceStream("tf.render."+i))using(var f=File.Create(tmp)){if(rs==null)throw new IOException(L.S("缺少内置组件资源。","Bundled engine resource is missing."));rs.CopyTo(f);}
                if(!SameHash(tmp,Assets.Digests[i]))throw new IOException(L.S("组件完整性校验失败：","Engine integrity check failed: ")+Assets.Names[i]);
                if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
            }finally{if(File.Exists(tmp))File.Delete(tmp);}
        }
    }
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int GetPackagesByPackageFamily(string family,ref uint count,IntPtr names,ref uint len,IntPtr buf);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int GetStagedPackagePathByFullName(string name,ref uint len,StringBuilder path);
    static string PackagePath(string name){uint n=0;if(GetStagedPackagePathByFullName(name,ref n,null)!=122||n<2||n>32768)return null;var b=new StringBuilder((int)n);return GetStagedPackagePathByFullName(name,ref n,b)==0?b.ToString():null;}
    internal static bool MeetsPackageVersion(string package,Version min){
        if(String.IsNullOrEmpty(package))return false;
        string[] parts=package.Split(new char[]{'_'},StringSplitOptions.None);Version v;
        return parts.Length>=5&&(parts[2]=="x64"||parts[2]=="neutral")&&Version.TryParse(parts[1],out v)&&v>=min;
    }
    static string PackageName(string family,Version min){
        uint count=0,len=0;int e=GetPackagesByPackageFamily(family,ref count,IntPtr.Zero,ref len,IntPtr.Zero);
        if(e!=122||count==0||len==0||len>1024*1024||count>2048)return null;
        IntPtr names=Marshal.AllocHGlobal(checked((int)count*IntPtr.Size)),buf=Marshal.AllocHGlobal(checked((int)len*2));
        try{if(GetPackagesByPackageFamily(family,ref count,names,ref len,buf)!=0)return null;
            for(int i=0;i<count;i++){string s=Marshal.PtrToStringUni(Marshal.ReadIntPtr(names,i*IntPtr.Size));if(MeetsPackageVersion(s,min))return s;}
        }finally{Marshal.FreeHGlobal(buf);Marshal.FreeHGlobal(names);}return null;
    }
    public static List<string> Missing(){var l=new List<string>();
        if(PackageName("Microsoft.VCLibs.140.00_8wekyb3d8bbwe",new Version(14,0,33519,0))==null)l.Add(L.S("VCLibs UWP x64（vclibs-uwp-x64.appx）","VCLibs UWP x64 (vclibs-uwp-x64.appx)"));
        if(PackageName("Microsoft.UI.Xaml.2.8_8wekyb3d8bbwe",new Version(8,2501,31001,0))==null)l.Add(L.S("WinUI 2.8 x64（winui-x64.appx）","WinUI 2.8 x64 (winui-x64.appx)"));
        if(!new[]{"msvcp140.dll","msvcp140_atomic_wait.dll","vcruntime140.dll","vcruntime140_1.dll"}.All(n=>File.Exists(Path.Combine(Environment.SystemDirectory,n))) && String.IsNullOrEmpty(DesktopRuntime()))l.Add(L.S("VCLibs Desktop x64（vclibs-desktop-x64.appx）","VCLibs Desktop x64 (vclibs-desktop-x64.appx)"));
        return l;
    }
    static string DesktopRuntime(){string name=PackageName("Microsoft.VCLibs.140.00.UWPDesktop_8wekyb3d8bbwe",new Version(14,0,33728,0));return name==null?null:PackagePath(name);}
    [StructLayout(LayoutKind.Sequential)]struct Basic {public long ProcessUserTime,JobUserTime;public uint Flags;public UIntPtr Min,Max;public uint Active;public UIntPtr Affinity;public uint Priority,Scheduling;}
    [StructLayout(LayoutKind.Sequential)]struct IO {public ulong ReadOps,WriteOps,OtherOps,ReadBytes,WriteBytes,OtherBytes;}
    [StructLayout(LayoutKind.Sequential)]struct Limit {public Basic B;public IO I;public UIntPtr Pmem,Jmem,PeakP,PeakJ;}
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr CreateJobObject(IntPtr security,string name);
    [DllImport("kernel32.dll",SetLastError=true)]static extern bool SetInformationJobObject(IntPtr h,int kind,ref Limit p,int sz);
    [DllImport("kernel32.dll",SetLastError=true)]static extern bool AssignProcessToJobObject(IntPtr j,IntPtr p);
    [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern uint RegisterWindowMessage(string name);
    void PrepareJob(){job=CreateJobObject(IntPtr.Zero,null);if(job==IntPtr.Zero)throw new IOException(L.S("无法建立组件生命周期。","Could not establish the engine lifetime job."));var lim=new Limit{B=new Basic{Flags=0x2000}};if(!SetInformationJobObject(job,9,ref lim,Marshal.SizeOf(typeof(Limit)))){CloseHandle(job);job=IntPtr.Zero;throw new IOException(L.S("无法约束组件生命周期。","Could not constrain the engine lifetime."));}}
    void OwnWindows(uint msg,string cls,int wp=0){if(child==null||child.HasExited)return;int pid=child.Id;W.EnumWindows(delegate(IntPtr h,IntPtr d){uint id;W.GetWindowThreadProcessId(h,out id);if(id==pid&&W.Class(h)==cls)W.PostMessage(h,msg,new IntPtr(wp),IntPtr.Zero);return true;},IntPtr.Zero);}
    public void Refresh(){OwnWindows(0x0312,"TrayWindow",2);}
    public void Configure(Preferences p,bool restart){
        if(!p.Appearance){if(child!=null)Stop();tried=false;blocked=null;repairSuggested=false;State=L.S("已暂停","Paused");Detail=L.S("外观交还给 Windows；显隐仍可独立运行。","Appearance is handed back to Windows; visibility logic keeps running.");return;}
        if(restart){Stop();tried=false;}
        string s=Json.Pretty(p.Engine);
        if(child!=null&&!child.HasExited){
            if(s!=configText){Files.WriteChanged(Path.Combine(dir,"settings.json"),s);configText=s;}
            return;
        }
        if(tried)return;
        tried=true;
        try{
            if(W.MutexExists(MutexName)){blocked=null;repairSuggested=false;State=L.S("原 TranslucentTB 正在运行","Original TranslucentTB is running");Detail=L.S("请退出原版（不要同时启用它的自启动），再点「重试外观」。不会结束其他程序或改动其设置。","Quit the original app (and disable its own startup entry), then click “Retry appearance”. TaskbarFlow never ends other apps or changes their settings.");return;}
            var missing=Missing();if(missing.Count>0){blocked=null;repairSuggested=false;State=L.S("缺少 Windows 运行库","Missing Windows runtime");Detail=L.S("打开「运行库」并安装：","Open “Runtime” and install: ")+String.Join(L.S("；","; "),missing.ToArray())+L.S("。完成后点「重试外观」。",". Then click “Retry appearance”.");return;}
            string conflict=ExplorerConflict();
            if(conflict!=null){blocked=conflict;repairSuggested=true;State=L.S("需要重启资源管理器","Explorer restart required");Detail=L.F("检测到旧版任务栏外观组件仍驻留在资源管理器中（{0}），新版组件无法接管。点击「修复透明」重启资源管理器后即可恢复透明。","An older taskbar appearance engine is still loaded in Explorer ({0}), so the new engine cannot take over. Click “Fix transparency” to restart Explorer and recover transparency.",conflict);return;}
            blocked=null;repairSuggested=false;
            Materialize(dir);Files.WriteChanged(Path.Combine(dir,"settings.json"),s);configText=s;
            PrepareJob();var start=new ProcessStartInfo(Path.Combine(dir,"TranslucentTB.exe")){WorkingDirectory=dir,UseShellExecute=false};
            string temp=Path.Combine(Path.GetDirectoryName(dir),"renderer-temp");Directory.CreateDirectory(temp);string vc=DesktopRuntime();if(!String.IsNullOrWhiteSpace(vc))start.EnvironmentVariables["PATH"]=vc+";"+start.EnvironmentVariables["PATH"];start.EnvironmentVariables["TEMP"]=temp;start.EnvironmentVariables["TMP"]=temp;child=Process.Start(start);
            if(child==null||!AssignProcessToJobObject(job,child.Handle)){if(child!=null&&!child.HasExited)child.Kill();Stop();throw new IOException(L.S("Windows 未允许管理子组件。","Windows did not allow managing the child engine."));}
            trayWindow=IntPtr.Zero;startedAt=Environment.TickCount;State=L.S("组件启动中","Starting engine");Detail=L.S("正在连接资源管理器；无需打开第二个应用。","Connecting to Explorer; no second app is needed.");
        }catch(Exception ex){State=L.S("外观组件未启动","Appearance engine did not start");Detail=ex.Message;CloseResources();}
    }
    public void Check(Preferences p){
        if(child==null){
            // If Explorer was restarted outside TaskbarFlow (or Windows rebooted the shell), take over again without a manual retry.
            if(blocked!=null&&p.Appearance){int now=Environment.TickCount;if(unchecked(now-lastProbe)>=1000){lastProbe=now;if(ExplorerConflict()==null){tried=false;Configure(p,false);}}}
            return;
        }
        if(child.HasExited){int code=child.ExitCode;CloseResources();
            string conflict=ExplorerConflict();
            if(conflict!=null){blocked=conflict;repairSuggested=true;State=L.S("需要重启资源管理器","Explorer restart required");Detail=L.F("外观组件已退出（退出码 {0}）：旧版任务栏外观组件仍驻留在资源管理器中（{1}）。点击「修复透明」重启资源管理器后重试。","The appearance engine exited (code {0}): an older taskbar appearance engine is still loaded in Explorer ({1}). Click “Fix transparency” to restart Explorer and retry.",code,conflict);return;}
            blocked=null;State=L.S("外观组件已退出","Appearance engine exited");
            if(code==1){repairSuggested=true;Detail=L.S("组件退出码：1。常见原因是旧版外观组件残留或缺少运行库；可点击「修复透明」重启资源管理器，或检查运行库后重试。","Engine exit code: 1. This is usually a stale appearance engine or a missing runtime. Click “Fix transparency” to restart Explorer, or check the runtime and retry.");}
            else{repairSuggested=false;Detail=L.F("组件退出码：{0}。请检查运行库、原版冲突或 Windows 安全通知，然后重试。","Engine exit code: {0}. Check the runtime, conflicts with the original app, or Windows security notifications, then retry.",code);}
            return;
        }
        bool ready=false;int pid=child.Id;
        if(trayWindow!=IntPtr.Zero&&W.IsWindow(trayWindow)&&W.Owner(trayWindow)==(uint)pid&&W.Class(trayWindow)=="TrayWindow")ready=true;
        else{trayWindow=IntPtr.Zero;W.EnumWindows(delegate(IntPtr h,IntPtr d){uint id;W.GetWindowThreadProcessId(h,out id);if(id==(uint)pid&&W.Class(h)=="TrayWindow"){trayWindow=h;ready=true;return false;}return true;},IntPtr.Zero);}
        if(ready){State=L.S("原生外观运行中","Native appearance running");Detail=L.S("Windows 11 外观组件已连接；仅显示 TaskbarFlow 的托盘。","Windows 11 appearance engine is connected; only TaskbarFlow's tray icon is shown.");return;}
        // Startup watchdog: never sit at "Starting engine" forever if an upstream modal dialog blocks the worker.
        long elapsed=unchecked(Environment.TickCount-startedAt);bool modal=HasModalDialog(pid);
        if(StartupBlocked(modal,elapsed)){
            try{if(!child.HasExited)child.Kill();}catch{}
            CloseResources();string conflict=ExplorerConflict();blocked=conflict;repairSuggested=true;
            State=modal?L.S("外观组件被对话框阻塞","Appearance engine blocked by a dialog"):L.S("外观组件启动超时","Appearance engine startup timed out");
            Detail=conflict!=null?L.F("外观组件未能接管，旧版组件仍驻留在资源管理器中（{0}）。已停止该组件；点击「修复透明」重启资源管理器后重试。","The engine could not take over because an older engine is still loaded in Explorer ({0}). It was stopped; click “Fix transparency” to restart Explorer and retry.",conflict)
                :L.S("外观组件启动后未能连接资源管理器（可能被系统/上游对话框阻塞，或运行库不完整）。已停止该组件；请点击「修复透明」，或检查运行库后重试。","The engine started but never connected to Explorer (possibly blocked by a system/upstream dialog, or an incomplete runtime). It was stopped; click “Fix transparency”, or check the runtime and retry.");
        }
    }
    void CloseResources(){if(job!=IntPtr.Zero){CloseHandle(job);job=IntPtr.Zero;}if(child!=null){child.Dispose();child=null;}trayWindow=IntPtr.Zero;}
    public void Stop(){try{if(child!=null&&!child.HasExited){OwnWindows(0x0010,"TrayWindow");if(!child.WaitForExit(900)&&!child.HasExited)child.Kill();}}catch(InvalidOperationException){}finally{CloseResources();configText="";}}
}
}
