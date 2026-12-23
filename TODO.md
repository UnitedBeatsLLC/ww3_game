# TODO — granular short-term tasks (v1.3.0)

## Verified working (keep green)
- [x] Act 2 scaffold (v1.3.0): `MillerProtocol` + `ProtocolPickup` + `LoganRadio` + `Act2_Protocol.unity` (3 routes, infection clock, delivery win, fail state) — loop verified via MCP
- [x] Character names corrected (v1.2.2): Logan & Agathi (agathee)
- [x] Zombie fiction pivot (v1.2.0): story bible v0.2 — Ethan/Logan, Miller family, Miller Protocol (Blue Serum / Z-Core / Black Bag), Underground Police + Resistance
- [x] Esc pause menu (v1.2.0): timeScale + IMGUI overlay + `IsPaused` input gate + auto-restore
- [x] Zombie look pass (v1.2.0): green fog, glow-eyes zombie guards, emissive fire, moonlight, dead sky
- [x] Headless-editor ops fix (v1.2.0): `runInBackground` for hidden playmode automation
- [x] Act 1 scene fully wired via AnkleBreaker MCP (v1.0.8): checkpoint/safehouse triggers, 3 light zones, checkpoint guard, shelter, 2 surface zones + `CameraFollow`
- [x] Act 1 loop verified via MCP playmode teleports (v1.0.8): win, interrogation→shove→alarm→radio, capture/lose
- [x] URP 17.6.0 activated (`Assets/Settings/UniversalRP-LowQuality.asset`) + URP Lit materials (v1.0.8)
- [x] First Windows player build `builds/WW3_Act1.exe` + headless `Assets/Editor/BuildScript.cs` (v1.0.8)
- [x] Act 1 scene: removed duplicate `PatrolMover` on `Patrol_02` + added `Player` tag (v1.0.6)
- [x] `unity-project/SCENE_WIRING.md` — exact wiring guide for the remaining scene systems (v1.0.6)
- [x] Godot 4.3 editor installed (portable, `tools/godot/`) + `GODOT_PATH` set + MCP `get_godot_version` verified (v1.0.5)
- [x] Zero-sqrt corrections: capture/light-cull/siren checks in `SurvivalSystem.cs` + `CheckpointTrigger.cs` (v1.0.4)
- [x] Repo hygiene: removed 17 near-identical dashboard screenshots (~11 MB) (v1.0.4)
- [x] One-command admin-free bootstrap `scripts/bootstrap.ps1` (dotnet + submodules + Godot MCP + checks) (v1.0.3)
- [x] Elevated Unity installer `scripts/install-unity.ps1` (Hub + 6000.6.x editor, disk/elevation guards) (v1.0.3)
- [x] `scripts/run_checks.py` auto-resolves `~/.dotnet` + lists new scripts (v1.0.3)
- [x] Unity Hub 4.0.2 installed per-user via winget (v1.0.3)
- [x] Dev environment bootstrap: per-user .NET SDK 10.0.404 at `~/.dotnet` + `PATH`/`DOTNET_ROOT` (v1.0.2)
- [x] All 24 MCP submodules initialized (`git submodule update --init --recursive --depth 1`) (v1.0.2)
- [x] Godot G1 MCP TypeScript bridge built (`Coding-Solo.godot-mcp` → `build/index.js`) (v1.0.2)
- [x] `scripts/run_checks.py` exits 0 (docs + dashboard + StealthSim + tray + Godot MCP) (v1.0.2)
- [x] Canonical `unity-project/` scaffold: full Act 1 scene + scripts + ProjectSettings (v1.0.2)
- [x] Multi-Guard Vision Raycast Interleaving Frame-Budgeting in `PatrolMover.cs` (v1.0.1)
- [x] Patrol Segment Length Pre-Caching in `PatrolMover.cs` (v1.0.1)
- [x] Zero-Square-Root Distance Comparisons Across All Guard AI Systems (v1.0.1)
- [x] Automated Unit Test 77 in `prototypes/StealthSim` (77/77 passing) (v1.0.1)
- [x] Complete Act 1 Vertical Slice Milestone 1 Production Release (v1.0.0)
- [x] Contextual Prompt SqrMagnitude Optimization in `SurvivalSystem.cs`
- [x] Shelter & Safehouse Squared-Distance Optimization in `ShelterZone.cs` & `SafehouseTrigger.cs`
- [x] Checkpoint Food Bribery Audio Cue & Interaction SqrMagnitude Checks in `CheckpointTrigger.cs`
- [x] Guard Investigating Secondary Search Scan Flashlight Boost (+15%) in `PatrolMover.cs`
- [x] Searchlight Squared-Distance Lookups & Penumbra Optimization in `LightExposureZone.cs`
- [x] Procedural Footstep Audio Clip Pre-Caching in `ProceduralAudio.cs`
- [x] Zero-GC Searchlight Beam Glance, Silhouette, and Glare Loops in `PatrolMover.cs`
- [x] Zero-GC Sound Distraction Array Caching & Raycast Pre-Filtering in `PatrolMover.cs`
- [x] Zero-GC Environmental Shelter & Light Loops with Distance Pre-Culling (>30m) in `SurvivalSystem.cs`
- [x] Radio Alert Broadcast Zero-GC Array Iteration in `PatrolMover.cs`
- [x] Multi-Guard Proximity Capture Evaluation & Global Reset in `SurvivalSystem.cs`
- [x] Checkpoint Alarm Zero-GC Static Guard Cache in `CheckpointTrigger.cs`
- [x] Low-Spec Spatial Sleep LOD Distance Contraction (35m -> 25m) in `PatrolMover.cs`
- [x] Guard Tactical Flashlight Direct Glare Detection Synergy in `PatrolMover.cs`
- [x] Searchlight Mechanical Motor Whine Audio Cue in `LightExposureZone.cs`
- [x] Stance Acoustic Footstep Audio Dampening on Hazardous Debris in `PlayerMove.cs`
- [x] Searchlight Glare Distance Raycast Throttling (>22m) in `LightExposureZone.cs`
- [x] Checkpoint Inspection Torch Sweep Across Barrier in `CheckpointTrigger.cs`
- [x] Procedural Audio Voice Concurrency Capping (Max 8 Voices) in `ProceduralAudio.cs`
- [x] Checkpoint Barrier Breach Physical Shove Pushback (-2.5m) in `CheckpointTrigger.cs`
- [x] Broken Glass Shard Scavenging (`[G]`) & Throwable Replenishment in `PlayerMove.cs`
- [x] Shelter Thermal Scoping Parity & Zero Outdoor Cold Bleed in `prototypes/StealthSim`
- [x] Checkpoint Deep Shadow Inspection Grace Extension (4.5s) in `CheckpointTrigger.cs`
- [x] Searchlight-Guard Investigation Intersect Tempo Acceleration in `PatrolMover.cs`
- [x] Distance-Based Searchlight Shadow Culling (>22m) in `LightExposureZone.cs`
- [x] Checkpoint Verbal Interrogation Cues & Food Bribery Dialogue State in `CheckpointTrigger.cs`
- [x] Breath Condensation Vapor Dissipation Physics & Continuous Alpha Decay in `SurvivalSystem.cs`
- [x] Dynamic Quality Adaptation & Low-Spec Performance Safeguard in `SurvivalSystem.cs` & `PatrolMover.cs`
- [x] Searchlight Sweep Reversal & Post-Focus Deceleration in `LightExposureZone.cs`
- [x] Searchlight-Patrol Interlocking Sector Vigilance Coordination (<18m) in `PatrolMover.cs`
- [x] Dynamic Ambient Wind Acoustic Masking & Sound Dampening in `PatrolMover.cs` & `SurvivalSystem.cs`
- [x] Broken Glass Debris Acoustic Shards & Guard Suspicion Floor Escalation in `PlayerMove.cs` & `PatrolMover.cs`
- [x] Thermal Condensation Breath Vapor Cycles & Shelter Heat Suppression in `SurvivalSystem.cs`
- [x] Curfew Night Wind Ambience Audio & Shelter Volume Dampening in `SurvivalSystem.cs` & `ProceduralAudio.cs`
- [x] Contextual Proximity Interaction Prompt HUD & Tool Durability Decay in `SurvivalSystem.cs` & `PlayerMove.cs`
- [x] Decoupled Time-Stamped Cache Invalidation & Algebraic Smoothstep Penumbra in `PatrolMover.cs` & `LightExposureZone.cs`
- [x] 0 B/Frame GC Allocation Mitigation & Native Array Caching in `PatrolMover.cs` & `SurvivalSystem.cs`
- [x] Searchlight Penumbra Edge Falloff & Progressive Shadow Dynamics in `LightExposureZone.cs` & `SurvivalSystem.cs`
- [x] Surface-Dependent Procedural Footstep Audio & Stride Intervals in `PlayerMove.cs` & `ProceduralAudio.cs`
- [x] Guard Alert Shout Vocalization Synthesis & State Escalation in `PatrolMover.cs` & `ProceduralAudio.cs`
- [x] Guard Radio Static Click Audio Synthesis & Acoustic Threat Escalation in `PatrolMover.cs` & `ProceduralAudio.cs`
- [x] Multi-Stage Investigation Search Probing & Searchlight Mechanical Jitter in `PatrolMover.cs` & `LightExposureZone.cs`
- [x] Act 1 Chongjin Vertical Slice Completion & Victory Summary HUD in `SurvivalSystem.cs`
- [x] Atmospheric Fog Extinction (16.6% range reduction) & Direct Glare Scattering in `PatrolMover.cs` & `LightExposureZone.cs`
- [x] Real-Time FPS Profiler HUD & Dynamic Sensor Decimation Under Load (1.5x) in `SurvivalSystem.cs` & `PatrolMover.cs`
- [x] Searchlight Pre-Lock Strobe Acquisition Warning & Guard Focus Signal Debounce in `LightExposureZone.cs` & `PatrolMover.cs`
- [x] Tactical Pincer Flanking Formations (+4.5m offsets) & Searchlight Beam Widening in `PatrolMover.cs` & `LightExposureZone.cs`
- [x] Scavenged Wire Cutters Fence Breach Shortcut (`[T]`) & Metallic Snip Audio in `PlayerMove.cs` & `ProceduralAudio.cs`
- [x] Checkpoint Security Gate Inspection, 2-Rice Food Bribery, and Alarm Siren Propagation in `CheckpointTrigger.cs`
- [x] Low-Spec Dynamic Spatial Sleep LOD (2Hz >35m) & Throttled 10Hz Environmental Calculations in `PatrolMover.cs` & `SurvivalSystem.cs`
- [x] Guard Searchlight Beam Glance Synergy & Power Grid Flicker Dynamics in `PatrolMover.cs` & `LightExposureZone.cs`
- [x] Searchlight 60Hz Transformer Hum & Whistle Concrete Alley Reverberation (+0.5s) in `ProceduralAudio.cs` & `PlayerMove.cs`
- [x] Searchlight Target Tracking & Focused Linger on Disturbances in `LightExposureZone.cs` & `PatrolMover.cs`
- [x] Backlit Silhouette Detection & Guard Searchlight Glare Blindness in `PatrolMover.cs`
- [x] Sprint Exhaustion Cooldown Delay (1.5s) & Heavy-Breathing Audio Footprint in `PlayerMove.cs`
- [x] Frame-Budgeted Adaptive Sensor Ticking (15Hz patrol / 60Hz alert) & Distance Culling in `PatrolMover.cs`
- [x] Searchlight Glare Suspicion Acceleration (2.5x multiplier) in `PatrolMover.cs`
- [x] Oscillating Searchlight Sweeps (`LightExposureZone.cs`) & Obstacle Shadow Occlusion in `PatrolMover.cs`
- [x] Environmental Surface Trigger Zones (`SurfaceZone.cs` & `.meta`) for catwalks and debris
- [x] Surface Material Footstep Noise Scaling (Dirt 0.7x, Metal 1.6x, Glass 2.0x) in `PlayerMove.cs`
- [x] Guard Radio Alert Broadcast & 25m Allied Patrol Convergence in `PatrolMover.cs`
- [x] Guard Flashlight Directional Search Sweeps & Look-Around Scans in `PatrolMover.cs`
- [x] Procedural lo-fi audio generator (`ProceduralAudio.cs`) synthesizing 22kHz mono PCM clips (whistles, bottle shatter, footsteps)
- [x] Unity Asset Metadata Governance: explicit `.meta` files for `ProceduralAudio.cs`, `SoundDistractionEvent.cs`, and `SafehouseTrigger.cs`
- [x] Acoustic Obstacle Occlusion & Wall Sound Attenuation (0.35x) in `PatrolMover.cs`
- [x] Thrown Bottle Sound Distraction Lure (`[F]`, 14m radius) in `PlayerMove.cs` & `SoundDistractionEvent.cs`
- [x] Guard AI Remote Sound Distraction Investigation without player disclosure (`PatrolMover.cs`)
- [x] Temperature-Stamina Coupling & Light Radiant Thermodynamics in `SurvivalSystem.cs` (spotlight halogen radiant heat vs shadow alley wind chill)
- [x] Continuous cold exhaustion (Cold >= 60%) and stationary teeth-chattering acoustic noise (+1.8m) in `PlayerMove.cs`
- [x] Guard Overhead Suspicion Indicators & Investigation Markers floating in 3D world-to-screen (`PatrolMover.cs`)
- [x] Win/Lose instant triggers & Quick Retry loop (< 3s reload) on `[R]` and UI button (`SurvivalSystem.cs`)
- [x] Command Center console redesign with interactive tooltips, copy buttons, and high-value layout (`dashboard.html`)
- [x] System Tray Icon & Server Manager `scripts/tray_manager.py` with process inspection
- [x] Universal cross-platform health runner with dashboard check `scripts/run_checks.py`
- [x] Light Exposure Zones & dynamic detection scaling (`LightExposureZone.cs` + `PatrolMover.cs`)
- [x] Environmental Warming & Shelter Zones (`unity-test/Assets/Act1/ShelterZone.cs`)
- [x] Shivering acoustic noise and stamina penalties (Cold >= 70%) in `SurvivalSystem.cs`
- [x] Starvation sprint stamina exhaustion penalties (Hunger >= 80%) in `SurvivalSystem.cs`
- [x] Hot Tea / Boiled Water ration consumption (`[3]` key) for warmth in `SurvivalSystem.cs`
- [x] Unity Survival System & IMGUI HUD (`unity-test/Assets/Act1/SurvivalSystem.cs` + `PlayerMove.cs`)
- [x] Sound lure mechanics: Player whistle `[Q]` producing a 20m acoustic radius in `PlayerMove.cs`
- [x] Guard acoustic hearing & `Investigating` AI state machine in `PatrolMover.cs`
- [x] Checkpoint security gate & interrogation system (`CheckpointTrigger.cs`) with paper checks `[E]` and bribe `[B]`
- [x] Pure-C# console sim `prototypes/StealthSim` (.NET 10/8, 61/61 tests passing)
- [x] Unity MCP round-trip U-T1–U-T14 via AnkleBreaker (`unity-test/` Act 1 starter)
- [x] Godot G-T1–G-T7 via Coding-Solo G1 (`godot-test/` boot + debug capture + compiled TypeScript)
- [x] Unreal R-T1–R-T2 graceful no-engine failure (sam-david R8)

