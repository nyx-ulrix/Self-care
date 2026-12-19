# Self-Care

A 2D pixel-art life-sim about mental health. You look after a character by balancing
**Happiness**, **Motivation** and **Fatigue**: pick daily routines and activities, take jobs
when you are well enough to earn money, buy items that make life better, and reach full
happiness and motivation with no fatigue to win. Let both bars hit zero and the game is over.

Built in Unity 2020.3 (C#) as a polytechnic team project in 2022. **Play it: https://selfcare.liewjiaen.com**

> **Skills demonstrated:** C#, Unity 2020.3 (uGUI, Animator state machines, 2D sprite
> animation, PlayerPrefs persistence, UnityEvents wired in the Inspector), game-economy and
> stat-balance design, tutorial/onboarding UX, WebGL build automation (batchmode editor script).

<p>
  <img src="docs/media/gameplay.gif" width="230" alt="Play-through: dancing, eating, walking in the park">
  <img src="docs/media/screenshot-tutorial.png" width="230" alt="Tutorial card pointing at the Actions tab">
  <img src="docs/media/screenshot-quests.png" width="230" alt="Quests tab: part-time job, ad-hoc job, get married">
</p>

| Actions | Routines | Shop | Job paid | Pause |
|---|---|---|---|---|
| ![Actions tab](docs/media/screenshot-actions.png) | ![Routines tab](docs/media/screenshot-routines.png) | ![Shop tab](docs/media/screenshot-shop.png) | ![Job notification](docs/media/screenshot-job.png) | ![Pause menu](docs/media/screenshot-pause.png) |

Full play-through video (50 s, WebGL build in Chrome): [docs/media/gameplay.mp4](docs/media/gameplay.mp4).

The game is portrait (phone-shaped): meters and money at the top, the character's room in the
middle, the four tabs and their buttons at the bottom.

## Features

- **Three linked stats** shown as meter bars: Happiness and Motivation (0–100, start at 25)
  and Fatigue (0–100, starts at 0). Values persist between sessions.
- **Mood-driven character:** an Animator reads Happiness and Motivation every physics tick
  and swaps the character's colour/expression (blue → cyan → green → yellow).
- **Four tabs** from the bottom menu:
  - **Routines** – Sleep, Eat, Wash Up, Study: restore fatigue or raise the stat
    *multipliers* for future gains. Routines share a 2-second cooldown.
  - **Actions** – Exercise, Dancing, Swimming, Walk in the park, plus Cycle and Play Computer
    once you own the bike / PC. Each plays a 5-second animation; high fatigue turns gains
    into penalties.
  - **Quests** – Ad hoc job ($20) and Part-time job ($50), gated on minimum happiness and
    motivation and maximum fatigue; plus the **Win** check.
  - **Shop** – Hat ($30), Bicycle ($150), Gaming PC ($300): one-off purchases that appear in
    the room, give happiness, and unlock new actions.
- **Five-step tutorial** with arrows pointing at each tab, a pause menu, a reset-progress
  button and win / lose screens.
- **Keyboard:** Esc closes the topmost popup (notification → pause menu → menu panel).

## Architecture

```mermaid
flowchart LR
    subgraph UI["uGUI Canvas (main.unity)"]
        Tabs["Tab buttons<br/>ActionType.PanelSelect"]
        Routines["Routines panel"]
        ActionsP["Actions panel<br/>actionOpen.UpdateButtons"]
        QuestsP["Quests panel"]
        ShopP["Shop panel"]
        Bars["Meter sliders<br/>Happiness / Motivation / Fatigue"]
        Popups["Notifications, Pause, Win/Lose<br/>UIClose / pause / MenuUI"]
    end
    Tabs --> Routines & ActionsP & QuestsP & ShopP
    Routines -- "OnClick UnityEvents" --> Act["Actions.cs<br/>ModifyX, multipliers, FatigueDemerit, Lose"]
    ActionsP -- "OnClick" --> Act
    QuestsP --> Q["Quests.cs<br/>Quest(pay), Win()"]
    ShopP --> S["shopManager.cs<br/>Buy(price)"]
    Q --> Act
    S --> Act
    Act --> PP[("PlayerPrefs<br/>Happiness, Motivation, Fatigue,<br/>money, multipliers, owned items")]
    Q --> PP
    S --> PP
    PP --> Bars
    PP --> Char["CharacterAppearance.cs<br/>Animator params"]
    PP --> Room["itemHolder.cs<br/>shows owned items"]
    Restart["Restart.NewGame"] --> PP
```

All game state lives in `PlayerPrefs` (browser IndexedDB on WebGL). Buttons are wired to
script methods through Inspector `OnClick` events, so the balance numbers (how much each
action gives or costs) live in the scene, not the code. Full detail:
[docs/architecture.md](docs/architecture.md).

## Tech stack

| Area | Used |
|------|------|
| Engine | Unity 2020.3.26f1 (LTS), 2D template |
| Language | C# (.NET Standard 2.0 / Mono, IL2CPP for WebGL) |
| UI | uGUI + TextMesh Pro, custom pixel font (upheavtt) |
| Animation | Animator controller with float parameters, sprite-sheet clips |
| Persistence | `PlayerPrefs` |
| Target | WebGL (Gzip, decompression fallback); Windows standalone also works |

## Run it

| You want to… | Do this |
|---|---|
| Play in the browser | **https://selfcare.liewjiaen.com** (desktop browsers). Locally: `python -m http.server 8000 --directory deploy/webgl`, open http://localhost:8000. |
| Open in the editor | Unity Hub → Add → `Self-Care/` → open with **2020.3.26f1** → open `Assets/Scenes/main.unity` → Play. |
| Build WebGL | `Unity.exe -batchmode -quit -projectPath Self-Care -executeMethod WebGLBuild.Build -logFile -` |

Step-by-step guides: [docs/guide.md](docs/guide.md). Problems: [docs/troubleshooting.md](docs/troubleshooting.md).

## Documentation

- [docs/guide.md](docs/guide.md) – how to play, set up the editor, build and serve WebGL, tweak balance
- [docs/architecture.md](docs/architecture.md) – script reference, PlayerPrefs keys, balance tables
- [docs/troubleshooting.md](docs/troubleshooting.md) – FAQ and fixes
- [deploy/deployer.json](deploy/deployer.json) – manifest for the self-hosted deployer

## Status

- The 2026 refresh fixed these bugs:
  - Stat multipliers now scale the *gain* and clamp to 0–100.
  - A fresh browser starts a new game instead of an instant game over.
  - The cooldown script no longer adds a click listener every frame.
  - The missing `Actions.Lose()` used by the shop buttons exists again.
  - Esc closes popups.
- A compressed WebGL build (about 7 MB) is committed in `deploy/webgl` and was played through in Chrome.
- Known issue (from the original scene): bought items are placed under the bottom panel, so
  they don't show in the room yet, though they still unlock Cycle and Play Computer.

## Repository layout

```
Self-Care/                 Unity project (open this folder in Unity Hub)
  Assets/Scenes/main.unity the game (only scene in the build)
  Assets/Scripts/          21 gameplay scripts
  Assets/Editor/           WebGLBuild batchmode build script
  Assets/Sprites/          character + activity sprite sheets, animations
  Assets/MenuUI_Assets/    tab buttons, tutorial cards, win/lose screens
  Assets/BGM/              background music
deploy/                    deployer.json (+ webgl/ build output)
docs/                      guides, reference, media
```
