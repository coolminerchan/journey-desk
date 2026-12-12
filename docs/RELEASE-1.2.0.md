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
