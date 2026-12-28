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
    "## Read the dial","",
    "Red measures vitality. The gold plates absorb damage first and repair at five points per second after six seconds without a hit. Unarmored travellers start with empty plates. The violet dial measures gravitational stability. The three stones along its rim show occupied relic sockets.",
    "",
    "Blue measures mana. The marks indicate the cost of the selected spellbook, including discounts. A book cannot fire without enough mana. Mana starts at 84, grows by four per level and recovers at ten per second after a 1.2 second pause. Gravity powers use stability.",
    "",
    "## A route through the equipment","",
    "1. Take a pine down with three presses of **E** and craft the Juniper bow. Two recovered anchors award the Book of Soundings even if you have lost the witnesses.",
    "2. **B → Relics** lets you keep up to three different effects active. Try The Negative Sun with The Summer Drop and a Riveted compass for cheaper spells, more mana and extra armor. Craft the compass with two timber and four ore. Witnesses award Covenant thread after five returned records.",
    "3. Each 60 XP raises your level up to 12. Earn 20 per anchor, 24 per record returned, 24 per hunt, 12 per belfry chest, 60 per vault relic and 10 per forge rank. Nearby ordinary enemy defeats give four shared XP up to 720 combat XP. Defeating the guardian grants the Keeper’s heart and 90 XP.",
    "4. A relic obtained early stays in the collection. Its level requirement applies when socketing it. High-level vaults are accessible on foot as soon as their district is open.",
    "5. A boss can take damage from any tier. Each tier below its rating multiplies primary weapon damage by 0.64. A basic knife deals 18 per direct hit to the tier-three guardian before bonuses. A tier-three Orbit sickle deals 55. The secondary rifle, gravity and physical impacts follow separate damage rules.",
    "",
    "![Relic detail and three filled sockets](art/relics.png)","",
    "## Weapons","",
    "The table gives base values before tier multipliers, resistances, ranks and relic bonuses. Left click uses the equipped design. Right click fires the service rifle outside construction.","",
    "| Weapon | Tier | Level | Base hit | Mana | Source |",
    "|---|---:|---:|---:|---:|---|"]
for a in arms:
    src=a["source"]
    if src=="craft":
        src="Craft with "+str(a["wood"])+" timber"
        if a["ore"]:src+=" and "+str(a["ore"])+" ore"
        if a["relics"]:src+=" after "+str(a["relics"])+" vault relics"
    out.append(f'| {a["name"]} | {a["tier"]} | {a["level"]} | {a["damage"]} | {a["mana"]} | {src} |')
out+=["","## Vaults and storm belfries","",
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
