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

