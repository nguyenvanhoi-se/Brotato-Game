# TASK-03 checkpoint

Ngày cập nhật: 2026-12-03. Nhánh `codex/task-03-combat-balance`; chưa merge.

## Đã hoàn thành

- `CombatBalanceTest.unity` là bản sao cô lập của `Gameplay.unity` (`eb0c0e54`). Ba scene Gameplay, GameScene và Magical chưa sửa.
- CSV đòn thường baseline/đề xuất: 120 mẫu Melee và 312 mẫu Gun/Mage mỗi cấu hình. CSV Q/E/R: 81 mẫu Melee và 189 mẫu Gun/Mage mỗi cấu hình. Các phép chạy hợp lệ đều qua Play Mode và Console không có lỗi.
- Cooldown R Gun đã đo bổ sung bằng `GunHexcoreUltimate.CooldownLeft` và `TornadoRechargeLeft`: Lốc lửa 12 giây, Pháo đài cơ động 7 giây; baseline và đề xuất giống nhau (`10902800`).
- Các commit bằng chứng gần nhất: `c55732ef`, `159c3f5c`, `b30264f4`, `803359c7`, `10902800`. Báo cáo tiến độ nằm trong `BALANCING_STATE.md`.
- Hai Ultimate còn thiếu đã đo ở `af352e74`. Công cụ Play Mode và cấu hình thử nghiệm đã commit `28cedbe5`; hunk sát thương Hỏa thử nghiệm đã commit riêng `0c4170be`. Hunk null guard của thành viên khác vẫn chưa stage.
- Mage regression trong `Magical.unity` đã PASS toàn bộ sau khi cập nhật chính test harness; log bền vững `docs/balancing/evidence/MageRegression_Task03.txt`.

## Đã chốt TASK-03

- Bảng trước/sau 11 nhánh, Q/E/R, HP/speed, giới hạn cooldown R CSV cũ, PASS/FAIL/Needs verification đã cập nhật trong `BALANCING_STATE.md`.
- Combat Regression PASS 120 phép kiểm (`8cf3d103`); Mage Regression PASS. Compile Editor không lỗi. TASK-03 dừng tại báo cáo, không chuyển TASK-04.

## Giữ nguyên

- Thay đổi chưa commit của thành viên khác: `Packages/packages-lock.json`, `ProjectSettings/ProjectVersion.txt`, `docs/project/STATE.md` và hunk null guard trong `MageCombat.cs`. `docs/project/STATE.md` có conflict markers sẵn; không ghi đè.
- Unity MCP không khả dụng; dùng Editor/Play Mode trực tiếp. Chưa kiểm chứng khả năng sống sót trước áp lực wave, tỉ lệ thắng, Boss/Elite hoặc tích hợp GameScene.

- Combat Regression GameScene: PASS 120 phép kiểm, ALL CHECKS PASSED; sửa test harness theo 4 map × 1 wave, prefab nâu cụ thể, bỏ quái đã chết đang chờ Destroy và HP hồi khi sang map. Log: `docs/balancing/evidence/CombatRegression_Task03.txt`. Không sửa scene/prefab.

## TASK-03B checkpoint (2026-12-03)

### Micro-task 03B.02/03 — anomalies đã đo lại

- Unity MCP không có trong tool list; Unity Editor 6000.3.25f1 được dùng trực tiếp. `CombatBalanceTest.unity` ở Play Mode cho từng focused run; Console 0 error/0 warning khi hoàn tất.
- Đã xác định runner cũ không gán `EnemyController.target` cho actor test. Scene target mặc định là Player Transform fileID 230617485, khác actor Melee. Runner Editor-only hiện gán target actor đúng cho Gun/Melee/Mage, chỉ lọc moving/level/HP cần thiết và ghi khoảng cách đầu/cuối.
- QiSwordsman: baseline và proposed đều 20/20 kill trên moving targets; CSV focused + log ở `CombatAnomalyInvestigation_Task03B_Qi_Light.txt`. Anomaly cũ là lỗi harness; không sửa gameplay.
- Mage Light: baseline L4 0/2, L15 1/2; proposed L4 0/2, L15 0/2 với 100HP, aim cố định ở 7 units. Bia rời vùng cố định rồi tiến về Mage; đây là hạn chế điều kiện aim chưa tracking, chưa đủ căn cứ chỉnh damage.
- Các CSV `CombatBalance_baseline_focused_QiSwordsman_melee_INTERRUPTED.csv` và `CombatBalance_baseline_skills.csv` chứa run bị ngắt/không đủ dữ liệu; giữ nguyên nhưng không dùng làm kết quả hợp lệ.

### Còn lại

- TASK-03B.04: thêm config C test-only và chạy mẫu đại diện L15/28/40/50, so baseline/B/C.
- TASK-03B.05: runner nhiều mục tiêu 3/5/8/12 (DPS/kills/sống sót/AoE/khống chế/hút máu/QER) trong CombatBalanceTest cô lập.
- TASK-03B.06: truy nguồn cảnh báo Animator inactive và xác minh có/không ảnh hưởng damage timing; chưa kết luận.
- TASK-03B.07: compile, regression liên quan, cập nhật báo cáo/checkpoint, commit micro-task đã kiểm chứng.

### Git

- Nhánh `codex/task-03-combat-balance`; các commit Task03 trước đó vẫn là `8cf3d103` và `0cf88090`.
- Micro-task 03B.02/03 đã commit: `6c4c3e29` (`test(balance): correct focused moving target measurements`). Không stage: `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md` (thay đổi thành viên khác); `CombatBalance_baseline_skills.csv` vẫn là CSV interrupted chưa stage.

### TASK-03B continuation checkpoint (2026-12-03)

