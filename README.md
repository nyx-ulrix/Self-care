<h1 align="center">Self-Care</h1>
<p align="center"><strong>A pixel-art life sim where looking after yourself is the whole game.</strong></p>
<p align="center">
  <a href="https://selfcare.liewjiaen.com">Live demo</a> ·
  <a href="docs/guide.md">Guide</a> ·
  <a href="docs/architecture.md">Architecture and reference</a> ·
  <a href="docs/implementation.md">Implementation</a> ·
  <a href="docs/decisions.md">Decisions</a> ·
  <a href="docs/troubleshooting.md">Troubleshooting</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2020.3.26f1-000000?logo=unity&logoColor=white" alt="Unity 2020.3.26f1">
  <img src="https://img.shields.io/badge/Language-C%23-512BD4" alt="C#">
  <img src="https://img.shields.io/badge/UI-uGUI_%2B_Animator-2B825B" alt="uGUI and Animator">
  <img src="https://img.shields.io/badge/Target-WebGL-990000?logo=webgl&logoColor=white" alt="WebGL">
</p>

Self-Care is a short 2D game about mental health. You look after a character by balancing **Happiness**, **Motivation** and **Fatigue**. Rest and routines make good days possible, activities lift your mood, and overdoing it costs you. Reach full happiness and motivation with no fatigue to win. Let both bars hit zero and the game is over.

