# Making The Hunter feel smoother

*A look at what was slowing the game down and what I changed. Nothing about the gameplay itself was touched.*

---

## The short version

The game worked, but it did a lot of unnecessary work every frame, and it paused for a moment whenever it saved. Players feel that as small stutters when they shoot, pick up a trophy or buy something.

I fixed that in two files (`HunterGame.cs` and a tiny bit of `Hunt.cs`). Damage, animal behaviour, the story, coins and graphics all work the same as before.

> **A note on honesty:** I haven't run a profiler, so there are no "X% faster" claims here. Everything below explains *why* each change should help. The next step is to measure it in Unity.

---

## How the game is put together

Knowing this makes the fixes easier to follow.

```mermaid
flowchart LR
    A[Player input<br/>mouse and keyboard] --> B[Hunt.cs<br/>game rules and AI]
    B --> C[Cast / Island<br/>builds the 3D shapes in code]
    C --> D[HunterGame.cs<br/>uploads meshes to Unity]
    D --> E[Screen]
    B --> F[Interface.cs<br/>menus and HUD]
    F --> E
    B --> G[(PlayerPrefs<br/>saves)]
```

Most of the world is **drawn from code**, not imported models. That means the game rebuilds animal and character shapes every frame, and the menus and HUD are drawn with Unity's older IMGUI system. Both are fine, but they are easy places to waste time.

---

## What was going wrong, and what I did

### 1. Saving caused a hitch

Every kill, trophy, purchase and settings click saved straight to the Windows registry. Writing to disk in the middle of a frame makes the game freeze for a moment.

```mermaid
flowchart TB
    subgraph Before
        k1[You make a kill] --> s1[Write to disk now]
        s1 --> h1[Frame hitch]
    end
    subgraph After
        k2[You make a kill] --> m2[Remember it in memory]
        m2 --> w2{Menu, pause,<br/>alt-tab, quit,<br/>or 8 seconds passed?}
        w2 -->|yes| d2[Write to disk]
        w2 -->|no| m2
    end
```

Nothing is lost. The values are still set instantly. Only the disk write waits for a calm moment.

### 2. The menus did the same work several times

Unity calls `OnGUI` more than once per frame: once to lay things out, once to draw, and again for every mouse move or key press. The old code ran the full menu and HUD logic on every one of those calls.

```mermaid
flowchart LR
    subgraph Before
        e1[Layout] --> u1[Run all UI code]
        e2[Mouse move] --> u2[Run all UI code]
        e3[Repaint] --> u3[Run all UI code]
        e4[Key press] --> u4[Run all UI code]
    end
    subgraph After
        f1[Layout] --> x1[Skip]
        f2[Mouse move] --> x2[Skip]
        f3[Repaint] --> v3[Run UI code]
        f4[Left click] --> v4[Run UI code]
    end
```

Drawing only happens on *Repaint*, and buttons only need the left click. Everything else is skipped.

### 3. Text created a lot of garbage

Every label on screen built a brand new text style, every frame. With a busy HUD that is hundreds of throwaway objects per second, and Unity has to stop and clean them up now and then. That cleanup is a common cause of random micro-stutters.

Now there is one style per font size, created once and reused.

### 4. A fixed 75 fps cap and no vsync

The game was locked at 75 frames per second with vsync off. On a 60 Hz or 144 Hz screen that doesn't line up, which causes tearing and uneven frame pacing.

It now follows the monitor's refresh rate with vsync on.

### 5. Smaller savings

| Change | Why it helps |
|---|---|
| The aim target is found once per frame | It used to be searched for several times (crosshair, HUD, attack check). |
| `ready` in `Hunt.cs` looks up the target at most once | Same result as before, fewer searches through every animal and tree. |
| The index list for each mesh is built once and reused | It was being rebuilt for every character mesh, every frame. |
| Renderer lookups are cached, and unneeded `SetActive` calls are skipped | Removes repeated `GetComponent` work. |
| Animals that have fully faded away are skipped | They were still uploading empty meshes. |