- **03B.04 — PASS (focused measurement):** Config C (+7.5% HP/damage, +1.75% speed per stat milestone) đã chạy Play Mode trên SMG, QiSwordsman và Mage Light, cấp 15/28/40/50, bia 100 HP, đứng yên/di chuyển, n=2. CSV: `CombatBalance_C_focused_{SMG,QiSwordsman,Light}_L15-28-40-50_HP100_*.csv`. So sánh A/B/C và giới hạn trong `evidence/Task03B_ConfigC_MultiTarget_Results.txt`.
- **03B.05 — PARTIAL / BLOCKED:** Cấp 50 Q/E/R của 10 nhánh đo ở group 5/8, tổng 60 mẫu, cast đều hợp lệ; CSV cuối `CombatBalance_C_L50_HP100_multitarget_skills.csv`. Group 3 tái sử dụng ma trận TASK-03. Group 12 không thể kiểm chứng vì hai target pool thực tế dài 8; CSV thử sai được giữ riêng và không dùng. Player damage bị tắt và training targets không tấn công nên survival/incoming damage/evasion chưa đo. Không mở rộng gameplay pool.
- **03B.06 — PARTIAL:** Animator warning lịch sử truy về `EnemyHealth.Die()` gọi `Animator.Play` khi target pool bị inactive. Đây là vấn đề hoạt ảnh chết của dummy sau lethal hit trong harness. Runner cuối giữ dummy hoạt động và đặt mục tiêu ngoài cụm ở xa; lượt Play Mode cuối có 0 lỗi và không có cảnh báo Animator-inactive, chỉ còn cảnh báo Unity account API. Chưa xác minh timing animation trong gameplay thật.
- **03B.07 — PASS (checks):** Ctrl+R compile sau thay đổi runner không có lỗi C#. Combat Regression trên đúng `GameScene.unity` PASS 120 checks; lần thử trước trên `CombatBalanceTest` trượt precondition rồi đã chạy lại đúng scene. Mage Regression trên `Magical.unity` PASS, không runtime errors. Log: `evidence/CombatRegression_Task03B.txt`, `evidence/MageRegression_Task03B.txt`.
- Code test-only và CSV/evidence C đã commit riêng: `b4eff9ff` (`test(balance): measure intermediate and multi-target combat`).
- Tổng hợp, bảng A/B/C, cảnh báo Animator, limits và filenames ở `evidence/Task03B_ConfigC_MultiTarget_Results.txt`. Không sửa gameplay chính, GameScene, Gameplay, Magical, Prefab, package hoặc thông số serialized. Không stage các thay đổi thành viên khác: `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md`; interrupted `CombatBalance_baseline_skills.csv` cũng không stage.
- **Còn Needs verification/BLOCKED trước khi coi TASK-03B trọn vẹn:** group 12 (pool cap 8), survival/incoming damage, né/di chuyển dưới áp lực nhiều quái, nhiều lần thử multi-target, và thời điểm animation trong scene gameplay thật. Không áp dụng config C vào game chính, không chuyển TASK-04.

### TASK-03B continuation (2026-12-03)

- **03B.05 survival — PASS (mẫu đại diện, không phải toàn bộ yêu cầu):** CSV `CombatBalance_C_L15-50_HP100_multitarget_survival_representatives.csv` có 18/18 hàng, Config C, level 15/50, SMG/QiSwordsman/Light, nhóm 3/5/8, 10 giây tối đa. Cấp đã khóa; EXP và EnemyGrowth tắt; dummy chạy đuổi, Player đứng yên. Gun dọn 6/6; Melee/Mage không dọn nhóm nào trong 10 giây. `hp_lost` là net delta. n=1 và không đo né/player movement.
- **03B.05 repeated skills — PASS (đại diện):** thêm 36 hàng Play Mode, n=2 mỗi Q/E/R và nhóm 5/8 cho Shotgun, QiSwordsman, Light. CSV riêng có hậu tố `_repeat.csv`. Mọi cast nhận; ghi đủ damage/victim/kill/cooldown/HP và trạng thái CC. Ma trận 60 hàng cũ được giữ nguyên.
- **Group 12 — BLOCKED có bằng chứng:** run thất bại trước sample với target pool 8; log CSV `CombatBalance_C_L50_HP100_skills_group12_capacity_blocked.csv`. Array Gun và `liveTargets` của progression đều cố định 8; clone không đăng ký ability roster nên không hợp lệ. Không sửa gameplay hay thêm harness.
- **03B.06 — PARTIAL:** compile/test Play Mode mới không lặp cảnh báo Animator inactive. Console hiển thị complete log; 0 error, có Unity Account API warning. Warning lịch sử inactive do runner tắt dummy trước `Animator.Play`; damage đã apply trước call. Không chứng minh timing animation trong scene gameplay.
- **03B.07 — PASS / reused evidence:** Ctrl+R compile sau cập nhật runner không có C# error. Reuse `CombatRegression_Task03B.txt` PASS 120 checks và `MageRegression_Task03B.txt` PASS; không chạy lại hai regression trên scene không cô lập vì chỉ đổi Editor runner, và các kết quả đã lưu còn hợp lệ.
- Summary mới: `evidence/Task03B_Continuation_Results.txt`; BALANCING_STATE.md đã cập nhật.
- **TASK-03B vẫn chưa hoàn tất về kết luận cân bằng:** group 12 không đo được; survival chỉ một lần, Player không điều khiển né/chạy; HP delta không tách raw incoming damage và heal; animation timing gameplay thật Needs verification. QiSwordsman anomaly đã qua corrected Play Mode 20/20 baseline + 20/20 proposed. Mage Light tiếp tục Needs verification. Chưa chuyển TASK-04.
- Unity Editor test runner và CSV/evidence đã commit riêng: `90b92511` (`test(balance): add survival and repeated multi-target trials`). Cập nhật BALANCING_STATE.md và CHECKPOINT.md được ghi nhận là micro-task docs riêng. Giữ nguyên thay đổi teammate không stage: `Assets/Scripts/Weapon/MageCombat.cs`, `Packages/packages-lock.json`, `ProjectSettings/ProjectVersion.txt`, `docs/project/STATE.md`, `CombatBalance_baseline_skills.csv`.

## TASK-04/05 checkpoint 0 — scene clone

- Ngày 2026-12-03, branch `codex/task-04-05-exp-map-integration` từ `a6e3cf69`.
- TASK-03B deferred; preserved all existing commits/evidence and teammate's dirty files.
- PASS: Unity Editor Save As created `Assets/Scenes/BalancingTest.unity` from open `GameScene.unity`, with a distinct `.meta`. Original scene files were not edited.
- Remaining: progression integration; scene Play Mode compile/smoke; 4-map phases/spawn/data/telemetry. Unity MCP unavailable.
- Next: inspect Scene references and implement the smallest progression/runtime bridge; do not use `CharacterProgressionTest` as-is until its test-only target gate/UI are removed from gameplay mode.

## TASK-04/05 checkpoint 1 — 2026-12-03

