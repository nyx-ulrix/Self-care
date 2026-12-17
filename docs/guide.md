# Guides

## Tutorial: your first session

1. Open the game. A five-card tutorial walks through the tabs; press **Let's go**, then
   **Next** on each card (arrows point at Routines, Actions, Quests and Shop).
2. You start at 25 Happiness, 25 Motivation and 0 Fatigue.
3. **Raise your stats:** in **Actions**, try *Walk in the park* or *Dancing*. Each plays a
   5-second animation and fills the bars. Watch Fatigue: once it passes an activity's limit,
   that activity drains happiness and motivation instead.
4. **Rest:** in **Routines**, *Sleep* removes 70 fatigue and *Eat* / *Wash Up* remove 20 and
   slightly raise your multipliers, so later gains grow.
5. **Earn money:** in **Quests**, the *Ad hoc job* ($20) needs 30 happiness and motivation and
   at most 40 fatigue; the *Part-time job* ($50) needs more.
6. **Buy things:** in **Shop**, a Hat ($30), Bicycle ($150) or Gaming PC ($300). The bike and PC
   unlock the *Cycle* and *Play Computer* actions, the strongest happiness boosts.
7. **Win:** reach 100 Happiness, 100 Motivation and 0 Fatigue, then press **Win** in Quests.
   If Happiness and Motivation both reach 0 you lose; press **Restart** to start again.

Controls: mouse or touch for everything. **Esc** closes the open notification, then the
pause menu, then the menu panel. The pause button (top) has **Continue** and **Reset progress**.

## How to open the project in Unity

1. Install **Unity Hub**, sign in, and activate a free **Unity Personal** licence
   (Hub → Preferences → Licenses → Add).
2. Install editor **2020.3.26f1** (Hub → Installs → Install Editor → Archive → download
   archive, or `unityhub://2020.3.26f1/7298b473bc1a`). Tick **WebGL Build Support**.
3. Hub → Projects → Add → choose the `Self-Care/` folder (not the repo root).
4. First open rebuilds `Library/` (a few minutes). Open `Assets/Scenes/main.unity` and press Play.

## How to build WebGL

From the editor: File → Build Settings → WebGL → Switch Platform → Build, output folder
`deploy/webgl`.

From the command line (CI or headless; needs the licence activated once):

```powershell
& "C:\Program Files\Unity\Hub\Editor\2020.3.26f1\Editor\Unity.exe" -batchmode -quit -projectPath Self-Care -executeMethod WebGLBuild.Build -logFile -
```

`WebGLBuild.Build` sets **Gzip** compression with **decompression fallback**, so the build
runs from any static file server without special `Content-Encoding` headers. Output:
`deploy/webgl/index.html`, `Build/`, `TemplateData/`.

## How to serve the build locally

WebGL will not load from `file://`. Serve the folder over HTTP:

```powershell
python -m http.server 8000 --directory deploy/webgl
```

Then open <http://localhost:8000>.

## How to deploy

`deploy/deployer.json` describes the game for the self-hosted deployer: type `webgl`,
static root `deploy/webgl`, health check `/index.html`, no API keys and no environment
variables. Build first; the deployer serves the static files.

## How to change the balance

Numbers live on the buttons, not in code. Select a button in the Hierarchy (e.g.
`Canvas/…/Actions/…/Exercise`), find **Button → On Click ()**, and edit the float argument of
each call (`ModifyHappiness 20`, `FatigueDemerit 60`, …). Quest thresholds are on the
`Quests` components; prices on each `Buy` call; demerit sizes on each `Actions` component
(`Fatigue Demerit Happy / Motive`). See the balance tables in
[architecture.md](architecture.md#balance-values-set-in-the-scene).

## How to reset a save

In game: pause → **Reset progress**. In the editor: Edit → Clear All PlayerPrefs. In a
browser: clear the site's data (DevTools → Application → Storage → Clear site data).
