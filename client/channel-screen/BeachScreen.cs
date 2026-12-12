using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Miaomiao.Beach;

[BepInPlugin("miaomiao.beach.screen", "喵喵沙滩大屏", "0.4.0")]
public sealed class BeachPlugin : BasePlugin {
    public override void Load() => AddComponent<BeachScreen>();
}

public sealed class View {
    public int Version {get;set;}
    public uint Scene {get;set;}
    public ulong Room {get;set;}
    public ulong Revision {get;set;}
    public ulong Playback {get;set;}
    public string BV {get;set;}
    public string LiveRoom {get;set;}
    public int Part {get;set;}
    public ScreenVideo[] Queue {get;set;}
    public long Now {get;set;}
    public long Started {get;set;}
    public int Yaw {get;set;}
    public float[] Position {get;set;}
    public string Error {get;set;}
}
public sealed class ScreenVideo {
    public string BV {get;set;}
    public int Part {get;set;}
}
public sealed class BeachScreen : MonoBehaviour {
    public BeachScreen(IntPtr p):base(p){}
    const string prefix="/studio tv1 ";
    const string meshName="Scene_LiveStage_Prop_LEDScreen";
    readonly ConcurrentQueue<string> messages=new();
    readonly ConcurrentQueue<(int id,string result,long stamp)> replies=new();
    readonly HttpClient http=new(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false}) {Timeout=TimeSpan.FromSeconds(4)};
    readonly byte[] secret=RandomNumberGenerator.GetBytes(32);
    Uri endpoint;
    float lastPair=-20, lastContact;
    static string Base64Url(byte[] bytes)=>Convert.ToBase64String(bytes).TrimEnd('=').Replace('+','-').Replace('/','_');
    public void Start(){
        quality=Math.Clamp(PlayerPrefs.GetInt("miaomiao.screen.quality",0),0,4);
        volume=PlayerPrefs.GetFloat("miaomiao.screen.volume",.5f);
        var root=System.Environment.GetEnvironmentVariable("MIAOMIAO_BEACH_DISPATCH");
        if(Uri.TryCreate(root,UriKind.Absolute,out var address) && string.IsNullOrEmpty(address.UserInfo) &&
           (address.Scheme=="https" || address.Scheme=="http"&&address.IsLoopback))
            endpoint=new Uri(address.AbsoluteUri.TrimEnd('/')+"/dispatch/beach/v1");
        else status="请通过支持沙滩大屏的启动器进入";
    }
    Inutan.PlayerSystem players;
    GameObject screen;
    bool fixedStage;
    readonly MeshRenderer[] stageFaces=new MeshRenderer[3];
    readonly Material[] stageMaterials=new Material[3];
    Material surface, casing;
    Mesh meshFrame, meshFace;
    Texture2D image;
    int scene=-1, serial, requestId;
    float next, requestUntil, nextMesh, lastSend;
    string pending;
    bool open, audible;
    int quality, lastQuality=-1, endRetries;
    float endNext,endUntil,qualityCheck;
    MeshRenderer faceMonitor;
    (ulong room,ulong playback,int nextPart)? endPending;
    readonly string[] qualityLabels={"自动","省电 360p","均衡 540p","清晰 720p","仅同步"};
    void RetryEnd(){
        float now=Time.realtimeSinceStartup;
        if(endPending is {} old && (view?.Room!=old.room||view.Playback!=old.playback||!HasMedia||now>endUntil)){
            if(now>endUntil&&view?.Room==old.room&&view.Playback==old.playback&&HasMedia)
                status="片尾同步超时，可手动切换下一条";
            endPending=null;
        }
        while(completedVideos.TryDequeue(out var f)){
            if(view?.Room!=f.room||view.Playback!=f.playback||!HasMedia||endPending.HasValue)continue;
            endPending=f;endRetries=0;endNext=now;endUntil=now+35f;
        }
        if(endPending is {} next&&now>=endNext&&pending==null&&requestUntil<=now&&now-lastSend>=.24f){
            Send("ended "+next.room+" "+next.playback+(next.nextPart>0?" "+next.nextPart:""));
            endNext=now+Math.Min(8,1<<Math.Min(3,endRetries++));
        }
    }
    void UpdateQuality(){
        if(lastQuality!=-1 && Time.realtimeSinceStartup<qualityCheck)return;
        qualityCheck=Time.realtimeSinceStartup+.7f;
        int active=quality==0?2:quality;
        if(!Application.isFocused)active=1;
        else if(quality==0) {
            var focus=fixedStage?stageFaces[0]:faceMonitor;
            var cam=Camera.main;
            if(focus&&cam){
                float distance=Vector3.Distance(cam.transform.position,focus.bounds.center);
                active=(!focus.isVisible||distance>48f)?1:distance<18f?3:2;
            }
        }
        if(child!=null&&active!=lastQuality){WriteControl("quality "+active);lastQuality=active;}
    }
    float volume;
    CursorLockMode previousLock;
    bool previousCursor;
    string field="", status="", key="";
    View view;
    Process child;
    MemoryMappedFile map;
    MemoryMappedViewAccessor pixels;
    Mutex frameLock;
    int seen, targetW, targetH;
    Vector3 origin;
    Quaternion originalAngle;
    readonly string helper=Path.Combine(Paths.PluginPath,"MiaomiaoBeach","BeachPlayer.exe");
    static readonly Regex bvPattern=new(@"^BV[0-9A-Za-z]{10}$");
    static readonly Regex roomPattern=new(@"\A[1-9][0-9]{0,11}\z");
    bool liveTab, showQueue;
    string partNumber="1", partsFor="", partsHint="";
    string[] partTitles=Array.Empty<string>();
    int partPage, queuePage, lookupGeneration;
    bool loadingParts;
    int directoryActive;
    readonly ConcurrentQueue<(int generation,string[] titles,string hint)> partResults=new();
    readonly ConcurrentQueue<(ulong room,ulong playback,int nextPart)> completedVideos=new();
    bool HasMedia => !string.IsNullOrEmpty(view?.BV) || !string.IsNullOrEmpty(view?.LiveRoom);
    void ClearParts(){
        lookupGeneration++;loadingParts=false;partPage=0;partTitles=Array.Empty<string>();partsFor="";partsHint="";
    }
    void Menu(bool value){
        if(value==open)return;
        if(value && field.Length==0 && HasMedia){
            liveTab=!string.IsNullOrEmpty(view.LiveRoom);
            field=liveTab?view.LiveRoom:view.BV;
            partNumber=liveTab?"1":view.Part.ToString(CultureInfo.InvariantCulture);
        }
        if(value){previousLock=Cursor.lockState;previousCursor=Cursor.visible;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        else{Cursor.lockState=previousLock;Cursor.visible=previousCursor;}
        open=value;
    }
    public void Update(){
        int active=SceneManager.GetActiveScene().handle;
        if(active!=scene){scene=active;ResetRoom();}
        while(partResults.TryDequeue(out var list)){
            if(list.generation!=lookupGeneration)continue;
            partTitles=list.titles;partsHint=list.hint;loadingParts=false;
            if(partTitles.Length>0&&int.TryParse(partNumber,out var chosen))partPage=Math.Min((partTitles.Length-1)/4,Math.Max(0,chosen-1)/4);
        }
        while(replies.TryDequeue(out var reply)){
            if(reply.id!=requestId)continue;
            requestUntil=0;
            if(reply.result=="pair"){
                if(players && Time.realtimeSinceStartup-lastPair>5){
                    lastPair=Time.realtimeSinceStartup;
                    var hash=SHA256.HashData(secret);
                    Inutan.INetworkHelper.ReqSendChatMsg(eChatChannelType.Current,players.MainPlayerID,
                        prefix+Base64Url(hash[..16]),0,0,null);
                }
                status="正在连接频道大屏";continue;
            }
            if(reply.result=="offline"){
                status="频道大屏接口暂不可用";
                if(view!=null && Time.realtimeSinceStartup-lastContact>6)ResetRoom();
                continue;
            }
            try{
                var v=JsonSerializer.Deserialize<View>(reply.result);
                if(v==null||v.Version!=1)throw new InvalidDataException();
                lastContact=Time.realtimeSinceStartup;
#if SCREEN_QA
                qaReplies++;
#endif
                Apply(v,reply.stamp);
            }catch(Exception e){status=e.Message;}
        }
        RetryEnd();
        UpdateQuality();
        if(view!=null && Input.GetKeyDown(KeyCode.F8))Menu(!open);
        if(open&&Input.GetKeyDown(KeyCode.Escape))Menu(false);
        if(!open && screen && Input.GetMouseButtonDown(0) && Camera.main) {
            RaycastHit hit;
            var ray=Camera.main.ScreenPointToRay(Input.mousePosition);
            bool hitObject=Physics.Raycast(ray,out hit,150f);
            if(fixedStage && stageFaces[0]){
                float distance;
                if(stageFaces[0].bounds.IntersectRay(ray,out distance) && distance<=150f && (!hitObject||hit.distance+1.5f>=distance))Menu(true);
            }else if(hitObject&&hit.collider&&hit.collider.transform.IsChildOf(screen.transform))Menu(true);
        }
        while(messages.TryDequeue(out string msg)){
            if(msg=="end:"+serial && view!=null){
                KeepBlankUntilNextSelection();
                if(!string.IsNullOrEmpty(view.BV)){
                    if(view.Queue?.Length>0)completedVideos.Enqueue((view.Room,view.Playback,0));
                    else if(partsFor==view.BV && partTitles.Length>0)
                        completedVideos.Enqueue((view.Room,view.Playback,view.Part<partTitles.Length?view.Part+1:0));
                    else _=FindNextPart(view);
                }
            }
            if(msg.StartsWith("error:"+serial+":")){
                status=msg.Substring(("error:"+serial+":").Length);
                KeepBlankUntilNextSelection();
            }
        }
        if(pending!=null && requestUntil<=Time.realtimeSinceStartup && Time.realtimeSinceStartup-lastSend>=.24f){
            string action=pending;pending=null;Send(action);
        }
        PresentFrame();
        if(Time.realtimeSinceStartup>=next){
            next=Time.realtimeSinceStartup+1.2f;
            if(!players || !players.MainCharacterEntity?.Unit){
                players=null;
                foreach(var p in Resources.FindObjectsOfTypeAll<Inutan.PlayerSystem>())
                    if(p&&p.gameObject.scene.IsValid()&&p.MainCharacterEntity?.Unit!=null){players=p;break;}
            }
            if(players && players.MainCharacterEntity?.Unit!=null)Send("read");
            else if(view!=null)ResetRoom();
        }
#if SCREEN_QA
        qaUpdates++;QaTick();
#endif
    }
    void Send(string cmd){
        if(!players||players.MainPlayerID<=0||endpoint==null)return;
        if(requestUntil>Time.realtimeSinceStartup||Time.realtimeSinceStartup-lastSend<.24f){
            if(cmd!="read" && pending==null)pending=cmd;
            return;
        }
        lastSend=Time.realtimeSinceStartup;
        int id=++requestId; requestUntil=Time.realtimeSinceStartup+5;
#if SCREEN_QA
        qaSends++;
#endif
        _=Fetch(id,cmd);
    }
    async Task Fetch(int id,string command){
        long sent=Stopwatch.GetTimestamp();
        try{
            using var req=new HttpRequestMessage(HttpMethod.Post,endpoint);
            req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",Base64Url(secret));
            req.Content=new StringContent(JsonSerializer.Serialize(new {op=command}),Encoding.UTF8,"application/json");
            using var res=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
            if(res.StatusCode==HttpStatusCode.Unauthorized){replies.Enqueue((id,"pair",0));return;}
            if(!res.IsSuccessStatusCode){replies.Enqueue((id,"offline",0));return;}
            await res.Content.LoadIntoBufferAsync(8192).ConfigureAwait(false);
            var body=await res.Content.ReadAsStringAsync().ConfigureAwait(false);
            replies.Enqueue((id,body,sent+(Stopwatch.GetTimestamp()-sent)/2));
        }catch(Exception){replies.Enqueue((id,"offline",0));}
    }
    static long ChannelTime(View v,long stamp)=>Math.Clamp(v.Now-v.Started+(Stopwatch.GetTimestamp()-stamp)*1000/Stopwatch.Frequency,0,int.MaxValue);
    void Apply(View v,long stamp){
        if(v.Room==0 || (v.Scene!=9999 && v.Scene!=1000)){if(view!=null)ResetRoom();status=v.Error;return;}
        if(view!=null&&view.Room!=v.Room){ResetRoom();}
        bool wasIdle=view!=null&&!HasMedia;
        view=v;
        if(string.IsNullOrEmpty(v.Error)&&!HasMedia&&!wasIdle)status="点击屏幕或按 F8 点播";
        if(!string.IsNullOrEmpty(v.Error))status=v.Error;
        if(!screen&&Time.realtimeSinceStartup>=nextMesh){
            nextMesh=Time.realtimeSinceStartup+3;
            MakeScreen();
        }
        if(!screen)return;
        if(!fixedStage && v.Position?.Length==3){
            var a=v.Position;
            screen.transform.SetPositionAndRotation(new Vector3(a[0],a[1],a[2]),Quaternion.Euler(0,v.Yaw,0));
        }else if(!fixedStage)screen.transform.SetPositionAndRotation(origin,originalAngle);
        var current=HasMedia&&quality!=4?v.Room+"/"+v.Playback:"";
        if(key!=current){StopPlayer();key=current;if(key!="")StartPlayer(v,stamp);}
        else if(child!=null && !string.IsNullOrEmpty(v.BV))WriteControl("clock "+ChannelTime(v,stamp).ToString(CultureInfo.InvariantCulture));
    }
    void MakeScreen(){
        if(view.Scene==1000){BindStageScreen();return;}
        Transform authored=null;
        foreach(var f in Resources.FindObjectsOfTypeAll<MeshFilter>()){
            if(!f||!f.gameObject.scene.isLoaded||f.name!=meshName+"_02")continue;
            var t=f.transform;
            while(t && t.name!="沙滩显示屏")t=t.parent;
            if(!t||f.transform.parent?.parent?.name!="LOD2")continue;
            var body=f.transform.parent.Find(meshName+"_01");
            if(!body)continue;
            meshFrame=body.GetComponent<MeshFilter>().sharedMesh;meshFace=f.sharedMesh;
            authored=t;
            break;
        }
        if(!authored||!meshFrame||!meshFace){status="未找到本机原版沙滩显示屏模型";return;}
        var shader=Shader.Find("Universal Render Pipeline/Unlit");
        if(!shader)shader=Shader.Find("Unlit/Texture");
        if(!shader){status="未找到大屏材质";return;}
        // Render only the two original meshes. The former scheduled-video script and
        // its audio source remain on the dormant scenery, outside the shared screen.
        screen=new GameObject("喵喵·频道沙滩大屏");
        origin=authored.position;
        originalAngle=authored.rotation;
        screen.transform.SetPositionAndRotation(origin,originalAngle);
        screen.transform.localScale=authored.lossyScale;
        casing=new Material(shader);casing.color=new Color(.21f,.23f,.26f,1);
        if(authored){
            var part=authored.Find("LODGroup/LOD2/"+meshName+"/"+meshName+"_01");
            if(part){var material=part.GetComponent<MeshRenderer>().sharedMaterial;if(material){Object.Destroy(casing);casing=new Material(material);}}
        }
        surface=new Material(shader);
        Attach(meshFrame,casing,false);Attach(meshFace,surface,true);
        SetTexture(Texture2D.blackTexture);
    }
    void BindStageScreen(){
        const string building="Scene_LiveStage_Building_MusicFestival";
        const string centralPanel="Scene_LiveStage_Building_LED_01";
        foreach(var r in Resources.FindObjectsOfTypeAll<LODGroup>()){
            if(!r || !r.gameObject.scene.isLoaded || r.gameObject.scene.name!="SceneLiveStage_MusicFestival")continue;
            var root=r.transform.parent;
            if(!root || root.name!=building)continue;
            for(int i=0;i<stageFaces.Length;i++){
                var face=r.transform.Find("LOD"+i+"/"+building+"/"+centralPanel);
                if(!face || !(stageFaces[i]=face.GetComponent<MeshRenderer>())){status="等待舞台屏面加载";return;}
            }
            var shader=Shader.Find("Universal Render Pipeline/Unlit");
            if(!shader)shader=Shader.Find("Unlit/Texture");
            if(!shader){status="未找到舞台屏幕材质";return;}
            surface=new Material(shader);
            for(int i=0;i<stageFaces.Length;i++){
                stageMaterials[i]=stageFaces[i].sharedMaterial;
                stageFaces[i].sharedMaterial=surface;
            }
            fixedStage=true;screen=root.gameObject;SetTexture(Texture2D.blackTexture);return;
        }
        status="等待罗塔大舞台主屏加载";
    }
    void Attach(Mesh m,Material mat,bool click){
        var g=new GameObject(m.name);g.transform.SetParent(screen.transform,false);
        g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterial=mat;
        if(click){faceMonitor=g.GetComponent<MeshRenderer>();var box=g.AddComponent<BoxCollider>();box.center=m.bounds.center;
            var sz=m.bounds.size;box.size=Vector3.Max(sz,new Vector3(.2f,.2f,.2f));}
    }
    void SetTexture(Texture tex){
        if(!surface)return;
        surface.mainTexture=tex;
        if(surface.HasProperty("_BaseMap"))surface.SetTexture("_BaseMap",tex);
        if(surface.HasProperty("_MainTex"))surface.SetTexture("_MainTex",tex);
    }
    void StartPlayer(View v,long stamp){
        bool live=!string.IsNullOrEmpty(v.LiveRoom);
        if(!(live?roomPattern.IsMatch(v.LiveRoom):bvPattern.IsMatch(v.BV??""))||!File.Exists(helper)){status="缺少播放组件或视频编号无效";return;}
        var start=new ProcessStartInfo(helper){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardInput=true,WorkingDirectory=Path.GetDirectoryName(helper)};
        start.ArgumentList.Add(live?"live:"+v.LiveRoom:v.BV);start.ArgumentList.Add(live?"1":v.Part.ToString(CultureInfo.InvariantCulture));
        start.ArgumentList.Add(ChannelTime(v,stamp).ToString(CultureInfo.InvariantCulture));
        try{
            var name="MiaomiaoPlaza_"+Guid.NewGuid().ToString("N");
            map=MemoryMappedFile.CreateNew(name,64+1280*720*4);
            pixels=map.CreateViewAccessor(0,0,MemoryMappedFileAccess.Read);
            frameLock=new Mutex(false,name+".lock");seen=0;
            start.ArgumentList.Add(name);
            child=Process.Start(start);var process=child;int token=serial;
            status="正在打开 B 站播放器";lastQuality=-1;UpdateQuality();if(audible)Audio();
            Task.Run(()=>{
                try{using var r=new BinaryReader(process.StandardOutput.BaseStream);
                    while(true){int kind=r.ReadByte();int len=r.ReadInt32();
                        if(len<0||len>8192)throw new InvalidDataException();var buf=r.ReadBytes(len);if(buf.Length!=len)break;
                        if(kind==2){messages.Enqueue("end:"+token);break;}
                        if(kind==3){messages.Enqueue("error:"+token+":"+Encoding.UTF8.GetString(buf));break;}
                    }
                }catch(Exception e){messages.Enqueue("error:"+token+":"+e.Message);}
                finally{try{process.WaitForExit(1500);}catch{}}
            });
        }catch(Exception e){StopPlayer();status=e.Message;}
    }
    void PresentFrame(){
        if(pixels==null || !surface || pixels.ReadInt32(0)==seen)return;
        bool locked;
        try{locked=frameLock.WaitOne(0);}catch(AbandonedMutexException){frameLock.ReleaseMutex();StopPlayer();status="播放器连接中断";return;}
        if(!locked)return;
        try{
            int version=pixels.ReadInt32(0),w=pixels.ReadInt32(4),h=pixels.ReadInt32(8);
            if(version==seen || w<1||w>1280||h<1||h>720)return;
            if(!image || w!=targetW || h!=targetH){
                if(image)Object.Destroy(image);
                image=new Texture2D(w,h,TextureFormat.RGBA32,false);
                targetW=w;targetH=h;
                image.wrapMode=TextureWrapMode.Clamp;image.filterMode=FilterMode.Bilinear;
            }
            image.LoadRawTextureData(IntPtr.Add(pixels.SafeMemoryMappedViewHandle.DangerousGetHandle(),64),w*h*4);
            seen=version;
#if SCREEN_QA
            qaMedia=pixels.ReadDouble(16);qaSrcW=pixels.ReadInt32(24);qaSrcH=pixels.ReadInt32(28);
#endif
        }finally{frameLock.ReleaseMutex();}
        image.Apply(false,false);
        if(surface.mainTexture!=image)SetTexture(image);
        status="正在同频道播放";
#if SCREEN_QA
        qaFrames++;
#endif
    }
    void Audio()=>WriteControl("volume "+(audible?volume:0).ToString(CultureInfo.InvariantCulture));
    void WriteControl(string command){try{if(child!=null&&!child.HasExited){child.StandardInput.WriteLine(command);child.StandardInput.Flush();}}catch(IOException){}}
    void KeepBlankUntilNextSelection(){
        var selection=key;
        StopPlayer();
        key=selection;
    }
    void StopPlayer(){
        serial++;key="";
        pixels?.Dispose();pixels=null;map?.Dispose();map=null;frameLock?.Dispose();frameLock=null;
        var old=child;child=null;
        if(old!=null)Task.Run(()=>{try{old.StandardInput.Close();if(!old.WaitForExit(3500))old.Kill();}catch(InvalidOperationException){}finally{old.Dispose();}});
        SetTexture(Texture2D.blackTexture);
    }
    void ResetRoom(){
        endPending=null;completedVideos.Clear();Menu(false);ClearParts();field="";partNumber="1";liveTab=false;showQueue=false;queuePage=0;++requestId;requestUntil=0;pending=null;StopPlayer();view=null;nextMesh=0;
        if(fixedStage){
            for(int i=0;i<stageFaces.Length;i++){
                if(stageFaces[i] && stageFaces[i].sharedMaterial==surface)stageFaces[i].sharedMaterial=stageMaterials[i];
                stageFaces[i]=null;stageMaterials[i]=null;
            }
        }else if(screen)Object.Destroy(screen);
        fixedStage=false;
        if(surface)Object.Destroy(surface);if(casing)Object.Destroy(casing);if(image)Object.Destroy(image);
        screen=null;surface=null;casing=null;image=null;meshFrame=null;meshFace=null;
    }
    public void OnDestroy(){http.Dispose();ResetRoom();Menu(false);}
    void Act(string verb,string args=""){
        if(view!=null)Send(verb+" "+view.Room+" "+view.Revision+args);
    }
    static bool ParseVideo(string input,out string id,out int part){
        id=input.Trim();part=1;
        if(bvPattern.IsMatch(id))return true;
        if(!Uri.TryCreate(id,UriKind.Absolute,out var u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!=""||(u.Host!="www.bilibili.com"&&u.Host!="bilibili.com"))return false;
        var bits=u.AbsolutePath.TrimEnd('/').Split('/');
        if(bits.Length!=3||bits[1]!="video"||!bvPattern.IsMatch(bits[2]))return false;
        bool found=false;
        foreach(var kv in u.Query.TrimStart('?').Split('&')){
            if(!kv.StartsWith("p=",StringComparison.Ordinal))continue;
            if(found || !int.TryParse(kv.Substring(2),NumberStyles.None,CultureInfo.InvariantCulture,out part)||part<1||part>1000)return false;
            found=true;
        }
        id=bits[2];return true;
    }
    static bool ParseRoom(string input,out string room){
        room=input.Trim();if(roomPattern.IsMatch(room))return true;
        if(!Uri.TryCreate(room,UriKind.Absolute,out var u)||u.Scheme!="https"||!u.IsDefaultPort||u.Host!="live.bilibili.com"||u.UserInfo!="")return false;
        room=u.AbsolutePath;if(room.Length<2)return false;room=room.Substring(1).TrimEnd('/');return roomPattern.IsMatch(room);
    }
    async Task<string[]> ReadTitles(string bv){
        try{
            var start=new ProcessStartInfo(helper){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8,WorkingDirectory=Path.GetDirectoryName(helper)};
            start.ArgumentList.Add("--parts");start.ArgumentList.Add(bv);
            using var process=Process.Start(start);
            using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(22));
            var output=process.StandardOutput.ReadToEndAsync();
            try{await process.WaitForExitAsync(limit.Token).ConfigureAwait(false);}
            finally{if(!process.HasExited)try{process.Kill();}catch(InvalidOperationException){}}
            var parsed=JsonSerializer.Deserialize<string[]>(await output.ConfigureAwait(false));
            if(parsed==null||parsed.Length==0||parsed.Length>1000)throw new InvalidDataException();
            for(int i=0;i<parsed.Length;i++)parsed[i]=(parsed[i]??"").Replace('<','〈').Replace('>','〉');
            return parsed;
        }catch(Exception){return Array.Empty<string>();}
    }
    async Task LoadTitles(string bv,int generation){
        if(Interlocked.Exchange(ref directoryActive,1)!=0){
            partResults.Enqueue((generation,Array.Empty<string>(),"正在结束上一次读取，请稍后再试"));return;
        }
        var titles=await ReadTitles(bv);
        Interlocked.Exchange(ref directoryActive,0);
        partResults.Enqueue((generation,titles,titles.Length>0?"共 "+titles.Length+" P · 选择后点「点播」":"暂时读不到分 P 标题，可直接输入 P 号点播"));
    }
    async Task FindNextPart(View selection){
        var titles=await ReadTitles(selection.BV);
        completedVideos.Enqueue((selection.Room,selection.Playback,selection.Part<titles.Length?selection.Part+1:0));
    }
    void SelectVideo(bool enqueue=false){
        if(liveTab){
            if(ParseRoom(field,out var room))Act("live"," "+room);else status="请输入直播间号或完整直播间链接";
            return;
        }
        if(!ParseVideo(field,out var id,out _)){status="请输入 BV 号或 B 站视频完整链接";return;}
        if(!int.TryParse(partNumber,NumberStyles.None,CultureInfo.InvariantCulture,out int part)||part<1||part>1000||
           partsFor==id&&partTitles.Length>0&&part>partTitles.Length){status="分 P 编号超出范围";return;}
        Act(enqueue?"enqueue":"play"," "+id+" "+part);
    }
    void SetTab(bool live){
        if(liveTab==live)return;
        liveTab=live;ClearParts();field=live?(view?.LiveRoom??""):(view?.BV??"");
        partNumber=(!live && !string.IsNullOrEmpty(view?.BV)?view.Part:1).ToString(CultureInfo.InvariantCulture);
    }
    public void OnGUI(){
        if(!open)return;
        bool list=!showQueue&&!liveTab&&partTitles.Length>0;
        int queued=view?.Queue?.Length??0;
        bool expanded=list||showQueue;
        int bottom=expanded?536:383;
        GUI.Box(new Rect(18,78,414,bottom+10),view?.Scene==1000?"罗塔大舞台 · 固定大屏":"花园广场 · 频道大屏");
        var current=!HasMedia?"频道空闲":(!string.IsNullOrEmpty(view.LiveRoom)?"直播间 "+view.LiveRoom:view.BV+" · P"+view.Part);
        GUI.Label(new Rect(32,104,375,26),current);
        if(GUI.Toggle(new Rect(32,133,114,25),!liveTab,"视频分 P"))SetTab(false);
        if(GUI.Toggle(new Rect(156,133,112,25),liveTab,"B 站直播"))SetTab(true);
        if(GUI.Button(new Rect(307,133,100,25),showQueue?"收起队列":"队列 ("+queued+")"))showQueue=!showQueue;
        GUI.Label(new Rect(32,160,375,22),liveTab?"直播间号或 live.bilibili.com 链接":"BV 号或视频链接");
        string typed=GUI.TextField(new Rect(32,185,375,28),field,240);
        if(typed!=field){
            field=typed;ClearParts();
            if(!liveTab)partNumber=ParseVideo(typed,out _,out var p)?p.ToString(CultureInfo.InvariantCulture):"1";
        }
        if(!liveTab){
            GUI.Label(new Rect(32,221,55,24),"分 P");
            partNumber=GUI.TextField(new Rect(88,217,62,27),partNumber,4);
            if(GUI.Button(new Rect(164,217,120,28),loadingParts?"读取中…":"读取分 P 列表")&&!loadingParts){
                if(ParseVideo(field,out var bv,out _)){ClearParts();loadingParts=true;partsFor=bv;_=LoadTitles(bv,lookupGeneration);}
                else partsHint="请先输入有效的 BV 号或视频链接";
            }
        }else if(!string.IsNullOrEmpty(view?.LiveRoom)&&roomPattern.IsMatch(view.LiveRoom)&&GUI.Button(new Rect(32,217,155,28),"打开官方直播间"))
            Application.OpenURL("https://live.bilibili.com/"+view.LiveRoom);
        if(GUI.Button(new Rect(32,251,80,30),liveTab?"看直播":"点播"))SelectVideo();
        if(GUI.Button(new Rect(118,251,80,30),"停播"))Act("stop");
        if(view?.Scene==9999&&GUI.Button(new Rect(204,251,98,30),"搬到面前")&&Camera.main)Act("move"," "+((int)Camera.main.transform.eulerAngles.y%360+360)%360);
        if(GUI.Button(new Rect(307,251,100,30),audible?"本机静音":"开启声音")){audible=!audible;Audio();}
        GUI.Label(new Rect(32,284,375,26),status);
        if(!liveTab)GUI.Label(new Rect(32,310,375,24),partsHint);
        if(list){
            for(int i=0;i<4;i++){
                int ix=partPage*4+i;if(ix>=partTitles.Length)break;
                if(GUI.Button(new Rect(32,334+i*25,375,24),"P"+(ix+1)+"  "+partTitles[ix]))partNumber=(ix+1).ToString(CultureInfo.InvariantCulture);
            }
            if(GUI.Button(new Rect(32,438,70,26),"上一页"))partPage=Math.Max(0,partPage-1);
            GUI.Label(new Rect(110,440,78,24),(partPage+1)+" / "+((partTitles.Length+3)/4));
            if(GUI.Button(new Rect(191,438,70,26),"下一页"))partPage=Math.Min((partTitles.Length-1)/4,partPage+1);
        }
        if(showQueue){
            queuePage=Math.Clamp(queuePage,0,Math.Max(0,(queued-1)/4));
            for(int i=0;i<4 && queuePage*4+i<queued;i++){
                int index=queuePage*4+i;
                var queuedVideo=view.Queue[index];
                GUI.Label(new Rect(32,334+i*25,375,24),(index+1)+". "+queuedVideo.BV+" · P"+queuedVideo.Part);
            }
            if(queued>4){
                if(GUI.Button(new Rect(32,438,70,26),"上一页"))queuePage=Math.Max(0,queuePage-1);
                GUI.Label(new Rect(110,440,78,24),(queuePage+1)+" / "+((queued+3)/4));
                if(GUI.Button(new Rect(191,438,70,26),"下一页"))queuePage=Math.Min((queued-1)/4,queuePage+1);
            }
        }
        int footer=expanded?476:334;
        if(!liveTab&&GUI.Button(new Rect(32,footer,106,27),"加入队列"))SelectVideo(true);
        if(queued>0&&GUI.Button(new Rect(147,footer,111,27),"下一条 ("+queued+")"))Act("next");
        GUI.Label(new Rect(32,footer+32,375,22),queued>0?"队首 "+view.Queue[0].BV+" · P"+view.Queue[0].Part:"队列空闲");
        GUI.Label(new Rect(32,footer+58,122,26),"本机画质");
        if(GUI.Button(new Rect(147,footer+58,260,26),qualityLabels[quality]+"  ·  切换")){
            quality=(quality+1)%qualityLabels.Length;qualityCheck=0;
            PlayerPrefs.SetInt("miaomiao.screen.quality",quality);
            if(quality==4){StopPlayer();key="";status="本机不播放，保持频道同步";}
            else if(quality==0){status="正在恢复播放";Send("read");}
            UpdateQuality();
        }
        int controls=footer+91;
        GUI.Label(new Rect(147,controls,50,24),"音量");
        float nextVolume=GUI.HorizontalSlider(new Rect(194,controls+4,101,20),volume,0f,1f);
        if(Math.Abs(nextVolume-volume)>.001f){volume=nextVolume;PlayerPrefs.SetFloat("miaomiao.screen.volume",volume);Audio();}
        if(HasMedia&&GUI.Button(new Rect(32,controls,106,27),"本机重连")){
            StopPlayer();key="";status="正在重连频道大屏";Send("read");
        }
        if(GUI.Button(new Rect(307,controls,100,27),"关闭 · F8"))Menu(false);
    }
#if SCREEN_QA
    double qaMedia; int qaUpdates,qaFrames,qaSrcW,qaSrcH,qaSends,qaReplies; float qaNext;
    bool qaFrameView;
    public void LateUpdate(){
        if(!qaFrameView||!screen||!Camera.main)return;
        if(fixedStage){
            // Fixed spectator seat, independent of which renderer the plugin selected.
            var seat=new Vector3(-7f,18.2f,0f);
            Camera.main.transform.SetPositionAndRotation(seat,Quaternion.LookRotation(new Vector3(24f,23f,0f)-seat,Vector3.up));
            return;
        }
        var face=screen.transform.Find(meshName+"_02");
        var center=face.GetComponent<MeshRenderer>().bounds.center;
        var normal=-face.right;
        Camera.main.transform.SetPositionAndRotation(center+normal*7f,Quaternion.LookRotation(-normal,Vector3.up));
    }
    void QaTick(){
        if(Time.realtimeSinceStartup<qaNext)return;qaNext=Time.realtimeSinceStartup+1;
        var dir=System.Environment.GetEnvironmentVariable("MIAOMIAO_BEACH_QA");
        if(string.IsNullOrEmpty(dir)||!Directory.Exists(dir))return;
        var path=Path.Combine(dir,"state.json");var pos=screen?screen.transform.position:Vector3.zero;
        var state=new{at=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),scene=SceneManager.GetActiveScene().name,room=view?.Room,revision=view?.Revision,play=view?.Playback,bv=view?.BV,live=view?.LiveRoom,part=view?.Part,partCount=partTitles.Length,chosen=partNumber,screen=(bool)screen,x=pos.x,y=pos.y,z=pos.z,updates=qaUpdates,produced=seen,frames=qaFrames,width=targetW,height=targetH,sourceWidth=qaSrcW,sourceHeight=qaSrcH,media=qaMedia,applied=surface&&image&&surface.mainTexture==image,black=surface&&surface.mainTexture==Texture2D.blackTexture,actor=players?.MainPlayerID,sends=qaSends,replies=qaReplies,status};
        File.WriteAllText(path+".tmp",JsonSerializer.Serialize(state));File.Move(path+".tmp",path,true);
        var cmd=Path.Combine(dir,"action.txt");if(view==null||Time.realtimeSinceStartup<requestUntil||!File.Exists(cmd))return;
        string op=File.ReadAllText(cmd).Trim();File.Delete(cmd);
        if(fixedStage && (op=="poster" || op=="video-face")){
            for(int i=0;i<stageFaces.Length;i++)stageFaces[i].sharedMaterial=op=="poster"?stageMaterials[i]:surface;
            return;
        }
        if(qaFrameView && (op=="shot-original"||op=="shot-idle"||op=="shot-play1"||op=="shot-play2"||op=="shot-stop")){
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,op+".png"));return;
        }
        if(op=="stage" || op=="plaza"){Inutan.IScenesManagerSystem.SwitchSceneCommon(op=="stage"?1000:9999,Vector3.zero,Vector3.zero);return;}
        if(op.StartsWith("chat ")){Inutan.INetworkHelper.ReqSendChatMsg(eChatChannelType.Current,players.MainPlayerID,op.Substring(5),0,0,null);return;}
        if(op=="parts"){SetTab(false);field="BV1CAxaeHEeH";ClearParts();loadingParts=true;partsFor=field;_=LoadTitles(field,lookupGeneration);return;}
        if(op=="choose-second"&&partTitles.Length>=2){partNumber="2";SelectVideo();return;}
        if(op=="complete"&&!string.IsNullOrEmpty(view.BV)){messages.Enqueue("end:"+serial);return;}
        if(op=="play"){field="BV1B7411m7LV";SelectVideo();}else if(op=="move")Act("move"," 90");else if(op=="stop")Act("stop");else if(op=="frame")qaFrameView=true;
    }
#endif
}