- Branch: `codex/task-04-05-exp-map-integration`; TASK-03B deferred.
- PASS: isolated BalancingTest cloned from GameScene; no main scene/prefab edits.
- PASS (partial integration): XP runtime component on BalancingTest Player; death reward exactly once; current/total EXP HUD; Level 1–50 curve; overflow/multi-level/cap; XP smoke passed L4/15/28/40/50 and 6,370→50.
- PASS (map farm data/spawn): four maps, 3×40s farm phases, requested serialized spawn intervals/caps/stats/rewards/budgets; map data smoke passed; normal enemy spawn observed; map flow preserved XP/level and Forest has no boss.
- PASS: Editor-only restart fallback and smoke confirmed map/phase/level/EXP/HP reset after scene reload.
- BLOCKED partial: GameScene has no Gun/Melee/Mage progression roster. Existing CharacterProgressionTest requires practice roots/targets. Upgrade selection UI, pending-choice queue, pause/resume, Mage bonus and Q/E/R integrations are not in BalancingTest.
- Historical checkpoint: Boss/Elite were then marked BLOCKED for missing combat prefabs. The scope update below supersedes this: Boss is OUT OF SCOPE / EXTERNAL DEPENDENCY and does not block owned TASK-04/05 work.
- Needs verification at checkpoint 1: real-time 40s phase transitions, full 4-map run, 8-minute farm, long-run cap pressure, level target cadence/win rate, actual upgrade UX. Boss/Elite status is superseded below.
- Latest Unity refresh: Tundra build success. Play Mode evidence: `evidence/Task04-05_PlayMode_Smoke.txt`. Unity MCP tools unavailable; editor controlled directly.
- Regression compatibility: `CombatRegression` on unchanged GameScene passed 120/120 checks with no runtime errors; output saved as `evidence/Task04-05_GameScene_CombatRegression.txt`.
- Timed phase verification: real Play Mode ran Forest 40/40/40 seconds and automatically entered Moon farm 1; evidence `evidence/Task04-05_TimedForest_Run.txt`. Unattended run had zero kills/XP, so it does not validate progression pacing.
- Timed runner micro-task committed: `778f2412` (`test(balance): verify real-time forest phase timers`).
- Progression integration audit confirmed `GunSkillTestArena` creates a separate practice Player/targets and `MeleeController` uses preview actor/health; `CharacterProgressionTest` awards XP only for its active practice roster. Do not attach it unchanged to the live BalancingTest Player.
- Files changed in our scope: BalancingTest scene; GameManager/MapManager/WaveManager/EnemySpawner/EnemyHealth/EnemyProjectile/EnemyRangedAttack; new BalancingRunExperience; Editor scene setup/smoke runners; BALANCING_STATE and this checkpoint. Preserve dirty teammate files listed in BALANCING_STATE.
- Implementation micro-task committed: `73a003db` (`feat(balance): integrate xp and map phases in test scene`). Scene plus runtime/editor scripts and `.meta` files are committed together so the isolated scene never points at missing scripts in a commit.
- Documentation/evidence committed: `210421ff` (`docs(balance): record task04-05 smoke checkpoint`).

## TASK-05 checkpoint 2 — support spawn lifecycle (2026-12-03)

- Changed only `WaveManager`, `EnemySpawner`, and Editor-only `BalancingTestSmokeRunner`; GameScene/Gameplay/Magical, prefabs, and serialized combat values untouched.
- `WaveManager` binds `GameManager` into `EnemySpawner`. Spawner pauses unless round state is Playing. Boss phase configures the existing support prefab with separate HP/damage/speed/XP/interval/cap and stops support spawning when the target window ends.
- Latest Play Mode smoke PASS after forced Unity refresh: support spawn 3/cap 3; configured HP 25 (runtime observed 26 with `EnemyGrowth`), damage 10, speed 2.1, XP 23; support counters stopped after a 3-second runtime-only target; Moon remained Boss/Playing with no victory. Evidence: `evidence/Task04-05_BossSupport_Smoke.txt`.
- Not verified at that checkpoint: full Moon 45-second window, timed farm on maps 2–4, XP/level pacing during a real run, and the full upgrade loop. Boss combat/clear and Elite are external/out of scope; the Boss smoke did not claim an end-to-end run.
- Next: rerun GameScene regression after common spawner gating; then commit runtime/test micro-task and evidence/docs separately. Continue TASK-04 progression integration; do not mark TASK-04/05 complete.

## TASK-05 checkpoint 3 — regression and evidence (2026-12-03)

- GameScene regression rerun after shared spawn gating: **120/120 PASS**, `ALL CHECKS PASSED`, no runtime errors. Covers manager wiring, physics damage, bounded spawn, per-map legacy stats/timers, intermission/resume, Victory, Game Over, and restart. `GameScene.unity` was opened for the run and not saved. Evidence: `evidence/Task04-05_GameScene_Regression_PostSpawnerGate.txt`.
- Boss support smoke report persisted at `evidence/Task04-05_BossSupport_Smoke.txt`.
- Runtime + Editor runner micro-task committed as `bcdfe3d8` (`fix(balance): manage boss support spawn lifecycle`). Only `EnemySpawner.cs`, `WaveManager.cs`, and `BalancingTestSmokeRunner.cs` were staged.
- Follow-up documentation/evidence commit pending. Keep task open: no upgrade selection loop; no timed full maps 2–4; Boss combat and Elite still blocked.

## TASK-05 checkpoint 4 — full timed farm run (2026-12-03)

- PASS: fresh Editor-hooked Play Mode run observed all 12 farm phases across 4 maps; each timer 40.0s, aggregate 480s/8 minutes. Reached Tundra Boss entry. Moon/Inferno Boss phases were skipped by Editor test hook, and no Boss kill/Victory was inferred.
- PASS: map progression and phase telemetry recorded configured spawn successes/caps for Forest, Moon, Inferno, Tundra. Player was stationary, runtime HP-buffered and did not attack; 0 kills/EXP and Level 1 are expected and this run is not evidence of combat, XP pacing, survival or win rate.
- Evidence: `evidence/Task04-05_TimedAllMaps_Run.txt`; expected blocked-Boss log states appear because Boss prefabs lack combat lifecycle.
- The first exploratory run was excluded: timer smoke started after phase 1 had begun and `RestoreFullHealth()` re-enabled Player damage at map transition. The Editor runner now starts before Play Mode and adds a runtime-only health buffer to isolate timer measurement; no serialized value changed.
- Needs verification: combat-driven EXP/level cadence and all level-up choices/queue/pause-resume; progression persistence under manual play; player-facing full run. Boss/Elite implementation is external/out of scope.
- Current TASK-04 integration gap: no linked live Player loadout selection/level-up system exists in GameScene-derived BalancingTest. Do not treat XP HUD/kill reward alone as full progression integration.

