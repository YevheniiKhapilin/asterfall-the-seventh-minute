"""Run the instrumented Unity player in a window and keep the raw captures under Logs."""
from pathlib import Path
import re
import shutil
import subprocess
import struct
import sys

root=Path(__file__).resolve().parents[1]
exe=root/"Builds/QA/Asterfall.app/Contents/MacOS/Asterfall"
runs={"frame-test":("FRAME CHECK COMPLETE",("toll","return")),
      "gravity-art":("GRAVITY ART COMPLETE",("scale-close","scale-side","scale-road","scale","rail","gangway")),
      "home-art":("HOME ART COMPLETE",("lantern-ash","ward-house","ward-return","bed-guide","ward-quilt","rest")),
      "wild-art":("WILD ART COMPLETE",("hare","heron","camp-guide","campfire","sheltered","kitchen"))}

def capture(width,height,probe):
    size=f"{width}x{height}"
    folder=root/"Logs"/"Frames"/size
    folder.mkdir(exist_ok=True,parents=True)
    log=folder/(probe+".log")
    log.unlink(missing_ok=True)
    args=[str(exe),"-aster-probe","-screen-width",str(width),"-screen-height",str(height),
          "-screen-fullscreen","0","-"+probe,"-logFile",str(log)]
    result=subprocess.run(args,cwd=root,stdout=subprocess.DEVNULL,stderr=subprocess.STDOUT,timeout=80)
    text=log.read_text(errors="replace")
    finish,labels=runs[probe]
    output=re.search(r"^PROBE DIR (.+)$",text,re.M)
    if result.returncode or not output or f"{finish} {size}" not in text or re.search(r"Exception:|Shader error|Rendering stopped|FAILED |only with the built-in renderer",text):
        raise SystemExit(f"Inspect {log}")
    if probe=="frame-test":
        rows=re.findall(r"^FRAME cap .+$",text,re.M)
        if len(rows)!=3:
            raise SystemExit(f"Missing timing samples in {log}")
        for row in rows:
            print(size,row)
    if probe=="gravity-art":
        rows=re.findall(r"^TURN cap .+$",text,re.M)
        if len(rows)!=6 or len({r.split(" / tick 15 ")[1] for r in rows})!=1:
            raise SystemExit(f"Gravity changed between caps in {log}")
        for row in rows:
            print(size,row)
    for label in labels:
        photo=Path(output.group(1).strip())/(label+".png")
        with photo.open("rb") as f:
            dimensions=struct.unpack(">II",f.read(24)[16:])
        if dimensions!=(width,height) or f"PROBE {label} /" not in text:
            raise SystemExit(f"Bad capture {photo}")
        shutil.copyfile(photo,folder/photo.name)
    print(size,probe,len(labels),"screenshots")

if __name__=="__main__":
    sizes=[(1280,800),(1920,1080)]
    if "--matrix" in sys.argv:
        sizes.extend([(1280,720),(2560,1440),(3840,2160),(2560,1080)])
    for w,h in sizes:
        for name in runs:
            if (w,h) in sizes[:2] or name in ("gravity-art","home-art"):
                capture(w,h,name)
