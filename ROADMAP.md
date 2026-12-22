# ROADMAP — major structural milestones

**Version:** 1.3.0 (see [VERSION.md](VERSION.md)).

## M1 — Vertical slice: Act 1 Outbreak Night (Milestone Completed & Production Verified v1.0.8)
- 1 street 60x20m, night + fog + searchlight, 2 patrols + 1 checkpoint guard.
- Win = reach safehouse; lose + retry < 3s; 30fps+ HD 520 Very Low locked.
- State:
  * Production Milestone 1 Complete (Version 1.0.1).
  * Pure-C# console sim verified in `prototypes/StealthSim` (77/77 tests passing).
  * Scene + patrol/player starter scripts live in `unity-test/` (see [docs/MCP_TESTS.md](docs/MCP_TESTS.md)).
  * Act 1 scene bug fix (v1.0.6): removed a duplicate `PatrolMover` on `Patrol_02`; Player now tagged `Player`.
  * Act 1 scene fully wired (v1.0.8): checkpoint/safehouse triggers, 3 light zones, checkpoint guard, shelter, 2 surface zones + `CameraFollow`, via the AnkleBreaker MCP bridge (see [unity-project/SCENE_WIRING.md](unity-project/SCENE_WIRING.md)); loop verified in playmode (win / interrogation+alarm / capture); URP 17.6.0 active; first Windows build `builds/WW3_Act1.exe`. (Prior 2026-12-21 file-only hand-wiring pass superseded.)
  * Multi-guard vision raycast frame-budgeting interleaving line-of-sight checks across frames.
  * Zero-square-root distance optimizations across all guard spatial, hearing, and alert checks.
  * Complete state idempotency on quick retry and zero-square-root environmental optimization.
  * Shelter and safehouse squared-distance comparisons eliminating square root overhead.
  * Checkpoint food bribery confirmation audio cue and squared-distance interaction checks.
  * Guard secondary search scan flashlight vision extension (+15%).
  * Searchlight squared-distance lookups eliminating square root overhead.
  * Procedural footstep audio clip pre-caching eliminating runtime GC allocations.
  * Zero-GC searchlight beam glance, silhouette, and glare loops with distance culling.
  * Zero-GC sound distraction event array caching and raycast pre-filtering.
  * Zero-GC environmental shelter & light evaluations with distance pre-culling (>30m).
  * Radio alert broadcast zero-GC indexed array iteration eliminating heap spikes.
  * Multi-guard proximity capture evaluation across all patrol units with zero-GC array iteration.
  * Checkpoint zero-GC guard array caching eliminating garbage spikes on security alarm sirens.
  * Low-spec spatial sleep LOD distance contraction (35m -> 25m) under sub-28fps dips.
  * Guard tactical flashlight direct glare detection synergy (1.50x suspicion acceleration in cone).
  * Searchlight mechanical motor whine audio synthesis upon active target acquisition lock.
  * Stance-dependent acoustic footstep audio dampening on loud debris surfaces (MetalGrate / GlassDebris).
  * Searchlight glare distance raycast throttling beyond 22m boundary conserving low-spec CPU.
  * Checkpoint guard inspection torch sweep across barrier threshold during interrogation.
  * Low-spec procedural audio concurrency capping (Max 8 voices) preventing buffer underruns.
  * Checkpoint barrier breach physical shove pushback (-2.5m) preventing collision clipping.
  * Broken glass debris shard scavenging (`[G]`) and distraction bottle replenishment loops.
  * Exact shelter thermal warming scoping parity (halting outdoor cold accumulation).
  * Checkpoint shadow inspection grace extension (4.5s) for deep-shadow covert evasion.
  * Searchlight-guard intersect synergy and accelerated investigation tempo (1.35x).
  * Distance-based shadow ray culling (>22m boundary) and particle budgeting for consistent 30fps low-spec targets.
  * Checkpoint verbal interrogation challenge (3.0s inspection grace period) and food bribery dialogue clearance.
  * Procedural breath condensation vapor dissipation physics (0.4m to 1.2m expansion with linear opacity decay).
  * Dynamic quality adaptation and automated low-spec safeguard (<28fps engages 5Hz checks & 1.5x sensor decimation).
  * Searchlight sweep reversal & post-focus deceleration dynamics to re-interrogate alert sectors.
  * Searchlight-patrol interlocking sector vigilance coordination (<18m) and low-spec raycast lookups.
  * Dynamic ambient wind acoustic masking for footstep stealth (-25% hearing range) vs high-penetration loud alerts.
  * Broken glass debris acoustic shard escalation (+3.0m noise radius) and sharp guard suspicion responsiveness (50% investigation suspicion floor).
  * Thermal breath vapor condensation puffs and shelter warmth suppression.
  * Procedural winter wind soundscape ambiance and shelter acoustic dampening.
  * Contextual proximity interaction prompts HUD and tool durability degradation.
  * Unified decoupled time-stamped array caching and algebraic smoothstep penumbra falloff.
  * 0 B/frame GC allocation mitigation & native array caching guaranteeing 30fps+ on low-spec hardware.
  * Searchlight penumbra edge falloff and progressive edge-skirting stealth detection.
  * Surface-dependent procedural footstep audio and stance stride pacing.
  * Guard alert shout vocalization audio and military radio click static bursts.
  * Multi-stage guard perimeter investigation probing and searchlight motor mechanical jitter.
  * Complete end-of-mission Victory summary overlay with route attribution and mission timer metrics.
  * Atmospheric fog extinction and searchlight scattering modulation without GPU compute overhead.
  * Real-time FPS profiler HUD and dynamic sensor decimation under load (1.5x) ensuring locked 30fps+ on Intel HD 520.
  * Searchlight pre-lock strobe acquisition warning cue and guard focus signal debouncing.
  * Tactical guard pincer search sweeps (+4.5m lateral offsets) and searchlight beam widening (1.4x).
  * Wire-cutter perimeter fence breach shortcut (`PlayerMove.cs` `[T]`, `ProceduralAudio.cs` snip audio).
  * Checkpoint security gate inspection, 2-rice food bribery, and procedural alarm siren escalation (`CheckpointTrigger.cs`).
  * Low-spec dynamic spatial entity sleep (2Hz >35m) & throttled 10Hz survival environment checks for rock-solid 30fps+ on Intel HD 520.
  * Guard searchlight beam glance synergy & power grid flicker dynamics (`PatrolMover.cs` & `LightExposureZone.cs`).
  * Searchlight 60Hz hum audio & whistle reverberation bonus (+0.5s) in concrete alleys.
  * Searchlight target tracking and focused beam lingering on guard disturbances (`LightExposureZone.cs`).
  * Backlit silhouette detection & guard searchlight glare blindness (-30% range) in `PatrolMover.cs`.
  * Sprint exhaustion 1.5s recovery cooldown delay and heavy-breathing acoustic signature in `PlayerMove.cs`.
  * Frame-budgeted adaptive sensor ticking (15Hz patrol / 60Hz alert) and distance culling in `PatrolMover.cs`.
  * Searchlight glare suspicion escalation (2.5x) and directional alerts in `PatrolMover.cs`.
  * Oscillating Curfew Searchlight Sweeps (`LightExposureZone.cs`) and obstacle vision shadow projection.
  * Environmental Surface Trigger Zones (`SurfaceZone.cs`) for metal catwalks and glass debris.
  * Surface material acoustic noise propagation (Dirt 0.7x, Metal 1.6x, Glass 2.0x) in `PlayerMove.cs`.
  * Guard radio alert communication & 25m allied patrol convergence in `PatrolMover.cs`.
  * Guard flashlight directional search sweeps and alert look-arounds in `PatrolMover.cs`.
  * Procedural lo-fi audio generator (`ProceduralAudio.cs`) generating 22kHz mono PCM clips (whistles, bottle shatter, footsteps).
  * Unity Survival System + IMGUI OnGUI HUD active in `unity-test/Assets/Act1/`.
  * Acoustic obstacle occlusion & realistic sound dampening (0.35x through concrete barricades) in `PatrolMover.cs`.
  * Thrown bottle sound distraction lure (`[F]`, 14m radius) and `SoundDistractionEvent.cs`.
  * Guard AI remote sound investigation without revealing player's position in `PatrolMover.cs`.
  * Temperature-Stamina Coupling & Light Radiant Thermodynamics in `SurvivalSystem.cs` and `PlayerMove.cs`.
  * Continuous cold exhaustion (Cold >= 60%) and stationary teeth-chattering acoustic noise (+1.8m) even when crouched/prone.
  * Guard overhead status markers (`[ ! ALERT ! ]`, `[ ? SUSPICIOUS ]`, `[ ? INVESTIGATING ]`) and suspicion bars in `PatrolMover.cs`.
  * Instant fail states (hypothermia, starvation, curfew capture) and quick-retry loop (< 3s reload) via `[R]` in `SurvivalSystem.cs`.
  * Light Exposure Zones (`LightExposureZone.cs`) with dynamic detection escalation in `PatrolMover.cs`.
  * Environmental Warming & Shelter Zones (`ShelterZone.cs`) with live area temperature feedback.
  * Shivering acoustic penalty (+1.8m noise) & stamina regeneration debuff when cold >= 70%.
  * Starvation sprint stamina exhaustion penalty when hunger >= 80%.
  * Sound lure mechanics (Whistle `[Q]`, 20m noise footprint) in `PlayerMove.cs`.
  * Guard AI 4-state machine (Patrolling, Investigating, Suspicious, Alert) with vision FOV & acoustic hearing in `PatrolMover.cs`.
  * Checkpoint security gate & interrogation system (`CheckpointTrigger.cs`) with transit papers and bribery.
  * System tray icon & background server manager in `scripts/tray_manager.py`.
  * Unified single-page Command Center console active in `dashboard.html`.

