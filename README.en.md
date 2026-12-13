# Bellheart Arena 1.2.0

[Download v1.2.0](https://github.com/HsJohnY/BellheartArena/releases/download/v1.2.0/BellheartArena-1.2.0.zip) · [中文说明](README.md) · [Report an issue](https://github.com/HsJohnY/BellheartArena/issues)

Revisit a fight from the Bellhart bench in *Hollow Knight: Silksong*. Practice with your current crest, try different bindings, or earn a gilded mark by winning with all four at once.

**The mod interface is in Simplified Chinese.** Once unlocked, the list shows all 54 encounters, including rematches, duos, sparring partners and seven encounters from the Sea of Sorrow update. Expect late-game spoilers.

![The arena showing a gilded four-binding victory against Moss Mother](https://raw.githubusercontent.com/HsJohnY/BellheartArena/v1.2.0/docs/images/arena.png)

## Install

Tested on Windows with the Steam build **1.1.33339** and **BepInEx 5.4.23.2 x64**. Other builds and platforms are untested. Back up your saves and any existing arena records first.

1. Close the game. If needed, extract [BepInEx_win_x64_5.4.23.2.zip](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.2) next to the game executable, run the game once, then exit.
2. Download `BellheartArena-1.2.0.zip` from Releases. Merge its `BepInEx` folder into the game directory.
3. Check that the plugin is at `BepInEx/plugins/BellheartArena/BellheartArena.dll`. Keep a single copy of the DLL.

To update or uninstall, exit the game and replace or remove that DLL. The unlock and arena records will remain.

## Start a rematch

1. After restoring Bellhart, visit the Wishwall to the left of the bench. Choose the bell icon labelled **余响之约** and donate **one Rosary**. This saves the payment and unlocks the arena once per save, across all crests.
2. Stand by the bench or sit down and press **F8** or **L3 + R3**. Close inventory and pause screens first. If you just sat down, the menu opens once the bench finishes saving.
3. Choose an opponent on the left, then press **Enter** or **A** to focus the right-hand setup panel (the left panel dims and the right panel lights up). Move left/right across the four bindings and press **Enter** / **A** to toggle them (or use mouse/shortcuts), then move down to **开始挑战** and press **Enter** / **A** to begin. Press **Esc** / **B** on the right panel to return to the opponent list.
4. After victory or defeat, the game fades back to the bench and reopens the menu focused on **开始挑战** with the same opponent and bindings. Press **Enter** / **A** to retry immediately, press **Up** to adjust bindings, or press **Esc** / **B** to return to the opponent list. **F8** or **L3 + R3** during a fight ends the attempt early.

| Action | Keyboard and mouse | Controller (Xbox layout) |
| --- | --- | --- |
| Open/close the menu or end an attempt | F8 | L3 + R3 |
| Choose a fight / turn page (left panel) | Up / Down, Left / Right, scroll, or click | D-pad or left stick |
| Confirm opponent into setup panel | Enter / Space | A |
| Select & toggle bindings (right panel) | Left / Right + Enter / Space, 1–4, or click | D-pad / left stick + A, or LB / LT / RT / RB |
| Clear bindings (right panel) | 0 or click | Y |
| Start challenge (right panel) | Down to **开始挑战** + Enter / Space, or click | Down to **开始挑战** + A |
| Back to list / close menu | Esc (right -> left, left -> close) | B (right -> left, left -> close) |

## Bindings and marks

| Key | Binding | Effect during the trial |
| --- | --- | --- |
| 1 | 生命锁 · Health | Caps base health at five masks. |
| 2 | 护符锁 · Tools | Disables blue and yellow tools, including extra slots. Red tools and Silk Skills stay equipped. |
| 3 | 灵魂锁 · Silk | Caps Silk at nine, normally enough for one Bind. |
| 4 | 骨钉锁 · Needle | Uses the starting Needle with five base damage. Crest and move multipliers still apply. |

Win without bindings to light the central bell. A win with bindings lights the corresponding symbols. You can collect the four symbols over multiple runs. Only a victory with all four active in one fight gilds the mark.

The arena skips the opening enemy waves in supported fights. Mid-fight summons and phase changes remain. Some fights still require approaching the boss, striking a gong or interacting with an altar. See the [encounter list in Chinese](VALIDATION.md) for specific starting conditions and test coverage.

## Saves and compatibility

The mod uses temporary player and scene data during a trial. It blocks normal saving, achievements and permanent death during the attempt and restores your previous state on return. Loot and story changes stay in the trial. Other mods can still modify gameplay or save files.

Arena progress is stored in `BepInEx/config/BellheartArena.progress.json` by save slot, crest and encounter. Reusing a slot can show the previous character's marks. Moving this file resets arena records for **all** slots. Close the game before managing it.

## Building and credits

Use PowerShell 7 and the .NET SDK (tested with 9.0.101) on Windows with the game and BepInEx installed. Run `.\build.ps1 -Package` from the source directory. The script reads the Steam install location from the registry. Pass `-Game 'path to the game folder'` to override it. See the [source guide](README.md) for details.

HsJohnY designed and playtested the mod. OpenAI Codex generated most of the implementation, the UI drawing code and the text from that direction. The preview is an in-game screenshot.

The mod code, documentation and original UI ornaments are available under the [MIT License](LICENSE). This is an unofficial fan project. The game and game content visible in screenshots belong to their respective owners. The archive includes no game files, mod loader or player saves.
