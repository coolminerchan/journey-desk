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
