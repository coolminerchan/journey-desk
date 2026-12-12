using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

internal sealed class ScreenPlayer : Form
{
    const int Capacity = 1280*720*4;
    readonly WebView2 web = new WebView2();
    readonly BinaryWriter output = new BinaryWriter(Console.OpenStandardOutput());
    readonly Stopwatch age = Stopwatch.StartNew();
    readonly Timer watchdog = new Timer { Interval=1000 };
    readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength=2048 };
    readonly string mediaId;
    readonly bool live;
    readonly int part, offsetMs;
    readonly MemoryMappedFile map;
    readonly System.Threading.Mutex frameLock;
    readonly MemoryMappedViewAccessor view;
    CoreWebView2SharedBuffer shared;
    long lastFrame;
    int sequence;
    bool closing;
    double volume;
    int quality=2;
    string profile;
    sealed class Frame {
        public string kind {get;set;}
        public string reason {get;set;}
        public int width {get;set;}
        public int height {get;set;}
        public int sourceWidth {get;set;}
        public int sourceHeight {get;set;}
        public double at {get;set;}
    }
    [DllImport("msvcrt.dll",CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr memcpy(IntPtr dst,IntPtr src,UIntPtr size);
    protected override bool ShowWithoutActivation { get { return true; } }
    bool Official(string address) {
        Uri u;
        return Uri.TryCreate(address,UriKind.Absolute,out u) && u.Scheme=="https" && u.IsDefaultPort && u.UserInfo.Length==0 &&
            (live ? u.Host=="www.bilibili.com" && u.AbsolutePath=="/blackboard/live/live-activity-player.html"
                  : u.Host=="player.bilibili.com" && u.AbsolutePath=="/player.html");
    }
    ScreenPlayer(string id,int p,int offset,string name) {
        live=id.StartsWith("live:",StringComparison.Ordinal);
        mediaId=live?id.Substring(5):id;part=p;offsetMs=offset;
        map=MemoryMappedFile.OpenExisting(name,MemoryMappedFileRights.ReadWrite);
        view=map.CreateViewAccessor(0,Capacity+64,MemoryMappedFileAccess.ReadWrite);
        frameLock=System.Threading.Mutex.OpenExisting(name+".lock");
        FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;
        StartPosition=FormStartPosition.Manual;Location=new Point(-12000,-12000);
        ClientSize=new Size(1280,720);web.Dock=DockStyle.Fill;Controls.Add(web);
        Shown+=async (s,e)=>{try{await OpenPlayer();}catch(Exception ex){Fail(ex.Message);}};
        FormClosing+=(s,e)=>{closing=true;watchdog.Stop();};
        watchdog.Tick+=(s,e)=>{if(age.ElapsedMilliseconds-lastFrame>45000)Fail(live?"直播间暂无画面，请确认开播状态和站外播放权限":"没有收到可播放画面，请检查 B 站连接或视频的站外播放权限");};
    }
    async Task OpenPlayer() {
        profile=Path.Combine(Path.GetTempPath(),"MiaomiaoBeachPlayer",Guid.NewGuid().ToString("N"));
        // RGB frames are consumed by the game on the CPU. Software playback avoids
        // competing with Unity for the GPU and a GPU-to-CPU readback per video frame.
        var env=await CoreWebView2Environment.CreateAsync(null,profile,new CoreWebView2EnvironmentOptions("--disable-gpu --disable-accelerated-video-decode --autoplay-policy=no-user-gesture-required --disable-renderer-backgrounding --disable-background-timer-throttling --disable-backgrounding-occluded-windows"));
        await web.EnsureCoreWebView2Async(env);
        var core=web.CoreWebView2;
        core.Settings.AreDefaultContextMenusEnabled=false;core.Settings.AreDevToolsEnabled=false;
        core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=true;
        core.Settings.AreDefaultScriptDialogsEnabled=false;
        core.NewWindowRequested+=(s,e)=>e.Handled=true;
        core.PermissionRequested+=(s,e)=>e.State=CoreWebView2PermissionState.Deny;
        core.DownloadStarting+=(s,e)=>e.Cancel=true;
        core.NavigationStarting+=(s,e)=>{if(!Official(e.Uri))e.Cancel=true;};
        core.WebMessageReceived+=OnMessage;
        core.NavigationCompleted+=async (s,e)=>{
            try{
                if(!e.IsSuccess || !Official(core.Source)){Fail("B 站播放器打开失败");return;}
                using(var script=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("BeachFrames.js")))
                    await core.ExecuteScriptAsync(script.ReadToEnd());
                if(closing || !Official(core.Source))return;
                if(shared!=null)shared.Dispose();
                shared=env.CreateSharedBuffer(Capacity);
                core.PostSharedBufferToScript(shared,CoreWebView2SharedBufferAccess.ReadWrite,json.Serialize(new {live,offset=(offsetMs+age.ElapsedMilliseconds)/1000.0}));
                core.PostWebMessageAsJson(json.Serialize(new {volume,quality}));
            }catch(Exception ex){Fail(ex.Message);}
        };
        core.IsMuted=true;watchdog.Start();
        core.Navigate(live ? "https://www.bilibili.com/blackboard/live/live-activity-player.html?cid="+mediaId+"&danmaku=0&sendpanel=0&entrance=0&recommend=0"
                           : "https://player.bilibili.com/player.html?bvid="+mediaId+"&p="+part+"&autoplay=1&muted=1&danmaku=0&t="+((offsetMs+age.ElapsedMilliseconds)/1000));
        _=Task.Run(async ()=>{try{string line;while((line=await Console.In.ReadLineAsync())!=null){
            if(line=="quit")break;
            int q;
            if(line.StartsWith("quality ",StringComparison.Ordinal)&&int.TryParse(line.Substring(8),out q)&&q>=1&&q<=3){
                BeginInvoke(new Action(()=>{
                    if(closing)return;quality=q;
                    if(Official(core.Source))core.PostWebMessageAsJson(json.Serialize(new {quality}));
                }));
                continue;
            }
            int channelMs;
            if(!live && line.StartsWith("clock ",StringComparison.Ordinal) && int.TryParse(line.Substring(6),out channelMs) && channelMs>=0){
                var received=age.ElapsedMilliseconds;
                BeginInvoke(new Action(()=>{
                    if(!closing && Official(core.Source))core.PostWebMessageAsJson(json.Serialize(new {clock=(channelMs+age.ElapsedMilliseconds-received)/1000.0}));
                }));
                continue;
            }
            double level;
            if(line.StartsWith("volume ",StringComparison.Ordinal)&&double.TryParse(line.Substring(7),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out level)&&level>=0&&level<=1){BeginInvoke(new Action(()=>{
                if(closing)return;volume=level;core.IsMuted=volume==0;if(Official(core.Source))core.PostWebMessageAsJson(json.Serialize(new {volume,quality}));
            }));}
        }}finally{if(!closing&&IsHandleCreated)BeginInvoke(new Action(Close));}});
    }
    void OnMessage(object sender,CoreWebView2WebMessageReceivedEventArgs e) {
        if(closing || shared==null || !Official(e.Source))return;
        try {
            string raw=e.WebMessageAsJson;
            if(raw.Length>2048)return;
            var f=json.Deserialize<Frame>(raw);
            if(f==null)return;
            if(f.kind=="ended"){if(live)Fail("本机直播已中断，可尝试重新连接");else {Packet(2,"");Close();}return;}
            if(f.kind=="error"){Fail(f.reason=="runtime"?"请更新 WebView2 运行时":"此视频无法由官方播放器提供独立画面");return;}
            if(f.kind!="frame"||f.width<1||f.height<1||f.width>1280||f.height>720||f.sourceWidth<1||f.sourceHeight<1||double.IsNaN(f.at)||double.IsInfinity(f.at)||f.at<0)return;
            lastFrame=age.ElapsedMilliseconds;
            if(frameLock.WaitOne(0))try{
                int bytes=4*f.width*f.height;
                memcpy(IntPtr.Add(view.SafeMemoryMappedViewHandle.DangerousGetHandle(),64),shared.Buffer,(UIntPtr)bytes);
                view.Write(4,f.width);view.Write(8,f.height);view.Write(16,f.at);
                view.Write(24,f.sourceWidth);view.Write(28,f.sourceHeight);view.Write(0,++sequence);
            }finally{frameLock.ReleaseMutex();}
            web.CoreWebView2.PostWebMessageAsString("ready");
        }catch(Exception ex){Fail(ex.Message);}
    }
    void Packet(byte kind,string msg){var b=Encoding.UTF8.GetBytes(msg);output.Write(kind);output.Write(b.Length);output.Write(b);output.Flush();}
    void Fail(string reason){if(closing)return;try{Packet(3,reason);}catch(IOException){} Close();}
    protected override void Dispose(bool disposing){
        if(disposing){watchdog.Dispose();if(shared!=null)shared.Dispose();view.Dispose();map.Dispose();frameLock.Dispose();}
        base.Dispose(disposing);
    }
    [STAThread] static int Main(string[] args){
        if(args.Length==2 && args[0]=="--parts" && Regex.IsMatch(args[1],@"\ABV[0-9A-Za-z]{10}\z")){
            Application.EnableVisualStyles();
            string directoryProfile;
            using(var directory=new PartDirectory(args[1])){Application.Run(directory);directoryProfile=directory.Profile;}
            ClearProfile(directoryProfile);
            return 0;
        }
        int part,offset;
        if(args.Length!=4||!Regex.IsMatch(args[0],@"\A(?:BV[0-9A-Za-z]{10}|live:[1-9][0-9]{0,11})\z")||!int.TryParse(args[1],out part)||part<1||part>1000||!int.TryParse(args[2],out offset)||offset<0||!Regex.IsMatch(args[3],@"\AMiaomiaoPlaza_[0-9a-f]{32}\z"))return 2;
        Application.EnableVisualStyles();
        string profile;
        using(var window=new ScreenPlayer(args[0],part,offset,args[3])){Application.Run(window);profile=window.profile;}
        ClearProfile(profile);
        return 0;
    }
    static void ClearProfile(string profile){
        if(profile!=null)for(int n=0;n<10;n++)try{Directory.Delete(profile,true);break;}catch(IOException){System.Threading.Thread.Sleep(200);}catch(UnauthorizedAccessException){break;}
    }
}

