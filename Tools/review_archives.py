"""Check playtest archives locally. Never uploads files or suppresses arbitrary findings."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import tempfile
import zipfile

def verify(folder, unity):
    blocked=[]
    home=str(Path.home())
    markers=[home.encode(codec) for codec in ("utf-8","utf-16le")]
    installed={p.read_bytes() for p in unity.rglob("machine.config")}
    with tempfile.TemporaryDirectory(prefix="aster-inspect-") as work:
        scratch=Path(work)
        sums={line.split()[1]:line.split()[0] for line in (folder/"SHA256SUMS").read_text().splitlines()}
        for name in ("Source","macOS","Windows","Linux"):
            file=folder/f"Asterfall-{name}.zip"
            if hashlib.sha256(file.read_bytes()).hexdigest()!=sums.get(file.name):
                raise ValueError(f"{name} checksum mismatch")
            with zipfile.ZipFile(file) as z:
                if z.testzip() is not None: raise ValueError(f"{name} ZIP failed")
                if name!="Source":
                    dlls=[path for path in z.namelist() if path.endswith("/Assembly-CSharp.dll")]
                    if len(dlls)!=1:
                        blocked.append(f"{name} has no unique gameplay assembly")
                    else:
                        gameplay=z.read(dlls[0])
                        for method in (b"Hands", b"Outfit", b"CameraStop", b"MakeDial", b"HitMissile", b"FindGear"):
                            if method not in gameplay:
                                blocked.append(f"{name} missing {method.decode()}")
                    if not {"README.md","Docs/Fieldbook.md","LICENSE","ASSETS.md"}.issubset(z.namelist()):
                        blocked.append(f"{name} lacks the guide or notices")
                for member in z.namelist():
                    if re.search(r"DoNotShip|(^|/)(Logs|obj|bin|\.git|\.local|Library|Temp)/|\.pdb$|\.DS_Store$",member):
                        blocked.append(f"{name}/{member} is a local artifact")
                    data=z.read(member)
                    if any(m in data for m in markers):
                        blocked.append(f"{name}/{member} contains a home path")
                    if member.endswith("/Assembly-CSharp.dll") and any(method in data for method in (b"AuditRun",b"LongClock",b"CheckMantles")):
                        blocked.append(f"{name}/{member} includes QA code")
                z.extractall(scratch/name)
        result=scratch/"findings.json"
        scan=subprocess.run(["gitleaks","dir","--no-banner","--redact","--report-format","json",
                             "--report-path",str(result),str(scratch)],capture_output=True)
        if scan.returncode not in (0,1) or not result.exists():
            raise RuntimeError("Archive secret scan did not complete")
        known=0
        findings=json.loads(result.read_text())
        if scan.returncode and not findings: raise RuntimeError("No details for scanner failure")
        for item in findings:
            path=Path(item["File"])
            if (item["RuleID"]=="generic-api-key" and path.name=="machine.config"
                    and path.read_bytes() in installed
                    and "<map Token=" in path.read_text().splitlines()[item["StartLine"]-1]):
                known+=1
                continue
            blocked.append(f"{item['RuleID']} in {path.name} at line {item['StartLine']}")
        print(f"{known} public key mappings verified against installed Mono configurations")
    if blocked:
        raise SystemExit("\n".join(blocked))
    print("All four checksums, archives, local-path and credential checks passed. Asset rights and release review remain separate.")

if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("folder",nargs="?",type=Path,default=Path("Releases"))
    parser.add_argument("--unity",type=Path,default=Path.home()/"Applications/Unity/6000.3.31f1")
    args=parser.parse_args()
    verify(args.folder,args.unity)
