# IDEAS — aggressive pivots and expansions

0. **One-command bootstrap:** ✅ shipped as `scripts/bootstrap.ps1` — per-user
   .NET install, submodule init, Godot MCP build, `run_checks.py`, all
   idempotent. Next: also install Unity Hub/editor via `scripts/install-unity.ps1`
   and fold it into the same flow when elevated.
1. **Dashboard-first workflow:** this repo now has [dashboard.html](dashboard.html)
   consolidating Run / MCP / Docs / Scripts on one page. Next: live log tail
   + one-click MCP smoke buttons (Tauri shell-out) instead of pasted commands.
2. **Tray commander:** no tray icon exists today. Cheapest real option: Python
   `pystray` + `unity_list_instances` poll, Start/Stop bridge, Open dashboard,
   Quit servers. Defer Electron/Tauri until M2.
3. **StealthSim before engine:** implement `prototypes/StealthSim` FIRST and tune
   detection math headless — 10x faster iteration than Unity domain reloads.
4. **Godot-first vertical slice:** Unity 6000 boots but reloads cost minutes;
   mirror Act 1 in `godot-test/` (Compatibility renderer) for same-day playtest.
5. **U-T15 fix or drop:** game-view capture writes no file — either focus Game
   view before capture or delete the step and bless position-polling as proof.
6. **Submodule diet:** 24 vendored servers is heavy; pin 3 (AnkleBreaker U4,
   Coding-Solo G1, sam-david R8) as supported, move rest to on-demand clones.
7. **Language port:** GDScript mirror of `PatrolMover`/`PlayerMove` for Godot
   parity; keep C# canonical for Unity.
8. **Miller Protocol roguelite runs (aggressive):** make Act 2's three routes
   order-randomized runs with persistent corruption between attempts — the
   Underground Police remember how much you bribed last run; the Resistance
   remembers who you saved first. Turns the three-cure spine into replayable
   structure without new content.
9. **Infection mechanic as difficulty dial:** Ethan carries a slow infection
   tick (from the Alpha's attacks); the Miller family's research slows it.
   Lets the game scale stakes for experts while story stays fixed.
10. **Zombie ecosystem:** packs that hunt each other's noise — players can
   throw bottles to stage zombie-vs-zombie diversions instead of pure stealth.
11. **Audio-reactive horde:** feed the procedural growl layer from actual
   player noise radius (already computed) so the soundscape *is* the threat
   meter — spooky on headphones, zero cost on the potato budget.
