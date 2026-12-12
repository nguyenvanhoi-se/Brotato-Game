from pathlib import Path
import subprocess

root=Path(__file__).resolve().parents[1]
folder=root/'.agents/skills/brotato-game'
updates={
    'coding-rules.md':[
        ('- No project-defined ScriptableObject data source was found. Do not describe `WaveSettings` as a ScriptableObject; its declaration is absent.',
         '- `WaveSettings` is a restored `[Serializable]` class with a five-argument constructor; it is not a ScriptableObject. Preserve its source-backed contract and do not create a replacement type for tests.'),
        ('- This checkout has the Unity Test Framework package, but no test source or test assembly definition was found during the inspected scan. Do not claim a test harness exists; use the project\'s available checks and state when Unity Editor/runtime validation is unavailable.',
         '- This checkout has the Unity Test Framework package and an independent Python/pytest real-player harness under `E2E/`. Follow `../unity-e2e-testing/SKILL.md`; distinguish its actual runtime results from infrastructure selftests and static inspection.')],
    'debugging.md':[
        ('Snapshot source refers to `PlayerHealth` and `WaveSettings` with no declarations found; this is a static dependency gap, not a claim about compiler output on every branch.',
         'PlayerHealth, PlayerController and WaveSettings have been restored from genuine source; inspect their current paths/namespaces and do not recreate placeholders if a later branch loses them.'),
        ('PlayerHealth is absent in this snapshot; Enemy prefab has neither EnemyHealth nor EnemyContactDamage.',
         'PlayerHealth source exists; Enemy prefab still has neither EnemyHealth nor EnemyContactDamage. Source presence and serialized attachment are separate checks.')],
    'SKILL.md':[
        ('## Task workflow', 'For real-player E2E authoring, execution and coverage, use [unity-e2e-testing](../unity-e2e-testing/SKILL.md). It runs an independent development-build driver; current runtime evidence lives in `E2E/VERIFICATION.md`.\n\n## Task workflow')]
}
for name, pairs in updates.items():
    path=folder/name
    if subprocess.run(['git','diff','--quiet','--',str(path)],cwd=root).returncode:
        raise SystemExit('Refusing to overwrite preexisting skill changes: '+name)
    content=path.read_text(encoding='utf-8')
    for old,new in pairs:
        if old not in content:
            raise SystemExit('Expected skill text not found: '+name)
        content=content.replace(old,new,1)
    path.write_text(content,encoding='utf-8')
for name in ('architecture.md','gameplay.md','unity-setup.md'):
    path=folder/name
    if subprocess.run(['git','diff','--quiet','--',str(path)],cwd=root).returncode:
        raise SystemExit('Refusing to overwrite preexisting snapshot changes: '+name)
    content=path.read_text(encoding='utf-8')
    title,rest=content.split('\n',1)
    note=('\n\nCurrent update 2026-10-27: the following September snapshot is historical. '
          'PlayerController, PlayerHealth and WaveSettings source/meta are now restored; '
          'the build scene still has only camera/light. An independent real-player E2E '
          'framework now runs without an external SDK/server. See '
          '[current project audit](../../../E2E/PROJECT_AUDIT.md) and '
          '[runtime evidence](../../../E2E/VERIFICATION.md). Do not treat the absence '
          'claims below as the current checkout.\n\n## Historical snapshot\n')
    path.write_text(title+note+rest,encoding='utf-8')
print('Updated current workflow rules and labelled historical snapshots')
