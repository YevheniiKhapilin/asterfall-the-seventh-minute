# Release plan

Preserve the falling city, first-act snapshot and player freedom. The highest priorities are original inked gothic 3D art and a continuous archipelago with multiple approaches to every district. Retain all gates below until verified. A partial build is a playtest.

| Phase | Delivery and verification |
| --- | --- |
| 0 | Build the original game. Time three scenes, audit faults and repeat the campaign and runtime checks. |
| 1 | Review sources, author identity and complete Git history. Publish only scanned files. Reserve art and story, MIT for original code. Use GitHub Releases for binaries. |
| 2 | Benchmark an original URP ink scene with a player, enemy, landmark, vegetation and HUD. Test camera zoom and occlusion. Compare FPS to baseline. |
| 3 | Replace gates with streaming terrain, a seeded wilderness and authored islands. Verify multiple paths, sea and gravity travel, editable voxel deltas, Jobs, Burst, LODs, recall and map. |
| 4 | Verify a one-hour gather, survival, cook, build, plant, fish, shelter and death loop. Test construction, structural support, pack retrieval and save migration. |
| 5 | Playtest twelve enemies, gear weight, five damage types, six weapons, skills and durability. |
| 6 | Test Saltwind Quay and Second Harbour first. Verify all Meral outcomes change the route to Ada and that either or both can die. |
| 7 | Prove sixteen unique landmarks, hazards, objectives, resources and rewards. Test schedules, dialogue and consequences. |
| 8 | Play the guardian, five returns, ten different playable finales and continued exploration. Preserve the recap across revisits. |
| 9 | Exercise four-player LAN and linked Relay with late joins, disconnections, simultaneous edits and story transitions. |
| 10 | Verify tutorial, ink journal UI, localization, accessibility, remappable inputs, gamepad, original music and spatial sound. Measure 1080p and 1440p budgets, allocations, edit latency and two-hour soak. |
| 11 | Test clean clone, platform builds, redistribution and signed-out public access. Publish only validated builds with explicit test status. |

The full implementation target is recorded in [the specification](Docs/REQUIREMENTS.md). Main story target is 8–15 hours, optional play 20+ hours. Do not mark pacing complete without playthroughs.

## Scale sequence following the master brief

The earlier phase numbers above document the original roadmap. Use S0–S8 for this implementation pass. Prior release requirements still apply.

| Stage | Treatment | Primary risk and evidence required |
| --- | --- | --- |
| S0 | Keep history, QA and generated story | Compare against BASELINE.md. Gate public access on account and safety checks. |
| S1 | Refactor campaign and persistence into assemblies | Preserve serialized field names, character identity and 3,526 checks. |
| S2 | Extend gravity sampling across physics actors | Test six axes, priorities, blends and zero gravity. |
| S3 | Extend Surface, refactor Land, Motion and Coop | Verify tile boundaries, edits, backup migration, reconnection and split parties. Target 6 km square with sky and Undercity. |
| S4 | Keep the story and extend physical consequences | Prove multiple approaches to Ada, all four Meral histories, both deaths and stable recap. |
| S5 | Extend survival, inventory, crafting, building and interface | Verify a full survival loop, structural failure, remapping, settings and controller. |
| S6 | Refactor encounters and add deterministic dungeon graphs | Prove one playable example, checkpoints and 10,000 solved seeds. |
| S7 | Extend all districts | Require 16 hunts, 5 great bosses, 6 dungeon themes, optional secrets, linked changes and distinct resources. |
| S8 | Refactor finales, extend online play and validate release | Ten playable objectives, Relay, native builds, target hardware, two-hour soak, full pacing and public archive review. |
