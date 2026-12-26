using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
// Light / dark palette inspired by iOS system colours.
internal static class Theme {
    public static bool Dark;
    public static Color WindowBg,CardBg,Text,Muted,Accent,AccentText,SidebarBg,SidebarText,SidebarMuted,NavSelectedBg,NavSelectedText,NavHoverBg,Border,InputBg,InputText,ControlBg,SwitchOn,SwitchOff,Danger,Success,Notice;
    static Theme(){Set(false);}
    public static void Set(bool dark){
        Dark=dark;
        if(dark){
            WindowBg=Color.FromArgb(0,0,0);CardBg=Color.FromArgb(28,28,30);Text=Color.White;Muted=Color.FromArgb(152,152,159);
            Accent=Color.FromArgb(10,132,255);AccentText=Color.White;SidebarBg=Color.FromArgb(28,28,30);SidebarText=Color.White;SidebarMuted=Color.FromArgb(152,152,159);
            NavSelectedBg=Color.FromArgb(10,132,255);NavSelectedText=Color.White;NavHoverBg=Color.FromArgb(44,44,46);Border=Color.FromArgb(56,56,58);
            InputBg=Color.FromArgb(44,44,46);InputText=Color.White;ControlBg=Color.FromArgb(44,44,46);SwitchOn=Color.FromArgb(48,209,88);SwitchOff=Color.FromArgb(57,57,61);Danger=Color.FromArgb(255,69,58);Success=Color.FromArgb(48,209,88);Notice=Color.FromArgb(255,159,10);
        }else{
            WindowBg=Color.FromArgb(242,242,247);CardBg=Color.White;Text=Color.FromArgb(28,28,30);Muted=Color.FromArgb(142,142,147);
            Accent=Color.FromArgb(0,122,255);AccentText=Color.White;SidebarBg=Color.White;SidebarText=Color.FromArgb(28,28,30);SidebarMuted=Color.FromArgb(142,142,147);
            NavSelectedBg=Color.FromArgb(0,122,255);NavSelectedText=Color.White;NavHoverBg=Color.FromArgb(242,242,247);Border=Color.FromArgb(209,209,214);
            InputBg=Color.FromArgb(242,242,247);InputText=Color.FromArgb(28,28,30);ControlBg=Color.FromArgb(229,229,234);SwitchOn=Color.FromArgb(52,199,89);SwitchOff=Color.FromArgb(229,229,234);Danger=Color.FromArgb(255,59,48);Success=Color.FromArgb(52,199,89);Notice=Color.FromArgb(255,149,0);
        }
    }
    public static bool SystemPrefersDark(){
        try{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")){object v=k==null?null:k.GetValue("AppsUseLightTheme");return v is int&&(int)v==0;}}catch{return false;}
    }
}
internal sealed class BufferedTable : TableLayoutPanel {
    public BufferedTable(){DoubleBuffered=true;ResizeRedraw=true;}
}
internal sealed class BufferedPanel : Panel {
    public BufferedPanel(){DoubleBuffered=true;ResizeRedraw=true;}
}
// Lightweight vertical stack. Replaces nested AutoSize TableLayoutPanels and keeps page layout cheap.
internal class StackPanel : Panel {
    public bool Card,LockHeight;public int Gap=0;bool laying;
    public StackPanel(bool card=false){
        DoubleBuffered=true;ResizeRedraw=true;Card=card;Padding=card?new Padding(16,13,16,16):new Padding(0);Margin=card?new Padding(0,0,0,12):new Padding(0);
        BackColor=card?Theme.CardBg:Theme.WindowBg;
    }
    public void AddRow(Control c){c.Dock=DockStyle.None;Controls.Add(c);}
    public override Size GetPreferredSize(Size proposedSize){
        int w=proposedSize.Width>0&&proposedSize.Width<10000?proposedSize.Width:(Width>0?Width:300);
        int inner=Math.Max(40,w-Padding.Horizontal),y=Padding.Top;
        foreach(Control c in Controls){
            if(!c.Visible)continue;int h;
            if(c is Label&&((Label)c).AutoSize){((Label)c).MaximumSize=new Size(inner,0);h=((Label)c).Height;}
            else if(c is StackPanel||c is WrapPanel)h=c.GetPreferredSize(new Size(inner,0)).Height;
            else h=c.Height;
            y+=h+c.Margin.Top+c.Margin.Bottom+Gap;
        }
        return new Size(w,y+Padding.Bottom);
    }
    protected override void OnLayout(LayoutEventArgs e){
        base.OnLayout(e);if(laying)return;laying=true;
        try{
            int w=Math.Max(80,ClientSize.Width-Padding.Horizontal);int y=Padding.Top;
            foreach(Control c in Controls){
                if(!c.Visible)continue;
                if(c is Label&&((Label)c).AutoSize)((Label)c).MaximumSize=new Size(w,0);
                else if(c is StackPanel||c is WrapPanel){c.Width=w;c.PerformLayout();}
                else c.Width=w;
                c.Location=new Point(Padding.Left,y);y+=c.Height+c.Margin.Top+c.Margin.Bottom+Gap;
            }
            int h=y+Padding.Bottom;if(!LockHeight&&Height!=h)Height=h;
        }finally{laying=false;}
    }
    protected override void OnSizeChanged(EventArgs e){base.OnSizeChanged(e);if(Card&&Width>0&&Height>0)UpdateRegion();}
    void UpdateRegion(){using(var p=Ui.RoundRect(new Rectangle(0,0,Width,Height),14))Region=new Region(p);}
    protected override void OnPaint(PaintEventArgs e){
        if(!Card){base.OnPaint(e);return;}
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
        using(var p=Ui.RoundRect(new Rectangle(0,0,Width-1,Height-1),14))using(var pen=new Pen(Theme.Border,1))e.Graphics.DrawPath(pen,p);
    }
}
internal sealed class WrapPanel : Panel {
    public int HGap=8,VGap=6;bool laying;
    public WrapPanel(){DoubleBuffered=true;ResizeRedraw=true;Margin=new Padding(0);Padding=new Padding(0);}
    public override Size GetPreferredSize(Size proposedSize){
        int w=proposedSize.Width>0&&proposedSize.Width<10000?proposedSize.Width:(Width>0?Width:300);
        int x=0,y=0,rowH=0;
        foreach(Control c in Controls){if(!c.Visible)continue;if(x>0&&x+c.Width>w){x=0;y+=rowH+VGap;rowH=0;}x+=c.Width+HGap;if(c.Height>rowH)rowH=c.Height;}
        return new Size(w,y+rowH);
    }
    protected override void OnLayout(LayoutEventArgs e){
        base.OnLayout(e);if(laying)return;laying=true;
        try{
            int w=Math.Max(1,ClientSize.Width);int x=0,y=0,rowH=0;
            foreach(Control c in Controls){
                if(!c.Visible)continue;int cw=c.Width,ch=c.Height;
                if(x>0&&x+cw>w){x=0;y+=rowH+VGap;rowH=0;}
                c.Location=new Point(x,y);x+=cw+HGap;if(ch>rowH)rowH=ch;
            }
            int h=y+rowH;if(Height!=h)Height=h;
        }finally{laying=false;}
    }
}
internal sealed class ButtonAccessible : Control.ControlAccessibleObject {
    readonly Button owner;
    public ButtonAccessible(Button b):base(b){owner=b;}
    public override AccessibleRole Role{get{return AccessibleRole.PushButton;}}
    public override string Name{get{return String.IsNullOrEmpty(owner.AccessibleName)?owner.Text:owner.AccessibleName;}}
    public override string DefaultAction{get{return "按下";}}
    public override void DoDefaultAction(){if(owner!=null&&!owner.IsDisposed)owner.PerformClick();}
}
internal sealed class PillButton : Button {
    readonly bool primary;bool hover,down,active;
    public PillButton(string text,bool primary){this.primary=primary;Text=text;AccessibleName=text;AccessibleRole=AccessibleRole.PushButton;Font=Ui.F(10,primary?FontStyle.Bold:FontStyle.Regular);AutoSize=false;Height=36;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;UseVisualStyleBackColor=false;Cursor=Cursors.Hand;TabStop=true;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);Width=TextRenderer.MeasureText(text,Font).Width+34;}
    public bool Active{get{return active;}set{if(active==value)return;active=value;Invalidate();}}
    Color Back(){if(primary||active)return Blend(Theme.Accent,down?Color.Black:Theme.AccentText,(down?0.18f:hover?0.12f:0f));return Blend(Theme.ControlBg,Theme.Text,down?0.16f:hover?0.08f:0f);}
    static Color Blend(Color a,Color b,float t){return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.Clear(Parent==null?Theme.CardBg:Parent.BackColor);
        var r=new Rectangle(0,0,Width-1,Height-1);using(var p=Ui.RoundRect(r,Math.Max(8,Height/2)))using(var b=new SolidBrush(Back()))e.Graphics.FillPath(b,p);
        TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,primary||active?Theme.AccentText:Theme.Text,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
    }
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;down=false;Invalidate();}
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);down=true;Invalidate();}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);down=false;Invalidate();}
    protected override AccessibleObject CreateAccessibilityInstance(){return new ButtonAccessible(this);}
}
internal sealed class SwitchAccessible : Control.ControlAccessibleObject {
    readonly CheckBox owner;
    public SwitchAccessible(CheckBox b):base(b){owner=b;}
    public override AccessibleRole Role{get{return AccessibleRole.CheckButton;}}
    public override string Name{get{return String.IsNullOrEmpty(owner.AccessibleName)?owner.Text:owner.AccessibleName;}}
    public override string DefaultAction{get{return "切换";}}
    public override void DoDefaultAction(){if(owner!=null&&!owner.IsDisposed)owner.Checked=!owner.Checked;}
    public override AccessibleStates State{get{AccessibleStates s=base.State;if(owner.Checked)s|=AccessibleStates.Checked;return s;}}
}
// iOS style switch that still behaves like a CheckBox (Checked / CheckedChanged are unchanged).
internal sealed class SwitchBox : CheckBox {
    public SwitchBox(string text,bool value){Text=text;Checked=value;AutoSize=false;Height=30;Font=Ui.F(10);AccessibleRole=AccessibleRole.CheckButton;Cursor=Cursors.Hand;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);Width=TextRenderer.MeasureText(text,Font).Width+46+12;}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.Clear(Parent==null?Theme.CardBg:Parent.BackColor);
        TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(0,0,Math.Max(0,Width-52),Height),Theme.Text,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
        int tw=44,th=26,tx=Width-tw-2,ty=(Height-th)/2;
        using(var p=Ui.RoundRect(new Rectangle(tx,ty,tw,th),th/2))using(var b=new SolidBrush(Checked?Theme.SwitchOn:Theme.SwitchOff))e.Graphics.FillPath(b,p);
        int k=22,kx=Checked?tx+tw-k-2:tx+2,ky=ty+2;
        using(var b=new SolidBrush(Color.White))e.Graphics.FillEllipse(b,kx,ky,k,k);
    }
    protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
    protected override AccessibleObject CreateAccessibilityInstance(){return new SwitchAccessible(this);}
}
// Popup list for SelectBox; fully theme-painted so no native white frame appears in dark mode.
internal sealed class SelectPopup : Form {
    readonly SelectBox owner;readonly string[] items;int hover;const int ItemH=34;
    public SelectPopup(SelectBox o,string[] its,int sel){
        owner=o;items=its;hover=sel;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;TopMost=true;BackColor=Theme.CardBg;DoubleBuffered=true;Padding=new Padding(6);KeyPreview=true;
        MouseMove+=delegate(object s,MouseEventArgs e){int i=IndexAt(e.Y);if(i!=hover){hover=i;Invalidate();}};
        MouseDown+=delegate(object s,MouseEventArgs e){int i=IndexAt(e.Y);if(i>=0)owner.Pick(i);Close();};
        Deactivate+=delegate{Close();};
        KeyDown+=delegate(object s,KeyEventArgs e){
            if(e.KeyCode==Keys.Escape){Close();e.Handled=true;}
            else if(e.KeyCode==Keys.Down){if(hover<items.Length-1)hover++;Invalidate();e.Handled=true;}
            else if(e.KeyCode==Keys.Up){if(hover>0)hover--;Invalidate();e.Handled=true;}
            else if(e.KeyCode==Keys.Enter){if(hover>=0&&hover<items.Length)owner.Pick(hover);Close();e.Handled=true;}
        };
        Paint+=delegate(object s,PaintEventArgs e){Draw(e.Graphics);};
    }
    public void ShowBelow(Control anchor){
        int w=Math.Max(anchor.Width,140),h=items.Length*ItemH+Padding.Vertical+2;
        Point below=anchor.PointToScreen(new Point(0,anchor.Height+2));Rectangle scr=Screen.FromControl(anchor).WorkingArea;
        if(below.X+w>scr.Right)below.X=Math.Max(scr.Left,scr.Right-w);
        if(below.Y+h>scr.Bottom)below.Y=Math.Max(scr.Top,anchor.PointToScreen(Point.Empty).Y-h-2);
        Bounds=new Rectangle(below.X,below.Y,w,h);
        using(var path=Ui.RoundRect(new Rectangle(0,0,Width,Height),12))Region=new Region(path);
        Show();Activate();
    }
    int IndexAt(int y){int i=(y-Padding.Top)/ItemH;return i>=0&&i<items.Length?i:-1;}
    void Draw(Graphics g){
        g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Theme.CardBg);
        using(var pen=new Pen(Theme.Border,1f))using(var path=Ui.RoundRect(new Rectangle(0,0,Width-1,Height-1),12))g.DrawPath(pen,path);
        for(int i=0;i<items.Length;i++){var r=new Rectangle(Padding.Left,Padding.Top+i*ItemH,Width-Padding.Horizontal,ItemH);using(var b=new SolidBrush(i==hover?Theme.Accent:Theme.CardBg))using(var path=Ui.RoundRect(r,8))g.FillPath(b,path);TextRenderer.DrawText(g,items[i],owner.Font,new Rectangle(r.X+10,r.Y,r.Width-20,r.Height),i==hover?Theme.AccentText:Theme.Text,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);}
    }
}
// Theme-painted dropdown replacing native ComboBox (whose border and arrow stay light in dark mode).
internal sealed class SelectBox : Control {
    readonly List<string> items=new List<string>();int selected=-1;
    public event EventHandler SelectedIndexChanged;
    public SelectBox(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.Selectable,true);Font=Ui.F(10);Height=34;Cursor=Cursors.Hand;TabStop=true;AccessibleRole=AccessibleRole.ComboBox;}
    internal void SetItems(string[] arr){items.Clear();items.AddRange(arr);if(selected>=items.Count)selected=items.Count-1;Invalidate();}
    public int SelectedIndex{
        get{return selected;}
        set{int v=value;if(v<-1)v=-1;if(v>=items.Count)v=items.Count-1;if(selected==v)return;selected=v;Invalidate();var h=SelectedIndexChanged;if(h!=null)h(this,EventArgs.Empty);}
    }
    public string SelectedItem{get{return selected>=0&&selected<items.Count?items[selected]:"";}}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.Clear(Parent==null?Theme.CardBg:Parent.BackColor);
        var r=new Rectangle(0,0,Width-1,Height-1);using(var p=Ui.RoundRect(r,10))using(var b=new SolidBrush(Theme.InputBg))e.Graphics.FillPath(b,p);
        using(var pen=new Pen(Focused?Theme.Accent:Theme.Border,1f))using(var p=Ui.RoundRect(r,10))e.Graphics.DrawPath(pen,p);
        TextRenderer.DrawText(e.Graphics,SelectedItem,Font,new Rectangle(12,0,Math.Max(0,Width-42),Height),Theme.Text,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
        using(var pen=new Pen(Theme.Muted,1.8f)){pen.StartCap=LineCap.Round;pen.EndCap=LineCap.Round;float cx=Width-20,cy=Height/2f;e.Graphics.DrawLines(pen,new[]{new PointF(cx-4,cy-2),new PointF(cx,cy+2.5f),new PointF(cx+4,cy-2)});}
    }
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left){Focus();OpenMenu();}}
    protected override void OnMouseWheel(MouseEventArgs e){base.OnMouseWheel(e);if(items.Count==0)return;int v=selected+(e.Delta>0?-1:1);if(v>=0&&v<items.Count)SelectedIndex=v;}
    protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
    protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
    protected override bool IsInputKey(Keys keyData){if(keyData==Keys.Up||keyData==Keys.Down||keyData==Keys.Space||keyData==Keys.Enter)return true;return base.IsInputKey(keyData);}
    protected override void OnKeyDown(KeyEventArgs e){
        if(e.KeyCode==Keys.Up){if(selected>0)SelectedIndex=selected-1;e.Handled=true;}
        else if(e.KeyCode==Keys.Down){if(selected<items.Count-1)SelectedIndex=selected+1;e.Handled=true;}
        else if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter){OpenMenu();e.Handled=true;}
        base.OnKeyDown(e);
    }
    void OpenMenu(){if(items.Count==0||!Enabled)return;var popup=new SelectPopup(this,items.ToArray(),selected);popup.ShowBelow(this);}
    internal void Pick(int i){try{SelectedIndex=i;}finally{if(FindForm()!=null)FindForm().Activate();}}
}
// Theme-painted slider replacing native TrackBar.
internal sealed class IosSlider : Control {
    int min=0,max=255,val=0;bool dragging;
    public event EventHandler ValueChanged;
    public IosSlider(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.Selectable,true);Height=34;Width=160;TabStop=true;}
    public int Minimum{get{return min;}set{min=value;if(max<min)max=min;if(val<min)val=min;Invalidate();}}
    public int Maximum{get{return max;}set{max=value;if(min>max)min=max;if(val>max)val=max;Invalidate();}}
    public int Value{get{return val;}set{int v=Math.Max(min,Math.Min(max,value));if(v==val)return;val=v;Invalidate();var h=ValueChanged;if(h!=null)h(this,EventArgs.Empty);}}
    PointF Knob(){int x0=10,x1=Math.Max(x0+1,Width-10);return new PointF(x0+(x1-x0)*(max>min?(float)(val-min)/(max-min):0f),Height/2f);}
    void FromX(int x){int x0=10,x1=Math.Max(x0+1,Width-10);float t=Math.Max(0f,Math.Min(1f,(float)(x-x0)/(x1-x0)));Value=min+(int)Math.Round(t*(max-min));}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.Clear(Parent==null?Theme.CardBg:Parent.BackColor);
        int x0=10,x1=Width-10,y=Height/2;PointF k=Knob();
        using(var p=Ui.RoundRect(new Rectangle(x0,y-2,x1-x0,4),2))using(var b=new SolidBrush(Theme.ControlBg))e.Graphics.FillPath(b,p);
        int fw=(int)Math.Max(0,k.X-x0);if(fw>0){using(var p=Ui.RoundRect(new Rectangle(x0,y-2,fw,4),2))using(var b=new SolidBrush(Theme.Accent))e.Graphics.FillPath(b,p);}
        using(var b=new SolidBrush(Theme.CardBg))e.Graphics.FillEllipse(b,k.X-10,k.Y-10,20,20);
        using(var b=new SolidBrush(Color.White))e.Graphics.FillEllipse(b,k.X-9,k.Y-9,18,18);
        using(var pen=new Pen(Theme.Border,1f))e.Graphics.DrawEllipse(pen,k.X-9,k.Y-9,18,18);
    }
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left)return;Focus();dragging=true;Capture=true;PointF k=Knob();if(Math.Abs(e.X-k.X)>12)FromX(e.X);}
    protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(dragging)FromX(e.X);}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(dragging){dragging=false;Capture=false;}}
    protected override bool IsInputKey(Keys keyData){if(keyData==Keys.Left||keyData==Keys.Right||keyData==Keys.Up||keyData==Keys.Down)return true;return base.IsInputKey(keyData);}
    protected override void OnKeyDown(KeyEventArgs e){
        int step=Math.Max(1,(max-min)/100);if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Down){Value=val-step;e.Handled=true;}else if(e.KeyCode==Keys.Right||e.KeyCode==Keys.Up){Value=val+step;e.Handled=true;}else if(e.KeyCode==Keys.PageDown){Value=val-Math.Max(step,16);e.Handled=true;}else if(e.KeyCode==Keys.PageUp){Value=val+Math.Max(step,16);e.Handled=true;}
        base.OnKeyDown(e);
    }
}
// Theme-painted numeric stepper replacing native NumericUpDown (which stays light in dark mode).
internal sealed class IosStepper : Control {
    decimal min=0,max=100,val=0,inc=1;int decimals=0;int zone;
    public event EventHandler ValueChanged;
    public IosStepper(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.Selectable,true);Height=30;Width=70;Font=Ui.F(10);TabStop=true;}
    public decimal Minimum{get{return min;}set{min=value;if(val<min)Value=min;Invalidate();}}
    public decimal Maximum{get{return max;}set{max=value;if(val>max)Value=max;Invalidate();}}
    public int DecimalPlaces{get{return decimals;}set{decimals=value;Invalidate();}}
    public decimal Increment{get{return inc;}set{inc=value;}}
    public decimal Value{get{return val;}set{decimal v=value;if(v<min)v=min;if(v>max)v=max;if(v==val)return;val=v;Invalidate();var h=ValueChanged;if(h!=null)h(this,EventArgs.Empty);}}
    int ZoneAt(int x,int y){return x>=Width-22?(y<Height/2?1:2):0;}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color parent=Parent==null?Theme.CardBg:Parent.BackColor;e.Graphics.Clear(parent);
        var r=new Rectangle(0,0,Width-1,Height-1);using(var p=Ui.RoundRect(r,8))using(var b=new SolidBrush(Theme.InputBg))e.Graphics.FillPath(b,p);
        using(var pen=new Pen(Theme.Border,1f))using(var p=Ui.RoundRect(r,8))e.Graphics.DrawPath(pen,p);
        Color fg=Enabled?Theme.Text:Theme.Muted;string text=val.ToString("F"+decimals,CultureInfo.InvariantCulture);
        TextRenderer.DrawText(e.Graphics,text,Font,new Rectangle(9,0,Math.Max(0,Width-30),Height),fg,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);
        Color up=zone==1&&Enabled?Theme.Accent:Theme.Muted;Color dn=zone==2&&Enabled?Theme.Accent:Theme.Muted;
        using(var bu=new SolidBrush(up))using(var bd=new SolidBrush(dn)){float cx=Width-11;e.Graphics.FillPolygon(bu,new[]{new PointF(cx-4,Height/2f-3),new PointF(cx+4,Height/2f-3),new PointF(cx,Height/2f-9)});e.Graphics.FillPolygon(bd,new[]{new PointF(cx-4,Height/2f+3),new PointF(cx+4,Height/2f+3),new PointF(cx,Height/2f+9)});}
    }
    protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(!Enabled)return;int z=ZoneAt(e.X,e.Y);if(z!=zone){zone=z;Invalidate();}}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);if(zone!=0){zone=0;Invalidate();}}
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(!Enabled||e.Button!=MouseButtons.Left)return;int z=ZoneAt(e.X,e.Y);if(z==1)Value=val+inc;else if(z==2)Value=val-inc;}
    protected override void OnMouseWheel(MouseEventArgs e){base.OnMouseWheel(e);if(!Enabled)return;Value=val+(e.Delta>0?inc:-inc);}
    protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);Invalidate();}
    protected override bool IsInputKey(Keys keyData){if(keyData==Keys.Up||keyData==Keys.Down)return true;return base.IsInputKey(keyData);}
    protected override void OnKeyDown(KeyEventArgs e){if(Enabled&&e.KeyCode==Keys.Up){Value=val+inc;e.Handled=true;}else if(Enabled&&e.KeyCode==Keys.Down){Value=val-inc;e.Handled=true;}base.OnKeyDown(e);}
}
// Theme-painted vertical scrollbar replacing the native white scrollbar in dark mode.
internal sealed class IosScrollBar : Control {
    int max=0,val=0,dragOffset;bool dragging,hover;
    public event EventHandler ValueChanged;
    public IosScrollBar(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);Width=8;Cursor=Cursors.Hand;TabStop=false;}
    public int Maximum{get{return max;}set{max=Math.Max(0,value);if(val>max)val=max;Invalidate();}}
    public int Value{get{return val;}set{int v=Math.Max(0,Math.Min(max,value));if(v==val)return;val=v;Invalidate();var h=ValueChanged;if(h!=null)h(this,EventArgs.Empty);}}
    int ThumbH(){return max<=0?Height:Math.Max(28,(int)((double)Height*Height/(Height+max)));}
    int ThumbY(){int th=ThumbH();return max<=0?0:(int)((double)(Height-th)*val/max);}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color bg=Parent==null?Theme.WindowBg:Parent.BackColor;e.Graphics.Clear(bg);
        if(max<=0)return;int th=ThumbH();var r=new Rectangle((Width-6)/2,ThumbY(),6,th);int alpha=dragging?220:hover?170:110;using(var p=Ui.RoundRect(r,3))using(var b=new SolidBrush(Color.FromArgb(alpha,Theme.Muted)))e.Graphics.FillPath(b,p);
    }
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(max<=0||e.Button!=MouseButtons.Left)return;int ty=ThumbY(),th=ThumbH();dragging=true;Capture=true;dragOffset=(e.Y>=ty&&e.Y<=ty+th)?e.Y-ty:th/2;if(!(e.Y>=ty&&e.Y<=ty+th))MoveThumb(e.Y);Invalidate();}
    protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(dragging)MoveThumb(e.Y);}
    void MoveThumb(int y){int travel=Height-ThumbH();if(travel<=0)return;Value=max<=0?0:(int)Math.Round((double)(y-dragOffset)*max/travel);}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(dragging){dragging=false;Capture=false;Invalidate();}}
}
// Theme-painted ListView so headers and rows no longer show a white native band in dark mode.
internal sealed class IosListView : ListView {
    public IosListView(){
        View=View.Details;OwnerDraw=true;FullRowSelect=true;MultiSelect=false;HideSelection=false;BorderStyle=BorderStyle.None;BackColor=Theme.CardBg;ForeColor=Theme.Text;Font=Ui.F(10);DoubleBuffered=true;
    }
    public void FitColumns(){
        if(Columns.Count<3||ClientSize.Width<=0)return;int w=ClientSize.Width;int a=Math.Max(90,w*16/100),b=Math.Max(150,w*48/100),c=Math.Max(80,w-a-b-4);
        Columns[0].Width=a;Columns[1].Width=b;Columns[2].Width=c;
    }
    protected override void OnResize(EventArgs e){base.OnResize(e);FitColumns();}
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);FitColumns();}
    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e){
        using(var b=new SolidBrush(Theme.InputBg))e.Graphics.FillRectangle(b,e.Bounds);
        using(var p=new Pen(Theme.Border))e.Graphics.DrawLine(p,e.Bounds.Left,e.Bounds.Bottom-1,e.Bounds.Right,e.Bounds.Bottom-1);
        TextRenderer.DrawText(e.Graphics,e.Header.Text,Ui.F(9,FontStyle.Bold),new Rectangle(e.Bounds.X+8,e.Bounds.Y,e.Bounds.Width-12,e.Bounds.Height),Theme.Muted,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
    }
    protected override void OnDrawItem(DrawListViewItemEventArgs e){
        using(var b=new SolidBrush(e.Item.Selected?Theme.Accent:Theme.CardBg))e.Graphics.FillRectangle(b,e.Bounds);
    }
    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e){
        Color fg=e.Item.Selected?Theme.AccentText:Theme.Text;
        TextRenderer.DrawText(e.Graphics,e.SubItem.Text,Font,new Rectangle(e.Bounds.X+8,e.Bounds.Y,e.Bounds.Width-12,e.Bounds.Height),fg,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
    }
}
internal sealed class NavButton : Button {
    public bool Selected;bool hover;
    public NavButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;UseVisualStyleBackColor=false;AccessibleRole=AccessibleRole.PushButton;Cursor=Cursors.Hand;TextAlign=ContentAlignment.MiddleLeft;Padding=new Padding(12,0,0,0);Font=Ui.F(10);SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);}
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.Clear(Theme.SidebarBg);
        var r=new Rectangle(0,0,Width-1,Height-1);Color bg=Selected?Theme.NavSelectedBg:hover?Theme.NavHoverBg:Theme.SidebarBg;using(var p=Ui.RoundRect(r,10))using(var b=new SolidBrush(bg))e.Graphics.FillPath(b,p);
        TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(12,0,Width-20,Height),Selected?Theme.NavSelectedText:Theme.SidebarText,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);
    }
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override AccessibleObject CreateAccessibilityInstance(){return new ButtonAccessible(this);}
}
internal static class Ui {
    static readonly Dictionary<string,Font> fonts=new Dictionary<string,Font>();
    internal static bool Batch;
    internal static GraphicsPath RoundRect(Rectangle r,int radius){
        var p=new GraphicsPath();int d=Math.Max(1,Math.Min(radius,Math.Min(r.Width,r.Height)/2))*2;
        p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
    }
    internal static void ResumeTree(Control root){foreach(Control c in root.Controls)ResumeTree(c);root.ResumeLayout(true);}
    internal static Font F(float pt,FontStyle s=FontStyle.Regular){
        string key=pt.ToString("R",CultureInfo.InvariantCulture)+"/"+((int)s);Font f;
        if(fonts.TryGetValue(key,out f))return f;
        f=new Font(Environment.OSVersion.Platform==PlatformID.Win32NT?"Microsoft YaHei UI":"Noto Sans CJK SC",pt,s);fonts[key]=f;return f;
    }
    internal static Label Text(string s,int size=10,bool bold=false,Color? color=null){return new Label{Text=s,AutoSize=true,Font=F(size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=color??Theme.Text,Margin=new Padding(0,3,4,3),BackColor=Color.Transparent};}
    // Fixed-height status label: changing its text repaints only this label instead of relaying out the page.
    internal static Label StatusText(string s,int size=10,bool bold=false,Color? color=null){return new Label{Text=s,AutoSize=false,Height=F(size,bold?FontStyle.Bold:FontStyle.Regular).Height+8,Width=300,Font=F(size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=color??Theme.Text,Margin=new Padding(0,3,4,3),BackColor=Color.Transparent};}
    internal static Button Button(string s,Action act,bool primary=false){var b=new PillButton(s,primary);b.Margin=new Padding(0,3,8,3);if(act!=null)b.Click+=delegate{act();};return b;}
    internal static SelectBox Combo(string[] strings,int index=0,int width=185){var c=new SelectBox{Width=width,Margin=new Padding(0,4,10,4)};c.SetItems(strings);if(index>=0&&index<strings.Length)c.SelectedIndex=index;return c;}
    internal static CheckBox Check(string text,bool value){return new SwitchBox(text,value){Margin=new Padding(0,4,12,4)};}
    internal static WrapPanel Line(params Control[] controls){var f=new WrapPanel();if(Batch)f.SuspendLayout();f.Controls.AddRange(controls);return f;}
    internal static StackPanel Stack(bool card=false){var t=new StackPanel(card);if(Batch)t.SuspendLayout();return t;}
    internal static void Row(StackPanel t,Control c){t.AddRow(c);}
    internal static StackPanel Card(StackPanel body,string title,string desc=null){var c=Stack(true);Row(body,c);if(title!=null)Row(c,Text(title,13,true));if(!String.IsNullOrEmpty(desc))Row(c,Text(desc,9,false,Theme.Muted));return c;}
    internal static void Clean(Control p){Control[] old=p.Controls.Cast<Control>().ToArray();p.Controls.Clear();foreach(Control c in old)c.Dispose();}
    internal static void Modal(Form f,Form owner){f.StartPosition=FormStartPosition.CenterParent;f.ShowDialog(owner);}
    internal static void DarkTitle(Form f){try{if(f==null||!f.IsHandleCreated)return;int on=Theme.Dark?1:0;DwmSetWindowAttribute(f.Handle,20,ref on,4);}catch{}}
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
}
internal sealed class LookEditor : StackPanel {
    readonly Map m;Action change;bool bind,dragging,pending;TextBox hex;Button swatch;IosSlider alpha;IosStepper an,blur;SelectBox mat;Timer throttle;
    public LookEditor(Map look,Action changed,bool classic):base(false){
      m=look;change=changed;bind=true;BackColor=Theme.CardBg;Margin=new Padding(0);Gap=2;
      mat=Ui.Combo(Model.Materials,Math.Max(0,Array.IndexOf(Model.Acc,Json.Get<string>(m,"accent","normal"))),162);mat.Name="material";
      Ui.Row(this,Ui.Line(Ui.Text("材质"),mat));
      Color col=Model.DrawColor(Json.Get<string>(m,"color","#00000000"));
      hex=new TextBox{Text=Model.ColorText(col,col.A),Width=108,BorderStyle=BorderStyle.None,MaxLength=9,Margin=new Padding(4,8,7,2),Name="hexColor",BackColor=Theme.InputBg,ForeColor=Theme.InputText,Font=Ui.F(10)};
      swatch=Ui.Button("选颜色…",delegate{using(var d=new ColorDialog{FullOpen=true,Color=Color.FromArgb(col.R,col.G,col.B)}){Color old=Model.DrawColor((string)m["color"]);d.Color=Color.FromArgb(old.R,old.G,old.B);if(d.ShowDialog(FindForm())==DialogResult.OK){SetColor(d.Color,(int)an.Value);}}});swatch.Name="chooseColor";
      var set=Ui.Button("应用色值",delegate{try{var v=Model.DrawColor(hex.Text.Trim());SetColor(v,v.A);}catch(FormatException e){MessageBox.Show(FindForm(),e.Message,"颜色格式");}});set.Name="setHex";
      Ui.Row(this,Ui.Line(Ui.Text("颜色"),swatch,hex,set));
      alpha=new IosSlider{Minimum=0,Maximum=255,Value=col.A,Width=160,Name="alphaSlider"};
      alpha.MouseDown+=delegate{dragging=true;};alpha.MouseUp+=delegate{dragging=false;if(throttle!=null)throttle.Stop();if(pending){pending=false;NotifyNow();}};
      an=new IosStepper{Minimum=0,Maximum=255,Value=col.A,Width=72,Name="alphaValue",Margin=new Padding(0,4,5,3)};
      Ui.Row(this,Ui.Line(Ui.Text("不透明度"),alpha,an,Ui.Text("0 透明   /   255 实色",9,false,Theme.Muted)));
      blur=new IosStepper{Minimum=0,Maximum=750,DecimalPlaces=1,Increment=1,Width=82,Value=Math.Max(0,Math.Min(750,Convert.ToDecimal(m.ContainsKey("blur_radius")?m["blur_radius"]:9))),Name="blurRadius"};
      Ui.Row(this,Ui.Line(Ui.Text("模糊半径"),blur,Ui.Text("由当前材质与系统版本决定",9,false,Theme.Muted)));
      var line=Ui.Check("显示任务栏上缘细线（Win11）",Json.Get<bool>(m,"show_line",true));var peek=Ui.Check("显示桌面按钮（经典任务栏）",Json.Get<bool>(m,"show_peek",true));
      line.Name="showLine";peek.Name="showPeek";Ui.Row(this,Ui.Line(line,peek));
      line.CheckedChanged+=delegate{if(!bind){m["show_line"]=line.Checked;Notify();}};peek.CheckedChanged+=delegate{if(!bind){m["show_peek"]=peek.Checked;Notify();}};
      mat.SelectedIndexChanged+=delegate{if(!bind){m["accent"]=Model.Acc[mat.SelectedIndex];EnableMaterial();Notify();}};
      alpha.ValueChanged+=delegate{if(!bind)SetColor(Model.DrawColor((string)m["color"]),alpha.Value);};
      an.ValueChanged+=delegate{if(!bind)SetColor(Model.DrawColor((string)m["color"]),(int)an.Value);};
      blur.ValueChanged+=delegate{if(!bind){m["blur_radius"]=blur.Value;Notify();}};
      if(!m.ContainsKey("color"))m["color"]=Model.ColorText(col,col.A);
      bind=false;ApplySwatch(col);EnableMaterial();
    }
    void EnableMaterial(){bool use=mat.SelectedIndex!=0;hex.Enabled=swatch.Enabled=use;an.Enabled=alpha.Enabled=use&&mat.SelectedIndex!=1;blur.Enabled=mat.SelectedIndex==3||mat.SelectedIndex==4;}
    void ApplySwatch(Color c){swatch.BackColor=Color.FromArgb(c.R,c.G,c.B);swatch.ForeColor=c.GetBrightness()>0.60?Color.Black:Color.White;}
    void SetColor(Color c,int a){bind=true;string value=Model.ColorText(c,a);m["color"]=value;hex.Text=value;alpha.Value=a;an.Value=a;ApplySwatch(c);bind=false;Notify();}
    // Slider drags coalesce writes to settings.json and renderer notifications to ~14 per second; release commits the final value.
    void Notify(){
        if(dragging){pending=true;if(throttle==null){throttle=new Timer{Interval=70};throttle.Tick+=delegate{throttle.Stop();if(pending){pending=false;NotifyNow();}};}throttle.Stop();throttle.Start();return;}
        NotifyNow();
    }
    void NotifyNow(){if(change!=null)change();}
    protected override void Dispose(bool disposing){if(disposing&&throttle!=null){throttle.Stop();throttle.Dispose();throttle=null;}base.Dispose(disposing);}
}
internal sealed class Brand : Control {
    public Brand(){DoubleBuffered=true;ResizeRedraw=true;Width=48;Height=48;Margin=new Padding(0,0,0,8);AccessibleName="TaskbarFlow 标志";}
    protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
      using(var b=new SolidBrush(Theme.Accent))using(var b2=new SolidBrush(Theme.Dark?Color.FromArgb(10,132,255):Color.FromArgb(90,200,250))){
        using(var p=Ui.RoundRect(new Rectangle(2,4,38,7),3))e.Graphics.FillPath(b,p);
        using(var p=Ui.RoundRect(new Rectangle(2,16,25,6),3))e.Graphics.FillPath(b2,p);
        using(var p=Ui.RoundRect(new Rectangle(2,27,12,6),3))e.Graphics.FillPath(b,p);
        e.Graphics.FillEllipse(b2,32,25,9,9);
      }
    }
}
}
