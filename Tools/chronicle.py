"""Compile the authored world and verify the quest table. Run with Python 3.9+."""
from pathlib import Path
import json
import random
import sys

# Place, witness, trade, hunt, record, request, first-hand evidence, delivery, betrayal, vault clue, history
source = """Saltwind Quay|Meral|blind surveyor|Keel Widow|brass sounding chart|Count the gaps between the bells. Three here. Four below. Someone moved a pier while my daughter was on it. Bring me the chart.|The vanished pier is moored to a city that hasn't fallen yet.|I can hear her knocking through the brass. Carry my boots. They know the edge before you do.|You sold the fleet a road to my little girl.|Look beneath the orange pennant, behind the left arch.|The Nine Piers were cut from one tree. Even separated by centuries, they creak in unison.
The Violet Kilns|Orren|porcelain surgeon|Glaze Eater|clay lungs|I made breathing vessels for eight divers. Nine came back. Find the spare lungs before I have to count again.|Initials under the glaze belong to a patient born tomorrow.|That ridiculous little whistle means they work. Take a pair.|The admiral pays more for bodies than I do for lives.|A banner hangs at the right edge. Walk around its wall.|The kiln fired in reverse on the night the sky broke. The last thing out was wet clay in the shape of a man.
Crown of Reeds|Tavi|former palace cook|Seed Baron|ration wheel|Those gold rings measure grain, not time. If I can turn the wheel I can open the winter stores.|The royal pantry holds seed stock for the whole archipelago.|Eat. Politics comes after soup. The lift in your step is saffron.|Now the fleet gets bread and we get to smell it.|The left banner marks a pantry behind the stone.|A levy of one fistful per family fed the original gravity engine. Hunger kept the capital airborne.
Lantern Ossuary|Ilye|mourning singer|Bell Without a Tongue|tin lullaby|We bury a song for each sailor. My father's been singing his from the ground. Please bring the cylinder.|The voice counts anchor pulses under the melody.|A work song! He was telling us how to land. Keep the beat with your hands.|You made a marching song of my father.|Slip behind the wall on the right, under the cloth.|The earliest anchors were tuned by ear. A false note could put a ship through a roof.
Glasswater Steps|Bram|retired mutineer|Mirror Hound|captain's pardon|They promised a clean slate to whoever cut the tow. I cut it. Tell me whose name is on the pardon.|There is no signature. Only the seal of the ship that went down.|Good. No absolution then. I'll pay the debt with my bow arm.|They can make a saint of me now. That's worse.|The left flag above the narrow ledge is mine.|The capital survived its first plunge by severing six hospital barges. Nobody rang the alarm.
Orchard of Nails|Sena|keeper of iron bees|Black Pollinator|magnet hive|My swarm started building a staircase at dawn. Find the queen's compass. She never wastes iron.|The needle points sideways toward a street beneath the orchard.|She remembers home. Watch the way the swarm braces before a blow.|The fleet will teach her to find blood instead.|The right pennant hides a beekeeper's shelf.|Iron fruit was once cheap ballast. A single pip can pull a rooftop free in a storm.
Northbound Prison|Ulan|gaoler on parole|The Last Lock|visitor ledger|I locked myself in after the riot. The book will tell you who came to let me out.|Every visitor signed the same name at different ages.|All those years, my brother kept trying. Give me your hands. There's a faster way out of a knot.|Now they'll know which of us to put back inside.|Circle behind the arch on the left.|Time spent in the cells was sold to wealthy citizens as extra summers.
The Hollow Lens|Pell|eclipse painter|Starved Sun|blue negative|I painted the eclipse in ochre. It dried blue. Fetch the plate before the priests burn it.|A figure in the sun is holding the city still with both hands.|The guardian has been taking the weight for us. You'll need to move quickly when it lets go.|They'll crop out the hands and call it a weapon.|On the right is a banner that never casts a shadow.|The guardian was built to hold a falling city for seven minutes. The islands above have endured seven centuries.
Second Harbour|Ada|ferryman's daughter|Ferryman of Silt|pier bell|My mother taps on the mooring every night. This bell is how I answer. Will you retrieve it?|A familiar brass pattern is worn into the clapper.|Three gaps, then four. She taught me that. Take the ballast stitched into my coat.|They can keep the bell. I still have my fists.|The left landing hides a little brass box.|A child on the Ninth Pier experienced the seven lost centuries as the length of one breath.
Rain Archive|Venn|keeper of weather|Flood Notary|storm writ|A storm needs a permit here. Laugh when you're dry. I need the original so I can cancel it.|The permit orders rain until the last fire in the foundry goes out.|A dry page. I'd forgotten the sound. I'll seal your coat too.|The navy will renew it for another hundred years.|My seal is behind the right flag.|Rain falls toward the district with the highest debt. The poor built their homes upside down.
Inverted Theatre|Nima|stunt double|False Hero|lead slippers|Someone plays me every night. I'm tired of apologising for her. Retrieve the shoes she uses to stay down.|The other Nima is a rehearsal echo trapped between two steps.|Now I can teach her the exit. Here's how to land without making a sound.|The officers always did like the matinee.|Take the left wing behind the backdrop.|A stage rope taught the first engineer that anchors could hold moments as well as mass.
Vault of Tides|Cor|deaf locksmith|Coffer Saint|bone combination|I feel five tumblers in that vault. The drawing shows four. Bring the original key.|The fifth tumbler is a pulse sensor. The vault was a shelter.|Hold out your wrist. Feel that? That's the rhythm the lock wants.|You handed over the only door on this street that opens inward.|The right-hand cloth marks a false wall.|No soldier could enter the old shelters with a racing heart. Children learned to sing them calm.
Ninefold Barracks|Rook|deserter|Red Standard|orders in wax|I turned my squad back at the gates. They say we were meant to shoot. Read the orders for me.|The orders were to carry the wounded. Someone changed the signal.|Then we can still do our duty. Here, sight along the notch.|You gave the signalman time to melt the evidence.|Behind the left pennant. I buried my kit there.|Every rifle in the old guard doubled as a line thrower for rescue work.
Ember Hospice|Esi|last night nurse|The Fever|cooling coil|The beds float when the fever spikes. Pull the coil from the old ward. Don't wake the sleepers.|The copper is stamped with the names of the lost barges.|So they made it here. Give me your arm. This will sting once.|Another cold night for the fleet. Another hot one for us.|Behind the right buttress is a medicine case.|The missing hospital ships fell through the city clock. Its patients have yet to age a day.
Axle of Winter|Daro|apprentice machinist|Snow Winder|thaw crank|I can stop the snow or I can start the mill. Bring the crank. Maybe there's a setting between the two.|The crank splits into two handles polished by different hands.|Of course it takes two. Come here, I'll fit a spring to your hook.|The fleet will run the mill until it grinds ice.|Look left, behind the old flag.|In winter, paired workers traded weight so one could walk the ceiling to oil the gears.
Choir of Seconds|Lio|guardian's scribe|The Unwritten|seventh minute|I promised to wake it after seven minutes. Find the last minute. I need to know why I didn't.|The minute was stolen to give the islands one last sunrise. Then another.|I thought I saved them. Perhaps I did, once. Let me teach you to let go.|The admiral wants one more sunrise too. They all do.|Behind the right banner. No clocks in there.|Every sunrise on the islands cost the city another fraction of a second. The guardian was the only one awake to count."""
colors="50CED0 B184FF E9B958 DA759D 6FAFFF A0DA79 E18E56 86ACEC".split()
buffs=['Ballast • +25 health','Stormskin • slower exposure','Springheel • higher jumps','Resonance • stronger gravity','Farsight • stronger shots','Brace • reduced harm','Quickline • faster grapple','Slipstream • faster sprint']
keys='place npc title hunt record plea proof thanks betrayed secret history'.split()
tales=[]
for i,row in enumerate(source.splitlines()):
    fields=row.split('|')
    assert len(fields)==len(keys)
    t=dict(zip(keys,fields))
    seq=list(range(3))
    random.Random(710+i).shuffle(seq)
    t.update(color=colors[i%8],sequence=seq,buff=buffs[i%8],wind=['East','West','Up','Down'][i%4])
    tales.append(t)

