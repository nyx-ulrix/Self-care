# Implementation

How each system works, written from the scripts and the scene file. For the script list, saved keys and balance tables, see [Architecture](architecture.md).

## Contents

- [The problem](#the-problem)
- [One click, step by step](#one-click-step-by-step)
- [Stat maths](#stat-maths)
- [Multipliers](#multipliers)
- [The fatigue penalty](#the-fatigue-penalty)
- [Limits and cooldowns](#limits-and-cooldowns)
- [Jobs and winning](#jobs-and-winning)
- [The shop](#the-shop)
- [Mood animation](#mood-animation)
- [Activity animation](#activity-animation)
- [Popups, Esc and the tutorial](#popups-esc-and-the-tutorial)
- [Starting, saving and restarting](#starting-saving-and-restarting)
- [A worked example](#a-worked-example)
- [Edge cases](#edge-cases)
- [Complexity](#complexity)
- [Testing](#testing)
- [Limitations](#limitations)

## The problem

The game has to turn an idea, "rest makes everything else possible", into rules a player can feel. It does that with three numbers that push on each other: activities raise mood but add fatigue, fatigue turns activities into a loss, and rest and good habits make later gains bigger.

## One click, step by step

A button's `OnClick` holds a list of calls that Unity runs in order. For Exercise the list is:

```text
ModifyHappiness(20)      gain, scaled by the happiness multiplier
ModifyMotivation(5)      gain, scaled by the motivation multiplier
FatigueDemerit(60)       if fatigue is above 60: happiness -35, motivation -20
ModifyFatigue(20)        fatigue rises, never scaled
ButtonPress()            play the animation for 5 seconds
```

The order matters. The penalty looks at fatigue from *before* this activity, so the action that makes you tired isn't punished; the next one is.

## Stat maths

Source: [`Actions.cs`](../Self-Care/Assets/Scripts/Actions.cs). Every change goes through one method:

```csharp
float AddStat(string key, float delta, float multiplier)
{
    if (delta > 0) delta *= multiplier;
    float value = Mathf.Clamp(PlayerPrefs.GetFloat(key) + delta, 0, 100);
    PlayerPrefs.SetFloat(key, value);
    return value;
}
```

Gains are scaled and losses aren't. The result is always between 0 and 100. The return value goes straight to the slider, so the bar and the saved value agree.

## Multipliers

There is one multiplier for Happiness and one for Motivation. Both start at 1 and only grow; nothing lowers them except a new game.

| Routine | Happiness multiplier | Motivation multiplier |
|---|---|---|
| Eat | +0.05 | +0.05 |
| Wash Up | +0.1 | +0.1 |
| Study | +5 | +20 |

Study is by far the strongest: one session makes happiness gains 6 times larger and motivation gains 21 times larger.

## The fatigue penalty

`FatigueDemerit(min)` subtracts two amounts if fatigue is above `min`. The amounts are set on each activity's own `Actions` component:

| Activity | Applies above | Happiness | Motivation |
|---|---|---|---|
| Cycle | 35 | −35 | −20 |
| Dancing | 40 | −55 | −30 |
| Walk in the park | 40 | −15 | −10 |
| Swimming | 50 | −50 | −40 |
| Play Computer | 50 | −35 | 0 |
| Exercise | 60 | −35 | −20 |
| Study | 50 | **+60** | **+60** |

Study's amounts are saved as −60, and subtracting a negative number adds it. So studying while tired raises both stats, the opposite of a penalty.

At the start of a game most activities cost more than they give once the limit is passed. After a few routines the multiplied gain can be larger than the penalty.

## Limits and cooldowns

**Use limits.** [`DisableButton`](../Self-Care/Assets/Scripts/DisableButton.cs) counts clicks on its own button and switches it off after N. [`InteractionCounter`](../Self-Care/Assets/Scripts/InteractionCounter.cs) counts clicks on another button and switches the first one back on.

| Button | Uses | Switched back on by |
|---|---|---|
| Exercise | 2 | Walk in the park |
| Walk in the park | 2 | Exercise |
| Swimming | 1 | Eat |
| Wash Up | 1 | Dancing |

This nudges the player towards variety. Repeating one activity stops working until they do something else.

**Sleep cooldown.** [`coolDown`](../Self-Care/Assets/Scripts/coolDown.cs) listens to the Sleep button. A click switches off Sleep, Wash Up and Eat, and a coroutine switches all three back on after 2 seconds. Clicking Eat, Wash Up or Study doesn't start a cooldown. Because it switches on all three without checking why they were off, Sleep also resets a used-up Wash Up.

## Jobs and winning

Source: [`Quests.cs`](../Self-Care/Assets/Scripts/Quests.cs). Each job has a minimum Happiness, a minimum Motivation and a maximum Fatigue.

```text
if happiness >= MinHappy and motivation >= MinMotive and fatigue <= MaxFatigue:
    add the pay, show a message, apply the job's stat costs
else:
    show the first reason that applies
```

| Quest | Needs | Result |
|---|---|---|
| Ad hoc job | H ≥ 30, M ≥ 30, F ≤ 40 | +$20, −10 H, −10 M, +20 F |
| Part-time job | H ≥ 40, M ≥ 50, F ≤ 60 | +$50, −10 H, −10 M, +20 F |
| Win | H = 100, M = 100, F = 0 | Win screen |

## The shop

Source: [`shopManager.cs`](../Self-Care/Assets/Scripts/shopManager.cs), [`actionOpen.cs`](../Self-Care/Assets/Scripts/actionOpen.cs), [`itemHolder.cs`](../Self-Care/Assets/Scripts/itemHolder.cs).

`Buy(price)` takes the money, saves the item as owned, shows it, switches the button off and adds the item's happiness. If there isn't enough money it says how much is missing. The Actions tab checks the saved items when it opens, and shows Cycle and Play Computer only if you own the bicycle or PC.

## Mood animation

[`CharacterAppearance`](../Self-Care/Assets/Scripts/CharacterAppearance.cs) copies Happiness and Motivation into two Animator parameters on every physics step. The Animator has 15 states: five motivation bands, which set the colour, times three happiness bands, which set the face.

| Motivation | Colour |
|---|---|
| below 21 | Dark blue |
| 19–41 | Blue |
| 39–61 | Cyan |
| 59–81 | Green |
| above 79 | Yellow |

The motivation bands overlap by two points, so the colour doesn't flicker when the value sits on a boundary. Happiness has bands below 33, 33–66 and above 66.

## Activity animation

`ButtonPress()` shows the activity sprite, hides the normal character, and uses `Invoke` to swap them back after 5 seconds. Nothing blocks other buttons during that time.

## Popups, Esc and the tutorial

[`UIClose`](../Self-Care/Assets/Scripts/UIClose.cs), [`pause`](../Self-Care/Assets/Scripts/pause.cs) and [`MenuUI`](../Self-Care/Assets/Scripts/MenuUI.cs) each react to Esc. `DefaultExecutionOrder` fixes the order in which they run, and the first one with something open claims the key through `UIClose.TakeEsc`. That way one press closes one thing: the notification first, then the pause menu. The menu panel should be third, but the `Panel` field of its `MenuUI` component is empty in the scene, so Esc has no effect there.

[`TutorialUI`](../Self-Care/Assets/Scripts/TutorialUI.cs) shows six cards in order: greeting, Actions, Routines, Quests, Shop, end.

## Starting, saving and restarting

```mermaid
stateDiagram-v2
    [*] --> Playing: saved game, or first-run defaults
    Playing --> Lost: Happiness and Motivation both 0
    Playing --> Won: Win pressed at 100, 100, 0
    Playing --> Playing: Reset progress
    Lost --> Playing: Restart
```

`InitFirstRun` runs before the scene loads and writes the defaults (25, 25, 0, no money, multipliers of 1) if no game was ever saved. `Restart.NewGame` writes the same values and reloads the scene. `Actions.Update` checks for the lose condition every frame.

## A worked example

The shortest win from a new game takes three activities. It was found by trying every sequence of the eight starting activities with the values from the scene.

| Step | Happiness | Motivation | Fatigue | Why |
|---|---|---|---|---|
| New game | 25 | 25 | 0 | |
| Study | 25 | 25 | 40 | Multipliers become 6 and 21 |
| Dancing | 100 | 100 | 60 | +25 × 6 and +10 × 21, both capped. Fatigue was 40, not above it, so no penalty |
| Sleep | 100 | 100 | 0 | −70, stops at 0 |
| **Win** | | | | |

No two-step win exists. This also shows how much Study dominates the balance.

## Edge cases

| Case | What happens |
|---|---|
| Fresh browser | Defaults are written before anything reads them |
| Gain above 100 or loss below 0 | Clamped |
| Only one of Happiness and Motivation at 0 | The game goes on; both must be 0 to lose |
| Not enough money | A message shows the missing amount |
| Reset while popups are open | The scene reloads |

## Complexity

Each click does a fixed number of `PlayerPrefs` reads and writes. Each frame checks the lose condition once per active `Actions` component. There are no loops over game data.

## Testing

There are no automated tests. To check each rule by hand, starting from **Reset progress**:

| Check | How |
|---|---|
| Gains | Exercise once: Happiness 45, Motivation 30, Fatigue 20 |
| Penalty | Dancing three times: the third click happens at 40 fatigue (no penalty), a fourth at 60 (penalty) |
| Use limit | Exercise twice: it greys out. Walk once: it comes back |
| Cooldown | Sleep: three routines grey out for 2 seconds |
| Job gate | Ad hoc job at 25 / 25: refused. After one Exercise: paid |
| Shop | Try a Hat with no money: the message says $30 more |
| Win | Follow the [worked example](#a-worked-example) |
| Saving | Reload the page: the stats stay |
| Esc | Open the pause menu, press Esc: it closes |

## Limitations

- **Study's penalty is a bonus.** Its amounts have the wrong sign.
- **Sleep has no penalty.** Its `FatigueDemerit` call points at a missing object, so it does nothing.
- **Esc and the menu panel.** An empty `Panel` reference on the close button means Esc can't close the bottom panel, and the check raises an error while that button is showing.
- **Two silent animations.** The last `OnClick` entry on Cycle and Play Computer is empty, so `ButtonPress` never runs.
- **Rebuying items.** The shop button is switched off only until the scene reloads. An owned item can be bought again for the same happiness.
- **Hidden items.** Bought items are drawn under the bottom panel.
- **Tutorial every time.** It shows on each load, including after a reset.
- **Overlapping animations.** Starting a second activity within 5 seconds shows both, and the first timer brings the normal character back early.
- **Misleading message.** Failing a job on both Happiness and Motivation also says you are tired, without checking.
- **Unused scripts.** `PauseMenu.cs` and `DebuffHandler.cs` aren't in the scene, and `main scene 1.unity` isn't in the build.
