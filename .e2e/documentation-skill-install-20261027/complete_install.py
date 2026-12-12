"""Package the requested upstream skill with its actual referenced resources."""
from pathlib import Path
import hashlib
import json
import shutil
import subprocess

root = Path(__file__).resolve().parents[2]
evidence = Path(__file__).resolve().parent
upstream = evidence / 'upstream'
target = root / '.agents/skills/documentation-specialist'
original = (upstream / 'skills/documentation-specialist/SKILL.md').read_bytes()
assert (target / 'SKILL.md').read_bytes() == original, 'Preserve unexpected local edits'
(evidence / 'SKILL.upstream.md').write_bytes(original)
assert not (target / 'references').exists()
shutil.copytree(upstream / 'references', target / 'references')
shutil.copy2(upstream / 'DESIGN_DOC.md', target / 'DESIGN_DOC.md')

text = original.decode('utf-8')
assert text.count('version: "3.3.0"') == 1
text = text.replace('version: "3.3.0"', 'metadata:\n  version: "3.3.0"', 1)
(target / 'SKILL.md').write_text(text, encoding='utf-8', newline='\n')

toc = target / 'references/examples/TOC.md'
text = toc.read_text(encoding='utf-8')
repairs = {
    '[brownfield/fastapi-todo-app/](brownfield/fastapi-todo-app/)':
        '`brownfield/fastapi-todo-app/` (not shipped in upstream; use the [FastAPI workflow](../workflows/brownfield/fastapi-guide.md))',
    '[brownfield/pulumi-aws-infra/](brownfield/pulumi-aws-infra/)':
        '`brownfield/pulumi-aws-infra/` (not shipped in upstream; use the [Pulumi workflow](../workflows/brownfield/pulumi-guide.md))',
}
for old, new in repairs.items():
    assert text.count(old) == 1
    text = text.replace(old, new, 1)
toc.write_text(text, encoding='utf-8', newline='\n')

agents = root / 'AGENTS.md'
previous = (evidence / 'AGENTS.before.md').read_bytes()
assert agents.read_bytes() == previous, 'AGENTS changed during installation'
heading = '## Project documentation skills'
assert heading not in previous.decode('utf-8')
section = '''

## Project documentation skills

- Use [.agents/skills/documentation-specialist/SKILL.md](.agents/skills/documentation-specialist/SKILL.md) when creating, updating or reviewing project requirements, PRDs, design/architecture docs, manuals, tutorials or runbooks. It can also guide document conversion and diagrams. Load only the relevant workflow/template/reference.
- Keep `brotato-game` as the authority for Unity project workflow and source/Scene/Prefab inspection; use `unity-e2e-testing` for E2E evidence. Documentation templates and backend examples do not establish implemented Unity features. Keep project reports in Vietnamese unless requested otherwise.
- Verify documentation claims against the current source/assets and actual test evidence. Mark absent or unverified systems explicitly. Do not change Unity source or gameplay as part of a documentation task unless the user asks for that work.
- External integrations named by the upstream skill (such as `ste100`, `google-docs-style`, `design-doc-mermaid` and `plantuml`) are separate skills, not bundled resources. If unavailable, state the limitation and follow the skill's Markdown fallback; never claim their formatter/review loop ran. Use available document/PDF skills for those formats and do not install additional integrations without a request.
'''
newline = '\r\n' if b'\r\n' in previous else '\n'
agents.write_bytes(previous.rstrip(b'\r\n') + section.replace('\n', newline).encode('utf-8') + newline.encode())

sha = subprocess.check_output(['git', '-C', str(upstream), 'rev-parse', 'HEAD'], text=True).strip()
files = {p.relative_to(target).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
         for p in target.rglob('*') if p.is_file()}
manifest = dict(repository='https://github.com/SpillwaveSolutions/document-specialist-skill.git',
                revision=sha, requested_path='skills/documentation-specialist/',
                resource_sources=['references/', 'DESIGN_DOC.md'],
                changes=['Moved frontmatter version into metadata.version for Codex validation',
                         'Replaced two upstream missing example directory links with existing workflow links and explicit absence notes'],
                files=files)
(evidence / 'installed.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
print(json.dumps(dict(revision=sha, installed_files=len(files), target=str(target))))
