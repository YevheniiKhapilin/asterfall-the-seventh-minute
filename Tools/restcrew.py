"""Launch disposable loopback crews against one local QA build, one size at a time."""
from pathlib import Path
import subprocess
import time

root = Path(__file__).resolve().parents[1]
exe = root / "Builds/QA/Asterfall.app/Contents/MacOS/Asterfall"


def crew(size):
    runs = []
    try:
        for i in range(size):
            log = root / "Logs" / f"night-{size}-{i}.log"
            log.unlink(missing_ok=True)
            args = [str(exe), "-batchmode", "-nographics", "-aster-probe", "-sleep-crew", str(size),
                    "-crewHost" if not i else "-crewGuest", "-logFile", str(log)]
            runs.append((subprocess.Popen(args, cwd=root, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT), log))
            time.sleep(1.0 if i == 0 else .5)
        for player, log in runs:
            result = player.wait(timeout=65)
            data = log.read_text(errors="replace")
            for line in data.splitlines():
                if line.startswith(("PROBE bed", "FAILED ", "CREW REST")):
                    print(log.name, line)
            if result or "Exception:" in data or "FAILED " in data or f"CREW REST COMPLETE {size}" not in data:
                raise SystemExit(f"Rest failed. See {log.name}")
    finally:
        for player, _ in runs:
            if player.poll() is None:
                player.terminate()
                player.wait(timeout=8)


if __name__ == "__main__":
    for members in (2, 3, 4):
        crew(members)