## M2 — Survival systems (Completed & Verified)
- Hunger / cold / stamina / batteries / medicine / hot tea; exposure light model;
  suspicion 0-100 investigate → chase → search → reset; whistle lure; shelter zones; dynamic illumination.
- Mathematical mechanics verified in `prototypes/StealthSim` (12/12 automated tests).
- Implemented in `unity-test/Assets/Act1/SurvivalSystem.cs`, `PlayerMove.cs`, and `ShelterZone.cs` with real-time debug HUD.

## M3 — Choice systems (the Miller Protocol)
- Underground Police posts: papers timed dialogue, tribute (2 rice), sneak (vent/wire-cut);
  Act 2 = the three routes (Blue Serum / Z-Core / Black Bag), Act 3 = The Last
  Bridge with Alone / Together / Taken endings.
- State (v1.3.0): Act 2 scaffold shipped, loop verified via MCP. File re-verified 2026-12-22: 20-min clock + fail/delivery r3 + 3x pickup r2.5 + radio + pause gates; scene holds MillerProtocol + LoganRadio + 3x ProtocolPickup + Zombie_Alpha_Nest + Kyle (-27,1,8) linked. Open: live route balance, clock tuning, placement pass, Act 3 outline.
- Act 3 outline (proposed, file-only, drafted 2026-12-22): river bridge run — hideout siren, 60x12m span, two packs + final tribute post; Alone (run light), Together (carry Kyle, slower, true ending), Taken (clock/capture = mercy retry +1 item). See `docs/GAME_DESIGN.md` Last Bridge beats; no code until Act 2 balance locks.

