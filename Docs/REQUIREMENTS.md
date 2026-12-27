# Asterfall release specification

## 1. What must be preserved

- **Premise:** seven centuries pass on the islands while a girl in the falling capital strikes a bell once.
- **Gravity** drives traversal, combat and survival.
- **Time echoes** briefly restore bridges and reverse projectiles.
- **Campaign:** recover 4 of 8 anchors, defeat the guardian, the game freezes a record of the party's choices and shows a decision tree, the capital returns in one of 5 states. Equipment and buffs are kept. Recovering the other 4 anchors unlocks 2 endings per state (10 total). Free exploration continues afterwards.
- **NPC choices:** help = buff + hidden chest clue. Betray = ore. Murder = that personal quest line ends, but the campaign is never blocked.
- **Co-op:** host-owned saves, individual campaign characters, unilateral story choices, teammate gravity interactions with no friendly damage.
- **Modes:** offline and private LAN. Internet play through Unity Relay.
- Dialogue is edited in `Tools/chronicle.py`, then the JSON is regenerated, then `python3 Tools/storybook.py` is run.

## 2. Known weaknesses you must fix

- The 16 districts and optional hunts share layouts and objectives. **Every district needs its own landmark, terrain shape, gravity rule, resource, hazard, objective and reward.**
- The 10 endings' final missions reuse the same three terminals. **Each ending needs its own playable finale.**
- Length is below target. **Deliver 8–15 hours for the main story**, 20+ with optional content, without repetitive filler.
- **Flagship content, build first:** Saltwind Quay and Second Harbour as a connected pair. Meral's fate physically changes the route to her daughter Ada. The player can read the consequence from the environment, can finish with neither NPC, and can revisit Act I without changing the frozen recap.

## 3. Art direction: hand-drawn gothic, in true 3D

Take the *mood* of Don't Starve (inked, storybook, slightly eerie, strong silhouettes) but create **original** art. Never copy its characters, assets, UI or world.

- **Real 3D** models and terrain with a freely rotatable camera. No flat billboard characters.
- URP with a custom toon shader: 2–3 lighting bands, variable-width ink outlines, cross-hatched shadows, paper grain, hand-painted textures.
- Muted parchment, soot and ochre palette, with one accent colour for gravity (violet) and one for time (amber).
- Crooked, exaggerated shapes: bent trees, leaning towers, long shadows.
- Alive world: wind in vegetation, water with inked foam, dust and debris that follow local gravity, day/night and weather.
- Fully rigged and animated player, NPCs and creatures with squash, anticipation and impact frames.
- Each district is recognisable from a single screenshot.
- Produce assets with scripts where possible (Blender Python for models and rigs, Python for textures and atlases) and keep the scripts in `Tools/`. Use only original or CC0 assets and record each one's source and licence in `ASSETS.md`.
- Before mass production, build one **art benchmark scene** (player, one enemy, trees, terrain, building, UI) and save screenshots to `Docs/art/`.

## 4. Camera and controls

- Third-person camera with zoom from close to high, near-isometric view; smooth rotation when "down" changes, with no sudden flips.
- Objects blocking the player fade out.
- Keyboard + mouse and gamepad, fully rebindable.
- Movement: walk, sprint, jump, dodge, climb, swim, glide, with coyote time and input buffering.

## 5. Open world

- One seamless archipelago of floating and sea islands containing all 16 districts plus wild land between them. No loading screens during travel.
- Chunk streaming with level of detail and distant impostors.
- World seed for resources and wildlife; landmarks and story places are hand-authored.
- Travel: on foot, gravity jumps, a buildable skiff or glider, and fast travel between restored bell towers.
- Map with fog of war, custom markers and compass.
- Points of interest every 1–2 minutes of travel: ruins, puzzle vaults, hunts, camps, wrecks, echo memories.

## 6. Changing the world

- **Dig and fill:** smooth voxel terrain (surface nets or Transvoxel), chunked, meshed with Jobs + Burst. Layers: soil, clay, stone, ore, anchor-rock (unbreakable). Tunnels and caves are possible.
- **Harvest:** trees are chopped, fall with physics in the local gravity direction, break into logs, leave stumps and regrow from seeds. Rocks, ore and plants are harvestable.
- **Build:** foundations, floors, walls, roofs, doors, stairs, bridges, ladders, storage, beds, crafting stations, farms, traps, lights, gravity pylons. Snap grid plus free rotation, ghost preview, clear reason when placement is invalid, partial refund on dismantling.
- **Structural rule:** unsupported pieces and cut-off rock fall in the local gravity direction, with warning cracks first. Cap simultaneous physics pieces to protect FPS.
- **Persistence:** save only changes from the base world (chunk deltas).
- **No softlocks:** story structures and quest items are protected; lost quest items return; the player can always recall to the last hearth.
- **Time echoes** restore original bridges temporarily without deleting player buildings; define and test what happens on overlap.

