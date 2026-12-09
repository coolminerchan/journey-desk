# 1.1.9

## Added

- Pick any part of a multipart Bilibili video from the F8 screen controls. Paste a video link or enter a BV number, load the part list, and choose by title. You can also type the part number.
- Watch Bilibili live streams together. Enter a room number or link in F8, or use `/直播 房间号` in current-channel chat.
- Add videos to the channel queue with F8 or `/排队 BV号`. When playback ends, the screen plays the next queued video or continues to the next available part of the same submission. Use `/下一条` to skip to the first queued video.
- Adjust the volume or reconnect the player from F8. Both controls apply to your own client.

## Updating and compatibility

Close the game and Miaomiao Modifier before updating. Client Settings offers a signed delta from 1.1.8, and the Windows x64 package is available for fresh installations. Existing saves and invitation Keys carry over.

Single-player includes the updated engine. Multiplayer hosts need Journey Server 1.1.10 for live rooms and queues. Playback uses the supported TapTap or Bilibili PC installation and Microsoft Edge WebView2 Runtime. Each viewer connects directly to Bilibili. Live delay can vary between viewers, and streams must be available for external playback.
