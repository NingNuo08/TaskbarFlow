using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
[assembly:AssemblyTitle("TaskbarFlow")]
[assembly:AssemblyDescription("Intelligent taskbar visibility and appearance, in one control center.")]
[assembly:AssemblyCompany("TaskbarFlow Project")]
[assembly:AssemblyProduct("TaskbarFlow")]
[assembly:AssemblyVersion("1.0.2.0")]
[assembly:AssemblyFileVersion("1.0.2.0")]

namespace TaskbarFlow {
internal static class Program {
    internal static Icon Logo(){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("tf.icon"))using(var i=new Icon(s)){return (Icon)i.Clone();}}
    [STAThread]static int Main(string[] args){
        bool win=Environment.OSVersion.Platform==PlatformID.Win32NT;
        if(args.Length>=1&&(args[0]=="--self-test"||args[0]=="--ui-self-test"))return Checks.Run(args);
        if(args.Length>=1&&args[0]=="--bench")return Bench.Run(args);
        if(args.Length>=1&&args[0]=="--shots")return Bench.Shots(args);
        if(!win)return 3;
        if(args.Length>0&&args[0]=="--diagnose"){
            if(args.Length!=2)return 2;
            try{var dat=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TaskbarFlow");var bridge=new WindowsBridge(dat);string discovery;int barsFound=Bar.Scan(out discovery).Count;var lines=new System.Collections.Generic.List<string>{"TaskbarFlow 1.0.2 | Windows x64",DateTimeOffset.Now.ToString("o"),"Windows build: "+bridge.BuildNumber,"CLR: "+Environment.Version,"Explorer taskbars: "+barsFound,"Taskbar discovery: "+discovery,"Shell auto-hide: "+bridge.AutoHide,"Current file registered for login startup: "+bridge.Startup,"Independent TranslucentTB or existing TaskbarFlow renderer currently owns engine: "+W.MutexExists(AppearanceService.MutexName)};
              var conflict=AppearanceService.ExplorerConflict();lines.Add("Explorer still hosts an older appearance engine: "+(conflict??"no"));
              if(bridge.BuildNumber>=22000){var missing=AppearanceService.Missing();lines.Add(missing.Count==0?"Required framework checks: OK":"Missing: "+String.Join("; ",missing.ToArray()));}
              else lines.Add("Classic taskbar path: no modern renderer packages needed.");
              Files.Write(Path.GetFullPath(args[1]),String.Join(Environment.NewLine,lines.ToArray())+Environment.NewLine);return 0;
            }catch{return 1;}
        }
        try{try{W.SetProcessDpiAwarenessContext(new IntPtr(-4));}catch(EntryPointNotFoundException){W.SetProcessDPIAware();}
            bool owner;using(var mx=new Mutex(true,@"Local\TaskbarFlow.Desktop.1",out owner)){
                using(var activate=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\TaskbarFlow.Activate.1")){
                    if(!owner){if(!args.Contains("--tray"))activate.Set();return 0;}
                    try{
                        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
                        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TaskbarFlow");
                        Directory.CreateDirectory(root);
                        using(var host=new Host(root,new WindowsBridge(root),activate,false)){
                            host.Start(args.Contains("--tray"));Application.Run(host);
                        }
                    }finally{mx.ReleaseMutex();}
                }
            }return 0;
        }catch(Exception e){MessageBox.Show(e.Message,"TaskbarFlow 未能完成操作",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
    }
}
internal sealed class Host : ApplicationContext,IDisposable {
    internal Preferences P;internal ISystemBridge B;internal string Root,SettingsPath,Notice="";internal readonly bool Test;
    internal MainPanel Panel;internal bool Closing;internal string PreviewName="";internal int PreviewIndex=-1;
    NotifyIcon icon;Icon art;ContextMenuStrip menu;System.Windows.Forms.Timer tick,click,prewarm;readonly EventWaitHandle activate; readonly Stopwatch time=Stopwatch.StartNew();
    Preferences previewEffective;internal bool SaveOff;long previewUntil,lastLabel;bool stopping;string lastErr="";int lastThemeCheck;
    internal Host(string root,ISystemBridge bridge,EventWaitHandle signal,bool test){
        Root=root;SettingsPath=Path.Combine(root,"settings.json");B=bridge;Test=test;activate=signal;Directory.CreateDirectory(root);
        try{P=File.Exists(SettingsPath)?Preferences.From(Files.Read(SettingsPath)):new Preferences();}
        catch(Exception ex){string bak=SettingsPath+".invalid-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff");File.Move(SettingsPath,bak);P=new Preferences();Notice="原设置不可读，已单独保留，当前使用默认值。"+ex.Message;}
    }
    internal void Start(bool tray){
        Theme.Set(ResolveTheme(P.Theme));lastThemeCheck=Environment.TickCount;
        art=Program.Logo();Panel=new MainPanel(this); 
        if(!Test){
          menu=new ContextMenuStrip();menu.Items.Add("打开控制中心",null,delegate{Open();});menu.Items.Add("切换显示 / 自动隐藏",null,delegate{Toggle();});menu.Items.Add("退出 TaskbarFlow",null,delegate{Finish();});
          icon=new NotifyIcon{Icon=art,Text="TaskbarFlow · 任务栏控制中心",ContextMenuStrip=menu,Visible=P.Tray};
          click=new System.Windows.Forms.Timer{Interval=SystemInformation.DoubleClickTime+40};click.Tick+=delegate{click.Stop();Open();};
          icon.MouseClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left&&!suppressClick){click.Stop();click.Start();}else if(e.Button==MouseButtons.Left)suppressClick=false;};
          icon.MouseDoubleClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left){click.Stop();suppressClick=true;Toggle();}};
        }
        Configure(false);
        if(!tray)Open(); // launching the EXE again activates the existing panel even when its icon is hidden
        tick=new System.Windows.Forms.Timer{Interval=150};tick.Tick+=delegate{Pump();};tick.Start();
        StartPrewarm();
    }
    // Build the remaining tab pages one by one after the window is shown, so the first click on each tab is instant.
    void StartPrewarm(){
        if(Test)return;
        if(prewarm==null){prewarm=new System.Windows.Forms.Timer{Interval=140};prewarm.Tick+=delegate{if(Panel==null||Panel.IsDisposed||!Panel.PrewarmNext())prewarm.Stop();};}
        prewarm.Start();
    }
    bool suppressClick;
    void Pump(){if(stopping)return;try{TickOnce();}catch(Exception e){EventError(e);}}
    internal void TickOnce(){if(activate!=null&&activate.WaitOne(0))Open();
        if(PreviewIndex>=0&&time.ElapsedMilliseconds>=previewUntil)EndPreview();
        if(P.Theme=="system"&&unchecked(Environment.TickCount-lastThemeCheck)>=2000){lastThemeCheck=Environment.TickCount;bool dark=Theme.SystemPrefersDark();if(dark!=Theme.Dark)ApplyThemeFromPreferences();}
        B.Tick(previewEffective??P);if(time.ElapsedMilliseconds-lastLabel>=850){lastLabel=time.ElapsedMilliseconds;Panel.RefreshStatus();}
    }
    void EventError(Exception e){if(lastErr!=e.Message){lastErr=e.Message;Notice=e.Message;Panel.RefreshStatus();}}
    internal void Configure(bool restart){try{B.Configure(P,restart);if(icon!=null)icon.Visible=P.Tray;lastErr="";}catch(Exception e){EventError(e);}}
    internal void Save(bool configure){Model.ValidateEngine(P.Engine);if(!SaveOff)Files.WriteChanged(SettingsPath,Json.Pretty(P.Export()));if(configure){if(PreviewIndex>=0)ClearPreviewFlag();Configure(false);}Panel.RefreshStatus();}
    internal void Edit(Action a,bool configure=true){try{a();Save(configure);}catch(Exception e){Report(e);}}
    internal void Open(){if(Panel==null||Panel.IsDisposed)return;Panel.Show();if(Panel.WindowState==FormWindowState.Minimized)Panel.WindowState=FormWindowState.Normal;Panel.BringToFront();Panel.Activate();if(!Test)W.SetForegroundWindow(Panel.Handle);Panel.RefreshStatus();}
    internal void Toggle(){Edit(delegate{P.Mode=B.AutoHide?"shown":"hidden";});Panel.RefreshStatus();}
    internal static bool ResolveTheme(string mode){return mode=="dark"||(mode=="system"&&Theme.SystemPrefersDark());}
    internal void ApplyThemeFromPreferences(){Theme.Set(ResolveTheme(P.Theme));if(Panel!=null&&!Panel.IsDisposed)Panel.ApplyTheme();StartPrewarm();}
    internal void SetTheme(string mode){P.Theme=mode;Save(false);ApplyThemeFromPreferences();}
    internal void ToggleTheme(){SetTheme(Theme.Dark?"light":"dark");}
    internal void AskRepair(){
        if(!B.NeedsExplorerRestart){Configure(true);Panel.RefreshStatus();return;}
        if(!Test&&MessageBox.Show(Panel,"检测到旧版任务栏外观组件仍驻留在 Windows 资源管理器中，新版组件无法接管，任务栏因此保持不透明。\n\n修复需要重启 Windows 资源管理器：任务栏会短暂消失后自动恢复，已打开的文件资源管理器窗口会关闭，其他程序不受影响。\n\n现在重启资源管理器并重新连接外观组件吗？","修复任务栏透明",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        Notice="正在重启 Windows 资源管理器，请稍候…";Panel.RefreshStatus();Application.DoEvents();
        bool ok=false;try{ok=B.RestartExplorerAndRetry(P);}catch(Exception e){Notice=e.Message;Panel.RefreshStatus();return;}
        Notice=ok?"已重启资源管理器，正在重新连接外观组件。":"未能确认资源管理器已重新启动，请手动重启资源管理器或电脑后再试。";
        Panel.RefreshStatus();
    }
    internal void Report(Exception e){Notice=e.Message;if(!Test)MessageBox.Show(Panel,e.Message,"TaskbarFlow",MessageBoxButtons.OK,MessageBoxIcon.Information);Panel.RefreshStatus();}
    internal void Preview(int index){
        if(!P.Appearance){Report(new InvalidOperationException("请先启用外观，再预览场景。"));return;}
        var t=Preferences.From(Json.Compact(P.Export()));Map src=(Map)t.Engine[Model.Keys[index]];var look=Model.Look(Json.Get<string>(src,"accent","normal"),Json.Get<string>(src,"color","#00000000"),Json.Get<bool>(src,"show_peek",true),Json.Get<bool>(src,"show_line",true));look["blur_radius"]=src["blur_radius"];
        t.Engine[Model.Keys[0]]=look;for(int i=1;i<Model.Keys.Length;i++)((Map)t.Engine[Model.Keys[i]])["enabled"]=false;
        B.Configure(t,false);previewEffective=t;PreviewIndex=index;PreviewName=Model.Names[index];previewUntil=time.ElapsedMilliseconds+5000;Panel.RefreshStatus();
    }
    void ClearPreviewFlag(){previewEffective=null;PreviewIndex=-1;PreviewName="";}
    internal void EndPreview(){ClearPreviewFlag();Configure(false);Panel.RefreshStatus();}
    internal void Finish(){if(stopping)return;stopping=true;Closing=true;if(tick!=null)tick.Stop();if(click!=null)click.Stop();if(prewarm!=null)prewarm.Stop();try{B.Stop(P);}catch(Exception e){Notice=e.Message;}
         if(icon!=null)icon.Visible=false;if(Panel!=null&&!Panel.IsDisposed)Panel.Close();ExitThread();}
    protected override void Dispose(bool disposing){if(disposing){if(!stopping)Finish();if(icon!=null)icon.Dispose();if(menu!=null)menu.Dispose();if(art!=null)art.Dispose();if(click!=null)click.Dispose();if(tick!=null)tick.Dispose();if(Panel!=null)Panel.Dispose();}base.Dispose(disposing);}
}
}
