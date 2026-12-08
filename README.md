# THE MILLER PROTOCOL — hyper-reactive zombie survival

The world fell to the **hyper-reactive zombie race** in 72 hours. You are
**Ethan** — an ordinary man who refused to end — with **Rogan** at your back,
the Resistance's radio in your ear, and the infected **Miller family** (dad
**Kyle**, mom **Augusty**) to protect. Kyle was hit by a special Alpha zombie
and has days to live. Saving him takes three things — **the Blue Serum, the
Z-Core, and the Black Bag** — one from the Resistance, one from the Alpha
itself, one bought from the corrupt **Underground Police** who still run the
old world's checkpoints. That is the Miller Protocol: a fight for our
civilization, won by people with no powers at all.

Pillars: stealth over shooting (cone-of-vision, noise, scream-alert horde
convergence); survival pressure (hunger, cold, stamina, medicine, tea);
choices matter (bribe vs sneak vs trust, and who you save first); low-spec
stylized (green apocalypse fog + glowing eyes carry the horror, not poly count).

## Status

**Active pre-production (v1.0.8).** Last significant activity: **2026-12-03** —
Act 1 scene fully wired via the AnkleBreaker MCP bridge (checkpoint/safehouse/
lights/guard/shelter/surfaces + CameraFollow), Act 1 loop verified in playmode
(win / interrogation+alarm / capture), URP 17.6.0 activated with URP Lit
materials, and the first Windows player build (`builds/WW3_Act1.exe`, headless
`BuildScript.cs`). Nov 26: environment bootstrap + `unity-project/` promotion
(v1.0.7). Nov 10–11 shipped v0.9.6–v1.0.1: an Act 1 vertical slice with low-spec
performance optimization, checkpoint bribery audio, shelter/safehouse distance
optimization, and multi-guard raycast interleaving.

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
3. **Unity 6000.6.7f1** — installed per-user (`C:\Users\jakeg\Unity\Hub\Editor\6000.6.7f1`) with the `windows-il2cpp` build module; Personal license active. Open `unity-project/` in Unity Hub. URP + Very Low are already active.
4. MCP servers: `\scripts\install-mcp.ps1`, then point your AI client at `.mcp.json` (pi uses `.pi/mcp.json`).
5. Run the no-engine prototype: `dotnet run --project prototypes/StealthSim -- --test` (77/77).
6. Headless build: `Unity.exe -batchmode -quit -projectPath unity-project -executeMethod BuildScript.Build` → `builds/WW3_Act1.exe`.

Do not install Unreal Engine on the dev laptop unless you free 80 GB+ and accept a 5 fps editor; research via MCP servers instead.
