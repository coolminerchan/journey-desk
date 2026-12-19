# 1.2.3

## Added

- The Windows launcher now shows the selected save, character and weapon counts, and play controls together. Use the arrows beside the illustration title or open the gallery to choose from nine illustrations.
- Android 0.4.4 includes portrait and landscape home screens with five illustrations and eight stickers. Select the picture button to change the artwork. Both clients remember separate choices for single-player and online play.

## Fixed

- After an Android upgrade, open the updated launcher to remove verified installer copies created by Journey. It checks files in the background and keeps saves and manually selected files. Online update patches are removed after use. The launcher also clears temporary downloads left by interrupted updates.

- On Android, an expired sign-in session can now be restarted from the launcher. Complete the initial sign-in within three minutes. If the session expires, return to the launcher and start again.

## Updated

- The Windows package now includes one copy of the video encoder, losslessly compressed artwork and more compact single-player data tables. The bundled single-player engine, corresponding source and licenses are retained.

## Updating

**Windows x64** — Close the game and Miaomiao Modifier. In version 1.2.2, open **客户端设置** (Client Settings) and check for updates to install the signed incremental update. For a new installation, extract `miaomiao-Journey-1.2.3-Windows-x64.zip` into a writable directory and run `游戏启动器.exe`.

**Android 0.4.4** — Back up your save. From the official 0.4.2 or 0.4.3 release, open **设置 → 检查在线更新**. Both versions can upgrade directly.

| Installed version | Incremental download | Local update file |
| --- | ---: | --- |
| 0.4.2 | 248.11 MB | `Journey-Android-0.4.2-to-0.4.4.jupd` |
| 0.4.3 | 3.63 MB | `Journey-Android-0.4.3-to-0.4.4.jupd` |

For local installation, select **设置 → 从本地增量包更新** and choose the matching file. Keep 8 to 10 GB free while the full APK is reconstructed and installed. Confirm the update over your existing app, then open the updated launcher. Android manages its own temporary installer storage.

For a new Android installation, download all eight parts from `Miaomiao-Journey-Android-0.4.4-1.1.12.7z.001` through `.008` into one folder. Verify them against `Android-SHA256SUMS.txt` and open the first part in 7-Zip to extract the APK.

## Compatibility

Windows supports existing TapTap and Bilibili game installations and requires Microsoft Edge WebView2 Runtime. Android uses a separate update feed. Existing saves, connection codes and PC Keys remain supported. Keep one account per active session.
