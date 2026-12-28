# Asterfall — The Seventh Minute

A bell has been ringing beneath the islands for seven hundred years. Inside the falling capital, a girl has only just struck it.

![Meral at Saltwind Quay](Docs/art/quay.png)

A work-in-progress 3D survival RPG built in Unity 6. The current playtest has two acts, sixteen witness accounts, a guardian, five possible returns of the city and ten short finale challenges. The campaign is substantially shorter than the target of 50 hours before the guardian and 20 afterward.

## Play

[Download the desktop playtest](https://github.com/YevheniiKhapilin/asterfall-the-seventh-minute/releases/tag/playtest-1) · [Equipment and dungeon fieldbook](Docs/Fieldbook.md) · [Known limits and verification](Docs/StormQA.md)

Choose the Asterfall ZIP for your operating system under Assets. The four named ZIPs match the SHA-256 values in SHA256SUMS.txt. The source archive includes the third-party notices. The two automatically generated source snapshots contain no playable build.

Extract the entire archive. Open Asterfall.app on macOS, Asterfall.exe on Windows or Asterfall.x86_64 on Linux. Keep the executable beside its data folder. Start offline in an unused campaign slot. These are local playtest builds. Store certification and macOS notarization are outstanding.

1. Walk north from the hearth to Saltwind Quay, or press **M** to chart another destination. The bearing tracks your chosen district. Cross water, take the land route or use gravity. **H** is the only voluntary teleport. It recalls you to the hearth outside a live court.
2. Speak to the witness and read the archive to learn a field. In each district, tune three shrines in any order. Recover the record between the north flags. Each record counts as an anchor even if the witness is dead.
3. Return a record for a blessing and a hidden coffer clue, sell it to the fleet for ore, or end a witness's life. These actions have lasting consequences. An optional hunt and a sky vault provide other rewards.
4. Climb the lantern stair southwest of the archive. Read both side tablets, assign each weight once, balance the scales, defeat the warden and take the relic. **B → Relics** lets you socket up to three. Gear can be kept before you reach the level to use it.
5. After four island anchors, walk up the southern road from the hearth and challenge the guardian. Use Lens against its projectiles. Your party's choice tree freezes when the guardian falls. Reopen it through **J → Choices**.
6. Visit the returned city. The first eight districts remain accessible. Recover four new anchors, return to the southern court and examine the two possible settlements before choosing. Clear nearby enemies and follow the instrument prompts. You can continue exploring after the ending.

## Read the dial

![A spellbook, armor and the gravity dial](Docs/art/dial.png)

The three stones beneath stability indicate socketed relics. A book draws from the blue mana gauge. Gold armor plates absorb incoming damage and mend out of combat. Open **B** to browse the public guide. Press **K** for creatures. Hold **Left Alt** for more navigation and survival detail.

Press **B → Armor** to try Windfall silk after collecting three timber and two fruit. **B → Weapons** and **B → Relics** support search and comparisons. **V** switches to the view through your traveller’s eyes. A spell spends mana at release. The number beside **Q** is the stability cost when the field is ready.

The [equipment and dungeon fieldbook](Docs/Fieldbook.md) gives all 14 weapon routes, spell costs, vaults, wardens, relics and the sixty species. Recover two anchors to get your first spellbook. Look for an east or west bell stair, or follow a walking storm to its short-lived road. Solve the bell order by aiming at surfaces with **G**, pressing **E** after landing, and using **R** to return to the floor.

## Build in the wilderness

Move close to a windfall, ore stone or pine. A small glint appears at arm’s reach. Press **E** once for windfall, twice for ore or three times to fell a pine. Dig soil with **Z**. Material discoveries persist when the supply runs out. The first timber unlocks construction.

Use **N → Foundation → Start building**. Choose a dry, open site outside the hearth, town boundaries and court road. Aim at the ground, then click to build. Aim at a foundation for a wall, a wall for a roof or upper floor, or a floor to extend a span. Scroll to change parts. **Q** rotates. Blue indicates grounded support, green a safe span, amber a weak one and red an invalid placement. Right click dismantles. Shift + right click also drops unsupported pieces. Dismantling returns half the timber cost per piece, rounded down. Press **N** to leave.

![Wilderness shelter made of individual parts](Docs/art/timber.png)

## Build a witness a home

Meet a living witness. Approach wilderness pines and press **E** three times per tree. Two trees yield ten timber. Walk to a survey post southeast or southwest of the district centre. Press **E** to open the cottage page. Spend three timber on the frame, then six on walls and a roof. Clear the footprint before each step. The first purchase reserves the site. Return to the post to invite the witness. The resident uses the porch by day and the cottage after dark. You can rest by the stove, or leave a memorial lantern if the witness has died.

![A completed cottage](Docs/art/cottage.png)

## Controls

| Input | Action |
| --- | --- |
| WASD, mouse, Shift | Move, look, sprint |
| Space | Jump, mantle a low ledge, hold to glide or swim up |
| F, C or left Ctrl | Grapple dash, slide or slam |
| G, R | Align gravity to the surface under the reticle, restore normal gravity |
| V, wheel | Switch first and third person, zoom |
| Left and right mouse | Equipped weapon and rifle |
| 1 through 8 or Alt + wheel, Q | Select and cast a gravity field |
| U, Y | Cycle archive techniques, cast for 20 to 30 stability depending on your coat |
| T | Restore a span for twelve seconds or reverse shots in court |
| B, N, Z, X | Crafting guide, construction guide, dig, fill |
| M, H | Chart and district marker, recall to hearth |
| E, J, K, Tab, Esc | Interact, journal, field guide, controls, campaign menu |

Repel launches a target. Singularity pulls bodies to your aim point. Suspend arrests a fall. Crush drives a target down. Orbit sweeps debris around you. Tether pulls a teammate or enemy close. Lens reflects projectiles. Horizon collapses a wide field. Fields consume stability. Archive lessons add Slipstream, Little moon, Axle and Still hour. Seek shelter during storms.

![The guardian in its court](Docs/art/guardian.png)

## Private parties

Use matching builds on a trusted network. Host a private LAN party, open **Esc** and copy the invitation. Up to three guests can paste it at the title screen. A LAN code contains a local address and uses UDP 7977. Keep it private. The host owns the save and must stay connected. Everyone can choose their own destination. Any player can make lasting decisions for the campaign. Online menus leave the world running.

Internet Relay requires a linked Unity Services project, enabled services and new builds. Relay and physical multi-device LAN sessions are UNTESTED. The local test runs four processes on one Mac and checks coat purchases and relic sockets on every peer.

## Development

Use Unity 6000.3.31f1 with Mono playback modules, Python 3 and .NET 8. Open the repository root. The Windward scene starts via Assets/Scripts/Game.cs. The project creates scenery, characters, motion, materials and much of its audio at runtime.

- Run `python3 Tools/fieldbook.py --check`, `python3 Tools/chronicle.py --check`, `python3 Tools/ruins.py --check`, `python3 Tools/bestiary.py --check` and `dotnet run --project Tools/Check.csproj`. Edit dialogue in Tools/chronicle.py and regenerate with `python3 Tools/chronicle.py` and `python3 Tools/storybook.py`.
- On Mac set UNITY_EDITOR to the Unity executable if needed. Run `Tools/build.sh QA`. Launch Builds/QA/Asterfall.app/Contents/MacOS/Asterfall with `-batchmode -nographics -aster-probe -audit-run`, then repeat with `-quest-test` in place of `-audit-run`. QA uses disposable campaigns. The command `python3 Tools/playtest.py` runs both checks plus an accelerated 360,000-step hearth simulation. Run `python3 Tools/crewtest.py` for the four-process loopback check. Run with only `-aster-probe` for screenshots, or use `python3 Tools/benchmark.py` for the camera benchmark.
- Run `Tools/build.sh Mac Windows Linux` then `python3 Tools/package.py`. The latter gathers notices and verifies archives in Releases. Local Unity builds may include developer paths. On macOS use `Tools/distribute.sh` for clean packaging from committed source with Gitleaks installed. Review rights, scan findings and the actual files before publishing. The script never uploads. Keep notices with the builds.
- Unity persistent data holds three Skyward JSON slots plus backups. Save data includes story, characters, ground edits, camps, homes and progress. Enemies repopulate on reload. Back up valued saves before playtesting.

[Requirements and status](AGREEMENTS.md) · [Bug report](Docs/QA.md) · [Story spoilers](Story.md) · [Performance sample](Docs/perf.md) · [Rights](LICENSE)
