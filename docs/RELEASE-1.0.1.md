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
