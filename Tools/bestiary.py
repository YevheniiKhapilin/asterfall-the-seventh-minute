"""Compile the field guide. A family has a silhouette and an inherited attack.
Six castes change the second attack, pattern, approach and plumage.
"""
import json,sys
from pathlib import Path
lines="""Moth|A376C7|The lampkeepers fed them candle stubs. Now they follow the heat of a held breath.|Wick Mother,Paper Widow,Ember Wing,Bishop of Dust,Pearl Veil,Thirsting Lace
Hound|CE6944|Their collars still carry the names of prisoners they were sent to find.|Toll Hound,Moor Runner,Gallows Pup,Chain Eater,Black Biter,Foundling
Crab|CA8154|They moult inside the wrecks. A grown shell has six portholes.|Caulker,Tide Pincher,Harbour Tax,Red Clerk,Brass Knuckle,Bilge King
Raven|7891CA|They steal the brass hands of clocks. A nest can be heard ticking through a wall.|Quill Thief,Night Porter,Soot Witness,Knife Bill,Blue Herald,Carrion Judge
Stag|AE9350|A new tine grows each time a sunrise is repeated. The oldest cannot enter the forest.|Old Yew,Branch Captain,Rut Walker,Velvet Tithe,Bell Antler,King of Paths
Medusa|70B8AA|The drowned hospital lamps still pulse when someone calls for a nurse.|Drip Lantern,Bottle Nurse,Thread Bell,Glass Heart,Nettle Sister,Salt Vein
Mask|C5A276|The understudies wore these to take a fall. The masks remember the landing.|Stage Fright,Last Applause,Pit Singer,Painted Smile,Trapdoor,Second Face
Wasp|E3A931|They build combs of iron filings around the strongest local pull.|Forge Drone,Queen Guard,Burr Wasp,Coal Needle,Honey Blade,Weather Vane
Eel|9481CB|They swim through the space between a bell strike and its sound.|Clapper,Lead Ribbon,Reef Scribe,Choir Tail,Wire Maw,Knotted Tongue
Golem|8FA478|The clay is stamped with the number of people once fed by a single oven.|Flour Mill,Crust Giant,Clay Brother,Stone Cook,Pale Bailiff,Ration Guard"""
abilities=['wing fan','rush','pincer volley','leading shot','rising shock','inward tide','mirror step','needle burst','side current','falling weight']
castes=['seeking pair','ground sweep','siphon','repelling cry','side volley','gravity snare']
foes=[]
for i,row in enumerate(lines.splitlines()):
    family,color,lore,names=row.split('|')
    for j,name in enumerate(names.split(',')):
        foes.append(dict(id=f'foe.{family.lower()}.{j}',family=i,pattern=j,name=name,color=color,
                         lore=lore,attacks=abilities[i]+'  /  '+castes[j],speed=3.1+(i%4)*.45+j*.24,reach=[8,2,6,3,7,5][j]))
assert len(foes)==len({r['attacks'] for r in foes})==len({r['name'] for r in foes})==60
root=Path(__file__).resolve().parents[1]/'Assets/Resources'
out=root/'Bestiary.json'
data=json.dumps(dict(species=foes),ensure_ascii=False,indent=2)+'\n'
if '--check' in sys.argv:
    if data!=out.read_text():sys.exit('Regenerate Bestiary.json with python3 Tools/bestiary.py')
else: out.write_text(data)
print('60 field entries, 10 families, 6 attack castes')

