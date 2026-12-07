"""Build the optional Unity screen component and its isolated WebView2 player."""
import argparse
from pathlib import Path
import subprocess
from zipfile import ZipFile

parser=argparse.ArgumentParser()
for name in ("compiler","ref6","game","webview","out"):
    parser.add_argument("--"+name,type=Path,required=True)
parser.add_argument("--qa",action="store_true")
args=parser.parse_args()
here=Path(__file__).resolve().parent
output=args.out.resolve()
media=output/"MiaomiaoBeach"
media.mkdir(parents=True,exist_ok=True)
with ZipFile(args.webview) as pkg:
    for entry in ("lib/net462/Microsoft.Web.WebView2.Core.dll","lib/net462/Microsoft.Web.WebView2.WinForms.dll","runtimes/win-x64/native/WebView2Loader.dll"):
        (media/Path(entry).name).write_bytes(pkg.read(entry))
    for entry in ("LICENSE.txt","LICENSE","LICENSE.md"):
        if entry in pkg.namelist():
            (media/"WebView2-LICENSE.txt").write_bytes(pkg.read(entry));break
subprocess.run([args.compiler,"/nologo","/target:winexe","/platform:x64","/optimize+","/deterministic+","/out:"+str(media/"BeachPlayer.exe"),"/r:"+str(media/"Microsoft.Web.WebView2.Core.dll"),"/r:"+str(media/"Microsoft.Web.WebView2.WinForms.dll"),"/resource:"+str(here/"BeachFrames.js")+",BeachFrames.js","/r:System.Windows.Forms.dll","/r:System.Drawing.dll","/r:System.Web.Extensions.dll",here/"ScreenPlayer.cs"],check=True)
bep=args.game/"BepInEx"
refs=list(args.ref6.glob("*.dll"))
for folder,names in (("core",("BepInEx.Core","BepInEx.Unity.IL2CPP","Il2CppInterop.Runtime")),("interop",("Il2Cppmscorlib","Assembly-CSharp","UnityEngine.CoreModule","UnityEngine.AssetBundleModule","UnityEngine.IMGUIModule","UnityEngine.ImageConversionModule","UnityEngine.InputLegacyModule","UnityEngine.PhysicsModule","UnityEngine.TextRenderingModule"))):
    refs.extend(bep/folder/(name+".dll") for name in names)
if args.qa:
    refs.append(bep/"interop/UnityEngine.ScreenCaptureModule.dll")
subprocess.run([args.compiler,"/nologo","/noconfig","/nostdlib+","/target:library","/langversion:latest","/deterministic+","/optimize+","/out:"+str(output/"MiaomiaoBeachScreen.dll"),*(["/define:SCREEN_QA"] if args.qa else []),*("/reference:"+str(ref) for ref in refs),here/"BeachScreen.cs"],check=True)


