"""Collect the playtest binaries and Unity package notices after the three builds."""
from pathlib import Path
import shutil
import subprocess
import json
import zipfile
import hashlib
import re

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

for notice in (root/"Assets/Resources/Type").glob("*-OFL.txt"):
    shutil.copyfile(notice,licenses/notice.name)
shutil.copyfile(root/"Assets/Resources/Type/UGUI-Notice.txt",licenses/"UGUI-Notice.txt")

# Ship the illustrated controls and fieldbook offline, without development-only links.
manuals={
    "README.md": (root/"README.md").read_text().split("## Development")[0].rstrip()+"\n",
    "Docs/Fieldbook.md": (root/"Docs/Fieldbook.md").read_text(),
}
pages=set()
for name,body in manuals.items():
    for ref in re.findall(r"!\[[^\]]*\]\(([^)]+)\)",body):
        asset=Path(name).parent/ref
        if asset.parent!=Path("Docs/art") or asset.suffix!=".png":
            raise ValueError(f"Unexpected manual illustration {asset}")
        pages.add(asset)

for system,exe in (("macOS","Asterfall.app"),("Windows","Asterfall.exe"),("Linux","Asterfall.x86_64")):
    base=builds/system
    if not (base/exe).exists():
        print("Missing", system)
        continue
    for extra in ("LICENSE","ASSETS.md","Notices"):
        src=(output if extra=="Notices" else root)/extra
        if src.is_dir():shutil.copytree(src,base/extra,dirs_exist_ok=True)
        else:shutil.copyfile(src,base/extra)
    for name,body in manuals.items():
        dest=base/name
        dest.parent.mkdir(parents=True,exist_ok=True)
        dest.write_text(body)
    (base/"Docs/art").mkdir(parents=True,exist_ok=True)
    for asset in pages:
        shutil.copyfile(root/asset,base/asset)
    archive=output/("Asterfall-"+system+".zip")
    if archive.exists():archive.unlink()
    files=[f.name for f in base.iterdir() if "DoNotShip" not in f.name and not f.name.startswith(".")]
    subprocess.run(["zip","-q","-y","-r",str(archive),*files],cwd=base,check=True)
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        assert {"Notices/spectral-OFL.txt","Notices/alegreyasans-OFL.txt","Notices/alegreya-OFL.txt","Notices/source-sans-3-OFL.txt","LICENSE","ASSETS.md"}.issubset(z.namelist())
        assert all(z.read(path.as_posix())==(root/path).read_bytes() for path in pages)
        assert all(z.read(name)==body.encode() for name,body in manuals.items())
        print(archive.name,len(z.namelist()),"entries checked",len(pages),"illustrations")

with zipfile.ZipFile(output/"Asterfall-Source.zip","w",zipfile.ZIP_DEFLATED) as z:
    for folder in ("Assets","Packages","ProjectSettings","Tools","Previews","Docs",".github","Releases/Notices"):
        for path in (root/folder).rglob("*"):
            if not path.is_file() or any(part in {"obj","bin","__pycache__",".DS_Store"} for part in path.parts):continue
            z.write(path,path.relative_to(root))
    for file in [".gitignore",".gitattributes","LICENSE",*sorted(root.glob("*.md"))]:
        z.write(root/file,Path(file).name)
with zipfile.ZipFile(output/"Asterfall-Source.zip") as z:
    assert z.testzip() is None
    print("Source",len(z.namelist()),"entries checked")

with (output/"SHA256SUMS").open("w") as sums:
    for archive in sorted(output.glob("Asterfall-*.zip")):
        digest=hashlib.sha256()
        with archive.open("rb") as src:
            for buf in iter(lambda:src.read(1024*1024),b""): digest.update(buf)
        print(digest.hexdigest(),archive.name,sep="  ",file=sums)
