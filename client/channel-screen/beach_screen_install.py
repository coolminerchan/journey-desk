"""Prepare the signed launcher's private Unity copy before either adapter starts the game."""
import hashlib
import json
import msvcrt
import os
from pathlib import Path
import shutil
import stat
import tempfile
from zipfile import ZipFile

FILES = (
    "MiaomiaoBeach/BeachPlayer.exe",
    "MiaomiaoBeach/Microsoft.Web.WebView2.Core.dll",
    "MiaomiaoBeach/Microsoft.Web.WebView2.WinForms.dll",
    "MiaomiaoBeach/WebView2Loader.dll",
    "MiaomiaoBeach/WebView2-LICENSE.txt",
    "MiaomiaoBeachScreen.dll",
)
LOADER_SHA = "5b63d7d0e92a2448ccd13b738ff95ff1cc1026c6d718555d4df8e6c824953ac4"
UNITY_SHA = "3cfde1613715c966cb8084087c37081ed5896871b39194d45a907a69dd7da9e5"
CORE_SHA = "bd556379b6ad83f5fdc57b768776c1138bad45eef491d18f832806d5f1ffecae"
FLIGHT_SHA = "c2664b69a4e3b3f64f05d893d5189fce88437fd603ffa857a59f505f5ec9a403"
ASSEMBLY = {"research": "2db98364241c95864781f77877523b9d2f728b22a91935fa30cdfb33a8b7f4ea",
            "bilibili": "3dd689f53d310f04fc31c1f2e95efd0fec880e05bdea67ff171009d5f5c93a8f"}
BASE_LIB = "2021.3.45.zip"
CONFIG = b"[Logging]\nUnityLogListening = false\n[Logging.Console]\nEnabled = false\n[IL2CPP]\nUnityBaseLibrariesSource = 2021.3.45.zip\n"


def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1 << 20), b""):
            h.update(block)
    return h.hexdigest()


def plain(game, path):
    if ".." in path.relative_to(game).parts:
        raise ValueError("组件位置超出运行副本。")
    current = path
    while True:
        try:
            flags = current.lstat().st_file_attributes
        except FileNotFoundError:
            flags = 0
        if flags & stat.FILE_ATTRIBUTE_REPARSE_POINT:
            raise ValueError("大屏组件安装位置含目录链接：" + current.name)
        if current == game:
            return path
        current = current.parent


def require_hash(path, expected):
    if digest(path) != expected:
        raise ValueError("大屏运行组件校验不符，请重新完整解压更新包：" + path.name)


def install_loader(game, bundled):
    archive = bundled / "bepinex793.zip"
    base_zip = bundled / BASE_LIB
    core = plain(game, game / "BepInEx/core/BepInEx.Unity.IL2CPP.dll")
    config = plain(game, game / "BepInEx/config/BepInEx.cfg")
    base = plain(game, game / "BepInEx/unity-libs" / BASE_LIB)
    if core.exists():
        require_hash(core, CORE_SHA)
    if base.exists():
        require_hash(base, UNITY_SHA)
    require_hash(archive, LOADER_SHA)
    with ZipFile(archive) as z:
        missing = []
        for info in z.infolist():
            if info.is_dir():
                continue
            target = plain(game, game / info.filename)
            if not target.exists():
                missing.append((target, info))
            elif not target.is_file():
                raise ValueError("加载器文件位置已被目录占用：" + target.name)
            elif target.stat().st_size != info.file_size and target.name not in ("changelog.txt", "doorstop_config.ini"):
                raise ValueError("运行副本的加载器文件不完整：" + target.name)
            elif target.name in ("winhttp.dll", "coreclr.dll"):
                if target.stat().st_size != info.file_size or digest(target) != hashlib.sha256(z.read(info)).hexdigest():
                    raise ValueError("运行副本已有其他加载器，请保留旧副本并通过启动器另建副本。")
        if not missing and config.is_file() and base.is_file():
            return
        require_hash(base_zip, UNITY_SHA)
        # Put the upstream bootstrap in place last. Failed setup can be retried
        # without leaving an enabled, partially installed loader.
        missing.sort(key=lambda entry: entry[0].name == "winhttp.dll")
        with tempfile.TemporaryDirectory(prefix=".plaza-loader-", dir=game) as td:
            staging = Path(td)
            files = []
            if not config.exists():
                pending = staging / "default.cfg"
                pending.write_bytes(CONFIG)
                files.append((pending, config))
            if not base.exists():
                pending = staging / BASE_LIB
                shutil.copyfile(base_zip, pending)
                files.append((pending, base))
            for i, (target, info) in enumerate(missing):
                pending = staging / str(i)
                with z.open(info) as src, pending.open("wb") as dst:
                    shutil.copyfileobj(src, dst)
                files.append((pending, target))
            moved = []
            try:
                for pending, target in files:
                    target.parent.mkdir(parents=True, exist_ok=True)
                    pending.rename(target)
                    moved.append(target)
            except OSError:
                for target in reversed(moved):
                    target.unlink(missing_ok=True)
                raise