## Next, highest value first
- [ ] Act 2 balance: route difficulty curves (Alpha nest timing, police post patrol), infection clock tuning (canonical 20 min; scene+code 20 min / delivery r3 / pickup r2.5 verified 2026-12-22: Pickup_BlackBag/ZCore/BlueSerum + Zombie_Alpha_Nest + Kyle at (-27,1,8) linked — live pickup-placement + difficulty tuning next, needs editor playtest), pickup placement pass
- [ ] Title screen / menu scene with THE MILLER PROTOCOL branding + story intro text (`TitleScreen.cs`/`SettingsMenu.cs` Miller fiction single-UI; `Act1_Starter.unity` Title/CameraFollow/PauseMenu wired file-only 2026-12-22 — needs editor compile + playtest)
- [x] Zombie scream-alert polish file-only 2026-12-22: `PatrolMover` radio convergence re-framed as pack-scream fiction (comments/log/tooltip; field/method names kept for serialization) — needs editor compile + playtest
- [ ] Hand-playtest `builds/WW3_Act1.exe` (now Act 1 + Act 2) on the HD 520: 30fps+, feel, audio
- [x] Act 3 beats drafted file-only 2026-12-22 in `docs/GAME_DESIGN.md` (bridge run, carry legibility, Alone / Together / Taken triggers, mercy-retry carryover); ROADMAP M3 synced — no code, needs design review
- [ ] Confirm Unity editor 6000.6.7f1 present on THIS machine (v1.0.8 install was on another box); else run `scripts\install-unity.ps1` elevated (needs ~10 GB free)
- [ ] Open `unity-project/` in the editor and confirm `Act1_Starter.unity` plays at 30fps+ Very Low
- [ ] Governance gaps (file-verified 2026-12-22): VERSION 1.3.0 triple-sync across docs/dashboard (VISION/ROADMAP/MEMORY/DEPLOY synced); `direction.md` re-directed to Miller canon v1.3.0 file-only 2026-12-22 (systems math preserved, fiction supersedes stale body) — needs editor playtest to close; 13-model CC0 vendor + 8 concepts proposed, not present; dashboard version string must match VERSION.md per `run_checks.py`; Act 1 CameraFollow/PauseMenu/Title wired file-only 2026-12-22 (search-verified, needs editor playtest)
- [x] Act 2 robustness (file-only 2026-12-22): `MillerProtocol` warns on missing `kyleLocation`/delivery config + duplicate-Instance guard; `ProtocolPickup` re-acquires Player; clock aligned to canonical 20 min — needs editor compile + playtest
- [x] Docs drift fixed (file-only 2026-12-22): `SCENE_WIRING.md` intro now reads wired-COMPLETE v1.0.8 with Miller fiction note — matches COMPLETED header
- [x] `run_checks.py` `check_doc_links` already covers 6 canonical Act2/Title files file-verified 2026-12-22 (`MillerProtocol.cs`, `ProtocolPickup.cs`, `LoganRadio.cs`, `Act2_Protocol.unity`, `TitleScreen.cs`, `SettingsMenu.cs` — lines 53-58); live `python scripts/run_checks.py` re-run still pending shell
- [x] `run_checks.py` `check_scene_integrity` extension verified present file-only 2026-12-22 (`scripts/run_checks.py` lines 172-198: unity-project Act1 CameraFollow/PauseMenu/TitleScreen + Act2 MillerProtocol/LoganRadio + >=3 ProtocolPickup + Kyle ref) — live re-run still pending shell before commit

