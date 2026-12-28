# Asterfall — The Seventh Minute

A bell has been ringing beneath the islands for seven hundred years. Inside the falling capital, a girl has only just struck it.

![Meral at Saltwind Quay](Docs/art/quay.png)

A work-in-progress 3D survival RPG built in Unity 6. The current playtest has two acts, sixteen witness accounts, a guardian, five possible returns of the city and ten short finale challenges. The campaign is substantially shorter than the target of 50 hours before the guardian and 20 afterward.

## Play

Extract the entire archive. Open Asterfall.app on macOS, Asterfall.exe on Windows or Asterfall.x86_64 on Linux. Keep the executable beside its data folder. Start offline in an unused campaign slot. These are local playtest builds. Store certification and macOS notarization are outstanding.

1. Walk north from the hearth to Saltwind Quay, or press **M** to chart another destination. The bearing tracks your chosen district. Cross water, take the land route or use gravity. **H** is the only voluntary teleport. It recalls you to the hearth outside a live court.
2. Speak to the witness and read the archive to learn a field. In each district, tune three shrines in any order. Recover the record between the north flags. Each record counts as an anchor even if the witness is dead.
3. Return a record for a blessing and a hidden coffer clue, sell it to the fleet for ore, or end a witness's life. These actions have lasting consequences. An optional hunt and a sky vault provide other rewards.
4. Climb the lantern stair southwest of the archive. Read both side tablets, assign each weight once, balance the scales, defeat the warden and take the relic. In **B**, open the workshop to craft the Ferry gaff, Ballast maul, Tidebreaker, Orbit sickle and Second hand. Relics stay in your collection.
5. After four island anchors, walk up the southern road from the hearth and challenge the guardian. Use Lens against its projectiles. Your party's choice tree freezes when the guardian falls. Reopen it through **J → Choices**.
6. Visit the returned city. The first eight districts remain accessible. Recover four new anchors, return to the southern court and examine the two possible settlements before choosing. Clear nearby enemies and follow the instrument prompts. You can continue exploring after the ending.

## Build a witness a home

Meet a living witness. Press **B → Gather** on dry ground outside town. Three fresh patches supply nine timber. Walk to a survey post southeast or southwest of the district centre. Press **E** to spend three timber on the frame, then six on walls and a roof. Clear the footprint before each step. The first purchase reserves the site. Press **E** at the post again to invite the witness. The resident uses the porch by day and the cottage after dark. Return to the post to recover warmth and stamina. A lantern can commemorate a dead witness. The house preserves their earlier choices.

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
| U, Y | Cycle learned archive techniques, cast for 24 stability |
| T | Restore a span for twelve seconds or reverse shots in court |
| B, Z, X | Camp and weapons, dig, fill |
| M, H | Chart and district marker, recall to hearth |
| E, J, K, Tab, Esc | Interact, journal, field guide, controls, campaign menu |

Repel launches a target. Singularity pulls bodies to your aim point. Suspend arrests a fall. Crush drives a target down. Orbit sweeps debris around you. Tether pulls a teammate or enemy close. Lens reflects projectiles. Horizon collapses a wide field. Fields consume stability. Archive lessons add Slipstream, Little moon, Axle and Still hour. Seek shelter during storms.

![The guardian in its court](Docs/art/guardian.png)

## Private parties

Use matching builds on a trusted network. Host a private LAN party, open **Esc** and copy the invitation. Up to three guests can paste it at the title screen. A LAN code contains a local address and uses UDP 7977. Keep it private. The host owns the save and must stay connected. Everyone can choose their own destination. Any player can make lasting decisions for the campaign. Online menus leave the world running.

Internet Relay requires a linked Unity Services project, enabled services and new builds. Relay and physical multi-device LAN sessions are UNTESTED. The local test runs four processes on one Mac.

## Development

Use Unity 6000.3.31f1 with Mono playback modules, Python 3 and .NET 8. Open the repository root. The Windward scene starts via Assets/Scripts/Game.cs. The project creates scenery, characters, motion, materials and much of its audio at runtime.

- Run `python3 Tools/chronicle.py --check`, `python3 Tools/ruins.py --check`, `python3 Tools/bestiary.py --check` and `dotnet run --project Tools/Check.csproj`. Edit dialogue in Tools/chronicle.py and regenerate with `python3 Tools/chronicle.py` and `python3 Tools/storybook.py`.
- On Mac set UNITY_EDITOR to the Unity executable if needed. Run `Tools/build.sh QA`. Launch Builds/QA/Asterfall.app/Contents/MacOS/Asterfall with `-batchmode -nographics -aster-probe -audit-run`, then repeat with `-quest-test` in place of `-audit-run`. QA uses disposable campaigns. The command `python3 Tools/playtest.py` runs both checks plus an accelerated 360,000-step hearth simulation. Run with only `-aster-probe` for screenshots, or use `python3 Tools/benchmark.py` for the camera benchmark.
- Run `Tools/build.sh Mac Windows Linux` then `python3 Tools/package.py`. The latter gathers notices and verifies archives in Releases. Local Unity builds may include developer paths. On macOS use `Tools/distribute.sh` for clean packaging from committed source with Gitleaks installed. Review rights, scan findings and the actual files before publishing. The script never uploads. Keep notices with the builds.
- Unity persistent data holds three Skyward JSON slots plus backups. Save data includes story, characters, ground edits, camps, homes and progress. Enemies repopulate on reload. Back up valued saves before playtesting.

[Requirements and status](AGREEMENTS.md) · [Bug report](Docs/QA.md) · [Story spoilers](Story.md) · [Performance sample](Docs/perf.md) · [Rights](LICENSE)
