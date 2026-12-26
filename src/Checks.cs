using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
internal static class Checks {
    static List<string> log;static void Yes(bool b,string name){if(!b)throw new Exception("FAIL "+name);log.Add("PASS "+name);}
    static void Reject(Action a,string n){try {a();}catch{Yes(true,n);return;}throw new Exception("FAIL accepted "+n);}
    static T Find<T>(Control c,string key) where T:Control {if(c.Name==key&&c is T)return (T)c;foreach(Control k in c.Controls){T v=Find<T>(k,key);if(v!=null)return v;}return null;}
    static T Need<T>(Control c,string key) where T:Control{T v=Find<T>(c,key);if(v==null)throw new Exception("Missing UI control: "+key);return v;}
    static void Click(Control c,string id){Need<Button>(c,id).PerformClick();Application.DoEvents();}
    public static int Run(string[] args){
      string root=Path.Combine(Path.GetTempPath(),"TaskbarFlow-test-"+Guid.NewGuid().ToString("N"));string report=args.Length>1?Path.GetFullPath(args[1]):Path.Combine(Path.GetTempPath(),"TaskbarFlow-test-report.txt");
      log=new List<string>();int code=0;try{
        Directory.CreateDirectory(root);Core(root);if(args[0]=="--ui-self-test")Gui(root,report);log.Add("OK. No shell changes, no login entry and no renderer process launched during tests.");
      }catch(Exception e){log.Add(e.ToString());code=1;}finally{try{Directory.Delete(root,true);}catch{}}
      try{File.WriteAllLines(report,log.ToArray());}catch{code=1;}Console.WriteLine(String.Join("\n",log.ToArray()));return code;
    }
    static void Core(string dir){
      Yes(WindowsBridge.LoginCommandFor(@"C:\软件 文件夹\TaskbarFlow.exe")==((char)34)+@"C:\软件 文件夹\TaskbarFlow.exe"+((char)34)+" --tray","startup command quotes a CJK executable path containing spaces");
      Reject(delegate{WindowsBridge.LoginCommandFor("bad"+(char)34+"path");},"invalid startup path");
      Yes(AppearanceService.MeetsPackageVersion("Microsoft.UI.Xaml.2.8_8.2501.31001.0_x64__8wekyb3d8bbwe",new Version(8,2501,31001,0)),"real Windows framework full name parses with net48-compatible overload");
      Yes(!AppearanceService.MeetsPackageVersion("Microsoft.UI.Xaml.2.8_8.2501.31001.0_x86__8wekyb3d8bbwe",new Version(8,2501,31001,0)),"wrong runtime architecture rejected");
      Yes(!AppearanceService.MeetsPackageVersion("Microsoft.UI.Xaml.2.8_8.2401.00000.0_x64__8wekyb3d8bbwe",new Version(8,2501,31001,0)),"obsolete framework package rejected");
      Yes(W.TrustTaskbar(87,0,87,"",false,false),"Explorer PID identifies tray despite inaccessible process name");
      Yes(W.TrustTaskbar(0,91,91,"",false,false),"secondary tray matches verified primary PID");
      Yes(W.TrustTaskbar(0,0,91,"Explorer.EXE",false,false),"process-name fallback handles exe suffix");
      Yes(W.TrustTaskbar(0,0,91,"",true,true)&&!W.TrustTaskbar(0,0,91,"",true,false),"direct shell handle needs corroborating official appbar position");
      Yes(!W.TrustTaskbar(87,87,91,"other",true,true),"non-Explorer handle not accepted");
      Yes(W.TrustTaskbar(87,0,87,"unrecognized-shell-name",false,false),"confirmed shell PID avoids process-name fragility");
      Yes(!WindowsBridge.PrivateMessageTimedOut(100,2399)&&WindowsBridge.PrivateMessageTimedOut(100,2400),"unresponsive native shell triggers adaptive compatibility only after timeout");
      Yes(System.Runtime.InteropServices.Marshal.SizeOf(typeof(W.MI))==40&&System.Runtime.InteropServices.Marshal.SizeOf(typeof(W.Appbar))==48&&System.Runtime.InteropServices.Marshal.SizeOf(typeof(W.R))==16,"Win64 native MONITORINFO/APPBARDATA/RECT correct ABI size");
      var p=Preferences.From(Json.Compact(new Preferences().Export()));Yes(p.Mode=="smart"&&p.OnExit=="restore","reversible defaults");
      Yes(p.Theme=="system","system theme is the default");
      var themed=new Preferences();themed.Theme="dark";Yes(Preferences.From(Json.Compact(themed.Export())).Theme=="dark","theme preference round-trips");Reject(delegate{Preferences.From("{\"format\":1,\"theme\":\"neon\",\"appearance\":{}}");},"invalid theme rejected");
      Yes(p.Engine.ContainsKey("battery_saver_appearance")&&Model.Keys.Length==7,"seven appearance scenarios including battery saver");
      var r=new Rectangle(-1920,0,1920,1080);Yes(Model.Docked(new Rectangle(-1920,1078,1920,48),r)==new Rectangle(-1920,1032,1920,48),"collapsed bottom bar on negative-origin monitor");
      Yes(Model.Docked(new Rectangle(-1920,-46,1920,48),r)==new Rectangle(-1920,0,1920,48),"top bar normalization");
      Yes(Model.Docked(new Rectangle(-1966,0,48,1080),r)==new Rectangle(-1920,0,48,1080),"left bar normalization");
      Yes(Model.Docked(new Rectangle(-2,0,48,1080),r)==new Rectangle(-48,0,48,1080),"right bar normalization");
      Yes(!Model.Intersects(new Rectangle(0,0,1920,1032),new Rectangle(0,1032,1920,48)),"touching edges are not overlap");
      Yes(Model.Decide(true,false,false,true,true,true,true)==-1,"pointer over bar suppresses hide");Yes(Model.Decide(false,true,false,true,true,true,true)==1,"Start/search/preview surface beats overlapping window");
      Yes(Model.Decide(false,false,false,true,true,true,false)==0,"foreground intersects so hide");Yes(Model.Decide(false,false,false,true,true,false,true)==0,"retained large window prevents flicker");
      Yes(Model.Decide(false,false,true,true,true,true,true)==1,"desktop reveal");Yes(Model.Decide(false,false,false,false,true,true,false)==1,"another monitor does not hide this bar");
      Yes(Model.Decide(false,false,false,true,false,false,false)==-1,"no valid window: hold");
      Yes(Model.FullColor("#abc8")=="#AABBCC88"&&Model.ColorText(Model.DrawColor("#AABBCC88"),34)=="#AABBCC22","RGBA order and alpha");
      Reject(delegate{Model.FullColor("#12345");},"bad colour");Reject(delegate{Model.ValidateEngine(Json.Parse("{\"desktop_appearance\":{\"accent\":\"nope\"}}"));},"unknown material");
      Reject(delegate{Model.ValidateEngine(Json.Parse("{\"desktop_appearance\":{\"blur_radius\":751}}"));},"excessive blur");
      Reject(delegate{Model.ValidateEngine(Json.Parse("{\"ignored_windows\":{\"window_class\":\"flat\"}}"));},"malformed ignore rule");
      Reject(delegate{Preferences.From("{\"format\":2}");},"unsupported settings version");
      Map m=Model.ValidateEngine(Json.Parse("{\"visible_window_appearance\":{\"rules\":{\"process_name\":{\"abc.exe\":{\"accent\":\"opaque\",\"inactive\":{\"accent\":\"clear\"}}}}},\"ignored_windows\":{\"window_title\":[\"测试\"]},\"hide_tray\":false,\"disable_saving\":false}"));
      Yes((bool)m["hide_tray"]&&(bool)m["disable_saving"],"second tray and competing config writers are prevented");Yes((bool)Model.ValidateEngine(Json.Parse("{\"disable_explorer_crash_detection\":true}"))["disable_explorer_crash_detection"],"official advanced renderer option survives validated import");string j=Json.Pretty(m);Yes(Json.Compact(Json.Parse(j))==Json.Compact(m),"advanced active/inactive rules and CJK survive serialization");
      var legacy=Preferences.Import("{/* migrated */\"desktop_appearance\":{\"accent\":\"clear\",}, \"ignored_windows\":{\"window_title\":[\"https://example.invalid/a/*path*/\",],},}//done",p);
      Yes(legacy.Mode==p.Mode&&Json.Compact(legacy.Engine).Contains("/*path*/"),"native JSONC configuration migration preserves quoted URLs and existing visibility");
      Reject(delegate{Preferences.Import("{\"unrelated\":true}",p);},"unrelated import");
      var file=Path.Combine(dir,"文件夹","settings.json");Files.Write(file,"first");Files.Write(file,j);Yes(Files.Read(file)==j&&!Directory.GetFiles(Path.GetDirectoryName(file),"*.tmp").Any(),"atomic replacement");
      string engine=Path.Combine(dir,"renderer");AppearanceService.Materialize(engine);Yes(Assets.Names.Length==8&&File.Exists(Path.Combine(engine,"TranslucentTB.exe")),"all official renderer resources materialized");
      string dll=Path.Combine(engine,"ExplorerTAP.dll");File.WriteAllText(dll,"test damage");AppearanceService.Materialize(engine);
      Yes(AppearanceService.SameHash(dll,Assets.Digests[Array.IndexOf(Assets.Names,"ExplorerTAP.dll")]),"corrupt private renderer cache repaired");
      string tap=Path.Combine(dir,"stale-tap.dll");File.WriteAllText(tap,"old engine");
      string expected;Yes(AppearanceService.StaleModule("ExplorerTAP.dll",tap,out expected)&&expected==AppearanceService.Digest("ExplorerTAP.dll"),"stale ExplorerTAP module detected by digest");
      Yes(!AppearanceService.StaleModule("ExplorerTAP.dll",dll,out expected),"matching ExplorerTAP module is accepted");
      Yes(AppearanceService.StaleModule("ExplorerTAP.dll",Path.Combine(dir,"missing-tap.dll"),out expected),"missing ExplorerTAP module file is treated as stale");
      Yes(!AppearanceService.StaleModule("kernel32.dll",tap,out expected),"unrelated module is ignored");
    }
    static void Gui(string root,string report){
      Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);var bridge=new FakeBridge();using(var h=new Host(Path.Combine(root,"ui"),bridge,null,true)){
        h.Start(false);Application.DoEvents();Yes(h.Panel.Visible&&h.Panel.Text.Contains("TaskbarFlow"),"single visible control center at launch");
        Click(h.Panel,"quickVisibility");var mode=Need<SelectBox>(h.Panel,"visibilityMode");mode.SelectedIndex=2;
        Yes(h.P.Mode=="shown"&&Preferences.From(Files.Read(h.SettingsPath)).Mode=="shown","overview to visibility control to persisted state");
        Need<CheckBox>(h.Panel,"shellFallback").Checked=true;Yes(Preferences.From(Files.Read(h.SettingsPath)).Compat,"system fallback switch persists");Need<CheckBox>(h.Panel,"animation").Checked=true;Yes(bridge.Animations,"animation UI uses the system boundary");
        Click(h.Panel,"nav2");var scene=Need<SelectBox>(h.Panel,"sceneSelector");
        var firstEnable=Need<CheckBox>(h.Panel,"enableAppearance");Click(h.Panel,"nav0");Click(h.Panel,"nav2");
        Yes(Object.ReferenceEquals(firstEnable,Need<CheckBox>(h.Panel,"enableAppearance")),"page switch reuses cached controls");
        scene.SelectedIndex=2;Application.DoEvents();
        Need<CheckBox>(h.Panel,"sceneEnabled").Checked=true;Need<SelectBox>(h.Panel,"material").SelectedIndex=4;Need<IosSlider>(h.Panel,"alphaSlider").Value=137;
        var selected=(Map)h.P.Engine[Model.Keys[2]];Yes(Model.DrawColor((string)selected["color"]).A==137,"scene alpha trackbar changes data");
        Click(h.Panel,"previewScene");Yes(h.PreviewIndex==2&&!(bool)((Map)Json.Parse(bridge.LastJson)[Model.Keys[2]])["enabled"]&&(bool)((Map)Preferences.From(Files.Read(h.SettingsPath)).Engine[Model.Keys[2]])["enabled"],"forced preview does not overwrite persisted scenes");
        Click(h.Panel,"endPreview");Yes(h.PreviewIndex==-1&&Json.Get<bool>((Map)Json.Parse(bridge.LastJson)[Model.Keys[2]],"enabled",false),"preview returns to saved rule set");
        if(argsScreenshot(report)){using(var bmp=new Bitmap(h.Panel.ClientSize.Width,h.Panel.ClientSize.Height)){h.Panel.DrawToBitmap(bmp,new Rectangle(Point.Empty,h.Panel.ClientSize));bmp.Save(Path.ChangeExtension(report,".png"));}}
        Click(h.Panel,"nav3");var fields=Need<SelectBox>(h.Panel,"ruleGroup");fields.SelectedIndex=2;Application.DoEvents();
        var timer=new System.Windows.Forms.Timer{Interval=60};timer.Tick+=delegate{Form dlg=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Name=="ruleDialog");if(dlg==null)return;timer.Stop();Need<TextBox>(dlg,"matchText").Text="example.exe";Click(dlg,"saveRule");};timer.Start();Click(h.Panel,"addRule");timer.Dispose();
        Yes(Need<ListView>(h.Panel,"ruleList").Items.Count==1&&Json.Compact(h.P.Engine).Contains("example.exe"),"add ignore rule through modal and main rules list");
        var li=Need<ListView>(h.Panel,"ruleList");li.Items[0].Selected=true;li.Select();Application.DoEvents();Click(h.Panel,"deleteRule");Yes(li.Items.Count==0,"remove rule through main list");
        Click(h.Panel,"nav4");Need<SelectBox>(h.Panel,"themeMode").SelectedIndex=2;Application.DoEvents();Yes(h.P.Theme=="dark"&&Theme.Dark&&Preferences.From(Files.Read(h.SettingsPath)).Theme=="dark","dark theme applies and persists");
        Need<SelectBox>(h.Panel,"themeMode").SelectedIndex=1;Application.DoEvents();Yes(h.P.Theme=="light"&&!Theme.Dark,"light theme applies");
        Click(h.Panel,"quickTheme");Yes(h.P.Theme=="dark"&&Theme.Dark,"sidebar quick toggle switches back to dark");
        Need<CheckBox>(h.Panel,"startup").Checked=true;Yes(bridge.Startup,"optional startup switch reaches boundary");Need<CheckBox>(h.Panel,"startup").Checked=false;Yes(!bridge.Startup,"startup can be disabled");
        var bad=new JsonDialog("{}");try{bad.Show(h.Panel);Need<TextBox>(bad,"jsonInput").Text="{\"desktop_appearance\":{\"accent\":\"oops\"}}";Click(bad,"jsonApply");Yes(bad.DialogResult!=DialogResult.OK&&bad.Value==null,"invalid advanced change is not applied");}finally{bad.Dispose();}
        var ss=Need<CheckBox>(h.Panel,"sessionOnly");string before=Files.Read(h.SettingsPath);ss.Checked=true;h.Edit(delegate{h.P.Less=!h.P.Less;});Yes(Files.Read(h.SettingsPath)==before,"temporary session changes do not overwrite saved preferences");ss.Checked=false;Yes(Files.Read(h.SettingsPath)!=before,"leaving temporary session commits user settings");
        Click(h.Panel,"nav0");bridge.NeedsExplorerRestart=true;h.Panel.RefreshStatus();var repair=Need<Button>(h.Panel,"repairAppearance");Yes(repair.Visible,"repair button appears when an old appearance engine is loaded");
        Click(h.Panel,"repairAppearance");Yes(bridge.RepairCount==1&&!bridge.NeedsExplorerRestart&&!repair.Visible,"one-click repair restarts Explorer boundary and clears the warning");
        h.Panel.Close();Application.DoEvents();Yes(!h.Panel.Visible&&!h.Closing,"close button hides without stopping");h.Open();Yes(h.Panel.Visible,"existing panel can be reactivated");h.Finish();
      }
      using(var quiet=new Host(Path.Combine(root,"quiet"),new FakeBridge(),null,true)){
        quiet.P.Tray=false;quiet.Start(true);Application.DoEvents();Yes(!quiet.Panel.Visible,"login launch stays quiet with the tray icon disabled");quiet.Open();Yes(quiet.Panel.Visible,"reopening the application remains available without a tray icon");quiet.Finish();
      }
    }
    static bool argsScreenshot(string p){return File.Exists(p+".capture");}
}
}