## TASK-04/05 scope update — Boss external dependency (2026-12-03)

- Boss AI/combat/skills/stats/prefab are owned by another teammate and **OUT OF SCOPE / EXTERNAL DEPENDENCY** for this work. Preserve the Boss phase configuration/integration point; do not implement combat or claim a kill/win. The Editor skip hook is test-only.
- Boss and Elite assets do not block EXP/Level, live character integration, upgrades, normal enemy spawn, or four-map farm. Forest remains Boss-free; Moon/Inferno/Tundra retain their final Boss phase.
- Reuse the verified 480s Play Mode timer evidence; no rerun unless timer logic changes. TASK-05 normal farm/spawn is verified within the stationary run's limits; Elite prefab remains external.
- Active continuation is TASK-04: integrate the existing progression choice flow with live Player/enemies and the existing Gun/Melee/Mage controllers without practice-target spawning. XP HUD/reward/curve alone is not acceptance.

## TASK-04 checkpoint — real kill reward and EXP bar (2026-12-03)

- PASS: normal BalancingTest Play Mode (no injected test target/Editor hook) confirmed Player auto-fire defeating a spawned `Enemy_Normal_Brown`; the kill awarded +13 EXP once, total became 22, Player reached Level 2 with 12/15 toward next level. Player later reached HP 0 and Game Over. Evidence: `evidence/Task04-05_RealCombat_EXP_Run.txt`.
- PASS: added an EXP progress bar to BalancingTest's existing Level/EXP HUD. Play Mode showed the current threshold and bar; Console had 0 errors and 0 warnings on the HUD check. Scene was not saved.
- A final source-only cap-bar correction is included in the latest Unity Editor compile (`Tundra build success`, 0.97s); no compile errors were emitted. The HUD's normal mid-level fill was separately observed in Play Mode.
- Still incomplete: `LevelReached` only logs; no queued upgrade-choice UI/pause-resume, live Gun/Melee/Mage loadout integration, Mage EXP bonus verified in this run, or Q/E/R integration. Keep one shared `MageExperience`, do not create a parallel EXP curve.
- Boss is OUT OF SCOPE / EXTERNAL DEPENDENCY and does not block these remaining TASK-04/05 items.

### TASK-04 micro-task — baseline stat growth (2026-12-03)

- `BalancingRunExperience` now applies the existing stat milestones to the live Player in BalancingTest. Level 1 starts with one milestone; Levels 2 and 3 bring Level 4 to 3 milestones, HP 130/130 max, speed multiplier 1.075, damage multiplier 1.300. Editor-only Play Mode smoke PASS; the assertion observed 120 current HP after contact damage, so only Max HP is asserted.
- XP smoke PASS (reward exactly once, curve/overflow, 6,370 EXP cap); GameScene Combat Regression PASS 120/120 after common projectile path changes, with default bullet exactly 10 damage and no runtime errors. Compile PASS at latest Unity Tundra build (Editor.log line 41600). Evidence files are recorded in BALANCING_STATE.md.
- Follow-up Play Mode smoke spawned a real `Bullet` through `WeaponAim.Shoot()` and invoked its trigger callback against a 100 HP Brown enemy; the hit reduced HP to 87, verifying 13 damage with the Level 4 multiplier. This verifies the damage path, not physical travel/collision timing. Full evidence: `evidence/Task04-05_StatGrowthSmoke.txt`. No GameScene, Gameplay, Prefab or serialized combat values were saved/changed.
- Changes belonging to the teammate remain unstaged: `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md`, and interrupted `CombatBalance_baseline_skills.csv`.
- Next active work: implement/reuse the existing class/branch and level-choice flows against live enemies/player without importing practice dummy creation; then focused verification for class choice, upgrade queue and pause/resume. TASK-04 remains INCOMPLETE, TASK-05 farm remains verified for existing scope, Boss remains external.

## TASK-04 micro-task — restart resets progression growth (2026-12-03)

- Updated Editor-only restart smoke to assert the pre-restart run has advanced level/stats and the reloaded run resets map, phase, EXP, total XP, HP, movement multiplier and damage multiplier.
- Play Mode PASS after correcting expected fresh-run baseline: Level 1 applies one existing stat milestone at Start, so reset values are HP 110/110, speed ×1.025, damage ×1.1, statLevels 1, Level 1/0 EXP, Forest phase 0.
- Initial smoke attempt failed because it expected raw Player prefab values (100 HP / ×1). This was a test expectation error, not a gameplay defect; corrected test and reran PASS. Latest Unity source refresh `Tundra build success`, Editor.log line 47004.
- Evidence: `evidence/Task04-05_RestartProgressionReset.txt`. No scene/prefab saved. Commit this Editor runner + evidence/docs only.

## TASK-04 integration audit — live character controller boundary (2026-12-03)

- Reviewed existing path only (no broad repository re-read): `CharacterProgressionTest`'s stage/UI flow binds stats into GunSkillTestArena/MeleeController/MageCombat and awards XP only from its active practice roster.
- `GunSkillTestArena.Awake()` creates its own Player/camera/targets. `MeleeController` operates a preview actor/health and training targets. Mage runtime combat exists but normal progression setup creates/uses its own MageExperience/MageLevelProgression; integrated stats require a `CharacterProgressionTest` reference. Attaching the test manager unchanged would duplicate actors/targets and would not connect enemy-spawner kills to the class progression loop.
- EXP owner and live normal-enemy reward are already `BalancingRunExperience` + `MageExperience`; no parallel XP logic added. Class/branch/core/passive/skill choice UI and Gun/Melee/Mage live control are still INCOMPLETE. This is not Boss-blocked. Next work requires a focused integration seam that accepts the live Player and `EnemySpawner` enemies while preserving standalone practice scenes.
- TASK-05 timer/spawn data remains PASS within existing evidence; 480s farm was not rerun because no timer logic changed. Boss is OUT OF SCOPE / EXTERNAL DEPENDENCY; Elite prefab remains absent/unverified.
- Updated evidence links: `evidence/Task04-05_StatGrowthSmoke.txt`, `evidence/Task04-05_RestartProgressionReset.txt`. Latest Unity refresh/Play Mode restart smoke PASS; no gameplay scene/prefab changed.

