# Living world, safe homes and rest

Local milestone on `playtest/warden-tolls`, starting from `60a5acb`. The public playtest remains at `a7654f3`. Use a matching executable on all peers. The original interface fonts, armory, chapter indices, story, wardens and single voluntary hearth recall remain in place.

## Try it

Follow the north road between the banner tower and the seven lights of the Lantern Ash. Read the sign with **E** to open the tide cake recipe. Revisit the note in the field journal. The chart labels the hearth. Look for red caps on high ground near wickhares, blue bulbs where herons feed, windfall for fruit and timber, and pines for extra wood.

[Lantern Ash](art/lantern-ash.png) · [Construction guide](art/bed-guide.png) · [Dawn or dusk](art/rest.png)

Bring 28 timber, one fruit, one cap and one bulb. Open **N** in clear country. Place a foundation, three walls and a doorway. Aim at a wall for the gable. Aim at the deck for the bed, turn it against a solid wall with **Q**, then place a ward. Walk up the timber sill. Face outside from the entrance and use **B → Camp** to light a fire. Stay under the gable within six metres of the fire to wrap a pair of meals. Eat one and refill water under cover.

Stand beside the quilt and press **E**. **1** selects the next dawn, **2** the next dusk. Click the same choices with the mouse. **Esc** cancels. In a shared game each living traveller stands by a different bed. The host commits once after everyone agrees. Wake at the same spot. Carry the second meal into the wilderness. For more detail see the [fieldbook](Fieldbook.md).

## Contracts

- [Habitats](../Assets/Resources/Habitats.json) keys profiles by stable ID. A local census runs roughly every 0.8 seconds and movement at 10 Hz. The limit is 16 friendly animals, up to four local wickhares and two herons. Saltwind's night patrol is limited to two, with 45 seconds between births and 300 seconds of recovery after a kill. The host alone creates actors, applies damage and pays rewards.
- An ordinary birth requires at least 25 m from every player, a conservative rear-facing view test, local camera rejection, dry Landscape geometry, clearance, surface alignment and compatible gravity. Friendly positions are tested at the final foot contact and body height. Blocked district slots retry until placed or unloaded. Scripted actors, hunts, guardians, wardens and their telegraphs retain separate rules. A crew looking in opposite directions may suppress new births.
- A ward costs six timber and requires a plinth. The radius is a closed 15 m sphere centred at the foundation origin. Spawn clearance extends to 16 m and steering starts at 16.7 m. Three great circles show the placement extent. The 30 m spacing and 12-ward cap include switched-off wards. Exactly 30 m is legal. The first stored placement reserves the space in an overlapping save. There is no upkeep.
- The owner alone can disable, enable or dismantle a ward, even indirectly through structural collapse. Camp indexing follows world identity, build revision and piece count independently of rendering. A supported active ward deters ordinary unengaged enemies. It offers no damage immunity and cannot break pursuit. Hostiles, enemy shots and active combat near a proposed ward block activation. Arena, district and encounter exclusions remain in effect.
- A bed costs four timber. Sleep requires a supported deck, three walls, a clear doorway and a supported gable. Physical checks sample the floor and roof relative to local gravity. Current modular rooms are upright. Release wall gravity before entering. Beds leave positions, gravity, character ownership and respawn rules intact.
- A day lasts 1,200 seconds. Dawn and dusk occur at 1,104 and 504 seconds in the cycle. Boundaries are strictly in the future. Sleeping costs a quarter of base hunger and thirst, including meal and relic discounts. Both meters must remain at least 10. Normal walking still consumes a full food meter in about 35 minutes. Cooking consumes supplies immediately. Gardens become eligible by absolute time and never harvest themselves.
- The host binds a vote to the actor, bed slot, build revision, epoch and absolute destination. Checks include living peers, distinct beds, threats within 22 m, recent damage, combat, charges, tolls, pulses, court events and shelter. Joins, disconnects, a changed build, leaving the bed, crossing the boundary or cancelling invalidate the attempt. Vote state is transient. Network input expiry uses monotonic unscaled time and retains viewing direction.
- The clock remains double precision during play. Weather and tide sample the new time, cooldowns and meters consume elapsed time, and ecology gets at most 120 reduced-frequency samples per sleep. No combat replay, input replay or automatic rewards. Sleeping does not simulate every intermediate wildlife movement. The campaign stores harvest IDs, garden timers and the hunting recovery deadline. Individual animals and patrol paths remain transient.
- Save version remains 3. New fields contain the structure owner, disabled flag and next hunter deadline. A frozen [v3 fixture](../Tools/Migration/60a5acb.json) was generated from the campaign types at `60a5acb` with synthetic characters. Compatibility is forward from older saves. Keep backups before using older binaries. `Sync.full` explicitly distinguishes campaign transfers from pose-only packets so a default deserialized campaign cannot erase a guest's construction revision.

## Reproduce locally

Run from the repository root on the Mac. Use a single editor process. The QA suites use disposable worlds and a GUID directory under the temporary cache. The test checks slot and backup file metadata and the crew preference before and after the home suite. Run the new fixture in the repository layout under `Builds/QA`.

```sh
Tools/build.sh QA
python3 Tools/playtest.py
python3 Tools/crewtest.py
python3 Tools/restcrew.py
python3 Tools/framecheck.py
.local/dotnet/dotnet run --project Tools/Check.csproj
python3 Tools/typecheck.py
for tool in chronicle ruins bestiary fieldbook; do python3 "Tools/$tool.py" --check; done
```