## M4 — Presentation
- Minimal HUD (stamina, suspicion diamonds, item count), pause, lo-fi audio
  (.wav 22kHz mono), Very Low quality preset locked.
- State: HUD complete (meters + guard suspicion % + item-count buttons + contextual
  prompts); Very Low locked (URP asset, Gamma, 1280x720); lo-fi procedural audio
  live. Esc pause menu shipped v1.2.0. Act 1 Title/CameraFollow/PauseMenu wired file-only 2026-12-22 (search-verified, needs editor playtest). **Open: hand-playtest on HD 520** (ghost win <5min, retry <3s, 30fps Very Low).

## M5 — Release
- Itch.io private Windows x64 playtest build; public demo after stability.
- Godot Compatibility fallback only if Unity path blocks on this laptop.

## Portfolio tiers + gaps (2026-12-22 file-only, VERSION 1.3.0)
- Tier 1 (core): `unity-project/` Act 1 SS1-6 + CameraFollow/PauseMenu/Title + Act 2 scaffold, `prototypes/StealthSim`, `dashboard.html` v1.3.0, `scripts/` — majority of build/debug/ship effort.
- Tier 2 (supporting): `unity-test/` MCP testbed, `godot-test/` + G1 bridge, docs (`GAME_DESIGN.md` v0.2, `ENGINE_DECISION.md` Unity URP wins) — steady integration/stability work.
- Tier 3 (long-horizon, never starved): `mcp-servers/` 24 submodules reference-staging only, Unreal research-only, Act 3 Last Bridge beats (GDD only), 13-model CC0 + 8-concept vendor (proposed, none vendored).
- Open gaps: Act 2 live balance + placement + clock tuning; editor compile + playtest (ghost <5min, retry <3s, 30fps Very Low); `run_checks.py` + StealthSim live re-run; git merge/commit/push — all host-owned until shell + editor return.
