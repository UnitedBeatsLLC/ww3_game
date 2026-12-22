# Scene Wiring — Act1_Starter.unity completion

> **✅ COMPLETED 2026-12-03 (v1.0.8)** — everything below was wired via the
> AnkleBreaker MCP bridge and verified by property readback + playmode tests
> (win / interrogation+alarm / capture paths all confirmed). Also added
> `CameraFollow` on Main Camera and URP materials. Kept for reference.
>
> (Prior file-only hand-wiring pass of 2026-12-21 superseded by the verified
> in-editor wiring above.)

`unity-project/Assets/Act1_Starter.unity` is **wired COMPLETE (v1.0.8)**: Player
(`PlayerMove` + `SurvivalSystem`) + 2 patrol guards + checkpoint guard (`PatrolMover`),
`CheckpointTrigger` + `SafehouseTrigger`, 3x `LightExposureZone` (Curfew Searchlight
+ 2 lamps), `ShelterZone` (burn barrel), 2x `SurfaceZone` (glass/grate),
`CameraFollow`, Player tag. Verified by MCP property readback + playmode
(win / interrogation+alarm / capture). Sections below are the exact deterministic
record, kept for reference. Checkpoint/safehouse names below predate the Miller
Protocol pivot; canonical fiction is Underground Police Post 4 / Resistance
Hideout per `docs/GAME_DESIGN.md` v0.2.

## Script GUIDs (from `Assets/Act1/*.cs.meta`)

| Script | GUID |
|---|---|
| `CheckpointTrigger` | `5b7d903f8e6c429bbd1e2f4a9821d3ef` |
| `SafehouseTrigger` | `5c91e2b47f6341dca0e8b15d2a94f387` |
| `LightExposureZone` | `9a7b6c5d4e3f2a1b0c9d8e7f6a5b4c3d` |
| `ShelterZone` | `8e5f39d2c14041b6bf88d7211e29f044` |
| `SurfaceZone` | `6f849a21b3d54029b9e14a78c130d7b2` |
| `PatrolMover` | `998f4153664e92d4399c126b93bdf2d6` |
| `SurvivalSystem` | `8e5f7a2b3c4d5e6f1a2b3c4d5e6f7a8b` |
| `PlayerMove` | `921358509022f9e40a9bc7c3425f484c` |

## 1. Attach `CheckpointTrigger` to the existing `Checkpoint` object

The scene already has a `Checkpoint` GameObject (box at `(18, 2, 0)`, scale
`(4, 4, 0.5)`). Add a `CheckpointTrigger` component and set:

- `checkpointName` = `Chongjin Sector 4 Gate`
- `requiresPass` = true, `canBribe` = true, `bribeRiceCost` = 2
- `interactionDistance` = 3.5, `interrogationGracePeriod` = 3.0
- `checkpointGuard` = a new `PatrolMover` guard placed at the gate (see §4)

## 2. Attach `SafehouseTrigger` to the existing `Safehouse` object

The scene already has a `Safehouse` GameObject (box at `(25, 1.5, 0)`). Add a
`SafehouseTrigger` component and set:

- `safehouseName` = `Chongjin Safehouse`
- `triggerRadius` = 3.0

## 3. Add `LightExposureZone` instances

Create new empty GameObjects with a `LightExposureZone` component each. The
component exposes `zoneName`, `radius`, `exposureLevel`, `isSweepingSpotlight`,
`sweepRangeX`, `sweepSpeed`, and fog settings.

- **Curfew Searchlight** — `isSweepingSpotlight` = true, `zoneName` = `Curfew
  Searchlight`, `radius` = 6, `baseRadius` = 6, `exposureLevel` = 0.75,
  `sweepRangeX` = 8, `sweepSpeed` = 1.2, `baseSweepSpeed` = 1.2,
  `shadowCullingDistance` = 22. Place at `(0, 8, 0)`.
- **Streetlamp A** — `zoneName` = `Alley Streetlamp A`, `radius` = 5,
  `exposureLevel` = 0.5, `isSweepingSpotlight` = false. Place at `(-8, 3, -2)`.
- **Streetlamp B** — same, place at `(8, 3, 2)`.

## 4. Add a checkpoint guard (`PatrolMover`)

The design calls for **2 patrols + 1 checkpoint guard**. Add a third GameObject
(`Checkpoint Guard`) with a `PatrolMover` component:

- `pointA` = `(18, 1, -3)`, `pointB` = `(18, 1, 3)`, `speed` = 2.5
- `viewDistance`/`baseViewDistance` = 12, `viewAngle` = 70
- Assign it as `CheckpointTrigger.checkpointGuard`.

## 5. Add `ShelterZone` instances

Create empty GameObjects with a `ShelterZone` component:

- **Alley Burn Barrel** — `zoneName` = `Alley Burn Barrel`, `radius` = 3.5,
  `warmingRate` = 8, `providesConcealment` = true. Place at `(-12, 1, 4)`.

## 6. Add `SurfaceZone` instances

Create empty GameObjects with a `SurfaceZone` component:

- **Broken Glass Debris** — `zoneName` = `Shattered Glass`, `surfaceType` =
  `GlassDebris`, `zoneCenter` = `(-4, 0, 2)`, `zoneSize` = `(4, 1, 4)`.
- **Metal Catwalk Grate** — `zoneName` = `Metal Grate`, `surfaceType` =
  `MetalGrate`, `zoneCenter` = `(4, 0, -2)`, `zoneSize` = `(4, 1, 4)`.

## Verification after wiring

1. Play `Act1_Starter.unity`.
2. Walk into the searchlight beam → `Light:` HUD % rises; guards' suspicion
   accelerates under glare.
3. Walk into the burn-barrel shelter → `Area: SHELTERED` and cold drains.
4. Approach the checkpoint → interrogation prompt + `[E]`/`[B]` options appear.
5. Reach the safehouse → victory overlay fires.
6. Walk over glass → footstep crunch + guard investigation.

If any system is still missing, `SurvivalSystem`/`PatrolMover` degrade gracefully
(no crash) — the HUD simply won't show that system's effect.

## Scope notes (file-verified 2026-12-21)
- Canonical wiring lives in `unity-project/Assets/Act1_Starter.unity` only.
  `unity-test/Assets/Act1_Starter.unity` stays starter-only as the MCP
  round-trip testbed; do not mirror SS1-6 there unless the testbed needs it.
- `TitleScreen.cs` is already Miller Protocol fiction in both projects
  (`THE MILLER PROTOCOL`, Ethan / Resistance Hideout, guid
  `a1b2c3d4e5f60718293a4b5c6d7e8f90`); no fiction rework remains.
