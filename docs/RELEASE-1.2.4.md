# 1.2.4

## Fixed

- Opening a single-player save now restores missing objectives in the fourth step of the seventh quest in the prologue and Chapter 1. Completed battles with a matching victory record can advance, and interrupted encounters can be started again.
- Daily commissions now appear when the feature unlocks, including on new full-access profiles.
- Unlocked portraits can now be selected and remain selected after signing in again. Character portraits use the individual character's level.
- Random chest rewards now exclude unnamed armor. New weapons use the correct level range and receive distinct random attributes when available. Starter weapons now begin at level 1.
- Restored the missing facial shading on Li in the Windows and Android clients.

## Updated

- All five frying pan rarities now use the attack progression of comparable axes. This Journey balance adjustment applies to existing frying pans without rerolling their random attributes.

## Updating

**Windows x64** — Close the game and Miaomiao Modifier. In 1.2.3, open **客户端设置** (Client Settings) and check for the signed incremental update. For a new installation, extract `miaomiao-Journey-1.2.4-Windows-x64.zip` into a writable directory and run `游戏启动器.exe`.

**Android 0.4.5** — Back up your save. From the official 0.4.2, 0.4.3 or 0.4.4 release, open **设置 → 检查在线更新**. Each version can update directly. For a local update, choose **设置 → 从本地增量包更新** and select the `.jupd` file matching your installed version.

Keep 8 to 10 GB free while Android reconstructs and installs the APK. Confirm the update over your existing installation and open the updated launcher to clear verified temporary installer files. Files selected manually are retained.

For a new Android installation, save all eight archive parts from `Miaomiao-Journey-Android-0.4.5-1.1.12.7z.001` through `.008` in one folder. Verify them against `Android-SHA256SUMS.txt` and open the first part in 7-Zip to extract the APK.

## Compatibility

- Windows requires a compatible TapTap or Bilibili game installation and Microsoft Edge WebView2 Runtime. The launcher derives the updated game data from the verified files on your computer.
- Existing saves, connection codes and PC Keys remain supported. Previously acquired armor and existing weapon levels are preserved. If a quest has no recorded victory, retry the restored encounter.
- For the corresponding online fixes, update the host to Journey Server 1.2.3. Use a separate account for each concurrent session.

The single-player engine, corresponding source code, license notices and acknowledgments are included with the clients.