---

## What each level costs the game

The test harness reports how many triangles are rebuilt every frame (animals, guards, leaves, rain and effects). The ground is built once, so this is the part that affects smoothness.

| Map | Rebuilt per frame | Terrain (built once) |
|---|---|---|
| The Edge | 18,842 | 177,090 |
| Mist River | 35,148 | 177,090 |
| Ember Camp | 39,178 | 177,090 |

Ember Camp redraws about twice as much each frame as The Edge, so per-frame savings matter most there and on Mist River.

Simulated results from the same harness (time to win in seconds, health left). They are identical before and after my changes, which is the evidence that balance was not touched:

| Map | Easy | Medium | Hard |
|---|---|---|---|
| The Edge | 9.8 s, 100 HP | 13.1 s, 100 HP | 31.2 s, 55 HP |
| Mist River | 11.2 s, 100 HP | 17.3 s, 90 HP | 28.1 s, 55 HP (won on the 2nd route) |
| Ember Camp | 10.4 s, 100 HP | 37.7 s, 95 HP | 25.3 s, 100 HP (won on the 2nd route) |

---

## Animation and camera smoothing (v1.3.0)

Characters and animals are animated by formulas, not authored clips, and most values flipped instantly: legs went from still to full swing the moment something started moving, bodies turned in a single frame, and the aim and crouch poses popped. The fix is the same idea everywhere: move toward the target value a little each frame (easing) instead of jumping.

```mermaid
flowchart LR
    subgraph Before
        a1[Key pressed] --> b1[Legs at full swing<br/>this frame]
    end
    subgraph After
        a2[Key pressed] --> b2[Gait rises smoothly<br/>over about 0.3 s] --> c2[Full swing]
    end
```

| What | Before | Now |
|---|---|---|
| Player walk, run, stop | Stride jumped on and off | Eases in and out, and stride length follows speed |
| Aim with the bow | Arm snapped up on right-click | Raises and lowers smoothly |
| Crouch | Body bent in one frame | Bends and stands gradually |
| Animals and guards | Stride on/off, heading snapped when they turned | Same easing, plus a turn rate limit on the drawn heading |
| Camera near trees | Pulled in and out with a pop | Pulls in instantly (so it never clips) but eases back out |
| Title screen | Allocated a new deer every frame | Reuses one |

The smoothed heading is visual only. The real heading that the AI uses for sight and movement is untouched, so animals notice you exactly as before.

### How I checked it
- The project compiles in Unity 6000.0.85f2 with no errors, and the built exe starts and draws the menu.
- The rules test suite passes 684 of 684, with the same HP and timings as the original `Tests/Results.txt`. That is evidence the gameplay is unchanged.
- I have not watched the motion myself, so how it *feels* still needs a human playtest.

---

## What did *not* change

- Damage, ranges, rewards, difficulty modes
- Animal AI, wind and scent
- The story, endings and crew unlocks
- Save data format (old saves still load)
- How anything looks

---

## What still needs checking

- [ ] Open the project in Unity and confirm there are no compile errors
- [ ] Play each map and a story chapter
- [ ] Try pausing, alt-tabbing and quitting right after a purchase, to confirm saves still land
- [ ] Run the tests in `Tests/` (they need internet for NuGet; earlier result was 684 of 684 passing)
- [ ] Use the Unity Profiler before and after to get real numbers

---

## Ideas for later

Only worth doing once profiling shows they matter:

1. **Update far-away animals less often.** Characters are rebuilt from code every frame, so animals the player can't see could update every few frames.
2. **Move the HUD to Unity's newer UI** (uGUI or UI Toolkit). IMGUI is the heaviest part of the interface.
3. **Trim the moving effects.** The drifting leaves, fireflies and rain are rebuilt as geometry every frame, so a particle system could do that more cheaply.

---

*Files changed: `Assets/Scripts/HunterGame.cs`, `Assets/Scripts/Hunt.cs`.*
