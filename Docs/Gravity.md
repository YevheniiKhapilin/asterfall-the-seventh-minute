# Meral’s missing weight

An optional lesson on the north road between the Lantern Ash and Saltwind Quay. Start at the hearth, leave the orange tree on your right and look left for a hanging scale and a track of falling salt. The road stays open. Nothing here changes the four-anchor or guardian requirements.

## Play the route

1. Walk onto the planks across the brass grooves. Aim at the tall wall. The pin marks the selected surface. Boot marks and the line show the estimated landing if you stop steering. Press **G**. Your feet turn toward the wall and you keep your momentum.
2. Walk up to the blue bulb. Press **E** to clear the catch. This gives one bulb and discovers the ingredient in the recipient’s fieldbook.
3. Choose **2** or hold **Alt** and scroll to Singularity. Aim past the weight into the diamond. Tap **Q**. The weight slides to the socket and the gangway folds down. A pull from the wrong side can jam the catch. **E** beside the catch resets it without giving another bulb.
4. Follow the gold return line. **R** releases the lock even with no target. Walk up the gangway and press **E** at the locker. The first traveller to claim it gets three timber and one fruit. The shared journal keeps a child’s return stub with a timestamp that contradicts the ferry register.
5. Continue north on foot. **H** retains its existing restricted hearth recall. The scale has no teleport.

[The approach](art/scale-road.png) · [The rail](art/rail.png) · [The gangway](art/gangway.png)

## What changes during play

- **G** and **R** have separate actions. Casting still uses **Q**. The numbered diamond shows the selected field, its effect, stability price and recovery. Hold **Alt** to inspect recovery time. Alt scrolling consumes the wheel. The construction guide retains its own piece selection and **Q** rotation. A menu consumes selection and casting. **U / Y** and **T** remain archive and time controls.
- The basic field price is 13 stability and the normal cooldown is 0.85 s. Horizon costs 45 and takes 6 s. Armor and the existing campaign and relic bonuses change these values. A cast must leave positive stability. Prices and times on the card use the same functions as the host.
- A cast uses the hand origin 0.52 m above the character’s centre along local up. The static pin checks both the exact ray and the 0.18 m field sweep. An obstruction between the camera and the hand prevents targeting through a corner. Maximum surface range is 34 m, or 50 m for the existing range ending.
- The landing estimate samples the current velocity and new down for up to 2.2 seconds. It stops at first contact and checks space for a standing capsule. A moving actor, input, ramp, wind, water or other fields may change a landing. The estimate does not promise a safe landing or prevent a long fall.
- Movement uses the support plane during camera rotation. The sender supplies a bearing for the ambiguous half turn to a ceiling. The host applies the move in that traveller’s frame. Reduced motion changes camera timing. It does not change gravity, the price, the cooldown or the puzzle.
- The gangway takes 2.1 s to open. It gains collision once clear of dynamic bodies. When the operator releases the wall early above the catch deck, the scale holds world down for that traveller until the 1.6 s seating pull expires. Other travellers and objects still experience the field. Leaving the apron ends the catch.
- The host validates the active catch, wall contact, distance, visible socket and paid cast. The socket tolerance is 0.84 m within an 8 m interaction range. Host feedback targets the acting traveller. Matching builds are required for co-op. Closing peers lose command authority before the transport drains its queue.

## Save and troubleshooting notes

Campaign version 3 gains optional `ferry` and `ferryAt`. Earlier saves start at zero. States 0, 1, 2, 3 and 4 mean untouched, cleared, jammed, seated and paid. The seating timestamp uses the campaign clock. Rebuilding the scene restores the gangway without replaying the prize. The world owns the state and receipt. Each character keeps their own inventory. Avoid opening a new campaign with an older binary.

The shoulder used to miss the outcrop while the character obscured the doorway. The inner 0.40 m sweep now limits reach. An extra 0.65 m opens sideways when clear. The camera checks both the head and body paths. The character hides below 2.08 m of forward depth and reappears at 2.28 m. The wall view also exposed decorative sedges over the reticle. The garden skips drawing those clumps beside the apron while consuming the same random draws.

| View | Before | After |
|---|---|---|
| Home outcrop | [Wider path](art/door-before.png) | [Compressed shoulder](art/door-after.png) |
| Sideways camera | [Sedges over sight](art/grass-before.png) | [Cleared apron](art/scale-side.png) |

## Reproduce on the Mac