## TASK-04 continuation checkpoint — Melee live-enemy adapter smoke

- Unity Edit Mode smoke PASS on BalancingTest: real serialized Brown enemy accepted; synthetic `EnemyHealth` + `SpriteRenderer` target without Rigidbody2D accepted; fallback `PreviewTarget.Shift` moved its Transform by the expected offset. Evidence: `evidence/Task04-05_MeleeLiveEnemyCompatibility.txt`.
- Unity script refresh succeeded before the test (`Tundra build success`, Editor.log line 47705). Smoke output at Editor.log line 47817. Earlier MageRegression exception is unrelated and occurs because Magical.unity was not open.
- Code changes are confined to Melee integrated target binding/fallback and an Editor-only smoke runner. No Scene/Prefab or teammate-owned file changed. This does not verify Melee damage/skills/animation against live spawns.
- Next: design the smallest live character-selection/progression adapter that preserves existing practice scenes and the shared `MageExperience`; inspect exact APIs/UI connection points, then implement a focused integration step and verify it in BalancingTest. Keep live Melee combat and all class/branch/upgrade UX marked incomplete until tested.

## TASK-04 continuation checkpoint — actor integration boundary

- Reviewed scene setup and runtime APIs after the Melee adapter smoke. The practice scene can supply the existing choice UI and controller roots, but the test controllers currently own practice actors/targets. Gun arena creates its own camera/player/pool; progression XP filtering uses those practice targets; Melee owns preview movement and HP. BalancingTest's GameScene Player/spawner are not bound to them.
- Do not copy the roots into BalancingTest and call that integrated: `GameplayCharacterSelectionSetup` is designed for Gameplay and disables its stock Player. BalancingTest needs an explicit live actor/roster seam while preserving practice mode and the single `MageExperience` owner.
- TASK-04 remains incomplete and this integration gap is actionable within TASK-04A/B, not an external Boss dependency. Do not mark class selection, upgrades, skills, or pause/resume as PASS until an actual BalancingTest run proves them.
- Melee adapter compatibility implementation/evidence is committed as `379762dc`. No other changes made by this audit. Teammate-owned dirty `docs/project/STATE.md` remains untouched.

## TASK-04 continuation checkpoint — selected-player binding API

- Implemented dynamic runtime handoff methods: `GameManager.BindPlayerHealth` transfers the death event subscription; `EnemySpawner.BindPlayerActor` changes future spawn references and updates existing melee/ranged targets without resetting enemy stats.
- Unity Edit Mode smoke PASS; evidence `evidence/Task04-05_LivePlayerRebind.txt`. Test proves the methods in isolation but not yet called by character selection in BalancingTest.
- Compile refresh PASS (`Tundra build success`, Editor.log line 47994). No scene/prefab changes; teammate files were not staged.
- Next: expose active actor Transform, PlayerHealth and camera from each existing character controller; call both bind methods on run start/path selection and verify the resulting live spawn/health behavior in BalancingTest.

## TASK-04 continuation checkpoint — live character selection integration

- Scope: TASK-04/05 continues; Boss is OUT OF SCOPE / EXTERNAL DEPENDENCY. Do not block owned work or claim Boss victory.
- Implemented, uncommitted at checkpoint: isolated `BalancingTest.unity` contains the existing Gun/Melee/Mage progression roots; `CharacterProgressionTest.liveRunMode` binds the selected live actor and spawner enemies, reuses the existing `MageExperience` and choice flow. Shared EnemySpawner bind hooks update current/future enemy targets and GameManager health binding.
- Observed in Play Mode (partial): Gun and Mage killed live spawns and advanced EXP; Mage reached the Level 6 upgrade choice. Editor-only synthetic EXP verified choice queue through L15 and resume after the last card. Evidence is in `evidence/Task04-05_LiveCharacterIntegration.txt`.
- Needs verification: Melee kill/EXP/lifesteal, Q/E/R, exact Mage bonus, timer pause, progression persistence after class selection/map transition, and restart after each choice path. Final lifesteal edit still needs fresh compile proof.
- GameScene regression invocation failed its first precondition because BalancingTest was active; no gameplay conclusion. The prior 120/120 GameScene result predates these bind hooks. Rerun only with GameScene active.
- No 480-second timer run repeated. No GameScene/Gameplay/Magical or prefab saved. Teammate dirty MageCombat null-check, lockfile, Unity version, docs/STATE, CSV, and incidental TimeManager must not be staged.
- Next microtask: verify compile and live Melee combat in BalancingTest; retain all current test evidence and avoid redoing established timer tests.

## TASK-04 continuation checkpoint — Melee live roster fix

- Root cause: the live binder queried child `EnemyHealth` components on `EnemySpawner`, but spawned enemies are children of sibling root `Enemies` referenced by the spawner's `enemiesParent`; Melee therefore had no live targets. No damage/stat deficiency caused the observed no-hit run.
- Fix committed next as its own code micro-task: add `EnemySpawner.GetOwnedEnemies()` sourced from `enemiesParent`; use it in `CharacterProgressionTest.BindLiveEnemies`.
- Compile PASS after Assets > Refresh, Editor.log line 52276; no C# errors. Recurring unrelated Unity Pipeline warning: Editor not running automated.
- Play Mode PASS partial: Melee/Sát thủ now visibly hit live spawned Brown enemies; kill XP advanced beyond synthetic L15 and triggered later upgrade choices; Q displayed an effect and 16 damage. Runtime-only damage disable was used to protect the actor during queue setup.
- Needs verification: controlled lifesteal heal, exact repeated basic damage and skill timing, E/R at L28/L40, Mage XP multiplier, pause timer, map persistence after selection, and selected-character restart. Damage/win rate not tested.
- GameScene regression **120/120 PASS**, no runtime errors, after the roster fix; evidence in `evidence/Task04-05_GameScene_Regression_LiveRosterFix.txt`. No GameScene changes saved.
- The 480s farm evidence is reused. Boss is OUT OF SCOPE / EXTERNAL DEPENDENCY and does not block remaining TASK-04/05.
- Next: commit code + regression output; then update this checkpoint with the commit. Continue with controlled lifesteal / unlock checks without broad reruns.

## TASK-04 micro-task — Level 40 queue hook (2026-12-03)

