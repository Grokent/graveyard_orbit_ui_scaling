# AGENTS.md — Graveyard Orbit UI Scaling

## Purpose

Separate BepInEx/Harmony mod that adds a **Text Size** setting to Graveyard
Orbit's Display settings. Built for Steam Deck readability. Independent of
`Graveyard Orbit Tweaks` and the co-op mod.

- Repo: https://github.com/Grokent/graveyard_orbit_ui_scaling (public)
- Version: `0.1.1`
- License: MIT (`LICENSE`); BepInEx LGPL-2.1 notices in `THIRD_PARTY_NOTICES.md`

## Build / package

```bash
./setup.sh     # portable .NET SDK + BepInEx compile refs (project-local)
./build.sh
./deploy.sh    # additively installs BepInEx + copies the plugin
./package.sh   # release/GraveyardOrbit-UI-Scaling-0.1.0.zip
```

`tools/` and `release/` are gitignored. `build.sh` prefers `tools/dotnet`, then
falls back to a system `dotnet`.

## Where things live

- `src/GraveyardOrbit.UIScaling/UIScalingPlugin.cs` — plugin entry, periodic UI scan.
- `README.md`, `INSTALL.txt`, `LICENSE`, `THIRD_PARTY_NOTICES.md` — public packaging.

- `UIScalePatches.cs` — Settings modal Text Size dropdown, inserted after Resolution.
- `UiScale.cs` — presets 100/125/150/200, PlayerPrefs persistence, font scaling.
- `ShipyardScalePatches.cs` — rescales the shipyard root after every `Render*`
  pass so rebuilt shop/part text never flashes at 100%.
- `SorterPopoverLayoutPatch.cs` — moves sorter refund text below its title.
- `ModTreeLegendLayoutPatch.cs` — lets NODE KEY card grow and wrap.
- `TopHudLayoutPatch.cs` — wallet vertical alignment, title cap, shard spacing.

## Design notes

- Scaling is **text-only**. Changing `PanelSettings.referenceResolution` scaled
  the whole layout and pushed main-menu options offscreen.
- UI Toolkit text is scaled by walking open `UIDocument` trees and adjusting
  `TextElement` font sizes; legacy HUD `Text` is handled separately.
- A baseline font size is kept per element so repeated scans do not compound.
- The UI is rescanned every 0.5 s while the setting is above 100%.
- Screens that rebuild their tree (the shipyard part shop on every part
  selection) would render fresh labels at the base size until that sweep. The
  shipyard's `Render*` methods are patched to rescale the screen root
  immediately, plus a pending apply on the next Update; keep that hook if the
  screen is reworked.
- Pref key: `go_settings_ui_scale` (Unity hashes it in the registry).
- 150% is the recommended Deck setting; 200% is experimental and can crowd
  dense menus.

## Gotchas

- Calling `Resources.Load` during plugin `Awake` crashed the game before Unity's
  resource system was ready. Deferring resource/UI work until after startup
  avoids that failure mode.
- Fixed-size cards are intentionally left at 100% text: contract `term-door`
  cards and extractor `tray-*` purchase cards.
- The NODE KEY legend is allowed to grow and wrap instead; forcing it back to
  100% reintroduces the overrun.
- The Settings row uses reflection against private `MakeRow`/`Dropdown` methods;
  the surrounding try/catch keeps an upstream method rename from breaking the
  rest of the plugin.
- Top HUD title is capped at 125% so "Corporate Outpost" stays clear of shards.
- The release package is a full BepInEx bundle; no updater/report scripts were
  requested.
- Commit and release metadata use **Grokent**; keeping personal names and local
  paths out avoids publishing them.

## Publishing (Thunderstore)

`package.sh` produces the standalone installer zip for GitHub releases. It is
**not** a Thunderstore package — do not upload it.

Thunderstore packaging is driven by `thunderstore.toml` from the workspace at
`~/Projects/agent/Thunderstore`:

```bash
cd ~/Projects/agent/Thunderstore
./tspkg.sh build uiscaling          # -> <this repo>/thunderstore/dist/
./tspkg.sh validate uiscaling --online
./tspkg.sh publish uiscaling --dry-run
```

Bump with `./tspkg.sh version uiscaling --bump patch`; it rewrites the version in this
repo, so the plugin, the installer zip and the Thunderstore package stay in
sync. Listing text lives in `thunderstore/README.md`, not this README.

Current live version: **UI Scaling 0.1.1** (package `UI_Scaling`, listing shows
“UI Scaling” — never prefix it with “Orbit”). The icon is the quiet two-`A`
panel titled **UI SCALING** with the GROKENT watermark, matching the Map Loader
and Tweaks thumbnails. Categories are `["mods"]`; the community has no
`client-side` category. The listing README mirrors the GitHub “Using it”
section (presets table, fixed-size cards, how it works, uninstall).
