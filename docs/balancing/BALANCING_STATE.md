# TASK-01 — Market benchmark (2026-12-02)

## Trạng thái

Đã khảo sát nguồn tham khảo và đối chiếu với `GameScene` ở nhánh `main`, commit `c77117ae`. **Chỉ nghiên cứu; chưa chốt thông số cân bằng, chưa sửa gameplay/Scene/Prefab/script, chưa chạy Play Mode.** TASK-01 hoàn thành; TASK-02 (đề xuất và thử cân bằng) chưa bắt đầu.

## Mốc thực tế của dự án

- Scene chơi chính `Assets/Scenes/GameScene.unity` có **1 wave x 4 map** Forest/Moon/Inferno/Tundra, mỗi map 30 giây; nghỉ 2 giây giữa map. Tổng thời gian gameplay theo đồng hồ là 120 giây, cộng 6 giây nghỉ nếu chuyển đủ ba lần, chưa tính menu/tải scene. Mỗi map chỉ đổi prefab quái thường theo màu, cùng cấu hình HP 10, tốc độ 2 unit/giây, tối đa 10 con sống và thử spawn mỗi 1,5 giây. Một quái Brown được đặt sẵn ở Forest. Cap 10 là số đang sống, không phải tổng số spawn.
- Player: 100 HP, tốc độ 5 unit/giây, đạn 10 damage, bắn tự động mỗi 0,2 giây, miễn sát thương 0,75 giây sau hit. Quái cận chiến mới sinh: 10 HP, gây 10 damage/hit; `EnemyGrowth` tăng HP tối đa 2% và damage 1% mỗi giây nó còn sống (tối đa 60 giây). Chuyển map hồi đầy máu. GameScene **không có EXP, lên cấp hay nâng cấp Player**; các hệ đó hiện ở scene thử `Gameplay.unity`/`Magical.unity`.
- Tỷ lệ ban đầu: HP quái / damage một viên = **1** (một viên trúng giết quái mới sinh); HP Player / damage một hit = **10** nếu không hồi máu; tốc độ quái / Player = **0,4**. Nhịp thử spawn 0,67 lần/giây so với nhịp bắn tối đa 5 viên/giây; đây không phải tỷ lệ kill thực tế vì còn ngắm trượt, thời gian đạn bay, cap sống và quái tăng trưởng.
- `docs/gameplay/GAME_DESIGN.md`/`docs/project/DECISIONS.md` mô tả MVP 3 wave 30/30/45 giây với cap 10/15/30; **không khớp dữ liệu serialized hiện tại**. Khi triển khai cần xác nhận nhóm muốn 1 wave mỗi map hay nhiều wave mỗi map. Giá trị trong Scene là mốc khảo sát hiện tại.

## Benchmark thị trường

