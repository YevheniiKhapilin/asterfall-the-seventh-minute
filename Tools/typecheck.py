"""Audit authored glyphs in the packaged fonts and the common opaque UI pairs."""
from pathlib import Path
from fontTools.ttLib import TTFont

root=Path(__file__).resolve().parents[1]/"Assets"
glyphs={ord(c) for path in [*root.glob("Scripts/*.cs"),*root.glob("Resources/*.json")]
        for c in path.read_text() if c.isprintable()}
glyphs.update(map(ord,"ЇїЄєІіҐґЖжЙй"))
for name in ("SourceSans3-Regular","SourceSans3-Semibold","Alegreya-Bold"):
    font=TTFont(root/"Resources"/"Type"/(name+".ttf"))
    missing=glyphs.difference(font.getBestCmap())
    if missing:
        raise SystemExit(f"{name} missing {sorted(missing)}")
    print(name,font["name"].getDebugName(5),len(glyphs),"glyphs covered")

def luminance(rgb):
    def linear(channel):
        v=channel/255
        return v/12.92 if v<=.04045 else ((v+.055)/1.055)**2.4
    return sum(k*linear(v) for v,k in zip(bytes.fromhex(rgb),(.2126,.7152,.0722)))

def contrast(a,b):
    low,high=sorted([luminance(a),luminance(b)])
    return (high+.05)/(low+.05)

for bg,fgs in [("1F191B",("FFF0CD","DDD0B5","E5AA44","C49CEE","FF987F","81CFCB")),
               ("3F3330",("FFF0CD","DDD0B5")),("E5AA44",("1F191B",)),("E8D5A6",("1F191B",))]:
    for fg in fgs:
        ratio=contrast(bg,fg)
        if ratio<4.5:raise SystemExit(f"{bg} {fg} below 4.5")
        print(bg,fg,round(ratio,2))
