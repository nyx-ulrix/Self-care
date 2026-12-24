# Architecture decision records

The decisions that shape the code, with what each one costs. They were written up on 24 December 2026 from the code and commit history. Dates are when each change landed.

| # | Decision | Status |
|---|---|---|
| [1](#adr-1-keep-all-game-state-in-playerprefs) | Keep all game state in `PlayerPrefs` | Accepted |
| [2](#adr-2-set-the-balance-on-the-buttons) | Set the balance on the buttons | Accepted |
| [3](#adr-3-use-small-components-instead-of-a-game-manager) | Use small components instead of a game manager | Accepted |
| [4](#adr-4-multiply-the-gain-not-the-stat) | Multiply the gain, not the stat | Accepted |
| [5](#adr-5-write-first-run-defaults-before-the-scene-loads) | Write first-run defaults before the scene loads | Accepted |
| [6](#adr-6-ship-gzip-with-a-decompression-fallback) | Ship Gzip with a decompression fallback | Accepted |

## ADR 1: Keep all game state in `PlayerPrefs`

**July 2022**

- **Context.** Stats, money and items must survive closing the game, and several unrelated scripts need them.
- **Decision.** Store every value in `PlayerPrefs` and read it from there each time, with no copy in memory.
- **Trade-off.** Nothing has to be kept in sync, and there is no save or load step. In return, keys are plain strings, any script can write any value, and the code can't be tested without `PlayerPrefs`.

## ADR 2: Set the balance on the buttons

**July 2022**

- **Context.** Ten activities each change three stats by different amounts.
- **Decision.** Give `Actions` small methods such as `ModifyHappiness(float)`, and list the calls and amounts in each button's `OnClick`.
- **Trade-off.** An activity can be added or tuned in the Inspector without code. In return, the numbers are spread over the scene file, the order of the calls matters, and mistakes are silent: Sleep's fatigue calls have no target, and Cycle and Play Computer have an empty call where their animation should be.

## ADR 3: Use small components instead of a game manager

**July 2022**

- **Context.** The game has tabs, popups, cooldowns, jobs and a shop.
- **Decision.** Write one small script per behaviour and connect them by Inspector references.
- **Trade-off.** Most scripts fit on one screen and can be reused, such as one `Actions` component per activity with its own penalty values. In return, no script describes the whole game, and following a click means opening the scene.

## ADR 4: Multiply the gain, not the stat

**18 December 2026**

- **Context.** The multiplier was applied to the whole stat after adding the gain, and the limit was checked before multiplying. With a 2× multiplier, the bar doubled on every action and could pass 100.
- **Decision.** Compute `clamp(value + gain × multiplier, 0, 100)` in one method, `AddStat`, and leave losses unscaled.
- **Trade-off.** Bars always stay in range. In return, activities give less than they did in the original once a multiplier is active.

## ADR 5: Write first-run defaults before the scene loads

**18 December 2026**

- **Context.** In a fresh browser every key read as 0. Happiness and Motivation at 0 meant an instant game over.
- **Decision.** Use `RuntimeInitializeOnLoadMethod(BeforeSceneLoad)` to write the new-game values if `HappyMultiplier` has never been saved.
- **Trade-off.** It runs even though the `Actions` objects may start inactive. In return, the defaults exist twice: here and in `Restart.NewGame`.

## ADR 6: Ship Gzip with a decompression fallback

**18 December 2026**

- **Context.** Compressed Unity builds normally need the server to send a `Content-Encoding` header.
- **Decision.** Compress with Gzip and turn the decompression fallback on.
- **Trade-off.** The build runs from any static server. In return, the browser decompresses in JavaScript, which starts more slowly.
