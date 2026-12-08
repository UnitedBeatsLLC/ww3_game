# HANDOFF — session 2026-11-26 (v1.0.7)

> **Addendum 2026-11-30** — Unity + pi MCP wiring complete:
> 1. **Unity CLI 1.2.0** installed (winget `Unity.CLI`, MSIX, `unity` on PATH).
>    The old `unityhub.exe -- --headless` flow is deprecated; use `unity`.
> 2. **Unity editor 6000.6.7f1 installed per-user, no UAC**: install-path moved
>    to `C:\Users\jakeg\Unity\Hub\Editor` (`unity install-path --set`), then
>    `unity install 6000.6.7f1 --yes --accept-eula --no-cm --no-elevate`.
> 3. **Unity Personal license activated** (`unity auth login` +
>    `unity license activate --personal --accept-eula`).
> 4. **Verified end-to-end**: `unity-project/` opens in the editor (load ~55 s),
>    AnkleBreaker plugin v2.41.4 auto-listens on `:7890`, and
>    `node scripts/mcp-call.js … unity_list_instances` returns the live editor.
> 5. **pi MCP config**: project `.pi/mcp.json` registers `unity-anklebreaker`
>    (80 exposed tools / 338 total) + `godot-coding-solo` (14 tools), both
>    verified connected via `pi mcp list`. Project trust saved in
>    `~/.pi/agent/trust.json`. Run `/reload` (or start a new pi session) to
>    expose the tools to the model. Repo-root `.mcp.json` stays the
>    Claude/VS Code config; pi reads `.pi/mcp.json`.
> 6. Backup MCP server builds restored (CoderGamester `Server~`,
>    jackwrichards `unity-mcp-server`); stray `package-lock.json` files in
>    submodules cleaned. `python scripts/run_checks.py` exits 0 (needs
>    `~/.dotnet` on PATH in shells started before the SDK install).
>
> **Addendum 2026-12-03 (v1.0.8)** — Act 1 finished to first build:
> 1. **Scene wiring done via MCP** (62 calls, `unity-project/SCENE_WIRING.md` now
>    marked complete): CheckpointTrigger + SafehouseTrigger + Checkpoint Guard
>    (Patrol_01 duplicate w/ gate waypoints) + 3 LightExposureZones +
>    ShelterZone + 2 SurfaceZones; `checkpointGuard` reference wired.
> 2. **Loop verified in playmode via MCP teleports**: victory ✓, interrogation
>    (4.5s deep-shadow grace) → shove → siren → radio convergence ✓, capture
>    (`CAPTURED BY CURFEW PATROL`) ✓, meters tick ✓. Game code: 0 exceptions.
> 3. **URP 17.6.0 active** (`Assets/Settings/UniversalRP-LowQuality.asset` +
>    URP Lit materials in `Assets/Settings/Materials/`; built-in Default-Material
>    goes magenta under URP — always replace it). `CameraFollow` added (starter
>    camera was static; 60m traverse ran off-frame).
> 4. **First build**: `builds/WW3_Act1.exe` (dev, 166 MB) via MCP `unity_build`
>    after `unity install-modules --editor-version 6000.6.7f1 -m windows-il2cpp`.
>    Smoke-run OK. `Assets/Editor/BuildScript.cs` enables headless
>    `-batchmode -quit -executeMethod BuildScript.Build` (no editor window).
> 5. Operational note: launching the GUI editor pops the project window — use
>    headless batchmode for builds/automation, or `-WindowStyle Hidden` launches.
>
> **Addendum 2026-12-08 (v1.2.0/v1.2.1)** — fiction pivot + pause + zombie look:
> 1. **THE MILLER PROTOCOL** fiction pivot (story bible `docs/GAME_DESIGN.md`
>    v0.2): hyper-reactive zombie game. Ethan (playable) & Rogan vs the zombie
>    race; infected Miller family (dad Kyle, mom Augusty) fight with the
>    Resistance; the **Underground Police** (old-world precinct, bribe/tribute
>    faction) run the checkpoints. **The three things that save Kyle** (decided
>    by the AI per the brief): **Blue Serum** (Resistance route), **Z-Core**
>    (Alpha zombie gland, hunt route), **Black Bag** (police-bribe route) —
>    the Act 2 structure, one route per faction/loop.
> 2. **Esc pause** (`PauseMenu.cs` + `PauseMenu.IsPaused` gates at the top of
>    `PlayerMove.Update`/`SurvivalSystem.Update` — timeScale=0 alone leaks raw
>    Input). Auto-restores timeScale on destroy so [R] retries never freeze.
> 3. **Zombie look**: green fog/ambient, dead skybox, moon-green directional,
>    zombie-green guards + emissive glow-eyes (Mat_ZombieEyes, ±Z faces since
>    guards never rotate), emissive barrel fire (Mat_BarrelFire — no 2nd real
>    light, potato budget). Player kept blue with faint emission for readability.
> 4. **Gotcha**: hidden editor windows stall the playmode loop at frame=1 while
>    MCP state reads still work — set `runInBackground` (now in PlayerSettings).
>    Also: `unity_graphics_game_capture` renders the camera feed WITHOUT IMGUI
>    overlays (use `unity_screenshot_game` for HUD captures, and expect only
>    ~1 frame while the loop is stalled).
> 5. `scripts/mcp-batch.js` is now a repo script (generic MCP batch driver);
>    `scripts/build-player.ps1` wraps the headless build. Screenshot captures
>    under `Assets/Screenshots/` are runtime junk — gitignored.
> 6. Git: merged upstream runtime-state policy (never track .hypernexus/
>    .tormentnexus sessions/caches/logs/dbs; keep agent_memory + sectioned
>    memory as docs). All remote branches already merged; `backup/` branch
>    intentionally left as a snapshot. v1.2.0 + v1.2.1 pushed to origin/main.

