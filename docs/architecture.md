# Architecture and reference

For how each system works step by step, see [implementation.md](implementation.md).

Self-Care is a single-scene Unity game (`Assets/Scenes/main.unity`). There is no game
manager object: every button calls small MonoBehaviour methods through Inspector `OnClick`
UnityEvents, and all state is kept in `PlayerPrefs`, which every script reads directly.

```mermaid
sequenceDiagram
    actor Player
    participant Btn as Button (OnClick)
    participant A as Actions
    participant PP as PlayerPrefs
    participant Bar as Meter slider
    participant Anim as CharacterAppearance / Animator
    Player->>Btn: click "Exercise"
    Btn->>A: ModifyHappiness(20)
    A->>PP: Happiness = clamp(H + 20 × HappyMultiplier)
    A->>Bar: SetHappy(H)
    Btn->>A: FatigueDemerit(60)
    A->>PP: if Fatigue > 60: Happiness −= demerit, Motivation −= demerit
    Btn->>A: ModifyFatigue(20)
    Btn->>A: ButtonPress()
    A-->>Player: 5 s activity animation, then idle character
    loop every FixedUpdate
        Anim->>PP: read Happiness, Motivation
        Anim->>Anim: set Animator floats (mood colour)
    end
```

## PlayerPrefs keys

| Key | Type | Default (new game) | Written by |
|-----|------|--------------------|-----------|
| `Happiness` | float 0–100 | 25 | `Actions`, `Restart` |
| `Motivation` | float 0–100 | 25 | `Actions`, `Restart` |
| `Fatigue` | float 0–100 | 0 | `Actions`, `Restart` |
| `money` | float | 0 | `Quests`, `shopManager`, `Restart` |
| `HappyMultiplier` | float | 1 | `Actions.HappyMultiplier` (Wash Up, Eat, Study) |
| `MotiveMultiplier` | float | 1 | `Actions.MotiveMultiplier` |
| `item1` / `item2` / `item3` | int 0/1 | 0 | `shopManager.Buy` (Gaming PC / Bicycle / Hat) |

On the very first run (no `HappyMultiplier` key yet) `Actions.InitFirstRun` writes the
new-game defaults before the scene loads. On WebGL, PlayerPrefs is stored in the browser's
IndexedDB, so each visitor has their own save.

## Scripts

| Script | Role | Public API used by the scene |
|--------|------|------------------------------|
| `Actions.cs` | Core stat logic. One component per activity button group, each with its own fatigue-demerit amounts. | `ModifyHappiness(float)`, `ModifyMotivation(float)`, `ModifyFatigue(float)` — add, scaling positive gains by the multiplier, clamp 0–100. `HappyMultiplier(float)`, `MotiveMultiplier(float)` — add to a multiplier. `FatigueDemerit(float min)` — if Fatigue > min, subtract this component's `FatigueDemeritHappy/Motive`. `ButtonPress()` — 5 s activity animation. `Lose()` — show the lose screen when Happiness and Motivation are both 0 (also checked every frame). `Reset*` helpers. |
| `Quests.cs` | Jobs and the win check. Inspector thresholds `MinHappy`, `MinMotive`, `MaxFatigue` and stat costs. | `Quest(float pay)`, `Win()`, `QuestMessage()` |
| `shopManager.cs` | One per shop item. | `Buy(float price)` — spend money, set `itemN = 1`, show item, add `HappyGain`. |
| `Restart.cs` | Reset button / lose screen. | `NewGame()` — reload scene and write defaults. |
| `actionOpen.cs` | Shows "Play Computer" / "Cycle" only when `item1` / `item2` is owned. | `UpdateButtons()` |
| `ActionType.cs` | Tab switching: activate one panel, hide three. | `PanelSelect()` |
| `itemHolder.cs` | On start, shows the bought items in the room. | – |
| `CharacterAppearance.cs` | Pushes Happiness/Motivation into the Animator. | – |
| `Happiness.cs`, `Motivation.cs`, `Fatigue.cs` | Slider views. | `SetHappy`, `SetMotivation`, `SetFatigue` |
| `coolDown.cs` | Clicking Sleep disables Sleep, Wash Up and Eat for `cooldownTimeMain` (2 s). | – |
| `DisableButton.cs` / `InteractionCounter.cs` | Disable a button after N clicks; re-enable it after M clicks elsewhere. | `disableButton(int)`, `buttonClick(int)` |
| `TutorialUI.cs` | Six tutorial cards with arrows. | `ProceedTutorial…_5()`, `EndTutorial()` |
| `MenuUI.cs`, `pause.cs`, `UIClose.cs` | Menu panel, pause popup, notification close. Esc closes the notification, then the pause popup (`UIClose.TakeEsc`, ordered by `DefaultExecutionOrder`). The menu panel has the same code, but its `Panel` reference is empty in the scene, so Esc doesn't close it. | `OpenPanel/ClosePanel`, `openMenu/closeMenu`, `terminateself` |
| `wallet.cs` | Shows the money label. | – |
| `PauseMenu.cs`, `DebuffHandler.cs` | Unused (not in the scene). | – |
| `Editor/WebGLBuild.cs` | Batchmode WebGL build. | `WebGLBuild.Build` |