Use Unity 6000.3.31f1. Build and run serially from the repository root. The QA player enters via the game bootstrap and runs control handlers and physics. The scripts use isolated campaigns, disposable paths and loopback peers. The QA-only disconnect hooks are compiled out of the ordinary player.

```sh
Tools/build.sh QA
for tool in chronicle ruins bestiary fieldbook; do python3 "Tools/$tool.py" --check; done
python3 Tools/typecheck.py
.local/dotnet/dotnet run --project Tools/Check.csproj
python3 Tools/playtest.py
python3 Tools/crewtest.py
python3 Tools/restcrew.py
python3 Tools/ferrycrew.py
python3 Tools/framecheck.py --matrix
for pass in 1 2 3; do python3 Tools/benchmark.py --report "Logs/gravity-perf-$pass.md"; done
Tools/build.sh LocalMac
```

Open `Builds/LocalMac/Asterfall.app` for the ordinary game. The existing Mac distribution uses a separate output directory. Frame captures and logs are under `Logs/Frames`. Check the run’s completion line and timestamp before using a screenshot. An interrupted or failed run can leave an older image in the destination folder.

## Checkpoint verification

The rebuilt QA player on an Apple M4 completed 725 headless checks across nine suites. The total includes 65 gravity checks, the 180 home checks with the frozen v3 fixture, the three-cycle ward soak, tolls, guardian, campaign, movement, wildlife and clock. The .NET runner passed 15,239 assertions and sampled 10,000 belfry and 10,000 vault seeds. The content generators and type checks passed. The home fixture reported unchanged campaign slot and backup metadata and crew preference.

The 1280×800 outcrop trace measured 4.020 m with the unguarded 1.05 m shoulder. The inner sweep hit the glacial erratic at 1.752 m. The revised shoulder matched that depth and returned to 4.020 m in open space. A separate slab at 2.15 m stopped both widths on the floor, two walls and ceiling. Checks cover an occluder behind the hand, a narrow gap visible to the ray but blocked to the field, side clearance, ±83° pitch, opposite headings and rapid return.

The control run walked from the hearth, turned toward the wall, climbed to the catch, took a single bulb, tested a depleted meter, jammed the rail, reset it, tried a blocked pull and seated the weight. Releasing immediately during the pull previously dragged the operator back toward the socket. The regression landed on deck while the well remained active. The traveller then walked up the gangway, collected one reward, continued north and reloaded the solved site.

Separate local processes passed the existing four-person campaign test and the two-, three- and four-person sleep tests. The ferry fixture used two peers and a new connection for the returning traveller. The guest walked using movement orders sent over loopback. The host stayed upright while the guest stood on the wall. The test reloaded a disposable host save in each case.

| Disconnect | Host state on reload | Verified outcome |
|---|---|---|
| After confirmation | 4 | Same traveller returned. Replaying the claim did not pay again. |
| During the pull | 3 | Gangway finished lowering. The guest could claim on return. |
| Immediately before the claim | 3 | A second queued interaction was rejected during disconnect. The locker remained available. |
| After the host saved the claim, before guest acknowledgement | 4 | The guest saw no confirmation before disconnection. The receipt and supplies were present on rejoin. |

All four cases ended with exactly one receipt, one bulb, three timber and one fruit across both inventories. The host checked the loaded save as well as the live world. Earlier runs reproduced stale building mode on a guest interaction, a lingering connection at shutdown and a queued second claim during a forced disconnect. The reliable interaction now carries its mode, shutdown drains before the network manager is destroyed, and the host rejects further input from closing peers.

## Rendered camera checks

The earlier 720p capture requested a different camera direction. Replaying a yaw of −12.5° with −2.87° pitch missed the rock at both shoulder widths and produced the same 3.972 m depth. Live desktop controls could change the scripted heading during the wait for a capture. The probe now supplies neutral input, verifies its heading and checks the actual named rock before checking visibility. The same 2.181 m view stays hidden on the way out and visible on the way in. Normal gameplay still accepts live input.

The six timing columns give measured frames per second for the requested 30, 60 and 120 caps. Each run uses both normal and reduced motion. The remaining columns count frames on the separate obstructed turn and return, followed by the depth at the home outcrop. Clipping is a physics test from the traveller to all four near-plane corners.

