# Asterfall — The Seventh Minute | Agreement register

Living register. The pre-audit snapshot is preserved in commit 3a93d7e. Done means the stated behavior exists in the player with the indicated checks. In progress means partial, experimental or awaiting required verification. Not started means there is no working implementation in the player. This register does not certify release quality. The detailed scope in Docs/REQUIREMENTS.md and PLAN.md still applies. Later player instructions govern when they supersede earlier drafts.

## Direction and narrative

| Agreement | Status | Evidence or gap |
|---|---|---|
| Extend the existing Unity project, Unity 6 C# gameplay and Python tools | Done | Existing project, story generator and validators |
| Original Gravity Fall + Echoes of Tomorrow concept, nonlinear fantasy survival rather than block mining | In progress | Gravity traversal, climate, time and a falling capital are playable. District structure repeats. |
| Seven centuries above, one bell strike below, borrowed time, grain and the guardian | Done | Story.md and Chronicle |
| Full coherent lore and dialogue, interesting witnesses, branching relationships, schedules, linked reactions and consequences | In progress | 16 paired records and reactions. Limited dialogue depth and scheduling. |
| Help, betray, kill, quest buffs, ore, hidden coffers, irreversible party decisions and no required living NPC | Done | Campaign rules, in-game confirmations and tests |
| Random safe locations for living witnesses, continued consequences for dead ones | In progress | Five unhoused positions per district, 80 static collision samples, indoor and outdoor cottage routine. Visible transitions and crowd cases need review. |
| Four of eight anchors, one main guardian, frozen party decision tree | Done | Runtime guardian and recap checks |
| Return forgotten civilization in five harder forms while keeping gear and buffs | In progress | Five outcomes implemented. Distinct geography and difficulty need work. |
| Prior choices physically alter the second act, first Meral and Ada, then every pair | In progress | Four route treatments and dialogue. More bespoke outcomes required. |
| Four more anchors, ten logical endings with lasting effects and continued exploration | In progress | Ten short challenges with separate rules, ending texts and persistent effects. All ten scripted in the player. They share the court and need full narrative playthroughs. |
| 50 hours before the guardian plus 20 hours afterward | In progress | Replaces the earlier 8–15 hour estimate. No timed full campaign evidence. Existing game is much shorter. |

## Movement, exploration and survival

| Agreement | Status | Evidence or gap |
|---|---|---|
| First and third person, zoom and opaque collision | In progress | The camera sweeps from the body and shoulder, keeps a clear pin, and hides the character in close quarters. See [camera checks](Docs/Gravity.md). Human comfort and crowded geometry need further review. |
| Sprint, slide, jump, mantle, glide, grapple, slam, wall gravity, swim, coyote time, input buffering | In progress | Implemented, edge cases unverified. Separate dodge and deeper climbing pending. |
| Eight original fields, stability, combat, thrown objects, projectiles, launching and catching teammates without friendly damage | In progress | Fields implemented, full multiplayer interaction matrix outstanding |
| Learn gravity through lore and practice, directional fields, field priority and blending | In progress | Four archive lessons, six axes, zero gravity, streams, cylinder and planet sampling. Meral’s ferry teaches a directional wall walk with predicted contact, a paid pull and release. Further regional puzzles, rotating rooms and mastery remain open. |
| Echoes restore bridges for twelve seconds and reverse fire | Done | Runtime bridge and gameplay implementation |
| Continuous open 6 × 6 km wilderness and 16 distinct districts, sky and Undercity, multiple routes and frequent discoveries | In progress | Tile streaming and sky vaults work. Most authored places cluster within 400 m. Undercity and full density outstanding. |
| Exactly one player teleport, hearth recall only. Walk to all bosses and minibosses. | Done | H returns to the hearth. The physical vault stairs and southern causeway replace transfers. Tested walking to the guardian and position continuity on entry. Death recovery remains separate. |
| Map, bearings, compass, fog, layers and markers | In progress | Chart and district bearings exist. Custom pins, layers and fog outstanding. |
| Skiff or craftable glider | Not started | Existing glide is innate |
| Seeded editable terrain, 48 m tiles, Jobs/Burst, dig, fill, tunnels and protected areas | In progress | Editable surface, soil, deep ore and protection. Layered geology and compaction unfinished. |
| Streaming states, LODs, impostors, Addressables, budgets, precision tests before floating origin | In progress | Tile loading and unloading around each host player. Other optimizations outstanding. |
| Health, stamina, hunger, thirst, warmth, stability, weather, tides, storms, day/night | In progress | One food meter, weather and sprint costs, 90 s grace and sheltered rest. Verified recovery and four local clients. Human pacing and network soak remain. |
| Wayfarer beds, protected camps, dawn and dusk | Done | The [safe homes pass](Docs/SafeHomes.md) covers supported beds, owner checks, ward physics, food costs, host consent and wake in place. Limited to the enclosed gabled room design. |
| Drift sickness, injuries and cures, spoilage, fishing, death packs | Not started | Respawn and cooked meals exist. Spoilage was excluded from the current survival slice. |
| Harvest, farming, cooking and shelter | In progress | Trees, stone, windfalls, gardens, embercaps, bulbs, stews, roasting and tide cakes. Tents and gables block walking storms. Resource regrowth and more cooking still open. |
| Full construction, support, collapse, refunds, preview, storage, stations, pylons and traps | In progress | Nine modular pieces, load transfer, span limits, previews, salvage, separate cottages and camp utilities work. Storage, pylons, traps and more stations outstanding. |

