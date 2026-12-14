# Game design: current and planned

Sources: [original plan](../project/ke_hoach_do_an_game_2d_brotato_like.md), scripts/prefabs/GameScene and explicit conversation decisions. Distinguish current behavior, defective intended behavior and planned scope.

## Cân bằng BalancingTest

HP và sát thương của quái thường, cung thủ, tinh anh và boss giảm 10%, làm tròn đến đơn vị gần nhất. Với tinh anh, áp dụng mức giảm sau hệ số tinh anh.

## Minigame trong trận boss BalancingTest

Moon, Inferno và Tundra nhận một trong ba minigame Chém trái cây, Vượt Cổng Gió và Ném dao. Thứ tự được xáo một lần mỗi lượt chạy. Khi boss đang sống và người chơi đã nhặt đủ ba chìa ở map đó, HUD mở nút minigame. Ba lượt tốn lần lượt 10, 20, 30 xu và một chìa mỗi lượt.

Trận chính tạm dừng khi chơi minigame. Chỉ chơi lại sau khi thua và còn lượt. Thắng lần đầu làm boss mất 25% tổng HP của trận đấu rồi khóa minigame trên map đó. Thua hoặc bấm Esc quay về trận làm giảm tốc chạy 90% trong 3 giây.

## Ba lõi cuối Cận chiến trong sân thử

Ba lõi dùng chung các nhánh Cận chiến trong `HexcoreSkillPreview` và `CharacterProgressionTest`. Các giá trị sát thương dưới đây là mốc thử ban đầu.

| Lõi | Vùng tác động | Sát thương |
| --- | --- | --- |
| Thiên Vẫn Trảm | Vùng tròn bán kính 3,4 unit quanh điểm đáp | 65 một lần lúc đáp |
| Tam Thiên Kiếm Quyết | Ba sóng đi 3,6 / 4,95 / 6,3 unit, rộng 1,72 / 2,56 / 3,4 unit | 19 / 25 / 31, một lần trên mỗi mục tiêu cho mỗi sóng |
| Vạn Ảnh Tuyệt Sát | Hai lượt, mỗi lượt bốn đường lao chém dài 6,7 unit và rộng 1,44 unit. Nhát cuối bán kính 2,55 unit | 22 mỗi lượt, dù trúng nhiều đường trong lượt đó. Nhát cuối gây 39 |

## Concept and controls

Single-player 2D top-down survival shooter inspired by Brotato, for three student developers. Prioritize a complete explainable loop over content volume.

Current: WASD movement, mouse-directed aim, continuous automatic fire; no click-to-fire/reload/weapon switching. ESC Pause is planned, not implemented. Detailed mouse-aim design and explicit user work override inconsistent introductory automatic-target wording.

## Current loop/outcomes

Open GameScene -> move/dodge/shoot -> enemies spawn/pursue -> bullets damage/kill -> survive each timer -> 2-second Wave Complete -> next wave -> finish wave 3 -> ALL WAVES COMPLETE.

Player HP zero -> GAME OVER. Both terminal outcomes freeze combat and offer PLAY AGAIN (fresh scene reload). One life; temporary test respawn removed. Final completion now has a distinct Victory state; Main Menu is not implemented.

Three waves share one scene. Intermediate completion freezes combat for 2 real seconds, clears remaining enemies/bullets and protects Player from damage. Player position/HP persist without healing. Resume movement, shooting and spawning after the announcement.

## Current values

- Player max HP 100, movement speed 5 units/s; normalized WASD prevents faster diagonals.
- Contact damage 10; global Player immunity 0.75s after accepted hit, including multiple attackers.
- PlayerVisual uses upright four-direction Idle/Run sprites based on WASD; diagonals prefer the horizontal visual direction and standing keeps the last direction. Gun independently aims at mouse and flips left-facing sprite.
- At HP zero, Game Over still freezes combat immediately; a one-shot directional Death animation continues with unscaled animation time and holds its last frame. No extra life or gameplay delay.
- One gun, interval 0.2s/shot (5 shots/s); bullet damage 10, speed 10 units/s, lifetime 3s.
- Bullet disappears after enemy hit/lifetime. Consumed-hit guard prevents repeated damage; redundant Box trigger disabled in prefab. Real Play Mode test with both triggers enabled confirmed one 10-damage hit.
- HP is nonnegative; HP zero is terminal for the current round.

