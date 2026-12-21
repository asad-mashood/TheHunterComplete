# Changelog

Every release of The Hunter, newest first. Download builds from the [releases page](https://github.com/asad-mashood/TheHunterComplete/releases).

| Version | Date | In one line |
|---|---|---|
| [v1.4.0](#v140--2026-12-21) | 21 Dec 2026 | Second story, One Night Out, at COMSATS Wah |
| [v1.3.0](#v130--2026-12-20) | 20 Dec 2026 | Smoother animation and camera |
| [v1.2.0](#v120--2026-12-20) | 20 Dec 2026 | First packaged build, fewer stutters |
| [v1.1-cloud](#v11-cloud--2026-12-17) | 17 Dec 2026 | Optional cloud saves between two PCs |
| [v1.0-laptop](#v10-laptop--2026-12-17) | 17 Dec 2026 | First version on GitHub |

---

## v1.4.0 – 2026-12-21

### Added
- A second story, **One Night Out**, in 12 steps. It starts in a classroom at COMSATS Wah after the last class of the semester, goes through the faculty room and the car park, drives out to the jungle for a hunt, a river rescue, a barbecue, a night watch and the tents, and drives home at sunrise. The full list of steps is in [docs/GAME_FLOW.md](docs/GAME_FLOW.md#7-story-2-one-night-out).
- The COMSATS Wah campus, at dusk and at sunrise: academic block, red brick block, main gate, path lamps, car park, classroom and faculty room.
- Five new characters, each with their own look: Hamza, Bilal, Mahnoor, Dr Faisal Azam and Ma'am Musarrat. You play a student in a navy jacket with a backpack.
- A night sky with stars and a moon, lit windows and lamps, and firelight at camp.
- Camp details: string lights, a lantern, a chai kettle, a firewood stack and a mat.
- A bonfire scene where everyone sits and eats, and a separate night scene in the tent.
- 1,500 coins the first time you finish One Night Out.

### Changed
- Conversations in One Night Out play by themselves when you reach someone. `E` now only skips.
- After a story hunt the next step starts by itself.
- The friends talk to each other during both drives.

### Tests
- The rule tests now play through the whole new story: 1057 of 1057 checks pass. The results for the original hunts are unchanged.

---

## v1.3.0 – 2026-12-20

### Changed
- The player's walk, run and stop ease in and out instead of snapping. Stride length follows speed.
- Aiming with the bow and crouching blend smoothly into and out of the pose.
- Animals and caretakers use the same easing, and they turn smoothly instead of in one frame.
- The camera still pulls in at once when something is in the way, but now eases back out.
- The title screen no longer builds a new deer every frame.

### Tests
- 684 of 684 checks pass with the same health and timings as before, so gameplay did not change.

---

## v1.2.0 – 2026-12-20

### Added
- The first packaged Windows build, `TheHunter_Windows.zip`.
- The MIT license, a screenshot and this changelog.

### Changed
- Saving waits for a quiet moment (a menu, pause, alt-tab, quitting, or 8 seconds) instead of writing to disk in the middle of a frame. This removes the small freeze after kills and purchases.
- The menus and HUD only run their code when Unity actually draws or a button is clicked.
- Text styles are created once and reused instead of every frame.
- Vsync replaces the fixed 75 fps cap.
- The README was rewritten with diagrams, a controls table and run instructions.

Details: [Performance_Report.md](Performance_Report.md).

---

## v1.1-cloud – 2026-12-17

### Added
- An optional Windows launcher, `CloudPlay.exe`, that keeps your progress in sync between two PCs through a private GitHub repository. It asks which copy to keep if both PCs changed. See [CloudLauncher/README.md](CloudLauncher/README.md).

---

## v1.0-laptop – 2026-12-17

### Added
- The first version of the game on GitHub: three maps (The Edge, Mist River and Ember Camp), the difficulty modes, Endless, 13 hunters, the shop and the field journal.
- The first story, **After the Flood**, with 15 steps, two money choices and four endings.
- Laptop, Balanced and Ultra graphics. Ultra renders at 3840 × 2160 even on smaller screens.
