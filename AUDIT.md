# Milestone 0 · prototype audit

Unity 6000.3.31f1, macOS 27.3, Apple M4 with 16 GB shared memory. Rebuilt the original Mac player, then added isolated camera instrumentation to a separate non-development QA build. Three 7-second runs after 1.5 s warmup, 1920 × 1080 Medium, uncapped. The first rendered title frame arrived after approximately 4.00 s. Sampled process RSS peaked at 253 MiB. See [measurements](Docs/baseline.md).

| Site | Mean FPS | 1% low | Frame ms | Synchronous construction ms |
| --- | ---: | ---: | ---: | ---: |
| Islands | 275.86 | 96.19 | 3.63 | 12.04 |
| Saltwind | 272.41 | 102.94 | 3.67 | 20.86 |
| Guardian | 351.69 | 53.60 | 2.84 | 7.62 |

These short samples cover small, disconnected areas. They cannot establish performance on the requested M1 or GTX 1650. The allocation counter reported zero despite visible per-frame LINQ, string and array allocations. Treat it as unavailable on this player.

Rebuilt Mac quest probe passed 12 checks including gravity impact, bridge, guardian, recap, save round trip and an ending. The independent .NET suite passed 3,526 assertions covering all ending IDs. Chronicle regeneration check passed. These checks do not time human gameplay.

| System | Decision | Evidence and risks |
| --- | --- | --- |
| Story and branching | Keep | First-act snapshot is independent of later NPC deaths. Preserve the thresholds and all 16 linked testimonies. |
| Districts and travel | Replace | Scene() destroys the map, teleports the whole party and resets each rune. Corridors constrain every visit. |
| Terrain, resources, building | Replace | Boxes have no mutable density, harvest or structural model. |
| Renderer and animation | Replace materials, refactor rigs | Flat geometry, repeated silhouettes, bright palette and no ink. Runtime joints support motion. |
| Gravity and camera | Refactor | Keep forces and damage. World-space limits in Simulate recall players outside one arena. Camera pitch and scroll cannot offer high exploration views. |
| Survival and items | Extend | Stability and ore alone cannot support a survival loop. No injury, equipment or pack state. |
| Combat | Refactor | Keep distinct enemy counterattacks. All ending missions currently use three identical terminals. |
| Save | Refactor | Atomic replacement exists, but loading ignores backups, Valid permits inconsistent location and act combinations, and player position is lost. |
| Net | Refactor | Keep host authority. Region changes currently relocate everyone. JSON snapshots and client-supplied identity need hardening. No public Relay test. |
| UI and input | Refactor | Keep the choice record. Pointer-based menus, hardcoded bindings and per-frame UI allocations need work. |
| Audio | Extend | Existing wind and synthesized clicks lack distinctive district sound. |
| Distribution | Keep build scripts | Separate test switches from shipped players. Old ZIP files are prototype builds. |
