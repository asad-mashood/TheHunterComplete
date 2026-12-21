<div align="center">

# The Hunter: After the Flood

**A stealth hunting game in a low-poly valley, with a story that ends four different ways.**

![Unity](https://img.shields.io/badge/Unity-6000.0.85f2-222?logo=unity&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows-0078d4)
![License](https://img.shields.io/badge/license-MIT-green)
![Language](https://img.shields.io/badge/code-C%23-9b4f96)

[**Download for Windows**](https://github.com/asad-mashood/TheHunterComplete/releases/latest) · [Run from source](#run-it-yourself) · [Performance notes](Performance_Report.md) · [Final report (PDF)](docs/The_Hunter_Final_Report.pdf)

<img src="docs/screenshot-menu.png" alt="The Hunter main menu with a deer grazing in the forest" width="860">

</div>

---

## About

A flood has cut off three camps in Kala Valley, and you are the one who can get food and medicine to them. Hunt carefully, because the animals smell you on the wind and the valley guards are watching.

You can play a free hunt on any of three maps, or follow one of two stories. **After the Flood** has four different endings depending on what you do with your pay. **One Night Out** starts at COMSATS University, Wah Campus, after the last class of the semester and ends back there the next morning.

| | |
|---|---|
| **3** maps + campus | The Edge, Mist River, Ember Camp, and COMSATS Wah |
| **6** difficulty modes | Easy up to Master, plus Endless |
| **2** stories | After the Flood (15 steps, four endings) and One Night Out (12 steps) |
| **13** playable characters | Unlock them as you win |

## Play it now

1. Open the [latest release](https://github.com/asad-mashood/TheHunterComplete/releases/latest).
2. Download `TheHunter_Windows.zip` and unzip it anywhere.
3. Run `TheHunter.exe`.

No Unity needed. If your laptop struggles, pick **Laptop** under Settings → Graphics.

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

### Second story: One Night Out

It's 5:40 PM at COMSATS Wah and the last class of the semester has just ended. Hamza wants to go on a shikar tonight. You get a teacher to come along, pile into Bilal's car and drive up into the hills. You hunt for the barbecue, handle a medical emergency, sit round the bonfire eating kebabs, chase wild boars out of camp, spend the night whispering in the tent and drive home at sunrise. Conversations play on their own when you walk up to someone, so you are not pressing E all the time.

```mermaid
flowchart LR
    A[Classroom<br/>Hamza's idea] --> B[Faculty room<br/>Dr Faisal Azam joins]
    B --> C[Campus at dusk<br/>Bilal's car]
    C --> D[Drive out<br/>through the main gate]
    D --> E[Jungle hunt<br/>3 animals, watch the wardens]
    E --> F[Emergency<br/>Hamza hurt at the river,<br/>30 seconds to reach him]
    F --> G[Barbecue<br/>round the bonfire]
    G --> H[Night watch<br/>drive off wild boars]
    H --> I[Tent<br/>sleep]
    I --> J[Sunrise drive<br/>back to Wah]
    J --> K[Goodbyes on the steps<br/>the day ends]
```

| Who | Role on the night |
|---|---|
| **You** | Student. Navy jacket, backpack, red trainers |
| **Hamza** | Orange hoodie and a backwards cap. Came up with the plan, then twists his ankle on the river rocks |
| **Bilal** | Leather jacket, beard, sunglasses on his head. Has the car, so he drives |
| **Mahnoor** | Lavender kurta, teal dupatta, side braid. Keeps the first watch and spots a shooting star |
| **Dr Faisal Azam** | Tweed blazer, tie, glasses, grey beard. Says yes to the trip and runs the grill |
| **Ma'am Musarrat** | Hijab, long coat, red first-aid pouch. Patches Hamza up |

The campus is built in code like the rest of the game: an academic block with lit windows, a red brick block with the COMSATS sign, the main gate, path lamps, a car park, a classroom and a faculty room. Night has its own sky with stars, a moon and firelight at camp.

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
| `Island.cs` | Builds terrain, trees and characters, the car and the camp |
| `Campus.cs` | Builds COMSATS Wah for One Night Out |
| `Interface.cs` | Menus and HUD |
| `HunterGame.cs` | Connects it all to Unity: input, camera, audio, saving |

Recent speed-ups are written up in [`Performance_Report.md`](Performance_Report.md). The full course report (proposal, the game as built, both stories, testing and references) is in [`docs/The_Hunter_Final_Report.pdf`](docs/The_Hunter_Final_Report.pdf).

### Tests

The rules have a separate .NET 8 test project. Run `dotnet run` inside `Tests`. The latest results are in `Tests/Results.txt`.

### Cloud saves on Windows

See [`CloudLauncher/README.md`](CloudLauncher/README.md).

---

### Repo layout

```
Assets/
  Scripts/        game code
  Editor/         build menu (Hunter > Build Windows)
  Scenes/         Jungle.unity, the only scene
  Resources/      textures, audio, level data
  Models/ Prefabs/ Materials/ Settings/
  Documentation/  field guide and asset index
CloudLauncher/    Windows cloud-save helper
Tests/            .NET 8 rules tests
docs/             screenshots
```

To make a Windows build yourself, open the project and use **Hunter → Build Windows**. It writes to `Build/`.

---

## License and credits

The code and original assets are under the [MIT license](LICENSE). Third-party models, sounds, fonts and textures keep their own licenses, listed in [`Credits.txt`](Credits.txt).
