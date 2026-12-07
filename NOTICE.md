# Distribution notes

The Windows release includes third-party runtime and interface components. Their license texts and notices are in the package's `licenses` directory and component folders. Corresponding local service source is included as `resources/offline/Lolo-source.zip`; its license and existing attribution remain applicable.

The small server example under `reference/server` is independent reference code under its own MIT license. It does not include application-specific data, account storage, session handling, or the complete backend used by configured sessions.

This repository's `client` directory contains the client application update implementation. It is not a complete client source distribution. The client archive includes the applicable third-party source and notices for its components.

The channel-screen component uses BepInEx, UnityDoorstop, the bundled .NET runtime and Microsoft WebView2. Loader license texts and upstream source references are included under `resources/beach-loader/licenses`, with the WebView2 SDK license beside the player. The launcher generates game-specific interop files on the player’s computer.

Artwork and third-party component names remain the property of their respective authors. This project does not claim authorship of them.
