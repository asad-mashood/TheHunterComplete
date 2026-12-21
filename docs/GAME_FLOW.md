# The Hunter: complete game flow

This file walks through the whole game in the order a player sees it: from opening the exe, through every menu, a normal hunt, both stories and every ending. The numbers here come straight from the code (`Assets/Scripts/Hunt.cs` and `Interface.cs`), so if you change the code, change this file too.

**Contents**

1. [From launch to the main menu](#1-from-launch-to-the-main-menu)
2. [The main menu](#2-the-main-menu)
3. [Free hunt](#3-free-hunt)
4. [What happens during a hunt](#4-what-happens-during-a-hunt)
5. [Winning, losing and rewards](#5-winning-losing-and-rewards)
6. [Story 1: After the Flood](#6-story-1-after-the-flood)
7. [Story 2: One Night Out](#7-story-2-one-night-out)
8. [Endless mode](#8-endless-mode)
9. [Shop, hunters and unlocks](#9-shop-hunters-and-unlocks)
10. [Field journal and badges](#10-field-journal-and-badges)
11. [Settings and saving](#11-settings-and-saving)
12. [Every screen in one picture](#12-every-screen-in-one-picture)

---

## 1. From launch to the main menu

1. Double-click `TheHunter.exe`.
2. The game loads `Jungle.unity`, the only scene. The valley, trees, animals and people are all built in code at this point, so there is no long loading screen.
3. Your saved coins, unlocks, story progress and settings are read from your computer.
4. The main menu opens, with the valley moving in the background.

---

## 2. The main menu

<img src="screenshot-menu.png" alt="Main menu" width="720">

The left side is for free play. The right side has the two stories.

| Button | Where it goes |
|---|---|
| Hunter name (top left) | Crew roster: pick who you play as, or pick a bodyguard |
| Field journal | Badges, story notes and best scores |
| Play | Difficulty screen, then a free hunt starts |
| Level select | Pick a map, or buy one you don't have yet |
| Controls | Key list |
| Settings | Graphics, sound, mouse and hint options |
| Credits | Asset credits |
| Quit | Asks "are you sure?" first |
| Inventory [I] | The shop: arrows, weapons, trail memory |
| One Night Out: Start / Continue / Replay | Second story, set at COMSATS Wah |
| After the Flood: Start / Continue / Replay | First story, four endings |
| Endless | Hunt until you fall; shows your best kill count |

Shortcut keys on the menu: `C` changes hunter, `I` or `B` opens the shop, `M` mutes, `Esc` goes back.

---

## 3. Free hunt

```mermaid
flowchart LR
    M[Main menu] --> P[Play]
    P --> D{Pick a difficulty}
    D --> H[Hunt on the current map]
    M --> L[Level select] --> MAP{Pick a map} --> M
```

### Maps

| Map | Cost | Feel | Detail |
|---|---|---|---|
| The Edge | Free | Sunlit meadow | The place to learn |
| Mist River | 300 coins | Rain and river cover | Animals notice you 15% less |
| Ember Camp | 600 coins | Dusk at the village | Campfires, huts and village paths |

A map stays unlocked once bought. Each map keeps its own best score.

### Difficulty

| Mode | Animals to hunt | Caretakers | Their strike range | Damage per hit |
|---|---|---|---|---|
| Easy | 3 | 3 | 3 m | 5 |
| Medium | 5 | 4 | 5 m | 10 |
| Hard | 7 | 5 | 8 m | 20 |
| Expert | 9 | 5 | 8 m | 24 |
| Master | 11 | 5 | 8 m | 28 |
| Endless | no limit | 4 | grows with each kill | 5 + 1 per kill |

On Easy the caretakers also wind up for longer before they strike (1.05 s instead of 0.75 s) and wait longer between strikes.

---

## 4. What happens during a hunt

<img src="screenshots/night-05-jungle-hunt.jpg" alt="Hunting in the jungle at dusk with the HUD" width="720">

### The loop

```mermaid
flowchart LR
    A[Read tracks<br/>and the map] --> B[Sneak closer<br/>crouch, stay downwind]
    B --> C[Hold still<br/>to build focus]
    C --> D[Shoot or<br/>use the knife]
    D --> E[Walk to the<br/>gold trophy, press E]
    E --> F{Quota met?}
    F -- no --> A
    F -- yes --> W[Hunt won]
```

### The screen

| Part of the HUD | What it tells you |
|---|---|
| Health and stamina bars (top left) | Health starts at 100. Stamina drains when you run, jump or shoot |
| Suspicion meter (top) | How close something is to noticing you |
| Hunt quota (top right) | Kills so far out of the target, plus points and coins |
| Mini-map (right) | Prey, caretakers, tracks, trophies, camp |
| Weapon box (bottom right) | Bow or knife, arrows left, focus |
| Objective box (left) | Only in the stories: what to do next |

### How animals notice you

Each animal adds up its senses every frame:

| Sense | Effect |
|---|---|
| Sight | Full strength if you stand, about half if you crouch |
| Scent | Extra if the wind is blowing from you to them. The wind slowly turns during the hunt |
| Movement | Running is loud, walking a little, crouching is silent |
| Noise | A shot, or a miss, alerts everything nearby for a moment |
| Cover | Crouching next to a tree or rock halves how far they can sense you |
| Pressure | Every shot leaves the valley a bit more nervous for a while |

If an animal notices you it runs about 8 m away and settles again somewhere new. A missed shot scares off every animal within 16 m.

### The caretakers

Caretakers (the masked forest guards) look after the animals. They do not attack the animals; they come for you.

1. They patrol and see about 13 m ahead.
2. When you get inside their strike range they stop, a red ring appears and they wind up.
3. If you are still in range when the wind-up ends, you take damage.
4. After a hit you get about 1.5 s where you can't be hit again.
5. A caretaker takes two hits to put down.

If a bodyguard is assigned (see section 9), they block one hit every 15 seconds.

### Your tools

| Tool | Key | Notes |
|---|---|---|
| Bow | `1` | 12 arrows per hunt plus any reserves. Hold right mouse to steady the aim. From more than 10 m away you need some focus before it will fire |
| Knife | `2` | Very close range, quiet, costs little stamina |
| Bought weapons | `3` to `6` | Sunflare, Frostwing, Orchid, Aurora. No arrows needed but they cost more stamina |
| Animal call | `T` | Brings calm animals within 34 m towards you. 12 s cooldown. Caretakers hear it too |
| Map | `Tab` | Full map with prey, keepers and the direction you are facing |

Focus builds when you stand still and goes faster while aiming. It resets after every shot.

---

## 5. Winning, losing and rewards

### Points and coins

| Event | Reward |
|---|---|
| Deer | 100 coins, 5 health back |
| Boar | 150 coins, 5 health back |
| Clean shot (full focus, on target, animal not alerted) | +75 points, +50 coins, marked "Pristine" |
| Bow shot from far away | +2 points per metre |
| Pick up the trophy (`E`) | +25 coins, +50 points, 1 arrow back |

### End of a hunt

```mermaid
flowchart TB
    H[Hunting] -->|quota met| W[Won screen<br/>score and coins]
    H -->|health hits 0| F[Fallen, 2 s] --> L[Lost screen]
    W --> W1[Play again]
    W --> W2[Continue / Level select]
    W --> W3[Main menu]
    L --> L1[Retry]
    L --> L2[Level select]
    L --> L3[Main menu]
```

Every win raises your level by one, which opens more hunters in the roster. In a story, the buttons are **Continue story** and **Retry mission** instead, and the game puts you back at the last checkpoint.

---

## 6. Story 1: After the Flood

A flood has cut off three camps in Kala Valley. You live in a lodge at home, your sister Mira is at the river, and your father's old friends are spread across the valley. The story has 15 steps across all three maps. Steps marked **hunt** play like a normal hunt; the rest are walking to someone and talking.

```mermaid
flowchart TB
    subgraph Home
        direction LR
        C0[1 Answer the radio] --> C1[2 Pack medicine] --> C2[3 Leave the lodge]
    end
    subgraph The_Edge
        direction LR
        C3[4 Meet Kael] --> C4[5 Hunt: 3 meat packs] --> C5[6 Deliver to Bram]
        C5 --> C6[7 Collect 450 coins] --> C7[8 Buy trail boots, 200 coins]
    end
    subgraph Mist_River
        direction LR
        C8[9 Find Mira] --> C9[10 Hunt: 5 meat packs] --> C10{11 Nara's offer}
    end
    subgraph Ember_Camp
        direction LR
        C11[12 Light the beacon] --> C12[13 Hunt: 7 meat packs] --> C13{14 Kael's offer}
    end
    C2 --> C3
    C7 --> C8
    C10 -->|G: fund a second boat| C11
    C10 -->|E: keep 500 coins| C11
    C13 -->|G: build a shelter| C14[15 Call Mira from home]
    C13 -->|E: keep 700 coins| C14
    C14 --> END[One of four endings]
```

### Step by step

| # | Map | Objective | What happens |
|---|---|---|---|
| 1 | Home | Answer the radio | "Six families are stranded. Your sister calls." |
| 2 | Home | Pack medicine | Mira asks for Dad's medical bag |
| 3 | Home | Leave the lodge | Kael is waiting past the tree line |
| 4 | The Edge | Meet Kael on the trail | Kael joins your roster as a playable hunter |
| 5 | The Edge | **Hunt:** gather three meat packs | First real hunt |
| 6 | The Edge | Deliver 3 packs to Bram | Bram's provisions stall |
| 7 | The Edge | Collect 450 coins | Bram pays you |
| 8 | The Edge | Buy trail boots, 200 coins | Boots cut sprint stamina drain by a third |
| 9 | Mist River | Find Mira | You hand over the medicine |
| 10 | Mist River | **Hunt:** gather five meat packs | Food for the rescue boat |
| 11 | Mist River | Bring 5 packs to Nara | **Choice 1.** `G` funds a second boat, `E` keeps 500 coins |
| 12 | Ember Camp | Light the camp beacon | So Nara can find the landing |
| 13 | Ember Camp | **Hunt:** gather seven meat packs | Food for the winter caravan |
| 14 | Ember Camp | Deliver 7 packs to Kael | **Choice 2.** `G` builds a shelter, `E` keeps 700 coins |
| 15 | Home | Call Mira from home | The ending plays |

If you don't have 200 coins at step 8, the game tells you to earn them in free play first.

### The four endings

The ending depends only on the two choices. Giving money away never helps you during play; it only changes who comes home.

| Boat (choice 1) | Shelter (choice 2) | Ending | Last line in your journal |
|---|---|---|---|
| Kept the coins | Kept the coins | A table for one | "My purse was full. At supper, six seats stood empty." |
| Paid for it | Kept the coins | The second crossing | "I paid for a boat. Six more voices filled the room." |
| Kept the coins | Built it | A light in the pass | "We shared a roof. Next time I will send a boat, too." |
| Paid for it | Built it | The long table | "I set out to feed my family. Tonight the whole valley sat down." |

Finishing the story the first time gives **1,000 coins**. From the end screen you can go back to the menu or start Endless. Replaying the story starts it from step 1.

---

## 7. Story 2: One Night Out

It's 5:40 PM at COMSATS University, Wah Campus, and the last class of the semester has just ended. Hamza wants to go on a shikar tonight. The story has 12 steps and moves from the campus to a camp in the hills and back.

You don't need to press `E` to talk. When you walk up to someone the conversation plays by itself, and `E` only skips it. After a hunt the next step starts on its own.

### The crew

| Character | Look | Part in the story |
|---|---|---|
| You | Navy jacket, backpack, red trainers | Student |
| Hamza | Orange hoodie, backwards cap | His idea. Twists his ankle at the river |
| Bilal | Leather jacket, beard, sunglasses on his head | Has the car, drives both ways |
| Mahnoor | Lavender kurta, teal dupatta, side braid | First watch, spots the shooting star |
| Dr Faisal Azam | Tweed blazer, tie, glasses, grey beard | Says yes to the trip, runs the grill |
| Ma'am Musarrat | Hijab, long coat, red first-aid pouch | Treats Hamza |

### Step by step

| # | Place | Objective | What happens | Picture |
|---|---|---|---|---|
| 1 | Classroom | Talk to Hamza by the window | "Exams are done, yaar! Let's go on a shikar tonight." | [view](screenshots/night-01-classroom.jpg) |
| 2 | Faculty room | Find Dr Faisal Azam | He says yes and brings Ma'am Musarrat along | [view](screenshots/night-02-faculty-room.jpg) |
| 3 | Campus car park | Meet Bilal at his car | Everyone gets in | [view](screenshots/night-03-car-park.jpg) |
| 4 | On the road | Drive out to the jungle | 11-second drive out of the main gate while the crew chats. `E` skips | [view](screenshots/night-04-main-gate.jpg) |
| 5 | Shikar camp | **Hunt:** three animals for the barbecue | Two forest wardens patrol. Stay out of their sight | [view](screenshots/night-05-jungle-hunt.jpg) |
| 6 | Shikar camp | Get the first-aid kit from the car | Hamza has slipped on the river rocks | |
| 7 | River | Reach Hamza at the river | **30-second timer.** Too slow and you retry this step | [view](screenshots/night-06-river-rescue.jpg) |
| 8 | Shikar camp | Bring the meat to the barbecue | Everyone sits round the fire with kebabs for a short scene | [view](screenshots/night-07-bonfire.jpg) |
| 9 | Shikar camp | **Hunt:** drive off two wild boars | The smell of the food brings boars into camp | |
| 10 | Shikar camp | Sleep in your tent | A short night scene: whispering in the tent, a shooting star | [view](screenshots/night-08-tent.jpg) |
| 11 | On the road | Drive back to campus | Sunrise over the hills | [view](screenshots/night-09-sunrise-drive.jpg) |
| 12 | COMSATS Wah | Say goodbye at the main block | "Go home and rest. Next semester, we do this again." | [view](screenshots/night-10-story-complete.jpg) |

```mermaid
flowchart LR
    A[Classroom] --> B[Faculty room] --> C[Car park] --> D[Drive out]
    D --> E[Hunt x3] --> F[First-aid kit] --> G[River, 30 s]
    G -->|too slow| G
    G --> H[Bonfire] --> I[Boars x2] --> J[Tent] --> K[Drive home] --> L[Goodbye]
```

The sky changes through the night: evening on campus, dusk at camp, night by the fire, and sunrise on the drive back. Finishing for the first time gives **1,500 coins**. From the end screen you can go back to the menu or replay the night.

<p>
<img src="screenshots/night-07-bonfire.jpg" alt="Bonfire scene" width="49%">
<img src="screenshots/night-08-tent.jpg" alt="Tent scene" width="49%">
</p>

---

## 8. Endless mode

Start it from the main menu or the difficulty screen. There is no quota. Every kill brings a new animal in and makes the caretakers faster, see further, hit harder and wind up quicker. A downed caretaker is replaced too. Every 10 kills counts as a win for your level. The run ends when your health reaches 0, and your best kill count is shown on the menu.

---

## 9. Shop, hunters and unlocks

### Inventory (`I` or `B`)

| Item | Price | What it does |
|---|---|---|
| 5 reserve arrows | 60 coins | Kept between hunts. You can carry up to 20 arrows in total |
| Sunflare | 350 coins | Weapon on key `3` |
| Frostwing | 700 coins | Weapon on key `4` |
| Orchid | 950 coins | Weapon on key `5` |
| Aurora | 1,350 coins | Weapon on key `6` |
| Trail memory | 300 coins | Tracks stay on the ground for 40 s instead of 20 s |

Every purchase asks you to confirm first.

### Hunters

There are 13 hunters. The Trail Ranger is free. Kael joins for free in After the Flood. Each other hunter needs a minimum level (you gain one level per win) and costs coins.

| # | Hunter | Kind | Level needed | Price |
|---|---|---|---|---|
| 1 | Trail Ranger | Ranger | – | Free |
| 2 | Sheru Bhai | Lion | 1 | 250 |
| 3 | Mira | Scout | 1 | 500 |
| 4 | Rino | Rhino | 2 | 750 |
| 5 | Koba | Gorilla | 3 | 1,000 |
| 6 | Sherni | Lioness | 4 | 1,250 |
| 7 | Sampwa | Cobra | 5 | 1,500 |
| 8 | Ash | Wolf | 6 | 1,750 |
| 9 | Nara | Fox | 7 | 2,000 |
| 10 | Bram | Bear | 8 | 2,250 |
| 11 | Tala | Tiger | 9 | 2,500 |
| 12 | Pip | Hare | 10 | 2,750 |
| 13 | Kael | Guide | – | Story |

From Rino onwards, any hunter you own can also be set as your **bodyguard**. They walk with you and block one caretaker hit every 15 seconds.

---

## 10. Field journal and badges

The journal has three tabs: **Badges**, **Story** and **Records**.

| Badge | Kills needed | Reward |
|---|---|---|
| 1 | 50 | 100 coins |
| 2 | 100 | 200 coins |
| 3 | 200 | 400 coins |
| 4 | 300 | 600 coins |
| 5 | 500 | 1,000 coins |
| 6 | 1,000 | 2,000 coins |

Records shows the best score on each map and your best Endless run.

---

## 11. Settings and saving

| Setting | Options |
|---|---|
| Graphics | Laptop (720p), Balanced (1080p), Ultra (4K, scaled down on smaller screens) |
| Volume | Slider, `-` and `+` |
| Mouse sensitivity | Slider, `-` and `+` |
| Sound | On or muted (`M` anywhere) |
| Map hints | Show caretakers and prey view cones on the map |
| Camera shake | Normal or reduced |
| Control hints | Show or hide the key bar at the bottom |

The game saves coins, unlocks, story progress and settings on your own computer. It doesn't write to disk the moment something changes. It waits for a quiet moment: opening a menu, pausing, switching windows, quitting, or 8 seconds after the last change. That stops the small freeze that used to happen on every kill.

---

## 12. Every screen in one picture

```mermaid
flowchart TB
    START([TheHunter.exe]) --> MENU[Main menu]
    MENU --> ROSTER[Crew roster] --> MODES
    MENU --> MODES[Difficulty] --> PLAY
    MENU --> MAPS[Level select] --> MENU
    MENU --> SHOP[Inventory / shop] --> MENU
    MENU --> JOURNAL[Field journal] --> MENU
    MENU --> SETTINGS[Settings] --> MENU
    MENU --> CONTROLS[Controls] --> MENU
    MENU --> CREDITS[Credits] --> MENU
    MENU --> CONFIRM{Quit?} -->|yes| EXIT([Game closes])
    MENU -->|After the Flood| PLAY
    MENU -->|One Night Out| PLAY
    MENU -->|Endless| PLAY
    PLAY[Playing] -->|P / Esc| PAUSE[Pause] --> PLAY
    PAUSE --> MENU
    PLAY -->|B| SHOP
    PLAY -->|quota met| WON[Won]
    PLAY -->|health 0| FALLEN[Fallen] --> LOST[Lost]
    WON --> PLAY
    WON --> MENU
    LOST --> PLAY
    LOST --> MENU
    PLAY -->|last story step| FINALE[Story ending] --> MENU
```
