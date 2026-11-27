# URP Setup — unity-project

The canonical project ships on the **built-in render pipeline** so it opens with
zero package-resolution risk. Switching to **URP (Very Low)** is a project-setting
change and does not require touching the Act 1 gameplay scripts.

## Prereqs

- `unity-project/` opened once in Unity 6000.6.x (so the Package Manager cache
  is warm and the local AnkleBreaker MCP package resolved).
- Submodules initialized: `git submodule update --init --recursive`

## Step 1 — Add the URP package

Unity 6.6 (6000.6) ships **com.unity.render-pipelines.universal**. Add it via
the Package Manager:

1. **Window → Package Manager**.
2. `+` → **Add package by name**.
3. Name: `com.unity.render-pipelines.universal`
   (leave version on the editor-verified default, or enter the version shown in
   the "Verified" column — 17.x for Unity 6.6).

Equivalent via the AnkleBreaker MCP bridge (when the editor is running):

```text
package_add { "name": "com.unity.render-pipelines.universal" }
```

## Step 2 — Create the URP asset

1. **Assets → Create → Rendering → URP Asset (with Universal Renderer)**.
   This creates `UniversalRenderPipelineAsset_Renderer` + `UniversalRenderPipelineAsset`.
2. Rename it `Assets/Settings/UniversalRP-LowQuality.asset` (create the
   `Assets/Settings/` folder first).

## Step 3 — Assign the pipeline

1. **Edit → Project Settings → Graphics**.
2. Set **Scriptable Render Pipeline Settings** to the URP asset you created.
3. **Edit → Project Settings → Quality**.
4. For **each** quality level, set **Render Pipeline** to the same URP asset.
5. Delete or disable the **Ultra / High / Medium** quality rows; keep only
   **Low / Very Low** enabled to match the target (Intel HD 520, 1280x720).

## Step 4 — Lock Very Low preset

1. In the Quality settings, select **Very Low**.
2. Confirm: Shadows = disabled (or Hard Shadows Only), Anti Aliasing = None,
   Texture Quality = Eighth Res (or Quarter), VSync = Don't Sync.
3. In **Edit → Project Settings → Player**, set:
   - Color Space: **Gamma** (simpler on integrated GPUs; switch to Linear only
     if visual banding is unacceptable and perf allows).
   - `Default Screen Width/Height`: 1280 x 720.
   - Fullscreen Mode: Windowed.

## Verification

- Play `Act1_Starter.unity`: the IMGUI HUD (FPS / stamina / suspicion) must show
  **30fps+** at 1280x720 Very Low on Intel HD 520.
- `[LOW-SPEC MODE]` badge should trigger automatically under 28fps and recover
  above 32fps (see `SurvivalSystem.cs` dynamic quality adaptation).

## Rollback

If URP resolution or shader compile stalls on a dual-core laptop, revert by
clearing **Graphics → Scriptable Render Pipeline Settings** back to None and
removing the URP package — the Act 1 scene runs unchanged on built-in RP.
