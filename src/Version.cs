using System;
using System.Globalization;
using System.Runtime.Versioning;
[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName=".NET Framework 4.8")]
namespace TaskbarFlow {
// Single source of truth for the product version (assembly attributes, Win32 version resource and UI strings all use it).
internal static class AppInfo {
    public const string Version="1.0.3";
    public const string FileVersion="1.0.3.0";
}
internal static class L {
    public static bool English;
    public static void Apply(string mode){
        if(mode=="en")English=true;
        else if(mode=="zh")English=false;
        else{try{English=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh";}catch{English=false;}}
        Model.Localize();
    }
    public static string S(string zh,string en){return English?en:zh;}
    public static string F(string zh,string en,params object[] args){return String.Format(English?en:zh,args);}
}
}
