from pathlib import Path
from datetime import datetime, timezone
import hashlib
import json
import subprocess
import zipfile

root = Path(__file__).resolve().parents[1]
def git(*args):
    return subprocess.check_output(['git', *args], cwd=root)

if git('branch', '--show-current').decode().strip() == '20_10':
    print('Already on 20_10; no branch changes made')
    raise SystemExit(0)
if git('branch', '--list', '20_10').strip():
    raise SystemExit('20_10 exists; refusing to replace it')
base = git('rev-parse', 'main').decode().strip()
before_branch = git('branch', '--show-current').decode().strip()
backup = root / '.e2e/safety' / datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%S%fZ')
backup.mkdir(parents=True)
names = sorted(set(p.decode('utf-8') for p in git('ls-files', '--cached', '--others', '--exclude-standard', '-z').split(b'\0') if p))
contents = {}
with zipfile.ZipFile(backup / 'workspace.zip', 'w', zipfile.ZIP_DEFLATED) as archive:
    for name in names:
        path = (root / name).resolve()
        if not path.is_relative_to(root):
            raise SystemExit('Snapshot path escaped workspace')
        if path.is_file():
            raw = path.read_bytes()
            contents[name] = hashlib.sha256(raw).hexdigest()
            archive.writestr(name, raw)
metadata = dict(from_branch=before_branch, from_revision=git('rev-parse', 'HEAD').decode().strip(), base_main=base, files=contents)
(backup / 'manifest.json').write_text(json.dumps(metadata, indent=2), encoding='utf-8')
patch = backup / 'worktree-vs-main.patch'
git('diff', '--binary', '--no-ext-diff', f'--output={patch}', 'main')
stash_output = git('stash', 'push', '--include-untracked', '-m', 'Preserve Brotato E2E work before 20_10 from main').decode(errors='replace')
print(stash_output.strip())
print('Recovery snapshot:', backup)
git('switch', '-c', '20_10', 'main')
if patch.stat().st_size:
    git('apply', '--binary', '--whitespace=nowarn', str(patch))
with zipfile.ZipFile(backup / 'workspace.zip') as archive:
    for name, expected in contents.items():
        destination = (root / name).resolve()
        if not destination.is_relative_to(root):
            raise SystemExit('Restore path escaped workspace')
        raw = archive.read(name)
        if not destination.is_file() or hashlib.sha256(destination.read_bytes()).hexdigest() != expected:
            destination.parent.mkdir(parents=True, exist_ok=True)
            destination.write_bytes(raw)
mismatches = [name for name, expected in contents.items() if hashlib.sha256((root / name).read_bytes()).hexdigest() != expected]
if mismatches:
    raise SystemExit('Preservation check failed: ' + repr(mismatches))
metadata.update(to_branch='20_10', preserved_files=len(contents), stash=git('rev-parse', 'stash@{0}').decode().strip())
(backup / 'manifest.json').write_text(json.dumps(metadata, indent=2), encoding='utf-8')
print('Branch: 20_10; HEAD=main:', git('rev-parse', 'HEAD').decode().strip() == base)
print('All snapshot files preserved byte-for-byte:', len(contents))
print('Recovery stash retained; no commit/push performed')
