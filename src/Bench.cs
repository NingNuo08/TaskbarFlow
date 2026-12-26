using System;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace TaskbarFlow {
// Developer-only micro benchmark: TaskbarFlow.exe --bench <report.txt>
internal static class Bench {
    sealed class ShotBridge : ISystemBridge {
        public string Running{get{return L.S("智能避让：显示 1 · 避让 0 · 悬停 0","Smart auto-hide: show 1 · hide 0 · hold 0");}}
        public string Rendering{get{return L.S("原生外观运行中","Native appearance running");}}
        public string RuntimeDetail{get{return L.S("Windows 11 外观组件已连接；仅显示 TaskbarFlow 的托盘。","Windows 11 appearance engine is connected; only TaskbarFlow's tray icon is shown.");}}
        public string SnapshotDetails(){return "Offscreen screenshot mode.";}
        public bool Startup{get;set;}public bool Animations{get;set;}public bool AutoHide{get{return true;}}
        public int BuildNumber{get{return 26300;}}public int Bars{get{return 1;}}
        public bool NeedsExplorerRestart{get{return false;}}public bool RepairSuggested{get{return false;}}
        public void Tick(Preferences p){}public void Configure(Preferences p,bool restart){}public void Stop(Preferences p){}public void OpenDependencies(){}public void RefreshLook(){}
        public bool RestartExplorerAndRetry(Preferences p){return true;}
    }
    // Developer-only offscreen renderer for documentation screenshots: TaskbarFlow.exe --shots <dir>
    public static int Shots(string[] args){
        string dir=args.Length>1?Path.GetFullPath(args[1]):Path.Combine(Path.GetTempPath(),"TaskbarFlow-shots");
        string root=Path.Combine(Path.GetTempPath(),"TaskbarFlow-shots-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);Directory.CreateDirectory(root);
        try{
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            using(var host=new Host(root,new ShotBridge(),null,true)){
                host.P.Theme="light";host.P.Tray=false;
                host.Start(false);Application.DoEvents();
                try{host.Panel.Location=new Point(-4000,-4000);}catch{}
                Application.DoEvents();
                Save(host,dir,"overview","light");host.Panel.Navigate(2);Save(host,dir,"appearance","light");host.Panel.Navigate(3);Save(host,dir,"rules","light");host.Panel.Navigate(4);Save(host,dir,"settings","light");
                host.SetTheme("dark");host.Panel.Navigate(0);Save(host,dir,"overview","dark");host.Panel.Navigate(2);Save(host,dir,"appearance","dark");host.Panel.Navigate(3);Save(host,dir,"rules","dark");host.Panel.Navigate(4);Save(host,dir,"settings","dark");
                try{using(var d=new RuleDialog("process_name","example.exe",null,false,false)){SaveForm(dir,"ruledialog-dark",d);}}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"dialog-error.txt"),ex.ToString());}catch{}}
                try{host.SetLanguage("en");host.Panel.Navigate(0);Save(host,dir,"overview-en","dark");host.Panel.Navigate(2);Save(host,dir,"appearance-en","dark");host.Panel.Navigate(4);Save(host,dir,"settings-en","dark");host.Panel.Navigate(3);Save(host,dir,"rules-en","dark");}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"english-error.txt"),ex.ToString());}catch{}}
                try{using(var d=new RuleDialog("process_name","example.exe",null,false,false)){SaveForm(dir,"ruledialog-en-dark",d);}}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"dialog-error.txt"),ex.ToString());}catch{}}
                try{using(var d=new ColorPickerDialog(Color.FromArgb(10,132,255))){SaveForm(dir,"colorpicker-dark",d);}}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"colorpicker-error.txt"),ex.ToString());}catch{}}
                try{using(var d=new MessageDialog("TaskbarFlow",L.S("示例消息：是否继续？","Sample message: continue?"),true)){SaveForm(dir,"messagedialog-en-dark",d);}}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"messagedialog-error.txt"),ex.ToString());}catch{}}
                host.Finish();
            }
        }catch(Exception e){try{File.WriteAllText(Path.Combine(dir,"shots-error.txt"),e.ToString());}catch{}return 1;}
        finally{try{Directory.Delete(root,true);}catch{}}
        return 0;
    }
    static void Save(Host host,string dir,string name,string theme){
        Application.DoEvents();System.Threading.Thread.Sleep(120);Application.DoEvents();
        var p=host.Panel;Control root=p.Controls.Count>0?p.Controls[0]:p;using(var bmp=new Bitmap(p.ClientSize.Width,p.ClientSize.Height)){root.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(Path.Combine(dir,name+"-"+theme+".png"),ImageFormat.Png);}
    }
    static void SaveForm(string dir,string name,Form d){
        d.StartPosition=FormStartPosition.Manual;d.Location=new Point(-4000,-4000);d.Show();Application.DoEvents();System.Threading.Thread.Sleep(140);Application.DoEvents();
        var root=d.Controls.Count>0?d.Controls[0]:d;using(var bmp=new Bitmap(root.Width,root.Height)){root.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(Path.Combine(dir,name+".png"),ImageFormat.Png);}
        var sb=new System.Text.StringBuilder();sb.AppendLine("form "+d.ClientSize+" root "+root.Bounds);foreach(Control c in root.Controls){sb.AppendLine(c.GetType().Name+" "+c.Name+" vis="+c.Visible+" bounds="+c.Bounds+" text="+(c.Text??"").Replace("\n"," "));foreach(Control cc in c.Controls)sb.AppendLine("   "+cc.GetType().Name+" "+cc.Name+" bounds="+cc.Bounds+" text="+(cc.Text??""));}
        try{File.WriteAllText(Path.Combine(dir,name+".layout.txt"),sb.ToString());}catch{}
        d.Close();
    }
    public static int Run(string[] args){
        string report=args.Length>1?Path.GetFullPath(args[1]):Path.Combine(Path.GetTempPath(),"TaskbarFlow-bench.txt");
        var lines=new System.Collections.Generic.List<string>();
        string root=Path.Combine(Path.GetTempPath(),"TaskbarFlow-bench-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try{
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            // 1) System bridge polling cost with the real visibility logic enabled.
            var bridge=new WindowsBridge(Path.Combine(root,"bridge"));
            var p=new Preferences();p.Appearance=false;p.Mode="smart";
            bridge.Configure(p,true);
            for(int i=0;i<20;i++)bridge.Tick(p);
            var sw=Stopwatch.StartNew();
            for(int i=0;i<300;i++)bridge.Tick(p);
            lines.Add(String.Format("WindowsBridge.Tick smart (appearance off): {0:F3} ms/call avg over 300",sw.Elapsed.TotalMilliseconds/300));
            sw.Restart();
            for(int i=0;i<30;i++){string detail;Bar.Scan(out detail);}
            lines.Add(String.Format("Bar.Scan: {0:F3} ms/call avg over 30",sw.Elapsed.TotalMilliseconds/30));
            bridge.Stop(p);
            // 2) Control center page switching and status refresh.
            string[] names={"Overview","Visibility","Appearance","Rules","Settings"};
            using(var host=new Host(Path.Combine(root,"ui"),new FakeBridge(),null,true)){
                host.Start(false);Application.DoEvents();
                // First visit to each page (page 0 is built during Start).
                var first=new System.Collections.Generic.List<string>();
                for(int pg=1;pg<5;pg++){sw.Restart();host.Panel.Navigate(pg);Application.DoEvents();first.Add(String.Format("page{0} {1}: {2:F2} ms",pg,names[pg],sw.Elapsed.TotalMilliseconds));}
                lines.Add("First build (Navigate+DoEvents): "+String.Join(" | ",first.ToArray()));
                // Alternate pages so every call is a real switch between cached pages.
                double[] sum=new double[5];int[] cnt=new int[5];
                for(int round=0;round<10;round++)for(int pg=0;pg<5;pg++){sw.Restart();host.Panel.Navigate(pg);sum[pg]+=sw.Elapsed.TotalMilliseconds;cnt[pg]++;}
                for(int pg=0;pg<5;pg++)lines.Add(String.Format("Switch to {0} (cached): {1:F3} ms/call avg over {2}",names[pg],sum[pg]/cnt[pg],cnt[pg]));
                lines.Add("Last switch breakdown: "+MainPanel.LastTiming);
                // Scroll cost on the tallest page.
                host.Panel.Navigate(4);Application.DoEvents();
                var scrollBy=typeof(MainPanel).GetMethod("ScrollBy",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                sw.Restart();
                for(int i=0;i<200;i++){scrollBy.Invoke(host.Panel,new object[]{i%40<20?36:-36});}
                sw.Stop();
                lines.Add(String.Format("Scroll step on Settings (layout move, no paint): {0:F3} ms/call avg over 200",sw.Elapsed.TotalMilliseconds/200));
                sw.Restart();
                for(int i=0;i<20;i++){scrollBy.Invoke(host.Panel,new object[]{i%2==0?36:-36});host.Panel.Refresh();Application.DoEvents();}
                sw.Stop();
                lines.Add(String.Format("Scroll step + paint + DoEvents: {0:F3} ms/call avg over 20",sw.Elapsed.TotalMilliseconds/20));
                scrollBy.Invoke(host.Panel,new object[]{-100000});
                // Theme switch cost (rebuilds the current page; other pages are rebuilt lazily or by prewarm).
                sw.Restart();
                for(int i=0;i<10;i++){host.SetTheme(i%2==0?"dark":"light");Application.DoEvents();}
                sw.Stop();
                lines.Add(String.Format("Theme switch (SetTheme + paint): {0:F2} ms/call avg over 10",sw.Elapsed.TotalMilliseconds/10));
                host.SetTheme("light");Application.DoEvents();
                sw.Restart();
                for(int i=0;i<20;i++){host.Panel.Navigate(i%2);host.Panel.Refresh();Application.DoEvents();}
                sw.Stop();
                lines.Add(String.Format("Alternate Overview/Visibility + paint + DoEvents: {0:F3} ms/call avg over 20",sw.Elapsed.TotalMilliseconds/20));
                sw.Restart();
                for(int i=0;i<500;i++)host.Panel.RefreshStatus();
                sw.Stop();
                lines.Add(String.Format("RefreshStatus: {0:F4} ms/call avg over 500",sw.Elapsed.TotalMilliseconds/500));
                sw.Restart();
                for(int i=0;i<50;i++){host.TickOnce();}
                sw.Stop();
                lines.Add(String.Format("Host.TickOnce (fake bridge): {0:F3} ms/call avg over 50",sw.Elapsed.TotalMilliseconds/50));
                var actF=typeof(MainPanel).GetField("activePage",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var scrF=typeof(MainPanel).GetField("vscroll",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                var vpF=typeof(MainPanel).GetField("viewport",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                for(int pg=0;pg<5;pg++){host.Panel.Navigate(pg);Application.DoEvents();var a=(Control)actF.GetValue(host.Panel);var s=(IosScrollBar)scrF.GetValue(host.Panel);lines.Add(String.Format("layout page{0}: activeY={1} activeH={2} vscrollVal={3} max={4} visible={5} vp={6}",pg,a.Location.Y,a.Height,s.Value,s.Maximum,s.Visible,((Control)vpF.GetValue(host.Panel)).ClientSize));}
                host.Finish();
            }
        }catch(Exception e){lines.Add("BENCH ERROR: "+e);}
        finally{try{Directory.Delete(root,true);}catch{}}
        lines.Add("CPU: "+Environment.ProcessorCount+" logical cores; CLR "+Environment.Version);
        try{File.WriteAllLines(report,lines.ToArray());}catch{}
        return 0;
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetGuiResources(IntPtr hProcess,uint flags);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]static extern IntPtr GetCurrentProcess();
    // Developer-only leak soak: repeatedly switches theme and visits every page, then reports GDI/USER handles and working set.
    public static int Soak(string[] args){
        string report=args.Length>1?Path.GetFullPath(args[1]):Path.Combine(Path.GetTempPath(),"TaskbarFlow-soak.txt");
        string root=Path.Combine(Path.GetTempPath(),"TaskbarFlow-soak-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        var lines=new System.Collections.Generic.List<string>();int rounds=40;
        try{
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            using(var host=new Host(root,new FakeBridge(),null,true)){
                host.Start(false);Application.DoEvents();for(int pg=0;pg<5;pg++){host.Panel.Navigate(pg);Application.DoEvents();}
                GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();Application.DoEvents();
                var proc=Process.GetCurrentProcess();uint gdi0=GetGuiResources(GetCurrentProcess(),0),user0=GetGuiResources(GetCurrentProcess(),1);long ws0=proc.WorkingSet64;
                for(int i=0;i<rounds;i++){
                    host.SetTheme(i%2==0?"dark":"light");Application.DoEvents();
                    for(int pg=0;pg<5;pg++){host.Panel.Navigate(pg);Application.DoEvents();}
                    host.Panel.RefreshStatus();
                }
                Application.DoEvents();GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();Application.DoEvents();proc.Refresh();
                uint gdi1=GetGuiResources(GetCurrentProcess(),0),user1=GetGuiResources(GetCurrentProcess(),1);long ws1=proc.WorkingSet64;
                lines.Add(String.Format("Soak rounds: {0} theme switches, {1} page navigations",rounds,rounds*5));
                lines.Add(String.Format("GDI handles: {0} -> {1} (delta {2})",gdi0,gdi1,(long)gdi1-(long)gdi0));
                lines.Add(String.Format("USER handles: {0} -> {1} (delta {2})",user0,user1,(long)user1-(long)user0));
                lines.Add(String.Format("Working set MB: {0:F1} -> {1:F1}",ws0/1048576.0,ws1/1048576.0));
                host.Finish();
            }
        }catch(Exception e){lines.Add("SOAK ERROR: "+e);}
        finally{try{Directory.Delete(root,true);}catch{}}
        try{File.WriteAllLines(report,lines.ToArray());}catch{}
        return 0;
    }
}
}
