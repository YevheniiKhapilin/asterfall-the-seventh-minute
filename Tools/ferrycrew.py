"""Two local players, one transport reconnect, one set of supplies. Uses the QA namespace."""
import subprocess
import time
import sys
from pathlib import Path

root = Path(__file__).resolve().parents[1]
exe = root / "Builds/QA/Asterfall.app/Contents/MacOS/Asterfall"
runs = []

def launch(role):
    log = root / "Logs" / f"ferry-{phase}-{role}.log"
    log.unlink(missing_ok=True)
    args = [str(exe), "-batchmode", "-nographics", "-aster-probe", "-ferry-crew", "-cut", phase,
            "-crewHost" if role == "host" else "-crewGuest", "-logFile", str(log)]
    if role == "return":
        args.append("-rejoin")
    proc = subprocess.Popen(args, cwd=root, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    runs.append(proc)
    return proc, log

def verify(pair):
    proc, log = pair
    status = proc.wait(timeout=55)
    data = log.read_text(errors="replace")
    if status or "FERRY CREW COMPLETE" not in data or "Exception:" in data or "FAILED " in data:
        raise SystemExit(f"Inspect {log}")
    print(log.name, data.count("PASS "), "passed")

if __name__ == "__main__":
    try:
        for phase in sys.argv[1:] or ("normal", "pull", "before", "accepted"):
            host = launch("host")
            time.sleep(1.3)
            verify(launch("client"))
            time.sleep(1.5)
            verify(launch("return"))
            verify(host)
    finally:
        for proc in runs:
            if proc.poll() is None:
                proc.terminate()
                proc.wait(timeout=8)
