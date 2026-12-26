using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Map = System.Collections.Generic.Dictionary<string,object>;

namespace TaskbarFlow {
internal static class Json {
    static JavaScriptSerializer Serializer() { return new JavaScriptSerializer { MaxJsonLength=1024*1024, RecursionLimit=40 }; }
    public static string Compact(object obj) { return Serializer().Serialize(obj); }
    public static Map Parse(string value) {
        object obj=Serializer().DeserializeObject(value); Map m=obj as Map;
        if(m==null) throw new FormatException(L.S("JSON 顶层应是一个对象。","The top-level JSON value must be an object.")); return m;
    }
    // JSONC for appearance files produced by TranslucentTB. Do not touch quoted comment markers.
    public static string WithoutComments(string s){
        var b=new StringBuilder(s.Length);bool quoted=false,escaped=false,block=false,line=false;
        for(int i=0;i<s.Length;i++){char c=s[i],n=i+1<s.Length?s[i+1]:'\0';
            if(line){if(c=='\n'||c=='\r'){b.Append(c);line=false;}continue;}
            if(block){if(c=='*'&&n=='/'){block=false;i++;}else if(c=='\n')b.Append(c);continue;}
            if(quoted){b.Append(c);if(escaped)escaped=false;else if(c=='\\')escaped=true;else if(c=='"')quoted=false;continue;}
            if(c=='"'){quoted=true;b.Append(c);continue;}if(c=='/'&&n=='/'){line=true;b.Append(' ');i++;continue;}if(c=='/'&&n=='*'){block=true;b.Append(' ');i++;continue;}
            if(c=='}'||c==']'){int j=b.Length-1;while(j>=0&&Char.IsWhiteSpace(b[j]))j--;if(j>=0&&b[j]==',')b.Remove(j,1);}
            b.Append(c);
        }
        if(block)throw new FormatException(L.S("JSON 注释没有结束。","A JSON comment was not closed."));return b.ToString();
    }
    public static Map Clone(Map m){ return Parse(Compact(m)); }
    public static Map MapOf(params object[] pairs){var m=new Map(); for(int i=0;i<pairs.Length;i+=2)m[(string)pairs[i]]=pairs[i+1]; return m;}
    public static Map Child(Map m,string k){object v; if(m.TryGetValue(k,out v)&&v is Map)return (Map)v;var n=new Map();m[k]=n;return n;}
    public static T Get<T>(Map m,string k,T d){object o;return m.TryGetValue(k,out o)&&o is T?(T)o:d;}
    public static string Pretty(object obj){
        string s=Compact(obj);int d=0;bool q=false,esc=false;var b=new StringBuilder();Action nl=delegate{b.Append('\n');b.Append(' ',Math.Max(0,d)*2);};
        for(int i=0;i<s.Length;i++){char c=s[i];
          if(q){b.Append(c);if(esc)esc=false;else if(c=='\\')esc=true;else if(c=='"')q=false;continue;}
          if(c=='"'){q=true;b.Append(c);}else if(c=='{'||c=='['){b.Append(c); ++d;if(i+1<s.Length&&s[i+1]!='}'&&s[i+1]!=']')nl();}
          else if(c=='}'||c==']'){--d;if(i>0&&s[i-1]!='{'&&s[i-1]!='[')nl();b.Append(c);}
          else if(c==','){b.Append(',');nl();}else if(c==':')b.Append(": ");else b.Append(c);}
        return b.Append('\n').ToString();
    }
}
internal static class Model {
    public static readonly string[] Keys={"desktop_appearance","visible_window_appearance","maximized_window_appearance","start_opened_appearance","search_opened_appearance","task_view_opened_appearance","battery_saver_appearance"};
    public static string[] Names={"桌面","普通窗口","最大化窗口","开始菜单","搜索面板","任务视图","节电模式"};
    public static readonly string[] Acc={"normal","opaque","clear","blur","acrylic"};
    public static string[] Materials={"系统默认","不透明","透明","模糊","亚克力"};
    public static readonly string[] Filters={"process_name","window_class","window_title"};
    public static string[] FilterNames={"进程文件名","窗口类名","窗口标题"};
    public static readonly string[] Modes={"system","smart","shown","hidden"};
    public static string[] ModeNames={"跟随 Windows","智能避让","始终显示","系统自动隐藏"};
    public static readonly string[] ExitModes={"restore","show","keep"};
    public static string[] ExitNames={"恢复启动前设置","退出时显示任务栏","保留当前显隐方式"};
    static Model(){Localize();}
    public static void Localize(){
        Names=new[]{L.S("桌面","Desktop"),L.S("普通窗口","Normal window"),L.S("最大化窗口","Maximized window"),L.S("开始菜单","Start menu"),L.S("搜索面板","Search"),L.S("任务视图","Task view"),L.S("节电模式","Battery saver")};
        Materials=new[]{L.S("系统默认","System default"),L.S("不透明","Opaque"),L.S("透明","Clear"),L.S("模糊","Blur"),L.S("亚克力","Acrylic")};
        FilterNames=new[]{L.S("进程文件名","Process name"),L.S("窗口类名","Window class"),L.S("窗口标题","Window title")};
        ModeNames=new[]{L.S("跟随 Windows","Follow Windows"),L.S("智能避让","Smart auto-hide"),L.S("始终显示","Always show"),L.S("系统自动隐藏","System auto-hide")};
        ExitNames=new[]{L.S("恢复启动前设置","Restore previous setting"),L.S("退出时显示任务栏","Show taskbar on exit"),L.S("保留当前显隐方式","Keep current state")};
    }
    static readonly string[] Looks={"accent","color","show_peek","show_line","blur_radius"};
    public static string FullColor(string s){
        if(s==null||!Regex.IsMatch(s,@"^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$"))throw new FormatException(L.S("颜色应为 #RGB、#RGBA、#RRGGBB 或 #RRGGBBAA（Alpha 在最后）。","Colour must be #RGB, #RGBA, #RRGGBB or #RRGGBBAA (alpha last)."));
        s=s.Substring(1).ToUpperInvariant();
        if(s.Length<=4)s=String.Concat(s.Select(c=>new string(c,2)));return "#"+(s.Length==6?s+"FF":s);
    }
    public static Color DrawColor(string s){ s=FullColor(s);return Color.FromArgb(Convert.ToInt32(s.Substring(7,2),16),Convert.ToInt32(s.Substring(1,2),16),Convert.ToInt32(s.Substring(3,2),16),Convert.ToInt32(s.Substring(5,2),16)); }
    public static string ColorText(Color rgb,int alpha){return String.Format("#{0:X2}{1:X2}{2:X2}{3:X2}",rgb.R,rgb.G,rgb.B,Math.Max(0,Math.Min(255,alpha)));}
    public static Map Look(string accent,string color,bool peek,bool line){return Json.MapOf("accent",accent,"color",FullColor(color),"show_peek",peek,"show_line",line,"blur_radius",9);}
    public static Map Defaults(){
        Map m=new Map();
        for(int i=0;i<Keys.Length;i++){
            Map l=Look(i==2?"acrylic":i==6?"opaque":i==0||i==1?"clear":"normal","#00000000",i!=0&&i!=5,i>=2&&i<=5);
            if(i>0)l["enabled"]=i==5;
            m[Keys[i]]=l;
        }
        m["ignored_windows"]=new Map();m["verbosity"]="warn";m["hide_tray"]=true;m["disable_saving"]=true;
        return m;
    }
    static void Bad(string k){throw new FormatException(L.S("配置无效：","Invalid configuration: ")+k);}
    static void Known(Map m,IEnumerable<string> allowed,string where){foreach(string k in m.Keys)if(!allowed.Contains(k))Bad(where+"."+k);}
    static void CheckBool(Map m,string k){if(m.ContainsKey(k)&&!(m[k] is bool))Bad(k+L.S(" 应为 true/false"," must be true/false"));}
    static Map AsMap(object o,string k){Map m=o as Map;if(m==null)Bad(k+L.S(" 应为对象"," must be an object"));return m;}
    static void ValidateLook(Map m,string where,bool allowEnabled,bool allowRules,bool allowInactive){
        var names=new List<string>(Looks);if(allowEnabled)names.Add("enabled");if(allowRules)names.Add("rules");if(allowInactive)names.Add("inactive");Known(m,names,where);
        if(m.ContainsKey("accent")&&!Acc.Contains(m["accent"] as string))Bad(where+".accent");
        if(m.ContainsKey("color"))FullColor(m["color"] as string);CheckBool(m,"enabled");CheckBool(m,"show_line");CheckBool(m,"show_peek");
        if(m.ContainsKey("blur_radius")){object v=m["blur_radius"];double n;if(v is string||v is bool||v==null||!Double.TryParse(Convert.ToString(v,CultureInfo.InvariantCulture),NumberStyles.Float,CultureInfo.InvariantCulture,out n)||Double.IsNaN(n)||Double.IsInfinity(n)||n<0||n>750)Bad(where+".blur_radius (0–750)");}
        if(m.ContainsKey("inactive"))ValidateLook(AsMap(m["inactive"],"inactive"),where+".inactive",false,false,false);
        if(m.ContainsKey("rules")){
            Map rules=AsMap(m["rules"],"rules");Known(rules,Filters,"rules");
            foreach(var f in rules){Map entries=AsMap(f.Value,f.Key);foreach(var e in entries){if(String.IsNullOrWhiteSpace(e.Key))Bad(L.S("规则匹配值为空","rule pattern is empty"));ValidateLook(AsMap(e.Value,e.Key),e.Key,false,false,true);}}
        }
    }
    public static Map ValidateEngine(Map m){
        var all=new List<string>(Keys);all.AddRange(new[]{"$schema","ignored_windows","hide_tray","disable_saving","verbosity","language","use_xaml_context_menu","copy_dlls","disable_explorer_crash_detection"});Known(m,all,L.S("外观","appearance"));
        for(int i=0;i<Keys.Length;i++)if(m.ContainsKey(Keys[i]))ValidateLook(AsMap(m[Keys[i]],Keys[i]),Keys[i],i>0,i==1||i==2,false);
        if(m.ContainsKey("ignored_windows")){Map ignore=AsMap(m["ignored_windows"],"ignored_windows");Known(ignore,Filters,"ignored_windows");foreach(var f in ignore){IEnumerable list=f.Value as IEnumerable;if(list==null||f.Value is string||f.Value is Map)Bad(f.Key);foreach(object o in list)if(!(o is string)||String.IsNullOrWhiteSpace((string)o))Bad(f.Key);}}
        foreach(string k in new[]{"hide_tray","disable_saving","use_xaml_context_menu","copy_dlls","disable_explorer_crash_detection"})CheckBool(m,k);
        if(m.ContainsKey("verbosity")&&!new[]{"trace","debug","info","warn","err","critical","off"}.Contains(m["verbosity"] as string))Bad("verbosity");
        if(m.ContainsKey("language")&&!String.Equals(m["language"] as string,"",StringComparison.Ordinal)&&!Regex.IsMatch(m["language"] as string??"", "^[a-z]{2}(-[A-Z]{2})?$"))Bad("language");
        if(m.ContainsKey("$schema")&&!(m["$schema"] is string))Bad("$schema");
        Map defaults=Defaults(); foreach(string k in Keys){
            Map d=(Map)defaults[k],l=Json.Child(m,k);foreach(var dkv in d)if(!l.ContainsKey(dkv.Key))l[dkv.Key]=dkv.Value;
        }
        // The host owns the single tray and all writes. Changes to these two flags cannot create another UI.
        m["hide_tray"]=true;m["disable_saving"]=true;return m;
    }
    public static bool Intersects(Rectangle a,Rectangle b){return a.Width>0&&a.Height>0&&b.Width>0&&b.Height>0&&a.Left<b.Right&&a.Right>b.Left&&a.Top<b.Bottom&&a.Bottom>b.Top;}
    public static Rectangle Docked(Rectangle observed,Rectangle screen){
        int h=Math.Min(Math.Max(1,observed.Height),screen.Height),w=Math.Min(Math.Max(1,observed.Width),screen.Width);
        if(observed.Width>=observed.Height){bool top=Math.Abs(observed.Bottom-screen.Top)<Math.Abs(observed.Top-screen.Bottom);return new Rectangle(screen.Left,top?screen.Top:screen.Bottom-h,screen.Width,h);}
        bool left=Math.Abs(observed.Right-screen.Left)<Math.Abs(observed.Left-screen.Right);return new Rectangle(left?screen.Left:screen.Right-w,screen.Top,w,screen.Height);
    }
    // -1 hold unchanged, 0 hide, 1 reveal. Cursor and shell surfaces always take priority.
    public static int Decide(bool cursorOnBar,bool shellPopup,bool desktop,bool sameMonitor,bool valid,bool intersects,bool retained){
        if(cursorOnBar)return -1;if(shellPopup)return 1;
        if(!valid&&!desktop)return -1;
        if(desktop)return 1;
        if(!sameMonitor)return retained?0:1;
        return intersects||retained?0:1;
    }
}
internal sealed class Preferences {
    public string Mode="smart",OnExit="restore",Theme="system",Language="system";public bool Less=true,Tray=true,Appearance=true,Compat=false;
    public Map Engine=Model.Defaults();
    public Map Export(){return Json.MapOf("format",1,"visibility",Mode,"on_exit",OnExit,"reduce_popups",Less,"system_fallback",Compat,"show_tray",Tray,"appearance_enabled",Appearance,"theme",Theme,"language",Language,"appearance",Engine);}
    public static Preferences Import(string data,Preferences current){Map m=Json.Parse(Json.WithoutComments(data));if(m.ContainsKey("format"))return From(Json.Compact(m));if(!Model.Keys.Any(m.ContainsKey))throw new FormatException(L.S("不是 TaskbarFlow 备份或原版 TranslucentTB 外观配置。","Not a TaskbarFlow backup or a TranslucentTB appearance configuration."));var p=From(Json.Compact(current.Export()));p.Engine=Model.ValidateEngine(m);return p;}
    public static Preferences From(string data){Map m=Json.Parse(data);var p=new Preferences();if(!m.ContainsKey("format")||!(m["format"] is int)||(int)m["format"]!=1)throw new FormatException(L.S("不是 TaskbarFlow 1.x 配置文件。","This is not a TaskbarFlow 1.x settings file."));
        p.Mode=Json.Get<string>(m,"visibility","smart");p.OnExit=Json.Get<string>(m,"on_exit","restore");
        if(!Model.Modes.Contains(p.Mode)||!Model.ExitModes.Contains(p.OnExit))throw new FormatException(L.S("显隐或退出方式无效。","Invalid visibility or exit mode."));
        p.Theme=Json.Get<string>(m,"theme","system");if(p.Theme!="system"&&p.Theme!="light"&&p.Theme!="dark")throw new FormatException(L.S("主题设置无效。","Invalid theme setting."));
        p.Language=Json.Get<string>(m,"language","system");if(p.Language!="system"&&p.Language!="zh"&&p.Language!="en")throw new FormatException(L.S("语言设置无效。","Invalid language setting."));
        foreach(string k in new[]{"reduce_popups","show_tray","appearance_enabled","system_fallback"})if(m.ContainsKey(k)&&!(m[k] is bool))throw new FormatException(k+L.S(" 应为布尔值"," must be true/false"));
        p.Compat=Json.Get<bool>(m,"system_fallback",false);p.Less=Json.Get<bool>(m,"reduce_popups",true);p.Tray=Json.Get<bool>(m,"show_tray",true);p.Appearance=Json.Get<bool>(m,"appearance_enabled",true);
        if(!m.ContainsKey("appearance")||!(m["appearance"] is Map))throw new FormatException(L.S("缺少外观设置","Missing appearance settings"));p.Engine=Model.ValidateEngine((Map)m["appearance"]);return p;
    }
}
internal static class Files {
    public static void Write(string file,string data){
        Directory.CreateDirectory(Path.GetDirectoryName(file));string t=file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {File.WriteAllText(t,data,new UTF8Encoding(false));if(File.Exists(file))File.Replace(t,file,null);else File.Move(t,file);}finally{if(File.Exists(t))File.Delete(t);}
    }
    public static string Read(string path){if(new FileInfo(path).Length>1024*1024)throw new InvalidDataException(L.S("文件大于 1 MiB。","File is larger than 1 MiB."));return File.ReadAllText(path,Encoding.UTF8);}
    public static void WriteChanged(string p,string s){if(File.Exists(p)&&Read(p)==s)return;Write(p,s);}
}
}