worlds=[
('The Shatter','Three deaths','Too few hands held the moorings. The docks split into a thousand islands. Gravity surges sideways.','FF9563',
 ('Thread the Sky','Bind the three broken piers','The last cable sings. Boats tie up at houses that used to be a day apart.','Stronger jumps'),
 ('Last Ferry','Evacuate the three stranded wards','The empty bells keep ringing behind you. Ahead, a flotilla chooses the open sky.','Faster gliding')),
('The Admiralty','Two betrayals','The fleet knew where the streets would land. War banners cover every tower. Patrols fire faster.','ED6872',
 ('Iron Regent','Claim three signal towers','Your orders end the blockade. Tomorrow, a child will ask who elected you.','Stronger shots'),
 ('No More Flags','Dismantle three siege guns','The guns become bridges. Nobody salutes when you come home.','Enemy volleys slow')),
('The Commons','Three promises kept','Neighbours caught the piers before impact. Refuge fires burn through the storm.','77E1AB',
 ('Common Ground','Join the three ward circuits','When one roof shivers, every roof bears the weight. You are offered a room above the bakery.','Health regenerates'),
 ('Small Republics','Give three wards independent anchors','The council dissolves itself. Five new songs disagree about who saved the city.','Longer gravity reach')),
('The Foundries','Two optional hunts','The broken sentinels leaked heat into the furnaces. Forges wake and the air burns.','FFAD55',
 ('First Shift','Restart the three dormant machines','The machines ask for wages. The first is paid in a name of its own.','Temperate metal amplifies attacks'),
 ('Cold Stars','Vent the three furnaces','For the first time in seven centuries, stars outshine the windows.','Storm immunity')),
('The Afterimage','No dominant faction','Two versions of each street occupy one instant. The pull of the city pulses with the clock.','9EABFF',
 ('One Tomorrow','Close the three echo gates','The second set of footsteps fades. Tomorrow is empty. You can put anything in it.','Reduced ability cooldowns'),
 ('Return the Minute','Rewind three public clocks','The drowned sailors step onto the quay. Nobody has the heart to tell them how long it has been.','Increased maximum health'))]
