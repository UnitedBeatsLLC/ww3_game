# MEMORY — architectural observations (v1.3.0)

- Repo is **MCP-toolchain-first**: 24 submodules under `mcp-servers/` (9 Unity +
  8 Unreal + 7 Godot). Upstreams are source of truth; `.mcp.json` default-on is
  only `unity-anklebreaker`, rest `disabled` (one Unity bridge at a time — they
  share the Editor connection). As of v1.0.2 all submodules are **initialized**
  (`git submodule update --init --recursive --depth 1`), which unblocks the
  `unity-test`/`unity-project` local package reference to the AnkleBreaker plugin.
- Two Unity testbeds: `unity-test/` is the **versioned MCP round-trip testbed**
  (Act 1 starter scene + scripts, Unity 6000.6.7f1); `unity-project/` is now the
  **canonical Act 1 project** (mirror of unity-test minus screenshots). **URP is
  ACTIVE in `unity-project/` since v1.0.8** (`Assets/Settings/UniversalRP-LowQuality.asset`,
  HDR/shadows off, Very Low = level 0, Gamma, 1280x720 windowed) — `unity-test/`
  stays on built-in RP. Scene renderers use URP Lit materials in
  `Assets/Settings/Materials/` (built-in Default-Material renders magenta under URP).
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
- Unity is fully installed **per-user, no admin** (2026-11-30): Unity CLI 1.2.0
  (MSIX, `unity` alias) + Unity Hub 4.0.2 (MSIX) + editor **6000.6.7f1** at
  `C:\Users\jakeg\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe` (install-path
  moved off `C:\Program Files` via `unity install-path --set`). Unity Personal
  license activated (`unity license activate --personal --accept-eula`) under
  the `lum kourlos` account (`unity auth login`). `scripts/install-unity.ps1`
  (admin/winget flow) is now only the fallback path. Keep ~10 GB free for
  editor + future Windows build module (editor alone took ~9 GB).
- Godot 4.3 stable is installed portable at `tools/godot/` (gitignored) and
  `GODOT_PATH` points at `Godot_v4.3-stable_win64_console.exe`. The `godot-test`
  scene runs headless (exit 0) and the Coding-Solo MCP bridge resolves it via
  `GODOT_PATH` (`get_godot_version` → `4.3.stable`).
- Prior file-only wiring pass (2026-12-21, shell down) superseded by v1.0.8 in-editor wiring below.
- StealthSim Test 42 (GC/sub-ms perf probe) is timing-sensitive on shared dual-core boxes: keep the 200-step warmup + `GC.GetAllocatedBytesForCurrentThread` + `TotalMilliseconds` form (thresholds unchanged: <0.10ms/step, <250KB). `GC.GetTotalMemory(false)` deltas flake under background GC — never use them for per-test allocation asserts.
- `Act1_Starter.unity` is **fully wired as of v1.0.8** (checkpoint/safehouse
  triggers, 3 light zones, checkpoint guard, shelter, 2 surface zones +
  `CameraFollow`), done programmatically over the AnkleBreaker bridge per
  `unity-project/SCENE_WIRING.md` (kept as reference). Playmode loop verified via
  MCP teleports: win/interrogation/alarm/capture paths all fire. `SurvivalSystem`
  starts with `hasForgedPapers = true` by design (papers valid → checkpoint
  auto-clears; interrogation needs papers removed).
- Windows player builds: `windows-il2cpp` module installed (VS Build Tools 2022
  C++ toolchain present). Prefer headless builds —
  `Unity.exe -batchmode -quit -executeMethod BuildScript.Build` (see
  `unity-project/Assets/Editor/BuildScript.cs`, or `scripts/build-player.ps1`
  wrapper) — so no editor window pops up.
  First dev build: `builds/WW3_Act1.exe` (gitignored).
- **Hidden editor stalls the playmode loop** (Time.frameCount stays at 1 —
  CameraFollow/AI look frozen while state reads stay healthy). Fix:
  `PlayerSettings.runInBackground` is now ON (v1.2.0) and
  `Application.runInBackground = true` is set at playtime; launch editors with
  `Start-Process ... -WindowStyle Hidden` per user preference.
- MCP automation driver: `scripts/mcp-batch.js` (JSON batch of tool calls, full
  outputs to a temp dir). Write the calls file literally (write tool or
  `printf '%s'`) — plain `printf` strips JSON backslash escapes. New scene code
  written to disk needs `AssetDatabase.ImportAsset`/`Refresh` via the bridge
  before `component_add` sees the type (execute_code compiles against core
  Unity assemblies only — use AppDomain reflection to reach Assembly-CSharp).
- **Fiction pivot (v1.2.0): the game is THE MILLER PROTOCOL**, a hyper-reactive
  zombie survival (Ethan & Logan vs the zombie race; Miller family Kyle/Agathi;
  Underground Police = bribe faction; Resistance = hideout). The Miller
  Protocol = Blue Serum + Z-Core + Black Bag (one per Act 2 route). See
  `docs/GAME_DESIGN.md` v0.2. Old "WW3/North Korea" fiction is superseded.
