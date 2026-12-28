# Brass dial verification

The gameplay checkpoint is 7109b63. A later test-only change gives co-op peers time to observe the same party before closing. The production compiler excludes that block. See [the executable check records](checks.txt), [fieldbook](Fieldbook.md), [plan](EquipmentPlan.md) and [earlier QA categories](QA.md).

## Results

| Run | Result | What it covers |
|---|---|---|
| Mac Unity audit | 235 passed | Save recovery, walls, player physics, threats, weapon contacts, mana, armor, story paths, district checks and storm travel |
| Mac campaign | 87 passed | Progress, route to guardian, recap, housing, resource depletion, crafting, support and refunds |
| Mac clock | 7 passed | 360,000 physics steps at the hearth, equivalent to two simulated hours. The separate 70-hour check advances the clock only. |
| Four local Unity processes | Passed | A host and three clients reported the same four participants across four districts. |
| Standalone campaign rules | 7,413 assertions passed | Includes every one of the 969 three-relic sets, attachment limits, armor totals, late join rewards, persistence, decisions and structural validation |
| Seed solvers | 10,000 vault seeds and 10,000 belfry seeds | Reachability and unique solutions in the logical models. The bell generator reached 80 local sites. |
| Unity rendering | Reviewed selected Mac captures at 1280 × 800 | HUD, weapon and relic pages, construction guide, shelter, cottage and wall landing. The separate [specimen plate](art/specimens.png) renders 60 live rigs. |

## Reproductions

| Symptom | Cause and correction | Regression evidence |
|---|---|---|
| Looking along the local up axis prevented rotation | The facing vector was zero. Derive a tangent from the body basis. | Capsule rotation check |
| Orbit moved debris out of the wall plane | The orbit used global north and east. Rotate the circle into the current gravity frame. | Local tangent test |
| Drifting in still air slowed without input | The walking brake also ran at zero acceleration. Coast while unsteered. | Nine metres per second retained |
| Field acceleration depended on camera tilt | The motor reapplied gravity along a visual axis. Integrate the sampled acceleration directly. | Lateral acceleration during a rotation |
| Deep water stopped lifting swimmers | A depth cutoff disabled buoyancy. Use continuous immersion with drag. | Deep descent receives upward acceleration |
| Bell planes coincided | Partial-class static initialization read zero vectors. Resolve the axes when constructing the site. | Three physical landings, false start, release and single chest payout |
| Third-person view crossed and faded walls | The old camera filtered to floors and terrain. Sweep from the capsule and shoulder against solid geometry, including the near-plane corners. | All ten new checks failed before the change and passed after it |
| Arrows in a volley disappeared | Sibling projectiles were colliding at launch. Ignore collisions with the shooter, allies and sibling shots. | Three-shot fan makes physical contact. A thin wall still stops an arrow. |
| A monster variation fired a friendly projectile | Its appearance code was copied into the player projectile tag. Enemy launches now omit the appearance tag. | Second morph fires hostile shots |
| A joist collapsed despite support at the opposite end | The load solver only tested one direction. Check both ends of a horizontal span. | Alternate support restores a valid saved graph |
| Host reported one player at the final probe | Fixed sleeps let clients close before the host sampled them. Wait for group membership and separate areas before recording results. | All four processes record four roles and four areas |

A blocked wall in the first house trial came from choosing a plot with an obstruction above a clear foundation. The trial now checks clearance for the entire house. Placement still refuses obstructed walls.

## Boundaries

The 16 sky vaults share a seven-room graph family. The probe samples all 112 floors and exercises the gates, dial inputs, warden death and rewards. It positions the player at the interactions and applies test damage to the warden. It does not walk or win every route. The belfries provide 16 smaller side puzzles. Sixty combat pairings come from ten families and six castes. The geometry check compares mesh vertex counts and child transforms without colors. It is not a judgment of visual variety.

**UNTESTED** Full 50-hour first act and 20-hour second act, manual difficulty for every build, every moving camera angle, new item effects during a multi-device session, internet Relay, native Windows and Linux execution, store certification and notarization. Current playable content is shorter than the duration target.

## Repeat locally

Build with `Tools/build.sh QA`. Run `python3 Tools/playtest.py` and `python3 Tools/crewtest.py`. Run `dotnet run --project Tools/Check.csproj` and `python3 Tools/fieldbook.py --check`. The QA player accepts `-aster-probe` to capture scripted views and uses a disposable campaign. Developer test modes are omitted from distribution builds.
