#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
editor="${UNITY_EDITOR:-$HOME/Applications/Unity/6000.3.31f1/Unity.app/Contents/MacOS/Unity}"
mkdir -p Logs
python3 Tools/chronicle.py --check
python3 Tools/ruins.py --check
python3 Tools/bestiary.py --check
if [ "$#" = 0 ]; then set -- Mac Windows Linux; fi
for platform in "$@"; do
  case "$platform" in
    Mac|LocalMac|QA) target=OSXUniversal ;;
    Windows) target=Win64 ;;
    Linux) target=Linux64 ;;
    *) echo "Use QA, LocalMac, Mac, Windows or Linux"; exit 1 ;;
  esac
  "$editor" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget "$target" -executeMethod "Release.$platform" -logFile "$PWD/Logs/Build-$platform.log"
done
