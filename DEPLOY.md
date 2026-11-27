# DEPLOY — setup and run (Windows 10, low-spec laptop)

**Version:** 1.0.5 (see [VERSION.md](VERSION.md)).

## Prereqs (current machine state, 2026-11-26)

- **.NET SDK 10.0.404** — installed per-user at `C:\Users\jakeg\.dotnet` (no
  admin needed; official `dotnet-install.ps1`). `C:\Users\jakeg\.dotnet` is in
  the user `PATH` and `DOTNET_ROOT` is set to the same. Verify: `dotnet --version`.
- **Node 26.x**, **Python 3.14.x** (command: `python`, not `python3`).
- **Git submodules** — all 24 MCP servers initialized:
  `git submodule update --init --recursive --depth 1`.
- **Godot MCP bridge** — built once: `cd mcp-servers/godot/Coding-Solo.godot-mcp && npm install && npm run build`
  (re-run after pulling that submodule).
- **Unity** — NOT yet installed on this machine. Editor install requires admin
  elevation (UAC) and ~10 GB+ free disk. Plan: Unity Hub (MSIX, per-user) then
  Unity 6000.6.x editor via Hub/Winget. This project's scenes were authored in
  Unity 6000.6.7f1 (see `ProjectSettings/ProjectVersion.txt`).
- Godot 4.3 stable: **installed** at `tools/godot/` (gitignored). `GODOT_PATH` is set
  to `tools\godot\Godot_v4.3-stable_win64_console.exe`. Verified:
  `Godot_v4.3-stable_win64_console.exe --headless --path godot-test` exits 0.
- Unreal Engine: NOT installed (needs 80GB+; research via MCP only).

## Install

```powershell
# One command: full admin-free bootstrap (dotnet SDK, submodules, Godot MCP build, health checks)
powershell -ExecutionPolicy Bypass -File scripts\bootstrap.ps1

# Then, MCP deps
.\scripts\install-mcp.ps1
```

Unity (Hub + 6000.6.x editor) installs via `scripts\install-unity.ps1` — run it from an
**elevated** PowerShell; the editor step needs admin and ~10 GB+ free disk.

Re-run after any submodule pull; rebuild TS (`npm run build`) in the
`Coding-Solo.godot-mcp` submodule after `git pull` inside it.

## Run

- **Pure-C# prototype (fastest, no GPU):**
  `dotnet run --project prototypes/StealthSim -- --test` (77/77) and
  `dotnet run --project prototypes/StealthSim -- --benchmark`.
- **Unity canonical project:** open `unity-project/` in Unity Hub
  (Unity 6000.6.x), scene `Assets/Act1_Starter.unity`. The local MCP package
  resolves from `mcp-servers/unity/AnkleBreaker.unity-mcp-plugin` — keep
  submodules initialized. Activate URP per [unity-project/URP_SETUP.md](unity-project/URP_SETUP.md).
- **Unity testbed:** open `unity-test/` in Hub, bridge auto-registers on `:7890`.
  Round-trip proof:
  `node scripts/mcp-call.js . node mcp-servers/unity/AnkleBreaker.unity-mcp-server/src/index.js -- tools/call '{"name":"unity_list_instances","arguments":{}}'`
- **Godot probe:** `node scripts/mcp-session.js node mcp-servers/godot/Coding-Solo.godot-mcp/build/index.js -- godot-test` (MCP bridge resolves `GODOT_PATH`; `get_godot_version` returns `4.3.stable`).
- **Health runner:** `python scripts/run_checks.py` (exits 0 = all green).
- **Dashboard (static, no server):** open [dashboard.html](dashboard.html) in a browser.

## Build / release

No CI. Itch.io private Windows x64 (Very Low preset) is manual from Unity.
Keep `Library/Temp/Logs/UserSettings` + `tools/godot/*` uncommitted (see [.gitignore](.gitignore)).