It was built in Unity (C#) as a polytechnic **team project** in 2022, and fixed up for the web in 2026.

<p>
  <img src="docs/media/gameplay.gif" width="230" alt="Play-through: dancing, eating, walking in the park">
  <img src="docs/media/screenshot-tutorial.png" width="230" alt="Tutorial card pointing at the Actions tab">
  <img src="docs/media/screenshot-quests.png" width="230" alt="Quests tab: part-time job, ad-hoc job, get married">
</p>

[Full play-through](docs/media/gameplay.mp4) (50 s, WebGL build in Chrome).

## Contents

[Features](#features) · [Screens](#screens) · [Skills demonstrated](#skills-demonstrated) · [System diagram](#system-diagram) · [Data flow](#data-flow) · [Engineering trade-offs](#engineering-trade-offs) · [Tech stack](#tech-stack) · [Quickstart](#quickstart) · [Configuration](#configuration) · [Testing](#testing) · [Deployment](#deployment) · [Status and known issues](#status-and-known-issues) · [Project structure](#project-structure) · [Documentation](#documentation) · [Credits](#credits)

## Features

| Feature | What it does |
|---|---|
| Three linked stats | Happiness and Motivation (0–100, start at 25) and Fatigue (0–100, starts at 0), shown as bars and saved between sessions |
| Mood-driven character | The character's colour follows Motivation (dark blue, blue, cyan, green, yellow) and the face follows Happiness |
| Routines tab | Sleep, Eat, Wash Up and Study lower fatigue or raise the *multipliers* on future gains |
| Actions tab | Exercise, Dancing, Swimming and Walk in the park, plus Cycle and Play Computer once you own the bicycle or PC. Being too tired turns the gain into a loss |
| Quests tab | An Ad hoc job ($20) and a Part-time job ($50), which need you to be well enough to work, and the **Win** check |
| Shop tab | Hat ($30), Bicycle ($150) and Gaming PC ($300). Each gives happiness; the last two unlock an action |
| Help and menus | Tutorial cards with arrows, a pause menu, a reset button, and win and lose screens |
| Keyboard | Esc closes the open notification or the pause menu |

## Screens

The game is portrait: meters and money at the top, the character's room in the middle, four tabs at the bottom.

| Actions | Routines | Shop | Job paid | Pause |
|---|---|---|---|---|
| ![Actions tab](docs/media/screenshot-actions.png) | ![Routines tab](docs/media/screenshot-routines.png) | ![Shop tab](docs/media/screenshot-shop.png) | ![Job notification](docs/media/screenshot-job.png) | ![Pause menu](docs/media/screenshot-pause.png) |

## Skills demonstrated

This was a team project, so these describe the project rather than one person's share.

| Skill | Where to see it |
|---|---|
| Game economy and stat balance | [`Actions.cs`](Self-Care/Assets/Scripts/Actions.cs) and the [balance tables](docs/architecture.md#balance-values-set-in-the-scene) |
| Event-driven UI in Unity | Buttons wired to small components through `OnClick` events; see [how one click works](docs/implementation.md#one-click-step-by-step) |
| Animator state machines | 15 mood states driven by two numbers in [`CharacterAppearance.cs`](Self-Care/Assets/Scripts/CharacterAppearance.cs) |
| Saving state on the web | First-run defaults and `PlayerPrefs` in `Actions.InitFirstRun` |
| Debugging older code | Five fixes in the 2026 refresh, with [causes and effects](docs/architecture.md#bugs-fixed-in-the-2026-refresh) |
| Build automation | A headless WebGL build in [`WebGLBuild.cs`](Self-Care/Assets/Editor/WebGLBuild.cs) |

## System diagram

```mermaid
flowchart LR
    subgraph UI["uGUI Canvas (main.unity)"]
        Tabs["Tab buttons<br/>ActionType.PanelSelect"]
        Routines["Routines panel"]
        ActionsP["Actions panel<br/>actionOpen.UpdateButtons"]
        QuestsP["Quests panel"]
        ShopP["Shop panel"]
        Bars["Meter sliders<br/>Happiness, Motivation, Fatigue"]
    end
    Tabs --> Routines & ActionsP & QuestsP & ShopP
    Routines -- "OnClick events" --> Act["Actions.cs<br/>stat changes, multipliers,<br/>fatigue penalty, lose check"]
    ActionsP -- "OnClick events" --> Act
    QuestsP --> Q["Quests.cs<br/>jobs and win check"]
    ShopP --> S["shopManager.cs<br/>Buy(price)"]
    Q --> Act
    S --> Act
    Act --> PP[("PlayerPrefs<br/>stats, money, multipliers, items")]
    Q --> PP
    S --> PP
    Act --> Bars
    PP --> Char["CharacterAppearance.cs<br/>Animator parameters"]
    PP --> Room["itemHolder.cs<br/>owned items"]
    Restart["Restart.NewGame"] --> PP
```

There is no game-manager object. All state lives in `PlayerPrefs`, and every script reads it directly. The numbers for each activity are set on its button in the scene. More in [Architecture](docs/architecture.md).

## Data flow

1. **Start.** On a first visit, defaults are written before the scene loads. After that, the saved game continues.
2. **Click.** A button runs its list of `OnClick` calls in order, for example "+20 happiness, +5 motivation, penalty check, +20 fatigue".
3. **Apply.** `Actions` scales gains by the multiplier, clamps the result to 0–100, saves it and moves the bar.
4. **React.** The Animator reads the saved stats and changes the character's mood.
5. **End.** `Actions` checks for the lose condition every frame. Winning is a button in Quests.

## Engineering trade-offs

| Choice | Benefit | Cost |
|---|---|---|
| [All state in `PlayerPrefs`](docs/decisions.md#adr-1-keep-all-game-state-in-playerprefs) | Every change is stored at once, with no save code | String keys, and any script can write them |
| [Balance numbers in the scene](docs/decisions.md#adr-2-set-the-balance-on-the-buttons) | Tuning needs no code | Values are spread over many buttons, and a wiring slip isn't caught |
| [Small components, no manager](docs/decisions.md#adr-3-use-small-components-instead-of-a-game-manager) | Each script is short | The rules of the game aren't in one place |
| [Multiply only the gain](docs/decisions.md#adr-4-multiply-the-gain-not-the-stat) | Predictable growth that stays within 0–100 | Large multipliers still make the late game quick |
| [Gzip with a fallback](docs/decisions.md#adr-6-ship-gzip-with-a-decompression-fallback) | Loads from any static server | Slower start than native decompression |

## Tech stack

| Area | Used |
|---|---|
| Engine | Unity 2020.3.26f1 (LTS), 2D |
| Language | C#, 21 gameplay scripts |
| UI | uGUI and TextMesh Pro, with a pixel font (`upheavtt`) |
| Animation | Animator controller with float parameters, sprite-sheet clips |
| Persistence | `PlayerPrefs` (IndexedDB in the browser) |
| Target | WebGL: Gzip with decompression fallback, 450×975 portrait canvas |

## Prerequisites

- To play: a desktop browser. Use the [live demo](https://selfcare.liewjiaen.com).
- To run the committed build locally: any static web server. The command below uses Python 3.
- To open or rebuild the project: Unity Hub and **Unity 2020.3.26f1**, with **WebGL Build Support** for builds.

## Quickstart

**Play the committed build:**

```bash
git clone https://github.com/nyx-ulrix/Self-care.git
cd Self-care
python -m http.server 8000 --directory deploy/webgl
```

Open <http://localhost:8000>.

**Open in Unity:** in Unity Hub choose Add, pick the `Self-Care/` folder, open `Assets/Scenes/main.unity` and press Play.

**Rebuild for WebGL:**

```powershell
Unity.exe -batchmode -quit -projectPath Self-Care -executeMethod WebGLBuild.Build -logFile -
```

Step-by-step versions are in the [guide](docs/guide.md).

## Configuration

There are no environment variables or API keys. Balance values are set in the Inspector; the guide shows [how to change them](docs/guide.md#how-to-change-the-balance).

## Testing

There are no automated tests. The WebGL build was played through in Chrome, and that run is the recording above. The [test checklist](docs/implementation.md#testing) covers each rule.

## Deployment

[`deploy/deployer.json`](deploy/deployer.json) describes the static site (type `webgl`, root `deploy/webgl`) for a self-hosted deployer. The build is committed (about 7 MB), so deploying needs no Unity installation.

## Status and known issues

The game is playable from start to finish. The 2026 refresh fixed the multiplier maths, an instant game over on first visit, a listener leak, a missing method behind the shop buttons, and penalties that drove bars below zero. It also made Esc close the notification and the pause menu.

Still open:

- Bought items sit under the bottom panel, so they don't show in the room. They still unlock their actions.
- An owned item can be bought again after a reload.
- Study's fatigue penalty has the wrong sign, so studying when tired *raises* both stats.
- Cycle and Play Computer change your stats but play no animation.
- Esc doesn't close the bottom menu panel; use its close button.

Causes are in [Implementation](docs/implementation.md#limitations).

## Project structure

```text
Self-Care/                  Unity project (open this folder in Unity Hub)
  Assets/Scenes/main.unity  the game, and the only scene in the build
  Assets/Scripts/           21 gameplay scripts
  Assets/Editor/            headless WebGL build script
  Assets/Sprites/           character and activity sprite sheets, animations
  Assets/MenuUI_Assets/     tab buttons, tutorial cards, win and lose screens
  Assets/BGM/               background music
  Assets/TextMesh Pro/      third party: Unity's TextMesh Pro resources
deploy/                     hosting manifest and the committed WebGL build
docs/                       documentation and media
```

## Documentation

| Document | What it covers |
|---|---|
| [Guide](docs/guide.md) | How to play, set up the editor, build, serve, change the balance |
| [Architecture and reference](docs/architecture.md) | Scripts, saved keys, balance tables, fixed bugs |
| [Implementation](docs/implementation.md) | How each system works, worked examples, edge cases, limitations |
| [Decisions](docs/decisions.md) | Why it is built this way and what each choice costs |
| [Troubleshooting](docs/troubleshooting.md) | FAQ and fixes |

## Credits

Made by a polytechnic project team in 2022. TextMesh Pro resources are by Unity Technologies.
