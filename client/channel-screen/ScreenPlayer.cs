using System;
using System.Diagnostics;
using System.Drawing;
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
    readonly string bv;
    readonly int part, offsetMs;
    readonly MemoryMappedFile map;
    readonly System.Threading.Mutex frameLock;
    readonly MemoryMappedViewAccessor view;
    CoreWebView2SharedBuffer shared;
    long lastFrame;
    int sequence;
    bool closing, audible;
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
    static bool Official(string address) {
        Uri u;
        return Uri.TryCreate(address,UriKind.Absolute,out u) && u.Scheme=="https" && u.Host=="player.bilibili.com" && u.IsDefaultPort && u.AbsolutePath=="/player.html" && u.UserInfo.Length==0;
    }
    ScreenPlayer(string id,int p,int offset,string name) {
        bv=id;part=p;offsetMs=offset;
        map=MemoryMappedFile.OpenExisting(name,MemoryMappedFileRights.ReadWrite);
        view=map.CreateViewAccessor(0,Capacity+64,MemoryMappedFileAccess.ReadWrite);
        frameLock=System.Threading.Mutex.OpenExisting(name+".lock");
        FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;
        StartPosition=FormStartPosition.Manual;Location=new Point(-12000,-12000);
        ClientSize=new Size(1280,720);web.Dock=DockStyle.Fill;Controls.Add(web);
        Shown+=async (s,e)=>{try{await OpenPlayer();}catch(Exception ex){Fail(ex.Message);}};
        FormClosing+=(s,e)=>{closing=true;watchdog.Stop();};
        watchdog.Tick+=(s,e)=>{if(age.ElapsedMilliseconds-lastFrame>45000)Fail("没有收到可播放画面，请检查 B 站连接或视频的站外播放权限");};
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
                core.PostSharedBufferToScript(shared,CoreWebView2SharedBufferAccess.ReadWrite,json.Serialize(new {offset=(offsetMs+age.ElapsedMilliseconds)/1000.0}));
                core.PostWebMessageAsString(audible?"audio":"mute");
            }catch(Exception ex){Fail(ex.Message);}
        };
        core.IsMuted=true;watchdog.Start();
        core.Navigate("https://player.bilibili.com/player.html?bvid="+bv+"&p="+part+"&autoplay=1&muted=1&danmaku=0&t="+((offsetMs+age.ElapsedMilliseconds)/1000));
        _=Task.Run(async ()=>{try{string line;while((line=await Console.In.ReadLineAsync())!=null){
            if(line=="quit")break;
            int channelMs;
            if(line.StartsWith("clock ",StringComparison.Ordinal) && int.TryParse(line.Substring(6),out channelMs) && channelMs>=0){
                var received=age.ElapsedMilliseconds;
                BeginInvoke(new Action(()=>{
                    if(!closing && Official(core.Source))core.PostWebMessageAsJson(json.Serialize(new {clock=(channelMs+age.ElapsedMilliseconds-received)/1000.0}));
                }));
                continue;
            }
            if(line=="audio"||line=="mute"){var on=line=="audio";BeginInvoke(new Action(()=>{
                if(closing)return;audible=on;core.IsMuted=!on;if(Official(core.Source))core.PostWebMessageAsString(on?"audio":"mute");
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
            if(f.kind=="ended"){Packet(2,"");Close();return;}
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
        int part,offset;
        if(args.Length!=4||!Regex.IsMatch(args[0],@"\ABV[0-9A-Za-z]{10}\z")||!int.TryParse(args[1],out part)||part<1||part>1000||!int.TryParse(args[2],out offset)||offset<0||!Regex.IsMatch(args[3],@"\AMiaomiaoPlaza_[0-9a-f]{32}\z"))return 2;
        Application.EnableVisualStyles();
        string profile;
        using(var window=new ScreenPlayer(args[0],part,offset,args[3])){Application.Run(window);profile=window.profile;}
        if(profile!=null)for(int n=0;n<10;n++)try{Directory.Delete(profile,true);break;}catch(IOException){System.Threading.Thread.Sleep(200);}catch(UnauthorizedAccessException){break;}
        return 0;
    }
}