- Extended only the Editor-only `BalancingTestCharacterIntegrationSetup` synthetic progression hook with a Level 40 menu command; the existing Level 15 hook shares the helper. This does not touch serialized gameplay values or runtime builds.
- Unity Assets > Refresh recompiled scripts: `Tundra build success` in 0.68s; no C# compile errors in the refreshed build.
- BalancingTest Play Mode log confirmed: requested Level 40, current Level 40, 4,069 synthetic +1 EXP awards. The level-choice queue appeared (Level 6 observed); synthetic XP is not kill-earned evidence.
- UI automation stalled while attempting rapid multi-card input. E/R level-28/40 cards and casts, queue completion, timer pause/resume remain **Needs verification**. No gameplay failure is inferred from the tool timeout.
- Evidence: `evidence/Task04-05_Level40_QueueHook.txt`. BalancingTest was left in Play Mode at a queued choice; no scene was saved.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**. Do not implement Boss or infer Boss defeat/victory.
- Next: return Unity to Edit Mode without saving runtime state; continue remaining focused TASK-04 checks. Reuse the verified 120/120 GameScene regression and 480-second farm evidence because their relevant logic has not changed.

## TASK-04 micro-task — Q/E/R choice-queue smoke (2026-12-03)

- Added an Editor-only harness that exercises the existing `CharacterProgressionTest.Choose` method through reflection; it does not change runtime gameplay code, serialized scene values, or combat stats.
- Unity refresh compiled successfully: `Tundra build success` in 0.72s. No new C# errors after that build.
- BalancingTest Play Mode PASS: reached Level 40 with synthetic XP; traversed 17 existing choice cards; saw Q stage at L15 (`FirstCore`), E at L28 (`SecondCore`), R at L40 (`Ultimate`); every choice had `Time.timeScale == 0`, and the queue ended with timeScale resumed. Logged actual available cards for each gate.
- Final HUD showed Level 40, Q/E ready and R with 3/3 charges. The test did not cast Q/E/R; skill effects, cooldowns, Mage/Melee Q/E/R behavior remain **Needs verification**. Synthetic XP does not prove kill-earned pacing, and direct method selection does not prove mouse click behavior.
- Evidence: `evidence/Task04-05_ProgressionChoiceSmoke.txt`. BalancingTest Play Mode was stopped without saving.
- A first invocation in Edit Mode was correctly rejected by the hook; this was a test invocation error, not a gameplay failure. The subsequent Play Mode run passed.
- Next: test real skill casts and selected Mage/Melee branches; verify actual wave timer freeze, map transition persistence, Mage XP multiplier, and Melee lifesteal. Keep using existing regression/timer evidence unless related logic changes.

### TASK-04 micro-task — Mage EXP bonus smoke (2026-12-03)

- Resumed from the existing BalancingTest Editor harness; verified branch `codex/task-04-05-exp-map-integration` and kept unrelated dirty teammate files unstaged.
- Unity Editor 6000.3.25f1 compiled the corrected Editor harness successfully (`Tundra build success`, Editor.log line 57134). Earlier transient compile errors in that log predate the successful build.
- BalancingTest Play Mode PASS: selected Mage and Hỏa through the existing Level 4 progression choice, then observed `MageExperience.ExperienceMultiplier=1.2`, matching `1 + GameplayProgressionRules.MageBonusXpAtSelection` (`1.2`). Evidence: `evidence/Task04-05_MageXpBonusSmoke.txt`; runtime log line 57833.
- XP was synthetic to open Level 4 selection. This verifies selection applies the Mage multiplier and resumes the existing choice flow; it does **not** verify multiplier application to real kill-earned XP or measured level pacing.
- Editor-only test hook and evidence committed as `29bc065a` (`test(balance): verify mage experience bonus`). No scene/prefab/runtime gameplay values changed or saved.
- Update: older TASK-04 entries that list Mage bonus as wholly unverified are superseded for selection-to-multiplier application only. Real enemy XP multiplication remains **Needs verification**.
- Current dirty teammate-owned files remain unstaged: `Assets/Scripts/Weapon/MageCombat.cs`, `Packages/packages-lock.json`, `ProjectSettings/ProjectVersion.txt`, `docs/project/STATE.md`, and `evidence/CombatBalance_baseline_skills.csv`.
- Next focused work: verify Melee lifesteal, then selected-character map persistence/restart and timer pause/resume. Reuse the committed 480s farm and 120-check GameScene regression unless relevant logic changes.

### TASK-04 micro-task — Mage kill-earned EXP multiplier (2026-12-03)

- Added an Editor-only BalancingTest Play Mode smoke that selects the existing Mage/Hỏa path, rebinds the existing live spawn roster, defeats one owned spawned normal enemy, and compares actual cumulative EXP delta to the existing base reward × Mage multiplier.
- Initial invocation exposed a harness reflection binding mistake (`GetOwnedEnemies()` is public); the invocation stopped before the kill assertion. The lookup was corrected, Unity recompiled, and a fresh Play Mode run passed.
- PASS evidence: `evidence/Task04-05_MageKillXpSmoke.txt`; log line 58951: base reward 9, Mage multiplier 1.2, expected award 11, actual delta 11, living enemy was in active roster. The level-4 setup XP was synthetic; the single enemy defeat and XP delta were real Play Mode. This proves the existing XP reward path once, not long-term level pacing across all maps.
- Compile PASS: `Tundra build success`, Editor.log line 58681. No runtime exception in successful sample; recurring Unity Account API network/focus warning is environmental.
- Test hook/evidence committed as `459342ca` (`test(balance): verify mage kill experience`). No scene/prefab/runtime gameplay changes were made or saved.
- Next: measure Melee lifesteal with a controlled live hit, then check progression persistence/restart and pause/timer interaction. Reuse map timer and GameScene regression evidence while their logic remains unchanged.

### TASK-04 micro-task — Melee lifesteal focused live-damage smoke (2026-12-03)

- Added an Editor-only BalancingTest Play Mode runner selecting Melee/Sát thủ, then invoking the existing `MeleeController.ApplyTrainingDamage` with a runtime PreviewTarget bound to a living spawned enemy.
- PASS: active roster true; Melee damage 26; Sát thủ lifesteal 10%; Player HP 90→92; enemy HP 37→11; expected floor(26×0.1)=2 and actual heal=2. Evidence: `evidence/Task04-05_MeleeLifestealSmoke.txt`; Editor.log line 59404.
- Compile PASS (`Tundra build success`, line 59076). Console had no error; one environmental Unity warning. Play Mode stopped without saving the scene.
- This confirms the existing live damage/lifesteal method path only. The hit was invoked by the isolated harness; ordinary key input, animation/hitbox synchronization, and sustained survivability remain **Needs verification**.
- Test harness/evidence committed as `c52d5d28` (`test(balance): verify live melee lifesteal`).
- Next: verify the current progression instance retains Level/EXP/class/branch/skills across map transition, resets on restart, and pauses farm timer while the choice UI is open. Do not repeat the existing 480s farm unless timer logic changes.