## Wildlife and movement polish

| Agreement | Status | Evidence or gap |
|---|---|---|
| Wildlife with distinct silhouettes, activity by habitat, time and storms, host authority and no duplicate loot | In progress | Wickhare pairs and ink herons forage, rest, startle and respond to fields. Two friendly surface species and a night patrol near Saltwind. Wider food chains, hunting pressure in other districts and wall habitats remain open. |
| Gravity-relative traversal, camera readability, buffered landing and slope contact | In progress | Controlled floor, wall, ceiling and built stairs checks. More natural terrain, crowded fights and assistive settings need human testing. |
| Crafting by discovery with clear food and shelter feedback | In progress | Camp has inventory totals, reasons for unavailable recipes, pinning and a suggested action. Controller and localization still open. |

## Combat, quests and presentation

| Agreement | Status | Evidence or gap |
|---|---|---|
| Weapon crafting, story and NPC rewards, bows, books and relics | Done | Fourteen primary weapons, bonus rifle, nineteen relics, source hints and twelve mastery levels. See Docs/Fieldbook.md. |
| Armor weight, resistances, damage types, durability, weapon progression, skills | In progress | Three craftable coats, relic plates, five combat and exposure damage types, speed and gravity dependent landings, gust resistance and stability costs. Other slots, durability, repair crafting and full balance remain. |
| Roughly 60 regional enemies with alternate looks, behavior, telegraphed attacks and habitat-based random spawns | In progress | 60 field entries from 10 anatomical families and six attack castes, three morphs each. 180 rig instantiations and first two volleys for all entries. Manual balance and individual identity pending. |
| District hunts and dungeon wardens with individual arenas and optional minibosses | In progress | Sixteen hunts and shared wardens. Wardens replay the weights as timed floor attacks. Individual encounters still need work. |
| Five additional great bosses, distinct arenas, phases, mechanics, weak points and checkpoints | Not started | Main guardian is separate |
| Challenging original quests based on deduction and exploration, optional hints and resets | In progress | Weight puzzles, archive clues and chests. More mechanics and bespoke quests needed. |
| Seeded graph dungeons, themes, surface entrances, secrets, keys and rewards | In progress | Sixteen seven-room vaults, four arena trims and sixteen optional seeded belfries. Runtime floor, gate, reward and warden checks. Distinct layouts, richer themes and manual navigation still needed. |
| Original gothic hand-drawn 3D art with ink, hatching, stylized terrain and buildings | In progress | URP art pass in place. Visual benchmark, texture quality and polish ongoing. |
| Detailed animated players and NPCs, readable silhouettes, occupational objects, portraits | In progress | [Wayfarer](Docs/Cast.md) has articulated joints, four outfits, weighted sleeves, counterrotation and a split hem. NPC silhouettes, slope extremes and clipping reviews remain open. |
| Detailed enemy and boss textures, spell trails, effects, hit-stop, previews and sound feedback | In progress | [Wick Mother and Toll Hound](Docs/Cast.md) have distinct skinned bodies and windups. Other families use etched shells, wing and halo motion, beams, rings and particle trails. Boss textures and effects remain in progress. |
| Journal, choice tree, bestiary, inventory, crafting, recipe pinning, build menu, map, tutorial, co-op lobby | In progress | B opens crafting, material shortfalls, gear search and comparisons. N opens construction. K lists creatures. Further inventory and onboarding work pending. |
| Readable typography and original in-game branding | In progress | Source Sans 3 body text and Alegreya headings with fallbacks and packaged notices. Check all release assets. |
| Controller, full rebinding, localization, subtitles, reduced motion and color accessibility | In progress | Keyboard and mouse, reduced motion switch and camp keyboard navigation. Remaining input, vision and language options still open. |
| Graphics, display, FOV, view distance, motion, audio, difficulty and input settings | In progress | Volume, sensitivity, save slots, reduced motion and camera zoom. |
| Original soundtrack, spatial audio, footsteps, district ambience and dynamic music | In progress | Wind, attack and feedback sounds, seeded wickhare thumps and ink heron calls. Music and a positional mix still open. |