### Done recently (moved up from Next)
- [x] Act 2 scaffold: three routes + Logan radio + Kyle infection clock + delivery win — shipped v1.3.0

### Done recently (moved up from Next)
- [x] **Esc pause menu** (GDD controls + M4) — shipped v1.2.0
- [x] HUD `[Esc] Pause` help line — shipped v1.2.0
- [x] Zombie visual pass + fiction re-skin — shipped v1.2.0
- [x] One-command player build wrapper `scripts/build-player.ps1` + reusable `scripts/mcp-batch.js` driver — shipped v1.2.1
- [x] Unity editor 6000.6.7f1 per-user install + Personal license (v1.0.8)
- [x] Act 1 loop verified in playmode (win / interrogation+alarm / capture) (v1.0.8)
- [x] Activate URP in `unity-project/` (v1.0.8, via MCP `package_add` + settings write)
- [x] First Windows build `builds/WW3_Act1.exe` + headless `BuildScript.cs` (v1.0.8)
- [x] `Act1_Starter.unity` SS1-6 wiring — file-only pass 2026-12-21, superseded by v1.0.8 in-editor wiring + playmode verification
- [x] Scope: `unity-test/` stays starter-only (MCP round-trip testbed); canonical SS1-6 lives in `unity-project/` only
- [x] Godot editor path: installed 4.3 stable + verified `godot-test` scene headless (exit 0); `GODOT_PATH` set (v1.0.5)

## Hygiene (nondestructive)
- [ ] Re-run `python scripts/run_checks.py` after any submodule pull (use `python`, not `python3`)
- [ ] Rebuild Godot MCP TS after pulling `Coding-Solo.godot-mcp`: `npm install && npm run build` (then `git checkout -- package-lock.json`)
- [ ] Keep version bumps in `VERSION.md` + `CHANGELOG.md` + `dashboard.html`, reference in commit msg

