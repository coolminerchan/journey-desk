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
