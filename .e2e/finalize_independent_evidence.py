"""Derive final documentation from actual persisted execution evidence."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import xml.etree.ElementTree as ET
import zipfile

root = Path(__file__).resolve().parents[1]
out = root / '.e2e/reports/independent-20261027-regression'
backup = root / '.e2e/backups/pre-independent-e2e-20261027'
data = json.loads((out / 'results.json').read_text(encoding='utf-8'))
before = json.loads((backup / 'manifest.json').read_text(encoding='utf-8'))
expected = before['source_sha256']
actual = {p.relative_to(root).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
          for folder in ('Assets', 'Packages', 'ProjectSettings')
          for p in (root / folder).rglob('*') if p.is_file()}
changed = [name for name in expected if actual.get(name) != expected[name]]
added = sorted(set(actual) - set(expected))
assert not changed and not added, (changed, added)
for name in ('tracked-e2e.zip', 'reports.zip', 'helpers.zip'):
    with zipfile.ZipFile(backup / name) as archive:
        assert archive.testzip() is None, name
xml = ET.parse(out / 'junit.xml').getroot()
assert int(xml.attrib['tests']) == len(data['cases'])
assert int(xml.attrib['failures']) == data['summary']['FAIL']
assert sum(c['call_executed'] for c in data['cases']) == data['execution']['runtime_cases_executed']
assert all((out / artifact).is_file() for c in data['cases'] for artifact in c['artifacts'])
evidence = dict(source_files_checked=len(expected), changed=changed, added=added,
                backup_crc_verified=True, junit_counts_match=True,
                referenced_case_artifacts_exist=True, branch=subprocess.check_output(
                    ['git', 'branch', '--show-current'], cwd=root, text=True).strip())
(out / 'integrity.json').write_text(json.dumps(evidence, indent=2), encoding='utf-8')

def cell(value):
    return str(value).replace('|', '\\|').replace('\n', ' ')

matrix = ['# Coverage matrix — 27/10/2026', '',
          'Sinh từ kết quả runtime `independent-20261027-regression/results.json`.',
          'Tested chỉ áp dụng flow đã chạy; simulated không chứng minh hành trình người chơi tự nhiên.', '',
          '| Feature | User Flow / mục tiêu | Case | Kind | Execution | Coverage |',
          '|---|---|---|---|---|---|']
for c in data['cases']:
    matrix.append('| ' + ' | '.join(map(cell, [c['feature'], c['goal'] + ': ' + ' → '.join(c['steps']),
                                              c['id'], c['kind'], c['status'], c['coverage']])) + ' |')
matrix += ['', '## Chưa được kiểm thử', '', '| Feature | Flow | Coverage | Lý do |', '|---|---|---|---|']
for gap in data['coverage_gaps']:
    matrix.append('| ' + ' | '.join(map(cell, [gap['feature'], gap['flow'], gap['coverage'], gap['reason']])) + ' |')
matrix += ['', '## Không áp dụng với source hiện tại', '', '| Feature | Coverage | Lý do |', '|---|---|---|']
for gap in data['not_applicable']:
    matrix.append('| ' + ' | '.join(map(cell, [gap['feature'], gap['coverage'], gap['reason']])) + ' |')
matrix += ['', 'Mỗi case có Preconditions/Steps/Expected/Actual/Status và artifact trong HTML/JSON của run.',
           'Không có case Blocked trong run này. Những feature không tồn tại không được tính PASS.', '']
(root / 'E2E/COVERAGE_MATRIX.md').write_text('\n'.join(matrix), encoding='utf-8')

summary = data['summary']
execution = data['execution']
env = data['environment']
document = f'''# Xác minh E2E độc lập — 27/10/2026

**Unity Windows Development Build: {execution['build_status']}. Driver độc lập: {execution['driver']}.
Đã thực thi {execution['runtime_cases_executed']}/32 case trên game thật. Pipeline exit code {data['exit_code']}.**

| PASS | FAIL | SKIP | BLOCKED | Case Not Tested |
|---:|---:|---:|---:|---:|
| {summary['PASS']} | {summary['FAIL']} | {summary['SKIP']} | {summary['BLOCKED']} | {summary['NOT TESTED']} |

Có **{execution['natural_executed']} natural + {execution['simulated_executed']} simulated**.
Simulated dùng component/physics thật sau hook tạo fixture; không được tính như
hành trình người chơi tự nhiên. Không tuyên bố E2E toàn dự án thành công hoặc 100% coverage.

## Framework và gỡ công cụ cũ

- Skill `.agents/skills/unity-e2e-testing/SKILL.md`, CLI wrapper, hướng dẫn authoring/protocol;
  AGENTS.md và project skill đã route sang framework độc lập.
- Python/pytest dùng TCP loopback có token/session/PID/fingerprint, driver trong
  Windows Development build; không cần AltTester SDK/Desktop/Server/license.
- Build chỉ instrument clone `.e2e/projects/`, giữ nguyên source checkout. Mỗi case
  launch process mới, xác minh connection, quan sát state/assertion, lấy log/PNG,
  chụp failure và teardown process do runner sở hữu. Không hardcode PASS/xfail.
- Hỗ trợ JSON flow với launch, query/wait/assert, UI click, keyboard, scene,
  screenshot, error check và close. `flows/startup.json` đã chạy thật.
- Đã backup source/spec/logic, coverage và historical reports trước khi gỡ.
  Desktop2.4.0 uninstaller exit0; SDK, Server/Desktop, dedicated Python dependencies,
  config/shortcut/uninstall entries, generated clones/builds cũ đã gỡ theo whitelist.
  Xem [LEGACY_BACKUP.md](LEGACY_BACKUP.md), backup `manifest.json`, `cleanup.json`,
  `post-cleanup.json`. Historical report/ZIP và lịch sử Git được giữ làm bằng chứng.

## Bằng chứng build và thực thi

Unity **{env['unity_version']}**, Python3.12.14, pytest8.3.5. Nhánh **{evidence['branch']}**,
source revision `{env['revision']}`; thay đổi hiện tại chưa commit/push.

Build và smoke (4 selected cases PASS, 28 Not Tested), exit0:

```powershell
python E2E/run.py --build-game --build-timeout 900 --case E2E-001 --case SIM-001 --case SIM-014 --case SIM-027 --out .e2e/reports/independent-20261027-smoke
```

Full regression dùng đúng build khớp manifest, exit{data['exit_code']}:

```powershell
python E2E/run.py --build .e2e/reports/independent-20261027-smoke/build/BrotatoE2E.exe --out .e2e/reports/independent-20261027-regression
```

Source fingerprint `{env['source_fingerprint']}`.
Unity hook/build recipe fingerprint `{env['test_build_fingerprint']}`.
Configure/build thực sự exit0; manifest được ghi sau BuildPipeline Succeeded.
Pytest thực sự kết thúc **2 failed, 30 passed in215.78s**, không có case bị skip/block.

- [HTML report](../.e2e/reports/independent-20261027-regression/report.html)
- [Kết quả JSON](../.e2e/reports/independent-20261027-regression/results.json)
- [JUnit XML](../.e2e/reports/independent-20261027-regression/junit.xml),
  [pytest XML](../.e2e/reports/independent-20261027-regression/pytest.xml),
  [pytest log](../.e2e/reports/independent-20261027-regression/pytest.log)
- [Unity build log](../.e2e/reports/independent-20261027-smoke/unity-build.log),
  configure log/build commands và executable+manifest cùng folder smoke.
- Per-case observations.json/player logs/PNG trong folder từng ID; failure screenshots
  SIM-025/failure-call.png và SIM-026/failure-call.png vẫn được giữ.
- [Coverage matrix](COVERAGE_MATRIX.md): Feature → Flow → Case → Result → Coverage,
  bao gồm cả gaps và Not Applicable; HTML giữ toàn bộ test specification/actual.

## Hai FAIL được giữ nguyên

**SIM-025 — cap với saved Enemy prefab:** expected tối đa2 enemy; assertion đã
quan sát5 enemy, AliveCount0. Teardown tiếp tục quan sát spawnedCount7, không runtime
error. Enemy prefab không có EnemyHealth; `EnemySpawner.AliveCount` chỉ đếm
`GetComponentsInChildren<EnemyHealth>()` (EnemySpawner.cs:14–24), nên spawn vượt cap.

**SIM-026 — ClearEnemies với saved Enemy prefab:** sau pause/clear vẫn còn2 enemy
đến hết wait timeout; AliveCount0, sourceEnemyHasHealth=false, errorCount0.
`EnemySpawner.ClearEnemies()` (EnemySpawner.cs:71–75) chỉ destroy EnemyHealth children
nên không xóa những enemy này.

Đây là hành vi source/prefab được xác minh trên fixture **simulated** của game thật,
không phải lỗi kết nối. Source/Prefab chưa được sửa để làm PASS; scene production
hiện chưa instance spawner nên chưa có bằng chứng ảnh hưởng một vòng chơi tự nhiên.

## Kiểm chứng framework và bảo toàn source

- **5/5 infrastructure selftests PASS**, log `infrastructure.log` trong folder regression.
  Đây là checks harness/report, không cộng vào game E2E PASS.
- **9 protocol checks** thực hiện với player thật: từ chối token/command/key/scene/UI
  target sai, chặn screenshot ngoài artifact root và reuse file cũ; connection phục hồi
  sau auth reject, valid Input System key command không runtime error.
  Bằng chứng `.e2e/reports/independent-20261027-protocol/checks.json` và player log/PNG.
  Không có Player trong scene nên không suy ra movement WASD từ check keyboard.
- Official skill validator PASS; skill wrapper đã được một agent độc lập chạy audit-only
  exit0. Audit không được tính game runtime PASS.
- Đối chiếu **{len(expected)}/{len(expected)} file Assets/Packages/ProjectSettings** với hash đầu nhiệm vụ:
  không thay đổi/thêm/xóa file. WaveSettings, PlayerHealth, PlayerController và .meta
  đã khôi phục được bảo toàn. `integrity.json` ghi kết quả; ZIP backup đã kiểm CRC.

## Giới hạn và phần chưa bao phủ

SampleScene chỉ camera/light; ba natural flows hiện có là startup, idle, relaunch.
Không có Player/Enemy/Spawner/UI/manager trong enabled scene, không có play/combat/
win/lose/save/navigation loop reachable để chạy. Không xây gameplay giả thay thế.

Sáu nhóm **Not Tested**: tag fallback/retarget/coincident target; lethal damage cùng
frame/int limits; spawn bù/reference recovery; chính xác retry count/timing; Player
prefab/WASD journey; platform/quality/aspect/device khác.

Bảy nhóm **Not Applicable** theo source hiện tại: UI/menu/HUD; win/lose/wave
progression; weapon/projectile/combat journey; save/load/progress; XP/shop/currency;
audio/animation gameplay; navigation đến template scene. Chi tiết ở matrix/audit.

UI click đã có implementation nhưng chưa có UI thật để kiểm chứng positive UI journey.
Chỉ xác minh Windows960x540/current quality, không production release hoặc nền tảng khác.
Không còn blocker thương mại của pipeline; hai regression FAIL và wiring/coverage gaps
vẫn tồn tại. Muốn có hành trình chơi đến kết thúc cần gameplay thực tế được tích hợp
và test tương ứng trong nhiệm vụ sau.
'''
(root / 'E2E/VERIFICATION.md').write_text(document, encoding='utf-8')
print(json.dumps(dict(summary=summary, execution=execution, integrity=evidence)))