## Cycle 2026-12-21 — static audit (shell down, no live runs)
- [ ] P0: shell sandbox blocked (`windows_elevated setup_required`) — no git fetch/pull, no `run_checks.py`, no StealthSim, no Edge CDP drive, no QA crawl; needs Robert/host fix before commit/push or deploys
- [ ] P0: finish `Act1_Starter.unity` wiring SS1-6 per `unity-project/SCENE_WIRING.md` (verified missing: CheckpointTrigger/SafehouseTrigger/LightExposureZone/ShelterZone/SurfaceZone not in scene)
- [ ] P0: install Unity editor elevated + confirm 30fps+ Very Low play (blocks S1/S2/S4)
- [ ] P1: dashboard parity done 2026-12-21 (`python` not `python3`, fleet 24 not 23) — left uncommitted, needs `run_checks.py` green before commit
- [ ] P1: Muse.ai thread for ww3_game not located (only generic https://muse.ai/ tab in `:9222/json/list`); no multi-model debate posted — advisory only, needs Robert decision before irreversible steps
- [ ] P2: URP activation + MCP-driven `package_add` script, perf lock proof, M3/M4 scope, submodule diet, CC0/LFS art vendor (13 models, 8 concepts — none exist yet)

## Cycle 2026-12-21 — file-only wiring pass (shell down, no live runs)
- [x] `unity-project/Assets/Act1_Starter.unity` SS1-6 wired file-only: CheckpointTrigger (3.5m, 3.0s grace, guard-linked) + SafehouseTrigger (r3.0) + checkpoint guard PatrolMover (18,1,0; 12m/70deg) + searchlight (0,8,0 r6 sweep) + 2 lamps + burn-barrel shelter (r3.5) + glass/grate surfaces; SceneRoots updated; GUIDs match `*.meta`
- [ ] P0: shell sandbox still blocked (`windows_elevated setup_required`) — no `run_checks.py`, StealthSim, git, Unity editor, Edge CDP crawl, commit/push, or deploys; live playtest + checks stay with Robert/host
- [ ] P1: `unity-test/` scene not mirrored; Muse.ai ww3 thread still absent (generic `https://muse.ai/` only) — no debate posted, advisory only
- [ ] P2: URP/MCP script, 30fps lock proof, M3/M4, art vendor (13 models, 8 concepts — none exist)

## Cycle 2026-12-21 — scene re-verify (file-only, shell down)
- [x] Re-verified `unity-project/Assets/Act1_Starter.unity` SS1-6 in-scene this pass: 3x PatrolMover + CheckpointTrigger + SafehouseTrigger + 3x LightExposureZone + ShelterZone + 2x SurfaceZone + SurvivalSystem/PlayerMove (search hit, no editor run)
- [ ] P0: live editor playtest still pending (ghost <5min, retry <3s, 30fps Very Low); no commit/push, no deploys

## Cycle 2026-12-21 — direction engine resolution (file-only, shell down)
- [x] Engine conflict resolved: Unity 6 URP canonical per `docs/ENGINE_DECISION.md` + VISION + `direction.md` §engine; three.js scout recommendation rejected for this repo (online-only, no repo read, conflicts with low-spec URP + StealthSim + SS1-6 stack) — recorded, no code changed
- [ ] P0: direction wave single-source (1/6 scouts; UX/art waves missing) — needs fresh UX/art pass after shell restore before stage gates
- [ ] P0: shell sandbox still `windows_elevated setup_required`; Edge `:9222` fetch needs approval in headless run — no crawl, no Muse.ai debate, no commit/push, no deploys

## Cycle 2026-12-21 — loop 29m live pass (shell restored, checks green, git locked)
- [x] Verified live: StealthSim 77/77 PASS; `python scripts/run_checks.py` exit 0 (Godot G1 bridge built, `build/index.js` present; tray/scene/dashboard green; Godot engine skip + Unreal R8 timeout are documented non-blocking notes)
- [ ] P0: git index locked (`workspace/.git/modules/ww3_game/index.lock`, live git PIDs) — no stash/merge/commit/push or package-lock revert this pass; lock left alone per safety rules, needs lock owner (likely another fleet loop) before fast-forward to `origin/main` (behind 14, origin at 1.3.0)
- [ ] P0: after lock clears — fast-forward to `origin/main`, re-apply dashboard `python` fix (origin 1.3.0 dashboard still shows `python3`), revert bridge `package-lock.json`, drop local `PauseMenu.cs` copies (origin v1.2.0 canonical), rework `TitleScreen.cs` to Miller Protocol fiction, re-direction `direction.md`/stages (stale pre-pivot), then commit/push
- [ ] P1: no ww3_game Muse.ai thread in Edge `:9222` (generic `https://muse.ai/` page only) — no debate posted, advisory only; no CDP crawl (no project target, no editor/server running); no deploys attempted
- [ ] P2: Unity editor + Act 1/Act 2 playtest (ghost win <5min, retry <3s), 30fps Very Low lock, URP/build verification — needs editor host with disk; fleet `*.STAGING.md` + `report.md` stay untracked (not deliverables)

## Cycle 2026-12-21 — /loop live pass (shell restored via approval, VERSION stays 1.0.7)
- [x] De-flaked StealthSim Test 42 perf probe (`prototypes/StealthSim/Program.cs`): 200-step warmup + `GetAllocatedBytesForCurrentThread` + `TotalMilliseconds`; was 76/77 flaky under shared dual-core load, now 6/6 sweeps 77/77 (thresholds unchanged)
- [x] `python scripts/run_checks.py` green (docs + dashboard v1.0.7/46 tooltips + scene integrity + Godot G1 handshake; Godot engine skip + Unreal R8 timeout are documented non-blocking notes); all 24 submodules initialized; bridge `package-lock.json` mutation reverted
- [x] Committed `12089e5` (Test 42 de-flake + TODO/HANDOFF/MEMORY) after holderless stale-lock removal; post-commit checks green (77/77 + run_checks ALL PASSED); local `main` now ahead 1, behind 14
- [ ] P0: merge with `origin/main` blocked — fresh index.lock from live sibling git writers at merge time, aborted with zero state change (no MERGE_HEAD; foreign stash `loop29m-filefirst-1.0.7-baseline` untouched); no push, no deploys — merge/push + editor verification stay with Robert/host
- [ ] P1: no ww3_game Muse.ai thread in Edge `:9222` (generic `https://muse.ai/` tab only) — no debate posted, advisory only; no CDP crawl (static dashboard, no editor/server running); dashboard file-verified (v1.0.7 title/badge/footer, no `python3`, only intentional `localhost:7890` bridge-port tooltip)

## Cycle 2026-12-22 — /loop file-only pass (shell blocked, v1.3.0 baseline)
- [x] File-verified governance sync: `VERSION.md` 1.3.0; `dashboard.html` title + footer carry 1.3.0; VISION/ROADMAP/DEPLOY/MEMORY headers 1.3.0; GAME_DESIGN v0.2 Miller Protocol; `assets/incoming/SOURCES.csv` empty (nothing vendored); no secret values in tree (only `api_key_enc` field names in Godot MCP submodule)
- [x] Dashboard route manifest (5/5 anchors present + quickbar linked): `#playables`, `#tray-servers`, `#mcp-fleet`, `#game-systems`, `#scripts-health`; tooltip gate content present (40+ `<dfn>`, needs `run_checks.py` count confirm); tray buttons copy-only by design (static page, no live server) — noted, not a defect
- [x] `scripts/run_checks.py` `check_doc_links` extended (file-only, unverified run): +6 canonical files (`unity-project/Assets/Act2/MillerProtocol.cs`, `ProtocolPickup.cs`, `LoganRadio.cs`, `Assets/Act2_Protocol.unity`, `Assets/Act1/TitleScreen.cs`, `Assets/Act1/SettingsMenu.cs`) — all 6 existence-verified via file search this pass
- [ ] P0: shell + subagents still blocked (`windows_elevated setup_required`) — no `run_checks.py` re-run, StealthSim, git/submodules, Unity/editor, builds, Edge crawl, commit/push, or deploys; this edit stays uncommitted until checks go green
- [ ] P0: live editor playtest + 30fps Very Low lock, Act 2 balance/infection-clock tuning, Act 3 outline, `direction.md`/stages Miller re-direction, 13-model CC0 + 8-concept vendor — all still pending, need editor host
- [ ] P1: no ww3_game Muse.ai thread in Edge `:9222` (generic `https://muse.ai/` tab only, re-verified this pass via web-fetch) — no debate posted, advisory only; needs Robert decision before irreversible steps

## Cycle 2026-12-22 — /loop Tier-1 reconciliation (shell down, file-verified only)
- [x] Act 2 scaffold confirmed on disk: `Assets/Act2/MillerProtocol.cs` (20-min clock, duplicate-Instance guard, delivery warnings) + `ProtocolPickup.cs` (Player re-acquire, sqrMagnitude) + `LoganRadio.cs` (toast) + `Act2_Protocol.unity` (manager + radio + 3x pickup + CameraFollow + PauseMenu)
- [x] Act 1 SS1-6 re-verified in `Act1_Starter.unity`: Checkpoint/Safehouse triggers + 3x Light + Shelter + 2x Surface + 3x PatrolMover + SurvivalSystem/PlayerMove; gap: `CameraFollow`/`PauseMenu`/`TitleScreen` attach absent in-scene (scripts exist — needs editor attach check)
- [ ] P0: shell + Edge QA still blocked (`windows_elevated setup_required`; `web_fetch network access denied`) — no checks, builds, crawl, commit/push, or deploys; editor playtest + attach check stay with Robert/host

## Cycle 2026-12-22 — /loop 29m autonomous file-only (shell down, VERSION 1.3.0, uncommitted)
- [x] File-verified: VERSION 1.3.0 = dashboard title/H1 v1.3.0 (Miller Protocol H1 fix holds); VISION/MEMORY/ROADMAP/DEPLOY/GAME_DESIGN v0.2 consistent; TitleScreen Miller single-UI + SettingsMenu Very-Low-locked; `run_checks.py` check_doc_links already covers 6 canonical Act2/Title files (live re-run still pending)
- [x] Edge `:9222/json/list` reachable: generic `https://muse.ai/` tab only (28 targets inventoried, no ww3_game thread) — no debate posted, no crawl driven, no user tabs touched
- [x] Secrets sweep hit-free in README/DEPLOY/MEMORY/docs (api_key/password/sk-ant/ghp_ patterns); `.gitignore` compliant (memory docs tracked, runtime state ignored)
- [ ] P0: shell `windows_elevated setup_required` — no git/submodules/checks/builds/commit/push/deploys; live StealthSim + `run_checks.py` + editor playtest (ghost <5min, retry <3s, 30fps Very Low) stay with Robert/host

## Cycle 2026-12-22 — /loop Tier-1 parity wiring (shell down, VERSION 1.3.0, uncommitted)
- [x] Wired `Act1_Starter.unity` Tier-1 parity file-only: CameraFollow on Main Camera (fileID 439115511, guid c55a151b...), PauseMenu on Player (fileID 1653317161, guid 7f2bc733...), new Title GameObject + TitleScreen (fileIDs 910000000-2, guid a1b2c3d4...); SceneRoots +1 root (16 roots); GUIDs match `*.meta`; search-verified CameraFollow/PauseMenu/TitleScreen present
- [ ] P0: shell `windows_elevated setup_required` — no `run_checks.py`/StealthSim re-run, no editor compile/playtest, no commit/push/deploys; live verification stays with Robert/host

## Cycle 2026-12-22 — /loop file-only gap extraction (shell + workflow down, VERSION 1.3.0, uncommitted)
- [x] File-verified: dashboard title v1.3.0 = VERSION.md 1.3.0; MillerProtocol 20-min clock + duplicate guard + delivery warnings; ProtocolPickup Player re-acquire + sqrMagnitude; LoganRadio toast; TitleScreen Miller single-UI 60s loop; SettingsMenu Very Low locked; direction.md v1.3.0 Miller canon; GAME_DESIGN v0.2; `.gitignore` compliant
- [x] Gap: README.md status still v1.0.8 / GDD v0.1 — drifts from canonical 1.3.0 / v0.2; recorded here, README left untouched this pass
- [ ] P0: shell + subagents `windows_elevated setup_required` — no checks/builds/crawl/commit/push/deploys; direction wave 7+1 failed same cause; editor playtest stays with Robert/host

## Cycle 2026-12-22 — /loop README + Act 3 split (shell down, VERSION 1.3.0, uncommitted)
- [x] Fixed README drift file-only: status v1.0.8 → v1.3.0 with 2026-12-08 Act 2 scaffold note; docs line GDD v0.1 → v0.2 Miller Protocol
- [x] Act 3 split file-only: ROADMAP M3 carries proposed Last Bridge outline (Alone / Together / Taken, GDD beats first, no code); TODO Act 3 item now granular GDD-beats checklist
- [x] Tier-1 parity/UI confirmed file-only: TitleScreen Miller single-UI, SettingsMenu Very Low locked, Protocol HUD + Logan radio; no code changes needed
- [ ] P0: shell `windows_elevated setup_required` — no checks/builds/crawl/commit/push/deploys; live verification stays with Robert/host

## Cycle 2026-12-22 — /loop Tier mapping + parity audit (shell down, VERSION 1.3.0, uncommitted)
- [x] Tier mapping file-verified: Tier 1 unity-project Act1/Act2 + StealthSim + dashboard + scripts; Tier 2 unity-test + godot-test + docs; Tier 3 mcp-servers 24 submodules reference-staging only
- [x] Parity-first UI audit file-only: dashboard single-page 5-section value order + quickbar anchors + tooltips/copy buttons; TitleScreen single-UI no split; MillerProtocol single source of truth; no dead affordances introduced, no code changed
- [x] Edge CDP file/web-verified: :9222/json/list reachable, Muse.ai Chat-Bobbi tab present, no ww3_game thread — no debate posted, no tabs touched, crawl not driven without shell runner
- [ ] P0: shell windows_elevated setup_required — no git/submodules/run_checks/StealthSim/builds/crawl/commit/push/deploys; editor playtest + Act 2 balance + Act 3 GDD beats stay with Robert/host

## Cycle 2026-12-22 — /loop Act 3 GDD beats (shell down, VERSION 1.3.0, uncommitted)
- [x] Drafted Last Bridge beats file-only in docs/GAME_DESIGN.md + synced ROADMAP M3 + TODO checklist; VERSION 1.3.0 sync holds, no bump
- [ ] P0: shell blocked — no checks/builds/crawl/commit/push/deploys; Act 3 needs design review, then Act 2 balance locks before code

## Cycle 2026-12-22 — /loop Tier-1 wiring verify (shell down, VERSION 1.3.0, uncommitted)
- [x] File-verified Act 2: 20-min clock + fail/delivery gates, 3-route Collect, 2.5m pickup + re-acquire, radio toast + pause gates; Act2 scene holds MillerProtocol + LoganRadio + 3x ProtocolPickup
- [x] File-verified Title/Settings: single-UI Title + Very-Low-locked Settings; Act1 scene holds TitleScreen + CameraFollow + PauseMenu, Act2 holds CameraFollow + PauseMenu
- [ ] P0: shell windows_elevated setup_required — no git/submodules/run_checks/StealthSim/builds/crawl/commit/push/deploys. Host command: restore shell, run `python scripts/run_checks.py` + StealthSim, editor compile + playtest, then commit/push

## Cycle 2026-12-22 — /loop Act 2 balance reconcile (shell down, VERSION 1.3.0, uncommitted)
- [x] Reconciled balance inputs file-only: clock 20 min, delivery r3, pickup r2.5, radio 6s/1s; scene has all three pickups + Alpha nest + linked Kyle; TODO/ROADMAP updated — live tuning still pending
- [ ] P0: shell blocked — no checks/builds/crawl/commit/push/deploys; live balance + playtest stay with host

## Cycle 2026-12-22 — /loop pack-scream retune (shell down, VERSION 1.3.0, uncommitted)
- [x] Retuned PatrolMover convergence to pack-scream fiction file-only (header/comments/log/tooltip; names kept); GAME_DESIGN carries 25m/±4.5m/3s/60% values; VERSION 1.3.0 sync verified
- [ ] P0: shell blocked — no checks/builds/crawl/commit/push/deploys; editor compile + playtest stay with host

## Cycle 2026-12-22 — /loop close-out (shell + Edge down, VERSION 1.3.0, uncommitted)
- [x] File-only Tier-1 gaps reconciled: Act 2 inputs, Title/Settings wiring, Act 3 beats, scream fiction, version sync — all recorded; remaining opens are host-owned (editor, checks, playtest, balance tuning)
- [ ] P0: shell windows_elevated setup_required + Edge list network-denied this pass — no git/submodules/checks/builds/crawl/commit/push/deploys; prior Edge verification (generic Muse.ai tab, no ww3 thread) preserved as reported

## Cycle 2026-12-22 — /loop 29m autonomous file-only (shell + subagents down, VERSION 1.3.0, uncommitted)
- [x] File-verified: VERSION 1.3.0 = dashboard title v1.3.0; VISION/ROADMAP/MEMORY/DEPLOY/GAME_DESIGN v0.2 consistent; README v1.3.0; MillerProtocol 20-min clock + duplicate guard; TitleScreen single-UI; secrets sweep hit-free (0 matches)
- [x] Edge CDP verified live this pass via fetch: :9222/json/list 200 OK, Chat-Bobbi tab present (muse.ai thread 841f6c0d), no ww3_game thread — no debate posted, no tabs touched
- [x] Direction wave attempted (UX + art + synthesis, 3 agents) — all failed same cause: windows_elevated setup_required; recorded as blocked, not retried
- [ ] P0: shell + subagents windows_elevated setup_required — no git/submodules/run_checks/StealthSim/builds/crawl/commit/push/deploys; editor playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 balance stay with Robert/host

## Cycle 2026-12-22 — /loop 29m route-manifest + parity sync (shell down, VERSION 1.3.0, uncommitted)
- [x] Route manifest file-only: dashboard 5/5 anchors + quickbar (`#playables` 3 cards, `#tray-servers` 3 services + copy-only trayCmd, `#mcp-fleet` 8 rows, `#game-systems` exposure 4 + stance 4 tables, `#scripts-health` 6 scripts + governance catalog) + footer v1.3.0; Unity scene routes `Act1_Starter.unity` + `Act2_Protocol.unity`; no sitemap.xml/JS router (static page by design)
- [x] Parity verified file-only: VERSION 1.3.0 = dashboard title/badge/footer/H1 Miller; tray `trayCmd()` non-modal fix holds (lines 468-472); single-UI Title/Settings hold; no dead affordances introduced, no code changed
- [x] Edge `:9222/json/list` verified live via fetch 200 OK (22843 bytes, Chat-Bobbi thread 841f6c0d, no ww3_game thread — no debate posted, no tabs touched); shell terminal evidence: `sandbox enforcement unavailable: windows_elevated setup_required` — no checks/builds/crawl/commit/push/deploys
- [ ] P0 host: restore shell, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), then commit/push

