"""Generate the playtest field guide from the live armory, bestiary and vault catalogues."""
import json
from pathlib import Path
import sys

root=Path(__file__).resolve().parents[1]
def data(file,key):
    return json.loads((root/"Assets/Resources"/(file+".json")).read_text())[key]

arms=data("Armory","arms")
sites=data("Ruins","sites")
roles=data("Bestiary","species")
tales=data("Chronicle","tales")
assert len({a["id"] for a in arms})==14
assert {a["name"] for a in arms if a["mana"]}=={"Book of Soundings","Atlas of the Fall","Book of Kin"}
assert all(0<=a["mana"]<=80 and 1<=a["tier"]<=5 and 1<=a["level"]<=12 for a in arms)
assert len(sites)==len(tales)==16 and len(roles)==60
assert all(r["family"]*6+r["pattern"]==i for i,r in enumerate(roles))
out=["# The brass dial","",
    "Open **B** for the public crafting and building guide. **N** goes directly to Construction. The party shares story events. Each traveller has separate equipment, material discoveries, mana and sockets.",
    "",
    "![Brass dial with a partly spent spellbook and armor](art/dial.png)","",
    "## A sheltered supper","",
    "Watch the uplands for pairs of wickhares nosing through red embercaps. Ink herons wade near blue tide bulbs. A startled animal will flee. Check the spot it left and use **E** at the glint. The patch can feed one traveller once. Hunt monsters for combat rewards.","",
    "### Meral’s missing weight","",
    "North of the hearth, leave the Lantern Ash on your right. Brass grooves lead up a scale on the left. Aim at the planks and press **G**. The pin chooses down. Boot marks estimate first contact if you stop steering. The gold path shows the return toward world down. A fast fall, wind or an active field can change a landing.","",
    "Walk up beside the falling salt. Use **E** on the blue bulb. Pick **2** or **Alt + wheel** for Singularity. Aim past the weight into the diamond, then press **Q** once. If it jams, return to the catch and press **E**. **R** releases the wall even while looking into open sky. Walk up the lowered gangway for the receipt. The road stays open throughout.","",
    "All eight fields are available from the start. Leave one stability after paying the shown cost. Hold **Alt** to check recovery. In construction **Q** only rotates. **U / Y** select and use a learned archive technique. **T** calls an echo. **H** is the restricted hearth recall.","",
    "### At the campfire","",
    "Bring ten timber, one fruit, a bulb and a cap. On dry ground outside town, face a clear spot about four metres ahead. Use **B → Camp** to light a fire, then pitch a tent five metres from it. Step inside, within six metres of the fire. A gabled roof also works. **Pack a pair of meals** gives you two tide cakes. Use **Up / Down**, **Enter** and **P** to select, make and pin a recipe.","",
    "Each cake restores 44 food, 16 water and 20 heat. For three minutes, stamina returns faster and food lasts longer. Eating another refreshes that time. A raw bulb is useful on dry stretches. Roast a cap at the fire to warm up quickly.","",
    "Hold **Alt** to inspect supplies. Check them before leaving on a long hunt. If food or water runs out, the dial gives 90 seconds of warning. Hunger damage stops at 20 vitality and pauses during a fight or under cover. Cold and enemy hits remain dangerous.","",
    "## A safe home on the north road","",
    "Read the sign on the amber Lantern Ash by the hearth. **E** opens the tide cake recipe and records the forager’s route in the journal. Six pines give 30 timber. Save 24 for the cabin, three for a fire and one to wrap a pair of cakes.","",
    "1. Open **N** after finding timber. Choose a foundation outside town. Aim at the deck and turn each wall with **Q**. Add three walls and a doorway. Aim at a wall for the gabled roof.",
    "2. Aim at the deck for the bed. Turn it toward a wall. Place the Hearth Ward on the foundation. The keeper can switch it with **E**. A switched-off ward still reserves its space. Stay 30 metres from other wards and keep clear of encounter grounds.",
    "3. The 15-metre ward deters ordinary patrols. An enemy already fighting you can follow you inside. Enter through the door, face out and light a fire from the Camp guide. Stay under the gable within six metres of the fire to wrap meals. Refill water under the roof.",
    "4. Stand near the quilt and press **E**. Compare food and water before choosing **1** for dawn or **2** for dusk. Keep ten of each in reserve. In co-op everyone needs a different bed and the same destination. **Esc** withdraws consent.","",
    "## Read the dial","",
    "Red measures vitality. Gold shows remaining plates and total capacity. Plates reduce incoming hits, then absorb the damage before it reaches your health. Plates repair at five points per second after six seconds without a hit. Watch the fine lines below the armor and mana displays for the delay before each starts recovering. Unarmored travellers start with empty plates. The violet dial measures gravitational stability. The three stones along its rim show occupied relic sockets.",
    "",
    "Blue measures mana. The marks indicate the cost of the selected spellbook, including discounts. A book needs enough mana to start a cast. The cost comes out when the spell leaves the page. Switching weapons during the windup cancels the cast for free. Mana starts at 84, grows by four per level and recovers at ten per second after a 1.2 second pause. Gravity powers use stability.",
    "",
    "## A route through the equipment","",
    "1. Take a pine down with three presses of **E** and craft the Juniper bow. Two recovered anchors award the Book of Soundings even if you have lost the witnesses.",
    "2. **B → Relics** lets you keep up to three different effects active. Try The Negative Sun with The Summer Drop and a Riveted compass for cheaper spells, more mana and extra armor. Craft the compass with two timber and four ore. Witnesses award Covenant thread after five returned records.",
    "3. Each 60 XP raises your level up to 12. Earn 20 per anchor, 24 per record returned, 24 per hunt, 12 per belfry chest, 60 per vault relic and 10 per forge rank. Nearby ordinary enemy defeats give four shared XP up to 720 combat XP. Defeating the guardian grants the Keeper’s heart and 90 XP.",
    "4. A relic obtained early stays in the collection. Its level requirement applies when socketing it. High-level vaults are accessible on foot as soon as their district is open.",
    "5. A boss can take damage from any tier. Each tier below its rating multiplies primary weapon damage by 0.64. A basic knife deals 18 per direct hit to the tier-three guardian before bonuses. A tier-three Orbit sickle deals 55. The secondary rifle, gravity and physical impacts follow separate damage rules.",
    "",
    "![Relic detail and three filled sockets](art/relics.png)","",
    "## Dress for the crossing","",
    "Open **B → Armor**. Craft a coat once. Change freely outside the court. You keep all three sockets and any damage to your armor. The guide previews your new armor limit and how much stability a cast takes. Leave at least a sliver of stability in reserve.",
    "",
    "| Coat | Recipe | Plates | Ordinary Q / Horizon / Y / T | Reason to wear it |",
    "|---|---|---:|---|---|",
    "| Travelling clothes | Start here | 0 | 13 / 45 / 24 / 18 | Keeps your relic and forge protection |",
    "| Windfall silk | 3 timber and 2 fruit | 6 | 11 / 38 / 20 / 15 | Glide 2 m/s faster. Halve cold damage and soften hard landings. |",
    "| Ferryman’s brigandine | Win a hunt, then spend 6 timber and 3 ore | 14 | 13 / 45 / 24 / 18 | Take 25% less damage from cuts and piercing shots. |",
    "| Keel of the drowned bell | Reach level 4, recover two vault relics, then spend 5 timber and 8 ore | 24 | 16 / 56 / 30 / 23 | Aerial slams hit 50% harder. Resist 45% of direct pulls and walking gusts and 20% of crush and time damage. Heavy landings hurt more. |",
    "",
    "An impact faster than 23 m/s into the ground can hurt you. Ground follows your current gravity. Hold **Space** to slow your descent. A teammate can launch you and you can land safely.",
    "",
    "![Comparing the keel against a brigandine](art/armor.png)","",
    "![The keel coat with brass shoulders and a three-stone back](art/keel.png)","",
    "## Weapons","",
    "Press **V** to see your weapon in hand. Watch the bowstring draw or the book lift as you attack. The weapon lowers against nearby walls. Open **B → Weapons** and search for a name, reward source or effect. Try **bow** or **mana**. Compare a hit, recovery time and mana cost against what you have equipped. The Gale bow comparison shows damage per arrow.",
    "",
    "![First-person Atlas of the Fall](art/folio.png)","",
    "![Searching the guide for a bow](art/comparison.png)","",
    "![Juniper bow in first person](art/archer.png)","",
    "The table gives base values before tier multipliers, resistances, ranks and relic bonuses. Left click uses the equipped design. Right click fires the service rifle outside construction.","",
    "| Weapon | Tier | Level | Base hit | Mana | Source |",
    "|---|---:|---:|---:|---:|---|"]