## Goal this session
Autonomous bootstrap: sync the repo, install what the project needs (non-admin
Windows laptop), verify the pure-C# prototype end-to-end, and turn the empty
`unity-project/` placeholder into a real, openable Unity project.

## What was accomplished

1. **Git sync** — `main` already up to date with `origin` (UnitedBeatsLLC/ww3_game).
   No local feature branches; all four remote branches are already merged into
   `main`. No fork parent beyond `origin`. Working tree started clean.

2. **.NET SDK 10.0.404 (per-user)** — the machine had a .NET *runtime* but no
   SDK. Installed the SDK to `C:\Users\jakeg\.dotnet` via the official
   `dotnet-install.ps1` (no UAC). Added `C:\Users\jakeg\.dotnet` to the user
   `PATH` and set `DOTNET_ROOT`. Result:
   - `dotnet run --project prototypes/StealthSim -- --test` → **77/77 PASS**.
   - `dotnet run --project prototypes/StealthSim -- --benchmark` → ~333k steps/sec.

3. **Submodules** — all 24 MCP submodules were uninitialized in this checkout
   (empty dirs). Ran `git submodule update --init --recursive --depth 1`.
   This is required for `unity-test`/`unity-project` package resolution because
   `Packages/manifest.json` references the local AnkleBreaker plugin via
   `file:../../mcp-servers/unity/AnkleBreaker.unity-mcp-plugin`.

4. **Godot MCP bridge** — built `Coding-Solo.godot-mcp` (`npm install && npm run build`)
   to produce `build/index.js`. Reverted the `package-lock.json` mutation so the
   submodule stays clean. `scripts/run_checks.py` now passes the Godot handshake.

5. **Health runner green** — `python scripts/run_checks.py` exits 0
   (docs + dashboard + StealthSim + tray manager + Godot MCP). Unreal R8 is a
   deliberate non-blocking cold-start note.

6. **Canonical Unity project** — `unity-project/` was a one-line README. Now it
   mirrors the verified `unity-test/` Act 1 project (scripts + `Act1_Starter.unity`
   + `Packages` + `ProjectSettings`), minus the test screenshots. Added:
   - `unity-project/README.md` — what's there + how to open/run.
   - `unity-project/URP_SETUP.md` — exact URP activation, Very Low lock, rollback.
   The project stays on the **built-in render pipeline** by default (zero package
   risk); URP is a documented project-settings change, not a code change.