## Equipment and traversal checkpoint

| Agreement | Status | Evidence or gap |
|---|---|---|
| Surface-only gravity and walking storms | Done | G locks to visible surfaces and R releases. Dynamic fronts influence combat and open temporary roads. Tests cover three physical bell landings. |
| Discover materials in the world, near-only glints and permanent recipe learning | Done | Runtime harvest, replay, unload and discovery checks. Dungeon, hunt and guardian rewards feed the guide. |
| Original brass HUD, separate mana costs, visible shield plates and mixable artifacts | Done | All 969 sets of three tested for valid sockets and armor totals. Combat tests include mana starvation, recharge and damage spillover. |
| Early loot, separate level requirements and no hard gear gate on fights | Done | High relics stay stored. The knife still damages the guardian. End-to-end difficulty tuning is ongoing. |
| Distinguishable weapon animations and directional hit response | In progress | Six timed strokes, gauntlet and primary weapon views, live bowstring, release, reload, recoil and edge cues. Checks cover all 15 first-person attack poses. Manual motion and clipping review continues. |

## Additional world and animation requirements

| Agreement | Status | Evidence or gap |
|---|---|---|
| Exploratory, hopeful, occasionally unsettling landscape with detailed pillars, trees, bushes, rocks and paths | In progress | Branch silhouettes, golden groves, shrubs, stone clusters, worn paths, layered pigments, votive towers, night sky. Repeated layouts and scenery density need an art review across the full map. |
| Build homes for living witnesses, invite them and preserve the consequences | In progress | Two sites per district, frame and enclosed cottage, bed, stove, porch, invitation and memorial. One cottage per district. No freeform architecture or full work schedule. |
| Character, creature and boss motion follows physics and combat, quest gestures show progress | In progress | Distance-driven gait, joint solving, foot probes, impact response, NPC gestures, creature windups, guardian phases, archive and shrine gestures. No formal comfort or full animation review. |
| Quality over quantity and continued development with immediate regression checks | In progress | See Docs/QA.md. New proposals stay separate from the agreed backlog until prioritized. |

## Engineering and release

| Agreement | Status | Evidence or gap |
|---|---|---|
| Private offline and LAN campaigns for 1–4, invitation codes, separate campaign characters, host saves, unilateral choices | In progress | Four same-Mac processes synchronized coats, relics and construction supplies before splitting into separate districts. Native LAN and full scaling unverified. |
| Internet invitation co-op via Unity Relay | In progress | Code present. Project linking, relay testing and session recovery pending. |
| Save compatibility, version migration, atomic writes, backups, persistent positions, edits and late join | In progress | Three schemas, backup and interrupted recovery, failure and malformed-state probes, last foothold, health, stability, recovery delays and old save migration. Real storage exhaustion UNTESTED. |
| Isolated assemblies, typed interfaces, events and data-driven content validated by Python and CI | In progress | Quests, Save, Gravity, Terrain and Dungeon separated. Further extraction pending. |
| Reproducible benchmarks, 60 FPS at 1080p Medium on M1/GTX 1650, no regular GC, 1440p and soak | In progress | M4 samples only. Target platforms and two-hour soak UNTESTED. |
| macOS, Windows, Linux, Steam-quality playable final game | In progress | Desktop builds compiled. Native Windows and Linux execution and store readiness UNTESTED. |
| Git, LFS, audit, decision log, agent handoff, change log, source ownership and licenses | Done | Local history. MIT for original code only. Art and story reserved. Third-party terms preserved. |
| Public YevheniiKhapilin/asterfall-the-seventh-minute after scanning all history, source, paths and asset rights, binaries via Releases | Done | [Public playtest](https://github.com/YevheniiKhapilin/asterfall-the-seventh-minute/releases/tag/playtest-1) at a7654f3. The four attached archives, hashes, source, paths and notices were reviewed. Store readiness remains a separate goal. |
| Full sixteen-category bug hunt, repeat every changed area, individual fixes and regression tests | In progress | See Docs/QA.md for reproduced failures, repeated checks and remaining UNTESTED cases. |
| Preserve requested scope. Ask about credentials, paid services or irreversible choices. | In progress | No unapproved paid services, account changes or store submission. |