## Enemies/difficulty

Only one Enemy prefab, spider visual; base HP 30, speed 2 units/s, contact damage 10. No enemy shooting/kill reward/drop.

Spawn occurs on four sides outside orthographic camera, margin 1, minimum distance 3 from Player. Cap counts active living EnemyHealth under Enemies, not total spawns. Kills free room for replacements until timer expires.

Current explicit user-approved tuning, saved on WaveManager:

- Wave 1: duration 30s, cap 10, enemy HP 10, spawn interval 1.5s, speed 2 units/s.
- Wave 2: duration 30s, cap 15, enemy HP 20, spawn interval 1s, speed 2.5 units/s.
- Wave 3: duration 45s, cap 30, enemy HP 30, spawn interval 0.6s, speed 3 units/s.

Absolute WaveSettings replace the defective multiplier switch. New spawns and the initially placed enemy receive current wave HP/speed; prefab base values are not multiplied. Settings are inline serialized data, not WaveData assets yet.

Latest user request changes only Wave 3 from 30 to 45 seconds. Balance numbers require a full-duration human playtest; the accelerated Unity regression confirms functionality, not difficulty/fun.

## Planned final scope (not implemented)

- 9 waves in one gameplay scene: Forest 1-3, Desert 4-6, Dungeon 7-9. Themes change visuals, not mechanics.
- Normal/Fast/Tank enemies; no ranged enemies in main version.
- Four gun levels tied to kills, Kill Count/level HUD. Threshold/damage/rate tables in plan are examples, not active configs.
- Health, temporary Speed and temporary Damage pickups; chance-based drops. Example 20% chance/weights/effects are proposed, not present.
- WaveData and selected ScriptableObject tunables; avoid elaborate data frameworks for every value.
- Main Menu/Pause/Wave Complete/Game Over/Retry/Menu/final Victory, finished HUD, audio/effects/basic animation and Windows executable/demo/report.
- No inventory/shop/economy/save-load in first scope. Boss/multiple guns/multiplayer/quests/leaderboards/advanced AI/pooling only optional after core completion.

## Milestones and open rules

Week 1-2 foundations/combat and Week 3 survival loop exist. Requested MVP fixes passed actual Play Mode regression, including transitions and win/loss retries. Week 4 transition is implemented; inline Inspector wave data exists but reusable ScriptableObject WaveData remains a future task.

Current camera policy: track Player XY, preserve Z, free movement without arbitrary arena walls. A future authored map may define boundaries/clamping. Leftovers are cleared at intermissions; Player HP persists. Windows build and full-duration balance remain unverified. Add only the requested feature; stabilize core before extra polish/content.

## Cây Pháp sư 20 cấp, 4 màn (thiết kế; bản thử kỹ năng đã có)

`magicstree.drawio` là bản phân cấp hiện hành cho nhánh Pháp sư. Theo phân chia người dùng chốt: màn 1 cấp 1-4, màn 2 cấp 5-8, màn 3 cấp 9-14, màn 4 cấp 15-20. Bản thử trong `Magical.unity` có nhân vật, skill Q, bốn nhánh đánh tự động, nâng cấp/lõi và ba ultimate E. Có thể chọn cấu hình bằng `MageLoadout` Inspector hoặc bảng test trong Game View khi Play Mode; bảng test có nút bất tử tạm thời và đặt lại cảnh. Chưa có EXP, lên cấp, UI chọn skill theo cấp hay tích hợp vào vòng chơi GameScene. Các trị số là mốc cân bằng ban đầu; cần playtest thêm.

Boss miễn nhiễm các hiệu ứng khống chế của Pháp sư (đẩy lùi, làm chậm, đóng băng, dừng thời gian) nhưng vẫn nhận sát thương trực tiếp và sát thương theo thời gian.

