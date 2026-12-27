# Asterfall — The Seventh Minute | Agreement register

Snapshot before the bug pass, code at 832acdc. Done means the stated behavior exists in that build. In progress means partial, experimental or awaiting required verification. Not started means there is no working implementation in the player. This register does not certify release quality. The detailed scope in Docs/REQUIREMENTS.md and PLAN.md still applies. Later player instructions govern when they supersede earlier drafts.

## Direction and narrative

| Agreement | Status | Evidence or gap |
|---|---|---|
| Extend the existing Unity project, Unity 6 C# gameplay and Python tools | Done | Existing project, story generator and validators |
| Original Gravity Fall + Echoes of Tomorrow concept, nonlinear fantasy survival rather than block mining | In progress | Gravity traversal, climate, time and a falling capital are playable. District structure repeats. |
| Seven centuries above, one bell strike below, borrowed time, grain and the guardian | Done | Story.md and Chronicle |
| Full coherent lore and dialogue, interesting witnesses, branching relationships, schedules, linked reactions and consequences | In progress | 16 paired records and reactions. Limited dialogue depth and scheduling. |
| Help, betray, kill, quest buffs, ore, hidden coffers, irreversible party decisions and no required living NPC | Done | Campaign rules, in-game confirmations and tests |
| Random safe locations for living witnesses, continued consequences for dead ones | In progress | Locations change when loading. No full schedule or repeated safe relocation test. |
| Four of eight anchors, one main guardian, frozen party decision tree | Done | Runtime guardian and recap checks |
| Return forgotten civilization in five harder forms while keeping gear and buffs | In progress | Five outcomes implemented. Distinct geography and difficulty need work. |
| Prior choices physically alter the second act, first Meral and Ada, then every pair | In progress | Four route treatments and dialogue. More bespoke outcomes required. |
| Four more anchors, ten logical endings with lasting effects and continued exploration | In progress | Ten written outcomes, shared terminal finale. Ten different playable resolutions outstanding. |
| 50 hours before the guardian plus 20 hours afterward | In progress | Replaces the earlier 8–15 hour estimate. No timed full campaign evidence. Existing game is much shorter. |

## Movement, exploration and survival

| Agreement | Status | Evidence or gap |
|---|---|---|
| First and third person, zoom to a high view, camera collision and fading | In progress | Views work. Occlusion, extreme angles and gravity transition comfort need testing. |
| Sprint, slide, jump, mantle, glide, grapple, slam, wall gravity, swim, coyote time, input buffering | In progress | Implemented, edge cases unverified. Separate dodge and deeper climbing pending. |
| Eight original fields, stability, combat, thrown objects, projectiles, launching and catching teammates without friendly damage | In progress | Fields implemented, full multiplayer interaction matrix outstanding |
| Learn gravity through lore and practice, directional fields, field priority and blending | In progress | Four archive lessons, six axes, zero gravity, streams, cylinder and planet sampling. Rotating rooms, body coverage, previews, charge and mastery incomplete. |
| Echoes restore bridges for twelve seconds and reverse fire | Done | Runtime bridge and gameplay implementation |
| Continuous open 6 × 6 km wilderness and 16 distinct districts, sky and Undercity, multiple routes and frequent discoveries | In progress | Tile streaming and sky vaults work. Most authored places cluster within 400 m. Undercity and full density outstanding. |
| Exactly one player teleport, hearth recall only. Walk to all bosses and minibosses. | In progress | H exists. Remove current lift and arena transfers. Earlier bell fast travel superseded. No instant map travel. |
| Map, bearings, compass, fog, layers and markers | In progress | Chart and district bearings exist. Custom pins, layers and fog outstanding. |
| Skiff or craftable glider | Not started | Existing glide is innate |
| Seeded editable terrain, 48 m tiles, Jobs/Burst, dig, fill, tunnels and protected areas | In progress | Editable surface, soil, deep ore and protection. Layered geology and compaction unfinished. |
| Streaming states, LODs, impostors, Addressables, budgets, precision tests before floating origin | In progress | Tile loading and unloading around each host player. Other optimizations outstanding. |
| Health, stamina, hunger, thirst, warmth, stability, weather, tides, storms, day/night | In progress | Basic meters and cycle. Balance, recovery and multiplayer parity need testing. |
| Drift sickness, injuries and cures, spoilage, fishing, death packs, beds | Not started | Respawn and basic food only |
| Harvest, farming, cooking and shelter | In progress | Patch gathering, fruit, stew, garden, campfire and rain tent. Physical chopping, regrowth and resource variety outstanding. |
| Full construction, support, collapse, refunds, preview, storage, stations, pylons and traps | In progress | Three camp pieces. Structural system and full build tools outstanding. |