## Balance (values set in the scene)

Routines and actions (`+` raises, `−` lowers; "demerit > N" means the fatigue penalty applies above N fatigue; its size is in [implementation.md](implementation.md#the-fatigue-penalty)):

| Button | Happiness | Motivation | Fatigue | Other |
|--------|-----------|------------|---------|-------|
| Sleep | – | +20 | −70 | starts the 2 s routine cooldown; its demerit call has no target, so it does nothing |
| Eat | +5 | +10 | −20 | multipliers +0.05 |
| Wash Up | +5 | +5 | −20 | multipliers +0.1, 1 use |
| Study | – | – | +40 | happy ×+5, motive ×+20; demerit > 50, but its sign is reversed: it adds 60 to both |
| Exercise | +20 | +5 | +20 | demerit > 60, 2 uses |
| Dancing | +25 | +10 | +20 | demerit > 40 |
| Swimming | +25 | +10 | +25 | demerit > 50, 1 use |
| Walk in the park | +10 | +5 | +10 | demerit > 40, 2 uses |
| Cycle (needs bicycle) | +35 | +10 | +15 | demerit > 35; no animation |
| Play Computer (needs PC) | +40 | −20 | +15 | demerit > 50; no animation |

Quests: **Ad hoc job** pays $20 (needs H ≥ 30, M ≥ 30, F ≤ 40; costs −10 H, −10 M, +20 F).
**Part-time job** pays $50 (needs H ≥ 40, M ≥ 50, F ≤ 60; same costs). **Win** needs H = 100, M = 100, F = 0.

Shop: Hat $30 (+5 H), Bicycle $150 (+15 H, unlocks Cycle), Gaming PC $300 (+25 H, unlocks Play Computer).

Gains are multiplied by the multiplier (`gain × multiplier`); losses and fatigue are not.
Study's multiplier bumps (+5 / +20) are as large as in the original scene, so after one
Study session gains are big; lower them in the Inspector to make the game slower.

## Bugs fixed in the 2026 refresh

| Bug | Effect | Fix |
|-----|--------|-----|
| Multiplier applied to the whole stat, clamp checked before multiplying | With a 1.1× multiplier every action grew the bar by 10 % of its total and it could pass 100 | `AddStat`: `clamp(value + gain × multiplier, 0, 100)` |
| No defaults on first run | Fresh browser: Happiness 0 + Motivation 0 → instant lose screen; 0× multipliers zeroed every gain | `InitFirstRun` writes new-game defaults before the scene loads |
| `coolDown.Update` called `AddListener` every frame | Thousands of duplicate listeners; a new coroutine every frame while on cooldown | Listener added in `Start`, one coroutine per cooldown |
| Shop buttons called `Actions.Lose()`, which did not exist | Error on every purchase click | `Lose()` restored (the same lose check `Update` runs) |
| Fatigue demerit could drive stats below 0 | Negative bars | Clamped through `AddStat` |
| `.gitignore` patterns anchored to repo root | 12 000+ `Library/` files committed | Patterns anchored under `Self-Care/`, Library/Logs/UserSettings untracked |