| Mốc | Lựa chọn |
| --- | --- |
| Cấp 2 | Chọn Pháp sư, nhận thêm 30% EXP. |
| Cấp 3-4 và 6-8 | Mỗi cấp chọn một chỉ số nền theo sơ đồ. |
| Cấp 5 | Chọn **một** trong ba skill chủ động bên dưới, dùng phím Q. |
| Cấp 9 | Chọn **một** nhánh Hỏa, Băng, Quang hoặc Ám. |
| Cấp 10-12 | Mỗi cấp chọn một trong ba nâng cấp của nhánh đã chọn. |
| Cấp 13-14 | Mỗi cấp chọn một lõi khác nhau trong bốn lõi của nhánh, tổng hai lõi. |
| Cấp 15 | Chọn **một** trong ba ultimate dùng chung, dùng phím E. |
| Cấp 16-18 | Mỗi cấp chọn một chỉ số nền theo sơ đồ. |
| Cấp 19-20 | Mỗi cấp chọn một trong **hai lõi còn lại** của nhánh; đến cấp 20 có đủ bốn lõi, không mua trùng lõi. |

Trong phòng thử `Magical.unity`, bảng test cho tạo lại 1-30 bù nhìn đứng yên, không gây sát thương, chỉnh HP và bán kính đặt quanh Pháp sư. Có nút trừ 25 HP để thử Hồi phục dù chế độ bất tử đang bật. Các nút này chỉ phục vụ thử skill.

#### Skill cấp 5

| Skill | Kích hoạt và hiệu quả | Hồi chiêu |
| --- | --- | --- |
| Hồi phục | Q: hồi ngay 25 HP, không vượt HP tối đa; chỉ kích hoạt khi chưa đầy máu. | 25 giây |
| Sóng xung kích | Q: gây 15 sát thương một lần trong bán kính 2,5 m quanh Pháp sư và đẩy quái thường ra 1 m. Boss chỉ nhận sát thương. Hình ảnh là một đợt bùng nổ từ tâm lan ra; chỉ phát đoạn nổ đầu ở tốc độ chậm. | 12 giây |
| Vùng trọng lực | Q tại vị trí chuột cách Pháp sư tối đa 7 m: tạo vùng bán kính 2,5 m trong 4 giây, gây 3 sát thương/giây và làm chậm quái thường 35% khi ở trong vùng. | 20 giây |

Mỗi skill Q là một lần kích hoạt; hồi chiêu tính theo thời gian gameplay, dừng khi tạm dừng hoặc chuyển màn. Các skill này không tự hồi HP, gây sát thương hay áp dụng hiệu ứng khi chưa được kích hoạt.

#### Nhánh cấp 9 và trạng thái

- **Hỏa:** cầu lửa nổ bán kính 1,5 m, gây 20 sát thương trực tiếp và đốt 4 sát thương/giây trong 3 giây (thêm tối đa 12 sát thương nếu cháy đủ thời gian).
- **Băng:** Hơi thở băng gây 15 sát thương cho mỗi quái trúng, làm chậm 30%. Hiệu ứng hơi thở bám theo nhân vật và hướng chuột khi đang phát. Mỗi lần thi triển chỉ ghi **một lần trúng trên mỗi quái**, dù animation có nhiều frame. Sau **6 lần trúng trên cùng quái**, quái thường đóng băng cứng 2 giây; boss chỉ nhận sát thương, không nhận làm chậm hay đóng băng. Chậm kéo dài 2,5 giây và được làm mới khi trúng lại. Số lần trúng tích lũy hết hạn nếu 6 giây không trúng Băng; khi đóng băng thì đặt lại về 0. Lớp băng tăng dần dùng một renderer, cắt phần vỏ dưới của từng frame trong `freeze-v2-d9694c96.png`, neo pivot ở đáy và đặt theo chân quái; giai đoạn hình thành dùng frame 30–34 (đếm từ 0). Lần thứ 6 giữ frame vỏ hoàn chỉnh trong thời gian đóng băng, không phát thêm sheet thứ hai. Cần kiểm tra hình ở kích thước thật trong Play Mode.
- **Quang:** cột sáng gây 8 sát thương mỗi nhịp trong 4 nhịp, tối đa 32 sát thương nếu cùng quái nhận đủ bốn nhịp.
- **Ám:** nguyền tối đa 3 quái cùng lúc; mỗi quái bị nguyền nhận 5 sát thương/giây và bị chậm 15%. Bản thử bắn đạn tự tìm quái gần nhất trong 7 m, ưu tiên quái chưa bị nguyền khi còn chỗ; lời nguyền kéo dài 4 giây và được làm mới khi trúng lại. Giới hạn mục tiêu có thể tăng qua nâng cấp. Các thông số chọn mục tiêu/thời gian này là mặc định thử nghiệm, cần cân bằng tiếp.