### TASK-04/05 continuation — map handoff and upgrade timer pause (2026-12-03)

- Boss AI/combat/skills/stats/prefab are **OUT OF SCOPE / EXTERNAL DEPENDENCY**, owned by another teammate. This does not block XP/Level, class integration, upgrades, ordinary enemy spawn, four-map farm, or restart work. Preserve only the existing Boss-phase connection point; never infer a Boss kill or victory.
- BalancingTest Play Mode PASS: selected Mage/Hỏa remained Level 4 with 0 current EXP and 1.2 XP multiplier after existing WaveManager phase advancement moved Forest→Moon; actor moved X=0→Moon center X=35. Level-4 setup XP was synthetic, and the test directly invoked the existing phase-advance method, so natural phase timing is not verified.
- BalancingTest Play Mode PASS: while upgrade choice was open, `Time.timeScale=0`, the choice remained open, and `WaveManager.RemainingTime` stayed `32.459` over 1.25 seconds of Editor real time. XP to open the choice was synthetic; mouse selection/manual resume were not exercised.
- Selected-actor binding through MapManager and integrated Melee position synchronization on relocation are committed with Editor-only hooks/evidence as `559408b2` (`fix(balance): persist selected actor across maps`). Mage relocation was directly tested; Melee relocation remains Needs verification.
- Evidence: `evidence/Task04-05_MapAndTimerPauseSmoke.txt`. Compile PASS (`Tundra build success`, Editor.log 60302); result log lines 60103 and 60563. No scene/prefab saved.
- Rerun GameScene CombatRegression because shared MapManager/progression scripts changed. Reuse the verified 480-second farm run; timer/spawn logic did not change. Keep teammate-owned dirty files unstaged.
- Next: verify remaining isolated UI/lifecycle paths and related regressions; do not integrate test classes into GameScene or expand into Boss work.

### Regression attempt status after map handoff change (2026-12-03)

- Opened `GameScene.unity` in Edit Mode and attempted `Tools > Brotato > Run Combat Regression` after shared MapManager/progression changes.
- The first UI selection landed on the BalancingTest XP smoke command instead; its guard rejected the invocation because the active scene was GameScene. This is an invalid test invocation, not a gameplay failure. No fresh CombatRegression result was produced.
- The Unity menu item is clipped below the current display bounds. Keyboard navigation through the Editor automation connector then timed out; the runner did not report a completed test. Keep the prior 120/120 result as historical evidence only, and mark regression after commit `559408b2` **Needs verification**.
- Existing 480-second farm evidence remains reusable because farm timer/spawn logic did not change. No scene was saved and no additional test hook was triggered successfully.

## TASK-04/05 checkpoint — post-handoff GameScene regression (2026-12-03)

- Re-ran the exact `Tools > Brotato > Run Combat Regression` command with GameScene active after the MapManager/selected-player handoff change. Result: **120/120 PASS**, `ALL CHECKS PASSED`, zero runtime errors. Evidence: `evidence/Task04-05_GameScene_Regression_PostMapHandoff.txt`.
- This supersedes the earlier failed menu-invocation attempt. It validates the unchanged GameScene legacy combat/map loop, not selected Gun/Melee/Mage integration.
- Unity returned to Edit Mode; no saved scene/prefab changed. Reused the 480-second phase run because timer/spawn code is unchanged.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**. Next focused gap: verify the selected Melee actor follows the map relocation event and retains progression, then update status.

## TASK-04 checkpoint — selected Melee relocation (2026-12-03)

- Added an Editor-only BalancingTest smoke using the existing Melee class/branch choice and WaveManager phase advance; no gameplay script or serialized scene value changed.
- Play Mode **PASS**: Melee/Sát thủ actor moved Forest→Moon X=0→35; Level/EXP stayed 4/0 and multiplier 1.0. Evidence: `evidence/Task04-05_MeleeMapPersistenceSmoke.txt`.
- Setup EXP was synthetic; phases advanced directly, so natural timing and full-map combat are not covered. This closes the Melee relocation-only verification gap; actual Melee sustained combat/UI input remain outstanding.
- Latest compile succeeded (`Tundra build success`, Editor.log 63022) and the scene was stopped without saving. Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**.

## TASK-04 checkpoint — selected-class restart and XP listener (2026-12-03)

- Added an Editor-only smoke to the existing BalancingTest test utility. It selects Melee/Sát thủ, restarts through GameManager, checks the fresh progression/map state and kills one owned normal spawn.
- Play Mode **PASS**: one progression owner and one MageExperience instance after restart; class reset, Level 1/0 XP, Forest phase 0; one spawned-enemy kill yielded exactly 8 EXP once. Evidence: `evidence/Task04-05_SelectedClassRestartSmoke.txt`.
- Setup EXP was synthetic, but the scene reload, enemy defeat and XP event were live. Compile passed (`Tundra build success`, Editor.log 63759); no scene/prefab saved. Normal mouse choice UI and sustained play still need verification.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**. No timer/spawn logic changed, so the committed 480-second run remains reusable.

## TASK-04 checkpoint — real progression UI smoke (2026-12-03)

- BalancingTest Play Mode: clicked the existing Level 4 class choice (Mage), Hỏa branch, and one visible upgrade card; the normal choice UI advanced to the next queued card.
- Existing Editor-only progression smoke then used synthetic XP and completed the queue through Level 40; Console PASS reported 14 choices, pause at every choice, and queue cleared. This does not prove kill-earned pacing.
- Sent Q/E/R with GameView focused. Effects were visible after the combined inputs, but the HUD still showed skills ready and the inputs were not isolated; individual cast/effect/damage/cooldown remain **Needs verification**.
- Console showed 0 errors / 0 warnings at observation. Play Mode was stopped without saving. Evidence: `evidence/Task04-05_Progression_UI_Input_Smoke.txt`.
- Mouse input is now verified for class, branch, and one upgrade card only; all queue cards and all class/skill branches are not claimed as manually clicked. Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**.

## TASK-04 checkpoint — integrated Mage Q/E/R cast (2026-12-03)

