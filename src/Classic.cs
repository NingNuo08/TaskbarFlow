using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
internal sealed class ClassicRenderer {
    internal string State=L.S("经典任务栏：待启动","Classic taskbar: waiting to start");
    readonly Dictionary<IntPtr,string> applied=new Dictionary<IntPtr,string>();
    readonly Dictionary<IntPtr,bool> peekOriginal=new Dictionary<IntPtr,bool>();
    int cycles;bool conflict;
    [StructLayout(LayoutKind.Sequential)]struct Accent {public int State, Flags;public uint Color;public int Anim;}
    [StructLayout(LayoutKind.Sequential)]struct Attr {public int Attribute;public IntPtr Data;public int Size;}
    [StructLayout(LayoutKind.Sequential)]struct Power {public byte AC,Battery,Percent,Energy;public uint Life,Full;}
    [DllImport("user32.dll")] static extern int SetWindowCompositionAttribute(IntPtr h,ref Attr attr);
    [DllImport("kernel32.dll")]static extern bool GetSystemPowerStatus(out Power ps);
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int GetWindowLong(IntPtr h,int n);
    [DllImport("user32.dll")]static extern bool ShowWindow(IntPtr h,int cmd);
    public void Invalidate(){cycles=0;}
    public void Configure(Preferences p,bool restart){Invalidate();if(!p.Appearance)Stop();}
    static bool Match(string type,string pattern,string cls,string proc,string title){return type=="window_title"?title.IndexOf(pattern,StringComparison.Ordinal)>=0:type=="window_class"?String.Equals(cls,pattern,StringComparison.Ordinal):String.Equals(proc,pattern,StringComparison.OrdinalIgnoreCase);}
    static bool Ignored(Map cfg,string cls,string proc,string title){Map m;object v;if(!cfg.TryGetValue("ignored_windows",out v)||(m=v as Map)==null)return false;foreach(var k in m){foreach(object s in (IEnumerable)k.Value)if(Match(k.Key,(string)s,cls,proc,title))return true;}return false;}
    static Map Rule(Map look,IntPtr h,IntPtr fg){
        object o;Map rules;if(h==IntPtr.Zero||!look.TryGetValue("rules",out o)||(rules=o as Map)==null)return look;
        string cls=W.Class(h),proc=W.Proc(h)+".exe",title=W.Title(h);
        foreach(string k in new[]{"window_class","process_name","window_title"}){Map m;if(!rules.TryGetValue(k,out o)||(m=o as Map)==null)continue;foreach(var i in m){if(!Match(k,i.Key,cls,proc,title))continue;Map value=(Map)i.Value;if(h!=fg&&value.TryGetValue("inactive",out o)&&o is Map)value=(Map)o;return value;}}
        return look;
    }
    void Peek(Bar b,bool show){W.EnumChildWindows(b.Handle,delegate(IntPtr h,IntPtr d){if(W.Class(h)!="TrayShowDesktopButtonWClass")return true;
         if(!peekOriginal.ContainsKey(h))peekOriginal[h]=W.IsWindowVisible(h);
         ShowWindow(h,show?8:0);return false;},IntPtr.Zero);}
    public void Tick(Preferences p,List<Bar> bars){
      if(!p.Appearance){State=L.S("已暂停","Paused");return;}
      if(cycles%15==0)conflict=W.MutexExists(AppearanceService.MutexName);
      if(conflict){if(applied.Count>0)Stop();State=L.S("另一个外观工具正在运行，已让出","Another appearance tool is running; yielded");return;}
      IntPtr fg=W.GetForegroundWindow(),fm=W.MonitorFromWindow(fg,2);string fc=W.Class(fg),fp=W.Proc(fg);
      Power ps;bool saving=GetSystemPowerStatus(out ps)&&ps.Energy!=0&&ps.Energy!=255;
      bool taskview=fc=="MultitaskingViewFrame"||fc=="TaskSwitcherWnd";
      var normal=new Dictionary<IntPtr,IntPtr>();var max=new Dictionary<IntPtr,IntPtr>();
      W.EnumWindows(delegate(IntPtr h,IntPtr d){if(!W.Visible(h))return true;string c=W.Class(h);
        if(c=="MultitaskingViewFrame")taskview=true;
        if(W.Desktop(c)||W.IsBar(c)||c=="MultitaskingViewFrame"||c=="TaskSwitcherWnd"||c=="tooltips_class32"||c=="#32768"||(GetWindowLong(h,-20)&0x80)!=0)return true;
        IntPtr mon=W.MonitorFromWindow(h,2);if(normal.ContainsKey(mon)&&max.ContainsKey(mon))return true;
        string proc=W.Proc(h),title=W.Title(h);if(W.IsShellPopup(c,proc)||title.Length==0||Ignored(p.Engine,c,proc+".exe",title))return true;
        if(!normal.ContainsKey(mon))normal[mon]=h;
        if(W.IsZoomed(h)&&!max.ContainsKey(mon))max[mon]=h;return true;},IntPtr.Zero);
      bool good=true;foreach(Bar b in bars){if(b.GeometryOnly||!b.Verified)continue;
        bool same=fm==b.Monitor;int[] order={6,5,3,4,2,1,0};bool[] pred={true,normal.ContainsKey(b.Monitor),max.ContainsKey(b.Monitor),same&&fp=="StartMenuExperienceHost",same&&(fp=="SearchHost"||fp=="SearchApp"||fp=="SearchUI"),taskview,saving};
        int index=0;foreach(int i in order)if(pred[i]&&(i==0||Json.Get<bool>((Map)p.Engine[Model.Keys[i]],"enabled",false))){index=i;break;}
        Map look=(Map)p.Engine[Model.Keys[index]];if(index==2)look=Rule(look,max[b.Monitor],fg);else if(index==1&&same&&!max.ContainsKey(b.Monitor))look=Rule(look,fg,fg);
        string signature=Json.Compact(look),last;if(cycles%8!=0&&applied.TryGetValue(b.Handle,out last)&&last==signature)continue;
        string mat=Json.Get<string>(look,"accent","normal");Color col=Model.DrawColor(Json.Get<string>(look,"color","#00000000"));
        int state=Array.IndexOf(Model.Acc,mat);if(state<0)state=0;
        byte alpha=state==1?(byte)255:col.A;
        var ac=new Accent{State=state,Flags=state==4?0:2,Color=(uint)(col.R|col.G<<8|col.B<<16|alpha<<24)};
        if(state==4&&alpha==0)ac.Color|=0x01000000;
        var a=new Attr{Attribute=19,Size=Marshal.SizeOf(typeof(Accent)),Data=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Accent)))};
        try{Marshal.StructureToPtr(ac,a.Data,false);if(SetWindowCompositionAttribute(b.Handle,ref a)==0)good=false;}finally{Marshal.FreeHGlobal(a.Data);}
        if(state==0&&(!applied.TryGetValue(b.Handle,out last)||last!=signature))W.PostMessage(b.Handle,0x031A,IntPtr.Zero,IntPtr.Zero);
        Peek(b,Json.Get<bool>(look,"show_peek",true));applied[b.Handle]=signature;
      }
      cycles=(cycles+1)%120;State=bars.Count==0?L.S("等待 Windows 任务栏","Waiting for the Windows taskbar"):good?L.S("经典外观运行中","Classic appearance running"):L.S("经典外观：Windows 未接受材质设置","Classic appearance: Windows did not accept the material");
    }
    public void Stop(){
        foreach(var pp in peekOriginal)if(W.Class(pp.Key)=="TrayShowDesktopButtonWClass")ShowWindow(pp.Key,pp.Value?8:0);
        foreach(var h in applied.Keys)if(W.IsBar(W.Class(h)))W.PostMessage(h,0x031A,IntPtr.Zero,IntPtr.Zero);
        peekOriginal.Clear();applied.Clear();State=L.S("已暂停","Paused");
    }
}
}
