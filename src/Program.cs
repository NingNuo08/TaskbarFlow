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
[assembly:AssemblyVersion(TaskbarFlow.AppInfo.FileVersion)]
[assembly:AssemblyFileVersion(TaskbarFlow.AppInfo.FileVersion)]

namespace TaskbarFlow {
internal static class Program {
    internal static Icon Logo(){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("tf.icon"))using(var i=new Icon(s)){return (Icon)i.Clone();}}
    [STAThread]static int Main(string[] args){
        bool win=Environment.OSVersion.Platform==PlatformID.Win32NT;
        if(args.Length>=1&&(args[0]=="--self-test"||args[0]=="--ui-self-test"))return Checks.Run(args);
        if(args.Length>=1&&args[0]=="--bench")return Bench.Run(args);
        if(args.Length>=1&&args[0]=="--shots")return Bench.Shots(args);
        if(args.Length>=1&&args[0]=="--soak")return Bench.Soak(args);
        if(!win)return 3;
        if(args.Length>0&&args[0]=="--diagnose"){
            if(args.Length!=2)return 2;
            try{var dat=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TaskbarFlow");var bridge=new WindowsBridge(dat);string discovery;int barsFound=Bar.Scan(out discovery).Count;var lines=new System.Collections.Generic.List<string>{"TaskbarFlow "+AppInfo.Version+" | Windows x64",DateTimeOffset.Now.ToString("o"),"Windows build: "+bridge.BuildNumber,"CLR: "+Environment.Version,"Explorer taskbars: "+barsFound,"Taskbar discovery: "+discovery,"Shell auto-hide: "+bridge.AutoHide,"Current file registered for login startup: "+bridge.Startup,"Independent TranslucentTB or existing TaskbarFlow renderer currently owns engine: "+W.MutexExists(AppearanceService.MutexName)};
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
        }catch(Exception e){try{L.Apply("system");Ui.InitDpi();Theme.Set(Theme.SystemPrefersDark());using(var d=new MessageDialog(L.S("TaskbarFlow 未能完成操作","TaskbarFlow could not complete the operation"),e.Message,false))d.ShowDialog();}catch{MessageBox.Show(e.Message,"TaskbarFlow",MessageBoxButtons.OK,MessageBoxIcon.Error);}return 1;}
    }
}
internal sealed class ThemeMenuColors : ProfessionalColorTable {
    public override Color ToolStripDropDownBackground{get{return Theme.CardBg;}}
    public override Color MenuBorder{get{return Theme.Border;}}
    public override Color MenuItemBorder{get{return Theme.Border;}}
    public override Color MenuItemSelected{get{return Theme.NavHoverBg;}}
    public override Color MenuItemSelectedGradientBegin{get{return Theme.NavHoverBg;}}
    public override Color MenuItemSelectedGradientEnd{get{return Theme.NavHoverBg;}}
    public override Color MenuItemPressedGradientBegin{get{return Theme.ControlBg;}}
    public override Color MenuItemPressedGradientEnd{get{return Theme.ControlBg;}}
    public override Color ImageMarginGradientBegin{get{return Theme.CardBg;}}
    public override Color ImageMarginGradientMiddle{get{return Theme.CardBg;}}
    public override Color ImageMarginGradientEnd{get{return Theme.CardBg;}}
    public override Color SeparatorDark{get{return Theme.Border;}}
    public override Color SeparatorLight{get{return Theme.Border;}}
}
internal sealed class Host : ApplicationContext,IDisposable {
    internal Preferences P;internal ISystemBridge B;internal string Root,SettingsPath,Notice="";internal readonly bool Test;
    internal MainPanel Panel;internal bool Closing;internal string PreviewName="";internal int PreviewIndex=-1;
    NotifyIcon icon;Icon art;ContextMenuStrip menu;System.Windows.Forms.Timer tick,click,prewarm;readonly EventWaitHandle activate; readonly Stopwatch time=Stopwatch.StartNew();
    Preferences previewEffective;internal bool SaveOff;long previewUntil,lastLabel;string lastErr="",settingsError="",pendingError="";int lastThemeCheck;
    volatile bool stopping,repairing;readonly object sync=new object();Thread poller;volatile bool pollStop;bool visualDirty,visualDirtyLanguage;
    internal Host(string root,ISystemBridge bridge,EventWaitHandle signal,bool test){
        Root=root;SettingsPath=Path.Combine(root,"settings.json");B=bridge;Test=test;activate=signal;Directory.CreateDirectory(root);
        try{P=File.Exists(SettingsPath)?Preferences.From(Files.Read(SettingsPath)):new Preferences();}
        catch(Exception ex){string bak=SettingsPath+".invalid-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff");File.Move(SettingsPath,bak);P=new Preferences();settingsError=ex.Message;}
    }
    internal void Start(bool tray){
        L.Apply(P.Language);Ui.InitDpi();Theme.Set(ResolveTheme(P.Theme));lastThemeCheck=Environment.TickCount;
        if(settingsError.Length>0)Notice=L.S("原设置不可读，已单独保留，当前使用默认值。","The previous settings were unreadable; they were kept aside and defaults are in use.")+" "+settingsError;
        art=Program.Logo();Panel=new MainPanel(this);
        if(!Test){
          menu=new ContextMenuStrip();
          menu.Items.Add(L.S("打开控制中心","Open control center"),null,delegate{Open();});menu.Items.Add(L.S("切换显示 / 自动隐藏","Toggle show / auto-hide"),null,delegate{Toggle();});menu.Items.Add(L.S("退出 TaskbarFlow","Quit TaskbarFlow"),null,delegate{Finish();});
          icon=new NotifyIcon{Icon=art,Text="TaskbarFlow",ContextMenuStrip=menu,Visible=P.Tray};ApplyMenuTheme();
          click=new System.Windows.Forms.Timer{Interval=SystemInformation.DoubleClickTime+40};click.Tick+=delegate{click.Stop();Open();};
          icon.MouseClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left&&!suppressClick){click.Stop();click.Start();}else if(e.Button==MouseButtons.Left)suppressClick=false;};
          icon.MouseDoubleClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left){click.Stop();suppressClick=true;Toggle();}};
        }
        Configure(false);
        tick=new System.Windows.Forms.Timer{Interval=150};tick.Tick+=delegate{Pump();};tick.Start();
        StartPolling();
        if(!tray)Open();
    }
    void ApplyMenuTheme(){
        if(menu!=null){menu.Renderer=new ToolStripProfessionalRenderer(new ThemeMenuColors());menu.BackColor=Theme.CardBg;menu.ForeColor=Theme.Text;menu.ShowImageMargin=false;foreach(ToolStripItem it in menu.Items){it.BackColor=Theme.CardBg;it.ForeColor=Theme.Text;}menu.Invalidate();}
        if(icon!=null)icon.Text=L.S("TaskbarFlow · 任务栏控制中心","TaskbarFlow · Taskbar Control Center");
    }
    void RefreshMenuTexts(){
        if(menu!=null&&menu.Items.Count==3){menu.Items[0].Text=L.S("打开控制中心","Open control center");menu.Items[1].Text=L.S("切换显示 / 自动隐藏","Toggle show / auto-hide");menu.Items[2].Text=L.S("退出 TaskbarFlow","Quit TaskbarFlow");}
        ApplyMenuTheme();
    }
    // Build the remaining tab pages one by one after the window is shown, so the first click on each tab is instant.
    void StartPrewarm(int interval=140){
        if(Test)return;
        if(Panel==null||Panel.IsDisposed||!Panel.Visible)return;
        if(prewarm==null){prewarm=new System.Windows.Forms.Timer();prewarm.Tick+=delegate{if(Panel==null||Panel.IsDisposed||!Panel.PrewarmNext())prewarm.Stop();};}
        prewarm.Interval=interval;prewarm.Start();
    }
    void StartPolling(){if(Test)return;pollStop=false;poller=new Thread(PollLoop){IsBackground=true,Name="TaskbarFlow visibility poll"};poller.Start();}
    void PollLoop(){
        while(!pollStop){
            try{lock(sync){if(!stopping&&!repairing){B.Tick(previewEffective??P);}}}
            catch(Exception e){lock(sync){if(String.IsNullOrEmpty(pendingError))pendingError=e.Message;}}
            Thread.Sleep(150);
        }
    }
    bool suppressClick;
    void Pump(){if(stopping)return;try{TickOnce();}catch(Exception e){EventError(e);}}
    internal void TickOnce(){
        if(activate!=null&&activate.WaitOne(0))Open();
        if(PreviewIndex>=0&&time.ElapsedMilliseconds>=previewUntil)EndPreview();
        if(P.Theme=="system"&&unchecked(Environment.TickCount-lastThemeCheck)>=2000){lastThemeCheck=Environment.TickCount;bool dark=Theme.SystemPrefersDark();if(dark!=Theme.Dark)ApplySettingsFromPreferences();}
        string err=null;lock(sync){if(!String.IsNullOrEmpty(pendingError)){err=pendingError;pendingError="";}}
        if(err!=null)EventError(new InvalidOperationException(err));
        if(Test){try{B.Tick(previewEffective??P);}catch(Exception e){EventError(e);}}
        if(time.ElapsedMilliseconds-lastLabel>=850){lastLabel=time.ElapsedMilliseconds;Panel.RefreshStatus();}
    }
    void EventError(Exception e){if(lastErr!=e.Message){lastErr=e.Message;Notice=e.Message;Panel.RefreshStatus();}}
    internal void Configure(bool restart){
        if(repairing){Notice=L.S("正在修复任务栏外观，请稍候…","Fixing taskbar appearance — please wait…");Panel.RefreshStatus();return;}
        try{lock(sync){B.Configure(P,restart);}if(icon!=null)icon.Visible=P.Tray;lastErr="";}catch(Exception e){EventError(e);}
    }
    void SaveLocked(bool configure){Model.ValidateEngine(P.Engine);if(!SaveOff)Files.WriteChanged(SettingsPath,Json.Pretty(P.Export()));if(configure){if(PreviewIndex>=0)ClearPreviewFlagLocked();B.Configure(P,false);}}
    internal void Save(bool configure){
        if(repairing){Notice=L.S("正在修复任务栏外观，请稍候…","Fixing taskbar appearance — please wait…");Panel.RefreshStatus();return;}
        lock(sync){SaveLocked(configure);}Panel.RefreshStatus();
    }
    internal void Edit(Action a,bool configure=true){
        try{
            if(repairing){Notice=L.S("正在修复任务栏外观，请稍候…","Fixing taskbar appearance — please wait…");Panel.RefreshStatus();return;}
            lock(sync){a();SaveLocked(configure);}
            Panel.RefreshStatus();
        }catch(Exception e){Report(e);}
    }
    internal void Open(){
        if(Panel==null||Panel.IsDisposed)return;
        if(visualDirty){visualDirty=false;if(visualDirtyLanguage)Panel.ApplyLanguage();else Panel.ApplyTheme();visualDirtyLanguage=false;}
        Panel.Show();if(Panel.WindowState==FormWindowState.Minimized)Panel.WindowState=FormWindowState.Normal;Panel.BringToFront();Panel.Activate();if(!Test)W.SetForegroundWindow(Panel.Handle);Panel.RefreshStatus();StartPrewarm();
    }
    internal void Toggle(){Edit(delegate{P.Mode=B.AutoHide?"shown":"hidden";});Panel.RefreshStatus();}
    internal static bool ResolveTheme(string mode){return mode=="dark"||(mode=="system"&&Theme.SystemPrefersDark());}
    internal void ApplySettingsFromPreferences(){
        bool beforeEnglish=L.English;L.Apply(P.Language);bool langChanged=beforeEnglish!=L.English;
        Theme.Set(ResolveTheme(P.Theme));RefreshMenuTexts();
        if(Panel==null||Panel.IsDisposed)return;
        if(Panel.Visible){if(langChanged){Panel.ApplyLanguage();StartPrewarm(240);}else Panel.ApplyTheme();}
        else{visualDirty=true;visualDirtyLanguage=visualDirtyLanguage||langChanged;}
    }
    internal void SetTheme(string mode){P.Theme=mode;Save(false);ApplySettingsFromPreferences();}
    internal void ToggleTheme(){SetTheme(Theme.Dark?"light":"dark");}
    internal void SetLanguage(string mode){P.Language=mode;Save(false);ApplySettingsFromPreferences();}
    internal void AskRepair(){
        if(repairing)return;
        if(!B.NeedsExplorerRestart&&!B.RepairSuggested){Configure(true);Panel.RefreshStatus();return;}
        if(!Test&&MessageDialog.Ask(Panel,L.S("检测到旧版任务栏外观组件仍驻留在 Windows 资源管理器中（或外观组件启动异常），新版组件无法接管，任务栏因此保持不透明。\n\n修复需要重启 Windows 资源管理器：任务栏会短暂消失后自动恢复，已打开的文件资源管理器窗口会关闭，其他程序不受影响。\n\n现在重启资源管理器并重新连接外观组件吗？","An older taskbar appearance engine is still loaded in Windows Explorer (or the engine failed to start), so the new engine cannot take over and the taskbar stays opaque.\n\nRepairing restarts Windows Explorer: the taskbar briefly disappears and comes back, open File Explorer windows close, and other apps are unaffected.\n\nRestart Explorer and reconnect the appearance engine now?"),L.S("修复任务栏透明","Fix taskbar transparency"))!=DialogResult.OK)return;
        BeginRepair();
    }
    void BeginRepair(){
        if(repairing)return;
        repairing=true;Notice=L.S("正在重启 Windows 资源管理器，请稍候…","Restarting Windows Explorer — please wait…");
        if(Panel!=null&&!Panel.IsDisposed){Panel.UseWaitCursor=true;Panel.Enabled=false;Panel.RefreshStatus();}
        var t=new Thread((ThreadStart)delegate{
            bool ok=false;string err=null;
            try{lock(sync){ok=B.RestartExplorerAndRetry(P);}}catch(Exception e){err=e.Message;}
            try{if(Panel!=null&&!Panel.IsDisposed)Panel.BeginInvoke(new Action(delegate{FinishRepair(ok,err);}));}catch{}
        }){IsBackground=true,Name="TaskbarFlow repair"};t.Start();
    }
    void FinishRepair(bool ok,string err){
        repairing=false;
        if(Panel!=null&&!Panel.IsDisposed){Panel.Enabled=true;Panel.UseWaitCursor=false;}
        Notice=err??(ok?L.S("已重启资源管理器，正在重新连接外观组件。","Explorer restarted; reconnecting the appearance engine."):L.S("未能确认资源管理器已重新启动，请手动重启资源管理器或电脑后再试。","Could not confirm that Explorer restarted. Restart Explorer or the PC manually and try again."));
        lastErr="";Panel.RefreshStatus();
    }
    internal void Report(Exception e){Notice=e.Message;if(!Test)MessageDialog.Info(Panel,e.Message,"TaskbarFlow");Panel.RefreshStatus();}
    internal void Preview(int index){
        if(!P.Appearance){Report(new InvalidOperationException(L.S("请先启用外观，再预览场景。","Enable taskbar appearance before previewing a scene.")));return;}
        if(repairing){Notice=L.S("正在修复任务栏外观，请稍候…","Fixing taskbar appearance — please wait…");Panel.RefreshStatus();return;}
        var t=Preferences.From(Json.Compact(P.Export()));Map src=(Map)t.Engine[Model.Keys[index]];var look=Model.Look(Json.Get<string>(src,"accent","normal"),Json.Get<string>(src,"color","#00000000"),Json.Get<bool>(src,"show_peek",true),Json.Get<bool>(src,"show_line",true));look["blur_radius"]=src["blur_radius"];
        t.Engine[Model.Keys[0]]=look;for(int i=1;i<Model.Keys.Length;i++)((Map)t.Engine[Model.Keys[i]])["enabled"]=false;
        lock(sync){B.Configure(t,false);previewEffective=t;PreviewIndex=index;PreviewName=Model.Names[index];previewUntil=time.ElapsedMilliseconds+5000;}
        Panel.RefreshStatus();
    }
    void ClearPreviewFlagLocked(){previewEffective=null;PreviewIndex=-1;PreviewName="";}
    internal void EndPreview(){lock(sync){ClearPreviewFlagLocked();if(!repairing)B.Configure(P,false);}Panel.RefreshStatus();}
    internal void Finish(){
        if(stopping)return;stopping=true;Closing=true;pollStop=true;if(tick!=null)tick.Stop();if(click!=null)click.Stop();if(prewarm!=null)prewarm.Stop();
        if(poller!=null&&poller.IsAlive)poller.Join(600);
        try{lock(sync){B.Stop(P);}}catch(Exception e){Notice=e.Message;}
        if(icon!=null)icon.Visible=false;if(Panel!=null&&!Panel.IsDisposed)Panel.Close();ExitThread();
    }
    protected override void Dispose(bool disposing){if(disposing){if(!stopping)Finish();if(icon!=null)icon.Dispose();if(menu!=null)menu.Dispose();if(art!=null)art.Dispose();if(click!=null)click.Dispose();if(tick!=null)tick.Dispose();if(prewarm!=null)prewarm.Dispose();if(Panel!=null)Panel.Dispose();}base.Dispose(disposing);}
}
}