## Cycle 2026-12-22 — /loop portfolio + gap file-sync (shell + workflow down, VERSION 1.3.0, uncommitted)
- [x] Portfolio file-verified: Tier 1 unity-project Act1/Act2 + prototypes/StealthSim + dashboard.html + scripts/run_checks.py; Tier 2 unity-test + godot-test + docs/GAME_DESIGN v0.2 + ENGINE_DECISION Unity-URP wins; Tier 3 mcp-servers 24 submodules reference-staging only; VISION/MEMORY/ROADMAP/DEPLOY/CHANGELOG/README consistent 1.3.0
- [x] Gap extraction file-only: Act 2 live balance + pickup placement + clock tuning pending editor playtest; Title/CameraFollow/PauseMenu attach needs editor check; 13-model CC0 + 8 concepts proposed, none vendored; README drift fixed, direction.md Miller canon v1.3.0 holds
- [x] Edge CDP re-verified via fetch 200 OK: Chat-Bobbi thread present, no ww3_game thread — no debate posted, no tabs touched, no crawl driven
- [ ] P0 host: restore shell sandbox, run checks + StealthSim, editor playtest, then commit/push; no deploys without checks + 2-model pass

## Cycle 2026-12-22 — /loop Tier-1 file-only close-out (shell down, VERSION 1.3.0, uncommitted)
- [x] Gap extraction closed file-only: `check_doc_links` already covers 6 canonical Act2/Title files (lines 53-58) — Next item updated; remaining queue is `check_scene_integrity` Act2-scene extension + live `run_checks.py` re-run (needs shell)
- [x] Parity-first UI re-verified file-only: dashboard v1.3.0 title/badge/footer, no `alert()` stubs, single intentional `localhost:7890` tooltip; TitleScreen single-UI + SettingsMenu Very-Low-locked; MillerProtocol 20-min clock + duplicate guard + delivery warnings; ProtocolPickup re-acquire + sqrMagnitude; LoganRadio toast + pause gates — no code changes needed
- [x] Edge `:9222/json/list` re-verified via fetch 200 OK: Chat-Bobbi thread `https://muse.ai/thread/841f6c0d-2015-4b6a-8c8f-d60831b05252` present, no ww3_game thread — no debate posted, no tabs touched, no crawl driven
- [ ] P0 host: restore shell sandbox, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), then commit/push

