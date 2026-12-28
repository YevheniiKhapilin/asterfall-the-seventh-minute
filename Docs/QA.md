# Asterfall playtest audit

This report covers the development player through 58be5f1. QA uses a disposable campaign on one Apple M4 Mac. The production builds omit the test commands. **Verified** below applies to the stated reproduction only. Anything outside that test is UNTESTED unless stated. A scripted win does not establish that a new player can complete the game unaided.

## Findings and retests

The isolated baseline had 18 failures in 32 checks. The expanded run found four further defects. Two additional failures came from a reused dead witness in the fixture. The repeated test starts with a fresh campaign. Those two fixture failures are excluded from the defect list.

| Reproduction | Severity | Cause | Change | Status |
|---|---|---|---|---|
| Load a newer primary beside an older backup | Critical | Unknown versions followed corrupt-file fallback | Refuse unsupported versions without replacing either file | Verified, schema 987 |
| Interrupted first save, only complete temporary file exists | Critical | Pending file ignored | Recover a validated pending file | Verified |
| Save invalid data over a valid slot or block the temporary path | Critical | No preflight and readback before rotation | Validate, flush and read back before replacement | Verified, simulated write failure |
| Load an invalid witness seat | Critical | Unchecked array index | Reject and recover backup | Verified |
| Null structure or nonfinite clock | Critical | Incomplete structural validation | Check records and time before reconstruction | Verified |
| Impossible mission state or dial values | High | Inconsistent story data accepted | Check dependencies, ranges and encoding | Verified |
| Negative stock or unowned equipped weapon | High | Inventory not validated | Check counts and ownership | Verified |
| Inventory at integer limit | High | Reward addition lacked headroom | Reject excess stock and guard grants | Verified, boundary sample |
| Save during a fall | High | Airborne transform used as spawn | Persist safe foothold | Verified |
| Respawn retains stun and buffered input | High | Transient states survived restore | Reset movement, impulses, buffers and gestures | Verified |
| Recall heals, refills stability or grants protection | High | Used death restoration unchanged | Preserve original meters and immunity | Verified |
| Immediate second jump | High | Floor probe rearmed grace period on ascent | Add takeoff exclusion | Verified |
| Blade and slam hit through walls | High | Range alone chose targets | Test line of sight for both | Verified, wall and open strike |
| Gravity hits through wall | High | Target selection ignored cover | Filter obstructed impulses and chained targets | Verified, direct field. Chain edge cases UNTESTED |
| Enemy attacks through wall | High | Targeting ignored cover | Require clear sight and tether pursuit to home | Verified, blocked attack |
| Vault lift and court entry moved players | High | Scene transfers reset positions | Continuous stair, southern road, retain party transforms | Verified, ramp rays and controller walk. Full party crossings UNTESTED |
| Offline pause leaves wind playing | Medium | Listener ignored paused world | Synchronize listener pause and resume | Verified, listener state |
| Movement persists after losing focus | High | Last command was cached | Clear command and open pause | Verified, focus callback |
| Collected chest still shelters player | Medium | Removed point stayed in shelter query | Require active point | Verified, storm |
| Rotated rock protrudes through court floor | Medium | Unrotated dimensions used | Clamp transformed mesh bounds under deck | Verified, before and after arena view |
| Clipped nameplates, unavailable court chart, inaccurate travel message | Low | Fixed label margins and old travel copy | Cull near edges and use context-sensitive prompts | Verified in 1280 × 800 sample and source review. Other sizes UNTESTED |
| Witness position intersects a new column in eight districts | High | Northern spawn one metre from gauge | Move coordinate and query all 16 × 5 capsules | Verified, 8 failures before and none after |
| Talk through a closed cottage wall | Medium | Distance alone authorized conversation | Check the line to the witness | Verified, behind window |
| Replayed guest order buys both frame and roof | High | Order lacked construction stage | Host validates expected district and building phase | Verified, repeated guest command in host simulation. Packet faults UNTESTED |
| Long-session time drift | High | Per-step rounding to single precision accumulates error. The old 20 ms loop reached 7,206.41 seconds after 360,000 steps. | Use double precision internally. Keep save and packet values compatible. | Verified with the two-hour physics test and 12.6 million clock ticks for 70 hours |
| Developer home path in 13 compiled files across the three builds | High for public distribution | Unity embedded symbol names and Burst linker paths | Stage source in a neutral build directory and reject binaries containing the home path | Reproduced on local archives. Clean staged rebuild passed the check. Nine Mono mappings matched installed configuration files byte for byte. |

