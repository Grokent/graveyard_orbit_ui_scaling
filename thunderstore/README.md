# UI Scaling

Adds a **Text Size** option to Graveyard Orbit's Display settings. Built for the
Steam Deck and other small screens, but it works at any resolution.

## Installation

**Mod manager (recommended):** install with r2modman or Gale. `BepInEx` is pulled
in automatically.

**Manual:** install `BepInEx-BepInExPack` first, then extract this package into
the game folder (the one containing `GraveyardOrbit.exe`).

**Linux / Steam Proton:** add this launch option once, under
Properties → Launch Options:

```
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

## Using it

Open **Settings → Display → Text Size**, below Resolution:

| Setting | Effect | Notes |
|---|---|---|
| 100% | Current text size | Default |
| 125% | +25% text | Mild improvement |
| 150% | +50% text | Recommended for Steam Deck |
| 200% | +100% text | Experimental; dense menus can feel crowded |

Close the Settings modal to apply the new size. The choice is saved
immediately, so it survives a restart.

Only font sizes change. The game's panel and HUD layout stays at its original
scale, so menu options and fixed panels stay onscreen instead of being pushed
out by a larger virtual canvas.

A few fixed-size cards deliberately keep their original text size:

- The Campaign / Overtime / Stats cards on the contracts home page.
- The `200×64` extractor purchase cards for lasers, compliance, etc.
- The NODE KEY legend is allowed to grow and wrap instead.

## How it works

- Reads and writes the `go_settings_ui_scale` PlayerPref.
- Scales UI Toolkit text by walking the open visual trees and adjusting
  `TextElement` font sizes.
- Scales legacy uGUI `Text` components in the HUD.
- Rescans open UI periodically so dynamically built screens pick up the setting,
  and rescales screens that rebuild themselves (such as the shipyard part shop)
  as they rebuild, so text never flashes back to 100% for a moment.
- Keeps a baseline font size per element so changing the setting repeatedly does
  not compound.

No base game files are modified; everything is a runtime Harmony patch.

## Uninstall

Delete `BepInEx/plugins/GraveyardOrbit.UIScaling/`. If you do not use any other
BepInEx mod, also remove `winhttp.dll`, `doorstop_config.ini`,
`.doorstop_version`, `changelog.txt` and `BepInEx/`.

## Notes

- Independent of `Orbit Coop` and `Orbit Tweaks`; all can be installed together.
- The mod is text-only by design: it never rescales the panel layout.

## Credits

Unofficial fan mod, not affiliated with Anchorhead Games. All rights to
Graveyard Orbit belong to Anchorhead Games. This mod was built with heavy AI
assistance.