ages=[]
for name,condition,intro,color,*ends in worlds:
    ages.append(dict(name=name,condition=condition,intro=intro,color=color,
                     fates=[dict(zip(('name','order','story','effect'),e)) for e in ends]))
# Every ending pays the same physical debt. The visible record comes before the choice.
costs = [
("The orchard's iron roots can stitch a broken pier to its last recorded position. The record includes all the weight that stood on it. Even the dead.", "At dawn, a table rolls across the empty pier. At noon a chair sinks under the weight of someone who never came home. The bridges hold because every missing person is still, in the strict language of the anchors, standing at work. Families learn to find their dead with a carpenter's level. On the sixth day a chair moves of its own accord."),
("The boats can shed their weight by giving each passenger's place of birth to the sea. The ink disappears from every map. Memory survives.", "For forty days the ferries pass the same lighthouse. Its keeper waves each time. Nobody can show him where he lives. The evacuees begin mapping one another instead. A bakery is three aunts east of a man who knows how to whistle. The new atlas is useless alone. That is why the fleet can never invade."),
("The fleet controls gravity by broadcasting a single reference direction. Its orders need a living reference. You could volunteer.", "You sleep sitting up. The first time you lay down, a cup fell sideways in a hospital thirty miles away. Six weeks later, the city holds an election. The winner's only duty is to turn you gently in your sleep, one degree an hour, so that the rain reaches the northern farms."),
("Rook's orders describe a rescue line inside each rifle. Reverse the siege guns to give every citizen the power to move a building.", "The first house to leave the capital belongs to a woman who has never paid rent on time. She takes the stairs with her. Within a year whole streets are following migrating birds. Historians call this the end of the fleet. Its last admiral calls it the first navy large enough to hold everyone."),
("The ration wheel can distribute strain as precisely as grain. One circuit means nobody falls alone. It also makes every private weight measurable.", "At supper, spoons all over the city dip at once. Somewhere a baby has been born. Every kitchen knows its weight before the mother does. The council proposes curtains for the scales. On the coldest night, someone quietly takes the weight of a hospital onto their own shoulders. By breakfast, everybody knows who."),
("The ward clocks can hold independent local directions. They will lose the common second that lets people agree on when an event happened.", "The first treaty takes nine minutes to sign in the east and two winters in the west. Lovers invent a calendar based on meetings. Courts accept only crimes whose witnesses have stood on the same stone. The old prison becomes a school where children learn to cross a street without outliving their parents."),
("A kiln can forge a new anchor from the work stored in an old one. The visitor ledger proves the stored work includes years taken from prisoners.", "The machines ask for names. They pronounce each one in the voice of a visitor at the prison gate. You grant the furnaces one day off in seven. On the first quiet morning a man walks out of a cold chimney, holding a prison number that was retired before your grandmother was born."),
("Opening the cooling coils gives back the stolen winters. Every object shaped by their heat will gradually remember its earlier form.", "The first sword opens into a line of nails. The next morning a porcelain lung sprouts reeds. For six months the hospice keeps a potter at every bedside. When a bell dissolves into unworked bronze, its final note travels down through the soil and six ships answer."),
("A rehearsal echo can live only as long as someone repeats its first action. Close the gates and all unfinished gestures must end.", "For an hour the theatre is full of people completing small actions. A shoelace tied. A letter folded. A hand finally withdrawn from a hot stove. The last to leave is the guardian, no larger than a child. It shuts the door softly. When the audience rises, one seat is still warm."),
("The seventh minute was divided among seven centuries of island sunrises. Restoring it saves the barges. It also collects one dawn from every living witness.", "The sailors walk ashore with hot tea in their cups. Nobody above sees the sun rise again. Each day starts a few minutes late, with light already on the walls. People take turns staying up to catch the missing dawn. Years later, a diver finds all of them burning under the sea.")
]
for i,(price,story) in enumerate(costs):
    ending=ages[i//2]['fates'][i%2]
    ending.update(price=price,story=story)


# The paired records provide evidence for one another across the break in time.
bonds = [
("Ada", "My girl came home. She is seven minutes older. I've had time to learn her name in nine languages.", "I put her voice into the bell, hoping someone would find it before the fleet.", "One tap from below. Then nothing. I know what an empty pier sounds like."),
("Venn", "He stopped the rain for my patients. Now I count nine breaths and I can sleep.", "He sold the rain. The lungs have to stay in the kiln.", "He always said it was a temporary job. Who tells a cloud to stop now?"),
("Nima", "She took my orchard key on stage. Now every hungry child knows the trick.", "Her double performs at the captain's table. The servants are learning the lines.", "The theatre is empty. We'll grow potatoes in the pit."),
("Cor", "The melody opened his shelter. My father knew the combination after all.", "Cor lost the key. We can still teach the children the tune.", "I will hum for him until the last shelter opens."),
("Rook", "He read the real orders aloud. That's more of a pardon than I deserve.", "They buried the orders twice. We'll have to go on remembering.", "Another name to add to the list on the quay."),
("Esi", "She found a way to guide a swarm through an artery without a single sting.", "Sold the cooling coil? Then I'll send the bees with ice.", "A nurse's work has no end. The hive has taken over her rounds."),
("Daro", "That crank has two hands because we used to work it together. He was my brother before he was your machinist.", "He knows what it means to work through winter, and now the fleet does too.", "The book is closed. I was still trying to find him in it."),
("Lio", "He confessed what he took. Now the blue on my canvas has begun to move.", "He gave the navy the last minute. Watch the hour hand on their flags.", "There is a small blue fingerprint where the sun should be."),
("Meral", "She drew the sound of the knocking on your chart. You can read it with your fingers. Those four marks mean home.", "Those uniforms outside. They knew our private knock. Was that your doing?", "I waited for a fifth knock for years. Then I understood why you wouldn't look at me."),
("Orren", "The surgeon kept the spare lungs? Good. I wasn't due to be born until next week.", "I have to buy back my first breath from the fleet.", "They say he died. Then how is it I can breathe?"),
("Tavi", "I know his saffron by smell. You fed the understudy. Nobody ever feeds the understudy.", "The fleet buys every seat and eats the food that used to be ours.", "There is no cook for the cast. I kept his place at the table."),
("Ilye", "I felt her father's song in the key. So that's how you knew.", "The fleet can march through any locked door if it keeps that beat.", "Nobody remembers her tune. A child in the vault is trying to invent it again."),
("Bram", "There were six barges, but only one rope. Your captain couldn't have chosen which boats to save.", "The fleet put his face on a medal. I put mine on a wanted poster.", "You killed the man who cut the tow. Those ships were already sinking."),
("Sena", "The queen followed the coil home. A hundred little compasses, all pointing to my patients.", "I heard the swarm in the armoury. Please don't let it learn our names.", "Her bees come every evening, waiting for someone to tell them to go home."),
("Ulan", "He counted my visits? I thought they erased those. Tell my brother the mill still needs two hands.", "The fleet took the names of everyone who visited. It will take me too.", "They let me see him once each year. Now I have all the hours I wanted."),
("Pell", "He caught my hand in the eclipse. I was the one who covered the dial.", "They erased my hand from the plate. If you kept the frame, turn it over.", "I thought killing the witness would stop the eclipse. It hasn't.")
]
assert all(tales[i^8]['npc']==b[0] for i,b in enumerate(bonds))
for t,(_,a,b,c) in zip(tales,bonds):
    t['echo']=[a,b,c]


assert len(tales)==16 and len({t['hunt'] for t in tales})==16
assert len({f['name'] for a in ages for f in a['fates']})==10
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Chronicle.json'
data=json.dumps(dict(tales=tales,ages=ages),ensure_ascii=False,indent=2)+'\n'
if '--check' in sys.argv:
    if data!=out.read_text(): sys.exit('Stale chronicle. Run python3 Tools/chronicle.py')
else: out.write_text(data)
print('16 districts, 16 witness accounts, 16 hunts, 5 returns, 10 endings')
