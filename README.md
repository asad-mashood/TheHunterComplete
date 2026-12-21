<div align="center">

# The Hunter

**A third-person stealth hunting game made in Unity 6 for CSC335 Game Design at COMSATS University Islamabad, Wah Campus.**

![Unity](https://img.shields.io/badge/Unity-6000.0.85f2-222?logo=unity&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows-0078d4)
![Language](https://img.shields.io/badge/code-C%23-9b4f96)
![Tests](https://img.shields.io/badge/rule%20checks-1057%20passing-2e7d32)
![License](https://img.shields.io/badge/license-MIT-green)

[Download for Windows](https://github.com/asad-mashood/TheHunterComplete/releases/latest) ·
[Complete game flow](docs/GAME_FLOW.md) ·
[Final report (PDF)](docs/The_Hunter_Final_Report.pdf) ·
[Changelog](CHANGELOG.md)

<img src="docs/screenshot-menu.png" alt="The Hunter main menu" width="860">

</div>

## Contents

- [About the game](#about-the-game)
- [Download and play](#download-and-play)
- [Game flow](#game-flow)
- [The two stories](#the-two-stories)
- [How a hunt works](#how-a-hunt-works)
- [Maps and difficulty](#maps-and-difficulty)
- [Shop, hunters and rewards](#shop-hunters-and-rewards)
- [Controls](#controls)
- [Screenshots](#screenshots)
- [Open the project in Unity](#open-the-project-in-unity)
- [How the code is organised](#how-the-code-is-organised)
- [Testing](#testing)
- [Team](#team)
- [Documents](#documents)
- [Credits and license](#credits-and-license)

## About the game

You hunt animals in Kala Valley, a low-poly forest valley, while masked caretakers guard the wildlife and come after you if they spot you. Animals notice you by sight, scent, sound and movement, so you have to crouch, stay downwind, use cover and hold still before you shoot.

| What's in it | |
|---|---|
| 3 maps | The Edge, Mist River and Ember Camp, plus the COMSATS Wah campus |
| 6 difficulty modes | Easy, Medium, Hard, Expert, Master and Endless |
| 2 stories | *After the Flood* (15 steps, four endings) and *One Night Out* (12 steps) |
| 13 hunters | One free, one from the story, eleven to unlock |
| Shop | Reserve arrows, four extra weapons and longer-lasting tracks |

## Download and play

1. Open the [latest release](https://github.com/asad-mashood/TheHunterComplete/releases/latest).
2. Download the `TheHunter_Windows` zip file and unzip it anywhere.
3. Double-click `TheHunter.exe`. You don't need to install anything.

If the game runs slowly, open **Settings** and choose **Laptop** graphics.

## Game flow

This is the short version. [docs/GAME_FLOW.md](docs/GAME_FLOW.md) has every screen, every story step, the shop prices, the unlock table and the reward numbers.

```mermaid
flowchart TB
    START([Open TheHunter.exe]) --> MENU[Main menu]
    MENU --> FREE[Play: pick difficulty]
    MENU --> MAPS[Level select: pick or buy a map]
    MENU --> S1[After the Flood]
    MENU --> S2[One Night Out]
    MENU --> END[Endless]
    MENU --> SIDE[Hunters, shop, journal, settings]
    FREE --> HUNT
    S1 --> HUNT
    S2 --> HUNT
    END --> HUNT
    MAPS --> MENU
    SIDE --> MENU
    HUNT[Hunt] -->|quota met| WON[Won: coins, points, level up]
    HUNT -->|health 0| LOST[Lost: retry]
    WON --> MENU
    LOST --> HUNT
    WON -->|in a story| NEXT[Next story step] --> HUNT
```

A free hunt goes like this:

1. Choose a difficulty. The map is whichever one you picked last in Level select.
2. Find tracks and animals on the mini-map (`Tab` opens the full map).
3. Sneak up. Crouch, stay downwind and keep trees between you and the caretakers.
4. Stand still to build focus, then shoot with the bow or move in with the knife.
5. Walk to the gold trophy and press `E` to collect it.
6. Repeat until you reach the quota. The Won screen shows your score and coins.
7. If your health reaches 0 you get the Lost screen and can retry.

## The two stories

### After the Flood

A flood has cut off three camps in Kala Valley. You carry medicine to your sister Mira, hunt for the people waiting on food, and twice decide whether to keep your pay or spend it on someone else.

```mermaid
flowchart LR
    A[Home<br/>answer the radio] --> B[The Edge<br/>meet Kael, hunt 3]
    B --> C[Bram's stall<br/>get paid, buy boots]
    C --> D[Mist River<br/>find Mira, hunt 5]
    D --> E{Nara<br/>fund a boat or<br/>keep 500 coins}
    E --> F[Ember Camp<br/>light the beacon, hunt 7]
    F --> G{Kael<br/>build a shelter or<br/>keep 700 coins}
    G --> H[Home<br/>call Mira]
    H --> I[One of four endings]
```

| You paid for the boat? | You built the shelter? | Ending |
|---|---|---|
| No | No | A table for one |
| Yes | No | The second crossing |
| No | Yes | A light in the pass |
| Yes | Yes | The long table |

Finishing it the first time gives 1,000 coins.

### One Night Out

The second story is set at COMSATS University, Wah Campus. It's 5:40 PM, the last class of the semester has just ended, and Hamza wants to go on a shikar tonight.

<img src="docs/screenshots/night-07-bonfire.jpg" alt="The crew around the bonfire" width="860">

| # | Step | # | Step |
|---|---|---|---|
| 1 | Talk to Hamza in the classroom | 7 | Reach Hamza at the river in 30 seconds |
| 2 | Find Dr Faisal Azam in the faculty room | 8 | Barbecue round the bonfire |
| 3 | Meet Bilal at his car | 9 | Drive off two wild boars |
| 4 | Drive out through the main gate | 10 | Sleep in the tent |
| 5 | Hunt three animals for the barbecue | 11 | Drive back at sunrise |
| 6 | Get the first-aid kit, Hamza is hurt | 12 | Say goodbye at the main block |

The crew is Hamza, Bilal, Mahnoor, Dr Faisal Azam and Ma'am Musarrat. Conversations play by themselves when you walk up to someone (`E` skips them), and the story moves on by itself after each hunt. Finishing it the first time gives 1,500 coins.

## How a hunt works

```mermaid
flowchart LR
    subgraph Gives_you_away
        a1[Standing in view]
        a2[Wind blowing your scent to them]
        a3[Running or jumping]
        a4[Shooting or missing]
    end
    subgraph Keeps_you_hidden
        b1[Crouching]
        b2[Staying downwind]
        b3[Crouching beside a tree or rock]
        b4[Standing still]
    end
```

- **Animals** run about 8 m when they notice you. A missed shot scares off every animal within 16 m.
- **Caretakers** see about 13 m. When you get close, a red ring appears and they wind up before they strike, so you have time to step away. After a hit you can't be hit again for about 1.5 seconds. Each one takes two hits to put down.
- **Focus** builds while you stand still, and faster while you aim. A shot with full focus on an animal that hasn't noticed you counts as **Pristine** and gives extra points and coins.

## Maps and difficulty

| Map | Cost | Setting |
|---|---|---|
| The Edge | Free | Sunlit meadow, the place to learn |
| Mist River | 300 coins | Rain and river cover; animals notice you less |
| Ember Camp | 600 coins | Dusk, campfires and village paths |

| Mode | Animals | Caretakers | Strike range | Damage per hit |
|---|---|---|---|---|
| Easy | 3 | 3 | 3 m | 5 |
| Medium | 5 | 4 | 5 m | 10 |
| Hard | 7 | 5 | 8 m | 20 |
| Expert | 9 | 5 | 8 m | 24 |
| Master | 11 | 5 | 8 m | 28 |
| Endless | no limit | 4 | grows | rises with every kill |

## Shop, hunters and rewards

| Reward | Coins |
|---|---|
| Deer | 100 |
| Boar | 150 |
| Pristine shot | +50 |
| Picking up a trophy | +25 |
| Kill badges at 50 to 1,000 kills | 100 to 2,000 |

| Shop item | Price |
|---|---|
| 5 reserve arrows | 60 |
| Trail memory (tracks last twice as long) | 300 |
| Sunflare / Frostwing / Orchid / Aurora | 350 / 700 / 950 / 1,350 |

Each win raises your level by one. New hunters need a minimum level and cost between 250 and 2,750 coins. Any hunter you own from Rino onwards can walk with you as a bodyguard and block one caretaker hit every 15 seconds. The full table is in [docs/GAME_FLOW.md](docs/GAME_FLOW.md#9-shop-hunters-and-unlocks).

## Controls

| Action | Key |
|---|---|
| Move | `W` `A` `S` `D` or arrow keys |
| Look around | Mouse (`Q` and `R` also turn) |
| Run | `Shift` |
| Crouch | `Ctrl` |
| Jump | `Space` |
| Bow / knife | `1` / `2` |
| Bought weapons | `3` to `6` |
| Steady aim | Hold right mouse |
| Shoot or strike | Left mouse or `F` |
| Collect, talk, skip | `E` |
| Give to others (story choices) | `G` |
| Animal call | `T` |
| Map | `Tab` |
| Shop | `B` (or `I` on the menu) |
| Change hunter | `C` on the menu or pause screen |
| Show the cursor | Hold `Alt` |
| Mute | `M` |
| Pause | `P` or `Esc` |

## Screenshots

| | |
|---|---|
| ![Classroom](docs/screenshots/night-01-classroom.jpg) | ![Car park](docs/screenshots/night-03-car-park.jpg) |
| Classroom, the start of One Night Out | Meeting Bilal in the car park |
| ![Jungle hunt](docs/screenshots/night-05-jungle-hunt.jpg) | ![River rescue](docs/screenshots/night-06-river-rescue.jpg) |
| Hunting at dusk, with the HUD and mini-map | Racing the 30-second timer to reach Hamza |
| ![Tent](docs/screenshots/night-08-tent.jpg) | ![Sunrise drive](docs/screenshots/night-09-sunrise-drive.jpg) |
| The night in the tent | Driving back to Wah at sunrise |

## Open the project in Unity

1. Install **Unity 6000.0.85f2** from Unity Hub, with **Windows Build Support**.
2. Clone the repo:
   ```
   git clone https://github.com/asad-mashood/TheHunterComplete.git
   ```
3. In Unity Hub choose **Add → Add project from disk** and select the cloned folder.
4. Open `Assets/Scenes/Jungle.unity` and press **Play**.
5. To make your own Windows build, use the menu **Hunter → Build Windows**. It writes to the `Build/` folder.

Your saves and settings are stored on your own computer, not in the repo, so a fresh clone starts from zero.

## How the code is organised

Nearly everything in the world is built from code at runtime: the valley, trees, huts, animals, people, the car and the whole campus. The game rules are plain C# with no Unity code in them, so they can be tested without opening Unity.

```mermaid
flowchart LR
    IN[Keyboard and mouse] --> HG[HunterGame.cs<br/>Unity bridge]
    HG --> HUNT[Hunt.cs<br/>rules, AI, stories, shop]
    HUNT --> ISL[Island.cs + Campus.cs<br/>build the meshes]
    HUNT --> UI[Interface.cs<br/>menus and HUD]
    ISL --> HG
    UI --> SCREEN[Screen]
    HG --> SCREEN
    HG --> SAVE[(Saves on your PC)]
    TESTS[Tests/Program.cs] -.checks.-> HUNT
```

| File | Lines | Job |
|---|---|---|
| `Assets/Scripts/Island.cs` | 1,145 | Builds the valley, trees, animals and characters |
| `Assets/Scripts/Hunt.cs` | 679 | Game rules, animal and caretaker AI, both stories, shop and unlocks |
| `Assets/Scripts/Interface.cs` | 662 | Every menu and the HUD |
| `Assets/Scripts/HunterGame.cs` | 449 | Input, camera, audio and saving |
| `Assets/Scripts/Campus.cs` | 292 | The COMSATS Wah campus for One Night Out |
| `Tests/Program.cs` | 583 | Automated rule checks |

```
Assets/
  Scripts/         game code (above)
  Editor/          the Hunter > Build Windows menu
  Scenes/          Jungle.unity, the only scene
  Resources/       textures, sounds, animal meshes, shaders, font
  Documentation/   field guide, credits and asset index
CloudLauncher/     optional cloud-save helper for Windows
Tests/             .NET 8 rule tests
docs/              game flow, final report, screenshots
```

## Testing

We tested in two ways.

**Playtesting.** Every map was played on Easy, Medium and Hard on the Windows build, along with an Endless run and the stories. The results are in section 31 of the [final report](docs/The_Hunter_Final_Report.pdf).

**Automated rule checks.** `Tests/Program.cs` runs the game rules without Unity and checks 1,057 results, including quotas, damage, rewards, unlocks, saving, every step of both stories and all four endings. To run it, install the .NET 8 SDK and type:

```
cd Tests
dotnet run
```

The last run's output is saved in [`Tests/Results.txt`](Tests/Results.txt).

## Team

CSC335 Game Design, COMSATS University Islamabad, Wah Campus. Instructor: Huma Farooq.

| Member | Reg. no. | Role |
|---|---|---|
| Muhammad Asad Mashood | FA23-BAI-039 | Producer and lead programmer |
| Sheema Loreen | FA22-BCS-077 | AI programmer |
| Malaika Mumtaz | FA23-BAI-001 | Level and environment designer |
| Haiqa Waheed | FA23-BAI-041 | Art, animation and assets |
| Pakiza Hassan | FA23-BAI-034 | UI, audio, QA and documentation |

## Documents

| Document | What's in it |
|---|---|
| [docs/GAME_FLOW.md](docs/GAME_FLOW.md) | Every screen, story step, ending, price and reward |
| [docs/The_Hunter_Final_Report.pdf](docs/The_Hunter_Final_Report.pdf) | The full course report: proposal, the game as built, testing, team and references |
| [Performance_Report.md](Performance_Report.md) | What was changed in v1.2.0 to stop stutters |
| [CHANGELOG.md](CHANGELOG.md) | What changed in each version |
| [Assets/Documentation/FieldGuide.txt](Assets/Documentation/FieldGuide.txt) | The in-game field guide |
| [CloudLauncher/README.md](CloudLauncher/README.md) | Optional cloud saves between two PCs |

## Credits and license

Our code and original assets are under the [MIT license](LICENSE). Third-party assets keep their own licenses:

| Asset | Source | License |
|---|---|---|
| Deer animation clips | Quaternius | CC0 |
| Rabbit, goat, cow, wolf meshes | Polyfork | CC BY 4.0 |
| Ground, path and bark textures | Poly Haven | CC0 |
| Footstep and impact sounds | Kenney | CC0 |
| Bebas Neue font | Dharma Type | SIL OFL 1.1 |

The full list is in [`Credits.txt`](Credits.txt).
