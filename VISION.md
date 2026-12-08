# VISION — THE MILLER PROTOCOL (hyper-reactive zombie survival)

**Version:** 1.2.0 (see [VERSION.md](VERSION.md)) — pre-production, Unity-first.

## Ultimate goal
Ship a complete low-spec stealth-survival game about **winning the fight for
civilization** against the hyper-reactive zombie race — not with superpowers,
but with ordinary people who refuse to end. Play as **Ethan** (with **Rogan**
at your back), protect the infected **Miller family** (Kyle, Augusty), and
complete **the Miller Protocol**: the three things — **Blue Serum, Z-Core,
Black Bag** — that can save Kyle and maybe humanity's last chance. Reach the
ending in under 72 in-game hours through stealth, survival management, and
branching choices. Must run at 30fps+ on Intel HD 520 (1280x720, Very Low).

## Core concepts
1. **Stealth over shooting** — vision cones, noise rings, light/shadow exposure;
   the hyper-reactive horde scream-summons the pack when you are seen.
2. **Survival pressure** — hunger, cold, stamina, batteries, medicine, tea.
   Every detour costs; Kyle's infection clock costs more.
3. **Choices with cost** — bribe the Underground Police's remaining posts,
   sneak the wire-cut routes, or trust the Resistance's smugglers. Endings:
   Alone / Together / Taken (roguelite mercy: retry with one extra item).
4. **Mood over polys** — green apocalypse fog, one realtime light, emissive
   zombie eyes and fire glow; horror by atmosphere, not by polygon.

## Why this game exists
It is a family story at the end of the world: a dad struck by a special zombie,
a mom who holds the line, two ordinary "superheroes" (Ethan and Rogan — the
kind any reader's kid could imagine being), and a civilization that still has
underground police, resistance radio, and people who trade last rations for a
favor. The three-part cure is the game's spine: three factions, three routes,
one family.

## Scope boundaries (v1)
Top-down stealth-survival, low-poly 3D URP, 3 acts (Outbreak Night vertical
slice first). No multiplayer, vehicles, guns, open world, HDRP, ray tracing,
full VO (text only). See [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md).

## How we build it
Unity 6 URP on this laptop; Unreal MCPs for research only; Godot 4
Compatibility as fallback testbed. MCP-first: AnkleBreaker bridge drives
scene/script work (hidden editor, headless builds via `BuildScript.cs`),
`scripts/` holds the smoke tooling, `unity-project/` is the canonical game.
See [docs/ENGINE_DECISION.md](docs/ENGINE_DECISION.md),
[docs/MCP_SETUP.md](docs/MCP_SETUP.md), [docs/MCP_TESTS.md](docs/MCP_TESTS.md).
