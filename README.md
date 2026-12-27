# Asterfall

A bell has been ringing beneath the islands for seven hundred years. Inside the falling capital, a girl has only just struck it.

Asterfall is a playable Unity 6 game in development. It contains two acts, sixteen authored records, sixteen optional hunts, a guardian, five possible returns of the city, ten ending scenes told in text and a permanent choice tree. The routes share environments and combat systems. The current build is shorter than the planned 8–15 hour campaign.

## Start here

Open the app inside the matching platform folder. On Windows or Linux, keep the executable beside its data folder. Start offline with an unused campaign slot. The gold gate ahead leads to the guardian. Turn left or right to find the eight island gates. Start with Saltwind Quay.

1. Walk close to a ring, person, or artifact and press **E**. Talk to Meral and read the nearby archive.
2. Follow the three Roman numerals in the order shown in the objective. Press **T** to reconstruct a missing bridge for twelve seconds. Use the same key in the guardian court to reverse incoming fire.
3. At the far end, claim the record. Return to Meral for her blessing and the location of a hidden coffer. Selling the record brings ore instead. Killing a witness ends the personal quest but leaves the anchor available.
4. The side arena contains an optional hunt. Spend ore at the forge in the hub. Recover any four different anchors and enter the guardian’s ring.
5. The first act closes with a record of what your party did. Press **J** and choose **Choices** to see it again. The returned city has its own eight districts. Recover four more anchors to unlock two final missions. Clear enemies near each of the three terminals and activate them to finish. You can continue playing afterward.

## Controls

| Input | Action |
| --- | --- |
| WASD, mouse, Shift | Move, look, sprint |
| Space | Jump, mantle a low ledge, hold to glide |
| F, C | Grapple dash, slide or slam |
| G, R | Align gravity to the surface under the reticle, restore normal gravity |
| V | Switch first-person and third-person view |
| Left and right mouse | Blade and rifle |
| 1 through 8 or mouse wheel, Q | Select a gravity field, cast it |
| T | Restore a span or reverse hostile shots in an arena |
| E, J, Tab, Esc | Interact, journal, controls, pause or session settings |

Repel launches a target. Singularity pulls bodies to the point you aim at. Suspend arrests a fall. Crush drives a target down. Orbit sweeps debris around you. Tether pulls a teammate or enemy close. Lens reflects projectiles. Horizon collapses a wide field. Fields consume stability. When a storm hits, take shelter at a beacon. Falling into the void recalls you to safe ground.

## Private parties

The supplied builds support direct private sessions on a trusted local network. Choose **Host private LAN party**, then **Esc** and **Copy invitation**. Share that code privately with up to three friends on the same network. They paste it into the title screen and choose **Join party**. The LAN invitation includes the local address. It uses UDP 7977 and does not provide encrypted Internet transport.

The host owns the save and must remain connected. Characters and rewards belong to the campaign. One player can take the whole group through a gate, kill a witness, sell evidence or commit to an ending. Menus do not pause online play. To avoid desynchronization, use matching builds.

Internet Relay support is present in the source but requires a linked Unity Services project, enabled services and new builds. No cloud account or service credentials are bundled. This path has not been tested.

## Development

Open this folder in Unity 6000.3.31f1. The empty Windward scene starts the game through the runtime bootstrap in Assets/Scripts/Game.cs. The geometry, movement animation, materials, sky and sounds are generated at runtime. Packages/manifest.json specifies the dependencies.

- Edit the world records, dialogue, linked reactions and ending text in Tools/chronicle.py. Run `python3 Tools/chronicle.py` from the project root and commit the regenerated Assets/Resources/Chronicle.json.
- Use `python3 Tools/chronicle.py --check` to detect stale data. Run `dotnet run --project Tools/Check.csproj` with .NET 8 for the standalone campaign tests.
- Build the instrumented Mac player with `Tools/build.sh QA`. Run that QA player with `-batchmode -nographics -aster-probe -quest-test` to exercise quest interactions without touching normal saves. The test drives actions directly. A graphical run with `-aster-probe` captures the major scenes in a temporary test directory.
- Use Unity batch mode with `-executeMethod Release.Mac`, `Release.Windows` or `Release.Linux`. Install the corresponding Mono playback module. See Tools/build.sh.
- The save location is Unity’s persistent data path, with three Skyward JSON files and their backups. The game saves story milestones, character progression and the current area. Returning to a save restarts the encounter within that area.

Asterfall is the working title. The project includes editable source. Unity and its third-party packages retain their own licenses. The distribution builds are for playtesting and have not been prepared for storefront release.

## Story and build files

The project root contains Story.md, a spoiler reference linking the original accident, the sixteen personal accounts, the archive clues and the ten ending texts. Run `python3 Tools/storybook.py` after regenerating the chronicle. Previews contains captures from the running Mac app.

To package builds after compilation, run `python3 Tools/package.py`. This gathers the package notices available in the local Unity cache, builds archives under Releases and tests each zip. Keep the notices with the builds.

## Prototype screenshots

![Saltwind Quay](Previews/quay.png)

![Campaign recap](Previews/tree.png)

See [release progress](PROGRESS.md) and [code and art terms](LICENSE).