## Cycle 2026-12-22 — /loop gap + Edge route-manifest (shell down, VERSION 1.3.0, uncommitted)
- [x] Gap extraction file-only: MillerProtocol fail path silent when `survival` missing (log-only, no game-over); TitleScreen CREDITS button only clears HowTo (no credits panel — dead affordance); SettingsMenu has no persistence (volume/KR reset on reload); LoganRadio audio hook omitted by design (voice budget) — all recorded, no code changed (needs editor compile + playtest)
- [x] Route manifest file-only: dashboard 5/5 anchors (`#playables`, `#tray-servers`, `#mcp-fleet`, `#game-systems`, `#scripts-health`); Unity routes `Act1_Starter.unity` + `Act2_Protocol.unity`; no sitemap.xml/JS router (static page by design); ROADMAP M3/M4 already capture Act 3 + balance + playtest opens — no ROADMAP edit needed
- [x] Edge `:9222/json/list` re-verified via fetch 200 OK this pass: generic Chat-Bobbi thread only, no ww3_game thread — no consensus debate posted, no tabs touched, no crawl driven (needs Robert thread designation + 2-model pass before external sends)
- [ ] P0 host: restore shell sandbox, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), verify 4 gaps above, then commit/push

## Cycle 2026-12-22 — /loop Tier-1 4-gap fix (shell down, VERSION 1.3.0, uncommitted)
- [x] `MillerProtocol` fail latched file-only (`unity-project/Assets/Act2/`): `failed`/`failReason` state, re-acquire survival/radio, one visible fail + radio line + HUD reason even with no SurvivalSystem; victory warns when unrecorded — needs editor compile + playtest
- [x] `TitleScreen` CREDITS fixed file-only (both trees): credits as same-surface section + BACK, hasSave hint ("No save yet — NEW ESCAPE starts the run"), press-any-key beat credits-aware — single UI preserved, no mode split
- [x] `SettingsMenu` persistence file-only (both trees): PlayerPrefs `miller.masterVolume`/`miller.koreanFlavor` load/save, `AudioListener.volume` applied so slider is truthful, save-on-change only — Very Low lock untouched
- [x] `LoganRadio` handling file-only (`unity-project/Assets/Act2/`): cached radio click via `ProceduralAudio` 8-voice budget (dropped when saturated, zero-GC), toast hidden under pause (timer stays frozen) — needs editor playtest for audibility
- [x] Re-verified file-only: 6 files carry fixes, VERSION 1.3.0 untouched, single-UI intact (no Simple/Advanced), no secrets added
- [ ] P0 host: restore shell, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), then commit/push; no deploys without checks + 2-model pass