7. **Docs governance** — bumped `VERSION.md` → **1.0.2** and synchronized
   `CHANGELOG.md`, `dashboard.html`, `README.md`, `ROADMAP.md`, `TODO.md`,
   `MEMORY.md`, `DEPLOY.md`, `VISION.md`, `IDEAS.md`, and this `HANDOFF.md`.

## Key facts the next model must know

- **Non-admin session.** `whoami` = `user`, not elevated. Unity editor install
  (machine-wide, C:\Program Files) is blocked by UAC in unattended mode. Per-user
  installs work (that's how .NET went in). Unity Hub is an MSIX and installs
  per-user — try `winget install Unity.UnityHub` first, then the editor.
- **Disk is tight:** ~18 GB free on C: (97% used). Unity 6 editor needs ~10 GB+.
  Confirm disk before attempting the editor install.
- **`python` not `python3`** on this box; **`dotnet` lives in `~/.dotnet`** and
  is now on the user PATH (new shells only — current shell may need an explicit
  `export PATH="$HOME/.dotnet:$PATH"`).
- **Submodule discipline:** `npm install` inside a submodule mutates
  `package-lock.json`; always `git checkout -- package-lock.json` after building
  MCP submodules so the superproject stays clean.
- **Version bump = 3 edits:** `VERSION.md`, `CHANGELOG.md` entry, and the
  embedded `1.0.x` string in `dashboard.html` (enforced by `run_checks.py`).

## Code review pass (Act 1 Unity scripts)

- Grepped `unity-test/Assets/Act1/*.cs` for sqrt hot spots. Found and fixed the
  last three `Vector3.Distance` calls (capture check + light-zone cull in
  `SurvivalSystem.cs`, siren radius in `CheckpointTrigger.cs`) → `sqrMagnitude`,
  mirroring the fix into `unity-project/`. Remaining `.magnitude`/`Mathf.Sqrt`
  uses in `PatrolMover.cs`/`LightExposureZone.cs` are required (raycast max
  distances, penumbra falloff, one-time patrol segment pre-cache) — not bugs.
- No `foreach` enumerator allocations remain in the Act 1 scripts (all indexed
  `for` loops with cached arrays).
- Logic review of `PatrolMover` state machine, `SurvivalSystem` meters, and
  `PlayerMove` inputs found no crash-level defects; `currentSensorInterval = 0`
  in Alert/Suspicious intentionally yields per-frame (60Hz) sensing.

## Godot fallback engine (v1.0.5)

- Installed Godot 4.3 stable portable to `tools/godot/` (gitignored) — no admin
  needed. `GODOT_PATH` (user env) → `tools\godot\Godot_v4.3-stable_win64_console.exe`.
- Verified: `--headless --path godot-test` prints `WW3_TEST:` lines and exits 0;
  the Coding-Solo MCP bridge `get_godot_version` returns `4.3.stable`.

## Act 1 scene audit (v1.0.6)

- `Act1_Starter.unity` is a starter: Player + 2 patrols + camera/light/ground
  are wired; the other systems are scripted + StealthSim-tested but not placed
  in the scene.
- **Fixed**: `Patrol_02` had a duplicate `PatrolMover` component (stray
  Patrol_01-waypoint copy). Removed it; also added the `Player` tag and set it
  on the Player GameObject.
- **Documented** the remaining wiring in `unity-project/SCENE_WIRING.md`
  (checkpoint/safehouse triggers, searchlight + lamps, checkpoint guard,
  shelter, surfaces) with exact script GUIDs + transforms.

## Next priority (from TODO.md)

1. Install Unity Hub + Unity 6000.6.x editor (blocked on UAC/disk — needs an
   elevated prompt or manual install).
2. Open `unity-project/`, confirm `Act1_Starter.unity` plays at 30fps+ Very Low.
3. Activate URP per `unity-project/URP_SETUP.md`.
4. Optionally script the whole bootstrap as `scripts/bootstrap.ps1` (see IDEAS.md #0).
