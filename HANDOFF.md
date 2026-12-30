# Asterfall — The Seventh Minute

The public [playtest-1 release](https://github.com/YevheniiKhapilin/asterfall-the-seventh-minute/releases/tag/playtest-1) points to a7654f3. The distribution contains the original code license, art and story reservations, and dependency notices. Keep future releases on separate tags.

## The travelling cast

The camera and ferry checkpoint is `f4697ee`. The [character study](Docs/Cast.md) records the first three original bodies, the Mac measurements and the diagnostic commands. Keep the Wayfarer under the player’s visual transform. Use the existing gameplay hits, cast prices and movement. Keep the two special creature rigs limited to ordinary Wick Mothers and Toll Hounds, leaving the wardens on their existing encounter rigs.

The next visual review should check the longest weapons at full extension, small silhouette readability, boot and paw contact on slopes and the position of the ferry prompt over the chest. Follow with Meral, Sena and Cor, then the wickhare and heron. Keep the captured comparison frames separate from the QA scratch directory.

## Gravity and camera on the north road

The parent checkpoint is `47a73ea`. See [Meral’s missing weight](Docs/Gravity.md) for the controls, save states, reproduction commands and captures. The active branch is `playtest/warden-tolls`. Use matching builds for the new bearing and velocity fields. Use `Tools/build.sh LocalMac` for the local non-QA player and keep `Builds/macOS` and the public tag untouched. Run a single editor import or build at a time. Preserve the QA save isolation in `Game.Save` and the frozen input in `Tools/Migration`.

Harvest contact timing follows the character work. Keep the existing yields and reach. Capture a target key and actor sequence on acceptance, revalidate that same target on the authored contact tick, consume the pending event once, and grant supplies only on the final host-confirmed blow. Cover interruption, tile recreation, guest replication, contested final blows and the normal save path. Do not mix it into the camera checkpoint.

## Living world, safe homes and rest

Continue from the local tip of `playtest/warden-tolls`. See [the play route, findings and commands](Docs/SafeHomes.md) and [the agreement register](AGREEMENTS.md). The original toll work and the changes present at the start of this pass are included. Keep `HomeCheck.cs.meta` at GUID `172755c463eb486d98268282de59cb1c`. Keep the Mac Unity editor at 6000.3.31f1 and run one import or build at a time. Use disposable probe worlds for testing. Run `Tools/playtest.py` from the repo so the Mac QA player can find the frozen v3 fixture under `Tools/Migration`.

Use identical builds on every peer. `Sync.full` distinguishes campaign snapshots from motion updates. Retain the host-side ward and vote checks, the explicit ordinary flag on natural spawns, and the per-character food and inventory rules. Old v3 campaigns load forward. Avoid opening a ward or bed world with an older binary.

## Local development on playtest/warden-tolls

Continue from the local branch tip. The weight-driven warden encounter is preserved at `8b30561`. The first integrated wildlife, food and movement checkpoint is `072ee19`. Later changes refine stairs, camera, shelter and cooking. See [the local verification notes](Docs/LivingWorld.md) for reproduction steps and limitations. The public tag and distribution remain unchanged.

Use the same build for every party member. The world still uses v3 saves, but the live snapshot now carries wildlife, combat, home site and survival values. Keep the existing source keys, the first eight recipe indices and the lower four discovery bits stable. Wildlife uses a separate transient dictionary. Never add decorative animals to enemy or reward lists. Keep actual save slots out of the test harness.

## Armor and first-person playtest

The host validates coat purchases. Keep the serialized coat indices stable, including zero for travelling clothes. Aiming, contact and payment use the same attack clock. The three bowstrings and two camera views share its timing. Check [the equipment plan](Docs/EquipmentPlan.md) and [recent regressions](Docs/StormQA.md) before changing fall protection or alert timing. Full armor sets, durability, human balance tests and the longer campaign remain in the register.

## Brass dial playtest

The [fieldbook](Docs/Fieldbook.md) lists current weapon and relic routes, the vaults and all monster pairings. [Verification](Docs/StormQA.md) covers the latest test scope. Preserve the existing save indices. The first six weapon IDs are unchanged. The updated agreement register tracks remaining production work.

### Earlier notes


The capital bought daylight with prisoners' time. A seven-minute stay of execution became seven centuries of falling. Meral hears a bell. Under the islands, her daughter Ada has just struck it.

Continue the existing Unity 6000.3.31f1 project. Read [Agreements](AGREEMENTS.md), [Progress](PROGRESS.md), [QA](Docs/QA.md) and [Story](Story.md) first. Preserve existing save fields, chapter and weapon indexes, the frozen first-act recap, separate campaign characters and unilateral party choices.

- Travel is continuous. H is the sole voluntary teleport. Walk up the southern road to the guardian and the western switchbacks to sky vaults. Any four anchors per act qualify. No witness is required for completion.
- Archives teach four directional techniques. The field guide covers 60 family and attack pairings. District hunts and dungeon wardens are optional. The returned capital has five states and ten short challenges in Finale.cs.
- Housing costs three then six timber. The host checks plot, progress and occupancy. Existing saves default to no house. Dead residents stay dead. Home movement changes between indoor and outdoor positions on the schedule. It does not pathfind.
- Read Tools/chronicle.py and regenerate Chronicle.json and Story.md together. Run the three Python data checks, .NET campaign and vault tests, then Tools/build.sh QA and python3 Tools/playtest.py. The release executables exclude QA commands.
- Important open work includes collision and movement playtests with real players, a full four-person campaign on separate devices, distinctive district stories and geography, deeply varied dungeons and bosses, expanded survival and the 50 + 20 hour pacing goal. Preserve all remaining register items.
- MIT applies to original code. Art, story and other original creative work are reserved. Keep external licenses. Publication requires account access and review of the exact source history and binaries.
