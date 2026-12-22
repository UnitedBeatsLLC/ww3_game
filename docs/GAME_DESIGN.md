# GAME_DESIGN v0.2 — THE MILLER PROTOCOL (hyper-reactive zombie survival)

> v0.2 (2026-12-08) supersedes the v0.1 "Escape from North Korea" concept.
> The genre, systems and acts structure carry over; the fiction is now the
> zombie civilization war. Working title: **THE MILLER PROTOCOL**.

## High concept
The **hyper-reactive zombie outbreak** swept the world in 72 hours — a race of
fast, pack-hunting zombies that scream-summon the horde the moment they sense
you. Civilization fell, but it did not die: the **Resistance** fights on, and the
old world's police survive underground as the **Underground Police**, still
manning checkpoints — still taking bribes. You are **Ethan**, an ordinary man
who refused to end. With your partner **Logan**, you are the superhero an
ordinary person can be.

The infected **Miller family** — dad **Kyle**, mom **Agathi** — fight beside the
Resistance even as the infection runs in their veins. When Kyle is hit by a
**special Alpha zombie**, the doctors give him days. Saving him takes three
things: **the Blue Serum, the Z-Core, and the Black Bag.** This is the Miller
Protocol — and it may be what saves more than one family.

Genre: **top-down stealth-survival (low-poly 3D, URP)**. No run-and-gun. Getting
seen is how the horde learns where you are.

## Pillars
1. **Stealth > shooting** — vision cones, noise rings, light/shadow; zombie
   scream-alerts pull the pack (hyper-reactive convergence).
2. **Survival clock** — hunger, cold, stamina, medicine, hot tea. Every detour
   costs; Kyle's clock is ticking too.
3. **Choices with cost** — bribe the Underground Police with supplies, sneak
   past the horde, or trust the Resistance's route. Each path bleeds something.
4. **Runs on a potato** — 1 realtime light + fog + emissive glow. Mood over
   polys; the fog and glowing eyes carry the horror.

## Cast
- **Ethan** — playable hero. Ex-courier, knows every alley. The ordinary
  superhero: no powers, just nerve.
- **Logan** — Ethan's partner, ex-nurse. Guides via radio in Act 1; second
  playable route-giver in Act 2 (medic kit, crafting).
- **Kyle Miller** — dad, infected by the Alpha's special strike. Degrading but
  lucid; the reason for the Protocol.
- **Agathi Miller** (pronounced *agathee*) — mom, immune-carrier; keeps the family and the Resistance
  lab running. The steel in the story.
- **The Alpha** — the special zombie that hit Kyle. Its Z-Core carries the
  neutralizing antibody the Serum needs.
- **The Underground Police** — old-world precinct gone feral-civil: checkpoints,
  paperwork, and tribute. Corrupt, human, deal-making (the bribe system).
- **The Resistance** — survivors, soldiers, chemists. The hideout is home.

## The Miller Protocol — the three things
1. **The Blue Serum** — the Resistance chemists' antiserum, brewed in the
   underground lab. *(Resistance route — sewers, stealth, trust.)*
2. **The Z-Core** — the pineal gland of the Alpha zombie that infected Kyle;
   the only source of the neutralizing antibody. *(Hunt route — the most
   dangerous stealth loop: stalk the thing that hunts you.)*
3. **The Black Bag** — a pre-outbreak military blood kit that only the
   Underground Police still hoard. *(Bribe route — spend the family's last
   supplies dealing with the people who used to protect you.)*

All three together stabilize Kyle. The player chooses route order in Act 2;
each route is a replayable stealth chapter with its own fail state.

## Acts
- **Act 1 — Outbreak Night (vertical slice, shipped):** Ethan escapes the
  overrun street — 2 hyper-reactive zombie packs + 1 Underground Police
  checkpoint (tribute/papers/bribe) — and reaches the Resistance Hideout.
  Win = knock twice. Lose = scream-alert + the horde takes you.
- **Act 2 — The Miller Protocol:** the three routes (Serum / Z-Core / Black
  Bag), Logan radio support, Kyle's condition as the global clock.
- **Act 3 — The Last Bridge (GDD beats, proposed, no code):** the horde converges on the hideout; get Kyle across the river bridge. Endings: **Alone** / **Together** / **Taken** (see beats below).

## Act 3 — Last Bridge beats (proposed, GDD only)
- Beat 1 — siren: hideout compromised, Logan calls the bridge run; Kyle must move now.
- Beat 2 — bridge run: linear 60x12m span, two zombie packs converging on scream-alerts, one police post demanding final tribute.
- Escort/carry legibility: Together = carry Kyle (slower, louder, cannot crouch-sprint); HUD shows carry state + stamina drain; Alone = run light (fast, quiet).
- Triggers: Alone (reach far side without Kyle, fastest); Together (deliver Kyle across, true ending); Taken (clock expires or capture = mercy retry with +1 item carryover).
- Mercy-retry carryover: each Taken run grants one extra starting item next attempt; no code until Act 2 balance locks.

## Core systems (MVP)
- Player: crouch/sprint/prone, stamina, noise emit, hide in shadow/dumpster/fog.
- Zombie AI: patrol packs, suspicion meter (0-100), investigate → chase →
  search → reset; **scream-alert** pulls nearby packs (hyper-reactive;
  `PatrolMover` 25m summon, ±4.5m flank, 3s cooldown, suspicion floor 60%).
  Whistle lure re-directs them.
- Light model: `exposure = inSpotlight ? 1 : inLampRadius ? 0.5 : inShadow ? 0.05`.
  Detection rate scales with exposure + distance + stance.
- Items: rice, antibiotics, hot tea, batteries, forged papers, wire cutters,
  bottles. (Map to the Protocol in Act 2: Serum/Z-Core/Black Bag become
  mission inventory items.)
- Underground Police posts: papers check (timed dialogue), tribute (2 rice),
  or sneak (wire-cut route). Corruption meter in Act 2 (bribe too much and
  they sell you out).
- Endings: Alone / Together / Taken (Act 3).

## Vertical slice acceptance (Act 1)
- 1 street (~60x20m), night + green fog + glowing eyes, 2 zombie packs +
  1 Underground Police post.
- Win by pure stealth in <5 min, no script errors, 30fps+ on HD 520 Very Low.
- Lose state + retry in <3s. Minimal UI: stamina, survival meters, guard
  suspicion %, item counts, Esc pause.

## Controls
WASD move, Shift sprint, C crouch, Z prone, E interact, Q whistle, F bottle,
T wire cutters, 1/2/3 consumables, R retry, Esc pause. Gamepad optional later.

## Audio (lo-fi, laptop-safe)
- Wind loop + distant screams + footsteps. Zombies hum/growl procedurally.
- Keep .wav 22kHz mono to save RAM.

## What we are NOT building (v1)
Multiplayer, vehicles, guns, open world, HDRP, ray tracing, VO (text only).
