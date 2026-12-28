#!/bin/bash
# Produce locally reviewed ZIPs from committed sources, without the developer's home path.
set -euo pipefail
cd "$(dirname "$0")/.."
project="$PWD"
if [[ -n "$(git status --porcelain)" ]]; then
  echo "Commit or set aside local edits before using this clean-tree build." >&2
  exit 1
fi
command -v gitleaks >/dev/null
gitleaks git --log-opts=--all --redact --no-banner
work=$(mktemp -d /private/tmp/asterfall.XXXXXX)
echo "Temporary Unity project at $work"
git archive HEAD | tar -xf - -C "$work"
(
  cd "$work"
  Tools/build.sh Mac Windows Linux
  python3 Tools/package.py
  python3 Tools/review_archives.py Releases "$@"
)
mkdir -p "$project/Releases"
cp "$work"/Releases/Asterfall-*.zip "$work/Releases/SHA256SUMS" "$project/Releases/"
(cd "$project/Releases" && shasum -a 256 -c SHA256SUMS)
echo "Local archives ready for human review. Nothing published."
# Remove only this invocation's successful temporary build.
if [[ "$work" == /private/tmp/asterfall.?????? ]]; then
  python3 -c 'import shutil,sys; shutil.rmtree(sys.argv[1])' "$work"
fi