## 7. Gravity (the core system)

- Each island and volume has its own gravity direction and strength, shown by dust, grass and banners.
- The player's **Seventh Gauntlet** can: change own "down" toward a surface; lighten (long jumps, carry heavy loads); weigh down (stomp, resist wind); pull and push objects; throw them; hold an enemy or teammate in the air.
- Uses a regenerating **Charge** bar (100; refills on solid ground, faster near anchors). Upgrades unlock across the story.
- Fall and impact damage scale with impact speed × gravity strength × armor weight.
- Gravity is used for puzzles, mining (drop a hanging boulder onto ore), farming, building (lift large parts) and combat.
- Teammates can launch and catch each other without damage.
- Every gravity action has a preview arc, sound and visual feedback.

## 8. Survival

| Stat | Max | Behaviour | If empty / critical |
|---|---|---|---|
| Health | 100 | Restored by food, medicine, sleep | Death |
| Stamina | 100 | Sprint, climb, dodge, attack | Exhausted, slow |
| Hunger | 100 | Drains over about 2 in-game days | Health slowly drains |
| Thirst | 100 | Drains faster than hunger | Stamina regen halved, then damage |
| Warmth | 100 | Weather, night, height, wet clothes | Cold damage |
| Drift (time sickness) | 0–100 | Rises in echo zones and at night; lowered by bells, rest, company | Visual distortion, hostile echoes at 100 |

- Injuries: bleeding, fracture (from falls), poison, each with a craftable cure.
- Day/night cycle (about 20 real minutes), weather and tides, plus "gravity storms" that are announced in advance.
- Food: gathering, hunting, fishing, farming, cooking with recipes. Food spoils, at different speeds in different time zones.
- **Death:** respawn at the last bed or hearth; the pack stays where you fell; a second death does not delete it; story progress is never lost.
- Difficulty: Story, Survivor, Hard, plus separate sliders for drain rates and damage.

## 9. Equipment, combat and progression

- **Slots:** head, chest, hands, legs, boots, cloak, charm ×2, weapon, ranged, tool, backpack.
- **Armor weight is a gravity choice:**

| Class | Protection | Effect |
|---|---|---|
| Cloth | Low | Long glides, cheap gravity use, warm variants |
| Leather/bone | Medium | Balanced |
| Forged/anchor | High | Stronger stomps, resists pulls, higher fall damage, more Charge cost |

- Damage taken = raw damage × 100 / (100 + armor). Damage types: cut, crush, pierce, cold, time, each with resistances.
- Tiers: driftwood → stone → copper → iron → anchor-metal → echo-forged. Durability and repair; upgrades and set bonuses; armor visibly changes the model.
- Weapons: spear, blade, hammer, bow, sling, gravity lance. Light, heavy, charged and aerial attacks, block, parry, dodge.
- At least 12 enemy types with different gravity behaviour, readable attack warnings, and a distinct multi-phase boss for the guardian and for major finales. No damage-sponge enemies.
- Skills in three branches (Weight, Echo, Survival), respec available. Buffs from NPC choices stack by written rules.
- Inventory has stack sizes and carry weight; the gauntlet can temporarily lighten loads.

## 10. NPCs, quests and story

- At least 16 named NPCs with daily routines, homes, personal quest lines and reactions to the player's choices, buildings and murders.
- Choices change the physical world, not only dialogue.
- Quest journal, dialogue history, and clear confirmation before irreversible choices.
- The decision-tree recap is a polished, readable screen.

## 11. UI and UX (hand-inked journal style)

- **HUD:** health and stamina bottom left, hunger/thirst/warmth/Drift as small dials that fade in when relevant, Charge ring around the crosshair, gravity-direction indicator, hotbar bottom centre, compass top, objective top right, interaction prompts in the world.
- **Screens:** main menu, save slots, character creation, pause, inventory with drag and drop, equipment with stat comparison, crafting with search and "missing materials", build radial menu, map, journal, skills, co-op lobby, settings, death screen, credits.
- A short playable tutorial that teaches gravity, gathering, building and survival by doing.
- **Accessibility:** UI scale, subtitles with size options, colour-blind safe cues, remapping, hold/toggle options, camera shake and motion reduction, separate volume sliders. All UI text in localisable string tables.
- Fully usable by mouse and by gamepad at 1280×720 to 4K, including ultrawide.
- **Audio:** original or CC0 music per district and time of day, positional sound, footsteps per surface, UI sounds, bell motif.

