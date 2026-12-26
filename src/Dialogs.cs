using System;
using System.Drawing;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
// Theme-aware replacement for the native MessageBox (which stays light in dark mode).
internal sealed class MessageDialog : Form {
    internal DialogResult Result=DialogResult.Cancel;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal MessageDialog(string title,string message,bool ask){
        Text=title;Name="messageDialog";Font=Ui.F(10);AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;BackColor=Theme.WindowBg;ForeColor=Theme.Text;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(Ui.S(480),Ui.S(180));
        var body=Ui.Stack();body.Dock=DockStyle.Fill;body.Padding=new Padding(Ui.S(18));body.BackColor=Theme.WindowBg;Controls.Add(body);
        var label=Ui.Text(message,10,false,Theme.Text);label.MaximumSize=new Size(Ui.S(444),0);Ui.Row(body,label);
        var ok=Ui.Button(L.S("确定","OK"),delegate{Result=DialogResult.OK;Close();},true);var cancel=Ui.Button(L.S("取消","Cancel"),delegate{Result=DialogResult.Cancel;Close();});
        if(ask)Ui.Row(body,Ui.Line(ok,cancel));else Ui.Row(body,Ui.Line(ok));
        AcceptButton=ok;if(ask)CancelButton=cancel;
        int h=Ui.S(18+18)+label.PreferredSize.Height+Ui.S(3+3)+Ui.S(36)+Ui.S(6);ClientSize=new Size(Ui.S(480),Math.Max(Ui.S(90),h));
    }
    internal static DialogResult Ask(Form owner,string message,string title){using(var d=new MessageDialog(title,message,true)){d.ShowDialog(owner);return d.Result;}}
    internal static void Info(Form owner,string message,string title){using(var d=new MessageDialog(title,message,false)){d.ShowDialog(owner);}}
}
// Theme-aware HSV colour picker replacing the native ColorDialog.
internal sealed class ColorPickerDialog : Form {
    internal Color SelectedColor;int hue,sat,val;bool bind;
    readonly IosSlider hs,ss,vs;readonly IosStepper hn,sn,vn;readonly TextBox hex;readonly Panel preview;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal static void RgbToHsv(Color c,out int h,out int s,out int v){
        double r=c.R/255.0,g=c.G/255.0,b=c.B/255.0,max=Math.Max(r,Math.Max(g,b)),min=Math.Min(r,Math.Min(g,b)),d=max-min;double hh=0;
        if(d>0){if(max==r)hh=60*(((g-b)/d)+6)%360;else if(max==g)hh=60*(((b-r)/d)+2);else hh=60*(((r-g)/d)+4);}
        h=(int)Math.Round(hh)%360;s=(int)Math.Round(max<=0?0:d/max*100);v=(int)Math.Round(max*100);
    }
    internal static Color HsvToRgb(int h,int s,int v){
        double hh=((h%360)+360)%360,ss=Math.Max(0,Math.Min(1,s/100.0)),vv=Math.Max(0,Math.Min(1,v/100.0)),c=vv*ss,x=c*(1-Math.Abs((hh/60.0)%2-1)),m=vv-c,r=0,g=0,b=0;
        if(hh<60){r=c;g=x;}else if(hh<120){r=x;g=c;}else if(hh<180){g=c;b=x;}else if(hh<240){g=x;b=c;}else if(hh<300){r=x;b=c;}else{r=c;b=x;}
        return Color.FromArgb(Clamp((int)Math.Round((r+m)*255)),Clamp((int)Math.Round((g+m)*255)),Clamp((int)Math.Round((b+m)*255)));
    }
    static int Clamp(int v){return Math.Max(0,Math.Min(255,v));}
    internal ColorPickerDialog(Color initial){
        RgbToHsv(initial,out hue,out sat,out val);SelectedColor=Color.FromArgb(255,initial.R,initial.G,initial.B);
        Text=L.S("选择颜色","Choose colour");Name="colorDialog";Font=Ui.F(10);AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;BackColor=Theme.WindowBg;ForeColor=Theme.Text;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(Ui.S(460),Ui.S(300));
        var body=Ui.Stack();body.Dock=DockStyle.Fill;body.Padding=new Padding(Ui.S(18));body.BackColor=Theme.WindowBg;Controls.Add(body);
        preview=new Panel{Height=Ui.S(54),Margin=new Padding(0,0,0,Ui.S(8)),BackColor=Theme.WindowBg};preview.Paint+=delegate(object s,PaintEventArgs e){e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;e.Graphics.Clear(Theme.WindowBg);using(var p=Ui.RoundRect(new Rectangle(0,0,preview.Width-1,preview.Height-1),Ui.S(10)))using(var b=new SolidBrush(SelectedColor))using(var pen=new Pen(Theme.Border,1f)){e.Graphics.FillPath(b,p);e.Graphics.DrawPath(pen,p);}};
        Ui.Row(body,preview);
        hs=new IosSlider{Minimum=0,Maximum=359,Value=hue,Width=Ui.S(200),AccessibleName=L.S("色相","Hue")};hn=new IosStepper{Minimum=0,Maximum=359,Value=hue,Width=Ui.S(72),AccessibleName=L.S("色相数值","Hue value")};
        Ui.Row(body,Ui.Line(Ui.Text(L.S("色相","Hue")),hs,hn));
        ss=new IosSlider{Minimum=0,Maximum=100,Value=sat,Width=Ui.S(200),AccessibleName=L.S("饱和度","Saturation")};sn=new IosStepper{Minimum=0,Maximum=100,Value=sat,Width=Ui.S(72),AccessibleName=L.S("饱和度数值","Saturation value")};
        Ui.Row(body,Ui.Line(Ui.Text(L.S("饱和度","Saturation")),ss,sn));
        vs=new IosSlider{Minimum=0,Maximum=100,Value=val,Width=Ui.S(200),AccessibleName=L.S("明度","Brightness")};vn=new IosStepper{Minimum=0,Maximum=100,Value=val,Width=Ui.S(72),AccessibleName=L.S("明度数值","Brightness value")};
        Ui.Row(body,Ui.Line(Ui.Text(L.S("明度","Brightness")),vs,vn));
        hex=new TextBox{Text=Model.ColorText(ColorFrom(initial),255),Width=Ui.S(120),BorderStyle=BorderStyle.None,MaxLength=9,Margin=new Padding(Ui.S(4),Ui.S(8),Ui.S(7),Ui.S(2)),Name="pickerHex",AccessibleName=L.S("十六进制颜色值","Hex colour value"),BackColor=Theme.InputBg,ForeColor=Theme.InputText,Font=Ui.F(10)};
        var apply=Ui.Button(L.S("应用色值","Apply hex"),delegate{try{ApplyColor(Model.FullColor(hex.Text.Trim()));}catch(FormatException e){MessageDialog.Info(this,e.Message,L.S("颜色格式","Colour format"));}});
        Ui.Row(body,Ui.Line(Ui.Text(L.S("十六进制","Hex")),hex,apply));
        var ok=Ui.Button(L.S("确定","OK"),delegate{SelectedColor=HsvToRgb(hue,sat,val);DialogResult=DialogResult.OK;Close();},true);var cancel=Ui.Button(L.S("取消","Cancel"),delegate{DialogResult=DialogResult.Cancel;Close();});
        Ui.Row(body,Ui.Line(ok,cancel));
        AcceptButton=ok;CancelButton=cancel;
        hs.ValueChanged+=delegate{if(!bind){hue=hs.Value;hn.Value=hue;FromHsv();}};
        hn.ValueChanged+=delegate{if(!bind){hue=(int)hn.Value;hs.Value=hue;FromHsv();}};
        ss.ValueChanged+=delegate{if(!bind){sat=ss.Value;sn.Value=sat;FromHsv();}};
        sn.ValueChanged+=delegate{if(!bind){sat=(int)sn.Value;ss.Value=sat;FromHsv();}};
        vs.ValueChanged+=delegate{if(!bind){val=vs.Value;vn.Value=val;FromHsv();}};
        vn.ValueChanged+=delegate{if(!bind){val=(int)vn.Value;vs.Value=val;FromHsv();}};
        FromHsv();
    }
    static Color ColorFrom(Color c){return Color.FromArgb(255,c.R,c.G,c.B);}
    void FromHsv(){Color rgb=HsvToRgb(hue,sat,val);SelectedColor=Color.FromArgb(255,rgb.R,rgb.G,rgb.B);bind=true;hex.Text=Model.ColorText(rgb,255);bind=false;preview.Invalidate();}
    void ApplyColor(string full){Color c=Model.DrawColor(full);RgbToHsv(c,out hue,out sat,out val);bind=true;hs.Value=hue;ss.Value=sat;vs.Value=val;hn.Value=hue;sn.Value=sat;vn.Value=val;bind=false;FromHsv();}
}
internal sealed class RuleDialog : Form {
    internal string Filter,Pattern;internal Map Value;readonly SelectBox type;readonly TextBox pattern;readonly Map active,inactive;readonly CheckBox inactiveCheck;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal RuleDialog(string kind,string key,Map old,bool ignored,bool classic){
        Text=ignored?L.S("忽略窗口","Ignore window"):L.S("窗口外观规则","Window appearance rule");Name="ruleDialog";Font=Ui.F(10);AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;ForeColor=Theme.Text;BackColor=Theme.WindowBg;Size=ignored?new Size(Ui.S(480),Ui.S(245)):new Size(Ui.S(620),Ui.S(540));MinimumSize=ignored?new Size(Ui.S(430),Ui.S(220)):new Size(Ui.S(520),Ui.S(440));StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
        var root=new BufferedTable{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(Ui.S(14)),BackColor=Theme.WindowBg};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(root);
        var head=Ui.Stack(true);head.Margin=new Padding(0,0,0,Ui.S(10));head.Dock=DockStyle.Fill;head.LockHeight=true;head.Height=Ui.S(102);type=Ui.Combo(Model.FilterNames,Array.IndexOf(Model.Filters,kind),Ui.S(120));type.Name="matchType";type.AccessibleName=L.S("匹配方式","Match by");pattern=new TextBox{Name="matchText",Text=key,Width=Ui.S(220),MaxLength=512,Margin=new Padding(Ui.S(4),Ui.S(7),Ui.S(2),Ui.S(2)),BorderStyle=BorderStyle.None,AccessibleName=L.S("匹配内容","Match value"),BackColor=Theme.InputBg,ForeColor=Theme.InputText,Font=Ui.F(10)};Ui.Row(head,Ui.Text(L.S("匹配条件","Match condition"),13,true));Ui.Row(head,Ui.Line(type,pattern));root.Controls.Add(head,0,0);
        active=old!=null?Json.Clone(old):Model.Look("clear","#125F6770",true,true);if(active.ContainsKey("inactive")){inactive=(Map)active["inactive"];active.Remove("inactive");}else inactive=Model.Look("clear","#00000000",true,true);
        if(!ignored){
            var body=new BufferedPanel{Dock=DockStyle.Fill,BackColor=Theme.WindowBg};root.Controls.Add(body,0,1);
            var activePanel=new StackPanel(false){Dock=DockStyle.Top,BackColor=Theme.WindowBg,Padding=new Padding(0,Ui.S(6),0,0)};var inactivePanel=new StackPanel(false){Dock=DockStyle.Top,BackColor=Theme.WindowBg,Padding=new Padding(0,Ui.S(6),0,0),Visible=false};
            var b1=new PillButton(L.S("窗口激活时","Window active"),false){Active=true,Margin=new Padding(0,Ui.S(2),Ui.S(8),Ui.S(2))};var b2=new PillButton(L.S("未激活","Inactive"),false){Margin=new Padding(0,Ui.S(2),Ui.S(8),Ui.S(2))};
            var seg=Ui.Line(b1,b2);seg.Dock=DockStyle.Top;
            b1.Click+=delegate{b1.Active=true;b2.Active=false;activePanel.Visible=true;inactivePanel.Visible=false;};
            b2.Click+=delegate{b1.Active=false;b2.Active=true;activePanel.Visible=false;inactivePanel.Visible=true;};
            body.Controls.Add(inactivePanel);body.Controls.Add(activePanel);body.Controls.Add(seg);
            Ui.Row(activePanel,new LookEditor(active,null,classic));
            inactiveCheck=Ui.Check(L.S("未激活时使用另一套样式","Use a different style when inactive"),old!=null&&old.ContainsKey("inactive"));Ui.Row(inactivePanel,inactiveCheck);var ed=new LookEditor(inactive,null,classic){Enabled=inactiveCheck.Checked};Ui.Row(inactivePanel,ed);inactiveCheck.CheckedChanged+=delegate{ed.Enabled=inactiveCheck.Checked;};
        }
        var save=Ui.Button(L.S("保存规则","Save rule"),delegate{
            string val=pattern.Text.Trim();if(val.Length==0){pattern.Focus();return;}Filter=Model.Filters[type.SelectedIndex];Pattern=val;Value=active;if(inactiveCheck!=null&&inactiveCheck.Checked)Value["inactive"]=inactive;DialogResult=DialogResult.OK;},true);save.Name="saveRule";
        var cancel=Ui.Button(L.S("取消","Cancel"),delegate{DialogResult=DialogResult.Cancel;});root.Controls.Add(Ui.Line(save,cancel),0,2);AcceptButton=save;CancelButton=cancel;
    }
}
internal sealed class JsonDialog : Form {
    internal Map Value;readonly TextBox editor;readonly Label error;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal JsonDialog(string s){
       Text=L.S("高级外观配置 · JSON","Advanced appearance · JSON");Name="jsonDialog";Font=Ui.F(10);AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;ForeColor=Theme.Text;BackColor=Theme.WindowBg;Size=new Size(Ui.S(750),Ui.S(610));MinimumSize=new Size(Ui.S(520),Ui.S(400));StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
       var root=new BufferedTable{Dock=DockStyle.Fill,RowCount=4,ColumnCount=1,Padding=new Padding(Ui.S(12)),BackColor=Theme.WindowBg};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(root);
       root.Controls.Add(Ui.Text(L.S("支持上游场景、rules、inactive、ignored_windows、模糊半径及日志选项。使用标准 JSON（无注释）。渲染器自己不保存、不额外显示托盘。","Supports upstream scenes, rules, inactive, ignored_windows, blur radius and logging options. Use standard JSON (no comments). The renderer does not save settings or show its own tray icon."),9,false,Theme.Muted),0,0);
       editor=new TextBox{Multiline=true,ScrollBars=ScrollBars.Both,AcceptsTab=true,AcceptsReturn=true,WordWrap=false,Dock=DockStyle.Fill,Font=new Font(FontFamily.GenericMonospace,10),Text=s.Replace("\r\n","\n").Replace("\n",Environment.NewLine),MaxLength=1024*1024,Name="jsonInput",AccessibleName="JSON",BorderStyle=BorderStyle.None,BackColor=Theme.InputBg,ForeColor=Theme.InputText};root.Controls.Add(editor,0,1);
       error=Ui.Text("",9,false,Theme.Danger);root.Controls.Add(error,0,2);
       var save=Ui.Button(L.S("验证并应用","Validate and apply"),delegate{try{Value=Model.ValidateEngine(Json.Parse(editor.Text));DialogResult=DialogResult.OK;}catch(Exception e){error.Text=e.Message;}},true);save.Name="jsonApply";var cancel=Ui.Button(L.S("取消","Cancel"),delegate{DialogResult=DialogResult.Cancel;});root.Controls.Add(Ui.Line(save,cancel),0,3);CancelButton=cancel;
    }
}
}