for a in arms:
    src=a["source"]
    if src=="craft":
        src="Craft with "+str(a["wood"])+" timber"
        if a["ore"]:src+=" and "+str(a["ore"])+" ore"
        if a["relics"]:src+=" after recovering "+str(a["relics"])+(" vault relic" if a["relics"]==1 else " vault relics")
    out.append(f'| {a["name"]} | {a["tier"]} | {a["level"]} | {a["damage"]} | {a["mana"]} | {src} |')
out+=["","## Vaults and storm belfries","",
      "A vault warden remembers your three weights and repeats them in order. Watch for Lift, Crosswind and Undertow. Step clear of the clock mark or aim at the marked floor. During the final violet second, press **G** to return the toll and stagger the warden. Press **R** to release your gravity lock.","",
    "Each district contains one seven-room vault, one optional storm belfry and a separate hunt. The sixteen vaults share a graph. Their room positions, answers, deductions and presentation vary. Belfries are smaller puzzles, with an ordinary stair and a temporary storm route. Their location and bell order come from the campaign seed. Wrong notes reset the sequence. A solved chest grants six timber and four ore once per traveller.",
    "","![A wall landing and the next note](art/sideways.png)","",
    "| District | Hunt | Vault | Warden | Relic |","|---|---|---|---|---|"]
for t,v in zip(tales,sites):
    out.append(f'| {t["place"]} | {t["hunt"]} | {v["name"]} | {v["warden"]} | {v["relic"]} |')
out+=["","## Field specimens","",
    "The Unity capture shows one morph per species. Columns show ten anatomical families. Rows show six secondary attack types. Primary and secondary effects alternate. Three visual variations per species give 180 model layouts. The shared families are visible in the plate.",
    "","![Sixty Unity specimens](art/specimens.png)","",
    "| Species | Family | Attack pair | Speed | Reach |","|---|---|---|---:|---:|"]
for r in roles:
    out.append(f'| {r["name"]} | {r["id"].split(".")[1]} | {r["attacks"]} | {r["speed"]:.2f} | {r["reach"]} |')
book=root/"Docs/Fieldbook.md"
content="\n".join(out)+"\n"
if "--check" in sys.argv:
    if content!=book.read_text():sys.exit("Regenerate Docs/Fieldbook.md")
else:book.write_text(content)
print("14 weapons, 3 spellbooks, 16 vaults, 60 attack pairs")
