# 1.2.2

## Added

- Android 0.4.2 adds **检查在线更新** (Check for Updates) in Settings. It verifies the signed release information and downloads a matching patch when one is available. Android asks you to confirm installation.
- In Android single-player mode, open **喵 → 菱石装扮** to exchange diamonds for eight outfits and accessories. This menu displays the local diamond price even when the original shop shows a cash price. No real payment is involved.

## Fixed

- Featured poster banners now use the selected banner's SSR pool. Duplicate posters and explorers award the corresponding Stardust or Star Sand bonuses on new draws.
- The map refreshes quest markers as objectives change, including the fourth objective of Chapter 1, Quest 7. Eligible dungeon entrances and scenic points appear as areas and quests unlock.
- Android adjusts hair shadows and corrects bone bindings on affected outfits.
- The minimap ignores input with invalid screen coordinates while its view is opening.
- Ordinary exploration chests can drop armor alongside weapons. Two academy chests now use a local armor reward.
- The general store sells **空手** (Unarmed) for 500 coins once per save.

## Updating

**Windows x64** — Close the game and Miaomiao Modifier, then open **客户端设置** (Client Settings). Versions 1.2.0 and 1.2.1 support signed incremental updates. For a new installation, extract `miaomiao-Journey-1.2.2-Windows-x64.zip` and run `游戏启动器.exe`.

**Android** — Back up your save before updating. In 0.4.0 or 0.4.1, select **设置 → 从本地增量包更新** and choose the patch for your installed version. Keep space for two APKs during reconstruction. Install the resulting APK over the existing app.

| Installed version | Patch |
| --- | --- |
| 0.4.0 | `Journey-Android-0.4.0-to-0.4.2.jupd` |
| 0.4.1 | `Journey-Android-0.4.1-to-0.4.2.jupd` |

For a fresh Android installation, download all eight parts starting with `Miaomiao-Journey-Android-0.4.2-1.1.12.7z.001` into one folder. Check the files against `Android-SHA256SUMS.txt`. Extract the first part (`.001`) with 7-Zip to reconstruct one APK, then install it.

## Compatibility

Windows supports the existing TapTap and Bilibili game installations and requires Microsoft Edge WebView2 Runtime. The Windows package includes the launcher, single-player engine, corresponding source and licenses. The original Windows game must be installed separately. Android uses a separate package and update feed.

Existing single-player saves and PC Keys remain supported. Personal connection codes require [Journey Server 1.2.1 or later](https://github.com/coolminerchan/journey-server/releases). Use a different account for each simultaneous session.