For the focused suite, run `Builds/QA/Asterfall.app/Contents/MacOS/Asterfall -aster-probe -batchmode -nographics -home-test -logFile "$PWD/Logs/home.log"`. Require 180 passes and `HOME CHECK COMPLETE`. Use `-ward-test` for the separate 180,000-step occupied-house simulation. `-home-art` requires a graphics window. Tests and commands are compiled only in QA or the editor.

## Verification notes

- The continuous route on seed 71407 starts empty. It uses movement orders, PhysX, normal interaction, guide and construction handlers. Eight harvests yielded the supplies. The player walked 158.5 m over 2,864 fixed steps, built the cabin, packed two cakes, ate one, confirmed dusk, reloaded and walked back outside with one cake. No character repositioning or inventory grants were used on this route. Other tests use controlled fixtures. The route is automated and runs much faster than a human session.
- The route initially caught on the raised deck. A ground doorway now provides a sloping collision surface under its timber treads. A separate rendered test exposed a steep bed edge hiding floor contact. A sole ray now checks the floor below a steep first hit. A two-process failure exposed a guest submitting construction revision zero after a pose update. The snapshot flag and guest regression cover that case.
- Seeds 71407 and 93167 each ran in both peer orders. Each order accepted 439 and 406 of 800 attempts respectively. All 1,690 accepted positions passed the geometry checks. A second test inspected 170 live friendly and 30 live hostile placements across the four runs with separated travellers, including opposing view and tool directions. Both peer orders produced the same positions and no invalid placements. Each run allowed 36 friendly placements inside the test ward. The visibility evidence is geometric. No human audit of visible pop-in was performed. Ten suspension and landing cycles checked returning to surface normals.
- Radius, elevation, spacing, cap, unsupported and overlapping wards, disabled reservation, actor-specific preview, keeper toggle, guest cascade denial, threats, intruder retreat, active combat and scripted exemptions passed. Three occupied day/night cycles ran at 50 Hz with no hostile entry or combat ticks. The closest ordinary actor reached 16.60 m.
- The sleep checks cover a frozen v3 load, ten sleep/save/load rounds, character meters, a disconnected character's provisions, duplicate orders, projected shortages, roof and wall damage, gravity mismatch, a pulse, guardian exclusion, a nearby foe, the 1,199.99 to 1,200.01 wrap, and elapsed tide, weather, daylight and garden timing. Simulated parties exercise leaving bed, interrupted votes, stale consent, changed roster, conflicting times and lost support.

- A restored hit timestamp can precede application startup. The old positive timestamp guard let a recently hurt character vote immediately. The suite reproduces startup at one second with one and three seconds of protection remaining. Rest and consent use the same remaining delay as armor. A solar jump leaves fresh network input intact. At 230 ms the host drops movement and retains view and aim.
- The frozen save from `60a5acb` now continues through gathering, construction, rejecting an injured sleeper, consenting, sleeping and reloading. Each successful vote on the disposable path writes once through the normal snapshot and commit functions. Rejection and stale replay write nothing. The first backup matches the frozen input byte for byte. The check compares player identities, supplies, campaign progress and structural support. Campaign slot and backup metadata and the crew preference were unchanged.
- Near the outcrop the third-person model used to obscure the doorway. The rig hides below 2.08 m of forward camera depth and returns above 2.28 m. The windowed test checks both approach directions at 2.18 m using the minimum supported zoom and an upward pitch.

## Checkpoint on the Mac

The QA player passed 660 headless checks across eight suites (293 audit, 87 campaign, 26 toll, 33 wildlife, 180 home, 7 ward, 27 movement and 7 clock). The .NET runner passed 15,239 assertions and checked 10,000 seeds each for belfries and dungeons. The four generators and typography validator passed. Four simultaneous local processes exercised equipment, meals and district separation. Fresh two-, three- and four-process groups saw readiness and cancellation, retained the construction revision and reached dusk exactly once despite duplicate requests. Disconnections, roster changes and bed destruction during a vote used controlled host fixtures.

The [profile](home-perf.md) is a short scripted fly-through on this Mac. The frame measurements include the simulation and rendering. They do not measure worst-case CPU load in a densely built settlement.

At 1280×800 and 1920×1080, the 30, 60 and 120 frame caps all produced 11.268 m travel, 2.409 m jump height and a settled speed of zero. Six home captures passed dimension and camera checks at each of those sizes and at 1280×720, 2560×1440, 3840×2160 and 2560×1080 via `Tools.framecheck.capture(w,h,"home-art")`. Inspected the doorway pair and rest at 1280×800 and construction at 1280×720. The sample averaged 115.11, 153.67 and 102.85 FPS across islands, quay and guardian, below the historical baseline. The instrument reported zero main-thread allocated bytes per frame. That counter needs profiler confirmation.

**UNTESTED** Human play, enlarged text, full accessibility and controller coverage, internet and cross-machine co-op, Windows and Linux players, real network disconnect timing, exhaustive UI inspection and a timed 50 + 20 hour campaign. Co-op tests used separate loopback processes. There is no shared split-screen implementation. Wildlife outside the active area uses bounded updates and the current shelter kit supports upright rooms.
