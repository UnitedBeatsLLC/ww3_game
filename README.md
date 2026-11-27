# WW3: Escape from North Korea

A stealth-survival game: WW3 breaks out and you are a civilian in Chongjin with 72 hours before the northern front collapses. No guns-blazing — you sneak, barter, hide, and run: avoid patrols, manage hunger/cold/stamina, forge papers, bribe guards, cross the Tumen river into China, then the DMZ to freedom.

Pillars: stealth over shooting (cone-of-vision, noise, light/shadow, curfew); survival pressure (hunger, cold, stamina, medicine, batteries); choices matter (papers vs bribe vs river vs tunnel, who you trust); low-spec stylized (night fog + searchlights carry the mood, not poly count).

## Status

**Active pre-production (v1.0.6).** Last significant activity: **2026-11-26** — environment bootstrap (per-user .NET 10 SDK, all 24 MCP submodules initialized, Godot 4.3 + MCP bridge installed/verified), promotion of `unity-project/` to a full Act 1 Unity project, one-command `scripts/bootstrap.ps1`, Unity installer scripts, zero-sqrt corrections, and an Act 1 scene bug fix + wiring gap guide (`unity-project/SCENE_WIRING.md`). Nov 10–11 shipped v0.9.6–v1.0.1: an Act 1 vertical slice with low-spec performance optimization, checkpoint bribery audio, shelter/safehouse distance optimization, and multi-guard raycast interleaving.

Primary engine: **Unity 2022 LTS / Unity 6 LTS + URP** (laptop-friendly, runs on Intel HD 520 + dual-core). Unreal Engine 5 is research-only (docs + MCP — too heavy for the dev laptop, see `docs/ENGINE_DECISION.md`). Built AI-first with Model Context Protocol (MCP) servers for Unity + Unreal.

## Repo layout

- `docs/` — `ENGINE_DECISION.md` (Unity vs Unreal on this laptop), `GAME_DESIGN.md` (GDD v0.1), `MCP_SETUP.md`, `MCP_TESTS.md`
- `mcp-servers/` — 24 vendored MCP servers (9 Unity + 8 Unreal + 7 Godot); initialized via `git submodule update --init --recursive`
- `unity-project/` — **canonical** Unity 6.0 URP project (Act 1 scene + scripts, built-in RP by default; see `unity-project/URP_SETUP.md` to activate URP, `unity-project/SCENE_WIRING.md` to finish scene wiring)
- `unity-test/` — MCP round-trip testbed (Act 1 starter scene + scripts, Unity 6.0.6f1)
- `prototypes/` — pure C# / console prototypes (no engine needed), including a top-down console stealth sim (patrol cones, noise, light) — **77/77 tests passing**
- `godot-test/` — engine test project (verified headless with Godot 4.3 in `tools/godot/`, gitignored); `scripts/` — setup scripts
- `.mcp.json` / `.vscode/mcp.json` — MCP client config

## Quickstart (Windows 10, low-spec)

**One command:** `powershell -ExecutionPolicy Bypass -File scripts\bootstrap.ps1` installs the .NET SDK (per-user), initializes submodules, builds the Godot MCP bridge, and runs the full health check. Then:

1. **.NET SDK 10** — installed per-user at `~/.dotnet` (see `DEPLOY.md`). Verify: `dotnet --version`.
2. **Submodules** — `git submodule update --init --recursive --depth 1` (already initialized).
3. Install Unity Hub, then **Unity 6000.6.7f1** (or newer 6000.6.x — see `DEPLOY.md` and `scripts\install-unity.ps1`). Open `unity-project/` in the Hub. Set Quality to Very Low. Activate URP via `unity-project/URP_SETUP.md`.
4. Activate MCP servers: `.\scripts\install-mcp.ps1`, then point your AI client at `.mcp.json`.
5. Run the no-engine prototype: `dotnet run --project prototypes/StealthSim -- --test` (77/77).

Do not install Unreal Engine on the dev laptop unless you free 80 GB+ and accept a 5 fps editor; research via MCP servers instead.
