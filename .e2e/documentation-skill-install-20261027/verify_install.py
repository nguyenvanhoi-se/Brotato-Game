from pathlib import Path
import hashlib
import json
import re
import sys

root = Path(__file__).resolve().parents[2]
out = Path(__file__).resolve().parent
sys.path.insert(0, str(root / '.e2e/skill-validator-deps'))
import yaml

skill = root / '.agents/skills/documentation-specialist'
before = json.loads((out / 'before.json').read_text(encoding='utf-8'))
changed = [p for p, digest in before.items()
           if p != 'AGENTS.md' and (not (root / p).is_file()
           or hashlib.sha256((root / p).read_bytes()).hexdigest() != digest)]
assert not changed, changed
missing, placeholders, checked = [], [], []
for p in sorted(skill.rglob('*.md')):
    for match in re.finditer(r'(?<!!)\[[^\]\n]*\]\(([^)\n]+)\)', p.read_text(encoding='utf-8')):
        value = match.group(1).strip().split()[0].strip('<>')
        if value.startswith(('#', 'https:', 'http:', 'mailto:')):
            continue
        value = value.split('#')[0]
        if not value:
            continue
        entry = dict(source=p.relative_to(skill).as_posix(), target=value)
        if value == 'link':
            placeholders.append(entry)
            continue
        resolved = (p.parent / value).resolve()
        assert resolved.is_relative_to(skill.resolve()), entry
        checked.append(entry)
        if not resolved.exists():
            missing.append(entry)
assert not missing, missing

discovered = []
for p in sorted((root / '.agents/skills').glob('*/SKILL.md')):
    text = p.read_text(encoding='utf-8')
    meta = yaml.safe_load(re.match(r'^---\n(.*?)\n---', text, re.S).group(1))
    discovered.append(dict(name=meta['name'], path=p.relative_to(root).as_posix()))
assert 'documentation-specialist' in {item['name'] for item in discovered}
meta = yaml.safe_load(re.match(r'^---\n(.*?)\n---', (skill / 'SKILL.md').read_text(encoding='utf-8'), re.S).group(1))
assert meta['name'] == skill.name and meta['description'].strip()
assert meta['metadata']['version'] == '3.3.0'
assert '## Project documentation skills' in (root / 'AGENTS.md').read_text(encoding='utf-8')

manifest = json.loads((out / 'installed.json').read_text(encoding='utf-8'))
upstream = out / 'upstream'
modified_resources = []
for p in (skill / 'references').rglob('*'):
    if p.is_file() and p.read_bytes() != (upstream / p.relative_to(skill)).read_bytes():
        modified_resources.append(p.relative_to(skill).as_posix())
assert modified_resources == ['references/examples/TOC.md'], modified_resources
assert (skill / 'DESIGN_DOC.md').read_bytes() == (upstream / 'DESIGN_DOC.md').read_bytes()

result = dict(validation='PASS', installed_files=len(manifest['files']),
              local_links_checked=len(checked), missing_links=missing,
              template_placeholder_links=len(placeholders),
              existing_files_preserved=len(before)-1, unexpected_changes=changed,
              discovered_skills=discovered, adapted_resource_files=modified_resources,
              external_skill_integrations_not_installed=['ste100','google-docs-style','design-doc-mermaid','plantuml'])
(out / 'verification.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
print(json.dumps(result, ensure_ascii=True))
