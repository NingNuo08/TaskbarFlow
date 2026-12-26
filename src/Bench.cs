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
        public string Running{get{return "智能避让：显示 1 · 避让 0 · 悬停 0";}}
        public string Rendering{get{return "原生外观运行中";}}
        public string RuntimeDetail{get{return "Windows 11 外观组件已连接；仅显示 TaskbarFlow 的托盘。";}}
        public string SnapshotDetails(){return "Offscreen screenshot mode.";}
        public bool Startup{get;set;}public bool Animations{get;set;}public bool AutoHide{get{return true;}}
        public int BuildNumber{get{return 26300;}}public int Bars{get{return 1;}}
        public bool NeedsExplorerRestart{get{return false;}}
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
                try{using(var d=new RuleDialog("process_name","example.exe",null,false,false)){d.StartPosition=FormStartPosition.Manual;d.Location=new Point(-4000,-4000);d.Show();Application.DoEvents();System.Threading.Thread.Sleep(150);Application.DoEvents();var dlgRoot=d.Controls.Count>0?d.Controls[0]:d;using(var bmp=new Bitmap(dlgRoot.Width,dlgRoot.Height)){dlgRoot.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(Path.Combine(dir,"ruledialog-dark.png"),ImageFormat.Png);}d.Close();}}catch(Exception ex){try{File.WriteAllText(Path.Combine(dir,"dialog-error.txt"),ex.ToString());}catch{}}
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
}
}
