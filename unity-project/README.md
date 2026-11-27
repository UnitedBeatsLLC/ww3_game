# unity-project — canonical Act 1 Unity project

This is the canonical Unity project for **WW3: Escape from North Korea** (Act 1:
Blackout Chongjin vertical slice). It is scaffolded from the verified
`unity-test/` testbed and contains the full Act 1 starter scene + gameplay
scripts, so it opens and runs without further setup.

## What's here

- `Assets/Act1/` — Act 1 gameplay scripts (survival, patrol AI, checkpoints,
  searchlights, procedural audio, surfaces, shelters, safehouse).
- `Assets/Act1_Starter.unity` — Act 1 starter scene (night alley, guards,
  searchlight, shelter, safehouse).
- `Packages/manifest.json` — Unity 6 module set + the AnkleBreaker MCP bridge
  (local package reference to `../../mcp-servers/unity/AnkleBreaker.unity-mcp-plugin`).
- `ProjectSettings/` — Unity 6.0 project settings (built-in render pipeline,
  Very Low quality emphasis).

## Open it

1. Install Unity Hub, then **Unity 6000.6.7f1** (the exact editor this project
   was authored in — see `ProjectSettings/ProjectVersion.txt`). The
   `Unity.Unity.6000` winget package installs 6000.6.11f1, which can safely
   upgrade this project on open.
2. In Unity Hub → **Add project from disk** → select this `unity-project/` folder.
3. On first open Unity resolves the local MCP package from
   `mcp-servers/unity/AnkleBreaker.unity-mcp-plugin` — keep submodules initialized
   (`git submodule update --init --recursive`).
4. Open `Assets/Act1_Starter.unity` and press Play.

## Render pipeline

The starter scene ships on the **built-in render pipeline** (zero shader/package
risk, runs on Intel HD 520). The production target is **URP + Very Low**; see
[URP_SETUP.md](URP_SETUP.md) for the exact activation steps. The Act 1 scripts
use IMGUI/Gizmos and are render-pipeline agnostic, so switching pipelines is a
pure project-setting change.

## Do not commit

`Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `Build/` and `Builds/`
are gitignored. Commit only `Assets/`, `Packages/`, `ProjectSettings/`, and docs.
