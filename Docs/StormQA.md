# Brass dial verification

The gameplay checkpoint is fbb3c72. The production compiler excludes test commands. The QA and release builds use the same gameplay code. See [the executable check records](checks.txt), [fieldbook](Fieldbook.md), [plan](EquipmentPlan.md) and [earlier QA categories](QA.md).

## Results

| Run | Result | What it covers |
|---|---|---|
| Mac Unity audit | 288 passed | Save recovery, walls, player physics, threats, weapon contacts, mana, armor, story paths, district checks and storm travel |
| Mac campaign | 87 passed | Progress, route to guardian, recap, housing, resource depletion, crafting, support and refunds |
| Mac clock | 7 passed | 360,000 physics steps at the hearth, equivalent to two simulated hours. The separate 70-hour check advances the clock only. |
| Four local Unity processes | Passed | A host and three clients reported four travellers equipped with silk and a compass, each charged once for crafting, then four separate districts. |
| Standalone campaign rules | 15,170 assertions passed | Includes every one of the 969 three-relic sets in travelling clothes and each of the three coats, attachment limits, armor totals, late join rewards, persistence, decisions and structural validation |
| Seed solvers | 10,000 vault seeds and 10,000 belfry seeds | Reachability and unique solutions in the logical models. The bell generator reached 80 local sites. |
| Unity rendering | Reviewed selected Mac captures at 1280 × 800 | Dial, first-person book and bow, armor, comparison and relic pages. Earlier views cover construction, shelter, cottage and wall landing. The separate [specimen plate](art/specimens.png) renders 60 live rigs. |

## Rendering sample

The two scripted 1920 × 1080 runs used Medium on an Apple M4 with VSync off. The first run averaged 134.16, 158.99 and 111.08 FPS across the islands, quay and guardian. Its 1% lows were 78.50, 52.45 and 51.15 FPS. The [repeat run](perf.md) reached 129.13, 160.39 and 111.40 FPS, with 1% lows of 79.58, 54.56 and 49.71. Both runs were slower than the original baseline. The short camera path leaves frame pacing at the quay and court, long sessions, first-person combat and target hardware outstanding.

## Equipment and landing regressions

| Reproduction | What changed | Verified result |
|---|---|---|
| Save wounded with 42 stability and both recovery delays active, then reload | Save vitals and remaining durations alongside safe ground. Old saves can omit those fields. | 37 health and 42 stability survive a write, read and scene rebuild. Spent mana and broken plates also persist. |
| Change weapons before a spell leaves the page | Check affordability on input and pay at the same contact frame as projectile creation | A cancelled cast costs zero. Two contact callbacks on the same completed spell debit 14 mana once. |
| Drain the last stability with 26 health left | A stability recall was using the full death restore. Carry existing wounds through recall. | The player arrives with 26 health. |
| Land at 38 m/s on a static floor | A reversed contact sign reduced the closing speed to zero. Use velocity projected onto the local floor normal. | A heavy landing costs more than silk, 18 m/s is safe, and the same wall only inflicts landing damage when local gravity turns toward it. |
| Launch a teammate into ground-probe range at speed | The probe extends 12 cm past the capsule. It could drop protection before collision. Wait for low absolute vertical speed. | Two probes failed before the change. The full controller now preserves health and plates, then releases protection at rest. |
| Hold the bow in first person | Move the nock above the glove and tie the string to the attack clock | All three bows draw, release and reload in simulation. The [Juniper capture](art/archer.png) shows hand clearance at rest. |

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

**UNTESTED** Full 50-hour first act and 20-hour second act, manual difficulty for every build, every moving camera angle, every animated weapon and resolution, keyboard search across input layouts, new item effects during a multi-device session, internet Relay, native Windows and Linux execution, store certification and notarization. Current playable content is shorter than the duration target.

## Repeat locally

Build with `Tools/build.sh QA`. Run `python3 Tools/playtest.py` and `python3 Tools/crewtest.py`. Run `dotnet run --project Tools/Check.csproj` and `python3 Tools/fieldbook.py --check`. The QA player accepts `-aster-probe` to capture scripted views and uses a disposable campaign. Developer test modes are omitted from distribution builds.
