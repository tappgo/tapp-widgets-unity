# Changelog

All notable changes to `com.tapp.go.widgets`. Follows [Semantic Versioning](https://semver.org). Every Tapp package is
released at one version, and needs Tapp Core (`com.tapp.go`) at that same version.

## [2.5.0] — 2026-12-23

Resolves iOS `tapp-ios` v2.8.0, Android `com.tappgo` 2.6.0, contract revision 17.

### Added

- **`TappWidgets.ShowLayer(widgetId, entryId, layerId)` shows one layer of a widget's Layer Switcher.**

### Changed

- **Android: a running countdown that its screen hides stops, and starts over when shown again.**

### Improved

- **iOS: several countdowns on one widget screen each end on time.**

## [2.4.0] — 2026-12-16

Resolves iOS `tapp-ios` v2.7.0, Android `com.tappgo` 2.5.1, contract revision 16.

### Added

- **`androidContinuedWidgetClass`** (Project Settings → Tapp → Widgets → *Continue an earlier widget (Android)*) — an
  optional setting that keeps the Android home-screen widgets players placed with the earlier Tapp package,
  `TappUnityWidget`, and shows this package's widget in them with nothing for the player to do.
- **A component can turn and scale about a point of its own, set in the back office.**
- **The server can turn a component the back office marked editable.**

### Improved

- **Android: a widget tap that opens your game also moves its campaign to the next screen whenever the campaign's
  design says so.**
- **Android: when your game opens, a widget promptly draws its campaign as it now stands, with the latest content and
  artwork.**
- **A widget draws as its campaign was designed in a right-to-left locale.**
- **Android: a wheel prize republished at a new angle or position draws in its new place.**
- **iOS: a widget responds to a tap right away.**
- **iOS: after `Tapp.Logout` or a change of user id, the previous player's widget content stays cleared.**

### What to change

An app moving from `TappUnityWidget` whose players placed its Android widget:

- Set `androidContinuedWidgetClass` to the receiver class your earlier build declared in its `AndroidManifest.xml`:
  `com.tapp.tapp.widget.glance.UnityGlanceWidgetReceiver` for `TappUnityWidget`. It applies to your first widget id.
- Remove `TappUnityWidget` — its `Assets/TappUnityWidget` folder and the Tapp Gradle dependency it added — and move
  your code from its API to this package's.
- Never clear or change the field once a release has shipped with it: the widgets it kept would be removed.

Every other app leaves `androidContinuedWidgetClass` empty, and an empty field builds exactly what it did before.

## [2.3.1] — 2026-11-17

Resolves iOS `tappgo/tapp-ios` **2.5.1** and Android `com.tappgo` **2.3.1**, as pinned by Tapp Core. No C# API,
settings or bridge change. Install beside Tapp Core at `#v2.3.1`.

- **Android: placed widgets carry on when `Tapp.Configure` is called again.** A `Configure` equal to the one in place
  changes nothing, so a tap's redraw, a countdown's tick and a reload continue as they were. From the Android SDK
  2.3.1; `com.tappgo:tapp-widgets` 2.3.1, matching Tapp Core's re-pin.
- iOS: nothing changes for widgets. The iOS SDK 2.5.1 rebuilds the widgets framework from unchanged source.

## [2.3.0] — 2026-11-12

Resolves iOS `tappgo/tapp-ios` **2.5.0** and Android `com.tappgo` **2.3.0**, as pinned by Tapp Core. One new call,
`SetRemoteUpdateParameters`, and two optional iOS settings for an app moving from the earlier Tapp package. Install
beside Tapp Core at `#v2.3.0`.

### Added

- **`TappWidgets.SetRemoteUpdateParameters(string widgetId, IReadOnlyDictionary<string, string> parameters)`** — stores
  the key/value map a placed widget sends the Tapp server when it asks for remote edits (`{"level":"5"}`); the widget
  then asks on the cadence its campaign names and applies the countdown and text edits the answer carries, exactly as
  `SetCountdownDuration` and `SetText` would. The app sends nothing itself. Synchronous; `true` when the stored map
  changed, `false` when the same map was already stored — so calling it on every foreground costs nothing. An empty map
  is a value; a `null` map, a `null` value or a blank widget id is `InvalidRequest` here, and a blank key, a map over
  8 KB or an undeclared widget id is refused natively. Contract revision 16: `TappGo_SetWidgetRemoteUpdateParameters`
  on iOS, `TappWidgetsBridge.setWidgetRemoteUpdateParameters` on Android — needs iOS `v2.4.0` and Android `2.3.0` or
  later, which the 2.3.0 pins resolve.
- **Keep the widgets players placed with the earlier Tapp package.** Two optional settings, `iosSmallWidgetKind` and
  `iosMediumWidgetKind` (Project Settings → Tapp → Widgets → *Continue an earlier widget (iOS)*), declare the first
  widget id's widget under a kind an earlier build shipped. An app moving from `TappUnityWidget` sets
  `iosSmallWidgetKind` to `PlayableWidget` and core's Extension Target Name to `PlayableWidgetExtension`: iOS then
  hands every widget already on a Home Screen to this SDK, with nothing for the player to do. Empty by default, and an
  empty field generates exactly what it did before; an app already on this package must leave both empty. Needs iOS
  `v2.5.0` (`TappSmallWidget(slot:kind:)`), which the 2.3.0 pin resolves. Android reads neither.

### Changed

- **Android: `com.tappgo:tapp-widgets` 2.3.0**, matching Tapp Core's re-pin.

- **The mirror's `main` follows each release.** `main` on `tappgo/tapp-widgets-unity` takes changes only through a
  pull request, so each release now also opens one: `release/vX.Y.Z-main`, one commit on `main` carrying the tag's
  tree exactly, titled `com.tapp.go.widgets X.Y.Z`, for a person to approve and squash-merge. The tag stays what
  an install names (`#vX.Y.Z`); nothing changes in the package.

## [2.2.0] — 2026-10-19

Resolves iOS `tappgo/tapp-ios` **2.3.0** and Android `com.tappgo` **2.2.0**, as pinned by Tapp Core, both released on
2026-10-19. **No C# API, settings or bridge change**: everything below comes from the two
native releases, and the one call involved is Tapp Core's.

- **Pools.** An image or text node the back office publishes with several candidates shows one of them at random once
  per refresh of the widget's content — a scheduled refresh, a publish, a tap that moves to another screen. A spin, a
  countdown tick or a picture retry keeps the pick. Drawn natively; nothing to call and nothing to configure.
- **A widget published in several languages follows `Tapp.SetLanguage`** (new in Tapp Core 2.2.0; `null` follows the
  device again). Without a call the widget asks for the device's language and gets the closest the campaign is
  published in, or its base language. After a switch the campaign is re-fetched in the background and the widget
  redraws once the new content is cached. A translated screen is a screen of its own, so **`SetText` and
  `SetCountdownDuration` edits are not carried into it — set them again after a switch**, as after a publish.
- **A widget config cached by an earlier SDK is fetched once more after the upgrade**, on both platforms: the cache now
  remembers the language it was requested in, and a cache written before 2.2.0 names none. One extra request per
  widget, nothing to do.
- **Android: a widget on a Unity host draws its content right after a reboot**, without waiting for the app. When the
  launcher asks for an update after a reboot, the SDK restores the last configuration, as a tap already did. From the
  Android SDK 2.2.0. No change on iOS.

## [2.1.2] — 2026-10-15

Resolves iOS `tappgo/tapp-ios` **2.2.3** and Android `com.tappgo` **2.1.1**, as pinned by Tapp Core. One new
setting; no bridge change. Neither native release in this version touched widgets: iOS 2.2.3 refines the order of
Live Activity calls (Tapp Live Activities' changelog) and rebuilds the widgets framework unchanged.

- **iOS: choose the widget sizes the gallery offers** — *Widget sizes (iOS)* in Project Settings → Tapp → Widgets
  (`TappWidgetsSettings.iosWidgetSizes`, a `TappWidgetSizes` flags field): Small, Medium or both, for every widget
  id. Owner ruling of 2026-10-14: hosts can choose the iOS widget sizes, the docs lead with one small widget, and
  existing settings keep both. **Nothing changes for an existing project**: an asset without the field reads both
  sizes and generates `TappWidgets.all` exactly as before. A Widgets asset created from now on starts with Small
  alone, unless it is carried over from a pre-split project that had widget ids. One size generates one
  `TappSmallWidget` / `TappMediumWidget` per id, in id order. iOS knows a placed widget by its slot and its size,
  so dropping a size after release removes the widgets players placed at that size and keeps the rest. An iOS
  build with widget ids and no size is refused. Android has no counterpart.

## [2.1.1] — 2026-10-11

Resolves iOS `tappgo/tapp-ios` **2.2.2** and Android `com.tappgo` **2.1.1**, as pinned by Tapp Core. No C# API,
settings or bridge change: everything below comes from the two native releases. **One thing to do on iOS** if your
game reads widget links in `Application.deepLinkActivated` (the first entry).

- **iOS: a widget link in your game's own URL scheme waits in `TappWidgets.PendingLink()`** rather than arriving
  through `Application.deepLinkActivated` — a Collect tap's claim link, `tapp://collect?sender=tapp&token=…`, is
  handed straight to your game. **What to change:** read `PendingLink()` in `OnApplicationFocus(true)` and once more about half a
  second later (iOS parks the link a few tens of milliseconds after the game becomes active), and keep the scheme
  registered under *Player Settings → iOS → Supported URL schemes*. Android is unchanged: every widget link
  already waits there.
- **`ValidateToken` accepts any of your widget ids**, on both platforms. A claim link does not say which widget it
  came from, so the SDK asks under the widget on this device that minted the token, whichever of your ids you pass. Nothing changes for a game with one widget.
- **A widget drawn while offline fills in its pictures once the network is back**, on both platforms. It tries
  again a few minutes later, up to three times; on Android the game's next open also fills it in.
- **Android 8 to 11: widgets look and respond as they do on Android 12 and later**, including platform-font text,
  turned nodes, and a wheel's spin and collect button.
- **Android 8 to 12: a widget with many small pictures**, such as a slot animation drawn in a small widget, keeps
  each update within what those versions can deliver.
- **Android: a spin turns every placed copy of its campaign**, as on iOS: a small and a large copy of one campaign
  turn together.
- **Android: a scratch card's second play starts covered.**
- **iOS: a widget's background covers the whole widget** when the widget's shape differs very
  slightly from its design's canvas.

## [2.1.0] — 2026-10-05

Resolves iOS `tappgo/tapp-ios` **2.2.1** and Android `com.tappgo` **2.1.0**, as pinned by Tapp Core.

- **First release.** Home-screen widgets on iOS and Android, Picture in Picture on iOS and widget pinning on
  Android are new in 2.1.0, in a package of their own installed beside Tapp Core at the same version. A project
  that does not install this package does not link the Widgets module on either platform.
- **Installed by Git URL** from the generated public repo [`tappgo/tapp-widgets-unity`](https://github.com/tappgo/tapp-widgets-unity),
  beside Tapp Core from `tappgo/tapp-unity` at the same tag. Signed with Unity's package signature,
  attributed to the Tapp organization.
- **`TappWidgets`** is the whole API: the widget commands (`ShowNextEntry`, `MoveToEntry`, `SetText`,
  `SetCountdownDuration`), `IsInstalled`, the claim (`PendingLink`, `ValidateToken`), Picture in Picture
  (`StartPictureInPicture`, `StopPictureInPicture`) and pinning on Android (`IsPinSupported`, `RequestPin`,
  `PlacedCount`). One API on both platforms: Picture in Picture answers `pictureInPictureUnsupported` on
  Android, and the pin calls answer `false`/`0` on iOS.
- Settings of its own (`TappWidgetsSettings.asset`: widget ids, *Picture in Picture*, the Android widget's
  label, description and update period), created from Project Settings → Tapp. Every field has a default.
- iOS: links `TappWidgets`, stages the app's App Intents package, renders `TappWidgets.all` in the widget
  extension, and adds `audio` to `UIBackgroundModes` only with Picture in Picture on. The extension gets
  Keychain Sharing under the App Group beside the App Group itself: a widget authenticates on its own and
  decrypts its cache with a key kept there.
- Android: declares `com.tappgo:tapp-widgets`, creates one home-screen widget per id, and runs the widgets
  module's own `configure` after core's — without it `IsInstalled` answers `false` for a placed widget.
- **Picture in Picture alone needs no widget ids.** With the list empty and Picture in Picture on, the iOS
  build links the module into the app and asks nothing of the widget extension, and the Android build stages
  no widget. With the list empty and Picture in Picture off, the settings page and both builds refuse.
- An iOS build is refused with more than eight widget ids — the most one widget extension serves.