## Cycle 2026-12-22 — /loop Tier-1 scene-check extension (shell down, VERSION 1.3.0, uncommitted)
- [x] Extended `scripts/run_checks.py` `check_scene_integrity` file-only: keeps unity-test Act1 tag/patrol/system gates, adds unity-project Act1 CameraFollow/PauseMenu/TitleScreen presence + Act2 MillerProtocol/LoganRadio presence + >=3 ProtocolPickup + Kyle delivery reference — live `run_checks.py` re-run still pending (needs shell)
- [x] Gap extraction closed file-only: dashboard title/badge/footer hold 1.3.0; MillerProtocol fail-latch + delivery warnings + 20-min clock hold; TitleScreen credits + hasSave hint hold; SettingsMenu persistence + Very-Low lock hold; LoganRadio pause-gated toast holds; `.gitignore` compliant; secrets sweep hit-free (bounded file scan)
- [x] Edge `:9222/json/list` file-evidence carried: Chat-Bobbi thread present, no ww3_game thread — no debate posted, no tabs touched, no crawl driven
- [ ] P0 host: restore shell (`windows_elevated setup_required`), run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), then commit/push; no deploys without checks + 2-model pass

## Cycle 2026-12-22 — /loop Tier-1 + Edge QA continuation (shell + fetch down, VERSION 1.3.0, uncommitted)
- [x] Tier-1 re-verified: MillerProtocol 20-min + duplicate guard + warnings; ProtocolPickup re-acquire; LoganRadio toast + pause gate; TitleScreen single-UI + hasSave; SettingsMenu Very-Low lock + PlayerPrefs; run_checks covers 6 canonical files; HANDOFF synced
- [x] Secrets sweep hit-free in root docs; .gitignore compliant; no secret values copied
- [ ] P0 host: Edge `:9222` fetch network-denied + shell never started — no route crawl, Muse.ai sweep, console/network triage, checks, builds, commit/push, or deploys; restore shell + fetch, run checks + StealthSim, editor playtest, then commit/push

## Cycle 2026-12-22 — /loop live pass close-out (checks green, pushed c931ddb, VERSION 1.3.0)
- [x] Live: run_checks ALL PASSED + StealthSim 77/77 (x2); committed + pushed c931ddb (16 tracked files, v1.3.0 message); HANDOFF synced here
- [ ] P0 host: Edge `:9222` crawl + Muse.ai sweep denied headless approval (no tabs touched); Unity 6000.6.7f1 absent so no editor playtest or live Act 2 tuning; no deploys without 2-model pass

## Cycle 2026-12-22 — /loop E2E leg attempt (VERSION 1.3.0)
- [x] Unity resolution file-verified: 6000.6.7f1 absent all documented paths, no CLI; C: 150.4 GB free (disk OK, elevation is the blocker); HANDOFF synced, no code changed
- [ ] P0 host: Edge `:9222` retry auto-review-refused (do-not-reroute directive) — no crawl, Muse.ai sweep, or console/network/backend triage; editor playtest + Act 2 tuning need elevated Unity host; no deploys without 2-model pass

## Cycle 2026-12-22 — /loop 29m direction-wave partial (shell down, VERSION 1.3.0, uncommitted)
- [x] Direction wave ran 6+1: 5/6 children failed `windows_elevated setup_required`, 1 research scout succeeded (parity baseline + WW3 postmortem + CC0/MIT reference repos); synthesis recorded as PARTIAL skeleton only, not ratified direction
- [x] File-verified init: VISION 1.3.0 Miller Protocol / direction.md v1.3.0 canon / GAME_DESIGN v0.2 / ENGINE_DECISION Unity URP wins / TODO 1.3.0 / DEPLOY / MEMORY consistent; assets/incoming quarantine empty (nothing vendored); .mcp.json default-on only unity-anklebreaker; secrets sweep hit-free (no values, only field-name/policy text)
- [x] Portfolio tiers hold: Tier 1 unity-project Act1/Act2 + StealthSim + dashboard + run_checks; Tier 2 unity-test + godot-test + docs; Tier 3 mcp-servers 24 submodules reference-staging only
- [ ] P0 host: shell `windows_elevated setup_required` — no git/submodules/checks/StealthSim/builds/Edge crawl/Muse.ai debate/commit/push/deploys; live UX/art re-pass + editor playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 balance stay with Robert/host

## Cycle 2026-12-22 — /loop 29m autonomous close-out (file-only, VERSION 1.3.0, uncommitted)
- [x] Gap extraction closed file-only: MillerProtocol fail latch + delivery warnings + 20-min clock; ProtocolPickup re-acquire + sqrMagnitude; LoganRadio pause-gated toast + 8-voice click; TitleScreen single-UI + credits section + hasSave hint; SettingsMenu PlayerPrefs + Very-Low lock — no code changed
- [x] Route manifest file-only: dashboard 5/5 anchors (`#playables`, `#tray-servers`, `#mcp-fleet`, `#game-systems`, `#scripts-health`); Unity scenes `unity-project/Assets/Act1_Starter.unity` + `unity-project/Assets/Act2_Protocol.unity` + `unity-test/Assets/Act1_Starter.unity`; no sitemap.xml/JS router (static page by design)
- [x] Edge `:9222/json/list` verified live via fetch: generic Chat-Bobbi tab only, no ww3_game thread — no debate posted, no tabs touched, no crawl driven (needs Robert thread + 2-model pass before external sends)
- [ ] P0 host: shell `windows_elevated setup_required` — no git/submodules/run_checks/StealthSim/builds/crawl/commit/push/deploys; editor playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 balance stay with Robert/host

## Cycle 2026-12-22 — /loop 29m direction-wave partial + file sync (shell down, VERSION 1.3.0, uncommitted)
- [x] Direction wave 6+1 partial: 5/6 scouts failed `windows_elevated setup_required`, 1 generic WW3-shooter scout succeeded but REJECTED (conflicts with Miller Protocol canon: direction.md v1.3.0 + VISION 1.3.0 + ENGINE_DECISION Unity URP wins) — no direction ratified, no code changed, fresh UX/art pass still required after shell restore
- [x] File-verified sync: VERSION 1.3.0 = VISION/ROADMAP/MEMORY/DEPLOY headers + dashboard title; GAME_DESIGN v0.2 + README v1.3.0 consistent; direction.md Miller canon holds; assets/incoming quarantine empty (nothing vendored); secrets sweep hit-free in VISION/MEMORY/ROADMAP/TODO/DEPLOY/docs (0 matches)
- [x] Tiers hold file-only: Tier 1 unity-project Act1/Act2 + StealthSim + dashboard + scripts; Tier 2 unity-test + godot-test + docs; Tier 3 mcp-servers 24 submodules reference-staging only + Act 3 beats (GDD only) + CC0/concepts absent (proposed)
- [ ] P0 host: shell `windows_elevated setup_required` (never started, not retried) + Edge `:9222` fetch approval-blocked — no git/submodules/checks/StealthSim/builds/crawl/commit/push/deploys; editor playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 balance + UX/art re-pass stay with Robert/host

