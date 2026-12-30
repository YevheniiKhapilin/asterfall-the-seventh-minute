# Asterfall playtest progress

## Wayfarer, Wick Mother and Toll Hound

The player’s split coat leaves the legs visible on the road and on walls. A folded wing fan and a lowered rush now have distinct windups. See the [matched silhouettes and performance checks](Docs/Cast.md).

## Meral’s missing weight

The optional north-road scale teaches wall walking, gathering, Singularity and the return to world down. A correct pull opens the gangway and a shared supply locker. The receipt connects to Meral’s missing pier. See [the route and camera evidence](Docs/Gravity.md).

## Safe homes

The Lantern Ash connects the hearth to gathering, camp cooking and the construction guide. A supported ward steers patrols away. Each sheltered bed can advance the shared world to dawn or dusk with everyone’s consent. The fixed-seed control route builds and provisions a cabin from an empty pack, reloads it and walks outside. See [the milestone record](Docs/SafeHomes.md) for what was exercised and the remaining production gates.

## Local survival and movement pass

The trail from the hearth now supports tracking animals to plants, gathering, building a sheltered kitchen and taking meals on the road. The guide suggests a relevant recipe and supports keyboard use. Wardens replay weight puzzles through gravity attacks. New regressions exercise jump buffering, low steps on built stairs, shared harvesting, survival and the cooking loop. See [the verification record](Docs/LivingWorld.md). The duration goal remains 50 hours before the guardian and 20 afterward. The current content does not establish that duration.

## Coats and weapon handling

The first-person gauntlet, gear search, comparisons, armor choices and directional landing rules are playable. The latest full Mac suite passed 288 audit checks, 87 campaign checks and 7 clock checks. Four local processes verified a purchase and relic placement per player before moving apart. See [the fieldbook](Docs/Fieldbook.md) for recipes and [the test log](Docs/checks.txt) for individual checks.

## Brass dial playtest

The [fieldbook](Docs/Fieldbook.md) lists current weapon and relic routes, the vaults and all monster pairings. [Verification](Docs/StormQA.md) covers the latest test scope. Preserve the existing save indices. The first six weapon IDs are unchanged. The updated agreement register tracks remaining production work.

### Earlier notes


The current checkpoint extends the project in place. [Agreements](AGREEMENTS.md) tracks all retained requirements. [QA](Docs/QA.md) gives the reproduction and verification scope. [The build guide](README.md) includes controls and a route to the first home, dungeon and guardian.

| Stage | Status and evidence |
|---|---|
| S0 | Versioned local working tree, baseline, generated content checks and distribution notices. The [first public playtest](https://github.com/YevheniiKhapilin/asterfall-the-seventh-minute/releases/tag/playtest-1) includes all three desktop packages and source. |
| S1 | Quest, save, terrain, dungeon and gravity assemblies. Recovery and migration tests. Further runtime separation pending. |
| S2 | Field sampling, combat powers and four learned techniques work in representative tests. Full body and orientation coverage outstanding. |
| S3 | Tile streaming, editable ground, split-party traversal, tides and a continuous court road. Authored density and Undercity outstanding. |
| S4 | Frozen decision tree, 16 witness accounts, paired routes, all four Harbour tests. Deeper dialogue and daily schedules outstanding. |
| S5 | Food, weather, gardens, weapons and 16 buildable witness cottages with two possible plots each. Full construction tools, skills, settings and controllers outstanding. |
| S6 | Sky vaults and relics, 10,000 logical seeds, 60 creature entries with three visual variants. Physical seed sweep outstanding. |
| S7 | Art, articulated movement and combat motion pass. Repeated district layouts, five additional bosses and dungeon themes outstanding. |
| S8 | Ten short objectives and scripted endings. Host plus three clients on one Mac. Native builds compiled. Mac production launch checked. External platform play, Relay, full pacing and soak outstanding. |

## Current checks

The final Mac regression pass ran twice. Each run passed 125 audit checks, 58 gameplay checks and seven accelerated physics checks. See [recorded results](Docs/checks.txt). The .NET suite passed 3,526 campaign assertions and 10,000 logical dungeon seeds. The Mac graphical run covered 20 views, including [stride](Docs/art/stride.png), [night](Docs/art/night.png), [the sky vault](Docs/art/vault.png) and [recap](Docs/art/tree.png). The short [performance sample](Docs/perf.md) cannot establish a hardware target. A zero value in the allocation column is inconclusive.

The first packages included build paths in debug metadata. The clean packaging procedure stages committed code under a temporary build root and checks the ZIPs again. GitHub hosts the public playtest. Steam release remains pending. The 50 + 20 hour goal has no qualifying playthrough and the current content is much shorter.
