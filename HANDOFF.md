# Asterfall — The Seventh Minute

**Review for the next developer**  
This playable Unity 6 survival RPG has a strong premise. Seven centuries pass on the islands while a girl in the falling capital strikes a bell. Gravity drives traversal, combat, and survival. Time echoes briefly restore bridges and reverse projectiles.

**What works.** Recover four of eight anchors and defeat the guardian. The game freezes a record of the party’s choices, shows a decision tree, and returns the capital in one of five states. Keep equipment and buffs. Recover four more anchors to unlock two endings per state, then keep exploring. Helping an NPC earns a buff and hidden chest clue. Betrayal earns ore. Murder ends personal quests without blocking the campaign.

**Main weakness.** The 16 districts and optional hunts share layouts and objectives. The ten endings have distinct writing and lasting effects, but their final missions reuse the same three terminals. The current build falls short of the intended 8–15 hours and detailed fantasy visuals.

**Best next task.** Rework Saltwind Quay and Second Harbour as a connected pair. Let Meral’s fate change the physical route to her daughter Ada. Test whether players can infer the consequence from the environment, finish without either NPC, and revisit Act I without altering the recap.

## Engineering notes

- Open Unity 6000.3.31f1. The empty Windward scene is intentional. Start with `Assets/Scripts/Game.cs`, then `Motion.cs` for gravity, `Land.cs` for districts, and `Campaign.cs` for saves and branching.
- Read `README.md` and `Story.md`. Edit dialogue in `Tools/chronicle.py`, regenerate the JSON, then run `python3 Tools/storybook.py`.
- Preserve host-owned saves, individual campaign characters, unilateral story choices, and teammate gravity interactions without friendly damage.
- Prior checks passed 3,526 campaign assertions and 12 Mac runtime checks. Four local processes synchronized. Windows and Linux compiled but need native testing. Internet invites require a linked Unity Services project and Relay testing. Current builds support offline and private LAN play.
