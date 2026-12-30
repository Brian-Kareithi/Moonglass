"""Adds a released version to manifest.json, the file Jellyfin reads to install and update Moonglass.

Usage: add_version.py VERSION ZIP NOTES_FILE OWNER/REPO
"""
import datetime
import hashlib
import json
import pathlib
import sys

version, zip_path, notes_path, repo = sys.argv[1:]
manifest_path = pathlib.Path(__file__).parent.parent / "manifest.json"
manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
plugin = manifest[0]

entry = {
    "version": version,
    "changelog": pathlib.Path(notes_path).read_text(encoding="utf-8").strip(),
    "targetAbi": "12.0.0.0",
    "sourceUrl": f"https://github.com/{repo}/releases/download/v{version}/{pathlib.Path(zip_path).name}",
    "checksum": hashlib.md5(pathlib.Path(zip_path).read_bytes()).hexdigest(),
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
}
plugin["versions"] = [entry] + [v for v in plugin["versions"] if v["version"] != version]
manifest_path.write_text(json.dumps(manifest, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
