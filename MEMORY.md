# MEMORY — architectural observations (v1.0.7)

- Repo is **MCP-toolchain-first**: 24 submodules under `mcp-servers/` (9 Unity +
  8 Unreal + 7 Godot). Upstreams are source of truth; `.mcp.json` default-on is
  only `unity-anklebreaker`, rest `disabled` (one Unity bridge at a time — they
  share the Editor connection). As of v1.0.2 all submodules are **initialized**
  (`git submodule update --init --recursive --depth 1`), which unblocks the
  `unity-test`/`unity-project` local package reference to the AnkleBreaker plugin.
- Two Unity testbeds: `unity-test/` is the **versioned MCP round-trip testbed**
  (Act 1 starter scene + scripts, Unity 6000.6.7f1); `unity-project/` is now the
  **canonical Act 1 project** (mirror of unity-test minus screenshots, built-in
  RP, URP activation documented in `unity-project/URP_SETUP.md`). Act 1 scripts
  are render-pipeline agnostic (IMGUI/Gizmos only), so the URP switch is purely
  project-settings work.
- **Dev environment is non-admin.** Machine-wide installs (Unity editor) require
  UAC and are blocked in unattended sessions. Per-user installs work: .NET 10 SDK
  lives in `C:\Users\jakeg\.dotnet` (set via `dotnet-install.ps1`), user `PATH`
  + `DOTNET_ROOT` updated. `python` is the correct command (no `python3` shim).
- Scripts are already minimal and single-purpose — do NOT merge them:
  `scripts/mcp-call.js` (one-shot stdio call), `scripts/mcp-session.js`
  (persistent session for run→poll→stop), `scripts/mcp-run.py` (file-param
  variant with `$file` inline), `scripts/install-mcp.ps1` (Node/Python deps),
  `scripts/run_checks.py` (universal health runner — exits 0 when green),
  `scripts/bootstrap.ps1` (admin-free, one-command green), and
  `scripts/install-unity.ps1` (elevated Hub + editor installer).
- `scripts/run_checks.py` now passes fully after two fixes: (1) `dotnet` on PATH,
  (2) Godot G1 MCP TypeScript built (`npm run build` produces `build/index.js`).
  Unreal R8 is intentionally a non-blocking timeout note (research-only).
- Known fragile points: U-T15 game-view screenshot writes no file (use position
  polling instead); one-shot clients can't poll Godot `get_debug_output`
  (needs persistent session); Unity domain reload ~2–4 min on dual-core after
  script add; Safe Mode trips on Rider/VS TestRunner packages (removed from
  manifest). Submodule working trees must stay clean — `npm install` mutates
  `package-lock.json`; revert it after building MCP submodules.
- Dashboard keeps an embedded version string that must match `VERSION.md`
  (`scripts/run_checks.py` enforces this). Bump both together on every release.
- Unity Hub 4.0.2 is installed per-user (MSIX). The Unity **editor** is NOT yet
  installed: it needs UAC elevation and ~10 GB+ free disk (machine had ~16 GB
  free). `scripts/install-unity.ps1` codifies the install for an elevated prompt.
- Godot 4.3 stable is installed portable at `tools/godot/` (gitignored) and
  `GODOT_PATH` points at `Godot_v4.3-stable_win64_console.exe`. The `godot-test`
  scene runs headless (exit 0) and the Coding-Solo MCP bridge resolves it via
  `GODOT_PATH` (`get_godot_version` → `4.3.stable`).
- `unity-project/Assets/Act1_Starter.unity` is wired file-only 2026-12-21 (3x `PatrolMover`, `CheckpointTrigger`, `SafehouseTrigger`, 3x `LightExposureZone`, `ShelterZone`, 2x `SurfaceZone` per `unity-project/SCENE_WIRING.md`; all script GUIDs verified against `*.cs.meta`). Live editor playtest still blocked (shell sandbox down). `unity-test/` scene left untouched pending testbed-scope decision.
- StealthSim Test 42 (GC/sub-ms perf probe) is timing-sensitive on shared dual-core boxes: keep the 200-step warmup + `GC.GetAllocatedBytesForCurrentThread` + `TotalMilliseconds` form (thresholds unchanged: <0.10ms/step, <250KB). `GC.GetTotalMemory(false)` deltas flake under background GC — never use them for per-test allocation asserts.