## Combat, quests and presentation

| Agreement | Status | Evidence or gap |
|---|---|---|
| Five craftable weapons plus starting weapon, relic collection and inventory | In progress | Six designs, field crafting and 16 relics. Full inventory, modules, blueprint acquisition and armor outstanding. |
| Armor weight, resistances, damage types, durability, weapon progression, skills | In progress | Ranks and buffs only for most systems |
| Roughly 60 regional enemies with alternate looks, behavior, telegraphed attacks and habitat-based random spawns | Not started | Existing basic sentinels. An unintegrated design draft is outside the player. |
| District hunts and dungeon wardens with individual arenas and optional minibosses | In progress | Sixteen hunts and shared wardens. Individual encounter design incomplete. |
| Five additional great bosses, distinct arenas, phases, mechanics, weak points and checkpoints | Not started | Main guardian is separate |
| Challenging original quests based on deduction and exploration, optional hints and resets | In progress | Weight puzzles, archive clues and chests. More mechanics and bespoke quests needed. |
| Seeded graph dungeons, six or more themes, typed entrances including wall and ceiling, secrets, keys and rewards | In progress | 16 named sky vaults share a seven-room graph family. 10,000 logical seeds solved. Physical navigation and diverse rooms outstanding. |
| Original gothic hand-drawn 3D art with ink, hatching, stylized terrain and buildings | In progress | URP art pass in place. Visual benchmark, texture quality and polish ongoing. |
| Detailed animated players and NPCs, readable silhouettes, occupational objects, portraits | In progress | Joint animation, costumes, idle motion and interview camera. Clipping, animation transitions and rig quality need work. |
| Detailed enemy and boss textures, spell trails, effects, hit-stop, previews and sound feedback | In progress | Basic carved enemies, particles, beams, field rings and tones. Full effects outstanding. |
| Journal, choice tree, field guide, inventory, crafting, recipe pinning, build menu, map, tutorial, co-op lobby | In progress | Several menus present, full bestiary, build tools and onboarding incomplete |
| Readable typography and no unwanted AI branding | In progress | Spectral and Alegreya Sans installed with licenses. No marker text found in game source. Check all release assets. |
| Controller, full rebinding, localization, subtitles, reduced motion and color accessibility | Not started | Keyboard and mouse |
| Graphics, display, FOV, view distance, motion, audio, difficulty and input settings | In progress | Volume, sensitivity, save slots and camera zoom only |
| Original soundtrack, spatial audio, footsteps, district ambience and dynamic music | In progress | Wind and effect tones only |

## Engineering and release

| Agreement | Status | Evidence or gap |
|---|---|---|
| Private offline and LAN campaigns for 1–4, invitation codes, separate campaign characters, host saves, unilateral choices | In progress | Four same-Mac processes synchronized and split. Native LAN and full scaling unverified. |
| Internet invitation co-op via Unity Relay | In progress | Code present. Project linking, relay testing and session recovery pending. |
| Save compatibility, version migration, atomic writes, backups, persistent positions, edits and late join | In progress | Three schemas, recovery and legacy checks. Audit malformed saves and fall positions. |
| Isolated assemblies, typed interfaces, events and data-driven content validated by Python and CI | In progress | Quests, Save, Gravity, Terrain and Dungeon separated. Further extraction pending. |
| Reproducible benchmarks, 60 FPS at 1080p Medium on M1/GTX 1650, no regular GC, 1440p and soak | In progress | M4 samples only. Target platforms and two-hour soak UNTESTED. |
| macOS, Windows, Linux, Steam-quality playable final game | In progress | Earlier native builds compiled. Latest QA on Mac only. Store readiness unverified. |
| Git, LFS, audit, decision log, agent handoff, change log, source ownership and licenses | Done | Local history. MIT for original code only. Art and story reserved. Third-party terms preserved. |
| Public YevheniiKhapilin/asterfall-the-seventh-minute after scanning all history, source, paths and asset rights, binaries via Releases | In progress | Authorized. CLI sign-in and final safety scan pending. No public release. |
| Full sixteen-category bug hunt, repeat every changed area, individual fixes and regression tests | In progress | Critical crash, save and softlock issues first. Continue development and immediately test new work. |
| Preserve requested scope. Ask about credentials, paid services or irreversible choices. | In progress | No unapproved paid services, account changes or store submission. |