| Game | Khung lượt chơi / wave đã xác minh | Mật độ, độ khó và tiến trình | Giới hạn số liệu |
| --- | --- | --- | --- |
| **Brotato** | Nhà phát triển mô tả wave dài **20–90 giây**, lượt chơi **dưới 30 phút**. Wiki cộng đồng ghi **20 wave** cho lượt thường; số này chưa được xác nhận từ nguồn nhà phát triển. | Vũ khí tự bắn; vật liệu, EXP, vật phẩm và shop giữa wave làm sức mạnh Player tăng theo lượt. Có tùy chỉnh HP/damage/speed quái. Thích hợp tham khảo nhịp wave ngắn và khoảng nghỉ rõ. | Trang chính thức không cung cấp bảng HP/damage/speed, số hit để hạ quái hoặc spawn/giây theo wave. Không chuyển trực tiếp độ dày quái sang project một súng không nâng cấp. [Nguồn: trang Steam của nhà phát triển](https://store.steampowered.com/app/1942280/Brotato/), [wiki cộng đồng](https://brotato.wiki.spellsandguns.com/Waves). |
| **Vampire Survivors** | Nguồn Steam của nhà phát triển mô tả game sống sót theo thời gian và tăng sức mạnh qua lựa chọn; thành tựu chính thức có mốc **30 phút** ở một số stage. | Áp lực đến từ lượng quái lớn và sức mạnh Player có thể tăng mạnh. Phù hợp tham khảo **nhịp áp lực theo mốc thời gian**, không lấy số lượng quái làm mục tiêu cho GameScene hiện tại. | Không xác minh được một lịch spawn/HP/damage/speed chính thức áp dụng chung cho mọi stage hoặc số hit tiêu chuẩn; stage và vũ khí khác nhau. [Nguồn: trang Steam](https://store.steampowered.com/app/1794680/Vampire_Survivors/), [thành tựu Steam](https://steamcommunity.com/stats/1794680/achievements/). |
| **HoloCure** | Trang nhà phát triển xác nhận chiến đấu với các đợt fan liên tục và chọn vũ khí/vật phẩm. **Mốc 20 phút/boss của Stage Mode chỉ tìm thấy ở wiki cộng đồng**, cần kiểm chứng trực tiếp trong game nếu dùng làm số liệu thiết kế. | Nhiều build và vật phẩm nâng sức mạnh trong lượt; thích hợp tham khảo cách phân biệt stage theo quái và áp lực. | Không có nguồn nhà phát triển đủ chi tiết để xác nhận số wave, spawn/giây, tỷ lệ HP/damage/speed hoặc hit-to-kill. [Nguồn: trang Steam](https://store.steampowered.com/app/2420510/HoloCure__Save_the_Fans/), [wiki cộng đồng — độ tin cậy thấp hơn](https://holocure.wiki.gg/wiki/Stage). |
| **20 Minutes Till Dawn** | Nhà phát triển xác nhận mục tiêu sống sót **20 phút**; mô tả phiên chơi **10–20 phút**. | Ngắm theo hướng, tăng sức mạnh bằng EXP/nâng cấp, vũ khí và rune; gần với cơ chế ngắm chuột của project, nhưng project tự bắn và chưa có nâng cấp. | Không xác minh được lịch spawn, HP/damage/speed hay số hit chuẩn từ trang chính thức. Không áp tỷ lệ quái của một lượt 20 phút có nâng cấp vào lượt 2 phút cố định. [Nguồn: trang Steam của nhà phát triển](https://store.steampowered.com/app/1966900/20_Minutes_Till_Dawn/). |

**Kết luận đối chiếu:** Các game tham khảo thay đổi *cả áp lực quái lẫn năng lực Player* trong một lượt. Vì GameScene hiện giữ damage và tốc độ Player cố định, tăng đồng thời HP quái, mật độ và tốc độ theo đường cong dài của chúng có nguy cơ vượt quá khả năng dọn quái. Không có một tỷ lệ HP/damage hay spawn/giây chung, đáng tin để sao chép giữa bốn game.

## Nguyên tắc phù hợp cho bước sau (chưa phải đề xuất chỉ số)

1. Dùng `ceil(enemy HP / damage mỗi viên)` để theo dõi số viên tối thiểu hạ quái mới sinh; đo thêm thời gian hạ quái thật trong Play Mode. Phân biệt quái mới sinh và quái đã tăng trưởng.
2. Dùng `enemySpeed / playerSpeed`, `playerHP / enemyDamage`, số quái còn sống theo thời gian và số hit Player thực nhận để đánh giá sức ép. Kiểm tra riêng tác động của việc hồi đầy HP khi đổi map.
3. Tăng độ khó có kiểm soát bằng các trường sẵn có `duration`, `maxEnemiesAlive`, `enemyHealth`, `spawnInterval`, `enemySpeed`; thay từng nhóm chỉ số và thử đủ thời lượng. Ghi rõ cap sống khác tổng spawn.
4. Ưu tiên lộ trình ngắn, có thể hoàn thành với một súng và không có EXP. Chỉ dùng bốn quái màu hiện được nối vào GameScene; cung thủ và boss không nằm trong phạm vi cân bằng hiện tại.

## Chưa xác minh / tiến độ tiếp theo

- **Needs verification:** tốc độ kill, số hit Player chịu, số quái sống/trên màn, tỷ lệ thắng và cảm giác khó khi chơi đủ 4 map. Chưa chạy Unity/Play Mode trong TASK-01.
- **Unknown:** bảng chỉ số và spawn chính thức, đồng nhất theo wave của bốn game tham khảo. Không suy diễn số hit-to-kill từ video hoặc wiki chưa đối chiếu phiên bản.
- Trước TASK-02, nhóm cần chốt cấu trúc màn mong muốn vì tài liệu 3 wave khác Scene 1 wave x 4 map. Sau đó lập mốc thử theo tỷ lệ trong project và Play Mode, không chép chỉ số thị trường.

## TASK-01B — Baseline của `Gameplay.unity` (2026-12-02)

**Phạm vi:** đọc `Assets/Scenes/Gameplay.unity`, các prefab/script liên quan và so với `GameScene.unity`; chưa chỉnh gameplay. Scene lưu root Gun (`GunSkillTestArena`), Melee (`MeleeController`), Mage (`MageCombat`/`MageLoadout`) và `CharacterProgressionTest`. Ba root nhân vật ban đầu bất hoạt, manager bật hệ được chọn. Player/Camera/Enemy cũ bất hoạt; Enemy 100 HP đặt trong các sân preview không đồng nghĩa quái của lượt chơi chính. Scene không có `EnemySpawner`, `WaveManager`, `MapManager` hay `GameManager`.

### Chỉ số đang có trong sân thử

| Thành phần | HP / di chuyển | Đòn thường, nhịp và sát thương gốc | Ghi chú |
| --- | --- | --- | --- |
| Gun | `Player.prefab`: 100 HP, tốc độ 5, miễn sát thương 0,75 giây | `GunSkillWeapon`: súng cơ bản 10 damage/0,5 giây; Shotgun 3 viên, 13 damage/viên, 1,25 giây/loạt; SMG 5 viên cơ bản, 10 damage/viên, cách 0,32 giây trong loạt rồi chờ 1,2 giây; Rocket 18 damage/viên, 1,75 giây. | Gun arena tạo Player, súng, camera và bia **lúc chạy**; các nhánh/nâng cấp có thể đổi thông số sau chọn. Không dùng nhịp 0,2 giây của `WeaponAim` trong GameScene. |
| Melee | HP mô phỏng 100 trong `MeleeController`, `freeMoveSpeed` serialized 3,6; miễn hit tích hợp 0,75 giây | Đòn thường tự động khi có bia trong tầm; 7 damage mỗi lần chạm cơ bản, timeline 0,9 giây (có thể có nhiều lần chạm/chiêu và hệ số nhánh). | Ba nhánh Sát thủ/Đao sĩ/Kiếm khí; nhịp thực phụ thuộc animation, cự ly và nâng cấp, nên **0,9 giây không phải DPS cố định**. |
| Mage | Scene serialize 100 HP, tốc độ 5, miễn sát thương 0,75 giây | Chu kỳ auto theo hệ: Hỏa 0,8 giây (đòn gốc 20), Băng 1 giây (15), Quang 2,5 giây (8 mỗi nhịp), Ám 1 giây (hit gốc 8 và hiệu ứng nguyền). | `MageLoadout` serialize các rank ban đầu bằng 0; sát thương thực phụ thuộc số mục tiêu, nhịp, DoT và skill. Hệ khởi động được manager chọn qua UI. |
| Bia/quái thử | Scene có Enemy nâu đặt sẵn 100 HP, tốc độ 2, melee 10 damage, cooldown 1,5 giây, windup 0,35 giây, tăng trưởng HP 2%/giây và damage 1%/giây. | Sân tích hợp sinh từ prefab Brown: tối đa 8 bia thường, bia đầu 50 HP và các bia còn lại 100 HP; chế độ bền 100 HP/bia; boss giả 1500 HP, boss tấn công giả 2500 HP, tốc độ boss tấn công 2,7. | Khi sinh bia, mã **gỡ `EnemyMeleeAttack`**; bia thường di chuyển chỉ gây 10 damage khi chạm qua `CharacterProgressionTest`. Boss giả tấn công dùng `GunLabBoss` thêm lúc chạy (đòn 12/20), không phải prefab boss của GameScene. |

Nguồn cục bộ: `Gameplay.unity`, `Assets/Prefabs/Player/Player.prefab`, `Assets/Scripts/Weapon/GunSkills/{GunSkillTestArena,GunSkillWeapon,GunLabBoss}.cs`, `Assets/Prefabs/Player/Melee/Scripts/{MeleeController,MeleeSkillController}.cs`, `Assets/Scripts/Weapon/MageCombat.cs`, `Assets/Scripts/Core/CharacterProgressionTest.cs`.

### EXP, cấp và sức mạnh Player

- `CharacterProgressionTest` tạo **một** `MageExperience` chung lúc chạy; Scene không lưu component EXP. Mã hiện đặt cấp tối đa **50**, ngưỡng lên cấp kế `10 + 5 × (cấp hiện tại − 1)`, giữ EXP dư. EXP quái thường trong danh sách sân thử bằng `ceil(MaxHealth × 0,25)` nếu prefab không ghi thưởng riêng; 50 HP → 13 EXP, 100 HP → 25 EXP. Boss giả không thưởng. Mage sau chọn nhánh được +20% EXP, thêm 2 điểm phần trăm ở mỗi mốc chỉ số nhánh; Gun/Melee không có bonus EXP này.
- Tại các mốc `GivesStats` trong `GameplayProgressionRules`, mỗi mốc cộng **10% HP gốc, 2,5% tốc độ gốc, 10% damage gốc** theo tổng số mốc; mốc đầu là cấp 1. Chọn hệ và nhánh ở cấp 4; nâng nhánh ở 6/12/24/32/45, lõi Q ở 15, lõi E ở 28, chiêu R ở 40; một số cấp mở bị động. Gun có chí mạng ban đầu 30% sau chọn nhánh (+1 điểm phần trăm/mốc nhánh, cap 65%, damage ×1,5); Melee có hút máu 10% (+0,75 điểm phần trăm/mốc nhánh, cap 35%). Nâng nhánh Melee có các bước +8% lực đòn, +6% nhịp và +4% tầm mỗi bậc, tối đa 5.
- **Đối chiếu serialized/source:** `Gameplay.unity` còn lưu `xpPerEnemyHp: 1`, `xpToLevelTwo: 10`, `xpIncreasePerLevel: 2`, `levelLimit: 6` và các trường lõi `+15 HP/+7%`/5 rank. Các trường này **không còn được khai báo** trong `CharacterProgressionTest` hiện tại; logic dùng các hằng `GameplayProgressionRules` nêu trên. `AttackSpeedMultiplier` dùng chung hiện trả về **1**, nên không có buff tốc độ auto chung +7% như tài liệu cũ. Cooldown kỹ năng tích hợp: Gun Q 4 giây/E 6 giây, R theo chiêu (Lốc hồi lượt 12 giây, Mưa thiên thạch/Lồng đạn 5 giây, Trụ 7 giây); Melee Q/E 5 giây/R 12 giây; Mage Hồi phục/Sóng xung kích 5 giây, Trọng lực 12 giây, các R 12 giây (mốc bắt đầu hồi tùy chiêu). Đây là cooldown kỹ năng, không phải chu kỳ auto.
- **Needs verification:** hành vi thực trong Unity Editor sau khi deserialize Scene có trường cũ, các HP sau mốc cấp 1/chọn hệ, sát thương từng nhánh, nhịp đánh và tỷ lệ EXP khi bia đứng yên. Source `OnPracticeEnemyDied` không kiểm tra cờ `targetsMove`, nên mô tả cũ “bia đứng yên cho 0 EXP” có thể đã lỗi thời. Chưa Play Mode trong TASK-01B.

### So sánh Scene và phương án TASK-02

| | `Gameplay.unity` | `GameScene.unity` |
| --- | --- | --- |
| Mục đích | Sân thử ba hệ, lựa chọn, EXP/cấp/skill và bia sinh lại sau khi chết | Scene chính của nhóm, vòng chơi 4 map với timer, spawn ngoài camera, cap sống, thắng/thua và chơi lại |
| Quái/mật độ | Prefab Brown và bia giả có vị trí, số lượng cố định tối đa 8; không có wave hay spawn liên tục | Bốn màu quái theo map, tối đa 10 con sống, thử spawn mỗi 1,5 giây; hiện 1 wave 30 giây/map |
| Tái sử dụng | Công thức chỉ số/EXP/nhánh và các controller Gun/Melee/Mage để **đo sức mạnh từng hệ** | `WaveManager`, `EnemySpawner`, `MapManager`, `GameManager` và prefab quái để **đo áp lực và hoàn thành lượt thực tế** |

**Nếu chỉ chọn một bản sao `BalancingTest.unity` cho kiểm thử tích hợp, đề xuất sao chép `GameScene.unity`.** Nó giữ đúng luồng spawn, map, timer và điểm tích hợp cuối; bản sao Gameplay sẽ phải dựng lại những cơ chế đó. **Giới hạn:** bản sao GameScene hiện chỉ đo được Player/súng cũ; chưa thể đại diện Gun/Melee/Mage có EXP và nâng cấp. Dùng `Gameplay.unity` hiện có để đo riêng đường tăng sức mạnh các hệ, rồi chỉ so sánh với vòng chơi chính sau khi nhóm quyết định cách tích hợp. Không tạo scene trong TASK-01B.

**Đánh giá lại TASK-01:** kết luận “không có nâng cấp” chỉ đúng cho `GameScene`, không đúng cho sân thử `Gameplay`. Vì thế các nguyên tắc thị trường về tăng sức mạnh song song với tăng áp lực quái **có liên quan nếu** ba hệ được tích hợp sau này; mức +10% HP/damage mỗi mốc và các skill có thể đổi số hit-to-kill đáng kể. Chưa dùng đường tăng trưởng 50 cấp của sân thử để đặt wave trong GameScene vì hai scene chưa nối với nhau. TASK-01B hoàn thành; TASK-02 chưa bắt đầu.

## TASK-02 — Thiết kế cân bằng (2026-12-02; chưa triển khai)

**Phạm vi hai phép đo tách biệt:** lấy `Gameplay.unity` để thiết kế chỉ số Gun/Melee/Mage trước bia Brown; lấy `GameScene.unity` để thiết kế bốn map, spawn và lượt sống sót với **Player/súng cũ**. Không coi kết quả của hai sân là cân bằng gameplay sau tích hợp. Các game ở TASK-01 cho nguyên tắc nhịp tăng áp lực và sức mạnh song song; không sao chép HP, damage hoặc mật độ của chúng.

### A. Player và Enemy trong `CombatBalanceTest` dự kiến

Các giá trị đề xuất là **mốc gốc trước khi áp mốc chỉ số cấp 1**, không phải kết quả Play Mode; mã hiện cộng chỉ số ngay tại cấp 1. DPS lý tưởng giả định tất cả đòn trúng *một* bia; AoE, hiệu ứng, di chuyển, đạn trượt và thời gian gọi skill chưa tính.

| Hệ / chỉ số | Hiện tại | Đề xuất thử | Vai trò và mục tiêu |
| --- | --- | --- | --- |
| Gun | 100 HP, tốc độ 5; pistol 10/0,5 giây = 20 DPS; sau chọn nhánh có crit 30%, ×1,5 | **Giữ** HP/tốc độ/đòn cơ bản/crit; Q 4 giây, E 6 giây và R theo từng chiêu giữ nguyên | Cơ động, tầm xa, nhắm chính xác; crit cho DPS kỳ vọng khoảng 23 sau chọn nhánh, trước tăng damage theo cấp. |
| Melee | 100 HP, tốc độ 3,6; khoảng 7 damage mỗi contact cơ bản, timeline 0,9 giây; hút máu 10% sau chọn nhánh | **110 HP, tốc độ 4,2, 9 damage/contact**; giữ hút máu, Q/E 5 giây, R 12 giây | Chịu rủi ro áp sát đổi lấy HP/hút máu. Nếu một chu kỳ có hai contact trúng, DPS lý tưởng khoảng 20; phải đo số contact thực, không mặc định luôn đạt 20. |
| Mage | 100 HP, tốc độ 5; auto Hỏa 20/0,8 giây = 25 DPS; Băng 15/1; Quang 8/nhịp, chu kỳ 2,5; Ám hit 8/1 + curse | **90 HP, tốc độ 5, Hỏa 16/0,8 giây = 20 DPS**; tạm giữ Băng/Quang/Ám và cooldown Q/E/R hiện có | Sát thương diện rộng/khống chế đổi lấy HP thấp; Băng/Quang/Ám phải đo cả hiệu ứng, không cân bằng chỉ bằng hit đầu. |
| Bia/quái thường | Brown tạo lúc chạy: bia đầu 50 HP, còn lại 100 HP; tốc độ 2; 10 damage khi chạm, Player miễn hit 0,75 giây. Prefab tăng HP 2%/giây, damage 1%/giây; `EnemyMeleeAttack` bị gỡ khỏi bia sinh. | **Giữ** 50/100 HP, tốc độ 2, contact 10 và tăng trưởng để có cùng mốc so sánh; đo riêng bia mới sinh và bia sống lâu. | TTK lý tưởng bia 50 HP khoảng 2–3 giây, bia 100 HP khoảng 4–6 giây ở cấp thấp, tùy hệ/nhánh. Boss giả 1500/2500 HP và đòn 12/20 chỉ để stress test, không dùng làm chuẩn TTK quái thường. |

| Chỉ số tiến trình chung | Hiện tại | Đề xuất thử | Lý do |
| --- | --- | --- | --- |
| EXP / level | `ceil(HP quái × 0,25)`; ngưỡng `10 + 5 × (level − 1)`; tối đa 50; Mage +20% EXP sau nhánh và +2 điểm phần trăm/mốc nhánh | **Giữ** trước phép thử; ghi số kill để đạt cấp 4/15/28/40 | Đổi EXP cùng lúc với damage khiến khó quy nguyên nhân. Cấp 4 mới chọn hệ/nhánh; cấp 15/28/40 mở Q/E/R. |
| Mỗi mốc `GivesStats` | +10% HP gốc, +2,5% tốc độ gốc, +10% damage gốc; tốc độ auto chung ×1 | **+5% HP gốc, +1% tốc độ gốc, +5% damage gốc; giữ tốc độ auto chung ×1** | Có 38 mốc tới cấp 50: hệ số HP/damage từ 4,8× còn 2,9×, tốc độ từ 1,95× còn 1,38× nếu nhận đủ mốc; tránh đường tăng trưởng quá mạnh trước khi có enemy scaling tương ứng. Skill/nhánh vẫn tạo khác biệt. |
| Nâng nhánh/skill | Gun crit, Melee hút máu/nhịp/tầm, Mage hệ nguyên tố và cooldown riêng | **Giữ** trước phép thử; không thêm buff attack speed chung | Đo DPS, TTK và HP sau cấp 4, 15, 28, 40 cho từng nhánh trước khi đổi tiếp. |

**Mục tiêu kiểm thử A:** với ba cấu hình đại diện Gun pistol, Melee trúng đủ hai contact và Mage Hỏa, DPS đơn mục tiêu cơ bản cùng bậc **18–24** trước crit/skill, TTK bia 50 HP **2–3 giây** và bia 100 HP **4–6 giây** khi trúng đều ở cấp thấp; độ lệch DPS không quá khoảng **25%** khi so cùng cấp và cùng điều kiện. Băng/Quang/Ám và các nhánh Gun có đánh đổi về AoE, khống chế hoặc số mục tiêu nên cần đo riêng. Sau cấp 15 đo thêm AoE, CC, hút máu, TTK và HP nhận sát thương; không ép ba hệ có cùng DPS khi lợi ích kỹ năng khác nhau. Melee cần sống sót qua áp sát thường xuyên hơn, Mage phải có khoảng trống né, Gun thắng bằng tầm và độ ổn định. Đây là tiêu chí thử, **Needs verification** bằng các lượt có số hit và điều kiện giống nhau.

### B. Map và số quái trong `WaveBalanceTest` dự kiến

| Phương án | Thời lượng gameplay tham chiếu | Đánh giá |
| --- | --- | --- |
| **4 map × 1 wave — chọn** | Đề xuất 30/35/40/45 giây = **150 giây**, khoảng 156 giây tính ba lần nghỉ 2 giây | Giữ cấu trúc hiện tại, phù hợp Player GameScene không lên cấp; mỗi biome là một nấc áp lực. Cần cấu hình wave riêng theo map bằng mở rộng nhỏ ở `MapManager`/`WaveManager`. |
| 4 map × 2 wave | Nếu mỗi wave 30 giây: 240 giây + 14 giây nghỉ | Tăng số lần dừng, trong khi Player không nhận nâng cấp; mảng wave hiện lặp lại ở cả bốn map. |
| 4 map × 3 wave | Nếu dùng mốc 30/30/45 mỗi map: 420 giây + 22 giây nghỉ | Giữ đúng bộ 3 wave trong tài liệu cũ nhưng lặp bốn lần, kéo dài 7 phút mà Player chính không tăng sức mạnh; hoãn đến khi tích hợp tiến trình. |

| Map / wave duy nhất | Duration | Enemy HP lúc sinh | Enemy damage/hit | Enemy speed | Spawn interval | Max alive | Tổng quái dự kiến* |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Forest / 1 | 30 giây | 15 | 10 | 2,0 | 1,8 giây | 8 | tối đa ~18, gồm 1 quái đặt sẵn |
| Moon / 1 | 35 giây | 20 | 10 | 2,1 | 1,5 giây | 10 | tối đa ~24 |
| Inferno / 1 | 40 giây | 25 | 10 | 2,2 | 1,25 giây | 12 | tối đa ~32 |
| Tundra / 1 | 45 giây | 30 | 10 | 2,3 | 1,0 giây | 14 | tối đa ~45 |

*Cột cuối là **trần lượt spawn theo đồng hồ** xấp xỉ `ceil(Duration / Interval)` (Forest cộng quái đặt sẵn), **không phải tổng kill bảo đảm**: cap sống, 16 lần thử chọn vị trí và thứ tự frame có thể làm số thực thấp hơn. Tổng trần khoảng 119 con; cần đo thực. GameScene dùng cùng một prefab cận chiến theo màu ở mỗi map; `EnemySpawner` ghi đè HP/speed từ wave. Damage 10 giữ chung vì `WaveSettings` **không có trường damage**; đổi damage theo map sẽ cần thêm code, không nằm trong phương án tối thiểu. Với đạn 10 damage của Player chính, HP mới sinh tương ứng ít nhất **2/2/3/3 viên trúng**; `EnemyGrowth` có thể tăng số viên cần khi quái sống lâu.

**Mục tiêu kiểm thử B:** quái sống đồng thời thường khoảng 3–6 ở Forest, 6–10 ở Tundra, không vượt cap 8/10/12/14; áp lực tăng từng map nhưng Player có khoảng né. Ghi HP **ngay trước hồi đầy khi đổi map**: Forest còn 70–100, Moon 55–85, Inferno 40–70, Tundra 30–60 ở lượt thắng. Mục tiêu tham khảo là khoảng 60–75% lượt thắng sau khi người thử đã quen điều khiển; tối thiểu 20 lượt đủ thời lượng, báo cả độ phân tán giữa người chơi. Các ngưỡng này là tiêu chí quan sát, chưa là bằng chứng cân bằng. Không dùng EXP/skill từ Gameplay để biện hộ cho mật độ của GameScene.

### C. Hai scene thử và vị trí chỉnh khi triển khai sau này

- **`CombatBalanceTest.unity` từ `Gameplay.unity`: khả thi** để đo ba hệ/EXP/upgrade trong sân cô lập. Chỉnh trên bản sao và mã hiện có khi TASK sau cho phép: `MeleeController.integratedMaximumHealth`/`playerDummyHp`/`freeMoveSpeed`, hệ số damage contact cơ bản trong `MeleeSkillController`, `Mage` `PlayerHealth.maxHealth` ở Scene, damage Hỏa trong `MageCombat`, và `GameplayProgressionRules.HealthPerStatLevel`/`MovementPerStatLevel`/`DamagePerStatLevel`. `GunSkillWeapon`/prefab Player giữ nguyên ở vòng đầu. Tránh chỉnh prefab Brown dùng chung chỉ để làm bia dễ hơn. Các trường EXP/lõi cũ trong Scene không điều khiển source hiện tại.
- **`WaveBalanceTest.unity` từ `GameScene.unity`: khả thi** để đo spawn/map/vòng thắng thua đúng bản chính. Chỉnh các giá trị `WaveSettings` serialized của `WaveManager` trên bản sao; để bốn map có thông số khác nhau, cần **mở rộng tối thiểu cấu hình sẵn có** trong `MapManager.MapSettings` và cách `WaveManager` chọn `CurrentSettings` theo map, rồi gán qua Inspector. Giữ `EnemySpawner.ConfigureForWave`, bảng prefab theo map và `EnemyMeleeAttack.damage` 10. Không cần hệ thống spawn mới, ScriptableObject mới hay boss.
- Kết quả A chứng minh cân bằng tương đối **giữa ba hệ trong sân bia**; kết quả B chứng minh cân bằng **vòng chơi súng cũ**. Chưa thể gọi hai kết quả đó là cân bằng sau tích hợp Gun/Melee/Mage vào `GameScene`. Tích hợp không thuộc TASK-02.

**Giới hạn:** chưa tạo scene thử, chưa sửa chỉ số, chưa compile/Play Mode, chưa đo hit rate/DPS/HP/win rate. Mốc cấp 50 và các chỉ số cũ trong Scene cần xác nhận trực tiếp ở Unity trước khi triển khai. TASK-02 hoàn thành ở mức thiết kế; các số trong hai bảng là giả thuyết để thử, chưa được phê duyệt làm luật gameplay ổn định.

## TASK-01C — Tiến trình cấp và nhịp quái (2026-12-02; chỉ khảo sát/thiết kế)

**Nguồn đang chạy trong `Gameplay.unity`:** `CharacterProgressionTest` tạo `MageExperience` lúc Play và gọi `ConfigureCurve(10, 5, 50)` từ `GameplayProgressionRules`. Ngưỡng từ cấp `L` lên `L+1` là `5L+5` EXP; tổng EXP từ đầu lượt để **đạt** cấp `L` là `5(L−1)(L+2)/2`. EXP dư được giữ qua cấp. Đạt cấp 50 cần **6.370 EXP**, sau đó EXP không tăng thêm. Các khóa `xpPerEnemyHp: 1`, `xpIncreasePerLevel: 2`, `levelLimit: 6` còn lưu trong scene là dữ liệu cũ không điều khiển logic hiện tại.

| Cấp đạt | EXP tích lũy | EXP lên cấp tiếp | Cấp đạt | EXP tích lũy | EXP lên cấp tiếp |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 0 | 10 | 26 | 1.750 | 135 |
| 2 | 10 | 15 | 27 | 1.885 | 140 |
| 3 | 25 | 20 | 28 | 2.025 | 145 |
| 4 | 45 | 25 | 29 | 2.170 | 150 |
| 5 | 70 | 30 | 30 | 2.320 | 155 |
| 6 | 100 | 35 | 31 | 2.475 | 160 |
| 7 | 135 | 40 | 32 | 2.635 | 165 |
| 8 | 175 | 45 | 33 | 2.800 | 170 |
| 9 | 220 | 50 | 34 | 2.970 | 175 |
| 10 | 270 | 55 | 35 | 3.145 | 180 |
| 11 | 325 | 60 | 36 | 3.325 | 185 |
| 12 | 385 | 65 | 37 | 3.510 | 190 |
| 13 | 450 | 70 | 38 | 3.700 | 195 |
| 14 | 520 | 75 | 39 | 3.895 | 200 |
| 15 | 595 | 80 | 40 | 4.095 | 205 |
| 16 | 675 | 85 | 41 | 4.300 | 210 |
| 17 | 760 | 90 | 42 | 4.510 | 215 |
| 18 | 850 | 95 | 43 | 4.725 | 220 |
| 19 | 945 | 100 | 44 | 4.945 | 225 |
| 20 | 1.045 | 105 | 45 | 5.170 | 230 |
| 21 | 1.150 | 110 | 46 | 5.400 | 235 |
| 22 | 1.260 | 115 | 47 | 5.635 | 240 |
| 23 | 1.375 | 120 | 48 | 5.875 | 245 |
| 24 | 1.495 | 125 | 49 | 6.120 | 250 |
| 25 | 1.620 | 130 | 50 | 6.370 | — |

**EXP từ quái:** `OnPracticeEnemyDied` chỉ thưởng khi quái thuộc danh sách bia thường đang hoạt động và `targetMode == Dummies`. `EnemyHealth.experienceReward >= 0` ghi đè; nếu là `−1` thì thưởng `ceil(MaxHealth × 0,25)`: bia 50 HP → 13 EXP, 100 HP → 25 EXP. Boss giả không thưởng trong chế độ boss. `MaxHealth` có thể tăng theo thời gian, nên thưởng thực tế theo HP tại lúc chết có thể cao hơn. Gun/Melee nhận 1×; Mage sau chọn nhánh nhận 1,2×, thêm 0,02× mỗi mốc chỉ số nhánh, làm tròn từng lần nhận bằng `Mathf.RoundToInt`. Vì vậy bảng tích lũy trên là **EXP thực nhận**, không phải tổng EXP gốc từ quái.

**Mốc chọn hiện có, không đổi:** cấp 4 (45 EXP) chọn hệ/nhánh; cấp 6/12/24/32/45 chọn nâng cấp nhánh; cấp 8/11/14/19/23/30/34/37 chọn bị động; cấp **15 (595 EXP) chọn lõi Q**, **28 (2.025) chọn lõi E**, **40 (4.095) chọn chiêu R**. Mốc Q/E/R mở bảng chọn kỹ năng, **không cộng một lượng sát thương cố định chung**; hiệu quả phụ thuộc hệ, nhánh và lá chọn. `GivesStats` cộng ở 38 cấp, kể cả cấp 1: tại cấp 15/28/40/50 đã nhận lần lượt 10/19/28/38 mốc; mỗi mốc hiện là +10% HP gốc, +2,5% tốc độ gốc, +10% damage gốc, không tự cộng attack speed chung. Nâng nhánh Melee có +8% lực đòn, +6% nhịp, +4% tầm mỗi bậc; Gun được crit sau chọn nhánh, Melee được hút máu, Mage có bonus EXP. Đây là sức mạnh **theo mã hiện tại**, không phải số đề xuất TASK-02.

### Phân bổ bốn map để thử sau khi có tích hợp

| Map | Mục tiêu cuối map | EXP thực nhận cần tích lũy | Tăng thêm trong map | Mốc người chơi nhận |
| --- | ---: | ---: | ---: | --- |
| Forest | cấp 15 | 595 | 595 | Chọn nhánh cấp 4, nâng nhánh/bị động; Q ở cuối map |
| Moon | cấp 28 | 2.025 | 1.430 | Nâng nhánh/bị động; E ở cuối map |
| Inferno | cấp 40 | 4.095 | 2.070 | Nâng nhánh/bị động; R ở cuối map |
| Tundra | cấp 50 | 6.370 | 2.275 | Nâng nhánh cấp 45; đạt trần trước hoặc gần cuối map |

Đây là mốc **sau tích hợp EXP vào lượt bốn map**; không phải mục tiêu khả thi của `GameScene` hiện tại. Q/E/R nếu chỉ đạt đúng lúc map kết thúc sẽ có ít thời gian dùng trong map đó; khi thử cần xem xét cho đạt trước đoạn cao trào cuối map (ví dụ khoảng 75–85% thời lượng), nhưng **không đổi cấp mở khóa**. Nếu EXP không chuyển tiếp giữa map, bảng này không áp dụng.

### Tham khảo PvZ và đề xuất nhịp spawn

[Readme chính thức của EA cho Plants vs. Zombies](https://akamai.cdn.ea.com/eadownloads/u/f/manuals/GAME-PVZ/en_US_readme.html) mô tả quái tiến tới theo các đợt ngày càng mạnh, gợi ý dùng đầu màn để xây nguồn lực, và Survival có các mốc “flag” tăng áp lực rồi cho chọn lại cây. **Suy luận thiết kế cho game này:** mở mỗi map thưa, tăng vừa ở giữa, dồn ở cuối; Tundra có cao trào không boss. PvZ không công bố khoảng giây spawn cố định trong nguồn này, nên các số sau là mốc thử riêng, không sao chép PvZ.

Để tiến trình 50 cấp **có khả năng** diễn ra với đường EXP hiện tại, đề xuất một lượt tích hợp **4 × 120 giây = 8 phút** (chưa tính nghỉ/chọn nâng cấp). Mỗi map chia ba pha 40 giây; cap sống dự kiến 8/10/14/18. Tiếp tục dùng `EnemySpawner`/`WaveManager`; đổi interval theo pha cần điều khiển cấu hình hiện có theo thời gian, chưa có trong `GameScene`. Khoảng spawn/đếm bên dưới là **ý tưởng thử sau tích hợp**, không thay thế phương án 150 giây của TASK-02 cho GameScene súng cũ.

| Map | Interval đầu / giữa / cuối (giây) | Lượt spawn tối đa xấp xỉ trong 120 giây* | EXP/kill **đề xuất** | Kill tối thiểu để đạt mốc map** | Tỷ lệ kill tối thiểu xấp xỉ |
| --- | --- | ---: | ---: | ---: | ---: |
| Forest | 2,6 / 1,8 / 1,5 | 66 | 13 | 46 | 70% |
| Moon | 1,9 / 1,4 / 1,2 | 85 | 23 | 63 | 74% |
| Inferno | 1,6 / 1,25 / 1,0 | 97 | 29 | 71 | 73% |
| Tundra | 1,45 / 1,2 / 0,9 | 107 | 29 | 79 | 74% |

\* Tính `ceil(40/interval)` từng pha, cộng lại; là **trần lượt thử spawn**, không bảo đảm quái xuất hiện. Cap sống, vị trí spawn thất bại, chuyển pha và quái chưa chết đều có thể giảm số thực. Tổng trần khoảng **355 quái**, yêu cầu tối thiểu **259 kill** theo phép tính tuần tự ở bảng (46×13 = 598; +63×23 = 2.047; +71×29 = 4.106; +79×29 = 6.397 EXP). Khoảng **96 quái không bị tiêu diệt** đã được tính trong trần này; đây là dư địa thiết kế, không phải kết quả đo. Mỗi map cần đo số spawn/kill và sửa pha nếu cap cản tiến trình.

\** Giả định Gun/Melee 1× EXP, EXP và cấp giữ qua map, nhận đúng thưởng cố định theo map. Giá trị 13/23/29/29 **chưa tồn tại trong prefab hoặc GameScene** và cao hơn EXP mặc định theo HP của bảng TASK-02 (4/5/7/8); dùng `EnemyHealth.experienceReward` là điểm cấu hình sẵn có để cân nhắc sau này, cần kiểm tra phạm vi prefab dùng chung. Mage có bonus EXP và có thể đạt mốc sớm hơn; ba hệ cần đo riêng để tránh Mage vượt tiến trình. Tốc độ kill và khả năng sống ở cap cuối phải kiểm chứng trước khi chốt. Không tạo Boss hay cơ chế spawn mới trong TASK-01C.

**Khoảng cách với bản 150 giây TASK-02:** trần spawn của bản đó khoảng 119; nếu toàn bộ đều chết và EXP theo HP đề xuất 15/20/25/30 thì tổng gốc tối đa khoảng `18×4 + 24×5 + 32×7 + 45×8 = 776`, chỉ vừa đạt cấp 17 (ngưỡng 760), chưa kể cap làm giảm spawn. Với 75% kill thì khoảng 543 EXP, quanh cấp 14. Đây là phép chiếu giả định **nếu** nối EXP vào GameScene; hiện GameScene **không thưởng EXP**. Do đó không thể đồng thời giữ 150 giây, EXP mặc định và yêu cầu 50 cấp. Nếu muốn giữ 150 giây, phải thử một đường cong EXP/thưởng khác, nhưng TASK-01C chưa đề xuất thay đổi để tránh chốt vội.

**Needs verification:** kiểm tra trong Play Mode `Gameplay.unity` EXP thực nhận khi tăng trưởng HP, làm tròn bonus Mage, thời gian chọn lõi và số kill từng hệ; trong bản sao GameScene sau tích hợp, kiểm tra cap, spawn thành công, level tại 75–85% từng map, tỷ lệ đạt cấp 50 và khả năng sống cuối Tundra. **Unknown:** việc chuyển EXP/HP qua map sau tích hợp, hệ nào là Player chính và thời lượng lượt 8 phút có được nhóm chấp thuận hay không. Hiện `Gameplay.unity` không có Wave/Spawn liên tục; `GameScene.unity` không có `CharacterProgressionTest`/EXP/nâng cấp, nên chưa thể kiểm nghiệm tiến trình 50 cấp trong lượt thật. TASK-01C dừng ở tài liệu; không chỉnh gameplay hay thực hiện bước triển khai TASK-02.

## TASK-02 — Phương án thiết kế cuối theo yêu cầu 4 map/Boss (2026-12-02; chưa triển khai)

**Phạm vi hiệu lực:** phần này thay thế **đề xuất** 150 giây của TASK-02 trước và lịch 8 phút của TASK-01C; các bảng cũ vẫn là lịch sử khảo sát, không phải hai cấu hình cần triển khai đồng thời. Chỉ có 4 map. Forest có quái thường/tinh anh, **không Boss**; Moon, Inferno, Tundra dành đoạn cuối cho Boss. Không giả định Boss cho EXP. Công thức `5L+5`, trần cấp 50 và các mốc chọn ở TASK-01C giữ nguyên. Đây là **số để thử sau tích hợp**, chưa phải chỉ số Inspector hay kết quả Play Mode.

### Quyết định về thời lượng, wave và mốc cấp

- Chọn **1 wave liên tục/map**, trong đó Forest có **3 pha spawn × 40 giây**; ba map sau có **3 pha spawn × 40 giây + 1 pha Boss mục tiêu 45 giây**. Tổng kế hoạch **615 giây = 10 phút 15 giây** chưa kể nghỉ/chọn nâng cấp và thời gian vượt mốc Boss. `Spawn Batch = 1` ở mọi pha; cao trào tạo bởi interval ngắn dần và tăng tỷ lệ elite, không cần dồn nhiều quái vào cùng frame. Một Boss duy nhất được gọi riêng ở đầu pha cuối của mỗi map 2–4.
- **8 phút là quá gấp để lấy 6.370 EXP từ quái thường/elite và chừa ba trận Boss:** nếu vẫn chia 120 giây/map với Boss chiếm 30 giây, mỗi map sau chỉ còn 90 giây dọn quái; Inferno/Tundra sẽ đòi khoảng 0,8–0,9 kill/giây ở mục tiêu TASK-01C, sát trần dọn quái đơn mục tiêu của pistol trước khi tính đạn trượt, elite và né Boss. Thêm 45 giây/map Boss giữ 120 giây farm mỗi map mà không đẩy spawn quá dày.
- Phần **45 giây Boss là ngân sách TTK/màn hình**, không được tự động công nhận thắng nếu Boss còn sống. Mục tiêu hạ Boss sau khoảng 20–35 giây; nếu chưa hạ đúng mốc phải xác định cách xử lý overtime/game over trong bước tích hợp. Chưa có điều kiện Boss death trong `WaveManager` hiện tại.

| Mốc | EXP tích lũy tối thiểu | Thời điểm mục tiêu | Ý nghĩa |
| --- | ---: | --- | --- |
| Cấp 4 | 45 | Forest pha đầu | Chọn hệ/nhánh |
| Cấp 15 | 595 | Cuối Forest, trước khi vào Moon | Chọn lõi Q; dùng suốt Moon |
| Cấp 28 | 2.025 | Trước Boss Moon | Chọn lõi E, thử trong Boss Moon |
| Cấp 40 | 4.095 | Trước Boss Inferno | Chọn R, thử trong Boss Inferno |
| Cấp 50 | 6.370 | Trước Boss cuối Tundra | Đầy đủ build ở Boss cuối |

Các mốc bị động/nâng nhánh khác giữ như TASK-01C. Kế hoạch cần EXP/cấp **tiếp tục qua map**; hiện `GameScene` chưa làm việc đó. Nếu cấp thực đến chậm, ưu tiên điều chỉnh EXP reward hoặc số spawn thành công trong pha thường; không dời mốc lõi và không trông cậy EXP Boss.

### Chỉ số combat và ngân sách quái

| Đối tượng | Hiện tại đã khảo sát | Đề xuất gốc để thử (trước bonus cấp) | Lý do / giới hạn |
| --- | --- | --- | --- |
| Gun | 100 HP, speed 5, pistol 10/0,5 giây; crit 30% ×1,5 sau chọn nhánh | **Giữ**; skill/cooldown hiện có giữ | Tầm xa, DPS pistol lý tưởng 20 trước cấp/crit, nhưng cần tính tỷ lệ đạn trúng. |
| Melee | 100 HP mô phỏng, speed 3,6, 7/contact, timeline 0,9 giây | 110 HP, speed 4,2, 9/contact; cooldown/nhánh giữ | Hai contact trúng/chu kỳ ≈20 DPS lý tưởng; chỉ là giả định phải đo animation/hit thực. HP và hút máu bù rủi ro áp sát. |
| Mage | 100 HP, speed 5; Hỏa 20/0,8 giây, các hệ Băng/Quang/Ám có hiệu ứng khác | 90 HP, speed 5; Hỏa 16/0,8 giây; các hệ/cooldown khác tạm giữ | Hỏa ≈20 DPS đơn mục tiêu trước cấp; AoE/CC và bonus EXP là lợi thế riêng, cần đo vượt cấp. |
| Bonus mốc `GivesStats` | 38 mốc, mỗi mốc +10% HP gốc, +2,5% speed gốc, +10% damage gốc | **Thử** +5% HP, +1% speed, +5% damage gốc/mốc; không đổi EXP curve/mốc lõi | Ở cấp 15/28/40/50 có 10/19/28/38 mốc, hệ số damage 1,50/1,95/2,40/2,90; đây là hệ số đề xuất, chưa chạy. |
| Quái thường Forest/Moon/Inferno/Tundra | GameScene hiện cùng cấu hình wave, 10 HP/2 speed/10 damage qua prefab; chưa có EXP trong lượt | HP **15/25/35/45**, damage **10**, speed **2,0/2,1/2,2/2,3**, EXP **13/23/29/29** mỗi kill | EXP là **ghi đè đề xuất**, không suy ra từ HP×0,25. Ở mốc cấp đầu mỗi map, pistol Gun cần khoảng 2/2/2/2 hit thường nếu không crit/tăng trưởng; tính lại từ số damage thực khi thử. |
| Elite bốn map | Thư mục `Assets/Prefabs/Enemy/Elite/{Green,Red,Snow}` chỉ có `.meta`, không có prefab elite; Forest cũng chưa xác minh elite | **Ngân sách dự kiến:** HP 30/50/70/90, damage 15/hit, speed 1,8/1,9/2,0/2,1, EXP 26/46/58/58; số elite 4/5/6/7 | Gấp đôi HP và EXP quái thường, chậm hơn nhưng hit đau hơn; **chưa có đối tượng để chỉnh hay kiểm chứng**. Nếu elite khác thiết kế này, tính lại toàn bộ XP/TTK. |
| Boss Moon/Inferno/Tundra | Có prefab `SkeletonBoss`, `LavaGolemBoss`, `YetiBoss` dạng asset với `MageBossMarker`, **không thấy `EnemyHealth`, damage hay EXP serialized**; GameScene chưa nối Boss | **Chỉ ngân sách:** 1 Boss/map, TTK mục tiêu 20–35 giây cho cả ba hệ, 45 giây là thời gian thử, không tính EXP Boss | Không chốt HP/damage/speed hay ánh xạ prefab→map cho tới khi có hành vi và chỉ số thật. Không dùng Boss giả 1500/2500 HP ở Gameplay làm số thực. |

**Kiểm tra năng lực dọn quái bằng số lý tưởng, chưa phải phép thử:** trước skill/crit, Gun pistol, Melee giả định hai contact, Mage Hỏa lần lượt khoảng **20/20/20 DPS** ở gốc; ở cấp 15/28/40 theo hệ số damage đề xuất là khoảng **30/39/48 DPS** (Gun có crit sau cấp 4 nên kỳ vọng cao hơn). TTK lý tưởng quái thường 25/35/45 HP ở ba map sau khoảng **0,8/0,9/0,94 giây theo DPS**; với Gun, 2 viên trúng cách nhau 0,5 giây và giới hạn thông lượng khoảng 1 kill/giây nếu không có skill, chưa gồm đạn trượt, hoạt ảnh, tầm, enemy growth, AoE và né. Elite 2× HP tiêu thụ tương ứng khoảng 2× thời gian/sát thương. Mục tiêu đo: ít nhất ~70% quái thường và ~50% elite được hạ ở pha farm; mỗi hệ đạt Q/E/R/50 đúng mốc mà không cần Boss EXP, không bị quái sống áp sát quá cap. Mage có bonus EXP sau nhánh nên cần theo dõi riêng cấp đến sớm; không mặc định ba hệ nhận EXP bằng nhau. HP sống sót, kill rate và TTK Boss chỉ chốt bằng Play Mode.

### Bảng cấu hình map/wave và nhịp spawn **đề xuất**

Mỗi hàng là **pha trong cùng một wave của map**, không phải wave mới. `HP/Dmg/Speed/EXP` ghi `thường; elite`; Boss không nằm trong bốn chỉ số đó. `Tổng` là trần xấp xỉ `ceil(Duration / Interval) × Batch`, gồm số elite dự kiến trong ngoặc; không phải số sinh/giết bảo đảm. Boss phase chỉ tính quái hỗ trợ, cộng **1 Boss riêng** ở ba map cuối. Cap Boss phase chỉ tính quái hỗ trợ, Boss có ngân sách sống riêng. Mốc cấp ở cột cuối là **mục tiêu quan sát**, không bảo đảm từ timer.

| Map / wave / pha | Duration | HP T;E | Dmg T;E | Speed T;E | EXP T;E | Spawn interval | Batch | Max alive T+E | Tổng thường+elite dự kiến | Cấp/mốc mục tiêu |
| --- | ---: | --- | --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| Forest / 1 / đầu | 40s | 15;30 | 10;15 | 2,0;1,8 | 13;26 | 2,6s | 1 | 5 | ~16 (0 E) | ≥4, chọn nhánh |
| Forest / 1 / giữa | 40s | 15;30 | 10;15 | 2,0;1,8 | 13;26 | 1,8s | 1 | 7 | ~23 (1 E) | ~11 |
| Forest / 1 / cuối | 40s | 15;30 | 10;15 | 2,0;1,8 | 13;26 | 1,5s | 1 | 8 | ~27 (3 E) | ≥15, Q |
| Moon / 1 / đầu | 40s | 25;50 | 10;15 | 2,1;1,9 | 23;46 | 1,8s | 1 | 7 | ~23 (0 E) | ~19 |
| Moon / 1 / giữa | 40s | 25;50 | 10;15 | 2,1;1,9 | 23;46 | 1,3s | 1 | 10 | ~31 (1 E) | ~23 |
| Moon / 1 / cuối | 40s | 25;50 | 10;15 | 2,1;1,9 | 23;46 | 1,1s | 1 | 12 | ~37 (4 E) | ≥28, E |
| Moon / 1 / Boss | ~45s* | 25;50 | 10;15 | 2,1;1,9 | 23;46 | 6s | 1 | **3 hỗ trợ** | ~8 hỗ trợ + **1 Boss** | dùng Q+E |
| Inferno / 1 / đầu | 40s | 35;70 | 10;15 | 2,2;2,0 | 29;58 | 1,55s | 1 | 9 | ~26 (0 E) | ~31 |
| Inferno / 1 / giữa | 40s | 35;70 | 10;15 | 2,2;2,0 | 29;58 | 1,2s | 1 | 13 | ~34 (2 E) | ~35 |
| Inferno / 1 / cuối | 40s | 35;70 | 10;15 | 2,2;2,0 | 29;58 | 0,95s | 1 | 16 | ~43 (4 E) | ≥40, R |
| Inferno / 1 / Boss | ~45s* | 35;70 | 10;15 | 2,2;2,0 | 29;58 | 7,5s | 1 | **4 hỗ trợ** | ~6 hỗ trợ + **1 Boss** | dùng Q+E+R |
| Tundra / 1 / đầu | 40s | 45;90 | 10;15 | 2,3;2,1 | 29;58 | 1,4s | 1 | 11 | ~29 (0 E) | ~43 |
| Tundra / 1 / giữa | 40s | 45;90 | 10;15 | 2,3;2,1 | 29;58 | 1,1s | 1 | 16 | ~37 (2 E) | ~46 |
| Tundra / 1 / cuối | 40s | 45;90 | 10;15 | 2,3;2,1 | 29;58 | 0,8s | 1 | 20 | ~50 (5 E) | ≥50 |
| Tundra / 1 / Boss cuối | ~45s* | 45;90 | 10;15 | 2,3;2,1 | 29;58 | 7,5s | 1 | **5 hỗ trợ** | ~6 hỗ trợ + **1 Boss** | build cấp 50 |

\* Boss phase: thời lượng để cân thử, **kết thúc khi Boss bị hạ**, không mặc định kết thúc vì timer; không chốt hành vi timeout. Spawn hỗ trợ chỉ quái thường, **không thêm elite trong Boss phase**. Nếu Boss giết chậm, cần giới hạn tổng hỗ trợ hoặc dừng hỗ trợ sau 45 giây để tránh tích lũy vô hạn. Đầu/giữa/cuối tăng dần như nguyên tắc PvZ ở TASK-01C; cap sống và batch 1 giữ cao trào có kiểm soát.

### Kiểm tra ngân sách EXP và số quái

Tổng pha farm dự kiến **66/91/103/116 = 376** quái (gồm **4/5/6/7 = 22 elite**). Giả định **70% quái thường, 50% elite** bị hạ; làm tròn xuống số kill từng map. Quái hỗ trợ Boss và Boss **không cần** để đạt mốc. `EnemyGrowth`/bonus Mage cũng chưa cộng, để phép tính bảo thủ.

| Map | Farm spawn thường+elite | Kill giả định thường+elite | EXP map (thường + elite) | EXP tích lũy | Mốc cần đạt |
| --- | ---: | ---: | ---: | ---: | ---: |
| Forest | 62+4 | 43+2 | 43×13 + 2×26 = **611** | **611** | ≥595 → cấp 15 |
| Moon | 86+5 | 60+2 | 60×23 + 2×46 = **1.472** | **2.083** | ≥2.025 → cấp 28 |
| Inferno | 97+6 | 67+3 | 67×29 + 3×58 = **2.117** | **4.200** | ≥4.095 → cấp 40 |
| Tundra | 109+7 | 76+3 | 76×29 + 3×58 = **2.378** | **6.578** | ≥6.370 → cấp 50 |

Như vậy cần khoảng **256 kill/376 lượt spawn farm**; khoảng **120 quái không bị tiêu diệt** đã nằm trong dự toán. Pha Boss thêm tối đa khoảng **20 quái hỗ trợ** và **3 Boss**, thành ~399 quái/lượt nếu mọi lần thử spawn thành công. Các mốc chỉ dư 16/58/105/208 EXP khi tới thời điểm Boss, nên chỉ cần hụt vài lần spawn/kill là có thể lỡ lõi. Khi test nên đo phân bố level ở **đầu Boss**, không chỉ cuối map. `Max alive` có thể chặn spawn khiến tổng thực < bảng; EXP của elite chưa có prefab nên toàn bộ phép tính là **giả thuyết thiết kế**.

### Môi trường kiểm thử và điều chưa xác minh

1. **`CombatBalanceTest.unity`** (bản sao Gameplay, chưa tạo): đo từng hệ Gun/Melee/Mage ở các cấp 1/15/28/40/50, DPS/TTK, HP nhận, số hit/contact, AoE, cooldown Q/E/R, crit/hút máu và bonus EXP Mage. Bia cố định không đại diện spawn trong lượt chính.
2. **`ProgressionBalanceTest.unity`** (bản sao Gameplay hoặc bản thử tích hợp khi có, chưa tạo): cấp EXP có kiểm soát để xác nhận bảng 6.370, EXP dư, thứ tự chọn nhánh/bị động/Q/E/R, sức mạnh sau mỗi mốc và thời gian dừng chọn thẻ. Gameplay hiện không có wave nên chưa đo tốc độ lên cấp theo thời gian tại đây.
3. **`WaveBalanceTest.unity`** (bản sao GameScene, chưa tạo): đo spawn thành công/kill/cap/HP sống và Boss phase theo từng map. **Trước tích hợp**, scene này chỉ kiểm thử Player/súng cũ và spawn; **sau tích hợp EXP, ba hệ, elite và Boss**, mới kiểm chứng được đường 50 cấp trong lượt thật. Việc tích hợp không thuộc TASK-02.

**Điểm sửa về sau, chưa được thực hiện:** `GameplayProgressionRules` cho bonus stat và `CharacterProgressionTest`/`MageExperience` cho tiến trình ba hệ; `EnemyHealth.experienceReward` cho thưởng prefab nếu phù hợp; `WaveManager.WaveSettings`/`EnemySpawner`/`MapManager.MapSettings` cho cấu hình theo map và pha. `WaveSettings` hiện **chưa có** damage, EXP, batch hay pha theo thời gian; `EnemySpawner` hiện spawn một con/lần và cùng HP/speed wave, nên elite riêng cần phân nhánh cấu hình tối thiểu khi đã có prefab. `WaveManager` hiện lặp cùng mảng wave trên cả bốn map và hoàn tất theo timer, chưa có Boss death gate. Không thể nhập bảng trên chỉ bằng thay Inspector; phải có bước tích hợp riêng sau khi nhóm làm elite/Boss. Tất cả Scene, Prefab, script và chỉ số hiện tại giữ nguyên trong TASK-02.

**Needs verification:** prefab elite thật; HP/damage/speed/hành vi/EXP Boss thật; tần suất spawn thành công; ảnh hưởng `EnemyGrowth`/bắn trượt/AoE/nhánh; tỷ lệ kill 70%/50%, sống sót từng hệ, TTK Boss và thời lượng thực khi chọn nâng cấp. **Unknown:** Boss asset nào thuộc Moon/Inferno/Tundra, EXP và điều kiện timeout Boss sau tích hợp. Chưa compile/Play Mode trong TASK-02 vì chỉ sửa Markdown. Dừng ở thiết kế.

## TASK-03 — Combat Balance Test (đang thực hiện, 2026-12-02)

- Đã tạo bản sao cô lập `Assets/Scenes/CombatBalanceTest.unity` và `.meta`, commit `eb0c0e54`. `Gameplay.unity`, `GameScene.unity`, `Magical.unity` không sửa.
- Unity Editor 6000.3.25f1 chạy được, compile không có lỗi. Unity MCP không khả dụng trong phiên; kiểm tra qua Editor và Play Mode trực tiếp.
- Bộ đo Editor đặt cấu hình baseline/đề xuất chỉ khi scene thử hoạt động. Đo bia 50/100 HP, đứng yên/di chuyển, hai lượt mỗi tổ hợp; sát thương/crit lấy từ sự kiện `EnemyHealth.DamageApplied`. Khóa damage lên Player trong phép đo tấn công để không dừng đồng hồ bởi Game Over. Khả năng sống sót phải đo riêng.
- `docs/balancing/evidence/CombatBalance_{baseline,proposed}_melee.csv`: **PASS về thực thi** hai ma trận 120 lượt/ma trận, 3 nhánh × 5 cấp (4/15/28/40/50) × 2 HP × 2 chuyển động × 2 lặp, Play Mode tại `timeScale=1`. Assassin và DaoWarrior hạ 40/40 bia mỗi nhánh trong cả hai cấu hình. QiSwordsman chỉ hạ 20/40 bia ở mỗi cấu hình; cả 20 lần `timeout` thuộc bia di chuyển. **FAIL về mục tiêu cân bằng:** tăng HP/speed/damage theo TASK-02 không chữa được vấn đề tầm/hướng/đẩy lùi của QiSwordsman trong bài thử này. Tập Gun/Mage trước đó từng chạy thành công nhưng nằm trong `Temp/` và đã bị Unity dọn khi Editor khởi động lại; sẽ đo lại vào đường dẫn bằng chứng bền vững.
- `docs/balancing/evidence/CombatBalance_{baseline,proposed}_ranged.csv`: **PASS về thực thi** hai ma trận 312 lượt Gun/Mage (Pistol cấp 1: 8; 3 nhánh Gun và 4 nhánh Mage × 5 cấp × 8 điều kiện/lặp: 304). Bia Quang đặt ở tâm phép 7 unit. Baseline có 2 lượt Quang cấp 4, bia 100 HP di chuyển `timeout`; đề xuất có 4 lượt (cấp 4 và 15), cho thấy giảm tăng trưởng damage làm nhánh này hụt TTK ở cấp thấp/trung. Console 0 lỗi sau mỗi ma trận.
- `docs/balancing/evidence/CombatBalance_baseline_melee_skills.csv`: **PASS về thực thi** 81 mẫu Q/E/R của ba nhánh Melee (mỗi kỹ năng 8 lượt ở cấp mở khóa và 1 lượt cấp 50). Cả 81 cast được nhận. Bia chính trúng Q/E lần lượt Sát thủ 4/9, Đao sĩ 9/9, Kiếm khí 5/9; R 9/9 mỗi nhánh. Bộ đo ghi sát thương lên cụm ba bia và hồi HP từ hút máu; sát thương bị chặn bởi HP tối đa từng bia. Lần thử đầu báo `cast=false` vì controller chưa khởi tạo chế độ chơi tự do; đã sửa riêng bước chuẩn bị của bộ đo rồi chạy lại. Console 0 lỗi sau lần chạy hợp lệ.
- `docs/balancing/evidence/CombatBalance_baseline_ranged_skills.csv`: **PASS về thực thi** 189 mẫu, 3 nhánh Gun + 4 nhánh Mage, mỗi kỹ năng 8 lượt ở cấp mở khóa + 1 lượt cấp 50. Cả 189 cast được nhận. Gun Q và R gây sát thương lên cụm bia; E của Shotgun/SMG là hiệu ứng không gây damage trực tiếp ở cửa sổ đo, E Rocket gây damage. Mage Q hồi 25 HP trong điều kiện mất 25 HP; E gây damage; R làm `move_min=0` trên bia trong thời gian dừng. Chưa dùng số damage bị chặn bởi HP bia để suy ra DPS kỹ năng.
- `docs/balancing/evidence/CombatBalance_proposed_melee_skills.csv`: **PASS về thực thi** 81 mẫu đối xứng, 81 cast được nhận. Sát thủ Q/E vẫn trúng bia chính 4/9; Đao sĩ 9/9; Kiếm khí Q tăng 5/9→8/9 và E 5/9→9/9 trong cụm bia thử. R vẫn 9/9 cả ba nhánh. Điều này không xóa 20 timeout đòn thường của Kiếm khí trên bia di chuyển. Cần nhiều vị trí/hướng khác trước khi kết luận kỹ năng trúng ổn định.
- `docs/balancing/evidence/CombatBalance_proposed_ranged_skills.csv`: **PASS về thực thi** 189 mẫu đối xứng, 189 cast được nhận. Gun Q và Rocket E vẫn gây sát thương vùng nhưng tổng damage quan sát giảm theo bonus stat thấp hơn; Gun R vẫn bị trần HP bia. Mage E giảm trung bình từ 47,1 xuống 31,6 damage trên cụm ba bia; Q vẫn hồi 25 HP và R vẫn đưa `move_min` về 0. Cột cooldown R của Gun cần đo lại bằng trạng thái Ultimate chung; không coi các số 0 của kỹ năng khác Lốc lửa là xác nhận cooldown bằng 0.
- `CombatBalance_{baseline,proposed}_gun_r_cooldown.csv` và `CombatBalance_{baseline,proposed}_gun_turret_cooldown.csv`: **PASS về cooldown R** ở cấp 40, ba nhánh × hai lượt/cấu hình/chiêu. Lốc lửa nạp 12 giây; Pháo đài cơ động 7 giây trong cả hai cấu hình. Phép đo ép cùng lựa chọn R khi so sánh; ma trận kỹ năng rộng trước đó có Rocket nhận lựa chọn R khác nhau do hệ chỉ đưa ba trong bốn thẻ Ultimate và phép thử chọn thẻ đầu nếu thiếu choice 0. Vì vậy không so trực tiếp damage R Rocket giữa hai CSV rộng.
- `CombatBalance_{baseline,proposed}_gun_other_ultimates.csv`: **PASS về cooldown R còn thiếu**; Mưa thiên thạch và Lồng đạn Hexcore đều 5 giây, mỗi chiêu 6/6 cast hợp lệ/cấu hình. Bộ đo đọc `CooldownLeft` (các chiêu dùng `readyAt`) và `TornadoRechargeLeft` (Lốc lửa dùng lượt tích trữ), lấy giá trị lớn hơn ngay sau cast. 12 giây của Lốc lửa là **thời gian hồi một lượt**, không phải khoảng cách tối thiểu giữa hai lần cast khi còn lượt; mã đặt `nextTornadoCast` 0,18 giây. Cả bốn lựa chọn đã được đo riêng với cùng chiêu trong hai cấu hình. Console 0 lỗi; Editor phát cảnh báo `Game object with animator is inactive` lặp lại khi dọn/tạo bia, cần xem riêng animation.
- `docs/balancing/evidence/MageRegression_Task03.txt`: **PASS** hồi quy Mage trong `Magical.unity` sau khi cập nhật test harness cũ: truyền đối số vào `UseStarter`/`LightPulse` và tắt `EnemyGrowth` trên bia để kiểm damage Gravity. Heal, Shockwave, Gravity kéo/chậm, Hỏa, Băng đóng băng, Quang, Ám nguyền, dừng thời gian, Orb, StarFall và miễn khống chế Boss giả đều qua; `ALL CHECKS PASSED`, không có runtime error. `Magical.unity` không sửa.
- `docs/balancing/evidence/CombatRegression_Task03.txt`: **PASS 120 kiểm tra, ALL CHECKS PASSED** trong GameScene hiện tại: 4 map × 1 wave, spawn/cap, va chạm, chuyển map, Victory, Game Over, restart; không có runtime error. Test harness cũ giả định 3 wave và lấy nhầm prefab, đã sửa riêng harness. GameScene không được sửa.

### Kết quả đo trước/sau trên CombatBalanceTest

Hai cấu hình cùng bia 50/100 HP, đứng yên/di chuyển, cấp 1/4/15/28/40/50 theo mốc áp dụng. Bảng là **trung vị TTK 100 HP đứng yên từ lúc bắt đầu trial**, giây, baseline → đề xuất, mỗi ô 2 lượt. `—` là cấp chưa có nhánh. CSV gốc có DPS (`damage/elapsed_s`), hit/contact, crit, HP và speed của từng mẫu; DPS của đòn hạ ngay frame đầu bị phóng đại bởi mẫu số rất nhỏ, không dùng làm DPS duy trì.

| Hệ / nhánh | Cấp 4 | 15 | 28 | 40 | 50 | Kill toàn bộ điều kiện trước → sau |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Gun Pistol (cấp 1) | — | — | — | — | — | 8/8 → 8/8; TTK cấp 1: 4,61→4,62 s, 10 hit |
| Gun Shotgun | 1,31→1,31 | 0,06→0,06 | 0,07→0,06 | 0,06→0,05 | 0,06→0,06 | 48/48 → 48/48 |
| Gun SMG | 2,88→3,06 | 1,04→2,56 | 0,71→1,20 | 0,71→1,04 | 0,39→0,72 | 48/48 → 48/48 |
| Gun Rocket | 6,20→6,20 | 3,58→5,33 | 1,80→3,57 | 0,93→1,82 | 1,81→1,81 | 48/48 → 48/48 |
| Melee Assassin | 2,89→2,87 | 1,97→1,97 | 1,06→1,36 | 0,76→1,06 | 0,76→0,76 | 40/40 → 40/40 |
| Melee DaoWarrior | 4,62→4,62 | 3,16→3,16 | 1,69→2,18 | 1,21→1,69 | 1,21→1,21 | 40/40 → 40/40 |
| Melee QiSwordsman | 4,36→4,36 | 3,00→3,00 | 1,64→2,09 | 1,19→1,64 | 1,19→1,19 | **20/40 → 20/40**; di chuyển 0/20 cả hai |
| Mage Fire | 2,46→3,05 | 0,86→1,80 | 0,86→0,86 | 0,05→0,85 | 0,05→0,86 | 40/40 → 40/40 |
| Mage Ice | 4,04→5,04 | 3,03→4,03 | 2,03→3,04 | 1,02→2,03 | 1,02→2,02 | 40/40 → 40/40 |
| Mage Light | 4,29→5,28 | 0,39→1,77 | 0,14→0,39 | 0,14→0,14 | 0,05→0,13 | **38/40 → 36/40**; di chuyển 18/20→16/20 |
| Mage Dark | 4,67→4,57 | 3,66→4,08 | 2,06→3,66 | 1,56→2,87 | 1,06→2,06 | 40/40 → 40/40 |

Ví dụ hit/contact tại cấp 50, bia 100 HP đứng yên: Shotgun 2→2,5; SMG 2→3; Rocket 2→2; Assassin/Dao/Qi cùng 3→3; Fire 1→5; Ice 2→3; Light 3,5→6; Dark 7→13. Shotgun, Light và Rocket chịu hiệu ứng nhiều đạn/đòn cùng frame nên TTK gần 0 không thể ngoại suy ra DPS theo giây. Hai lần lặp chỉ là kiểm tra nhất quán sơ bộ, không đủ ước lượng độ biến thiên trận thật.

| Chỉ số thực đo | Baseline cấp 4 → 50 | Đề xuất cấp 4 → 50 | Nhận định |
| --- | --- | --- | --- |
| Gun HP / speed | 130→480 / 5,375→9,75 | 115→290 / 5,15→6,9 | Gun giữ base, nhưng bonus stat giảm mạnh |
| Melee HP / speed | 130→480 / 3,87→7,02 | 126→319 / 4,326→5,796 | Tăng base bù một phần ở đầu game, cuối vẫn giảm |
| Mage HP / speed | 130→480 / 5,375→9,75 | 104→261 / 5,15→6,9 | Rủi ro sống sót lớn nhất; chưa đo dưới áp lực quái |

**Kỹ năng tại cấp mở khóa 15/28/40 và cấp 50:** 81/81 cast Melee và 189/189 cast Gun/Mage được chấp nhận **trong mỗi cấu hình**. Assassin Q/E trúng bia chính 4/9 cả hai cấu hình; DaoWarrior 9/9; QiSwordsman 5/9→8/9 Q, 5/9→9/9 E. R Melee 9/9 mọi nhánh. Hút máu có hồi HP ở R Melee, chi tiết `hp_before/hp_after` trong CSV; không suy ra tỷ lệ hồi trong trận từ bia bị giới hạn HP. Gun Q/R gây damage vùng; E Shotgun/SMG là buff, Rocket E gây damage. Mage Q hồi 25 HP khi thiếu 25 HP; Mage E gây damage vùng (trung bình trên ba bia 47,1→31,6); Mage R TimeStop đưa `move_min` về 0. Mage Regression kiểm đóng băng, kéo/chậm, đốt/nguyền và miễn khống chế Boss giả: **PASS**, log riêng. Đây là phép đo trên bố trí ba bia, không phải bán kính AoE thực trong mọi hướng.

**Cooldown R Gun đã sửa cách đọc:** `CooldownLeft` cho Pháo đài cơ động 7 s, Mưa thiên thạch 5 s, Lồng đạn Hexcore 5 s; `TornadoRechargeLeft` cho Lốc lửa nạp 1 lượt trong 12 s, giữa hai cast khi còn lượt là 0,18 s. Mỗi Ultimate có 3 nhánh × 2 lần × 2 cấu hình, cast hợp lệ; cooldown không thay đổi giữa baseline và đề xuất. Các số **0** ở cột `cooldown_s` R Gun của hai CSV `*_ranged_skills.csv` cũ (trừ Lốc lửa) là **lỗi đọc bộ đo**, không phải cooldown thực. So sánh damage R Rocket giữa hai CSV rộng cũng không hợp lệ vì lựa chọn thẻ R khác nhau; dùng CSV focused cùng lựa chọn. Không chạy lại ma trận rộng đã hợp lệ về cast/damage.

### Kết luận TASK-03 và giới hạn

- **PASS (đo được):** compile Editor 6000.3.25f1 không lỗi, các ma trận đòn thường và Q/E/R chạy Play Mode; cooldown bốn Ultimate Gun được xác minh; Mage Regression `ALL CHECKS PASSED`; Combat Regression GameScene `ALL CHECKS PASSED`. Cả hai test chạy trên scene đã lưu nhưng không ghi sửa scene. Unity MCP không khả dụng, dùng Editor trực tiếp.
- **FAIL mục tiêu combat:** QiSwordsman đòn thường không hạ được bia di chuyển trong 20/20 mẫu mỗi cấu hình; giảm stat không chữa được hitbox/hướng. **Needs verification:** Mage Light di chuyển hụt thêm 2 mẫu; cần nhiều hướng/vị trí trước khi quy lỗi cụ thể. Rocket cấp 4 chậm nhất trên bia đơn, cần đánh giá ưu thế AoE. Tăng trưởng stat đề xuất làm nhiều nhánh giảm tốc hạ quái ở cấp 15–50, đặc biệt SMG, Fire, Ice, Dark; không thể chấp nhận đồng loạt chỉ vì giảm chênh lệch cuối game.
- **Giữ để thử tiếp:** base Gun, công thức EXP và mốc mở khóa, cooldown kỹ năng. **Chưa chốt áp dụng:** Melee base 110/4,2/9, Mage 90/5/16 mỗi 0,8 s và bonus +5% HP/+1% speed/+5% damage; cần thử survival và wave pressure trước khi giữ hay tăng riêng nhánh. Không áp dụng chỉ số thử nghiệm vào gameplay chính.
- **Needs verification:** HP còn lại dưới sát thương quái, tỷ lệ thắng, DPS duy trì khi nhiều quái, hiệu quả AoE thật, tầm/hitbox QiSwordsman, đạn trượt/hướng bia, animation cảnh báo `Game object with animator is inactive` khi dọn bia, crit ổn định và hút máu dài hạn. Đo tấn công đã tắt Player damage; GameScene chưa tích hợp ba hệ/EXP nên không thể suy ra cân bằng lượt bốn map hay tiến trình cấp 50. Elite/Boss nằm ngoài TASK-03. **Unknown:** hiệu quả ba hệ khi tích hợp sau này. TASK-03 kết thúc ở bằng chứng và khuyến nghị, dừng trước TASK-04.

## TASK-03B — Kết quả điều tra bất thường QiSwordsman và Mage Light

Ngày 2026-12-03. Phần này bổ sung và thay thế cách diễn giải các mẫu bia di chuyển của QiSwordsman/Mage Light trong TASK-03; không thay đổi gameplay chính.

### QiSwordsman

- Phép đo cũ có lỗi target mapping: runner bật `EnemyController` nhưng không gọi `SetTarget` tới actor đang được đo. Serialized `EnemyController.target` của bia trong `CombatBalanceTest.unity` trỏ tới Player Transform (`fileID 230617485`), trong khi actor Melee riêng nằm dưới `MeleeController`.
- Đã sửa **runner Editor-only** để gán target tới actor Gun/Melee/Mage tương ứng và ghi `enemy_speed`, `start_distance`, `end_distance`. Không sửa script gameplay, Scene hoặc Prefab.
- Play Mode: baseline **20/20 kill**, proposed **20/20 kill**, hai lần lặp mỗi cấp 4/15/28/40/50 và bia 50/100 HP. TTK baseline 1,145–4,805 s; proposed 1,144–4,776 s; speed bia 2; end distance 0. CSV: `CombatBalance_{baseline,proposed}_focused_QiSwordsman_moving_melee.csv`.
- Kết luận: 0/20 timeout cũ là lỗi test runner, chưa chứng minh lỗi gameplay. `TryAutoBasic` chọn bia sống gần nhất và tự hướng; đòn Kiếm khí dùng wave sampling/`BladeHit` để kiểm tra hình học rồi gây damage lên `EnemyHealth`; không dùng Unity collider hitbox hay animation event. Chưa có căn cứ tăng damage hay sửa cơ chế.

### Mage Light

- Play Mode sau khi gán bia tới `MageCombat.transform`: 100 HP, speed 2, aim cố định tại điểm ban đầu cách Mage 7 units; n=2 mỗi cấp 4/15 và mode. Baseline: L4 0/2, L15 1/2 kill. Proposed: L4 0/2, L15 0/2. Tổng damage baseline: 44/66/100(kill)/96(timeout); proposed: 40/60/84/96(timeout cả 4 mẫu).
- Source: Light dùng điểm ngắm cố định theo chu kỳ cast, bán kính cơ sở 1,2, bốn pulse cách nhau 0,25 s, attack interval 2,5 s. Bia đi xuyên điểm ngắm rồi tới Mage; end distance tới actor là 0 nhưng bia đã rời điểm ngắm tại 7 units. Harness không mô phỏng rê chuột/lead mục tiêu.
- Kết luận: phát hiện độ phủ hạn chế khi giữ aim cố định trước bia di chuyển; chưa chứng minh mất damage tick hay target selection failure (Light là point-target AoE). Không kết luận hit rate người chơi thực; cần aim-aware/lead test và nhiều mục tiêu. n=2 và timeout 18 s không đủ để chỉnh damage. Giữ chỉ số hiện tại cho tới khi có bằng chứng mới.
- Log, phương pháp và CSV đầy đủ ở `docs/balancing/evidence/CombatAnomalyInvestigation_Task03B_Qi_Light.txt`. Các lượt focused hoàn tất với Console 0 errors/0 warnings. `CombatBalance_baseline_focused_QiSwordsman_melee_INTERRUPTED.csv` đã dừng trước moving-only, có dòng lỗi runner và không dùng làm bằng chứng.

## TASK-03B bổ sung — Config C, combat nhiều mục tiêu và regression (2026-12-03)

### Cấu hình trung gian C: A/B/C

- C dùng bonus mỗi mốc stat +7,5% HP, +7,5% damage, +1,75% speed. Runner chỉ áp dụng trong `CombatBalanceTest`; C giữ attack speed chung, EXP và mốc Q/E/R. C cũng dùng base proposed của TASK-02 cho Melee/Mage, trong khi base Gun giữ nguyên; vì vậy số HP/speed dưới đây gồm cả base lẫn bonus, không phải tăng trưởng bonus thuần.
- Đo Play Mode n=2 cho từng cấp 15/28/40/50, bia 100 HP, đứng yên/di chuyển ở SMG, QiSwordsman, Light. Bảng TTK median theo điều kiện di chuyển đã chọn (SMG đứng yên, hai hệ còn lại di chuyển), giây:

| Level | SMG A/B/C | QiSwordsman A/B/C | Light A/B/C |
|---|---:|---:|---:|
| 15 | 0,98 / 2,50 / 1,31 | 3,16 / 3,15 / 2,70 | 0,56 / không hạ / 1,03 |
| 28 | 0,66 / 1,14 / 0,82 | 1,80 / 2,25 / 1,80 | 0,19 / 0,38 / 0,64 |
| 40 | 0,65 / 0,98 / 0,67 | 1,35 / 1,80 / 1,34 | 0,04 / 0,24 / 0,26 |
| 50 | 0,33 / 0,65 / 0,64 | 1,35 / 1,34 / 0,89 | 0,05 / 0,11 / 0,12 |

  Light L15: A 2/2 hạ bia, B 0/2, C 1/2. Các ô còn lại 2/2. Mẫu quá nhỏ để chọn C làm cấu hình cuối; C cải thiện đáng kể SMG so với B nhưng vẫn chậm hơn A ở cấp cao, và Light C còn chậm hơn A ở mọi cấp mẫu. TTK rất ngắn của Light ở cấp cao không đại diện DPS duy trì. Các CSV focused C và bảng HP/speed đầy đủ nằm trong `evidence/Task03B_ConfigC_MultiTarget_Results.txt`.
- C HP/speed tại L15/28/40/50: SMG 175/242/310/385 HP và 5,875/6,663/7,45/8,325 speed; QiSwordsman 192/267/341/424 HP và 4,935/5,596/6,258/6,993; Mage Light 158/218/279/346 HP và 5,875/6,663/7,45/8,325. Đây là giá trị thực đọc ra từ Play Mode, gồm base nhân vật và bonus.

### Nhiều mục tiêu và giới hạn

- Tái sử dụng ma trận Q/E/R cũ cho nhóm 3; Play Mode mới đo Config C ở L50, 100 HP, nhóm dày đứng yên 5/8 bia, một lần cast cho từng slot của 10 nhánh (3 Gun, 3 Melee, 4 Mage), tổng 60 dòng hợp lệ. CSV ghi damage mục tiêu chính, tổng damage áp lên nhóm, số nạn nhân nhận damage, số chết trong nhóm, cooldown, HP Player trước/sau và cờ khống chế mục tiêu đầu. Mọi cast được nhận.
- Trong điều kiện này Gun Q/R, Melee Q/E/R và Mage E gây damage nhóm; Mage Q/R không gây damage trực tiếp (Q hồi máu, R khống chế). Ở các chiêu tấn công đa mục tiêu, nhóm 5 thường bị ảnh hưởng 3–5 mục tiêu với Melee/Gun Q/R; nhóm 8 có thể bị ảnh hưởng đến 8. Đây là snapshot một cast, không phải DPS nhiều quái kéo dài. Hầu hết lượt không hạ quái 100 HP trong một cast.
- **Group 12 BLOCKED:** `GunSkillTestArena.targets` và `CharacterProgressionTest.liveTargets` đều có pool cố định 8. Ability sử dụng các mảng này nên không thể xác minh 12 quái bằng cách chỉ instantiate thêm object. Một run thử clone 4 bia đã lưu thành `CombatBalance_C_L50_HP100_multitarget_skills_raw_includes_unsupported12.csv`; các dòng cỡ 12 không hợp lệ. Một file trung gian thiếu đếm kill/giữ bia ngoài nhóm active được giữ riêng làm dấu vết, không dùng. Không tăng pool gameplay.
- Harness khóa sát thương nhận vào Player và training dummy không có hành vi tấn công; do đó **chưa đo** khả năng sống sót, damage nhận, né/giữ khoảng cách dưới áp lực, hoặc tỉ lệ thắng. `hp_after` không phải chỉ số survival. Không thể dùng kết quả này để xác nhận cân bằng gameplay thực sau tích hợp wave.

### Animation, regression và tiến độ

- Historical Console warnings `Game object with animator is inactive` trỏ tới `EnemyHealth.Die()` → `Animator.Play` sau lethal hit khi runner đã tắt GameObject bia ngoài cụm. HP loss/DamageApplied xảy ra trước `Die()`, vì vậy warning ảnh hưởng hoạt ảnh chết của dummy, không xóa damage đã đo. Runner kiểm thử cuối giữ bia ngoài cụm hoạt động và chuyển ra xa; lượt cuối không còn cảnh báo Animator-inactive, 0 error, có một warning riêng về Unity Account API. `EnemyMeleeAttack` gây damage bằng coroutine `windupTime` + range check; đòn thường QiSwordsman dùng sampled hit path, không có animation event. Thời điểm hiển thị animation trong gameplay thật vẫn Needs verification.
- Regression chạy lại: GameScene Combat Regression PASS 120 checks, không runtime errors; lần thử ban đầu từ CombatBalanceTest fail precondition do sai scene, đã mở GameScene và chạy lại PASS. Mage Regression trên Magical PASS, không runtime errors. Compile Editor qua Ctrl+R sau runner change: không lỗi C#; cảnh báo Editor tự động hóa chung không phải compile error.
- Trạng thái TASK-03B: 03B.02/03 PASS với bằng chứng đã commit. 03B.04 PASS về phép đo C mẫu đại diện, **chưa chốt cấu hình cân bằng**. 03B.05 PARTIAL: group 3/5/8 có số liệu tấn công, group 12 và survival bị chặn bởi target pool/harness hiện tại. 03B.06 PARTIAL: phân loại warning harness được xác minh, hoạt ảnh gameplay cần test thêm. 03B.07 regression/compile PASS và báo cáo đã lưu; tổng thể TASK-03B **chưa đủ bằng chứng để tuyên bố combat balance hoàn tất**.
- Test-only runner/settings và CSV/evidence đã commit `b4eff9ff` (`test(balance): measure intermediate and multi-target combat`); commit này không gồm thay đổi teammate.
- Tệp bằng chứng: `evidence/CombatBalance_C_focused_{SMG,QiSwordsman,Light}_L15-28-40-50_HP100_*.csv`, `evidence/CombatBalance_C_L50_HP100_multitarget_skills.csv`, `evidence/CombatRegression_Task03B.txt`, `evidence/MageRegression_Task03B.txt`, `evidence/Task03B_ConfigC_MultiTarget_Results.txt`. Checkpoint chi tiết: `CHECKPOINT.md`.

### TASK-03B continuation — survival và lặp Q/E/R (2026-12-03)

Phần này cập nhật trạng thái các mục survival, lặp nhiều mục tiêu và compile sau checkpoint ở trên; dữ liệu nhóm 3/5/8 cũ vẫn hợp lệ và không chạy lại.

- Trong `CombatBalanceTest.unity`, Play Mode hoàn tất **18 mẫu survival/contact** Config C: SMG, QiSwordsman, Light; cấp 15/50; nhóm 3/5/8 bia 100 HP chạy về phía Player; tối đa 10 giây. Cấp khóa theo mẫu, EXP và `EnemyGrowth` tắt; Player đứng yên, không input. Sát thương tới từ contact integration hiện có của `CharacterProgressionTest` (10 damage với cooldown sẵn có). CSV: `evidence/CombatBalance_C_L15-50_HP100_multitarget_survival_representatives.csv`.
- Gun dọn cả 6 nhóm trong 1,517–5,322 giây; HP mất tại L15 là 20/30/60 cho nhóm 3/5/8, tại L50 là 0/20/0. Melee và Mage không dọn nhóm nào trong 10 giây. Melee mất 116–122 HP tại L15, 110 HP tại L50; Mage mất 120 HP ở cả 6 mẫu. Melee gây tổng 54–253 damage; Mage 0–62. Đây là **n=1**, không có né/di chuyển do Player điều khiển; `hp_lost` là thay đổi HP ròng, không phải raw incoming damage. Không suy ra tỷ lệ thắng.
- Đo lặp **36 mẫu** cấp 50, Config C, hai lượt cho từng Q/E/R tại nhóm 5/8 của Shotgun, QiSwordsman, Mage Light. Mọi cast được nhận; damage vào Player bị tắt trong các phép đo skill. Shotgun Q gây damage lên 5/5, 8/8 mục tiêu; R cũng tác động nhóm 5/8; E không gây damage trực tiếp trong thời gian quan sát. QiSwordsman Q/E/R tác động đủ nhóm 5/8 trong cụm; Q hồi 20 HP. Mage Light Q hồi 25 HP; E gây 58 damage mỗi bia lên hai bia (116 tổng); R không gây damage nhưng `move_min=0` ở cả 4 lần lặp. Kết quả cụ thể trong `CombatBalance_C_focused_{Shotgun,QiSwordsman,Light}_L50_HP100_multitarget_*_repeat.csv`; CSV ma trận 60 mẫu cũ không bị ghi đè.
- **Group 12 BLOCKED:** phép đo dừng trước sample với `Requested group exceeds the integrated test target pool: 8`. `GunSkillTestArena.targets` và `CharacterProgressionTest.liveTargets` có roster cố định 8 được abilities đọc trực tiếp. Failure CSV: `CombatBalance_C_L50_HP100_skills_group12_capacity_blocked.csv`. Clone object nhưng không đăng ký roster là bằng chứng không hợp lệ, giữ file cũ để truy vết. Đây là giới hạn sân thử, không kết luận GameScene giới hạn 8; không sửa roster gameplay hay tạo harness mới.
- Batch Play Mode mới ghi log hoàn tất, không có compile/runtime error hoặc cảnh báo Animator inactive; có warning Unity Account API. `Editor.log` run cũ ghi warning inactive khi `EnemyHealth.Die()` gọi `Animator.Play` sau khi runner vô hiệu dummy ngoài nhóm; damage đã được áp trước bước này nên warning chỉ ảnh hưởng hoạt ảnh chết. Cảnh báo Editor không chạy `-automated` cũng không liên quan combat. Animation timing của scene gameplay thật vẫn Needs verification.
- Ctrl+R compile hoàn tất sau thay đổi Editor runner. Tái sử dụng hồi quy đã lưu: `CombatRegression_Task03B.txt` PASS 120 checks, `MageRegression_Task03B.txt` PASS; không chạy lại vì chúng dùng scene không cô lập còn các thay đổi mới chỉ thuộc runner Editor trong scene thử.
- Kết luận: QiSwordsman anomaly PASS là lỗi gán target của runner cũ, không có lý do tăng damage. Mage Light vẫn Needs verification cho aim/tracking trước bia di động. Config C đã có phép đo mẫu, chưa chốt cân bằng. Survival đã đo nhưng n=1, Player đứng yên; tách raw damage/heal, né có điều khiển và tỷ lệ thắng vẫn Needs verification. Group 12 BLOCKED. TASK-03B **chưa có đủ bằng chứng để tuyên bố combat balance hoàn tất**.
- Tóm tắt phương pháp, số liệu, giới hạn và danh sách CSV: `evidence/Task03B_Continuation_Results.txt`.
- Runner Editor và các CSV/log mới được commit riêng ở `90b92511` (`test(balance): add survival and repeated multi-target trials`). Tài liệu tiếp nối này là micro-task docs riêng; không stage các thay đổi ngoài phạm vi.

## TASK-04/05 — triển khai tích hợp EXP, Level, map và spawn (checkpoint 0)

Ngày 2026-12-03 · nhánh `codex/task-04-05-exp-map-integration` · TASK-03B được **DEFERRED** theo yêu cầu ưu tiên mới, không đánh dấu PASS. Không chạy lại các ma trận combat.

### 04.01 — scene cô lập

- Đã dùng Unity Editor mở `GameScene.unity` và Save As thành `Assets/Scenes/BalancingTest.unity`; scene gốc không bị sửa. Unity tạo `.meta` riêng.
- BalancingTest hiện mới là bản clone nền, chưa tích hợp progression hay cấu hình map/wave. Kiểm chứng Edit Mode/Play Mode còn chờ.
- Thay đổi ngoài phạm vi đang có từ thành viên khác được giữ nguyên, không stage: `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md`, `CombatBalance_baseline_skills.csv`.

### Việc tiếp theo

- 04.02–04.06: tích hợp XP 10,15,… theo `5 × level + 5`, cap 50, reward exactly-once, UI lựa chọn/pause và kiểm chứng progression/map/restart.
- 05.01–05.05: cấu hình bốn map theo 3 pha/120 giây và chuyển pha Boss theo yêu cầu; telemetry Play Mode và ghi rõ Elite/Boss prefab chưa có nếu đúng.
- Chưa thay đổi script, prefab, GameScene, Gameplay, chỉ số chiến đấu hoặc EXP curve ở checkpoint này.

## TASK-04/05 checkpoint 1 — isolated integration and verification (partial)

Ngày 2026-12-03 · branch `codex/task-04-05-exp-map-integration` · TASK-03B vẫn **DEFERRED**.

### Đã thực hiện và kiểm chứng

- **04.01 PASS:** `Assets/Scenes/BalancingTest.unity` được tạo từ GameScene; GameScene/Gameplay gốc không sửa.
- **04.02–04.03 PARTIAL:** BalancingTest gắn `BalancingRunExperience` vào Player, tái sử dụng `MageExperience`, `GameplayProgressionRules`, `EnemyHealth.Defeated`, và phạm vi quái thuộc `EnemySpawner`; Level 1–50, ngưỡng 10,15,…,250; giữ EXP dư, lên nhiều level, đạt L50 ở 6.370 EXP. EXP reward override theo pha; `-1` dùng reward serialized/default của EnemyHealth (ceil 25% MaxHP). EnemyHealth chặn chết trùng, smoke test đã xác nhận một kill cộng thưởng đúng một lần.
- **04.06 một phần PASS:** Play Mode XP smoke xác nhận cấp 4/15/28/40/50, dư EXP (72 → L5, 2/30), giới hạn cấp 50 và reward 13 EXP một lần. Restart smoke gọi cùng đường `RestartRound`, reload clone trong Editor và xác nhận map/phase/Lv/EXP/HP reset. HUD thử nghiệm hiện Level/current threshold/total EXP.
- **05.01–05.03 phần farm PASS:** serialized BalancingTest có đúng 4 map × 3 pha farm × 40s (120s/map), spawn batch 1, phase interval/cap/HP/damage/speed/EXP đúng thiết kế TASK-05; Editor smoke đối chiếu dữ liệu trong Play Mode. EnemySpawner áp damage/speed/HP/reward cho quái spawn mới, giới hạn batch bằng chỗ trống trước cap, đếm attempts/success/kills/cap-block, không spawn chồng Player. Spawn quái thường được quan sát trong Play Mode. Quái còn sống giữ trạng thái khi sang pha; chuyển map dùng hành vi hiện có để dọn quái/hồi HP.
- **05.05 PARTIAL:** telemetry ghi thời gian map, counters tích lũy theo map, phase còn lại, level đầu map/current, XP, HP và cờ mốc Q15/E28/R40. Flow smoke xác nhận Forest không vào Boss, chuyển Moon giữ Level/EXP và Moon Boss không tự kết thúc khi thiếu combat prefab.
- Bằng chứng và giới hạn chi tiết: `evidence/Task04-05_PlayMode_Smoke.txt`.

### Blocker / Needs verification

- **TASK-04 INCOMPLETE — chọn nâng cấp và roster:** GameScene-derived BalancingTest chỉ có Player baseline, không có roster Gun/Melee/Mage hoặc thành phần link selection/progression. `CharacterProgressionTest` gắn với practice roots/target pool và không thể attach nguyên trạng mà không đưa bia thử vào vòng chơi. Vì vậy chưa có lựa chọn hệ/nhánh/core/stat, Q/E/R trên player tích hợp, UI nâng cấp/queue/pause-resume hoặc Mage EXP bonus. Đây là phần TASK-04 còn phải triển khai, không phải phụ thuộc Boss.
- Xác minh thêm bằng source: `GunSkillTestArena.Awake()` tự tạo camera, Player prefab riêng và Practice targets (pool 8); `MeleeController` giữ actor/ground/health mô phỏng và target training; `CharacterProgressionTest` bắt XP chỉ từ roster active. `Gameplay.unity` chứa các practice roots này; `GameScene` không. Vì vậy nối component nguyên trạng sẽ không điều khiển Player sống/EnemySpawner của BalancingTest và sẽ đưa arena luyện tập vào scene.
- **Checkpoint lịch sử:** tại thời điểm checkpoint 1, Boss/Elite được ghi BLOCKED do thiếu combat prefab. Scope được cập nhật ở mục `Scope clarification`: Boss là OUT OF SCOPE / EXTERNAL DEPENDENCY và không chặn TASK-04/05 thuộc người thực hiện.
- **Timed Play Mode evidence:** Forest đã chạy đủ ba timer thật, mỗi pha 40.0s; runtime tự chuyển sang Moon. Phase telemetry ghi successful spawns 4/6/7, cap-blocked schedules 12/33/59, kills 0, alive 5/7/8, XP 0, Level 1. Đây là lượt không điều khiển Player và không có aim/movement; không dùng làm kết luận khả năng combat hoặc pacing XP. Chi tiết: `evidence/Task04-05_TimedForest_Run.txt`.
- **Needs verification:** chưa chơi trọn 8 phút farm + Boss, chưa chạy full timer Moon/Inferno/Tundra, chưa đo XP/level target trong lượt có aim/input, cap pressure dài hạn, pause/resume, quit/restart button trong player-facing flow. Map-flow smoke trước đó gọi trực tiếp advance; Forest timer riêng đã được kiểm thử thật. Boss duration 45s là mục tiêu dữ liệu, không phải thời gian Boss đã chơi.
- **Build Profiles:** BalancingTest không nằm trong build scene list; restart trong Editor có fallback EditorSceneManager riêng, runtime build vẫn yêu cầu scene được đưa vào Build Profiles.
- Unity Editor compile gần nhất: `Tundra build success`; Unity MCP tool chưa khả dụng trong phiên. Không sửa GameScene/Gameplay/Magical, Prefab, package hoặc baseline combat. Không stage `MageCombat.cs`, `packages-lock.json`, `ProjectVersion.txt`, `docs/project/STATE.md` và CSV chưa commit của thành viên khác.
- Regression tương thích: trước thay đổi spawn gating, `CombatRegression` trên `GameScene.unity` gốc PASS 120 checks (`evidence/Task04-05_GameScene_CombatRegression.txt`). Sau thay đổi common `EnemySpawner`, đã chạy lại trên đúng `GameScene.unity`: 120/120 PASS, gồm cap/spawn, timer/intermission/resume, 4 map, Victory, Game Over, restart; không có runtime errors. Log mới `evidence/Task04-05_GameScene_Regression_PostSpawnerGate.txt`. Scene gốc không được lưu/sửa.

### Files trong phạm vi triển khai

- Clone/config: `Assets/Scenes/BalancingTest.unity`.
- Map/wave/spawn: `Assets/Scripts/Core/MapManager.cs`, `Assets/Scripts/Wave/WaveManager.cs`, `Assets/Scripts/Enemy/EnemySpawner.cs`, `EnemyHealth.cs`, `EnemyProjectile.cs`, `EnemyRangedAttack.cs`.
- Progression thử nghiệm/restart Editor: `Assets/Scripts/Core/BalancingRunExperience.cs`, `GameManager.cs`.
- Editor setup và smoke runner: `Assets/Editor/BalancingTestSceneSetup.cs`, `BalancingTestSmokeRunner.cs`.

Phương án tiếp theo: giữ farm/wave dữ liệu và XP; hoàn thiện lựa chọn hệ/upgrade và adapter cho controller Gun/Melee/Mage mà không đưa bia luyện tập vào vòng chơi. Boss combat thuộc thành viên khác; Elite prefab là external asset dependency.

### TASK-04/05 continuation — Boss support lifecycle (2026-12-03)

- `EnemySpawner` nhận `GameManager` từ `WaveManager` và ngừng sinh khi lượt không ở trạng thái Playing. Pha Boss cấu hình support riêng (prefab, HP, damage, speed, EXP, interval, living cap), thay vì dừng toàn bộ spawner; hết target window thì support spawn dừng, map không tự hoàn tất khi Boss prefab thiếu `EnemyHealth`/AI.
- Play Mode smoke PASS: support Moon spawn 3/cap 3; cấu hình HP nền 25/10 damage/2.1 speed/23 EXP. `EnemyGrowth` vẫn chạy nên HP thực tế quan sát tăng lên 26. Hết target window rút gọn 3s, spawn counters giữ nguyên trong 1s; map vẫn Moon, GameManager vẫn Playing, không phát Victory. Bằng chứng/giới hạn: `evidence/Task04-05_BossSupport_Smoke.txt`.
- Smoke chỉ rút gọn target/interval trong runtime memory và dùng phase-advance hook để tới Boss; cấu hình serialize vẫn 45s/6s. Chưa xác minh 45 giây thật, farm map 2–4, Boss/Elite combat hoặc full run.
- TASK-04 khi đó còn thiếu lựa chọn hệ/nhánh/core/stat, UI level-up, queue/pause/resume, Mage EXP bonus và Q/E/R. Phạm vi hiện tại là INCOMPLETE progression, không bị chặn bởi Boss; không gắn nguyên `CharacterProgressionTest` vì nó yêu cầu practice roster/actor riêng.

### TASK-04/05 continuation — full timed farm flow (2026-12-03)

- Timed Play Mode smoke PASS trên `BalancingTest.unity`: 12/12 pha farm thật đều 40.0s (Forest, Moon, Inferno, Tundra; tổng 480s = 8 phút farm). Đạt Moon/Inferno Boss qua Editor-only skip hook và dừng khi vào Tundra Boss; không đánh/clear Boss, không suy diễn Victory. Bằng chứng: `evidence/Task04-05_TimedAllMaps_Run.txt`.
- Lượt đo dùng hook khởi chạy trước Play Mode. Editor runner tắt movement/weapon aim và đặt HP buffer runtime-only vì `MapManager.RestoreFullHealth()` bật lại damage khi chuyển map; scene/serialized HP không đổi. Player đứng yên nên số kill/EXP bằng 0, không dùng run này để xác nhận pacing EXP hoặc combat balance.
- Telemetry xác nhận counters và cap theo pha: Forest successes 4/6/7, Moon 7/10/12, Inferno 9/13/16, Tundra 11/16/20; alive cuối pha khớp cap 5/7/8, 7/10/12, 9/13/16, 11/16/20. Không có kill/EXP, Level giữ 1. Cap-blocked tăng lần lượt theo density; chi tiết trong evidence.
- **TASK-05 farm timer/map progression PASS.** Boss combat/clear là OUT OF SCOPE / EXTERNAL DEPENDENCY; chỉ giữ phase data/integration point, không tuyên bố kill/win. Elite prefab chưa có và là external asset dependency.
- **TASK-04 INCOMPLETE:** chưa có vòng chọn Gun/Melee/Mage, nhánh/lõi/passive/stat, UI lựa chọn level-up, queue/pause-resume, Mage EXP bonus hoặc kỹ năng Q/E/R trên Player live. XP reward/curve đã xác minh với quái spawn thật nhưng mới một lượt ngắn.
- Một lượt exploratory trước đó bị loại khỏi bằng chứng vì runner bắt đầu sau timer pha 1 và timer bị đo thiếu; lượt fresh chạy từ trước Play Mode là số liệu được giữ. Unity MCP unavailable; Unity Editor compile không có C# errors, smoke không có runtime errors; blocker Boss là log có chủ đích.

### Scope clarification — Boss ownership and remaining TASK-04/05 work (2026-12-03)

- **Boss implementation is OUT OF SCOPE / EXTERNAL DEPENDENCY:** another team member owns Boss AI/combat/skills/stats/prefab. Retain only `MapBossPhase` data and the existing connection point for the owned Boss implementation. Forest has no Boss; Moon, Inferno and Tundra retain their final Boss phase. Editor-only Boss phase skipping is restricted to isolated test runners and never reports a real Boss kill or victory.
- Missing Boss combat does not block TASK-04 or ordinary-enemy TASK-05. The 480s farm/timer and normal spawn progression are verified by `evidence/Task04-05_TimedAllMaps_Run.txt`; Boss support spawn has its separate smoke evidence. Elite budget data is retained; an Elite prefab is an external asset dependency and no fake gameplay prefab is to be created.
- TASK-05 normal enemy spawn/map flow is **PASS for the verified scope**: configured phase timing, caps and telemetry are proven in Play Mode; kill reward/restart/map cleanup have earlier focused smoke/regression evidence. Continue only targeted checks if a relevant logic change is made.
- TASK-04 remains the active incomplete scope: share the existing `MageExperience` curve/event, integrate real Gun/Melee/Mage actors and live enemy reward ownership, reuse the existing level-choice UI/rules, and verify level-up queue, pause/resume, Q/E/R thresholds and carryover. Do not treat the current HUD/reward component as completion of this loop.
- The current integration gap is not a Boss dependency: `CharacterProgressionTest` expects separate practice actors and dummy rosters, while BalancingTest has the GameScene Player/spawner. Work on an adapter or focused extraction that targets the live Player/enemies without bringing test-dummy spawning into the run; preserve baseline combat and current map serialization.
- Normal Play Mode verification now confirms a real spawned `Enemy_Normal_Brown` kill awards +13 EXP once and advances the shared progression to Level 2 (total 22 EXP, 12/15 toward the next level). The Player subsequently died at HP 0, so the run does not prove survivability. Evidence: `evidence/Task04-05_RealCombat_EXP_Run.txt`.
- BalancingTest's existing Level/EXP HUD now includes a fill bar. Unity visually confirmed it in Play Mode with 0 Console errors/warnings. No scene was saved and baseline combat values were not changed.
- Remaining TASK-04 is **INCOMPLETE**, not Boss-blocked: the level event still logs only; live class/branch selection, upgrade UI/queue/pause-resume, Mage EXP bonus and Q/E/R integration remain to implement.

### TASK-04 continuation — live baseline stat growth (2026-12-03)

- Added live stat growth to `BalancingRunExperience` on the isolated BalancingTest Player, reusing `GameplayProgressionRules.GivesStats` and the current HP/speed/damage growth constants. Level 1 applies its existing starting stat milestone; later level events apply each milestone once. `WeaponAim` passes a per-shot damage multiplier to the spawned `Bullet`; default multiplier remains 1, so standalone GameScene combat retains baseline damage.
- Added Editor-only `Run Balancing Test Stat Growth Smoke (Play Mode)`. Play Mode PASS at Level 4: 3 milestones, Max HP 130 (100 baseline +30%), speed ×1.075 and damage ×1.300. The Player had 120/130 current HP at assertion due to real contact hits during the test.
- Existing XP smoke PASS: exactly-once live enemy reward, overflow, multi-level, checkpoint thresholds and 6,370 EXP cap. GameScene Combat Regression PASS 120/120 after common Bullet/WeaponAim changes, including actual default bullet collision for exactly 10 damage and no runtime errors. Evidence: `evidence/Task04-05_StatGrowthSmoke.txt` and `evidence/Task04-05_GameScene_Regression_ProgressionDamageAdapter.txt`.
- Latest successful Editor compile: `Tundra build success` at Editor.log line 41600. Two earlier compile attempts for this micro-task briefly failed because Editor assembly could not access internal telemetry; the properties were made read-only public, and the later build and Play Mode smokes succeeded. Editor.log retains those historical errors.
- Follow-up Play Mode smoke spawned an actual `Bullet` through `WeaponAim.Shoot()` at a Brown enemy initialized to 100 HP; invoking the projectile trigger callback reduced HP to 87, verifying propagation/application of the 1.3× progression damage multiplier. This does not verify physical travel/collision timing. Exact evidence: `evidence/Task04-05_StatGrowthSmoke.txt`.
- No scene/prefab was saved; no combat baseline values changed. Integration for Gun/Melee/Mage choice/branch/core/passive/skills/UI/queue/pause remains **Needs verification / INCOMPLETE**. TASK-05 is unchanged; 480s timed farm evidence remains valid.

### TASK-04 micro-task — restart resets stat growth (2026-12-03)

- Expanded the Editor-only restart smoke to verify the run actually had XP/stat growth before invoking `GameManager.RestartRound`, then assert map/phase/XP/level/HP and speed/damage multipliers reset after scene reload.
- Unity Play Mode PASS: new run is Forest phase 1, Level 1 with 0 EXP, total EXP 0, full HP 110/110, one starting stat milestone, movement ×1.025 and damage ×1.1. Level 1 intentionally receives the first existing milestone; this is the correct run-start baseline rather than raw prefab HP 100 and ×1 multipliers.
- Latest compile/refresh: `Tundra build success` at Editor.log line 47004. First runner assertion expected raw prefab values and failed; corrected it to the actual Level 1 progression values and reran successfully. Earlier compile errors in Editor.log are from intermediate states; none remained at the successful run.
- Evidence: `evidence/Task04-05_RestartProgressionReset.txt`. No scene/prefab was saved. Selection/upgrade UI and all three combat integrations remain incomplete.

### TASK-04 integration audit — live character controller boundary (2026-12-03)

- Rechecked existing code at the active boundary before wiring level choices. `CharacterProgressionTest` owns all level-choice stages but requires three roots and binds its progression stats directly into `GunSkillTestArena`, `MeleeController`, and `MageCombat`; its XP eligibility is based on its own active practice-target roster.
- `GunSkillTestArena.Awake()` always instantiates a separate camera and Player, creates its own target/effect roots, and resets its practice target pool. Its integrated mode only changes the arena camera viewport and parenting; it does not bind GameScene's live Player/enemies. `MeleeController`'s `IntegratedGround`, health and target methods operate on the animated preview actor and training targets, not a Rigidbody2D-controlled live Player. Mage has runtime `MageCombat` code, but its integrated stat interface is `CharacterProgressionTest` and normal mode initializes its own `MageExperience`/`MageLevelProgression`.
- Therefore attaching `CharacterProgressionTest` to BalancingTest as-is would duplicate Player/camera, spawn training dummies, or leave combat targeting those actors. TASK-04A-C's shared live EXP, kill reward, overflow/cap and stat growth remain intact; no second EXP source was introduced. The level-choice/class/branch/skill layer remains **INCOMPLETE / Needs an integration seam**. This is a project controller boundary, not a Boss dependency.
- I did not alter gameplay controllers or add another progression system in this audit. A minimally safe next step is a focused adapter/extraction that accepts the BalancingTest live Player and `EnemySpawner` roster while preserving the standalone test scenes' behavior; then wire UI, branch upgrades and Q/E/R into that adapter. This remains work within TASK-04 if it can be done without refactoring the architecture or changing baseline combat.
- TASK-05 farm/spawn configuration remains verified by the earlier 480-second timed run; no timer/map logic changed, so that run was not repeated. Boss is **OUT OF SCOPE / EXTERNAL DEPENDENCY**; retain the connection point without inferring Boss death or victory. Elite prefab remains absent/unverified and no fake gameplay prefab was created.

### TASK-04 continuation — Melee live-enemy adapter smoke (2026-12-03)

- Removed two assumptions in the isolated Melee integrated-target adapter: ordinary spawned enemies need not have `GunSkillTargetEffects`, and a target without `Rigidbody2D` can still be shifted by its Transform. Pull resistance defaults to false without the optional effect component.
- Unity Edit Mode smoke PASS on `BalancingTest`: `ordinaryPrefabAccepted=True`, `noRigidbodyAccepted=True`, `noRigidbodyShifted=True`. The first target is the serialized Brown enemy prefab; the second is transient `EnemyHealth` + `SpriteRenderer` without Rigidbody2D. Unity refreshed successfully before this run (`Tundra build success`, Editor.log line 47705).
- Evidence: `evidence/Task04-05_MeleeLiveEnemyCompatibility.txt`. This checks target binding and fallback position updates only; Melee attacks, ability damage/cooldowns/animation, live Player movement/health and kill-to-EXP remain **Needs verification**.
- Console retains an earlier unrelated MageRegression precondition exception because Magical.unity was not open; the Melee smoke itself logs PASS. A Unity Account API warning is environmental.
- Changed files in this micro-task: `MeleeController.cs`, `MeleeSkillController.cs`, `BalancingTestSmokeRunner.cs`, and evidence. No Scene, Prefab, serialized combat stat or teammate-owned file changed.

## TASK-04 integration boundary audit — runtime actor ownership

- Follow-up inspection confirmed why the live class loop cannot be enabled by wiring the current test manager into BalancingTest: `GunSkillTestArena.Awake()` unconditionally creates a camera, Player and fixed 8-target practice pool; `CharacterProgressionTest.OnPracticeEnemyDied()` awards EXP only to that active practice roster; `MeleeController` simulates its own `freePosition`/dummy HP and is not driven by GameScene's `PlayerController`/`PlayerHealth`. The existing `SetIntegrated*` methods bridge only this test rig.
- The reference scene `CharacterProgressionTest.unity` and `GameplayCharacterSelectionSetup` copy the practice actor roots into `Gameplay` and disable Gameplay's stock Player; that is a different scene architecture and cannot simply be copied into the GameScene-derived BalancingTest without resolving PlayerHealth/GameManager/EnemySpawner ownership and avoiding duplicate actors.
- This is an implementation gap in the owned TASK-04 live character integration, not a Boss/Elite dependency. No scene or source was changed during this audit. Avoid claiming the class selection/upgrade loop is integrated. Next implementation must give the existing actor controllers an explicit live Player/enemy binding (preserving their standalone practice mode), and then route the existing `MageExperience`/choice queue to that single owner. Verify this in BalancingTest before declaring PASS.
- `docs/project/STATE.md` remains dirty with teammate-owned edits and was not modified.

### TASK-04 micro-task — dynamic selected-player binding API (2026-12-03)

- Added `EnemySpawner.BindPlayerActor(Transform, Camera)` to update spawn framing and retarget existing melee/ranged enemies without re-running `ConfigureEnemy`, so current HP, EXP reward, speed and phase damage remain untouched.
- Added `GameManager.BindPlayerHealth(PlayerHealth)` to move the Game Over event subscription from the old actor to the currently selected actor.
- Unity Edit Mode smoke PASS: old actor death ignored after rebind; selected actor death ended the round; melee/ranged enemies retargeted; existing enemy stayed at 42 HP / 7 EXP reward. Evidence: `evidence/Task04-05_LivePlayerRebind.txt`.
- Compile/refresh PASS immediately before smoke (`Tundra build success`, Editor.log line 47994). This proves binding APIs in isolation, not character selection or live gameplay integration; those remain Needs verification.
- No scenes/prefabs changed. Teammate dirty files remain unstaged and untouched.

## TASK-04 continuation — live character selection integration (2026-12-03)

- `BalancingTest.unity` now has the existing Gun/Melee/Mage controller roots and `CharacterProgressionTest` copied from the progression test scene. Only this isolated scene was saved; GameScene, Gameplay, Magical, and prefab assets remain unchanged.
- `CharacterProgressionTest` can run without practice dummies in its `liveRunMode`, uses `EnemySpawner`-owned enemies for its roster and kill reward, and binds selected actor Transform/camera/PlayerHealth through `EnemySpawner.BindPlayerActor` and `GameManager.BindPlayerHealth`.
- Prior BalancingTest Play Mode observations: Gun auto-fire defeated spawned Brown enemies and advanced shared EXP/Level; Mage Fire defeated spawned enemies, advanced EXP, and opened the existing Level 6 upgrade choice. An Editor-only synthetic EXP hook advanced queued choices through L15; this is UI/pause sequence evidence, not kill-earned progression. See `evidence/Task04-05_LiveCharacterIntegration.txt`.
- **Partial / Needs verification:** live Melee kill/reward, lifesteal, combat hitbox/animation, live Q/E/R, exact Mage EXP bonus, pause timer freeze, map persistence after selected-class progression, and selected-class restart. The current source-level Melee lifesteal correction was made after the last confirmed Tundra build and needs compile verification.
- Regression status: the attempted CombatRegression was invoked with BalancingTest active and correctly failed its saved-GameScene precondition; this invocation is invalid evidence for GameScene behavior. Prior 120/120 GameScene regression from checkpoint 3 remains valid for the then-current GameScene path, but has not been rerun after live rebind changes.
- Boss is **OUT OF SCOPE / EXTERNAL DEPENDENCY**; the existing boss-phase integration point remains. No Boss combat, defeat, or victory is asserted. The already verified 480-second 12-phase farm run is reused; timer logic was not changed.
- Next: compile the final integration changes, test live Melee and kill EXP, test Q/E/R and pause/transition/restart behavior in BalancingTest, then rerun GameScene regression with GameScene active. Keep unrelated dirty teammate files unstaged.

## TASK-04 micro-task — live Melee roster fix (2026-12-03)

- Investigation isolated the Melee no-target cause: `EnemySpawner` and its serialized `enemiesParent` (`Enemies`) are separate root objects in BalancingTest. `CharacterProgressionTest.BindLiveEnemies` incorrectly called `liveEnemySpawner.GetComponentsInChildren<EnemyHealth>()`, so the Melee target roster stayed empty. This was a target-discovery bug, not low damage or an animation/timing issue.
- Fix: `EnemySpawner.GetOwnedEnemies()` now reads from the configured `enemiesParent`; the existing live roster binder uses that ownership API. No stats, prefabs, or main scenes changed.
- Compile PASS after Unity Assets > Refresh: `Tundra build success` at Editor.log line 52276; no C# errors. One recurring Unity Pipeline warning says Editor is not in automated mode; it is unrelated to project scripts.
- Play Mode PASS (isolated BalancingTest): selected Melee/Sát thủ, used the runtime-only damage-disable test hook, advanced synthetic XP through existing level-choice cards to L15, then resumed. Live spawned enemies received visible basic hit damage; kill-earned EXP advanced progression beyond L15 and opened a later passive choice. Q (Âm Bộ Trảm) produced its visible effect and a `16` damage indicator. This confirms target discovery, Melee basic damage, kill EXP and Q path in the live scene.
- Not verified by this run: lifesteal healing (health maximum also increased from level milestones; damage was disabled for the sustained target-discovery pass), exact damage per hit across repeatable samples, E/R, and survival/win rate. Do not count the synthetic EXP used for queue setup as kill-earned XP.
- GameScene regression rerun with GameScene active: **120/120 PASS**, `ALL CHECKS PASSED`, 0 fail lines, 0 runtime-error lines. Evidence: `evidence/Task04-05_GameScene_Regression_LiveRosterFix.txt`. It covers saved-scene references, exact cap, normal enemy stats/spawn position, respawn, map timers/intermission, victory, Game Over and restart. Scene was not saved.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**; no Boss behavior was implemented or asserted. The 480-second farm test was not repeated.
- Next: measure Melee lifesteal with controlled HP loss; verify live E/R unlock/use at L28/L40 and exact Mage XP bonus; test selection restart/map persistence and timer freeze; continue TASK-05 focused cleanup/restart checks only where needed. Keep the four-map timer evidence and teammate dirty files intact.

### TASK-04 micro-task — Level 40 queue hook (2026-12-03)

- Added an Editor-only synthetic XP command for Level 40 to the isolated BalancingTest test utility. Unity refreshed and compiled successfully (`Tundra build success`, 0.68s).
- Play Mode log confirmed Level 40 from 4,069 synthetic +1 XP calls. A level-choice queue was visible and progressed through Level 6; this validates hook and queue opening only, not kill-earned pacing.
- Rapid UI automation stalled, so E/R card availability/casts, processing all queued choices, pause/resume, and Mage XP multiplier remain **Needs verification**. No gameplay defect is inferred from the automation timeout.
- Evidence: `evidence/Task04-05_Level40_QueueHook.txt`. BalancingTest remains in Play Mode at a queued choice and was not saved.
- TASK-04 remains incomplete. The previously verified TASK-05 four-map farm/spawn and 120/120 GameScene regression remain reusable because related logic did not change.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**; no Boss combat or victory claim.

### TASK-04 micro-task — Q/E/R choice-queue smoke (2026-12-03)

- Added an Editor-only harness that drives the current `CharacterProgressionTest.Choose` method; no runtime gameplay logic, saved scene, prefab, or combat stat was changed.
- Compile PASS: latest Unity refresh `Tundra build success` in 0.72s; no new C# compile errors.
- BalancingTest Play Mode PASS using synthetic XP: 17 existing choices processed through L40; logged actual available Q cards at L15, E cards at L28, and R cards at L40. `pausedAtEveryChoice=True`, `queueCleared=True`, and final HUD showed Level 40, Q/E ready, R 3/3 charges.
- This verifies progression stages/cards, queue pause/resume and unlock state only. It does not verify mouse UI input, Q/E/R casts/effects/cooldowns, Mage/Melee skill branches, kill-earned pacing, or wave timer freeze. Mark those **Needs verification**.
- Evidence: `evidence/Task04-05_ProgressionChoiceSmoke.txt`; scene was not saved. A prior Edit Mode invocation was rejected by the test guard; the subsequent Play Mode run passed.
- TASK-04/05 remain in progress; Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**.

### TASK-04/05 continuation — Mage XP class bonus verification (2026-12-03)

- Editor-only smoke on `BalancingTest.unity` selected Mage/Hỏa through the existing Level 4 choice and observed `MageExperience.ExperienceMultiplier = 1.2`, equal to the existing `GameplayProgressionRules` Mage bonus (`+20%`). Play Mode log: `[Mage XP Bonus Smoke] PASS; level=4; mageMultiplier=1.2; expected=1.2; branch=Hỏa; XP was synthetic, not kill-earned.` Full evidence: `evidence/Task04-05_MageXpBonusSmoke.txt`.
- This supersedes earlier notes that the Mage bonus was entirely unverified, but only for class/branch selection applying the expected multiplier. EXP gained from a real spawned-enemy kill while Mage is selected and the impact on level pacing remain **Needs verification**.
- Compile verification: Unity Editor `Tundra build success` at Editor.log line 57134 after correcting the Editor-only harness. Earlier failed compile lines are historical; no new C# compile error was present at the successful build. No gameplay scene/prefab was saved or changed.
- Code/evidence commit: `29bc065a` (`test(balance): verify mage experience bonus`).
- Owned TASK-04/05 work continues. Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**; ordinary farm/spawn configuration and the verified 480s farm remain valid. Focus next on Melee lifesteal and the selected-player progression lifecycle; do not repeat the 480s run unless farm timer behavior changes.

### TASK-04/05 continuation — real Mage kill EXP application (2026-12-03)

- Focused BalancingTest Play Mode verified the existing live progression owner rewards a spawned normal enemy exactly once and applies Mage bonus: base reward 9, multiplier 1.2, expected EXP 11, actual cumulative progression delta 11; enemy was owned and in active roster. Log: `evidence/Task04-05_MageKillXpSmoke.txt`.
- XP used to open Level 4 class/branch selection was synthetic. The enemy defeat and observed XP delta were real. This is one controlled sample; map-long cadence/kill rate remains unverified.
- The earlier Mage bonus selection smoke and this kill sample supersede prior notes that Mage EXP behavior was entirely unverified. XP bonus selection and a single live reward are now PASS; progression pacing and multi-level overflow from combat remain Needs verification.
- An initial smoke invocation stopped at a harness reflection lookup error (`GetOwnedEnemies()` public API queried as nonpublic). Corrected harness compiled and a fresh run passed; no gameplay defect resulted.
- Code/evidence commit: `459342ca` (`test(balance): verify mage kill experience`). The unrelated dirty teammate files remain unchanged and unstaged.

### TASK-04/05 continuation — Melee lifesteal runtime path (2026-12-03)

- BalancingTest Play Mode focused smoke selected Melee/Sát thủ, wounded the live Player at runtime, then ran the existing `MeleeController.ApplyTrainingDamage` against an owned spawned enemy. Observed 26 damage, 10% lifesteal, and Player HP 90→92 (expected/actual heal 2); roster membership was true. Evidence: `evidence/Task04-05_MeleeLifestealSmoke.txt`.
- This verifies the existing Melee damage-to-lifesteal-heal path in Play Mode through an Editor-controlled invocation. It does not prove normal input or animation/hitbox timing, later-level stacking, or survival across an actual wave.
- Compile passed; no runtime exception from the successful smoke. One Unity/environment warning appeared in Console. No gameplay scene or prefab was changed/saved. Harness/evidence commit: `c52d5d28`.

## TASK-04/05 continuation — scope, map persistence and timer pause (2026-12-03)

- **Boss ownership:** Boss AI/combat/skills/stats/prefab are **OUT OF SCOPE / EXTERNAL DEPENDENCY**, owned by another teammate. This does not block assigned EXP/Level, class/branch integration, upgrades, ordinary enemy spawn, four-map farm, or restart work. Retain Moon/Inferno/Tundra final Boss-phase connection points; Forest has no Boss. Never claim Boss defeated or a real victory from an Editor-only skip.
- **Map transition smoke PASS:** in BalancingTest Play Mode, selected Mage/Hỏa moved Forest→Moon (X 0→35, Moon's serialized center) while Level/EXP (`4/0`) and Mage multiplier (`1.2`) stayed unchanged. Evidence: `evidence/Task04-05_MapAndTimerPauseSmoke.txt`. Setup XP was synthetic and phase advance was invoked directly; natural phase timing and Melee relocation remain Needs verification.
- **Upgrade pause smoke PASS:** choice stayed open with `Time.timeScale=0`; WaveManager remaining time held at `32.459` across 1.25 seconds of Editor real time. XP to open the choice was synthetic. This proves the timer freeze while the panel is open, not mouse-driven choice or manual resume.
- Selected-actor binding in MapManager and integrated Melee position synchronization on relocation are committed in `559408b2`. Compile passed (`Tundra build success`, Editor.log 60302); no primary scene or prefab was saved.
- Earlier focused evidence remains applicable for one real Mage kill reward with 1.2 multiplier, one Melee lifesteal hit, Q/E/R choice stages/queue, and fresh-run progression reset. Ordinary skill casts, mouse-driven card choice, selected-class restart path, and sustained survivability remain Needs verification.
- Reuse the 480-second farm/spawn evidence because this change did not alter wave timing/spawn. Rerun GameScene regression after shared-script changes. Boss stays external and is not a TASK-04/05 blocker.

### Regression verification status — map handoff change (2026-12-03)

The post-change GameScene regression is **Needs verification**. Unity was on GameScene in Edit Mode; UI automation selected a BalancingTest-only XP smoke command, which correctly rejected the wrong scene. The subsequent menu navigation timed out before the `Run Combat Regression` command was launched. This is a test-tool invocation issue, not a regression result. Prior 120/120 evidence predates `559408b2` and remains historical only. No scene was saved. Reuse the 480-second farm result because timer/spawn logic was unchanged.

### TASK-04/05 regression after selected-player map handoff — verified (2026-12-03)

- Re-ran `Tools > Brotato > Run Combat Regression` with `GameScene.unity` active after commit `559408b2`; this supersedes the failed menu-invocation note above.
- Result: **120/120 checks PASS**, `ALL CHECKS PASSED`; 0 failed checks and 0 runtime errors. Coverage includes saved-scene wiring, physics damage, enemy cap/spawn/replenishment, all four map timers/intermissions, Game Over and restart. Full output: `evidence/Task04-05_GameScene_Regression_PostMapHandoff.txt`.
- Unity automatically returned to Edit Mode. No scene or prefab was saved. This regression covers GameScene's legacy Player/combat flow, not the BalancingTest class-selection/progression path.
- Boss remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**; this test's map-4 Victory is the existing GameScene MVP behavior and says nothing about the separate four-map Boss design.

### TASK-04 — selected Melee relocation and progression retention (2026-12-03)

- Added a test-only Editor menu hook in `Assets/Editor/BalancingTestCharacterIntegrationSetup.cs`; it selects the existing Melee/Sát thủ choice in BalancingTest, advances the existing WaveManager through three farm phases, and observes the existing MapManager relocation event.
- BalancingTest Play Mode: **PASS**. Selected Melee actor moved X=0→35 on Forest→Moon; level/EXP remained 4/0 and EXP multiplier remained 1.0. Evidence: `evidence/Task04-05_MeleeMapPersistenceSmoke.txt`; Editor.log line 63561.
- XP used to open Level 4 was synthetic and phase changes were invoked directly; this verifies the selected Melee relocation binding and state retention, not natural 40-second progression. Normal movement/attacks through an entire map remain Needs verification.
- Compile passed after correcting an Editor hook accessibility issue by reflecting the existing internal actor property (`Tundra build success`, Editor.log line 63022). The transient compile errors from the initial test-hook draft were resolved before the Play Mode run. BalancingTest was stopped without saving.
- This supersedes the earlier “Melee relocation remains Needs verification” item in the map-handoff entry above. No runtime combat code, scene, prefab, or teammate-owned change was modified in this micro-task.

### TASK-04 — selected-class restart and single-owner XP (2026-12-03)

- Added an Editor-only BalancingTest smoke: select Melee/Sát thủ at Level 4 through existing choice methods, invoke the existing `GameManager.RestartRound`, then inspect the freshly loaded scene and defeat one owned normal spawn.
- Play Mode **PASS**: exactly one `CharacterProgressionTest` and one `MageExperience` remained; selected class reset; fresh run returned to Level 1 / zero total XP, Forest phase 0 and timeScale 1; the first owned enemy gave exactly 8 EXP once (`expected=8`, `actual=8`). Log: Editor.log line 64074. Setup XP was synthetic; restart and kill/reward used the real runtime paths.
- Compile PASS (`Tundra build success`, Editor.log 63759); no console errors in successful run. Evidence: `evidence/Task04-05_SelectedClassRestartSmoke.txt`. Scene stopped in Edit Mode without saving.
- This covers selected class reset and checks that the shared progression listener is not duplicated after reload. It does not replace manual UI click tests or prove long-run class combat/survival.

### TASK-04 — manual choice UI and skill-input smoke (2026-12-03)

- In BalancingTest Play Mode, used GameView mouse clicks to select Mage, Hỏa, and one upgrade card. The choice UI advanced normally. Existing synthetic progression hook then completed its Level 40 queue smoke (14 choices; each paused; queue cleared). Evidence: `evidence/Task04-05_Progression_UI_Input_Smoke.txt`.
- Q/E/R were sent in one short input sequence; effects appeared, but individual input-to-skill mapping and cooldown changes were not isolated. Mark actual Q/E/R cast/effect/damage/healing/cooldown **Needs verification**. Earlier queue and HUD unlock evidence remains valid for availability only.
- Unity Console showed zero errors and warnings at the end of the observed run. Play Mode stopped without saving. This is not proof of all choices being manually clicked, sustained class combat, or kill-earned progression pacing.

### TASK-04 — integrated Mage/Hỏa Q/E/R cast path (2026-12-03)

- Added and ran a test-only Editor smoke through the existing `CharacterProgressionTest.TryCast` in BalancingTest Play Mode. Mage/Hỏa was selected through the existing UI; Level 40 and core choices were opened with synthetic EXP.
- **PASS for this branch and code path:** Q/E/R each returned accepted; Q and E cooldowns started at 5.00s; R showed 11.49s remaining 0.5s after invocation. The GameView showed skill effects/cooldown state. Full output: `evidence/Task04-05_MageQERCastSmoke.txt`.
- This does not validate keyboard mapping in isolation, per-target damage/healing/control, cooldown completion, all Mage elements, or any Gun/Melee branches. Those remain **Needs verification**. Compile passed and the scene was stopped without saving.

## TASK-04/05 current scope status after Boss ownership update (2026-12-03)

Boss combat/AI/stats/prefab is **OUT OF SCOPE / EXTERNAL DEPENDENCY** and is not a blocker for the owned systems. Keep the existing Boss-phase handoff for Moon, Inferno, and Tundra; Forest remains without a Boss. Never report Boss defeated or a real victory from an Editor phase skip. Elite prefab availability remains an asset dependency; no fake prefab was created.

| Owned area | Implementation / evidence | Status and boundary |
|---|---|---|
| EXP / Level | One shared `MageExperience` owner in BalancingTest; existing curve/cap 50 and 6,370 EXP; overflow and multiple levels; owned-enemy reward once; Mage ×1.2 reward. `BalancingRunExperience` remains for the older smoke runner but its script is not serialized into `BalancingTest.unity`; selected-class restart observed one progression owner and one `MageExperience`. | **PASS for focused Play Mode smokes** (`Task04-05_PlayMode_Smoke.txt`, Mage kill and restart evidence). Long-run kill-earned pace to level 50 is not established. |
| Gun / Melee / Mage selection | Existing roots/controllers in isolated BalancingTest; live selected actor, health, camera and enemy target binding; one selected Melee map relocation; live kills/EXP observed for all three across earlier focused runs. | **PASS for focused integration paths**; not a full uninterrupted run or all branches. Baseline combat stats were not changed. |
| Upgrade UI / Q-E-R gates | Existing queue and choices; synthetic Level 40 smoke passed Q15/E28/R40 stages, pause on every card, queue clear/resume; a real mouse selection sampled Mage/Hỏa and one upgrade; Mage/Hỏa Q/E/R existing `TryCast` route accepted all three and started cooldowns. A separate Play Mode smoke queued Q/E/R Input System key-down events through `CharacterProgressionTest.Update`; cooldowns began at Q=5s, E=5s, R=12s. | **PASS for gate/queue and Mage/Hỏa input-event route in the isolated harness**. Physical keyboard input, remaining branches, measured skill effects on varied targets, and cooldown completion are **Needs verification**. Synthetic EXP is not combat progression evidence. |
| Progress retention / reset | Selected Mage and Melee actors relocated Forest→Moon; expanded Mage test retained class, branch, Q/E/R, stat/branch upgrades, passive ranks, level/EXP, and Mage XP multiplier through three `WaveManager.Update` phase advances using synthetic N events. Selected-class restart reset to Level 1/zero XP/Forest and one subsequent owned enemy awarded 8 XP once. | **PASS for the tested handoff/restart paths**. Natural 40-second expiry with selected class and equivalent full snapshots for other classes remain **Needs verification**. |
| Four-map farm / ordinary spawning | BalancingTest serialized 4 maps ×3 farm phases ×40s; full timer evidence totals 480s, with Moon/Inferno Boss phases bypassed only by Editor hooks; ordinary spawn/cap/config telemetry and GameScene regression retained. | **PASS for configured farm timers and sampled ordinary spawn behavior**. Stationary farm run had zero kills/EXP; it is not a survival, victory-rate or level-pacing test. |
| Restart / regression | GameScene regression 120/120 after selected-player handoff; BalancingTest restart and XP-owner smoke passed. | **PASS** for the listed regression and reset assertions; GameScene result covers its legacy player flow, not BalancingTest's selected-class combat. |

No owned implementation blocker is currently known. Remaining verification is bounded to real-input Q/E/R behavior beyond the Mage/Hỏa path, sustained combat/kill-earned leveling with selected classes, and natural timer-driven class persistence (the farm timer itself has already been timed). These limits do not include Boss combat or require repeating the 480-second timer run unless timer logic changes. Unity MCP was unavailable; Editor Play Mode and Editor logs were used. `docs/project/STATE.md` has unrelated teammate edits and was left untouched.

### TASK-04 — per-key input attempt

- Sent Q/E/R one at a time through desktop automation after selecting Mage/Hỏa and unlocking all slots in BalancingTest. The screenshots did not provide a clear per-key cooldown/effect transition; result is **Needs verification**, not PASS/FAIL, because frame-scoped key-down delivery by automation was not confirmed. See `evidence/Task04-05_KeyboardInput_Attempt.txt`.
- This does not override the Play Mode PASS for calling the shared `TryCast` path and observing cooldown starts; it leaves the actual keyboard event route to be verified separately.

## TASK-04/05 scope audit after Q/E/R input-event smoke (2026-12-03)

- Latest owned commit after follow-up persistence verification: `92088cc0 test(balance): verify progression retained across maps`; branch remains `codex/task-04-05-exp-map-integration`.
- TASK-04 owned behavior has focused implementation/evidence for one progression owner, real spawned-enemy EXP, overflow and level cap, level-4 class/branch selection, Q/E/R level gates, queued upgrades and pause, all three selected character paths, map relocation/restart, and Mage/Hỏa Q/E/R input-event acceptance. TASK-05 has serialized 4-map/12-farm-phase configuration, a 480-second timed run, sampled ordinary spawn/cap telemetry and the post-handoff GameScene regression. Evidence distinguishes synthetic setup from live kills/timers.
- These smokes do not establish a complete uninterrupted eight-minute player run, level-50 pacing from ordinary kills, a natural selected-class transition during the full 120-second Forest, every skill branch's real input/effects, or win rate/survivability. These remain **Needs verification**, not failures or Boss blockers.
- Boss combat/AI/stats/prefab remains **OUT OF SCOPE / EXTERNAL DEPENDENCY**. Preserve the configured final-phase connection for Moon, Inferno, and Tundra, Forest without Boss, and do not infer a Boss kill or victory. The missing Elite prefab is likewise an asset dependency; no fake prefab or Boss behavior was created.
- Unity MCP tools were unavailable; Unity 6000.3.25f1 Editor Play Mode and Editor.log supplied the live evidence. `GameScene.unity`, `Gameplay.unity`, `Magical.unity`, gameplay prefabs, combat stats, and teammate-owned dirty files were not changed. `docs/project/STATE.md` was not edited because it contains teammate changes.

### TASK-04 — Mage map persistence via `WaveManager.Update`

- Updated the existing Editor-only selected-Mage persistence smoke to advance three phases through the normal `WaveManager.Update` handler using synthetic N key-down events. It no longer calls the private `AdvanceMapPhase` method directly.
- Play Mode **PASS**: Mage/Hỏa moved Forest→Moon (X 0→35), Level/EXP remained 4/0 and multiplier remained 1.2. Compile succeeded (Editor.log line 68645); result at line 69110. Evidence: `evidence/Task04-05_MageMapPersistence_UpdateSmoke.txt`.
- This verifies the timer-end update/transition and relocation path under accelerated test input. The XP setup and phase-end N events were synthetic; natural 40-second expiry with selected-class persistence remains **Needs verification**. Scene was stopped without saving.

### TASK-04 — Mage skills/upgrades retained across map transition

- Expanded the Editor-only selected-Mage persistence smoke to reach Level 40, process 15 existing choices, snapshot Q/E/R, stat/branch upgrade counts, passive ranks, class/branch, Level/EXP and Mage XP multiplier, then advance phases via synthetic N events through `WaveManager.Update`.
- BalancingTest Play Mode **PASS** (Editor.log line 69927): Forest→Moon, actor X 0→35; Level/EXP 40/0 unchanged; Mage multiplier 1.7 unchanged; Mage/Hỏa, Q/E/R `0/1/0`, 28 stat levels, 25 branch levels and passive ranks `3/1/1/3` all preserved. `choicesPreserved=True`, `progressionPreserved=True`. Compile passed at line 69544. Evidence: `evidence/Task04-05_MageProgressionRetentionSmoke.txt`.
- Level 4→40 XP and N phase-advance events were synthetic. This verifies map persistence of progression fields through the normal WaveManager update path, not kill-earned pacing or natural 40-second expiry. Other classes' skill snapshots remain **Needs verification**.

### TASK-04 — Mage Q/E/R Input System event route

- Added an Editor-only BalancingTest smoke that queues separate synthetic Q/E/R key-down events, calls the existing `CharacterProgressionTest.Update` handler, and releases each key before the next event. This exercises the input route without invoking `TryCast` directly.
- Play Mode **PASS** for Mage/Hỏa at Level 40: Q and E each started a 5.00s cooldown; R started a 12.00s cooldown. Compile succeeded (`Tundra build success`, Editor.log line 67849); Play Mode result is at line 68276. Filtered Unity Console showed the PASS entry and zero errors; one overall warning was present and is not attributed to the smoke. Evidence: `evidence/Task04-05_MageQERInputEventSmoke.txt`.
- The queued events were synthesized by the Editor-only runner. Physical keyboard delivery, skill damage/heal/control outcome, cooldown completion, other Mage elements, and Gun/Melee branches remain **Needs verification**. This supersedes the prior uncertainty about whether `CharacterProgressionTest.Update` maps Q/E/R into Mage/Hỏa cast calls, but not the physical-key attempt.

### BalancingTest — phản hồi one-hit và mật độ quái (2026-12-03)

- Theo phản hồi người chơi thử `BalancingTest`, quái thường bị hạ sau một đòn và mật độ thấp. Đề xuất cô lập chỉ áp dụng trong scene này: bonus mỗi mốc chỉ số chuyển sang cấu hình TASK-02 B (HP/damage +5%, speed +1%); Melee thường 9 và Mage Hỏa 16. CombatBalanceTest tiếp tục dùng cờ test hiện có; scene gameplay khác giữ giá trị gốc.
- Serialized Farm của Forest/Moon/Inferno/Tundra đổi HP thành **40/50/60/70**. Ba pha mỗi map có spawn interval lần lượt: Forest **1.8/1.2/0.9s**, Moon **1.5/1/0.75s**, Inferno **1.2/0.85/0.65s**, Tundra **1/0.75/0.55s**; living cap lần lượt **8/11/14**, **11/14/17**, **14/17/20**, **17/20/23**. Batch vẫn 1; duration, XP reward, damage và speed quái giữ nguyên. Số lượt spawn lý thuyết trong 12 pha tăng từ khoảng **370 lên 528 (+43%)** nếu không chạm cap; đây không phải số spawn/kill thực tế.
- `Assets/Editor/BalancingTestSceneSetup.cs` được đồng bộ với các cấu hình và không thêm `BalancingRunExperience` khi `CharacterProgressionTest.liveRunMode` quản lý tiến trình.
- Unity reload scene và compile thành công (`Tundra build success`, Editor.log gần dòng 72842); Inspector xác nhận `MapManager` có 4 map/3 pha Forest. Play Mode khởi động được, lên Level 2 trong Forest và spawn quái; lượt thử dừng ở Game Over khi nhân vật đứng yên, nên **không phải phép đo tỷ lệ thắng/khả năng né khi chơi chủ động**. Console khi dừng có 0 error, 1 warning: Unity AI Toolkit không truy cập được Account API; chưa thấy đó là cảnh báo gameplay.
- **Needs verification:** số hit/TTK theo từng hệ và cấp, cap sống trên đủ pha, kết quả chơi có di chuyển, HP cuối map và tỷ lệ thắng. Không sửa lỗi compile lịch sử `IsChargingOrb`/`KeyboardState` ở Editor.log vì build mới nhất đã thành công và các lỗi đó là log cũ.

## Đồng bộ âm thanh và kỹ năng BalancingTest · 2026-12-03

- Live run bật cùng hệ âm thanh `GameplayAudio` với Gameplay. Danh sách nhận sát thương của kỹ năng Súng và Cận chiến cập nhật theo quái do `EnemySpawner` quản lý, giữ trạng thái đòn đang chạy và nhận cả quái ngoài 20 ô của sân thử.
- Quái thật nhận thành phần xử lý làm chậm, choáng, đẩy và hút của Súng. Giới hạn vị trí sân thử chỉ áp dụng cho bia tập. Thông số cân bằng, lịch wave và dữ liệu map giữ nguyên.
- Kiểm chứng: biên dịch runtime và Editor theo cấu hình Unity của nhánh, kiểm thử C# cô lập danh sách 45 quái, đổi danh sách trong lúc giữ trạng thái đòn, gắn hiệu ứng cho quái mới và danh sách rỗng. Needs verification: âm thanh, va chạm và thời lượng thực tế trong Play Mode vì Unity đang giữ khóa dự án.
- Luồng hiện tại qua được pha farm đến chỗ khóa boss. `WaveManager.BeginBossPhase()` chủ động khóa khi prefab thiếu combat và chưa có vòng đời kết liễu boss. Chưa xác minh một lượt demo đi hết bốn map.


### Rà Q/E/R và hiệu ứng phòng thủ

- **Shotgun**: Q gồm Lưỡi đạn càn quét, Áp lực công phá và Phun lửa, đều gây sát thương. E có Lưỡi cưa gây sát thương theo nhịp khi trong tầm và Giáp phản pháo chặn đòn, phát đạn trả khi chặn.
- **SMG**: Q gồm Kíp nổ gây sát thương diện, Băng đạn cộng hưởng gây sát thương qua đạn vệ tinh và Hồi máu chỉ hồi phục. E có Hỏa lực leo thang gây độc qua đạn trúng mục tiêu và Đạn phân rã gây thêm sát thương khi tiếp tục bắn trúng mục tiêu bị đánh dấu.
- **Rocket**: Q gồm Vết rách không gian, Xuyên kích hồi quy và Thiên thương. E gồm Cổng xuyên kích gây sát thương theo nhịp và Mỏ neo xuyên tâm gây sát thương khi liên kết đứt. Bốn chiêu cuối Súng đều có sát thương theo vùng hoặc đường đạn.
- **Cận chiến**: Q/E dùng bộ va chạm theo form Sát thủ, Đao sĩ, Kiếm khí. Bất Diệt Chiến Ý cường hóa đòn thường. Ba chiêu cuối dùng vùng trúng đòn theo các nhịp hoạt ảnh. Bị động Phản Kiếm Quyết giảm sát thương và phản đòn khi nhận đòn thật.
- **Pháp sư**: Hồi phục chỉ hồi máu. Sóng xung kích gây sát thương và đẩy. Trọng lực gây sát thương theo thời gian và hút. Ngưng Đọng Thời Gian khống chế, không tự gây sát thương. Thiên Tinh Giáng Lâm và Thiên Cầu Ma Lực gây sát thương khi thiên thạch hoặc đạn trúng.
- Đã biên dịch runtime và Editor. Đối chiếu GUID các bộ ảnh Súng, Cận chiến và Pháp sư giữa hai scene. Kiểm thử cô lập xác nhận chặn đòn, giảm sát thương, khoảng miễn đòn sau khi trúng và đường sát thương thường. Needs verification: hình ảnh, sát thương thực tế và thời lượng từng lần tung trong Play Mode.


## Tích hợp quái và boss từ bot-play · 2026-12-06

- BalancingTest dùng bản sao riêng của bốn lính thường Brown, Green, Red và Snow. Chỉ đổi sprite và Animator Controller của prefab. Giữ nguyên AI, collider, tốc độ, HP, sát thương, EXP, số lượng và lịch spawn từ BalancingTest.
- Ba boss ở Moon, Inferno và Tundra dùng prefab, AI và VFX lấy từ `feature/bot-play` (`a5ece500`). Các mức HP mỗi mạng và số mạng lần lượt là 300 × 2, 400 × 3 và 600 × 4. Forest giữ luồng không boss. Boss không tính vào giới hạn quái hỗ trợ. Hết thời gian mục tiêu chỉ dừng spawn quái hỗ trợ. Chờ boss mất mạng cuối và phát xong animation chết mới qua map.
- Asset riêng nằm trong `Assets/Prefabs/BalancingTestEnemies/`. Script boss nằm trong `Assets/Scripts/Enemy/BalancingTest/`.

Đã biên dịch runtime và Editor. Đã so sánh cấu hình pha/quái trước và sau, kiểm tra GUID tham chiếu và đối chiếu các tên state animation với Animator Controller của ba boss. Needs verification: Play Mode đấu boss và chuyển map vì dự án đang được mở trong Unity.


## Thay map và đội hình bằng bản bot-play

- BalancingTest dùng hierarchy `RobodenMaps` của bot-play, tâm map 0/42/84/126, nửa kích thước 17 × 10, cùng vật cản và điểm xuất hiện dọc trong viền. Vị trí sinh tránh collider đá và người chơi.
- Mỗi biome lấy tỷ lệ lính thường, cung thủ và tinh nhuệ từ số lượng gốc bot-play. Tinh nhuệ mở sau 15 giây của map. Tổng giới hạn sống, batch, thời gian pha, khoảng cách giữa lượt sinh, HP, sát thương, tốc độ và EXP giữ nguyên theo từng pha BalancingTest. Quái hỗ trợ khi đánh boss dùng thiết lập cũ.
- Đối chiếu tĩnh: thông số đủ 12 pha farm và hỗ trợ giữ nguyên, 1.701 đối tượng map được nhập và không tạo tham chiếu scene bị thiếu. Cần kiểm tra Play Mode từ Forest đến hết boss cuối vì Unity hiện giữ khóa của dự án.


## Vật phẩm và thanh máu boss

- `BalancingRunPickups` chỉ được gắn cho lượt chơi có boss thật. Nguồn sprite nằm ở `public/item` và bản nhập runtime ở `Assets/Resources/BalancingTestItems`.
- Tinh nhuệ có 35% rơi chìa, tối đa 3 chìa rơi mỗi map. Trái tim có 8% và vàng có 24%, giới hạn đồng thời 4 trái tim và 10 vàng. Cả hai hồi 10% HP tối đa khi nhặt, làm tròn lên vì HP là số nguyên.
- Boss rơi sao ở mạng cuối. Phải nhặt sao và chờ hoạt ảnh chết hoàn tất mới chuyển map. Thanh boss vẽ theo tổng HP và số mạng còn lại, có vạch chia và hiệu ứng tụt máu lấy cảm hứng từ `health-bar-hit.png`.
- Runtime/Editor build thành công. Kiểm tra cô lập xác nhận trần vật phẩm, tỷ lệ vàng gấp ba, sao boss rơi, HP qua nhiều mạng và toàn bộ khung sprite cắt hợp lệ. Cần xác nhận giao diện và nhặt vật phẩm trong Play Mode.


## Khóa biên map và tinh chỉnh HUD

- BalancingTest dùng vùng chơi 34 × 20 đơn vị bên trong nền 36 × 22. Cả ba camera theo nhân vật và giới hạn toàn bộ khung hình theo map. Player và quái dùng biên theo collider, gồm cả di chuyển trong kỹ năng, cú lao và đẩy lùi. Các vị trí sinh wave nằm dọc viền trong map.
- Vật phẩm hiển thị gấp đôi, vàng cộng vào bộ đếm của lượt chơi và được giữ khi chuyển map. Thanh boss thu gọn và cố định ở mép trên.
- Đã kiểm tra biên của bốn Tilemap, thử toán học vị trí actor/camera ở năm tỷ lệ màn hình và biên dịch runtime/Editor. Cần xác nhận trong Play Mode.


## Sảnh 138 và màn qua màn 141

- `MainMenu` dùng ảnh sảnh của mục Audio 138 và bản nhạc `138-1`. Nút Bắt đầu → Vào game dẫn đến `BalancingTest` theo Build Settings.
- Hạ boss phát nhạc chiến thắng `141-1` và hiện lời nhắc nhặt sao. Sau khi nhặt sao và hoạt ảnh chết kết thúc, hiện màn Qua màn. Forest mở màn này khi hết pha cuối. Bấm Tiếp tục mới chuyển map và phát nhạc map mới. Map cuối dùng màn Chiến thắng có nút Về sảnh.
- Đã so sánh nội dung hai WAV với nguồn Audio, biên dịch runtime và Editor, kiểm thử logic tạm dừng/tiếp tục. Chưa xác nhận giao diện hoặc nghe nhạc trực tiếp trong Play Mode.

## Cập nhật hoạt ảnh boss từ bot-play fe11549b

- Skeleton dùng hiệu ứng bung và tan, Golem dùng lưới lửa neo ở miệng, Yeti dùng tuyết lăn, vòng cảnh báo đóng băng và bão tuyết mới. Giữ chỉ số và lịch thi triển của BalancingTest. Đã biên dịch runtime/Editor và kiểm tra cả ba prefab nối tới script riêng mới. Chưa kiểm chứng hình ảnh trong Play Mode.

## Cập nhật boss từ bot-play 144e2fef

- Đã nhập combo lao nối xoay của Skeleton, khạc lửa khớp vùng hiệu ứng, điểm phóng ở tay và bẫy dung nham của Golem, cùng clip đi lặp mượt và thứ tự chiêu của Yeti. Giữ HP, số mạng, sát thương, chỉ số hồi chiêu và thời gian gây sát thương của bẫy từ BalancingTest.
- Đã biên dịch runtime và Editor. Năm kiểm tra tĩnh của bot-play đã chạy với đường dẫn bộ boss BalancingTest và thời lượng bẫy hiện hành. Chưa kiểm tra trong Play Mode.
