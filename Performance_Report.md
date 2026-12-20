# The Hunter – Responsiveness Report

Project: The Hunter – After the Flood (Unity 6000.0.85f2)
Files changed: `Assets/Scripts/HunterGame.cs`, `Assets/Scripts/Hunt.cs`
Backup of originals: `Downloads/TheHunter_backup/Scripts`

## 1. Game overview
A hunting and stealth game set in Kala Valley. Wind, scent, sight and noise drive animal and guard reactions. It has three maps (The Edge, Mist River, Ember Camp), six difficulty modes including Endless, a 15-chapter story with four endings, a shop, a crew roster and badges. The world and characters are generated in code each frame and drawn through IMGUI. Saves use PlayerPrefs.

## 2. Problems found and fixes

| # | Problem | Fix |
|---|---------|-----|
| 1 | `PlayerPrefs.Save()` (a registry write) ran on every kill, trophy, purchase and settings click, causing frame hitches. | Values are still set instantly. Disk write is deferred to menus, pause, focus loss, quit, or every 8 s in play. |
| 2 | UI code ran for every IMGUI event (Layout, mouse move, keys), about double the needed work. | `OnGUI` now handles only Repaint and left mouse press. |
| 3 | A new `GUIStyle` was allocated for every label every frame (garbage collection spikes). | One cached style per font size. |
| 4 | Fixed 75 fps cap with vsync off (tearing, uneven pacing). | Vsync on, frame cap removed, so the game matches monitor refresh. |
| 5 | Per-frame mesh upload rebuilt an index list for every mesh. | A shared index array is reused. |
| 6 | Renderer lookups and `SetActive` calls every frame. Fully faded dead animals still uploaded empty meshes. | Renderers cached, redundant calls skipped, faded actors skipped. |
| 7 | Aim target searched several times per frame (reticle, HUD, `ready`). | Computed once in `Update`. `ready` now looks it up at most once. |

## 3. Behavior
Gameplay rules, balance, saves and visuals are unchanged. `Hunt.ready` keeps the same logic.

## 4. Verification status
- Not yet compiled in Unity and not play-tested.
- The .NET test harness in `Tests/` could not restore NuGet packages offline, so it was not run.
- No frame-time measurements were taken, so no speed-up figures are claimed.

## 5. Suggested next steps
1. Open the project in Unity, check the console for errors, and play each map.
2. Run `dotnet run` in `Tests/` with internet access (previous result: 684/684 checks).
3. Profile with Unity Profiler to quantify gains.
4. Possible further work: throttle character mesh regeneration for distant animals, and move the HUD to uGUI or UI Toolkit.
