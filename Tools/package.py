"""Collect the playtest binaries and Unity package notices after the three builds."""
from pathlib import Path
import shutil
import subprocess
import json
import zipfile

root=Path(__file__).resolve().parents[1]
output=root/"Releases"
output.mkdir(exist_ok=True)
builds=root/"Builds"
licenses=output/"Notices"
licenses.mkdir(exist_ok=True)
for info in sorted((root/"Library"/"PackageCache").glob("*/package.json")):
    meta=json.loads(info.read_text())
    for item in info.parent.iterdir():
        if item.name.lower() in ["license.md","third party notices.md","third party notices.txt","license.txt","thirdpartynotices.md"]:
            shutil.copyfile(item,licenses/(meta["name"]+"-"+meta["version"]+"-"+item.name))

for system,exe in (("macOS","Asterfall.app"),("Windows","Asterfall.exe"),("Linux","Asterfall.x86_64")):
    base=builds/system
    if not (base/exe).exists():
        print("Missing", system)
        continue
    for extra in ("README.md", "Notices"):
        src=(root if extra=="README.md" else output)/extra
        if src.is_dir():shutil.copytree(src,base/extra,dirs_exist_ok=True)
        else:shutil.copyfile(src,base/extra)
    archive=output/("Asterfall-"+system+".zip")
    if archive.exists():archive.unlink()
    files=[f.name for f in base.iterdir() if "DoNotShip" not in f.name and not f.name.startswith(".")]
    subprocess.run(["zip","-q","-y","-r",str(archive),*files],cwd=base,check=True)
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        print(archive.name,len(z.namelist()),"entries checked")

with zipfile.ZipFile(output/"Asterfall-Source.zip","w",zipfile.ZIP_DEFLATED) as z:
    for folder in ("Assets","Packages","ProjectSettings","Tools","Previews","Releases/Notices"):
        for path in (root/folder).rglob("*"):
            if not path.is_file() or any(part in {"obj","bin","__pycache__",".DS_Store"} for part in path.parts):continue
            z.write(path,path.relative_to(root))
    for file in ("README.md","Story.md",".gitignore"):
        z.write(root/file,file)
with zipfile.ZipFile(output/"Asterfall-Source.zip") as z:
    assert z.testzip() is None
    print("Source",len(z.namelist()),"entries checked")
