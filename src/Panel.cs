using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
namespace TaskbarFlow {
internal sealed class MainPanel : Form {
    readonly Host h;TableLayoutPanel frame,nav,right;Panel viewport,navGap,navSpacer,activePage;IosScrollBar vscroll;StackPanel header;Brand brand;Label heroTitle,heroCaption,railStatus,brandLabel,sideCaption,versionLabel;Button quickTheme;Button[] navButtons=new Button[5];readonly StackPanel[] pageViews=new StackPanel[5];
    readonly string[] pages={"概览","智能显隐","外观场景","窗口规则","设置与诊断"};readonly string[] captions={"查看两项任务栏服务的状态，或从这里直接调整。","决定何时让出屏幕空间，何时保留任务栏。","针对桌面、窗口和系统面板分别指定材质与颜色。","为特定程序覆盖场景外观，或从窗口判断中排除。","登录启动、组件修复，以及设置文件。"};
    readonly List<Label> visLabels=new List<Label>(),appLabels=new List<Label>(),detailLabels=new List<Label>(),modeLabels=new List<Label>(),previewLabels=new List<Label>(),noticeLabels=new List<Label>();
    readonly List<Button> repairButtons=new List<Button>();
    int page=0,shownPage=-1,scene=0,ruleGroup=0; ListView ruleList; SelectBox mode; bool syncing;
    internal static string LastTiming="";
    internal MainPanel(Host host){
        h=host;Name="TaskbarFlow";Text="TaskbarFlow · 任务栏控制中心";Icon=Program.Logo();AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
        DoubleBuffered=true;ResizeRedraw=true;
        Font=Ui.F(10);BackColor=Theme.WindowBg;ForeColor=Theme.Text;MinimumSize=new Size(690,500);Size=new Size(940,710);StartPosition=FormStartPosition.CenterScreen;
        frame=new BufferedTable{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(0),Margin=new Padding(0),BackColor=Theme.WindowBg};frame.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,187));frame.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));frame.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(frame);
        nav=new BufferedTable{Dock=DockStyle.Fill,BackColor=Theme.SidebarBg,Padding=new Padding(12,22,12,16),Margin=new Padding(0),ColumnCount=1};nav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));frame.Controls.Add(nav,0,0);
        brand=new Brand{BackColor=Theme.SidebarBg};N(brand);brandLabel=Ui.Text("TaskbarFlow",16,true,Theme.SidebarText);N(brandLabel);sideCaption=Ui.Text("任务栏控制中心",9,false,Theme.SidebarMuted);N(sideCaption);
        navGap=new Panel{Height=18,Margin=new Padding(0),BackColor=Theme.SidebarBg};N(navGap);
        for(int i=0;i<pages.Length;i++){int ix=i;var b=new NavButton{Text=pages[i],AccessibleName=pages[i],Name="nav"+i,Dock=DockStyle.Fill,Height=40,Margin=new Padding(0,2,0,2)};b.Click+=delegate{Navigate(ix);};navButtons[i]=b;N(b);}
        int spacer=nav.RowCount++;nav.RowStyles.Add(new RowStyle(SizeType.Percent,100));navSpacer=new Panel{Height=0,Margin=new Padding(0),BackColor=Theme.SidebarBg};nav.Controls.Add(navSpacer,0,spacer);
        quickTheme=Ui.Button("切换深色 / 浅色",delegate{h.ToggleTheme();},false);quickTheme.Name="quickTheme";quickTheme.Dock=DockStyle.Fill;quickTheme.Height=34;quickTheme.Margin=new Padding(0,4,0,8);N(quickTheme);
        railStatus=Ui.Text("●  本地运行",9,false,Theme.Success);N(railStatus);versionLabel=Ui.Text("1.0.2   /   x64",8,false,Theme.SidebarMuted);N(versionLabel);
        right=new BufferedTable{RowCount=2,ColumnCount=1,Dock=DockStyle.Fill,Padding=new Padding(18,16,16,6),Margin=new Padding(0),BackColor=Theme.WindowBg};right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));right.RowStyles.Add(new RowStyle(SizeType.AutoSize));right.RowStyles.Add(new RowStyle(SizeType.Percent,100));frame.Controls.Add(right,1,0);
        header=Ui.Stack();header.BackColor=Theme.WindowBg;header.Dock=DockStyle.Fill;header.LockHeight=true;header.Height=72;heroTitle=Ui.Text("",22,true,Theme.Text);heroCaption=Ui.Text("",10,false,Theme.Muted);Ui.Row(header,heroTitle);Ui.Row(header,heroCaption);header.Margin=new Padding(0,0,0,10);right.Controls.Add(header,0,0);
        viewport=new BufferedPanel{Dock=DockStyle.Fill,Margin=new Padding(0),BackColor=Theme.WindowBg,Padding=new Padding(0,0,12,0)};right.Controls.Add(viewport,0,1);
        vscroll=new IosScrollBar{Visible=false};viewport.Controls.Add(vscroll);vscroll.ValueChanged+=delegate{PositionActive();};
        viewport.Resize+=delegate{LayoutViewport();};viewport.MouseWheel+=delegate(object s,MouseEventArgs e){ScrollBy(e.Delta>0?-64:64);};
        FormClosing+=delegate(object s,FormClosingEventArgs e){if(!h.Closing&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}else if(!h.Closing){h.Finish();}};
        ShowPage();vscroll.BringToFront();
    }
    protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.DarkTitle(this);}
    protected override void OnShown(EventArgs e){base.OnShown(e);Ui.DarkTitle(this);}
    void N(Control c){int i=nav.RowCount++;nav.RowStyles.Add(new RowStyle(SizeType.AutoSize));nav.Controls.Add(c,0,i);}
    internal void Navigate(int i){page=i;ShowPage();}
    internal void Rebuild(){if(IsDisposed)return;for(int i=0;i<pageViews.Length;i++)InvalidatePage(i);ShowPage();}
    void InvalidatePage(int i){if(pageViews[i]!=null){if(activePage==pageViews[i])activePage=null;viewport.Controls.Remove(pageViews[i]);pageViews[i].Dispose();pageViews[i]=null;}Prune();}
    void Prune(){
        visLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});appLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});detailLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});
        modeLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});previewLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});noticeLabels.RemoveAll(delegate(Label l){return l.IsDisposed;});
        repairButtons.RemoveAll(delegate(Button b){return b.IsDisposed;});
    }
    int ContentWidth(){return Math.Max(200,viewport.ClientSize.Width-viewport.Padding.Right);}
    void LayoutViewport(){
        int vw=viewport.ClientSize.Width,vh=viewport.ClientSize.Height;vscroll.Bounds=new Rectangle(Math.Max(0,vw-9),3,8,Math.Max(0,vh-6));
        if(activePage!=null){int w=ContentWidth();if(activePage.Width!=w){activePage.Width=w;activePage.PerformLayout();}}
        UpdateScroll();
    }
    void PositionActive(){if(activePage!=null)activePage.Location=new Point(0,-vscroll.Value);}
    void UpdateScroll(){
        int vw=viewport.ClientSize.Width,vh0=viewport.ClientSize.Height;var want=new Rectangle(Math.Max(0,vw-9),3,8,Math.Max(0,vh0-6));if(vscroll.Bounds!=want)vscroll.Bounds=want;
        if(activePage==null){vscroll.Visible=false;return;}
        int vh=Math.Max(1,vh0),max=Math.Max(0,activePage.Height-vh);
        if(vscroll.Maximum!=max)vscroll.Maximum=max;
        if(vscroll.Visible!=(max>0))vscroll.Visible=max>0;
        if(vscroll.Value>max)vscroll.Value=max;
        PositionActive();
    }
    void ScrollBy(int dy){if(!vscroll.Visible)return;int v=Math.Max(0,Math.Min(vscroll.Maximum,vscroll.Value+dy));if(v!=vscroll.Value)vscroll.Value=v;}
    internal void ApplyTheme(){
        if(IsDisposed)return;BackColor=Theme.WindowBg;ForeColor=Theme.Text;frame.BackColor=Theme.WindowBg;nav.BackColor=Theme.SidebarBg;right.BackColor=Theme.WindowBg;viewport.BackColor=Theme.WindowBg;header.BackColor=Theme.WindowBg;
        brand.BackColor=Theme.SidebarBg;navGap.BackColor=Theme.SidebarBg;navSpacer.BackColor=Theme.SidebarBg;brandLabel.ForeColor=Theme.SidebarText;sideCaption.ForeColor=Theme.SidebarMuted;versionLabel.ForeColor=Theme.SidebarMuted;railStatus.ForeColor=Theme.Success;heroTitle.ForeColor=Theme.Text;heroCaption.ForeColor=Theme.Muted;
        for(int i=0;i<navButtons.Length;i++)navButtons[i].Invalidate();quickTheme.Invalidate();Ui.DarkTitle(this);Rebuild();
    }
    StackPanel CreatePage(int idx){
        var pv=Ui.Stack();pv.Name="page"+idx;pv.Dock=DockStyle.None;pv.Width=ContentWidth();pv.Location=new Point(0,0);pv.Visible=false;pageViews[idx]=pv;viewport.Controls.Add(pv);
        Ui.Batch=true;try{BuildPage(idx,pv);}finally{Ui.Batch=false;Ui.ResumeTree(pv);}
        pv.MouseWheel+=delegate(object s,MouseEventArgs e){ScrollBy(e.Delta>0?-64:64);};
        pv.Layout+=delegate{if(pv==activePage&&!IsDisposed)UpdateScroll();};
        return pv;
    }
    // Build one not-yet-built page in the background so the first click on every tab is already cached.
    internal bool PrewarmNext(){
        if(IsDisposed)return false;
        for(int i=0;i<pageViews.Length;i++){
            if(pageViews[i]!=null||i==page)continue;
            CreatePage(i).PerformLayout();return true;
        }
        return false;
    }
    // Pages are built once and then shown/hidden; switching no longer recreates the control tree or the native scrollbar.
    void ShowPage(){
        if(IsDisposed)return;
        if(shownPage==page&&pageViews[page]!=null&&activePage==pageViews[page]){RefreshStatus();return;}
        shownPage=page;var sw=Stopwatch.StartNew();
        for(int i=0;i<navButtons.Length;i++){var b=(NavButton)navButtons[i];b.Selected=i==page;b.Invalidate();}
        heroTitle.Text=pages[page];heroCaption.Text=captions[page];
        long t1=sw.ElapsedTicks;
        if(activePage!=null&&activePage!=pageViews[page]&&activePage.Visible)activePage.Visible=false;
        long t2=sw.ElapsedTicks;
        StackPanel pv=pageViews[page];if(pv==null)pv=CreatePage(page);
        long t3=sw.ElapsedTicks;
        activePage=pv;int w=ContentWidth();
        if(pv.Width!=w){pv.Width=w;pv.PerformLayout();}
        if(!pv.Visible)pv.Visible=true;
        pv.PerformLayout();
        vscroll.Value=0;PositionActive();UpdateScroll();RefreshStatus();
        long t4=sw.ElapsedTicks;double f=1000.0/Stopwatch.Frequency;
        LastTiming=String.Format("page{0}: prep={1:F1} hide={2:F1} build={3:F1} show={4:F1} ms",page,(t1)*f,(t2-t1)*f,(t3-t2)*f,(t4-t3)*f);
    }
    void BuildPage(int idx,StackPanel body){
        if(idx==0)Overview(body);else if(idx==1)Visibility(body);else if(idx==2)Appearance(body);else if(idx==3)Rules(body);else Settings(body);
        var notice=Ui.Text("",9,false,Theme.Notice);noticeLabels.Add(notice);Ui.Row(body,notice);
    }
    Button Act(string id,string text,Action action,bool primary=false){Button b=Ui.Button(text,delegate{try{action();}catch(Exception e){h.Report(e);}},primary);b.Name=id;return b;}
    Button RepairButton(string id){var b=Act(id,"修复透明（重启资源管理器）",h.AskRepair,true);b.Visible=false;repairButtons.Add(b);return b;}
    void Overview(StackPanel body){
        var c=Ui.Card(body,"任务栏现在怎么样？");var overviewMode=Ui.StatusText("",13,true,Theme.Accent);modeLabels.Add(overviewMode);Ui.Row(c,overviewMode);
        var visStatus=Ui.StatusText("",10,false,Theme.Muted);visLabels.Add(visStatus);Ui.Row(c,visStatus);
        Ui.Row(c,Ui.Line(Act("quickVisibility","调整显隐",delegate{Navigate(1);},true),Act("quickToggle","切换显示 / 自动隐藏",h.Toggle)));
        var a=Ui.Card(body,"外观服务");var appStatus=Ui.StatusText("",13,true,Theme.Accent);appLabels.Add(appStatus);Ui.Row(a,appStatus);
        var runDetail=Ui.Text("",9,false,Theme.Muted);detailLabels.Add(runDetail);Ui.Row(a,runDetail);
        Ui.Row(a,Ui.Line(Act("quickAppearance","配置外观",delegate{Navigate(2);},true),Act("quickHealth","查看诊断",delegate{Navigate(4);}),RepairButton("repairAppearance")));
        var help=Ui.Card(body,"只需要一个入口","单击托盘图标打开此窗口；双击在「始终显示」和「系统自动隐藏」间切换。关闭窗口仍在后台运行，再次双击 TaskbarFlow.exe 可以找回控制中心。");Ui.Row(help,Ui.Line(Act("hidePanel","收起窗口",Hide),Act("quit","退出应用",h.Finish)));
    }
    void Visibility(StackPanel body){
        var c=Ui.Card(body,"显隐方式","智能避让使用系统自动隐藏作为基础。前台窗口碰到任务栏时收起，桌面或未被遮挡时展开。");mode=Ui.Combo(Model.ModeNames,Array.IndexOf(Model.Modes,h.P.Mode),225);mode.Name="visibilityMode";Ui.Row(c,mode);mode.SelectedIndexChanged+=delegate{if(syncing||mode.SelectedIndex<0)return;h.Edit(delegate{h.P.Mode=Model.Modes[mode.SelectedIndex];});};
        var reduce=Ui.Check("减少反复弹出",h.P.Less);reduce.Name="reducePopups";Ui.Row(c,reduce);reduce.CheckedChanged+=delegate{h.Edit(delegate{h.P.Less=reduce.Checked;});};
        Ui.Row(c,Ui.Text("记住最近遮挡任务栏的大窗口，切到小窗口时不急着弹出；关闭、最小化或移开大窗口后恢复。指针停在任务栏时不会强行收起。",9,false,Theme.Muted));
        var compat=Ui.Check("兼容模式：直接切换 Windows 的自动隐藏开关",h.P.Compat);compat.Name="shellFallback";Ui.Row(c,compat);compat.CheckedChanged+=delegate{h.Edit(delegate{h.P.Compat=compat.Checked;});};
        Ui.Row(c,Ui.Text("若 Explorer 不响应，程序会自动切换兼容模式；也可手动启用。此模式按 Windows 规则联动所有屏幕，切换时窗口工作区可能调整。",9,false,Theme.Muted));
        var t=Ui.Card(body,"Windows 动画","此选项对应原项目的 Windows 菜单动画开关，系统菜单也会受影响。不会在启动时强行修改。");bool anim=false;try{anim=h.B.Animations;}catch{}
        var chk=Ui.Check("启用系统菜单动画",anim);chk.Name="animation";Ui.Row(t,chk);chk.CheckedChanged+=delegate{try{h.B.Animations=chk.Checked;}catch(Exception e){h.Report(e);}};
        var ecard=Ui.Card(body,"退出时怎么做");var ex=Ui.Combo(Model.ExitNames,Array.IndexOf(Model.ExitModes,h.P.OnExit),225);ex.Name="exitPolicy";Ui.Row(ecard,ex);ex.SelectedIndexChanged+=delegate{h.Edit(delegate{h.P.OnExit=Model.ExitModes[ex.SelectedIndex];},false);};
    }
    void Appearance(StackPanel body){
        var c=Ui.Card(body,"外观服务");var enable=Ui.Check("启用任务栏外观",h.P.Appearance);enable.Name="enableAppearance";Ui.Row(c,enable);enable.CheckedChanged+=delegate{h.Edit(delegate{h.P.Appearance=enable.Checked;});};
        var sel=Ui.Combo(Model.Names,scene,170);sel.Name="sceneSelector";Ui.Row(c,Ui.Line(Ui.Text("编辑场景"),sel));sel.SelectedIndexChanged+=delegate{int v=sel.SelectedIndex;if(v<0||v==scene)return;scene=v;InvalidatePage(2);ShowPage();};
        var box=Ui.Card(body,Model.Names[scene]+"样式");Map look=(Map)h.P.Engine[Model.Keys[scene]];
        if(scene>0){var on=Ui.Check("启用此场景；关掉时按其余场景判断",Json.Get<bool>(look,"enabled",false));on.Name="sceneEnabled";Ui.Row(box,on);on.CheckedChanged+=delegate{h.Edit(delegate{look["enabled"]=on.Checked;});};}
        var ed=new LookEditor(look,delegate{h.Edit(delegate{});},h.B.BuildNumber<22000);Ui.Row(box,ed);
        var pv=Act("previewScene","预览 5 秒",delegate{h.Preview(scene);},true);var cancel=Act("endPreview","结束预览",h.EndPreview);Ui.Row(box,Ui.Line(pv,cancel));var preview=Ui.Text("",9,false,Theme.Accent);previewLabels.Add(preview);Ui.Row(box,preview);
        Ui.Card(body,"场景优先级","节电 ＞ 任务视图 ＞ 开始菜单 ＞ 搜索 ＞ 最大化 ＞ 普通窗口 ＞ 桌面。普通与最大化场景还可以叠加窗口规则。模糊、上缘细线与显示桌面按钮的实际效果取决于 Windows 任务栏版本。");
    }
    sealed class RuleRef {public string Type,Key; public RuleRef(string t,string k){Type=t;Key=k;}}
    void Rules(StackPanel body){
        var card=Ui.Card(body,"规则表","进程填写带 .exe 的文件名；类名精确匹配；窗口标题按包含的片段匹配。规则需要开启相应的外观场景。");
        var group=Ui.Combo(new[]{"普通窗口规则","最大化窗口规则","忽略的窗口"},ruleGroup,210);group.Name="ruleGroup";Ui.Row(card,group);
        group.SelectedIndexChanged+=delegate{if(group.SelectedIndex>=0&&group.SelectedIndex!=ruleGroup){ruleGroup=group.SelectedIndex;InvalidatePage(3);ShowPage();}};
        var list=new IosListView{Height=175,Name="ruleList",Margin=new Padding(0,5,0,7)};ruleList=list;
        ruleList.Columns.Add("匹配方式",100);ruleList.Columns.Add("匹配内容",210);ruleList.Columns.Add("样式",135);Ui.Row(card,ruleList);
        Ui.Row(card,Ui.Line(Act("addRule","添加规则",delegate{RuleEdit(null);},true),Act("editRule","编辑",delegate{var r=Pick();if(r!=null)RuleEdit(r);}),Act("deleteRule","移除",delegate{var r=Pick();if(r!=null){h.Edit(delegate{RemoveRule(r);});LoadRules();}})));
        ruleList.DoubleClick+=delegate{var r=Pick();if(r!=null)RuleEdit(r);};LoadRules();
        Ui.Card(body,"同一个窗口匹配多条时","先查窗口类名，再查进程文件名，最后查标题。忽略只影响外观场景，不会使智能显隐失效。需要未激活时的另一组颜色，可以在规则编辑器中启用。");
    }
    RuleRef Pick(){if(ruleList.SelectedItems.Count==0)return null;return ruleList.SelectedItems[0].Tag as RuleRef;}
    Map Scope(){return ruleGroup==2?Json.Child(h.P.Engine,"ignored_windows"):Json.Child((Map)h.P.Engine[Model.Keys[ruleGroup+1]],"rules");}
    void LoadRules(){ruleList.Items.Clear();Map scope=Scope();foreach(string f in Model.Filters){object o;if(!scope.TryGetValue(f,out o))continue;
        if(ruleGroup==2){foreach(object v in (IEnumerable)o)Entry(f,(string)v,"忽略");}
        else{Map v=o as Map;if(v!=null)foreach(var p in v){var m=(Map)p.Value;int ix=Array.IndexOf(Model.Acc,Json.Get<string>(m,"accent","normal"));Entry(f,p.Key,ix>=0?Model.Materials[ix]:"");}}}}
    void Entry(string type,string key,string note){var item=new ListViewItem(new[]{Model.FilterNames[Array.IndexOf(Model.Filters,type)],key,note});item.Tag=new RuleRef(type,key);ruleList.Items.Add(item);}
    void RemoveRule(RuleRef r){Map m=Scope();if(ruleGroup==2){m[r.Type]=((IEnumerable)m[r.Type]).Cast<object>().Select(x=>(string)x).Where(x=>x!=r.Key).ToArray();}else Json.Child(m,r.Type).Remove(r.Key);}
    void RuleEdit(RuleRef old){
       Map scope=Scope();Map existing=null;if(old!=null&&ruleGroup<2)existing=(Map)Json.Child(scope,old.Type)[old.Key];
       using(var d=new RuleDialog(old==null?"process_name":old.Type,old==null?"":old.Key,existing,ruleGroup==2,h.B.BuildNumber<22000)){
          if(d.ShowDialog(this)!=DialogResult.OK)return;string t=d.Filter,k=d.Pattern;Map val=d.Value;
          bool duplicate=ruleGroup==2?(scope.ContainsKey(t)&&((IEnumerable)scope[t]).Cast<object>().Any(v=>String.Equals((string)v,k,t=="process_name"?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))):Json.Child(scope,t).Keys.Any(v=>String.Equals(v,k,t=="process_name"?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal));
          if(duplicate&&(old==null||old.Type!=t||!String.Equals(old.Key,k,t=="process_name"?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))){h.Report(new InvalidOperationException("相同条件已存在，请编辑已有规则。"));return;}
          h.Edit(delegate{if(old!=null)RemoveRule(old);if(ruleGroup==2){var ls=scope.ContainsKey(t)?((IEnumerable)scope[t]).Cast<object>().Select(x=>(string)x).ToList():new List<string>();ls.Add(k);scope[t]=ls.ToArray();}else Json.Child(scope,t)[k]=val;});LoadRules();
       }
    }
    void Settings(StackPanel body){
        var themeCard=Ui.Card(body,"外观","界面风格可以跟随 Windows，也可以固定为浅色或深色。这里只影响控制中心；任务栏本身的材质仍在「外观场景」中设置。");
        string[] themeModes={"system","light","dark"};var theme=Ui.Combo(new[]{"跟随系统","浅色","深色"},Math.Max(0,Array.IndexOf(themeModes,h.P.Theme)),170);theme.Name="themeMode";Ui.Row(themeCard,Ui.Line(Ui.Text("主题"),theme));theme.SelectedIndexChanged+=delegate{if(theme.SelectedIndex>=0)h.SetTheme(themeModes[theme.SelectedIndex]);};
        var c=Ui.Card(body,"启动与托盘","开机启动仅在你登录 Windows 后生效，只写入当前用户的启动项，不需要管理员权限。请先把整个文件夹放在长期使用的位置。");
        bool startup=false;try{startup=h.B.Startup;}catch{}var start=Ui.Check("登录 Windows 时自动启动（后台）",startup);start.Name="startup";Ui.Row(c,start);start.CheckedChanged+=delegate{try{h.B.Startup=start.Checked;}catch(Exception ex){h.Report(ex);} };
        var icon=Ui.Check("显示 TaskbarFlow 托盘图标",h.P.Tray);icon.Name="showTray";Ui.Row(c,icon);icon.CheckedChanged+=delegate{h.Edit(delegate{h.P.Tray=icon.Checked;});};
        var a=Ui.Card(body,"运行诊断");var appStatus=Ui.StatusText("",12,true,Theme.Accent);appLabels.Add(appStatus);Ui.Row(a,appStatus);var runDetail=Ui.Text("",9,false,Theme.Muted);detailLabels.Add(runDetail);Ui.Row(a,runDetail);
        Ui.Row(a,Ui.Line(Act("retryRenderer","重试外观",delegate{h.Configure(true);h.Panel.RefreshStatus();}),Act("refreshRenderer","重置动态状态",h.B.RefreshLook),Act("openRuntime","打开离线运行库",h.B.OpenDependencies),RepairButton("repairAppearanceSettings")));
        var log=Ui.Card(body,"日志与调试","默认只在本机保留必要日志。诊断快照不记录窗口标题或个人文件名。");
        var level=Ui.Combo(new[]{"跟踪","调试","信息","警告","错误","严重","关闭"},Array.IndexOf(new[]{"trace","debug","info","warn","err","critical","off"},Json.Get<string>(h.P.Engine,"verbosity","warn")),122);level.Name="logLevel";Ui.Row(log,Ui.Line(Ui.Text("组件日志级别"),level));level.SelectedIndexChanged+=delegate{if(level.SelectedIndex>=0)h.Edit(delegate{h.P.Engine["verbosity"]=new[]{"trace","debug","info","warn","err","critical","off"}[level.SelectedIndex];});};
        Ui.Row(log,Ui.Line(Act("saveStatus","保存状态快照…",Dump),Act("showLog","打开最新日志",OpenLog),Act("clearCaches","重建组件与缓存",delegate{h.Configure(true);GC.Collect();h.Panel.RefreshStatus();})));
        var f=Ui.Card(body,"设置文件","导出包含显隐、场景及规则；不迁移 Windows 的开机启动项。导入前会验证，不合格配置不覆盖原设置。也可导入原版 TranslucentTB 的 settings.json，仅迁移外观。");
        var noSave=Ui.Check("本次会话临时修改，不写入个人配置",h.SaveOff);noSave.Name="sessionOnly";Ui.Row(f,noSave);noSave.CheckedChanged+=delegate{h.SaveOff=noSave.Checked;if(!h.SaveOff)h.Edit(delegate{},false);};
        Ui.Row(f,Ui.Line(Act("export","导出…",Export),Act("import","导入…",Import),Act("advanced","高级 JSON…",Raw)));
        Ui.Row(f,Ui.Line(Act("openData","打开本地数据目录",delegate{if(!h.Test)Process.Start(new ProcessStartInfo(h.Root){UseShellExecute=true});}),Act("reset","恢复默认设置",Reset)));
        Ui.Card(body,"关于 TaskbarFlow","智能显隐与控制中心合在主程序内。Windows 11 外观使用 TranslucentTB 2026.4 的匹配版渲染组件；不会启动原 SmartTaskbar。版本、许可证和可复现构建材料见仓库的 LICENSE、docs 与 third_party 目录。");
    }
    void Dump(){using(var d=new SaveFileDialog{Filter="文本文件 (*.txt)|*.txt",FileName="TaskbarFlow-status.txt"}){if(d.ShowDialog(this)!=DialogResult.OK)return;var b=h.B;Files.Write(d.FileName,"TaskbarFlow 1.0.2 x64"+Environment.NewLine+DateTimeOffset.Now.ToString("o")+Environment.NewLine+"Windows build: "+b.BuildNumber+Environment.NewLine+"Taskbars: "+b.Bars+Environment.NewLine+"Visibility: "+b.Running+Environment.NewLine+"Renderer: "+b.Rendering+Environment.NewLine+b.RuntimeDetail+Environment.NewLine+"Login startup: "+b.Startup+Environment.NewLine+"System auto-hide: "+b.AutoHide+Environment.NewLine+"Scene preview: "+h.PreviewName+Environment.NewLine+"Theme: "+h.P.Theme+" (dark="+Theme.Dark+")"+Environment.NewLine+"Explorer restart needed: "+b.NeedsExplorerRestart+Environment.NewLine+b.SnapshotDetails()+Environment.NewLine+"Enabled external scenes: "+String.Join(", ",Model.Keys.Skip(1).Where(k=>Json.Get<bool>((Map)h.P.Engine[k],"enabled",false)).ToArray())+Environment.NewLine);}}
    void OpenLog(){string dir=Path.Combine(h.Root,"renderer-temp","TranslucentTB");if(!Directory.Exists(dir))throw new IOException("当前没有生成渲染日志；可临时提高日志级别。");var fi=new DirectoryInfo(dir).GetFiles("*.log").OrderByDescending(x=>x.LastWriteTimeUtc).FirstOrDefault();if(fi==null)throw new IOException("还没有渲染日志。");Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"notepad.exe"),(char)34+fi.FullName+(char)34){UseShellExecute=false});}
    void Export(){using(var d=new SaveFileDialog{Filter="TaskbarFlow 备份 (*.json)|*.json",FileName="TaskbarFlow-settings.json",DefaultExt="json"}){if(d.ShowDialog(this)==DialogResult.OK)Files.Write(d.FileName,Json.Pretty(h.P.Export()));}}
    void Import(){using(var d=new OpenFileDialog{Filter="TaskbarFlow 备份 (*.json)|*.json",CheckFileExists=true}){if(d.ShowDialog(this)!=DialogResult.OK)return;var p=Preferences.Import(Files.Read(d.FileName),h.P);if(MessageBox.Show(this,"用该文件替换当前外观与显隐设置？不会更改登录启动项。","导入",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;h.Edit(delegate{h.P=p;});h.ApplyThemeFromPreferences();Rebuild();}}
    void Raw(){using(var d=new JsonDialog(Json.Pretty(h.P.Engine))){if(d.ShowDialog(this)==DialogResult.OK){h.Edit(delegate{h.P.Engine=d.Value;});Rebuild();}}}
    void Reset(){if(MessageBox.Show(this,"恢复默认外观、规则与显隐设置？当前开机启动项不会改变。","TaskbarFlow",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;h.Edit(delegate{h.P=new Preferences();});h.ApplyThemeFromPreferences();Rebuild();}
    static void SetText(Label l,string s){if(l==null||l.IsDisposed)return;if(!String.Equals(l.Text,s,StringComparison.Ordinal))l.Text=s;}
    internal void RefreshStatus(){
       if(IsDisposed)return;
       string vis=h.B.Running+"   ·   检测到 "+h.B.Bars+" 条任务栏";
       for(int i=0;i<visLabels.Count;i++)SetText(visLabels[i],vis);
       string modeName=Model.ModeNames[Math.Max(0,Array.IndexOf(Model.Modes,h.P.Mode))];
       for(int i=0;i<modeLabels.Count;i++)SetText(modeLabels[i],modeName);
       string app=h.B.Rendering??"准备中";
       for(int i=0;i<appLabels.Count;i++)SetText(appLabels[i],app);
       string detail="Windows build "+h.B.BuildNumber+"   /   "+h.B.RuntimeDetail;
       for(int i=0;i<detailLabels.Count;i++)SetText(detailLabels[i],detail);
       string note=h.Notice??"";
       for(int i=0;i<noticeLabels.Count;i++)SetText(noticeLabels[i],note);
       string pv=h.PreviewIndex>=0?"正在预览「"+h.PreviewName+"」，5 秒后自动回到实际场景。":"修改自动保存；预览只临时改变任务栏，不会改写场景顺序。";
       for(int i=0;i<previewLabels.Count;i++)SetText(previewLabels[i],pv);
       bool repair=h.B.NeedsExplorerRestart;
       for(int i=0;i<repairButtons.Count;i++)if(repairButtons[i].Visible!=repair)repairButtons[i].Visible=repair;
       if(mode!=null&&!mode.IsDisposed&&!syncing){int ix=Array.IndexOf(Model.Modes,h.P.Mode);if(ix>=0&&mode.SelectedIndex!=ix){syncing=true;mode.SelectedIndex=ix;syncing=false;}}
       if(activePage!=null)UpdateScroll();
    }
}
}
