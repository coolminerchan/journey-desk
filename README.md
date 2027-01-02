# 服务器已经熄灯，愿这片小小世界，仍在你硬盘里亮着。
官方关掉的是一个服务器，不是这片空间。服务器熄灯了，我们就自己接了一盏。灯不大，够照见彼此就行。

# miaomiao Journey

Windows x64 and Android clients for single-player archives and online sessions.

## Windows setup

1. Download the Windows x64 client package from [Releases](https://github.com/coolminerchan/journey-desk/releases).
2. Extract the complete package into a writable directory.
3. Run `游戏启动器.exe`, keeping `runtime` and `resources` beside it.
4. Install [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/consumer/) if it is missing.

The Windows launcher uses your existing compatible TapTap or Bilibili game installation. To update from Windows 1.2.5, open **客户端设置** and check for the signed incremental update.

## Android setup

Download all Android archive parts from [Releases](https://github.com/coolminerchan/journey-desk/releases), save them in the same directory, and verify them against `Android-SHA256SUMS.txt`. Open the `.7z.001` part in 7-Zip and extract the single APK. Install it on your device.

To upgrade Android 0.4.0 or 0.4.1, select **设置 → 从本地增量包更新** and choose the matching `.jupd` patch. From 0.4.2 onward, select **设置 → 检查在线更新** to check for signed updates. Keep your existing installation and back up your save before upgrading. For earlier patches, see the [1.2.2 release notes](docs/RELEASE-1.2.2.md). Allow 8 to 10 GB of free space for Android updates. Android 0.4.2, 0.4.3, 0.4.4, 0.4.5 and 0.4.6 can upgrade directly to 0.4.7. Open the updated launcher to let it remove verified installer copies in the background. Online patches are cleaned up automatically. Files you selected manually are kept. Complete initial Android sign-in within three minutes. If it expires, return to the launcher and start again.

## Windows usage

Select a save card to switch players. Click the illustration title on the home screen to choose from nine illustrations or use the arrows to switch. Single-player and online play remember separate selections.

Create a fresh single-player account with a starter or level 50 roster, import an existing archive, or sign in to your host’s server. Existing personal codes and PC Keys remain supported. For a personal code, open **连接与启动 → 使用原连接码或联机 Key**, paste your code, check the server address and click **保存并进入**. Select the existing installation when prompted.

Open **喵喵修改器** (Miaomiao Modifier) from either play mode for camera routes, video recording and shared furniture sets. Use the in-app flight component setup for a supported private game copy.

Single-player saves are separated by login UID. The launcher shows recent recovery points and can restore damaged save metadata from a verified snapshot for that UID. The selected save can receive history-only and social-only supplements. After a preview and backup, the single-player helper can grant coins, starstones, diamonds, capsule tokens, Meow Coins and ROTA shop currency, unlock supported emotes and actions, and supply missing pieces from its furniture list. Updating the launcher does not automatically reimport an older archive. See the [single-player guide](docs/single-player.md) and [1.2.6 release notes](docs/RELEASE-1.2.6.md).

Saved-home archives can be added to a local save's collection and visited using their owner UID. This keeps the player's own home unchanged.

Wait for saving to finish before closing the application. Existing archives and connection Keys remain private.

Updates can be checked in Client Settings. Startup checks can be disabled there. Supported versions prefer signed file deltas and reuse verified local files; a full package remains available when needed. Older updaters use one complete upgrade before incremental support becomes available. Close the running client session before updating.

## Channel screens

In Garden Plaza and ROTA Grand Stage, use current-channel chat to play a Bilibili video with `/点播 BV号`, check the screen with `/大屏`, or stop it with `/停播`. In Garden Plaza, `/传送屏幕` brings the screen in front of your character. Each public channel has its own playback. Press F8 to choose a part by title, queue a video, watch a live room, or set your local volume. The matching single-player engine is included. Multiplayer hosts need Journey Server 1.1.10 or later for live rooms and queues.

## Online play

Administrators can download the separate [miaomiao Journey Server](https://github.com/coolminerchan/journey-server). On Journey Server 1.2.5 or later, the host can enable self-registration. Open the registration page supplied by the host, create a player account and select **复制配置**. The configuration string contains the server address and port.

On Windows, use **连接与启动 → 粘贴服务器地址**. On Android, use **账号登录 → 一键粘贴服务器串**. Check the server address before entering your username and password. Copy the configuration again if the host changes the address or port. Finish saving and exit the game before switching devices.

Registration and login use HTTPS for public servers. If the host uses a direct TCP gateway for gameplay, use a trusted network. This mode does not provide WebSocket encryption or automatic reconnection.

Personal codes require Journey Server 1.2.1 or later. Keep your code private and request a replacement from the administrator if you lose it. The verified TapTap and Bilibili PC builds documented in the client guide are supported when the channel, program, resources and server compatibility profile match. Program fingerprints and signed-resource checks remain enabled.

Single-player play remains included, together with its local engine, corresponding source and dependency licenses. Shared-channel scene histories without consistent account ownership are retained as raw archive evidence, rather than promoted to personal completion states.

## Reference

`reference/server` contains a small static-resource server example. It is for reference and is not a complete session or application backend. It is not required for local use.

## Issues

Include the application version, operating system, client channel, reproduction steps, and error text. Keep archives, connection codes, Key files and raw recordings private.

## Credits
十分感谢**雪蓉水儿**、**来块薄荷塘**、**纳斯卡NASIKA**、**甜栗栗☃**对本项目的测试！

- [inori-dream/miaomiao-launcher](https://github.com/inori-dream/miaomiao-launcher) — client integration and archive utilities.
- [BanterSR/Lolo](https://github.com/BanterSR/Lolo) — local service component and protocol identifiers.
- [byzp/of-ps](https://github.com/byzp/of-ps) — protocol definitions and mappings.
- [YCLiuge/OF_SF](https://github.com/YCLiuge/OF_SF) — gameplay and server behavior reference. [OF_Contracts](https://github.com/YCLiuge/OF_Contracts) provided the table-game protocol reference.

We also acknowledge the authors of the bundled runtime, decoding, and interface dependencies. Their notices, licenses, and corresponding component source accompany the client package. The reference example is licensed separately.
