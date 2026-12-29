# Asterfall | The sheltered fire

This local build extends the survival loop on `playtest/warden-tolls`. It keeps the original story and the only player-controlled teleport, H to the hearth. The [fieldbook](Fieldbook.md) gives the route and controls. The [agreement register](../AGREEMENTS.md) tracks the longer production goals.

## First expedition

1. Walk north from the hearth, then skirt the channel. Look where a pair of wickhares stops to nose at the grass. Red caps grow on the higher ground. Follow an ink heron down the bank for blue bulbs. The glint appears at arm’s reach. Press **E** to gather.
2. Collect at least ten timber and one fruit. Three windfalls and one pine give enough. In **B → Camp**, light a fire and pitch a tent about five metres apart on clear dry ground. **N** also opens the construction guide for building a permanent shelter.
3. Stand inside the tent or under a gable, within six metres of the fire. Use **Pack a pair of meals**. The kettle, firelight and shelter prompt mark the kitchen. Use **Up / Down**, **Enter** and **P** to browse, act and pin. The pinned row takes priority when reopening Camp.
4. Save the cakes for a long trip. Hold **Alt** to check reserves. In a vault, the warden repeats the weights assigned at the scales. Watch the floor, dodge or aim at the marked surface, then use **G** in the last violet second. A successful return interrupts the attack. **R** releases the lock.

## Design and persistence

- Animals have no hostile slot, loot, health or combat colliders. Each family is keyed to a patch and simulated at 10 Hz by the host. A census about every 0.8 seconds seeds families within 62 m and removes them beyond 84 m from all players. At most 16 animals run at once. The image fades in size in the outer band. Guests animate host poses. Animal positions are transient.
- Wickhares move in pairs. A startled leader alerts its companion. Ink herons wade and take short flights. Terrain normals, wells, gusts, light and nearby characters affect their behavior. The surface critters use ground probes and kinematic motion. They do not walk on ceilings or navigate the interior of a vault. Only plants give ingredients.
- Old recipe indices 0–7 and harvest keys stay intact. Added four actions after stew and discovery bits 16, 32 and 64. Empty fields default to zero in a version 3 save. Harvest uses spare grass slots and consumes no extra random draws. The host checks reach and stock and spends the shared patch once. Use matching builds for the live protocol.
- Food lasts about 35 minutes at baseline. Continuous exertion in storm conditions would reduce that to roughly 21.5 minutes. Water lasts about 31.7 minutes under normal conditions. Shelter reduces consumption when resting. An empty reserve starts a 90-second warning. After that, hunger costs up to 3 vitality per 9 seconds with a floor of 20. Shelter and combat suppress hunger damage. Cold remains dangerous. Sleep and spoilage are still open.
- Meal effects refresh for three minutes. A cake restores 44 food, 16 water and 20 heat. It cuts food demand by 65% and assists stamina recovery. A bulb yields 12 food and 28 water. A roasted cap gives 32 food and 45 heat. Gardens still regrow fruit after two minutes. Gathered wilderness patches remain depleted.
- One nearby fire casts a warm, localized shader effect. This is a stylized light without occlusion. Ember motion follows gusts. Calls are original synthesized effects with distance attenuation. They share the listener source and have no directional audio mix.

## Regression record

| Reproduction | Change and observed behavior |
|---|---|
| Buffer jump at a 14 m/s descent in three gravity orientations | The old sweep used the impulse before collision. Post-step speed was 0. Wait for contact and compensate small downward speed. All three reached 10.34 m/s. A 34 m/s fall still costs vitality before the queued jump. |
| Walk up and down a player-built staircase | The old controller reported 6 and 21 airborne ticks. Projecting input onto the supporting plane and following the ramp through its lips brought both to zero in the fixture. The test allows fewer than six ticks. |
| Aim through a pickup volume | A trigger absorbed the sphere cast. Weapon aim, third-person aim and relevant terrain probes now ignore triggers. Proximity gathering still sees them. |
| Use fruit and a bulb with the offline guide open | The fixed combat clock paused before the second action. Discrete guide actions now work in sequence, with the online host still checking the cooldown and stock. |
| Stand near a roof at the wrong height | Roof protection follows the actual footprint and storey. A full walking front gives no impulse inside the tested gable. The ground outside and the storey below receive no cover from that gable. |
| Try a second harvest from two actors | The first harvest removes the patch, so neither the other actor nor a replay can receive another yield. A second packing attempt with spent supplies fails. |
| Read a warden tell in third person | The previous banner crossed the face. The new banner sits above it, shows whether the floor is targeted and uses text as well as color. The encounter smoke test used two returns and seven starter rifle shots. |

## Reproduce locally

Run from the project root on a Mac with the editor configured in `Tools/build.sh`. The QA app starts the real game through its usual boot scene. Instrumented commands isolate saves and use scripted controls and staged fixtures. They are excluded from the production build.

```sh
python3 Tools/chronicle.py --check
python3 Tools/ruins.py --check
python3 Tools/bestiary.py --check
python3 Tools/fieldbook.py --check
.local/dotnet/dotnet run --project Tools/Check.csproj
Tools/build.sh QA
python3 Tools/framecheck.py
python3 Tools/crewtest.py
python3 Tools/playtest.py
```

The frame harness writes separate 1280 × 800 and 1920 × 1080 screenshots and logs under `Logs/Frames`. The route uses the real fixed-step controller with scripted input on a test platform. The harvesting fixture walks to a plant and uses the ordinary interaction path. It positions the player between sites to test separate cases. The screenshots use staged camera positions and supplies. These checks do not represent a human, uninterrupted playthrough.


## Checkpoint before home safety work

The Mac player passed 288 audit checks, 87 campaign checks, 26 toll checks, 33 wildlife and camp checks, 27 movement checks and seven clock checks. The clock test ran 360,000 physics steps. The separate .NET run passed 15,186 assertions and 10,000 seeds each for the vault and bell solvers. Four processes on one Mac saw identical animal IDs and food outcomes after duplicate requests, then split between districts. This is loopback evidence only.

The scripted route travelled 11.268 m, reached 2.409 m above the reference and stopped at 0.000 m/s in all six passes. Actual rates were 30.00, 59.25 and 119.33 Hz at 1280 × 800 and 30.00, 59.56 and 119.11 Hz at 1920 × 1080. The [uncapped benchmark](wildlife-perf.md) showed variability, including a 23.64 FPS 1% low on the islands. The earlier optimization trial with a renderer warning reached 141.61 FPS there. That trial is superseded. No sustained performance target is certified.

[Camp at dusk](art/campfire.png) · [Shelter](art/sheltered.png) · [Guide](art/kitchen.png) · [Toll](art/return.png)

**UNTESTED** on Windows, Linux, remote networks, all hardware classes and extended human sessions. The field guide and dinner route cover a short loop. A timed 50 + 20 hour campaign remains a production goal.
