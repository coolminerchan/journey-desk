# 1.2.6

## Added

- Windows 1.2.6 and Android 0.4.7 support username and password sign-in on Journey Server 1.2.5. When the host enables self-registration, create a player account on the server's registration page. No invitation code is required.
- Select **复制配置** on the registration page to copy the server address, including its port. On Windows, open **连接与启动** and select **粘贴服务器地址**. On Android, open **账号登录** and select **一键粘贴服务器串**. Check the address before entering your credentials.
- Sign in with the same account on either platform to play the same online character. Exit the game and wait for saving to finish before changing devices.

## Updating

**Windows x64** — Exit the game, close Miaomiao Modifier and back up your saves. In 1.2.5, open **客户端设置** and check for the signed update. For a manual installation, verify `miaomiao-Journey-1.2.6-Windows-x64.zip` against `SHA256SUMS.txt`, extract it into a new writable folder and run `游戏启动器.exe`. Use the same Windows account to keep your existing saves and settings.

**Android 0.4.7** — Back up your save. From 0.4.2 through 0.4.6, select **设置 → 检查在线更新** or use **设置 → 从本地增量包更新** with the patch matching your installed version. Keep 8 to 10 GB free. Install the new APK over the existing app, tap **完成** and reopen the launcher to clean up verified temporary copies.

For a new Android installation, download all eight archive parts into one folder, verify them against `Android-SHA256SUMS.txt` and open the `.7z.001` part in 7-Zip to extract the APK.

## Compatibility

- Existing personal connection codes and Key files remain supported. Accounts belong to the server where you register. Keep your password, personal codes and Key files private.
- If the server address or port changes, copy the current configuration from the registration page again. Hosts using a direct TCP game gateway should use a trusted network. This mode does not provide the encrypted WebSocket connection or automatic reconnection.
- On a direct TCP server, the Windows launch ticket expires after two minutes. The first launch can take longer while the client prepares local files. If the title screen keeps loading, exit the game completely and start it again from the launcher. Keep the prepared files and your saved account.
- Windows requires a compatible TapTap or Bilibili game installation and Microsoft Edge WebView2 Runtime. Single-player saves remain separate from online characters.

