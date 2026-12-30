"""Run isolated Mac probes. Fail on timeouts, missing sentinels or regressions."""
from pathlib import Path
import re
import subprocess
import sys

root=Path(__file__).resolve().parents[1]
exe=root/"Builds/QA/Asterfall.app/Contents/MacOS/Asterfall"
def run(name, minimum):
    log=root/"Logs"/("verify-"+name+".log")
    log.parent.mkdir(exist_ok=True)
    if log.exists(): log.unlink()
    proc=subprocess.run([str(exe),"-batchmode","-nographics","-aster-probe","-"+name,
                         "-logFile",str(log)],cwd=root,timeout=240,stdout=subprocess.DEVNULL,
                        stderr=subprocess.STDOUT)
    content=log.read_text(errors="replace") if log.exists() else ""
    audit=name=="audit-run"
    count=len(re.findall(r"^"+("AUDIT OK " if audit else "PASS "),content,re.M))
    errors=re.findall(r"^.*(?:AUDIT BUG|FAILED |Exception:|Shader error).*",content,re.M)
    suite="RUNTIME" if name=="quest-test" else name.split("-")[0].upper()
    end=f"AUDIT COMPLETE {count} checks 0 failed" if audit else f"{suite} CHECK COMPLETE"
    passed=proc.returncode==0 and end in content and count>=minimum and not errors
    print(name,count,"PASS" if passed else "FAIL",log.name)
    if not passed:
        print(*errors,sep="\n")
    return passed

if __name__=="__main__":
    if not exe.exists(): sys.exit("Run Tools/build.sh QA first.")
    results=[run("audit-run",293),run("quest-test",87),run("toll-test",26),
             run("wild-test",33),run("home-test",180),run("gravity-test",65),run("ward-test",7),run("feel-test",27),run("clock-test",7)]
    sys.exit(0 if all(results) else 1)
