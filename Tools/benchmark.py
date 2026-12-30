"""Run a non-development Mac player with QA instrumentation, record actual frame times."""
import argparse
from pathlib import Path
import re
import subprocess
import time

root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser()
parser.add_argument('--baseline',action='store_true')
parser.add_argument('--report',type=Path,help='Save a separate sample without replacing the standing comparison.')
args=parser.parse_args()
label='baseline' if args.baseline else 'current'
report=args.report or root/'Docs'/('baseline.md' if args.baseline else 'perf.md')
exe=root/'Builds/QA/Asterfall.app/Contents/MacOS/Asterfall'
log=root/'Logs'/('bench-'+label+'.log')
log.parent.mkdir(exist_ok=True)
log.unlink(missing_ok=True)
start=time.monotonic()
peak=0
ready=None
with subprocess.Popen([str(exe),'-aster-bench','-screen-height','1080','-screen-width','1920','-screen-fullscreen','0','-logFile',str(log)],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL) as p:
    while p.poll() is None:
        elapsed=time.monotonic()-start
        if elapsed>120:
            p.terminate()
            raise RuntimeError('Benchmark exceeded two minutes')
        rss=subprocess.run(['ps','-o','rss=','-p',str(p.pid)],capture_output=True,text=True).stdout.strip()
        if rss.isdigit():peak=max(peak,int(rss))
        if not ready and log.exists() and 'BENCH READY' in log.read_text(errors='replace'):ready=elapsed
        time.sleep(.1)
data=log.read_text(errors='replace')
if p.returncode or 'BENCH DONE' not in data or 'Exception:' in data: raise RuntimeError('Inspect '+log.name)
hw=re.search('BENCH READY (.*)',data).group(1)
lines=[f'# Mac fly-through | {label}', '',f'{hw}, Medium, uncapped, VSync off. Launch to first rendered title frame took about {ready:.2f} s. Peak sampled process RSS was {peak/1024:.1f} MiB.','',
'| Scene | Frames | Mean FPS | 1% low FPS | Mean ms | Construction ms | Managed bytes/frame |',
'|---|---:|---:|---:|---:|---:|---:|']
metrics={}
for row in re.findall(r'BENCH RESULT (.*)',data):
    area,*values=row.split()
    name={'-1':'Islands','0':'Quay','-2':'Guardian'}[area]
    metrics[name]=float(values[1])
    lines.append('| '+' | '.join([name]+values)+' |')
assert len(metrics)==3
lines.extend(['','Non-development build with a test-only camera path. Each scene warms up for 1.5 s, then runs for 7 s. 1% low uses the reciprocal of the slowest percentile’s mean duration. Construction measures synchronous scene setup. Managed memory counts allocations on the main thread including instrumentation. RSS sampled about every 100 ms.'])
if not args.baseline:
    baseline=(root/'Docs/baseline.md').read_text()
    for name,value in metrics.items():
        prev=float(next(line for line in baseline.splitlines() if line.startswith('| '+name+' |')).split('|')[3])
        lines.append(f'\n{name} changed by {value-prev:+.2f} FPS from the original build.')
report.parent.mkdir(exist_ok=True)
report.write_text('\n'.join(lines)+'\n')
print(report.read_text())