The clients include the single-player engine, corresponding source code and licenses. See the [component notices](https://github.com/coolminerchan/journey-desk/blob/v1.2.6/NOTICE.md). Thanks to the Lolo and OF_SF contributors and everyone who tested this release.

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

# 1.2.1

## Added

- Paste a personal connection code in **连接与启动** (Connect and Launch), review the server address and select **保存并进入** to synchronize the signed package and join. Existing PC Key files still work.
- The launcher displays elapsed time and distinguishes initial setup, game startup and a connected session.
- Full archive imports check that the selected outfit is available in the merged wardrobe before restoring it.

## Fixed

- Introductory scenes now acknowledge the active story objective. Chapter selection opens the corresponding first quest.
- Newly recruited characters receive their appearance items immediately. The engine fills empty life tool slots without changing existing selections.
- Star board activation, dungeon results and party updates are more consistent across play modes. Double jump recovery respects the original unlock conditions.
- The launcher clears outdated connection previews, identifies mobile-only Keys and prevents installation changes and resource synchronization while playing.

## Updating

Close the game and Miaomiao Modifier, then open **客户端设置** (Client Settings). The signed incremental update upgrades version 1.2.0 to 1.2.1. A full Windows x64 package is also available. Keep your existing single-player saves and PC Keys.

## Compatibility

Personal connection codes require [Journey Server 1.2.1](https://github.com/coolminerchan/journey-server/releases/tag/v1.2.1) or later. Use a different account for each simultaneous session. The launcher supports existing TapTap and Bilibili PC installations and requires Microsoft Edge WebView2 Runtime. The download includes the single-player engine and its corresponding source and licenses. The original game must be installed separately.

# 1.2.0

## Added

- See the last confirmed save and available recovery points in Single Player. If one entry has damaged metadata, you can restore its details from a verified snapshot for the same UID without replacing the game database.
- Check the game channel, program version, resources and supported Key channels before connecting. Copy a diagnostic summary without including access codes or local file paths.
- Preview disk usage and remove older launch logs. The two most recent logs in each directory are retained.
- Choose Auto, 360p, 540p, 720p or Sync Only in the F8 screen controls. Each setting applies to your own viewer. Sync Only keeps track of the channel while local playback is off.

## Fixed

- A damaged or mismatched save entry no longer hides other saves. New characters can create a pinned backup before their first visit to the world.
- The launcher recovers from interrupted local credential setup and keeps a previous copy of its preferences. Repeated refreshes now reuse recent save summaries.
- Channel screens retry missed playback transitions and discard obsolete end events after a room or video change.
- The single-player engine saves draw progress together with rewards, keeps unread announcements unread when claiming attachments, and reduces daily quest processing for long-running saves.

## Updating

Close the game and Miaomiao Modifier, then open **客户端设置** (Client Settings). The signed delta upgrades 1.1.9 to 1.2.0. For a fresh installation, download the full Windows x64 launcher package and extract it to a writable folder. Keep existing saves and connection Keys.

## Compatibility

Use a supported TapTap or Bilibili PC installation and Microsoft Edge WebView2 Runtime. The launcher package does not include the original game. Each viewer connects directly to Bilibili. Available quality depends on the source. Multiplayer hosts should update to [Journey Server 1.2.0](https://github.com/coolminerchan/journey-server/releases/tag/v1.2.0) for the corresponding server changes.

# 1.1.9

## Added

- Pick any part of a multipart Bilibili video from the F8 screen controls. Paste a video link or enter a BV number, load the part list, and choose by title. You can also type the part number.
- Watch Bilibili live streams together. Enter a room number or link in F8, or use `/直播 房间号` in current-channel chat.
- Add videos to the channel queue with F8 or `/排队 BV号`. When playback ends, the screen plays the next queued video or continues to the next available part of the same submission. Use `/下一条` to skip to the first queued video.
- Adjust the volume or reconnect the player from F8. Both controls apply to your own client.

## Updating and compatibility

Close the game and Miaomiao Modifier before updating. Client Settings offers a signed delta from 1.1.8, and the Windows x64 package is available for fresh installations. Existing saves and invitation Keys carry over.

Single-player includes the updated engine. Multiplayer hosts need Journey Server 1.1.10 for live rooms and queues. Playback uses the supported TapTap or Bilibili PC installation and Microsoft Edge WebView2 Runtime. Each viewer connects directly to Bilibili. Live delay can vary between viewers, and streams must be available for external playback.

# 1.1.8

## Added

- Watch Bilibili videos together on the beach screen in Garden Plaza or the central LED screen at ROTA Grand Stage. Each public channel has its own screen. Players joining a screening catch up to its current position.
- In current-channel chat, send `/点播 BV号` or a full Bilibili video link to start playback. Use `/停播` to stop, `/大屏` to check the screen, and `/传送屏幕` to bring the Garden Plaza screen about four metres in front of your character. Moving it preserves playback.
- Click a screen or press F8 to open its controls. Audio starts muted and each viewer can enable sound independently. The launcher prepares the screen component when starting a supported private game copy.

## Fixed

- ROTA Grand Stage now shows the video on the central panel facing the audience. Stopping playback returns that panel to black.

## Updating and compatibility

Close the game and Miaomiao Modifier, then update in Client Settings. A signed delta is available from 1.1.7, along with the complete Windows x64 package. Existing saves and invitation Keys carry over.

Single-player includes the matching screen service. For multiplayer screenings, the host needs Journey Server 1.1.9 and each viewer needs Journey Desk 1.1.8. The supported TapTap and Bilibili PC game installations and Microsoft Edge WebView2 Runtime are required. Each viewer streams directly from Bilibili. Availability and picture quality depend on the video's external playback settings and the viewer's connection.

# 1.1.7

## Added

- Open **Miaomiao Modifier (喵喵修改器)** from either **Single Player** or **Connect & Launch**. Select a scene, design furniture sets around your character, share them with players in your channel, and clear your set when filming ends.
- Capture screenshots and MP4 video. On supported Bilibili and TapTap private game copies, an optional flight component enables a free camera, character flight, adjustable speed, and recorded camera or character routes. Press F7 at two positions to save a route, F8 to play it, and F10 to restore the starting position.
- Single-player staging connects to the active local save. For multiplayer staging, join the server, open the tool with your own invitation Key, send the pairing command in channel chat, and read the current scene.

## Fixed

- Corrected offline friend requests, duplicate-request feedback, dye palette refresh, and dyeing accessories with an already unlocked scheme in the local game engine. Previously unlocked schemes carry over.

## Updating and compatibility

Save your work and close the game and Modifier before updating in Client Settings. The signed update supports a delta from 1.1.6 and a full Windows x64 download. Existing saves, player Keys, and local account presets carry over.

For the same friend and wardrobe fixes online, the host should install Journey Server 1.1.8. Flight is optional. Start the desired game mode once, exit the game, then use **飞行取景 → 游戏副本与飞行组件** to install the component for that copy. First-time setup requires a compatible game installation and downloads the verified BepInEx loader or accepts the matching upstream ZIP.


# 1.1.6

## Added

- Create a single-player account directly from the launcher. Enter a nickname and choose a starting roster. Each account gets its own local UID and save.
- The starter preset begins at captain level 1 with three characters. The level 50 preset unlocks all 29 playable characters. In both presets, characters start at level 1 with no stars or breakthroughs, and story and exploration start from the beginning.

## Updating and compatibility

Close the game and let the launcher finish saving, then install the update from Client Settings. Version 1.1.5 can use the signed delta. The full Windows x64 client is also available.

Existing local saves, archive imports and multiplayer invitation Keys carry over. This update only changes the player launcher. Journey Server 1.1.5 remains compatible. A compatible TapTap or Bilibili PC game installation is required.

# 1.1.5

## Added

- The Meow Coin shop carries 15 previously unobtainable outfits at 100 Meow Coins each. Character-specific pieces appear for players who own the corresponding character.
- The boutique and Meow Coin shop carry 155 additional furniture items with placement models on both supported PC channels. Furniture without a dedicated thumbnail uses a shared parcel icon. Each item retains its own name and placement model.

## Fixed

- Sewing now recognizes garments already in the wardrobe when opening the page, including eligible capsule-machine prizes. A recorded winning draw can restore a missing garment.
- Earned dye slots can be activated and used. Purchased slots and saved colors persist across sessions. Summer Beach Sunglasses variant 2 uses its own catalog identity.
- Opening a shop reuses the catalog order and reads purchase limits without adding a saved purchase record for each item viewed.

## Updating and compatibility

Close the game and allow the launcher to finish saving. Install the update from the launcher or download the Windows x64 package. A signed delta is available from 1.1.3. Single-player includes the updated engine. In multiplayer, update both the launcher and Journey Server to 1.1.5 for the expanded shelves. Existing saves and invitation Keys carry over.

# 1.1.3

## Added

The single-player helper can preview and grant 15 wearable items that have no known acquisition route in the original game. The grant adds the pieces missing from the selected save. The Meow Coin shop now offers selected commission and season-pass outfits. Anniversary coins, anniversary draw tickets and doll exchange vouchers are available in the resource helper.

## Fixed

Resource dungeon keys can now open their corresponding stages. Cancelling team selection preserves the key. Rift investigations can award keys for all four resource dungeons. Character experience auto-selection now uses eligible materials, and imported characters retain their level cap after ascension. Life skill progress loads when the page first opens.

Returning banners are grouped into 48 distinct entries. Reruns with the same content share a display entry while preserving draw history and pity. The upgrade supply preset now contains 88 usable items. The shared gameplay update also corrects boss checkpoints in Joint Simulation, outfit synchronization, and repeat invitations for multiplayer actions.

## Updating

Close the game and allow the launcher to finish saving. Use the launcher update page or download the Windows x64 package. A signed delta is available from 1.1.2.

## Compatibility

Existing saves, owned clothing and connection Keys carry over. Multiplayer hosts should also update Journey Server to 1.1.3. The single-player engine source and license ship with the client. Component credits are listed in `licenses/Component-sources.md`.

# 1.1.2

## Added

The single-player save helper can now top up 95 upgrade supplies, including character and equipment materials, life-skill books, coins, and all three sizes of both stamina and energy bottles. Stop the game, select a save and preview the changes. Applying the preset raises each quantity below 9,999 to that amount. Items already at or above it keep their balance.

New characters start with the same supply preset. Players on an existing multiplayer account can receive supplies by in-game mail from a host running Journey Server 1.1.2.

## Updating

Close the game and wait for the launcher to finish saving. Open the launcher’s update page or download the full Windows x64 package. A delta update is available from 1.1.1.

## Compatibility

Existing saves and connection Keys remain valid. Installing the update preserves existing inventories. The single-player engine source and license ship with the client. Third-party credits are listed in `licenses/Component-sources.md`.

# 1.1.1

## Fixed

Entering a world with a large Poster collection could leave the game window unresponsive after the plaza was already visible. Equipped Posters now arrive with the initial inventory. The full collection is still available in the bag, with its upgrade levels and equipment assignments intact.

Fixed a session-handling issue that could stop the game engine while the Bilibili PC client was connecting.

## Updating

Use the launcher's update check or download the full Windows x64 package. A delta update is available from 1.1.0. Close the game and let the launcher finish saving before installing.

## Compatibility

The fix is included in the single-player engine. In multiplayer, the host must also run the updated engine for players to benefit. Existing saves and connection Keys remain compatible.

The single-player engine source and license are included in `resources/offline/Lolo-source.zip`. See `licenses/Component-sources.md` for third-party notices.

# 1.1.0

Windows x64 portable player client.

## Added

- Discover entries in the exploration handbook, upgrade regional devices, dig with treasure maps and claim archaeology journal milestones. New characters receive the handbook through the prologue.
- Catch, name and release pets. Equipment upgrades, rune transfers, alternate equipment sets, poster upgrades and character medal rewards now use the character's inventory and saved progress.
- Boss Rush tracks teams, tickets, checkpoints, best scores and season rewards. Training dungeons support multiple sweeps. World challenges and the Abyss can show rankings for friends and players on the same instance.
- Dye individual outfit parts, save color schemes and synchronize appearance changes. In the single-player helper, you can opt into a preview of unlisted outfits compatible with the characters you own. Claiming the selection preserves previously owned outfits and dyes.
- New optional activities include restaurant orders, shared plaza sandbag goals, invitation and return rewards, and exchange codes. Photo sharing, online Gomoku, virtual monthly cards and the Koi event depend on the host's settings and the corresponding game entry. Virtual purchases use in-game resources.
- You can keep a manual backup for an individual single-player save. Automatic backups and pre-import backups have separate retention rules.

## Fixed

- Improved save consistency during disconnects, room changes and shutdown. Repeated claims and interrupted inventory operations retain their transaction history.
- Improved private chat history, read receipts, friend gifts, birthday privacy, garden furniture occupancy and the synchronization of shared scenes.
- Corrected exploration cancellation and reward collection across activity changes. Passes, anniversary wishes and login gifts now distinguish individual editions and previous reward claims.
- Long recruitment histories support deep pagination. Large mailboxes prioritize actionable letters, and opening the launcher no longer requires reading every archived garden on each refresh.
- Interrupted updates can resume from verified staged files. Client installation checks bind the selected PC channel to its matching resources.
- Restoring a pinned single-player save into an empty library brings back its garden and gameplay settings and fills in missing game defaults. Regional devices retain their imported levels when reopened.

## Updating

Use the update check in the Windows launcher, or extract the full package to a new directory. A delta package is provided for version 1.0.3. Close the game and allow the launcher to finish saving before updating. Keep a backup of your portable directory if you plan to return to an older version.

## Compatibility

The player package includes single-player mode and supports multiplayer through an individual connection Key supplied by your host. Existing saves and Keys remain usable. Multiplayer features require a compatible host and the matching TapTap or Bilibili PC installation. Optional events appear according to the host's activity schedule and settings.

The local game engine source and its license are included in `resources/offline/Lolo-source.zip`. Third-party notices are listed in `licenses/Component-sources.md`.

# 1.0.3

Windows x64 portable player client.

## Added

- Buy 436 furniture items through the original in-game shops. The single-player helper can grant the remaining 155 supported pieces that have no suitable shop icon. It grants only pieces missing from your collection.
- Returning shops offer furniture, tools and other items from earlier rotations. Activity shops follow the corresponding activity's availability. While the anniversary shop is active, the first eligible map daily reward claimed each day also grants 20 Anniversary Coins and 2 raffle tickets.
- The single-player helper now offers Meow Coins and the ROTA currency accepted by the ROTA shop. The local service also supports free access to the active premium pass track. With the pass active and multiple crafting enabled, each crafting round can process up to eight units. Use the slider to choose the total.

## Fixed

- Take an owned piece of furniture out of your inventory, place it in a public channel and put it away again. Each player can place one temporary piece. Leaving the channel clears it for the other players and keeps the item in your inventory. Personal garden layouts are saved separately.
- Wish Tree tasks for spending energy now count the amount actually consumed after skill refunds.
- The GM debug window no longer opens over the player interface. Initial loading prioritizes currency, equipped items and common materials while large collections continue loading after entry.
- Large shops now read saved purchase history once per request. Existing purchase limits and first-purchase records still apply.

## Updating

Close the game, let saving finish, then close the launcher. Stock 1.0.2 installations can use the signed delta. For a new installation or a locally patched copy, use **miaomiao-Journey-1.0.3-Windows-x64.zip**. Extract the complete archive and launch **游戏启动器.exe**. Preserve your existing saves and private connection Key when updating manually.

## Compatibility

Single-player is included. Online furniture placement and the expanded shops require the matching service update. The November 7 Bilibili resource build continues to use its original shelves. The public client includes the local engine's corresponding source and third-party licenses.

# 1.0.2

Windows x64 portable client.

## Fixed

- Correct the Moon exchange meter so unused daily exchange slots are no longer reported as immediately claimable Moons. Readiness now follows the current fragment balance and the next configured costs, and refreshes after collection or exchange.
- Restore progress and reward claims in the task panel's daily commissions. Successful actions advance the matching task, reward multipliers remain separate from lifetime completion counts, and unfinished or locally completed unclaimed rounds survive a day change.
- Preserve activity-dungeon objective progress across normal exits and re-entry. Correct ordinary treasure delivery and star collection updates while retaining previously issued rewards.
- Prevent imported, already claimed achievements and completed task history from being presented as new reward claims. Avoid repeating historical Nebula Tree completion notifications for unrelated actions.
- Correct duplicate seat registration during supported client scene transitions, and retain the shared TapTap/Bilibili compatibility safeguards.
- Accept the original client's automatic minigame beacon pickup request without requiring placement coordinates. Actual placement still validates its coordinates, and a carried beacon cannot start a round.
- Correct large ordinary-world channel selection so a channel number is not silently treated as another player's home identifier.

## Updated

- Refresh the built-in local engine, its complete corresponding source, and the shared gameplay policies used by the current private online service. Private administration tools and server deployment data are not included in the player package.
- Keep archive history, current task rounds, reward receipts and inventory changes separate, with synchronous reward saves and duplicate-request protection for the corrected flows.
- Include the current local investigation and interval-reward policies. These use documented local rules where original reward probabilities or quantities were not established.

## Updating

Close the game and wait for saving to finish before updating. Existing saves, account archives and valid connection Keys are retained; no account reimport is required.

The built-in updater supports a signed delta from **1.0.1**. Modified installations and other compatible versions can use the complete package. For manual installation, fully extract **miaomiao-Journey-1.0.2-Windows-x64.zip** and run **游戏启动器.exe**, keeping `runtime`, `resources` and `licenses` beside it.

## Compatibility

The verified TapTap and Bilibili PC builds remain supported. Program fingerprints, resource signatures and channel-specific version checks stay enabled. Online play requires the administrator's matching service configuration and a privately issued connection Key; a player-client update does not rewrite an existing Key.

Single-player remains included. Its gameplay implementation and shared policies match the current online engine; server administration and optional operator supply-mail settings remain separate. Third-party licenses and the local engine's corresponding source accompany the package.

## Known limitations

- Cooperative minigame rounds still require broader multi-player validation. This release does not claim that every game mode or original service behavior is complete.
- Some Moon points, large-Moon parent interactions and recurring collection behavior remain unresolved. Previously collected points are not granted again.
- After all configured daily Moon exchanges are exhausted, the original client's final-stage meter can still appear full when enough fragments remain. The premature-ready state while exchanges remain is corrected.


# 1.0.1

Windows x64 portable client.

## Fixed

- Keep per-save signed resource packages separate by channel and program version, so the same single-player save can switch between TapTap and Bilibili without a publication-directory conflict.
- Remove disconnected players from their room immediately and send the leave update to other players. Reconnecting keeps the cached scene position; delayed messages from an older connection cannot remove the new session.
- Correct Bilibili single-player startup when the selected folder contains an `OverField Game` subdirectory. Preparation, launch and saved client configuration now use the installation resolved by inspection.
- Prevent black screens caused by prepared game-cache paths exceeding the game's managed file-path limit. Long paths use a shorter owned workspace; verified existing Bilibili caches can be moved without copying the entire game again. Account saves and connection Keys keep their existing locations.
- Rebuild damaged Bilibili client copies from a verified original installation while retaining the previous copy. Healthy copies and their writable caches continue to be reused.
- Validate Bilibili cache manifests and path lengths before launching the game, with clearer errors for missing files and unsupported program fingerprints.
- Update the bundled Bilibili resource default to `2026-11-25-19-54-31` and include the shared installation-path module in packaged clients.

## Updated

- Select the original game's `launcher.exe` directly when locating a game installation. The launcher resolves and verifies the corresponding directory, channel and build; previously saved directory selections remain supported.

## Updating

Close the game and wait for saving to finish before updating. Existing saves, account archives and valid connection credentials can be reused; no account reimport is required.

The built-in updater supports a signed delta from **1.0.0**. Modified installations and other compatible versions can use the complete package. For manual installation, fully extract **miaomiao-Journey-1.0.1-Windows-x64.zip** and run **游戏启动器.exe**, keeping `runtime`, `resources` and `licenses` beside it.

## Compatibility

Verified TapTap and Bilibili PC builds remain supported. Bilibili program `2026-10-21-14-06-13` is paired with resource `2026-11-25-19-54-31` in the updated default. Program fingerprints and resource-version checks remain enabled.

Online play requires the administrator's matching service configuration and connection Key. An older Bilibili resource profile must be refreshed by the administrator; updating the player client alone does not change an existing Key. The same UID, save and access credential can be retained.

Third-party licenses and the local engine's corresponding source remain included.


# 1.0.0

miaomiao Journey 1.0.0 brings single-player play, private online connections, archive restoration, and the current gameplay improvements together in a complete Windows x64 desktop client.

## Added

### Single-player and saved accounts

- Import an account archive through the native launcher, preview its UID and recorded content, and keep each account in a separate local save. The launcher prepares the local world and compatible game copy, then saves on normal exit.
- Supplement an existing save with recorded history while retaining current equipment, balances, character progress, home layouts, and local reward receipts. Supported sources include Nebula Tree pages and nodes, world-level unlocks, achievement groups, collections, wish-tree nodes, illustration records, and other supported gameplay history.
- Restore classified friends, friend requests, and blacklist records separately. Offline friend profiles and remarks remain available without creating additional login accounts or representing those players as online.
- Collect saved home layouts and visit their snapshots by owner UID without replacing the selected account's own home.
- Use the new single-player helpers to add **1,000,000 coins**, **10,000 starstones**, **10,000 diamonds**, or **100 capsule tokens** per application. Each operation previews the selected UID and balance change, creates a backup, and takes effect on the next game session.
- Complete supported emote and character-action unlock records for the selected local save. The current qualified catalog contains **306 emotes and 103 actions**. Existing unlocks and learning times are retained; missing-resource placeholders are excluded from new grants. These helpers apply only to the selected single-player save.

### Gameplay and local rules

- Supported main-story, side-story, and map-activity progression uses the corresponding dialogue, interaction, combat, and other implemented gameplay events. Daily map activities retain a fixed selection of up to two tasks per supported map and day, with persistent completion, claims, and cumulative counters.
- Cooking, production, fishing, ordinary dungeon settlement, supported Abyss records, equipment rewards, and temporary-inventory storage use the bundled local engine. Chest and activity rewards follow the supported configuration and documented local policies.
- Activity settings provide named event, battle-pass, capsule-machine, wish-tree, and plaza-decoration selections. Local saves retain their own settings; online players receive the service's settings. Switching a supported season preserves its previous progress and claims.
- Supported shop purchases enforce balances, limits, and recorded permanent purchase counts. Eligible gift purchases resolve their fixed or random contents directly; selectable gifts already in inventory retain their selection flow. Random gifts without established probabilities use the documented local equal-probability rule.
- Supported shops can cover a starstone shortfall with diamonds at **1:1** after confirmation, and the configured token exchange offers **one capsule token for 60 diamonds**. Mapped CNY-priced merchandise uses **10 diamonds per CNY 1** as a local gameplay rule. Real top-ups, subscription activation, and unsupported payment flows are not processed.
- Mail supports reading messages, individual and bulk attachment claims, and removal of eligible read mail. Inventory changes and claim receipts are saved together. Automatic daily supplies are service-configured and remain disabled by default in single-player.

### Online connections and the desktop client

- Join an invited online session by importing a privately issued, per-player connection Key. The launcher checks the channel, program version, resources, and signed service configuration before connecting.
- Confirmed mutual friendships support private conversations in configured online sessions. Deletion and blacklist rules remain enforced. Offline profiles alone do not create an online friendship or recipient.
- Keep portable runtimes, compatible client adapters, update verification, local diagnostics, and the single-player engine's matching source and dependency licenses in the complete package.

## Fixed

- Daily map tasks showing inconsistent tracking, completion, reward, or cumulative-history states after reopening or changing days.
- Temporary world equipment failing to enter the normal inventory after returning to the plaza, and monster coins taking an unnecessary temporary-drop path.
- Capsule-machine remaining quantities and theme-completion marks being refreshed in the wrong response order. Exhausted rewards and replayed requests retain their saved state.
- Supported gift purchases leaving unopened intermediate gifts, and restored permanent shop limits losing recorded counts.
- Ordinary single-player history controls rejecting supported shop-only history archives. Captured random-task slots are displayed as historical evidence without inventing a current-day exchange allowance.
- Repeated registration of the same chair controller, hotpot interaction labels and animations, and unavailable emote entries on the specifically verified TapTap build. A narrowly scoped recording fallback uses the available Japanese audio when that recording's Chinese asset is absent.

## Updating

1. Close the game and wait for saving to finish before updating. Existing single-player saves, account archives, settings, and working connection Keys can be retained.
2. For manual installation, fully extract **miaomiao-Journey-1.0.0-Windows-x64.zip** and run **游戏启动器.exe**. Keep `runtime`, `resources`, and `licenses` beside the executable. The original compatible game installation is required and is not included.
3. The built-in updater supports a signed delta from **0.12.18**, with a complete-package fallback. Delta ZIPs are updater inputs; use the complete Windows package for manual installation.
4. Updating the application does not reimport an old account archive automatically. If an older local save lacks newly supported history, reopen the original archive, confirm the same UID, and use **history-only supplement** or **social-only supplement**. Keep the current save rather than replacing it to recover these modules.

## Compatibility

Single-player startup remains available for verified TapTap and Bilibili PC builds. The new client-side compatibility adjustments target the specifically verified TapTap program. Online connections require a Key matching the service's supported channel, program, and resource combination; version checks remain enabled.

Restoration uses the data present in the selected source. Unobserved, ambiguous, or shared-scene records are not converted into invented personal completion or rewards. Supported local gameplay policies do not reproduce every official-service rule, and some specialized conditions and event flows remain outside the implemented scope.

Online access remains invitation-based. The public download is the player client, including its single-player engine, corresponding source, and licenses. Independent production-service administration, deployment materials, databases, account archives, and player Keys are not distributed.

Thanks to the original authors, the projects credited in the repository, and the community contributors and testers. Third-party notices and licenses accompany the package.


# 0.12.18

Windows x64 portable client.

## Added

- Restore nebula-tree pages, activated nodes, achievement counters and reward-claim records from account archives. Restored claims do not grant the same rewards again.
- Add history-only imports for an existing account, including verified exploration records, global collection IDs and personal challenge times. Imports create a backup and preserve equipment, balances, life progress, activities and home layouts.

## Fixed

- Prevent shared or unverified scene records from being restored as personal exploration history. Unverified records remain in the original archive and are identified in the import preview. Verified personal challenge times are restored separately.
- Restore private messaging between imported accounts with confirmed mutual friendship. Sending and message-history queries now apply consistent friendship, deletion and blacklist checks.
- Detect unsupported game-cache path lengths and missing resource manifests before launch, with clear guidance for correcting the installation path.
- Improve Windows updater handling of short and canonical paths. Signed full-package and delta updates retain file verification, in-place replacement, backups and failure rollback.

## Updating

Close the game and wait for saving to finish before updating. Existing local saves, account archives and working connection Keys can be reused.

For manual installation, download and fully extract **Journey-Desk-0.12.18-Windows-x64.zip**, then run **游戏启动器.exe**. Keep `runtime`, `resources` and `licenses` beside the executable.

The built-in updater supports a signed delta from **0.12.17**. Delta ZIPs are updater inputs, not manual overlay patches. Other compatible versions can use the complete package.

## Compatibility

Single-player support remains available for verified TapTap and Bilibili builds. Online connections require a Key matching the installed channel, program version and resource version. Confirm the supported combination with your server administrator; version checks remain enabled.

Gameplay support and existing limitations are described in the client guide. Third-party licenses, notices and the local engine's corresponding source are included in the package.

Thanks to the original authors, Shuiyin (水音), and the community contributors.

---

# 0.12.17

Windows x64 portable client. Includes all changes since 0.12.12.

## Added

- Activity settings for individual local saves and administrator-managed sessions. Choose one active event and one of 20 battle-pass seasons; switching back preserves the previous season's experience, counters, and reward claims.
- Selectable plaza decorations, including Halloween, Christmas, cherry blossoms, and Ferris-wheel stages. Decorations and event tasks are configured separately. All clients connected to the same service receive the same selection.
- Cross-channel decoration matching by asset identity rather than internal IDs, supporting the different TapTap and Bilibili resource tables.
- An option to open all 63 historical wish-tree definitions available in the saved resources. Node prerequisites, currency costs, rewards, and unlock history remain enforced and persistent.
- Selection of 50 historical capsule-machine instances, including Select All and Disable All controls. Draw counts, remaining rewards, and history stay separate for each instance.
- Sign-in rewards, supported event tasks, battle-pass task experience and level rewards, local-currency experience purchases, machine draws, and paginated history.
- Activity counters for login, production, fishing, dungeon completion, combat, chests, gathering, collection, and draws. Imports restore recorded activity and tree progress without inventing missing completion records.

## Fixed

- Choice-pool draws returning success without an item, selected-target pity handling, wish-selection success responses, and incomplete draw-history page counts.
- Draw transactions now commit costs, items, counters, and records together. Insufficient balances, invalid rewards, or record-write failures preserve the previous inventory and draw state. Final inventory notifications include extra rewards.
- Large activity catalogs being truncated by the launcher, and outdated bundled inspection components rejecting otherwise compatible TapTap installations. Packaging now checks channel and fingerprint support.
- Tutorial suppression interrupting scene initialization, hiding the main interface, or preventing movement. Normal initialization is preserved; only the dedicated tutorial panel is closed.
- Activity timestamps using the wrong unit, which could hide entries or close activity pages immediately.
- Battle-pass Reward-page Claim All now collects unlocked items; Task-page Claim All collects experience from completed tasks. Previously claimed or incomplete entries are skipped.
- Login tasks being missed when changing seasons on the same day, received task states being reset by generic progress notifications, and empty claims being misreported as a weekly experience limit. Claimed states survive re-entry.
- Historical-tree startup hooks triggering AOT initialization errors, and invalid managed-string writes causing native crashes. Configuration changes use the client's original property setters with reference checks and preserve managed initialization order.
- Added bounded retries for temporary dispatch failures and local startup diagnostics.

## Updating

Close the game and allow saving to finish before updating. Existing local saves and working connection Keys can be reused.

For manual installation, download and fully extract **Journey-Desk-0.12.17-Windows-x64.zip**, then run **游戏启动器.exe**. Keep `runtime`, `resources`, and `licenses` beside the executable.

The built-in updater can use signed deltas from **0.12.12** and **0.12.15**. Delta ZIPs are updater inputs, not manual overlay patches. Other versions can use the complete package.

Online administrators must update the corresponding service component and save their activity selections. After changing plaza decorations or wish-tree availability, players must fully exit and restart the game through the launcher; returning to the title screen alone is insufficient. Local settings apply only to the selected save.

Activities requiring top-ups, paid event bundles, invitations, or returning-player recruitment remain disabled. Bundled component licenses and corresponding source are included. The repository's small server example remains reference code; only the client download is needed for local use.

---

# 0.12.12

Windows x64 便携客户端 · 测试版。本次合并 0.12.7 之后的全部更新。

手动安装请下载 **Journey-Desk-0.12.12-Windows-x64.zip**，完整解压后运行「游戏启动器.exe」。已有客户端可在退出游戏并等待保存完成后，进入「客户端设置 → 版本更新」升级。

## 收藏家园与频道

- 修复拜访同一地图的其他家园时，仍显示上一家园家具或空白的问题；进入、返回和空家园都会刷新完整家具布局。
- 无指定坐标时从家园入口进入，避免沿用上一张地图的位置。刷新只发给进入者，不改保存的布局。
- 修复收藏家园频道编号超出客户端 Int32 范围导致的整数溢出，以及底部频道号、屋主信息更新延迟。已有收藏自动使用兼容编号，家具和屋主 UID 保留。

## 好友恢复与单机导入

- 恢复有明确采集分类的好友列表、头像昵称、备注、亲密度及资料查询；收藏家园可以通过屋主资料拜访。
- 未迁入的好友以离线资料显示，收藏屋主不会被自动添加为好友或创建登录账号。
- 已有单机存档导入带好友分类的账号包时，可选择「仅补充好友资料」。补充前自动备份，保留装备、生活、家园和其他角色进度。

## 补给、烟花与引导

- 恢复头像菜单星形挂坠的补给领取、奖励弹窗、背包刷新及领取冷却；重复点击、重连和服务重启不会重复发奖。
- 默认补给为金币 1000、星石 10、染色剂 1，以及碎布、胶带、铁片、木块、罐子、酒精中随机一种 2–5 个。间隔为 10–30 分钟，管理员可配置固定奖励和随机材料池。
- 主广场烟花改为北京时间每天 20:00、22:00 各一场，一次播放至自然结束。到点游戏仍为白天时等待入夜，下一场到点旧场失效；不积压多场、不追补程序长时间休眠错过的场次，进入家园或频道不重播。
- 关闭隔离游戏副本中的新手教学遮罩、箭头和强制引导入口，保留普通界面、任务、物品处理和已有存档进度。

## 更新与稳定性

- 新增按文件增量更新：只下载变化文件，核对并复用本机未改动文件，界面显示下载大小及完整／增量状态。
- 更新包、增量描述和文件清单均校验签名或摘要；本机文件被修改、增量缺失或校验失败时自动回退完整更新。
- 沿用原目录替换、旧版备份与失败回滚，保留个人文件、单机存档、Key 和连接设置。
- 修复解包后取消或准备失败时遗留暂存目录的问题；取消下载不会继续尝试完整包，较早准备的版本和原程序保留。
- 修复 Windows 公告请求间歇出现 HTTP 502：只读调度接口先读完受限大小的 POST 请求体，再发送响应，避免返回 200 后正文传输被连接重置。

## 升级说明

- 旧更新器首次升级仍需下载完整包；升级后，后续版本提供匹配增量时自动优先使用。大文件本身变化时仍需下载该整个文件。
- **Delta ZIP 是更新器使用的文件，请勿手动覆盖解压。** 手动安装只需完整客户端 ZIP；`.sha256` 用于核对下载，`client-update.json` 是签名更新元数据。
- 原有单机存档、收藏家园和联机 Key 继续使用，无需重新采集或导入。独立部署的联机服务器也需更新服务组件，客户端更新不会替换远程服务。
- 仓库中的 `reference/server` 继续保留最小静态资源服务示例；游戏本体、账号包、Key 和私人服务器数据不包含在发布文件中。

反馈问题请提供程序版本、系统版本、复现步骤和错误文字，勿附上账号包、Key 或含票据的原始日志。致谢与依赖许可见 README、licenses 及对应组件源码。

---

# 0.12.7

Windows x64 portable client. Test build.

- B-channel local sessions use the inspected resource version consistently during preparation and launch, while retaining the verified program fingerprint. The observed B-channel resource update is `2026-11-25-19-54-31` with program `2026-10-21-14-06-13`.
- Updated resource caches are copied into a new prepared game folder, preserving the previous copy and original installation.
- Version errors identify the installed and configured version rather than suggesting a disk-space problem.
- Saved-home owners can be found through UID search without creating accounts or friendships.

Extract `Journey-Desk-0.12.7-Windows-x64.zip` completely and run `游戏启动器.exe`. Keep `runtime`, `resources`, and `licenses` beside it. Existing local saves remain outside the installation directory.

For local sessions, update the launcher and select the existing installation. No account reimport is required. For remote sessions, the administrator must also update the server's resource mapping and issue a matching connection Key; updating the launcher alone does not update an old Key. A program build outside the verified channel fingerprints is still rejected.

The `.sha256` file verifies the package download. `client-update.json` is signed application update metadata and does not need to be opened manually.

Account archives, connection Keys and private server data are not included. Existing saves and connection settings remain in the user profile. Please report issues with reproduction steps and redacted diagnostics.

---

# 0.12.6

Windows x64 portable client. Test build.

- Local archive import, saved-home collections and configured remote sessions.
- Connection Key import and signed application updates.
- Startup logs and warnings no longer open the developer error window.
- Critical errors show concise feedback information for this project.
- Session welcome messages point to the project and its issue tracker.

Validated with two supported Windows client channels, continuous bidirectional messaging, transfers, a short connection interruption, and exit/reentry with saved data.

Download `Journey-Desk-0.12.6-Windows-x64.zip`, extract it completely, and run `游戏启动器.exe`. Keep `runtime`, `resources`, and `licenses` beside the executable. An existing compatible installation is required and is not included.

The `.sha256` file verifies the package download. `client-update.json` is application update metadata and does not need to be opened manually.

Account archives, connection Keys and private server data are not included. This is a test build; please report issues with reproduction steps and redacted diagnostics.

---

# 0.12.5

Windows x64 portable client.

- Local archive import and local sessions.
- Saved-home collections for visiting archived layouts.
- Connection Key import for configured remote sessions.
- Signed application updates with optional startup checks.

Download `Journey-Desk-0.12.5-Windows-x64.zip`, extract it completely, and run `游戏启动器.exe`.

Keep `runtime`, `resources`, and `licenses` beside the executable. An existing compatible client installation is required. The reference server is not needed for local use.

The `.sha256` file verifies the package download. `client-update.json` is application update metadata and does not need to be opened manually.

Account archives and connection Keys are not included.
