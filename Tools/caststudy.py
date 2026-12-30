"""Capture the same crew, lighting, equipment and camera poses for two Mac QA builds."""
from argparse import ArgumentParser
import shutil
import subprocess
import time
import re
import framecheck

labels = ("quay-cast", "brace", "release", "front", "rear", "profile", "quarter",
          "fold", "fan", "crouch", "rush", "face", "back", "coat0", "coat1", "coat2", "coat3", "outline160", "outline80", "outline40")

def study(run, road):
    framecheck.runs["cast-art"] = ("CAST STUDY COMPLETE", labels)
    for width, height in ((1280,720), (1920,1080)):
        size = f"{width}x{height}"
        src = framecheck.root / "Logs" / "Frames" / size
        dst = framecheck.root / "Logs" / "Cast" / run / size
        dst.mkdir(parents=True, exist_ok=True)
        for probe in (["cast-art", "gravity-art"] if road else ["cast-art"]):
            framecheck.capture(width, height, probe)
            shutil.copyfile(src/(probe+".log"), dst/(probe+".log"))
            for name in framecheck.runs[probe][1]:
                shutil.copyfile(src/(name+".png"), dst/(name+".png"))
        for line in (dst/"cast-art.log").read_text().splitlines():
            if line.startswith("CAST model"):
                print(line)

def causeway(run):
    dst = framecheck.root / "Logs" / "Cast" / run
    dst.mkdir(parents=True, exist_ok=True)
    log = dst / "causeway.log"
    log.unlink(missing_ok=True)
    peak = 0
    start = time.monotonic()
    with subprocess.Popen([str(framecheck.exe), "-aster-probe", "-cast-run", "-screen-width", "1920",
                           "-screen-height", "1080", "-screen-fullscreen", "0", "-logFile", str(log)],
                          stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT) as proc:
        while proc.poll() is None:
            if time.monotonic() - start > 100:
                proc.terminate()
                raise RuntimeError("Causeway run timed out")
            rss = subprocess.run(["ps", "-o", "rss=", "-p", str(proc.pid)], capture_output=True, text=True).stdout.strip()
            if rss.isdigit():
                peak = max(peak, int(rss))
            time.sleep(.1)
    data = log.read_text(errors="replace")
    finish = re.search(r"^CAST RUN COMPLETE 1920x1080 .+$", data, re.M)
    if proc.returncode or not finish or re.search("FAILED |Rendering stopped|Exception:|Shader error", data):
        raise SystemExit(f"Inspect {log}")
    print(finish.group(0), f"peak RSS {peak/1024:.1f} MiB")

if __name__ == "__main__":
    p = ArgumentParser()
    p.add_argument("run", choices=["before", "after", "review"])
    p.add_argument("--road", action="store_true", help="Repeat the live wall turn at both sizes")
    p.add_argument("--minute", action="store_true", help="Run the 60 second causeway profile separately")
    args = p.parse_args()
    if args.minute:
        causeway(args.run)
    else:
        study(args.run, args.road)
