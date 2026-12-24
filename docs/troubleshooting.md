# Troubleshooting and FAQ

**The game shows "You lose" as soon as it starts.**
An old save has Happiness and Motivation at 0. Press **Restart**, or clear PlayerPrefs (see
[guide.md](guide.md#how-to-reset-a-save)). Fresh saves now start at 25 / 25.

**Unity asks to upgrade the project / shows a different version.**
Open it with 2020.3.26f1. Newer 2020.3.x LTS patches also work. 2021+ will upgrade the
project and packages; do that on a branch.

**Batchmode build exits with "No valid Unity Editor license found".**
Sign in to Unity Hub once and activate a Personal licence (Hub → Preferences → Licenses).
The command-line build reuses that activation.

**The WebGL page is stuck on the loading bar / console says "Unable to parse Build/*.unityweb".**
You opened `index.html` from disk, or the server sends the wrong headers. Serve the folder over
HTTP (`python -m http.server`). With the decompression fallback build no extra server
config is needed.

**`Library/` is missing after cloning.**
On purpose: Unity regenerates it on first open. It is ignored in `.gitignore`.

**A button does nothing / an action is greyed out.**
Some actions are limited (Exercise and Walk twice, Swimming and Wash Up once) until you use
other buttons. *Exercise* and *Walk* re-enable each other, *Eat* re-enables *Swimming*, and *Dancing* re-enables
*Wash Up*. *Sleep* also disables *Sleep*, *Eat* and *Wash Up* for 2 seconds. *Cycle* and *Play Computer* only appear
after buying the bicycle / gaming PC.

**Esc does nothing.**
Esc closes a notification or the pause menu. It doesn't pause, and it doesn't close the bottom menu
panel; use the panel's own button for that.

**My stats jump to 100 after Study.**
Study raises the gain multipliers a lot (+5 / +20, from the original design). Lower those
float arguments on the Study button to slow the game down.

**Cycle or Play Computer shows no animation.**
Their stats still change. The animation call on those two buttons is empty in the scene; see
[limitations](implementation.md#limitations).

**I can buy an item I already own.**
The shop button is only disabled until the page reloads. Buying again costs money and gives the
happiness again.

**No sound in the browser.**
Browsers block audio until the first click on the page; click once.

**I bought the hat / bike / PC but can't see it in the room.**
Known issue in the original scene: the item sprites sit under the bottom tab panel. The purchase
still counts (money is spent, happiness goes up, and the bike and PC unlock their actions). To fix
it, move `Canvas/itemHolder/item1..3` up into the room area in the editor.