| Size | 30 | 60 | 120 | Reduced 30 | Reduced 60 | Reduced 120 | Frames | Compressed | Clipped | Rock depth (m) |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1280×800 | 29.99 | 59.99 | 119.53 | 29.65 | 59.97 | 119.50 | 332 | 192 | 0 | 1.752 |
| 1920×1080 | 29.99 | 59.99 | 119.08 | 29.87 | 59.46 | 119.51 | 333 | 191 | 0 | 1.752 |
| 1280×720 | 30.00 | 59.50 | 119.99 | 29.79 | 59.99 | 119.52 | 332 | 191 | 0 | 1.752 |
| 2560×1440 | 30.00 | 60.01 | 119.04 | 29.95 | 59.99 | 119.96 | 332 | 192 | 0 | 1.752 |
| 3840×2160 | 29.99 | 59.51 | 119.50 | 29.79 | 59.99 | 119.05 | 332 | 191 | 0 | 1.753 |
| 2560×1080 | 29.99 | 59.99 | 119.99 | 29.99 | 59.99 | 115.68 | 333 | 192 | 0 | 1.752 |

All 36 turns reached (−4.05, 1.02, 17.10) on tick 15 and touched the wall on tick 26. The cast cost 13 stability with a 0.85 s cooldown. After release the traveller stood at (−6.02, 1.02, 17.10). The obstructed route recorded 1,994 frames including 1,149 compressed views and no blocked corners. The separate movement test at 1280×800 and 1920×1080 measured 11.268 m travel, 2.409 m peak height and zero final speed at each cap.

At 2560×1440 the initial rapid reversal failed twice immediately after saving a PNG. The next frame took 0.344 s at 1440p and 0.744 s at 4K. The test now lets the capture frame finish before starting the same 95 ms turn. The camera speed, physics and acceptance thresholds are unchanged.

## Performance samples

Each cell gives mean FPS / 1% low FPS. These were three separate 1920×1080 medium runs on the same Apple M4 with VSync off. Each scene warms up for 1.5 s, then runs for 7 s. The low is the reciprocal of the mean duration of the slowest 1% of frames.

| Scene | First | Second | Third |
|---|---:|---:|---:|
| Islands | 103.77 / 62.39 | 105.09 / 66.59 | 106.75 / 65.36 |
| Quay | 155.80 / 66.99 | 158.92 / 63.97 | 151.57 / 64.94 |
| Guardian | 96.77 / 63.76 | 97.69 / 61.17 | 95.15 / 70.43 |

Peak sampled process RSS ranged from 487.3 to 488.5 MiB. These short runs do not establish sustained performance on populated routes. The allocation counter alone cannot establish zero allocations.

The ordinary Mac build started and stayed open for eight seconds without a logged exception. The gameplay and camera tests used the instrumented Mac player. Human play, readability for new players, internet relay, Windows, Linux and full campaign duration remain unverified.

## Prompt clearance after the character update

The new coat made it easy to see the centre banner crossing the traveller on the wall. Third-person ferry guidance now sits below the compass. First-person and compressed views keep the lower cue. The [wall view](art/cast/scale-side.png) and [road approach](art/scale-road.png) show the revised position.

The follow-up run checked the last drawn prompt rectangle in four views at each size. Both third-person views required more than 16 scaled UI units between the cue and the projected capsule. The other views required the cue below the reticle. All 24 views passed. The ordinary and reduced-motion columns report measured FPS for each requested cap. The last three columns count frames and compressed views on the obstructed route, then give the smaller of the two measured third-person gaps.

| Size | 30 | 60 | 120 | Reduced 30 | Reduced 60 | Reduced 120 | Frames | Compressed | Gap |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1280×720 | 29.97 | 59.54 | 119.05 | 29.73 | 59.06 | 118.04 | 330 | 192 | 247.3 |
| 1920×1080 | 29.99 | 59.52 | 119.04 | 29.52 | 59.02 | 118.07 | 330 | 191 | 247.3 |
| 1280×800 | 29.79 | 59.46 | 118.55 | 29.95 | 59.52 | 118.07 | 330 | 191 | 253.1 |
| 2560×1440 | 29.98 | 59.53 | 119.53 | 29.97 | 59.47 | 117.60 | 330 | 189 | 247.3 |
| 3840×2160 | 29.70 | 58.76 | 108.00 | 29.51 | 59.49 | 108.43 | 333 | 192 | 247.3 |
| 2560×1080 | 29.97 | 59.01 | 119.03 | 29.66 | 59.03 | 118.07 | 331 | 191 | 247.3 |

There were zero blocked corners. All 36 timed turns reached the wall on tick 26, with 13 stability charged and 0.85 s recovery. The 65 headless gravity checks also passed. The earlier full suite and the character checkpoint are separate runs.