// Read the public part titles from the selected official video page.
internal sealed class PartDirectory : Form {
    readonly WebView2 web=new WebView2();
    readonly string bv;
    readonly Timer deadline=new Timer{Interval=17000};
    public readonly string Profile=Path.Combine(Path.GetTempPath(),"MiaomiaoBeachPlayer",Guid.NewGuid().ToString("N"));
    public PartDirectory(string id) {
        bv=id;ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;
        StartPosition=FormStartPosition.Manual;Location=new Point(-12000,-12000);Controls.Add(web);
        deadline.Tick+=(s,e)=>Close();
        Shown+=async(s,e)=>{deadline.Start();try{await Open();}catch(Exception){if(!IsDisposed)Close();}};
    }
    bool Matches(string address){
        Uri u;return Uri.TryCreate(address,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.Host=="www.bilibili.com"&&
            u.IsDefaultPort&&u.UserInfo==""&&u.AbsolutePath.TrimEnd('/')=="/video/"+bv;
    }
    async Task Open(){
        var env=await CoreWebView2Environment.CreateAsync(null,Profile);
        await web.EnsureCoreWebView2Async(env);
        var core=web.CoreWebView2;core.IsMuted=true;
        core.Settings.AreHostObjectsAllowed=false;core.Settings.AreDevToolsEnabled=false;
        core.Settings.IsWebMessageEnabled=false;core.Settings.AreDefaultScriptDialogsEnabled=false;
        core.PermissionRequested+=(s,e)=>e.State=CoreWebView2PermissionState.Deny;
        core.NewWindowRequested+=(s,e)=>e.Handled=true;core.DownloadStarting+=(s,e)=>e.Cancel=true;
        core.NavigationStarting+=(s,e)=>{if(!Matches(e.Uri))e.Cancel=true;};
        core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.Media);
        core.WebResourceRequested+=(s,e)=>{if(e.ResourceContext==CoreWebView2WebResourceContext.Media)
            e.Response=env.CreateWebResourceResponse(null,204,"No Content","");};
        core.DOMContentLoaded+=async(s,e)=>{
            try{
                for(int attempt=0;attempt<8 && !IsDisposed && Matches(core.Source);attempt++){
                    var raw=await core.ExecuteScriptAsync(@"(()=>{const v=window.__INITIAL_STATE__?.videoData;
                        const pages=v?.pages;
                        if(v?.bvid!==location.pathname.split('/')[2] || !Array.isArray(pages) || !pages.length || pages.length>1000 ||
                           !pages.every((p,i)=>p.page===i+1 && typeof p.part==='string'))return null;
                        return pages.map(p=>p.part.slice(0,60).replace(/[\r\n]/g,' '));})()");
                    if(raw!=null && raw.StartsWith("[") && raw.Length<=400000){
                        var data=Encoding.UTF8.GetBytes(raw);
                        using(var stream=Console.OpenStandardOutput())stream.Write(data,0,data.Length);
                        break;
                    }
                    await Task.Delay(350);
                }
            }catch(Exception){}finally{if(!IsDisposed)Close();}
        };
        core.Navigate("https://www.bilibili.com/video/"+bv+"/");
    }
    protected override void Dispose(bool disposing){if(disposing)deadline.Dispose();base.Dispose(disposing);}
}
