"""Exercise a host and three clients on the same Mac with disposable campaigns."""
import subprocess
from pathlib import Path
import time

root=Path(__file__).resolve().parents[1]
exe=root/"Builds/QA/Asterfall.app/Contents/MacOS/Asterfall"
runs=[]
try:
    for i in range(4):
        log=root/"Logs"/f"crew-{i}.log"
        log.unlink(missing_ok=True)
        args=[str(exe),"-batchmode","-nographics","-aster-probe","-crewHost" if not i else "-crewGuest","-logFile",str(log)]
        runs.append((subprocess.Popen(args,stdout=subprocess.DEVNULL,stderr=subprocess.STDOUT),log))
        time.sleep(1.0 if i==0 else .5)
    families=set()
    for player,log in runs:
        result=player.wait(timeout=65)
        data=log.read_text(errors="replace")
        for line in data.splitlines():
            if line.startswith(("PROBE sync","PROBE dressed","PROBE meals","PROBE split","PROBE party")):
                print(log.name,line)
            if line.startswith("PROBE meals"):
                families.add(line.split(" animals / ")[-1])
        if result or "/ 0 animals /" in data or "Exception:" in data or not all(k in data for k in ("PROBE sync 4 /","PROBE dressed 4 /","PROBE meals 4 /","PROBE split 4 /","PROBE party 4 /")):
            raise SystemExit(f"Party failed. See {log.name}")
    if len(families)!=1:
        raise SystemExit("Peers disagree on foraging families")
finally:
    for player,_ in runs:
        if player.poll() is None:player.terminate()
