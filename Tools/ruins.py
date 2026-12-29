"""Generate paired sky-vault histories and validate camp IDs before the build."""
from pathlib import Path
import json, sys

rows="""Salt Office|The Unspent Breath|The Toll Diver|Gull Kite Tern|Meral stamped a receipt for air before Ada drew her first breath.
Cinder Bank|The Borrowed Coal|The Soot Clerk|Ash Clay Flue|The kiln workers paid for a winter by burning a summer they had yet to live.
Dry Sluice|The Brass Seed|The Reed Wife|Oat Rye Spelt|A ration scale recorded the weight of an unborn harvest.
Crypt of Wicks|The Unlit Note|The Blind Usher|Wax Wick Oil|Each lamp was extinguished a beat before its keeper heard the bell.
House of Tow|The Sixth Knot|The Cable Saint|Bow Keel Mast|Five ropes were returned to the fleet. Only the sixth still carried a load.
Apiary of Glass|The Compass Thorn|The Copper Swarm|Comb Drone Queen|A bee can find a flower after a century if the flower is still opening.
The Visitors Stair|The Double Stamp|The Grey Warder|Cell Gate Yard|One brother signed twice in two inks. The clerk swore the pen never left the desk.
Solar Annex|The Negative Sun|The Pale Lens|Red Blue Gold|Pell made an exposure long enough to show a hand across the sun.
Bellmouth Pier|The Weight of Air|The Breathing Bell|Stern Hull Oar|Ada weighed the air in her lungs. It matched an entry in her mother's book.
The Cistern Court|The Summer Drop|The Drought Bailiff|Rain Snow Hail|The water in the vault is warm with the summer the kilns lost.
Flyloft of Bread|The Second Sole|The Empty Mask|Stage Wing Pit|There are two sets of footprints and only one ration on the table.
Lock of Voices|The Key of Salt|The Hushed Pilot|Bass Alto Treble|A father wrote the shelter key into a song so that no child could lose it.
Court of Six|The Medal Back|The False Captain|Flag Drum Sword|A single pin held the medal to the orders that should have condemned him.
The Wax Infirmary|The North Needle|The Fever Moth|Salve Gauze Ash|Every compass in the ward points to the same flower, seven centuries away.
Mill of Hours|The Prison Spring|The Old Twin|Wheel Yoke Axle|The spring uncoils once for every visit the prison forgot.
The Dial Behind|The Seventh Finger|The Last Clerk|Dawn Noon Dusk|A hand did hold the dial. Six others held the hand.""".splitlines()
sites=[]
for i,row in enumerate(rows):
    name,relic,warden,marks,text=row.split('|')
    sites.append(dict(id='vault.'+name.lower().replace(' ','.'),name=name,relic=relic,warden=warden,marks=marks.split(),inscription=text))
assert len(sites)==16
for key in ('id','name','relic','warden'):
    assert len({site[key] for site in sites})==16
assert all(len(set(s['marks']))==3 for s in sites)
root=Path(__file__).resolve().parents[1]/'Assets/Resources'
items=json.loads((root/'Recipes.json').read_text())['recipes']
assert [r['id'] for r in items]==['forage','water','eat','fire','shelter','garden','crop','stew','bulb','roast','parcel','cake']
assert all(r.get(k,0)>=0 for r in items for k in ('wood','ore','fruit','soil','caps','bulbs','cakes'))
out=root/'Ruins.json'
data=json.dumps(dict(sites=sites),ensure_ascii=False,indent=2)+'\n'
if '--check' in sys.argv:
    if data!=out.read_text():sys.exit('Regenerate Ruins.json with python3 Tools/ruins.py')
else:out.write_text(data)
print('16 relics, 16 vaults, 12 camp actions')
