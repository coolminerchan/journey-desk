# 1.2.5

## Added

- The historical event calendar now shows event names, dates and destinations. Select an event in **玩法 → 活动与通行证** for single-player. For online play, the host sets the schedule. Re-enter the game to refresh the calendar.
- Two optional photo exhibitions support submissions, likes, favorites and an archive. They have no judging or placement prizes.

## Fixed

- Fixed a reward panel error when skipping recruitment animations. The bonus slot displays the appearance voucher. Other duplicate rewards are credited directly to the inventory.
- Explicit sign-out now returns the standard logout reason to the game client. Session cleanup is unchanged.
- Fixed an issue on Windows that could show a session expiry message after a normal exit from online play.
- Starting with 1.2.5, the Windows updater retries the final folder rename if a file is briefly in use. This applies to future updates started from 1.2.5.
- Claiming a main story reward now refreshes the last completed objective. A repeated claim leaves the inventory and quest progress unchanged.
- Seven pass objectives now count successful part-time jobs, wishes, emotes, dyeing, Abyss runs, weapon dismantling and victories with 菲 in the party. Progress starts with the next qualifying action.
- Restored quest and shop progress for the two cherry blossom events. Previewing a dungeon chest is free. Claiming it costs one ticket and grants seeds, soil and water once per clear under Journey's local reward rules.
- Both hotpot events now track quests separately. Their shops charge each price tier correctly, including the first and last purchases.
- Corrected recruitment event links, rerun shop availability, restaurant screens and photo event artwork. The limited capsule machine now awards its remaining items when the theme collection is complete.
- Older characters without a profile picture now use the same default portrait in the profile and chat.

## Updating

**Windows x64** — Exit the game, wait for saving to finish and close Miaomiao Modifier. In 1.2.4, open **客户端设置** and check for the signed incremental update.

If 1.2.4 reports an access error such as `WinError 5`, close the launcher and use the complete package. Back up your single-player saves first. The default folder is `%APPDATA%\OverField Desktop\client\single-player\saves`.

For a manual update or a new installation, verify `miaomiao-Journey-1.2.5-Windows-x64.zip` against `SHA256SUMS.txt`, extract the entire archive into a new writable folder and run `游戏启动器.exe`. Use the same Windows account to keep your existing saves and connection settings. Keep the original game installation available. Check your save cards before removing the old launcher.

**Android 0.4.6** — Back up your save. From 0.4.2, 0.4.3, 0.4.4 or 0.4.5, select **设置 → 检查在线更新** or choose **设置 → 从本地增量包更新** and select the matching `.jupd` patch. Keep 8 to 10 GB free while the APK is rebuilt. Install over the current version. After installation, tap **完成** (Done) in the Android installer, then reopen the launcher so it can remove verified temporary APK copies. Manually selected files are retained.

For a new Android installation, download all eight archive parts into one folder. Verify them against `Android-SHA256SUMS.txt` and open the `.7z.001` part in 7-Zip to extract the APK.

## Compatibility

Complete the introductory recruitment objective to unlock the full list of available banners. Event links open the recruitment menu. Select the featured banner from the list manually. The menu does not automatically focus it.

- Windows requires a compatible TapTap or Bilibili game installation and Microsoft Edge WebView2 Runtime. Use Journey Server 1.2.4 for the corresponding online features.
- Event schedules include posters and links to other features. Some entries require optional gameplay settings. Each event scene and restaurant slot can host one event at a time. Equivalent rerun banners share their existing limits and history.
- The clients include the single-player engine, corresponding source code, licenses and acknowledgments.