## Feature and platform coverage

Run `Tools/build.sh QA`, then `python3 Tools/playtest.py`. The latter runs three standalone processes and checks exit status, completion, counts and logged failures. For the other commands see [the build guide](../README.md).

| Area | Checked | Remaining UNTESTED |
|---|---|---|
| 1. Collision and physics | Signed tiles, 41 seam rays, 85 m/s landing, 91 m causeway walk, eight ramp segments, cottage door, spawn clearance | All slopes and corners, moving platforms, ragdolls, piles, sustained extremes |
| 2. Gravity | Six directions, learned field, gravity damage, Lens, launch with friendly health preserved | Every orientation in water, ragdoll and particle interactions, transition comfort |
| 3. Camera | Sideways and inverted orientation remained finite, gameplay captures | Occlusion matrix, motion sickness, every zoom and wall angle |
| 4. Graphics | Resource loads and Mac captures for terrain, day and night, interview, court, UI | Other GPUs, LOD, flicker, water and all UV and shadow cases |
| 5. Animation | Boots, release pose, halo, damage response, respawn, shrine gesture and stride capture | Foot sliding across all slopes, remote timing, cloth, all equipment clipping, comfort |
| 6. AI and NPCs | 80 candidate positions, dead witness, house reload and night change, cover, 180 creature rig instantiations | Full schedules, crowds, excavation paths and every phase reset |
| 7. Combat | Two volleys per entry, 60 distinct pairings, barrier and friendly checks | Full contact, weapon and resistance matrix, long fights, balance |
| 8. Inventory and building | Insufficient material, single purchase, relic gating, building around a teammate, memorial and replay | Freeform construction, all hostile placement and dismantling cases |
| 9. Quests | 3,526 campaign assertions, ten scripted finales with invalid action and serialized partial state, four Harbour outcomes and immutable recap | Ten full human runs and four-person endings, discovery and pacing |
| 10. Generation | 10,000 logical dungeon seeds, tile regeneration after an edit, representative physical stair and vault | Physical playthrough of every layout and distant seeds |
| 11. UI and input | Focus callback, font resources and menu captures | Ultrawide, controllers, localization and remapping |
| 12. Audio | Offline pause and resume | Device changes, spatial mix, footsteps, music and listening tests |
| 13. Saves | Legacy upgrade, backup, temporary recovery, rejected corrupt input, failed write, edited terrain | Actual disk exhaustion, process termination during every write stage, long-running save |
| 14. Multiplayer | Host plus three clients on one Mac, independent positions, local party rules and contested coffer | Physical LAN, Relay, latency, hostile input, disconnect and rejoin stress, full campaign |
| 15. Performance | Short uncapped 1080p Medium [camera benchmark](perf.md), accelerated 360,000-step idle physics check and 70-hour timer arithmetic | Two-hour soak, sustained GC, 1440p, M1 and GTX 1650. The zero allocation counter is inconclusive |
| 16. Platforms | Mac QA and desktop compilation | Native Windows and Linux execution, monitor changes, sleep, permissions, signing and store launch |

The Mac suites passed twice with 125 audit, 58 gameplay and seven accelerated physics checks per run. See [the recorded test names](checks.txt). The 70-hour arithmetic check advances the clock alone. The six simulated days at the hearth cover timing, grounding, survival and campaign validity without a two-hour wall-clock wait.

The procedural sky vaults share a graph family. Enemy entries combine ten body families with six attack castes and three visual variants. The finale checks enter the court directly and clear enemies to isolate the puzzle. They cover action rules, persistence and outcomes. Full traversal, combat difficulty and network timing remain separate playtest questions.