def stage(game, endpoint):
    game = Path(game).absolute()
    kind = game.parent.name
    if game.name != "client" or game.parent.parent.name != "profiles" or kind not in ASSEMBLY:
        return False
    plain(game, game)
    if game.parent.resolve() != game.parent or game.resolve() != game:
        raise ValueError("请选择启动器创建的实际运行副本。")
    marker = (game.parent if kind == "bilibili" else game) / "client-ready.json"
    plain(marker.parent, marker)
    if not marker.is_file():
        return False
    record = json.loads(marker.read_text(encoding="utf-8-sig"))
    source = Path(record.get("source") or "")
    if not source.is_absolute() or game.resolve().is_relative_to(source.resolve()) or source.resolve().is_relative_to(game.resolve()):
        return False
    if kind == "bilibili" and record.get("assembly") != ASSEMBLY[kind] or kind == "research" and record.get("adapter") != "quicksdk-pc":
        raise ValueError("未识别的运行副本，请在启动器重新检查游戏目录。")
    if not (game / "launcher.exe").is_file():
        raise ValueError("运行副本缺少游戏程序。")
    require_hash(game / "GameAssembly.dll", ASSEMBLY[kind])
    resources = Path(__file__).parent
    media = resources / "beach-screen"
    manifest = json.loads((media / "files.json").read_bytes())
    if set(manifest) != set(FILES):
        raise ValueError("沙滩大屏组件清单不完整")
    payload = [(media / name, name, manifest[name]) for name in FILES]
    flight = resources / "modifier/runtime/components/MiaomiaoStudioFlight.dll"
    if flight.is_file():
        payload.append((flight, flight.name, FLIGHT_SHA))
    plugins = game / "BepInEx/plugins"
    lock_path = plain(game, game / ".miaomiao-component.lock")
    with lock_path.open("a+b") as lock:
        lock.seek(0)
        msvcrt.locking(lock.fileno(), msvcrt.LK_LOCK, 1)
        try:
            changes = []
            for file, name, expected in payload:
                target = plain(game, plugins / name)
                require_hash(file, expected)
                if target.is_file():
                    if digest(target) == expected or file == flight:
                        continue
                changes.append((file, target))
            install_loader(game, resources / "beach-loader")
            for file, target in changes:
                target.parent.mkdir(parents=True, exist_ok=True)
                with tempfile.NamedTemporaryFile(dir=target.parent, delete=False) as out:
                    pending = Path(out.name)
                try:
                    shutil.copyfile(file, pending)
                    os.replace(pending, target)
                finally:
                    pending.unlink(missing_ok=True)
        finally:
            lock.seek(0)
            msvcrt.locking(lock.fileno(), msvcrt.LK_UNLCK, 1)
    os.environ["MIAOMIAO_BEACH_DISPATCH"] = endpoint
    return True
