# Changelog

## v1.3.0
- Smoother animation everywhere: the player's walk, run and stop, aiming with the bow and crouching all ease in and out instead of snapping.
- Animals and guards get the same easing, and their drawn heading turns smoothly.
- Camera eases back out after passing an obstacle instead of popping.
- Rules tests still pass 684 of 684 with identical results, so gameplay is unchanged.
- Windows build (`TheHunter_Windows.zip`) rebuilt with all of the above.

## v1.2.0
- First packaged Windows build (`TheHunter_Windows.zip`).
- Performance pass: saves no longer stall gameplay, menus and HUD do less work per frame, text styles are reused, vsync replaces the fixed 75 fps cap. Details in [Performance_Report.md](Performance_Report.md).
- README rewritten with diagrams, a controls table and run instructions.
- Added MIT license.
