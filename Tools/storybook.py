"""Print the internal story reference from exactly the records used by the game."""
from pathlib import Path
import json

root = Path(__file__).resolve().parents[1]
book = json.loads((root / 'Assets/Resources/Chronicle.json').read_text())
lines = ["""# Asterfall | The seventh minute

This reference contains spoilers for both acts and all endings.

## What the islanders got wrong

Every child on the islands knows that the capital fell because its people became too proud to live on the ground. Every child can also tell you the exact weight of a loaf of bread. Only the second piece of knowledge has anything to do with the disaster.

The capital bought its altitude with grain. The court took a fistful from each household and used the ration wheels to keep the weight evenly distributed across the anchor network. Households were counted by their kitchen scales. Behind the palace doors, an empty table and a dead family were indistinguishable.

The discovery that changed everything happened at a theatre. A stagehand counterweighted a falling actress. The actress landed safely. A second pair of footprints continued across the boards, repeating the last seconds before the catch. An anchor could hold a moment as readily as a weight.

The court started offering longer summers. The buyer received one hour of sunlight. Somewhere in the northern prison, an hour of somebody's sentence disappeared from the public ledger. The prisoner still lived it. Repeated visits made a young machinist an old man in the eyes of his brother.

## Seven minutes below

A fleet captain ordered the severing of the tow that held six hospital barges. Cutting the line put the barges through the capital's clock. Six ships disappeared and the weight registered by the whole network changed in one breath. Every anchor tried to catch the falling city at once.

The guardian was built to buy seven minutes. The scribe Lio put a hand across the last mark of the dial. Above the clouds, an extra sunrise appeared. People were still out on the broken piers. Surely it was worth doing once more.

Seven hundred years of extra mornings passed on the islands. Beneath them a sound barely moved through the clapper of a brass bell. The people above learned that the guardian was destroying their homes. They were right about the damage. They had forgotten who kept asking it for time.

## How to read the evidence

Meral hears a child on a pier that no longer exists on her maps. The surgeon counts an extra diver. A prisoner receives visits from one man at different ages. The eclipse painter sees fingers in the sun. Each witness observes a different consequence of the same exchange.

The guardian's death releases the accumulated weight. The first act determines who can catch it. The second asks who must carry it afterward.

## Rules that determine the return

Rules apply in order. Killing a character after helping them preserves both facts. The first matching rule wins at the instant the guardian falls. Later decisions never change the first-act recap.
"""]
for n,age in enumerate(book['ages'],1):
    lines.append(f"{n}. **{age['condition']}** — {age['name']}. {age['intro']}")
for i,t in enumerate(book['tales']):
    if i in (0,8):
        lines.append('## ' + ('The Windward Isles' if i==0 else 'The returned city'))
    other=book['tales'][i^8]
    seq=' → '.join(('I','II','III')[x] for x in t['sequence'])
    lines.extend([f"### {i+1}. {t['place']}",f"**{t['npc']}, {t['title']}**", t['history'],f"> {t['plea']}",
      f"Recover the {t['record']}. The shrines follow {seq}. The current pulls {t['wind'].lower()}. The optional hunt is **{t['hunt']}**.",
      f"**Evidence.** {t['proof']}",f"**If helped.** {t['thanks']} {t['buff']}.",f"**Coffer clue.** {t['secret']}",f"**If betrayed.** {t['betrayed']}"])
    for condition,reaction in zip(('was helped','was betrayed','died'),t['echo']):
        lines.append(f"**If {other['npc']} {condition}.** {reaction}")
lines.append('## The ten settlements of the debt')
for i,a in enumerate(book['ages']):
    lines.extend([f"### {a['name']}",a['intro']])
    for j,f in enumerate(a['fates']):
        lines.extend([f"#### {i*2+j+1}. {f['name']}",f['order']+'. '+f['price'],f['story'],f"**During continued exploration** — {f['effect']}."])
(root/'Story.md').write_text('\n\n'.join(lines)+'\n')