`Tụ Hàn` ở nhóm lõi Băng: cùng một quái trúng Băng sẽ tích tối đa 2 tầng. Đòn Băng kế tiếp gây thêm 10% sát thương mỗi tầng; xóa tầng khi quái đóng băng hoặc hết chậm. Tầng `Tụ Hàn` là trạng thái tính bằng code và dùng lại hiệu ứng Băng hiện có.

Các lựa chọn nâng cấp cấp 10-12 và bốn lõi từng nhánh giữ nguyên tác dụng ghi trong sơ đồ, trừ `Băng Thương` đã đổi thành `Tụ Hàn`. Hiệu ứng cháy/nguyền không quyết định sát thương bằng animation; sát thương và thời gian do code quản lý. Bản sao 20 PNG đã được nhập vào `Assets/Art/Mage`; file gốc trong `public/` được giữ nguyên. Bản thử dùng sheet trực tiếp bằng `Sprite.Create`, chưa tạo AnimationClip riêng.

### Ultimate dùng chung ở cấp 15 (đã có trong bản thử)

Chọn một ultimate bất kể nhánh Hỏa/Băng/Quang/Ám; nhấn E để kích hoạt. Boss không bị dừng thời gian hay khống chế cứng. Hồi chiêu bắt đầu khi hiệu ứng kết thúc hoặc khi quả cầu được phóng; hồi chiêu dừng trong Pause/chuyển màn. Các con số là mốc cân bằng ban đầu cần playtest.

| Ultimate | Quy tắc kích hoạt và hiệu quả | Hồi chiêu |
| --- | --- | --- |
| Ngưng Đọng Thời Gian | E: dừng di chuyển và tấn công của quái thường trong 3 giây; Pháp sư vẫn di chuyển và đánh. Sát thương gây lên quái bị dừng được cộng dồn và áp dụng một lần khi thời gian chạy tiếp, không có hệ số thưởng. Boss tiếp tục hoạt động và nhận sát thương ngay. | 60 giây |
| Thiên Tinh Giáng Lâm | E tại điểm chuột trong tầm 8 m: đánh dấu vùng bán kính 3 m trong 2 giây. Gọi 5 đợt sao rơi, cách nhau 0,4 giây; mỗi đợt chọn một quái còn sống trong vùng làm tâm và gây 12 sát thương trong bán kính 1 m, mỗi quái chỉ nhận tối đa một lần sát thương mỗi đợt. Nếu vùng trống, đợt đó không gây sát thương. | 45 giây |
| Thiên Cầu Ma Lực | E tạo quả cầu trong tối đa 8 giây. Mỗi đòn Pháp sư đánh trúng quái trong lúc đó cộng 1 năng lượng, tối đa 6. Nhấn E lần nữa hoặc hết 8 giây sẽ phóng `2 + năng lượng` phi đạn (2-8), mỗi đạn tự tìm quái gần nhất trong 8 m và gây 12 sát thương một lần; không có mục tiêu thì đạn biến mất. | 45 giây sau khi phóng |

Ba ultimate dùng PNG PixelFX trong `Assets/Art/Mage`, phát qua `MageEffectLibrary` và chọn trong `MageLoadout` Inspector. Play Mode regression đã kiểm tra logic TimeStop, StarFall và ArcaneOrb, nhưng cần playtest thao tác phím E, hình ảnh và cân bằng. Chưa có lựa chọn UI. Cổng Lưu Đày đã bị loại khỏi cây skill.