## Cycle 2026-12-22 — /loop 29m Tier-1 re-verify (shell down, VERSION 1.3.0, uncommitted)
- [x] Re-verified Tier-1 file-only: MillerProtocol 20-min clock + duplicate guard + delivery/fail warnings + sqrMagnitude; ProtocolPickup re-acquire + 2.5m sqrMagnitude; LoganRadio toast + pause-frozen timer + 8-voice click; TitleScreen single-UI + credits section + hasSave hint; SettingsMenu PlayerPrefs persistence + Very-Low lock; run_checks.py covers 6 canonical Act2/Title files; README v1.3.0 + GAME_DESIGN v0.2 consistent; dashboard title v1.3.0
- [ ] P0 host: shell `windows_elevated setup_required` + Edge `:9222` refused — no checks/builds/crawl/commit/push/deploys; editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 live balance stay with Robert/host

## Cycle 2026-12-22 — /loop 29m autonomous file-only (shell + workflow down, VERSION 1.3.0, uncommitted)
- [x] File-verified: VERSION 1.3.0 = dashboard title/badge/footer + README v1.3.0; VISION/ROADMAP/MEMORY/DEPLOY/GAME_DESIGN v0.2 consistent; unity-project Act2 classes present (MillerProtocol 20f clock + delivery r3, ProtocolPickup r2.5, LoganRadio, TitleScreen, SettingsMenu); ENGINE_DECISION Unity URP wins holds; .gitmodules 24 submodules reference-staging only; secrets sweep hit-free (only BUILDER-PROMPT.md policy wording, no values)
- [x] Direction wave 6+1 failed same cause (windows_elevated setup_required) — recorded as blocked, ran solo file-only passes instead per gamedev no-subagent fallback; no todo list or game code changed before wave end
- [ ] P0 host: shell `windows_elevated setup_required` — no git/submodules/run_checks/StealthSim/builds/Edge crawl/Muse.ai debate/commit/push/deploys; editor playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 balance stay with Robert/host

## Cycle 2026-12-22 — /loop 29m file-only re-verify (shell + Edge down, VERSION 1.3.0, uncommitted)
- [x] Re-verified Tier-1 file-only: MillerProtocol 20-min + duplicate guard + kyleLocation warning; ProtocolPickup r2.5 + Player re-acquire + sqrMagnitude; TitleScreen Miller single-UI; SettingsMenu Very-Low lock + PlayerPrefs persistence; run_checks.py check_scene_integrity already covers canonical Act1/Act2 (TODO queue item closed, live re-run pending)
- [x] Secrets sweep: 36 pattern hits confined to mcp-servers third-party field names + BUILDER-PROMPT policy wording — no secret values in owned docs/code; .gitignore compliant
- [x] Edge `:9222/json/list` refused (no listener) — no CDP crawl, no Muse.ai debate, no tabs touched; no commit/push/deploys (checks could not run)
- [ ] P0 host: restore shell sandbox + start Edge :9222, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), then commit/push

## Cycle 2026-12-22 — /loop 29m autonomous file-only (shell down, Edge live, VERSION 1.3.0, uncommitted)
- [x] File-verified Tier-1: Act1_Starter CameraFollow/PauseMenu/TitleScreen present; Act2 MillerProtocol/LoganRadio/3x ProtocolPickup present; TitleScreen single-UI + SettingsMenu Very-Low lock + PlayerPrefs; dashboard 5/5 anchors + v1.3.0 title; VERSION 1.3.0 sync holds, no bump
- [x] Edge `:9222/json/list` live 200 OK: 16 targets, no Muse.ai tab, no ww3_game thread — no debate posted, advisory only; secrets sweep hit-free in owned docs
- [ ] P0 host: shell `windows_elevated setup_required` — no checks/builds/crawl/commit/push/deploys; restore shell, run checks + StealthSim, editor playtest, then commit/push

## Cycle 2026-12-23 — /loop Git-sanitization file-only (shell + Edge down, VERSION 1.3.0, uncommitted)
- [x] Gap extraction vs VISION/GAME_DESIGN file-only: stealth/survival/choice/mood pillars hold in code (PatrolMover scream-convergence, SurvivalSystem meters, MillerProtocol 3-route + 20-min clock, TitleScreen single-UI + SettingsMenu Very-Low lock); scope holds (no multiplayer/vehicles/guns/open world/HDRP). Open: Act 3 code absent (GDD beats only, by design until Act 2 balance locks), Act 2 live balance/placement tuning, 13-model CC0 + 8 concepts absent (proposed)
- [x] Git file-only: `.gitmodules` lists 24 submodules (Tier 3 reference-staging); `.git/HEAD` not present under ww3_game (parent-workspace submodule layout) — no fetch/pull/merge attempted without shell; tree left untouched
- [x] Dashboard 5/5 anchors re-verified; MillerProtocol 20-min clock + TitleScreen credits/hasSave + SettingsMenu PlayerPrefs re-verified; secrets sweep hit-free in owned docs
- [ ] P0 host: shell `windows_elevated setup_required` + Edge `:9222` refused (10061) — no checks/StealthSim/builds/crawl/commit/push/deploys; restore shell + Edge, run checks + StealthSim, editor compile + playtest, then commit/push

## Cycle 2026-12-23 — /loop 29m MASTER file-only (shell down, Edge refused, VERSION 1.3.0, uncommitted)
- [x] Init file-only: VISION 1.3.0 / MEMORY / ROADMAP M1-M5 + tiers / TODO 1.3.0 / DEPLOY / README v1.3.0 / CHANGELOG 1.3.0 / IDEAS / GAME_DESIGN v0.2 / direction.md v1.3.0 Miller canon / dashboard v1.3.0 title / run_checks.py 6 canonical Act2/Title files / Tier-1 MillerProtocol 20f + TitleScreen single-UI + SettingsMenu PlayerPrefs + Very-Low lock / .gitignore compliant; gamedev INDEX read (small-mode waived — maintenance pass, not a new build, so modes/waves/gates skipped)
- [x] Portfolio tiers hold: Tier 1 unity-project Act1/Act2 + StealthSim + dashboard + scripts; Tier 2 unity-test + godot-test + docs; Tier 3 mcp-servers 24 submodules reference-staging only + Act 3 GDD-only + CC0/concepts proposed-absent
- [x] Edge `:9222/json/list` refused (10061, no listener) + shell `windows_elevated setup_required` (never started, not retried) — no CDP crawl, no Muse.ai debate, no tabs touched; secrets sweep hit-free in owned docs (README/DEPLOY/MEMORY/docs scope)
- [ ] P0 host: restore shell + Edge :9222, run `python scripts/run_checks.py` + StealthSim 77/77, editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low), Act 2 balance/placement tuning, then commit/push; no deploys without checks + 2-model pass

## Cycle 2026-12-23 — /loop 29m MASTER live-checks pass (shell via approval, VERSION 1.3.0, committed)
- [x] Live: `git fetch` clean (0/0 vs origin/main), 24 submodules initialized, `run_checks.py` ALL PASSED + StealthSim 77/77; committed + pushed pending HANDOFF/TODO cycle entries
- [x] Edge `:9222/json/list` live 200 OK: 11 targets, no Muse.ai tab, no ww3_game thread — no debate posted, no tabs touched, advisory only
- [ ] P0 host: Unity editor absent on THIS host (no `unity` CLI) — editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low) + Act 2 live balance/placement tuning stay with Robert/host; no deploys without checks + 2-model pass