## 12. Performance budgets (measured in release builds)

- 1080p Medium on GTX 1650 / Apple M1 class: **60 FPS minimum**, 1% low 50+.
- 1440p High on RTX 3060 class: **100+ FPS**.
- Frame time ≤ 16.6 ms; no terrain-edit hitch over 4 ms on the main thread; no routine per-frame GC allocations.
- RAM ≤ 6 GB, initial load ≤ 20 s on SSD.
- Use SRP Batcher, GPU instancing, LODs, occlusion culling, object pooling, async loading, Addressables, Jobs/Burst.
- Quality presets, FPS cap, V-sync and render scale options.
- Build an automated benchmark fly-through that writes results to `Docs/perf.md`. Compare with the baseline in `AUDIT.md`. FPS must not be worse than the prototype in equivalent scenes.
- If you lack this hardware, report what you measured and on which machine.

## 13. Technical rules

- Separate modules (assembly definitions): World, Voxels, Gravity, Survival, Combat, Items, Building, Quests, Save, Net, UI.
- Items, recipes, enemies, quests and balance values are data-driven (ScriptableObjects or JSON). Python validates the data and catches broken references.
- Saves are versioned, atomic, backed up, with migration from current saves.
- Co-op for up to 4 players: host-authoritative; sync terrain edits as operations; late joiners get chunk deltas; handle disconnects safely.
- Tests: keep the existing 3,526 campaign assertions and 12 Mac runtime checks passing and add tests for gravity, voxels, building, survival, inventory, saves, all 10 endings and 4-client sync. Add CI where the Unity licence allows.

## 14. Milestones

| # | Deliverable | Gate to pass |
|---|---|---|
| 0 | Audit and plan | `AUDIT.md`, `PLAN.md`, baseline FPS |
| 1 | Repository setup | Public repo safe to publish (section 15) |
| 2 | Art benchmark and camera | Style and FPS budget hold |
| 3 | Voxel world, streaming, gravity | Dig, save, reload at 60 FPS |
| 4 | Survival, gathering, crafting, building, UI | 1-hour survival loop is fun and stable |
| 5 | Combat, armor, enemies | All damage types and gear work |
| 6 | Vertical slice: Saltwind Quay + Second Harbour | Section 2 flagship test passes |
| 7 | All 16 districts, NPCs, quests | Each district is unique |
| 8 | Guardian, 5 states, 10 finales | Every path completable |
| 9 | Co-op | 4 clients stay in sync through edits and choices |
| 10 | Polish, balance, audio, accessibility | Section 16 |
| 11 | Release | Builds on GitHub Releases |

## 15. GitHub publishing

1. Use my GitHub account through the `gh` CLI or a connected GitHub tool. If you are not signed in, ask me to sign in. Never ask me to paste a password or token into chat.
2. Repository name: `asterfall-the-seventh-minute`. If it already exists, inspect it and do not overwrite history.
3. Add a Unity `.gitignore` (exclude `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`) and Git LFS for large binary assets. Tell me before LFS or file size limits would cost money.
4. **Before the repository becomes public,** scan all files and history for secrets, tokens, Unity Services keys, personal data, local paths and assets I may not redistribute. If you find any, stop and tell me.
5. Make it public. Add `README.md` with screenshots, controls, install and build steps, `CHANGELOG.md`, `ASSETS.md` and a `LICENSE` (ask me which; until I answer, all rights reserved).
6. Put playable builds in GitHub Releases, not in the source tree.
7. Give me the repository link and verify that it opens without signing in.

## 16. Definition of done

- [ ] A new player finishes the tutorial without outside help.
- [ ] Main story completable solo and in 4-player co-op, in 8–15 hours.
- [ ] All 10 endings reached in tests; each has a distinct finale.
- [ ] No softlock after digging up, demolishing or killing everything allowed.
- [ ] Save/load is correct at any point, including old saves.
- [ ] Performance budgets met or honestly reported.
- [ ] Windows, macOS and Linux builds exist; each is marked tested or UNTESTED.
- [ ] Internet play tested through Relay (I must link a Unity Services project; ask me), or marked UNTESTED.
- [ ] 2-hour soak test without crash or steady memory growth.
- [ ] Public repository complete and builds from a fresh clone.