## Mage level progression implementation

The separate Magical preview now implements the planned 20-level choices. Threshold `10 + 2 × (level − 1)` XP preserves overflow. Level 2 applies +30% XP; ordinary enemy XP is `ceil(max HP × 0.25)`, while training dummies give zero. Stat cards currently add +15 max/current HP, +7% movement or +7% automatic attack speed; each can be chosen at most five times. These stat values are implementation defaults pending the missing `magicstree.drawio`, and need balance testing. The level-choice UI offers 3 options by default and all 4 elements at level 9; smaller pools remain smaller rather than duplicating choices. It pauses combat until selection. This feature is restricted to Magical, with Editor-only XP and skill-test controls; GameScene remains unchanged.

## EXP test rule for Gun, Melee and Mage in Gameplay (2026-11-27)

This temporary rule applies only to `Gameplay.unity`; it does not change `Magical.unity` or integrate progression into `GameScene.unity`.

- Award XP directly when an ordinary moving enemy dies in normal-dummy target mode: `ceil(MaxHealth × 0.25)` (13 XP for the default 50 HP target; 25 XP for a 100 HP target). Stationary training dummies and both boss target modes award zero.
- Reuse the Mage threshold formula: level 1 requires 10 XP, increasing by 2 per prior level. The trial cap is level 6 to match its existing choice sequence.
- Carry overflow across levels. Show one choice per reached level and keep gameplay paused until the queue is empty. Discard remaining XP at level 6 because the trial has no higher level.
- After the level-2 branch choice, Mage receives the existing ×1.3 multiplier for future awards; Gun and Melee stay at ×1.0. The bonus is not applied retroactively.
- Reuse existing system/branch/passive/skill/ultimate choices at levels 2–6; the initial EXP integration did not add stat cards. The shared trial cores are specified in the following section. XP buttons are compiled only in the Unity Editor.

These are explicit trial choices because Gameplay had no XP rule. The reward and level-6 cap are not final balance values.

## Lõi chỉ số dùng chung trong Gameplay (2026-11-27 · provisional)

Các lõi chỉ áp dụng trong `Gameplay.unity`; đây là mức thử dùng chung vì tài liệu chưa chốt cho ba hệ. Mỗi lõi tối đa 5 lần, phù hợp giới hạn stat card đang có của Mage preview:

| Lõi | Mỗi lần chọn | Tối đa | Áp dụng |
| --- | --- | --- | --- |
| Bonus HP | +15 HP tối đa và +15 HP hiện tại | 5 | Cùng quy tắc `Sinh lực` của Mage; chỉ cộng khi người chơi còn sống, HP hiện tại không vượt max. |
| Move Speed % | +7% cộng tuyến tính | 5 | Nhân tốc độ WASD/free movement của hệ đang chọn với `1 + 0.07 × rank`. |
| Damage % | +7% cộng tuyến tính | 5 | Nhân sát thương do hệ đang chọn gây ra, gồm đòn tự động, skill và sát thương theo thời gian. Mỗi điểm sát thương được làm tròn lên để buff không biến mất ở hit nhỏ. |
| Attack Speed % | +7% cộng tuyến tính | 5 | Chỉ giảm nhịp đòn đánh tự động: chu kỳ bắn của Gun, đòn thường tự động của Melee, và chu kỳ đánh nguyên tố tự động của Mage. Không giảm hồi chiêu hay thời gian thi triển Q/E/R. |

Lõi hợp lệ được ghép vào menu lựa chọn cấp 2–6 cùng lựa chọn hệ/nhánh/kỹ năng đang có; hệ/nhánh cấp 2 vẫn giữ lựa chọn bắt buộc. Ở các menu có lõi, chỉ hiện lõi dưới cap, mỗi loại một lần; nếu còn ít loại hợp lệ thì chỉ thêm đúng số đó, không tạo bản sao. Lõi HP tăng đồng thời max/current 15 nên giữ nguyên lượng máu thiếu tương đối; không hồi sinh người chơi đã chết. Các giá trị trên là provisional và không thay đổi Mage preview riêng.
