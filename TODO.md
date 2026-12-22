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
- [ ] Act 2 balance: route difficulty curves (Alpha nest timing, police post patrol), infection clock tuning (canonical 20 min per CHANGELOG 1.3.0; code aligned 2026-12-22 — tune pickup placement + difficulty next), pickup placement pass
- [ ] Title screen / menu scene with THE MILLER PROTOCOL branding + story intro text (`TitleScreen.cs`/`SettingsMenu.cs` Miller fiction tracked in both projects per file search — needs editor compile check + scene attach; prior "untracked" wording was stale)
- [ ] Zombie scream-alert polish: re-tune `PatrolMover` radio convergence as pack-scream fiction
- [ ] Hand-playtest `builds/WW3_Act1.exe` (now Act 1 + Act 2) on the HD 520: 30fps+, feel, audio
- [ ] Act 3 outline: The Last Bridge + Alone/Taken/Together endings in `docs/GAME_DESIGN.md`
- [ ] Confirm Unity editor 6000.6.7f1 present on THIS machine (v1.0.8 install was on another box); else run `scripts\install-unity.ps1` elevated (needs ~10 GB free)
- [ ] Open `unity-project/` in the editor and confirm `Act1_Starter.unity` plays at 30fps+ Very Low
- [ ] Governance gaps (file-verified 2026-12-22): VERSION 1.3.0 triple-sync across docs/dashboard (VISION/ROADMAP/MEMORY/DEPLOY synced this pass); `direction.md`/stages still pre-pivot stale fiction — needs Miller re-direction; 13-model CC0 vendor + 8 concepts proposed, not present; dashboard version string must match VERSION.md per `run_checks.py`
- [x] Act 2 robustness (file-only 2026-12-22): `MillerProtocol` warns on missing `kyleLocation`/delivery config + duplicate-Instance guard; `ProtocolPickup` re-acquires Player; clock aligned to canonical 20 min — needs editor compile + playtest
- [ ] Checks/docs drift (file-only 2026-12-22): `SCENE_WIRING.md` intro says systems "not yet placed" under a COMPLETED v1.0.8 header; `run_checks.py` covers `unity-test/` Act1 scripts but not canonical `unity-project/` Act2 files — extend checks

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
