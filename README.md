# The Hunter: After the Flood

A stealth hunting game made in Unity. A flood has cut off three camps in Kala Valley, and you are the one who can get food and medicine to them. Hunt carefully, because the animals smell you on the wind and the valley guards are watching.

You can play it as a free hunt on any of three maps, or follow the story, which has four different endings depending on what you do with your pay.

---

## What you do

```mermaid
flowchart LR
    A[Home<br/>answer the radio] --> B[The Edge<br/>first hunt, meet Kael]
    B --> C[Bram's stall<br/>sell meat, buy boots]
    C --> D[Mist River<br/>rescue Mira]
    D --> E{Nara's offer<br/>fund a second boat<br/>or keep 500 coins?}
    E --> F[Ember Camp<br/>light the beacon]
    F --> G{Kael's offer<br/>build a shelter<br/>or keep 700 coins?}
    G --> H[Call home<br/>one of four endings]
```

Two choices near the end decide which ending you get, so it is worth thinking about what the money is for.

---

## The three places

| Map | What it feels like |
|---|---|
| **The Edge** | Sunny woodland path. The easy place to learn. |
| **Mist River** | Rain and thick cover. Animals notice you less. |
| **Ember Camp** | Dusk, campfires and a village. |

All three share the same valley terrain. They just start in different spots with their own weather, light and wildlife.

---

## How hunting works

Animals react to what you do, not just how close you are.

```mermaid
flowchart TB
    subgraph What_alerts_them
        s1[Being seen] --> alert
        s2[Wind carrying your scent] --> alert
        s3[Running or noisy shots] --> alert
        s4[Standing in the open] --> alert
    end
    subgraph What_helps_you
        h1[Crouching] --> calm
        h2[Staying still to build focus] --> calm
        h3[Hiding behind trees and rocks] --> calm
        h4[Staying downwind] --> calm
    end
    alert[Animals run, guards come for you]
    calm[A clean shot and a bigger reward]
```

Guards protect the wildlife. If one gets close you get a short warning before it hits, so you have time to dodge.

### Difficulty

| Mode | Animals to hunt | Guards | Damage per hit |
|---|---|---|---|
| Easy | 3 | 3 | 5 |
| Medium | 5 | 4 | 10 |
| Hard | 7 | 5 | 20 |
| Expert | 9 | 5 | 24 |
| Master | 11 | 5 | 28 |
| Endless | never ends | 4 | rises with every kill |

---

## Controls

| Action | Keys |
|---|---|
| Move | `WASD` or arrow keys |
| Run / Crouch | `Shift` / `Ctrl` |
| Look | Mouse (or `Q` and `R` to turn) |
| Jump / Call animals | `Space` / `T` |
| Bow / Knife | `1` / `2` |
| Steady your aim | Right mouse |
| Shoot | Left click or `F` |
| Pick up trophy, talk, use | `E` |
| Map | `Tab` |
| Shop | `B` |
| Pause | `P` or `Esc` |

The full list is in [`Assets/Documentation/FieldGuide.txt`](Assets/Documentation/FieldGuide.txt).

---

## Run it yourself

1. Install **Unity 6000.0.85f2** and the *Windows Build Support* module from Unity Hub.
2. Clone this repo (or download the zip).
3. In Unity Hub choose **Add project from disk** and pick the folder that contains `Assets`, `Packages` and `ProjectSettings`.
4. Open `Assets/Scenes/Jungle.unity` and press Play.

Your saves, coins and graphics settings are stored on your own computer, not in the repo, so a fresh copy starts from scratch.

### Graphics settings

| Setting | Resolution | Good for |
|---|---|---|
| Laptop | 1280 × 720 | Older or weaker machines |
| Balanced | 1920 × 1080 | Most laptops |
| Ultra | 3840 × 2160 | Strong GPUs. On smaller screens it scales down. |

In the editor the resolution just follows the Game view.

---

## Under the hood

Most of the world is built from code instead of imported models: trees, animals, the lodge and the characters are all generated as meshes at runtime. The game rules live in plain C# (`Hunt.cs`), separate from anything Unity-specific, which is why they can be tested on their own.

| File | Job |
|---|---|
| `Hunt.cs` | Rules, animal AI, scoring, story progress |
| `Island.cs` | Builds terrain, trees and characters |
| `Interface.cs` | Menus and HUD |
| `HunterGame.cs` | Connects it all to Unity: input, camera, audio, saving |

Recent speed-ups are written up in [`Performance_Report.md`](Performance_Report.md).

### Tests

The rules have a separate .NET 8 test project. Run `dotnet run` inside `Tests`. The latest results are in `Tests/Results.txt`.

### Cloud saves on Windows

See [`CloudLauncher/README.md`](CloudLauncher/README.md).

---

## Credits

Asset sources and licences are listed in [`Credits.txt`](Credits.txt).
