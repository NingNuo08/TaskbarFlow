using System;
using System.Drawing;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
internal sealed class RuleDialog : Form {
    internal string Filter,Pattern;internal Map Value;readonly SelectBox type;readonly TextBox pattern;readonly Map active,inactive;readonly CheckBox inactiveCheck;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal RuleDialog(string kind,string key,Map old,bool ignored,bool classic){
        Text=ignored?"忽略窗口":"窗口外观规则";Name="ruleDialog";Font=Ui.F(10);DoubleBuffered=true;ForeColor=Theme.Text;BackColor=Theme.WindowBg;Size=ignored?new Size(480,245):new Size(620,540);MinimumSize=ignored?new Size(430,220):new Size(520,440);StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
        var root=new BufferedTable{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(14),BackColor=Theme.WindowBg};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(root);
        var head=Ui.Stack(true);head.Margin=new Padding(0,0,0,10);head.Dock=DockStyle.Fill;head.LockHeight=true;head.Height=102;type=Ui.Combo(Model.FilterNames,Array.IndexOf(Model.Filters,kind),120);type.Name="matchType";pattern=new TextBox{Name="matchText",Text=key,Width=220,MaxLength=512,Margin=new Padding(4,7,2,2),BorderStyle=BorderStyle.None,BackColor=Theme.InputBg,ForeColor=Theme.InputText,Font=Ui.F(10)};Ui.Row(head,Ui.Text("匹配条件",13,true));Ui.Row(head,Ui.Line(type,pattern));root.Controls.Add(head,0,0);
        active=old!=null?Json.Clone(old):Model.Look("clear","#125F6770",true,true);if(active.ContainsKey("inactive")){inactive=(Map)active["inactive"];active.Remove("inactive");}else inactive=Model.Look("clear","#00000000",true,true);
        if(!ignored){
            var body=new BufferedPanel{Dock=DockStyle.Fill,BackColor=Theme.WindowBg};root.Controls.Add(body,0,1);
            var activePanel=new StackPanel(false){Dock=DockStyle.Top,BackColor=Theme.WindowBg,Padding=new Padding(0,6,0,0)};var inactivePanel=new StackPanel(false){Dock=DockStyle.Top,BackColor=Theme.WindowBg,Padding=new Padding(0,6,0,0),Visible=false};
            var b1=new PillButton("窗口激活时",false){Active=true,Margin=new Padding(0,2,8,2)};var b2=new PillButton("未激活",false){Margin=new Padding(0,2,8,2)};
            var seg=Ui.Line(b1,b2);seg.Dock=DockStyle.Top;
            b1.Click+=delegate{b1.Active=true;b2.Active=false;activePanel.Visible=true;inactivePanel.Visible=false;};
            b2.Click+=delegate{b1.Active=false;b2.Active=true;activePanel.Visible=false;inactivePanel.Visible=true;};
            body.Controls.Add(inactivePanel);body.Controls.Add(activePanel);body.Controls.Add(seg);
            Ui.Row(activePanel,new LookEditor(active,null,classic));
            inactiveCheck=Ui.Check("未激活时使用另一套样式",old!=null&&old.ContainsKey("inactive"));Ui.Row(inactivePanel,inactiveCheck);var ed=new LookEditor(inactive,null,classic){Enabled=inactiveCheck.Checked};Ui.Row(inactivePanel,ed);inactiveCheck.CheckedChanged+=delegate{ed.Enabled=inactiveCheck.Checked;};
        }
        var save=Ui.Button("保存规则",delegate{
            string val=pattern.Text.Trim();if(val.Length==0){pattern.Focus();return;}Filter=Model.Filters[type.SelectedIndex];Pattern=val;Value=active;if(inactiveCheck!=null&&inactiveCheck.Checked)Value["inactive"]=inactive;DialogResult=DialogResult.OK;},true);save.Name="saveRule";
        var cancel=Ui.Button("取消",delegate{DialogResult=DialogResult.Cancel;});root.Controls.Add(Ui.Line(save,cancel),0,2);AcceptButton=save;CancelButton=cancel;
    }
}
internal sealed class JsonDialog : Form {
    internal Map Value;readonly TextBox editor;readonly Label error;
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    internal JsonDialog(string s){
       Text="高级外观配置 · JSON";Name="jsonDialog";Font=Ui.F(10);DoubleBuffered=true;ForeColor=Theme.Text;BackColor=Theme.WindowBg;Size=new Size(750,610);MinimumSize=new Size(520,400);StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
       var root=new BufferedTable{Dock=DockStyle.Fill,RowCount=4,ColumnCount=1,Padding=new Padding(12),BackColor=Theme.WindowBg};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));root.RowStyles.Add(new RowStyle(SizeType.AutoSize));Controls.Add(root);
       root.Controls.Add(Ui.Text("支持上游场景、rules、inactive、ignored_windows、模糊半径及日志选项。使用标准 JSON（无注释）。渲染器自己不保存、不额外显示托盘。",9,false,Theme.Muted),0,0);
       editor=new TextBox{Multiline=true,ScrollBars=ScrollBars.Both,AcceptsTab=true,AcceptsReturn=true,WordWrap=false,Dock=DockStyle.Fill,Font=new Font(FontFamily.GenericMonospace,10),Text=s.Replace("\r\n","\n").Replace("\n",Environment.NewLine),MaxLength=1024*1024,Name="jsonInput",BorderStyle=BorderStyle.None,BackColor=Theme.InputBg,ForeColor=Theme.InputText};root.Controls.Add(editor,0,1);
       error=Ui.Text("",9,false,Theme.Danger);root.Controls.Add(error,0,2);
       var save=Ui.Button("验证并应用",delegate{try{Value=Model.ValidateEngine(Json.Parse(editor.Text));DialogResult=DialogResult.OK;}catch(Exception e){error.Text=e.Message;}},true);save.Name="jsonApply";var cancel=Ui.Button("取消",delegate{DialogResult=DialogResult.Cancel;});root.Controls.Add(Ui.Line(save,cancel),0,3);CancelButton=cancel;
    }
}
}