- Added an Editor-only smoke that invokes the existing `CharacterProgressionTest.TryCast` path and measures the existing Mage cooldowns. No runtime gameplay source or serialized values were changed.
- BalancingTest Play Mode **PASS** for the selected Mage/Hỏa branch at Level 40: Q/E/R each returned accepted; Q and E cooldown delta were 5.00s each; R had 11.49s remaining 0.5s after invocation. Console output is preserved in `evidence/Task04-05_MageQERCastSmoke.txt`.
- Mage class/branch selection and synthetic Level 40 choices set up the case. This proves one integrated Mage branch's method path and cooldown start only. Keyboard binding, measured combat effect/damage, cooldown completion, other Mage elements, Gun/Melee branches and sustained combat remain **Needs verification**.
- Unity compile passed (`Tundra build success`, Editor.log). Play Mode stopped without saving. Boss stays **OUT OF SCOPE / EXTERNAL DEPENDENCY**.

## TASK-04/05 scope status checkpoint (2026-12-03)

- Owned progression and farm systems have focused implementation and Play Mode evidence; see the current status table at the end of `BALANCING_STATE.md`.
- No Boss AI/combat/stats/prefab work is in scope. Existing final Boss-phase connection points stay; Editor-only bypasses do not count as Boss kills or wins. Elite prefab remains an external asset dependency.
- Remaining verification: real input-to-Q/E/R mapping and effects beyond Mage/Hỏa, sustained kill-earned progression/survivability with each selected class, and natural timer-driven handoff. The 480-second timer data remains reusable because no timer code changed.
- A separate per-key desktop input attempt on Mage/Hỏa did not yield an unambiguous cooldown/effect observation; it is recorded as **Needs verification**, not a gameplay failure: `evidence/Task04-05_KeyboardInput_Attempt.txt`.
- Latest owned commit: `e33a140c test(balance): verify Mage QER casts in Play Mode`. Branch: `codex/task-04-05-exp-map-integration`.
- Unrelated teammate working-tree files remain untouched and unstaged: `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md`, `CombatBalance_baseline_skills.csv`.

## TASK-04 micro-task — Mage Q/E/R Input System event route (2026-12-03)

- Resumed the isolated Editor-only input smoke already in progress. Unity 6000.3.25f1 compiled the harness successfully (`Tundra build success`, Editor.log line 67849).
- BalancingTest Play Mode **PASS** for Mage/Hỏa at Level 40: separately queued synthetic Q/E/R Input System key-down events and passed them through the existing `CharacterProgressionTest.Update`; Q=5.00s, E=5.00s, R=12.00s cooldown start. Result: `evidence/Task04-05_MageQERInputEventSmoke.txt`, Editor.log line 68276.
- Unity Console filtered to the result showed zero errors; one overall warning was present and not attributed to this smoke. Unity returned to Edit Mode without saving the scene.
- This closes the isolated input-event route check for Mage/Hỏa, not physical keyboard delivery, effects, cooldown completion, other Mage elements, Gun/Melee branches, or sustained combat. Editor-only runner changes only; no runtime code or serialized gameplay value changed.
- Verified referenced commits `8d819e24` (480-second farm run) and `1db6aaa6` (farm evidence); reuse them, do not rerun while timer logic is unchanged. Current branch remains `codex/task-04-05-exp-map-integration`. Teammate dirty files remain untouched and unstaged.

## TASK-04/05 scope audit checkpoint (2026-12-03)

- At the time of this checkpoint the latest owned commit was `460d8750 test(balance): verify Mage QER input events`; follow-up progression-retention verification is committed as `92088cc0`.
- No in-scope implementation blocker is known. Progression, three class paths, live spawn XP, upgrade gates/queue/pause, map retention/restart, four-map farm configuration, ordinary spawn telemetry, and related regression each have focused evidence. Do not rerun the 480-second timer test unless timer logic changes.
- Known evidence limits: no uninterrupted eight-minute combat run; kill-earned level-50 pacing is unknown; selected-class natural 120-second Forest handoff was not combined into one run; physical keyboard delivery and all non-Mage/Hỏa skill branches/effects remain Needs verification. These limitations do not make Boss work a blocker.
- Boss AI/combat/skills/stats/prefab and missing Elite prefab remain OUT OF SCOPE / EXTERNAL DEPENDENCY. Keep Forest without Boss and Moon/Inferno/Tundra final-phase connection points. No gameplay scene/prefab/stat or teammate-owned change was edited or committed.
- Unity MCP unavailable; Unity Editor Play Mode evidence was used. Unity is in Edit Mode, and teammate dirty files remain unstaged.

## TASK-04 micro-task — Mage map persistence through WaveManager.Update (2026-12-03)

- Modified only the Editor-only BalancingTest persistence smoke to send three synthetic N key-down events through the existing `WaveManager.Update`, instead of directly invoking the private `AdvanceMapPhase` method.
- Compile PASS (`Tundra build success`, Editor.log line 68645). BalancingTest Play Mode PASS (line 69110): selected Mage/Hỏa relocated Forest→Moon, actor X 0→35, Level/EXP stayed 4/0, multiplier stayed 1.2. Evidence: `evidence/Task04-05_MageMapPersistence_UpdateSmoke.txt`.
- This covers the phase-end update path and progression relocation with accelerated synthetic events; it does not prove natural 40-second expiry, kill-earned Level 4 selection, combat survival, or any Boss outcome. Unity returned to Edit Mode without saving the scene.

## TASK-04 micro-task — Mage skill and upgrade retention across map (2026-12-03)

- Expanded the Editor-only selected-Mage smoke to resolve Level 4→40 choices, snapshot class/branch, Q/E/R, stat/branch upgrade counts and passives, then advance Forest phases via synthetic N events through `WaveManager.Update`.
- Compile PASS (`Tundra build success`, Editor.log line 69544). Play Mode PASS (line 69927): Forest→Moon; Level/EXP 40/0, Mage multiplier 1.7, Mage/Hỏa, Q/E/R `0/1/0`, stat levels 28, branch levels 25 and passives `3/1/1/3` preserved. Evidence: `evidence/Task04-05_MageProgressionRetentionSmoke.txt`.
- Setup XP and phase-end events were synthetic; natural timer expiry and equivalent full-state snapshots for Gun/Melee remain Needs verification. Scene was stopped without saving.
- Current latest owned commit: `92088cc0 test(balance): verify progression retained across maps`.
