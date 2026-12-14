# Chi tiết kỹ năng quái và boss HEXCORE

Trong bản chơi chính `GameScene.unity`, bốn biome hiện sinh lính thường cầm dao. Cung thủ Tuyết có prefab và mã chiến đấu riêng. Sân thử có một boss quạt đạn và lao tới. Xương Khô, Golem Dung Nham và Yeti có prefab hình ảnh và bộ chiêu theo thiết kế, đang chờ AI và cấu hình xuất hiện trong trận. [Scene chính](../../Assets/Scenes/GameScene.unity) · [Prefab quái](../../Assets/Prefabs/Enemy) · [Kế hoạch bốn map](KE_HOACH_BOT_4_MAP.md)

## Quái đang xuất hiện trong bản chơi chính

| Biome | Quái trong bảng sinh | Kỹ năng |
| --- | --- | --- |
| **Forest** | Lính thường nâu · Brown | Đuổi và chém dao |
| **Moon** | Lính thường xanh · Green | Đuổi và chém dao |
| **Inferno** | Lính thường đỏ · Red | Đuổi và chém dao |
| **Tundra** | Lính thường tuyết · Snow | Đuổi và chém dao |

Mỗi biome dùng **một đợt 30 giây**, tối đa **10 quái sống**, với nhịp kiểm tra sinh quái **1,5 giây**. Khi vào map, `MapManager` chuyển danh sách sinh sang màu tương ứng. `EnemySpawner` đặt **10 HP khởi điểm** và tốc chạy **2 đơn vị Unity/giây** theo wave. Prefab lính thường lưu **30 HP** khi đặt độc lập. Hết giờ là điều kiện qua đợt hiện tại. Khi sang biome kế tiếp, game dọn quái và hồi đầy HP cho người chơi. [Scene và giá trị Inspector](../../Assets/Scenes/GameScene.unity) · [Điều phối đợt](../../Assets/Scripts/Wave/WaveManager.cs) · [Sinh quái](../../Assets/Scripts/Enemy/EnemySpawner.cs) · [Chuyển map](../../Assets/Scripts/Core/MapManager.cs)

### Lính thường dùng đòn chém dao

1. **Truy đuổi.** Di chuyển về phía người chơi và dừng ở tầm **1,2 đơn vị**. Bốn màu dùng cùng cơ chế.
2. **Lấy đà.** Khi đã trong tầm, quái vào animation chém trong **0,35 giây**.
3. **Chém.** Kiểm tra lại khoảng cách đúng lúc hết lấy đà. Người chơi còn trong tầm nhận **10 sát thương gốc**, trước hệ số mạnh lên. Bước ra ngoài **1,2 đơn vị** trước mốc này làm đòn hụt.
4. **Hồi chiêu.** Đợi **1,5 giây** sau mốc chém trước khi bắt đầu lần lấy đà tiếp theo. Nếu luôn trong tầm, hai lần bắt đầu vung dao cách nhau tối thiểu **1,85 giây**.

[Logic chém](../../Assets/Scripts/Enemy/EnemyMeleeAttack.cs) · [Prefab Brown](../../Assets/Prefabs/Enemy/Normal/Brown/Enemy_Normal_Brown.prefab) · [Prefab Green](../../Assets/Prefabs/Enemy/Normal/Green/Enemy_Normal_Green.prefab) · [Prefab Red](../../Assets/Prefabs/Enemy/Normal/Red/Enemy_Normal_Red.prefab) · [Prefab Snow](../../Assets/Prefabs/Enemy/Normal/Snow/Enemy_Normal_Snow.prefab)

### Mạnh lên theo tuổi của từng con

`EnemyGrowth` cộng **2% HP tối đa** và **1% sát thương chém** trên chỉ số gốc cho mỗi giây con quái còn sống, tính tối đa **60 giây**, rồi làm tròn số nguyên. Trần công thức là **220% HP tối đa** và **160% sát thương chém**, với tốc chạy giữ theo cấu hình ban đầu. Khi HP tối đa tăng, HP hiện tại chỉ được cộng phần chênh lệch. Ví dụ lính bắt đầu với **10 HP và 10 sát thương**, nếu sống đủ 30 giây, đạt **16 HP tối đa và 13 sát thương**. Đồng hồ tăng chỉ số tính từ lúc từng con sinh ra. [Tăng chỉ số](../../Assets/Scripts/Enemy/EnemyGrowth.cs) · [Cập nhật HP](../../Assets/Scripts/Enemy/EnemyHealth.cs)

## Cung thủ Tuyết

Prefab `Enemy_Bow_Snow` đã gắn mã giữ khoảng cách và bắn tên. Tundra trong scene chính hiện vẫn dùng prefab **lính tuyết cầm dao**. Các biến thể cung nâu, xanh và đỏ có ảnh nguồn trong kho. [Prefab Cung thủ Tuyết](../../Assets/Prefabs/Enemy/Bow/Snow/Enemy_Bow_Snow.prefab) · [Art cung thủ](../../Assets/Art/Enemy/Bow) · [Bảng quái Tundra](../../Assets/Scenes/GameScene.unity)

| Hành vi | Thông số hiện tại |
| --- | --- |
| **Giữ cự ly** | Tiến lại khi xa hơn **6 đơn vị**, lùi khi gần hơn **3,5 đơn vị**, giữ vị trí ở khoảng giữa. Tốc chạy prefab **2 đơn vị/giây**. |
| **Giương cung** | Lấy đà **0,30 giây** khi người chơi ở trong **6 đơn vị**. Lúc nhả tên, kiểm tra lại khoảng cách rồi ngắm theo vị trí mới của người chơi. |
| **Bắn một mũi tên** | Tên xuất hiện cách cung thủ **0,60 đơn vị** về phía người chơi, bay thẳng **8 đơn vị/giây**, gây **8 sát thương gốc** khi chạm `PlayerHealth` rồi biến mất. Nếu bay hụt, tự hủy sau **4 giây**. Callback hiện bỏ qua va chạm với đối tượng thiếu `PlayerHealth`. |
| **Hồi chiêu** | Hồi **1 giây** sau lấy đà. Hai lần bắt đầu giương cung cách nhau tối thiểu **1,30 giây** khi liên tục trong tầm. |
| **HP và tăng trưởng** | Prefab đặt **30 HP**. Nếu đưa vào bảng sinh của wave, spawner đặt máu bằng **80% HP lính thường**, làm tròn. `EnemyGrowth` tăng HP của cung thủ. Phần tăng sát thương của component này chỉ tác động đòn chém, nên sát thương tên gốc giữ ở **8**. |

[Giữ khoảng cách](../../Assets/Scripts/Enemy/EnemyRangedMovement.cs) · [Giương cung và bắn](../../Assets/Scripts/Enemy/EnemyRangedAttack.cs) · [Prefab mũi tên](../../Assets/Prefabs/Enemy/Bow/EnemyArrow.prefab) · [Xử lý va chạm tên](../../Assets/Scripts/Enemy/EnemyProjectile.cs)

## Quái và boss trong sân thử

Trong `Gameplay.unity` và `GunSkillTest.unity`, chế độ mục tiêu dùng lính thường làm nền. Bia quái bỏ đòn chém của prefab. `Gameplay` xử lý **10 sát thương chạm thân** riêng khi đã chọn hệ và mục tiêu chạm người chơi. Bia boss có **1.500 HP khởi điểm**. Chế độ **Boss tấn công** có **2.500 HP khởi điểm** và gắn `GunLabBoss`. Cả hai chế độ boss đều miễn đẩy lùi thường. [Scene tiến trình](../../Assets/Scenes/Gameplay.unity) · [Tạo mục tiêu](../../Assets/Scripts/Weapon/GunSkills/GunSkillTestArena.cs) · [Xử lý chạm thân](../../Assets/Scripts/Core/CharacterProgressionTest.cs)

| Đòn boss thử | Dấu báo và tác động |
| --- | --- |
| **Quạt đạn** | Khóa hướng theo vị trí người chơi khi bắt đầu. Hiện vạch cảnh báo **0,62 giây**, rồi bắn **5 đạn** theo hướng **−26°, −13°, 0°, +13°, +26°**. Mỗi đạn đi **7,5 đơn vị/giây** trong tối đa **1,75 giây** và gây **12** khi quét qua người chơi trong phạm vi **0,33 đơn vị** quanh đường bay. |
| **Lao tới** | Chọn lại hướng nhắm và hiện vạch đường lao **0,70 giây**. Boss lao trong tối đa **0,48 giây**, tốc độ **3,2 lần** tốc độ gốc **2,7 đơn vị/giây**, tức khoảng **8,64 đơn vị/giây** trước hiệu ứng làm chậm. Gây **20** tối đa một lần mỗi cú lao nếu người chơi nằm trong phạm vi **0,65 đơn vị** quanh đường quét. Đường lao bị giới hạn bởi biên sân. |

Boss chờ **1,45 giây** sau khi khởi tạo, ra quạt trước, chờ **0,75 giây** rồi lao nếu còn khả năng tấn công. Sau cú lao, boss chờ **0,85 giây** trước khi lặp. Vạch báo giúp né sang ngang khi hướng đã khóa. [Vòng lặp và vùng trúng của boss thử](../../Assets/Scripts/Weapon/GunSkills/GunLabBoss.cs)

## Quái tinh nhuệ theo thiết kế

Art hiện có ba mẫu **xanh, đỏ và tuyết**. Kế hoạch dùng mẫu xanh cho Forest và Moon, mẫu đỏ cho Inferno, mẫu tuyết cho Tundra. Tinh nhuệ dùng đòn chém kiểu lính thường với **3 lần máu**, **1,5 lần sát thương**, **80% tốc chạy** và **1,4 đơn vị tầm đánh** theo kế hoạch. Các giá trị này còn chờ prefab chiến đấu và bảng sinh. [Art tinh nhuệ](../../Assets/Art/Enemy/Elite) · [Thiết kế quái bốn map](KE_HOACH_BOT_4_MAP.md)

## Chín kỹ năng boss bản đồ theo thiết kế

Prefab Xương Khô, Golem Dung Nham và Yeti có sprite, collider, Rigidbody2D và `MageBossMarker` để nhận diện boss trong xử lý trạng thái. Các thư mục cạnh prefab có sheet animation và VFX. Bảng dưới ghi **hồi chiêu và tác động dự kiến**, vì prefab chưa có AI thi triển và chưa được nối vào bảng sinh `GameScene`. [Prefab Xương Khô](../../Assets/Prefabs/Enemy/Boss/Skeleton/SkeletonBoss.prefab) · [Prefab Golem](../../Assets/Prefabs/Enemy/Boss/LavaGolem/LavaGolemBoss.prefab) · [Prefab Yeti](../../Assets/Prefabs/Enemy/Boss/Yeti/YetiBoss.prefab)

| Boss dự kiến | Kỹ năng | Hồi chiêu | Cơ chế và tài nguyên |
| --- | --- | ---: | --- |
| **Xương Khô · Moon** | **Lướt áp sát** | 8 giây | Lao tới gần người chơi. VFX `Skeleton_DashTrail`. |
| **Xương Khô · Moon** | **Xoay kiếm vòng tròn** | 10 giây | Quét kiếm quanh thân. VFX `Skeleton_SpinSlash`. |
| **Xương Khô · Moon** | **Nhảy tới rồi gầm** | 14 giây | Nhảy áp sát rồi phát sóng chấn động khi gầm. VFX `Skeleton_RoarShockwave`. |
| **Golem Dung Nham · Inferno** | **Phun lửa hình nón** | 9 giây | Phun lửa vùng quạt trước mặt. VFX `LavaGolem_ConeFire`. |
| **Golem Dung Nham · Inferno** | **Hồi máu dung nham** | 15 giây | Tự hồi máu khi còn dưới **60% HP**. Mức hồi chưa được xác nhận. VFX `LavaGolem_HealAura`. |
| **Golem Dung Nham · Inferno** | **Ném cầu lửa** | 12 giây | Cầu lửa tách thành cầu nhỏ và tạo hố dung nham. Hố dự kiến tồn tại **4 giây**, gây **5 mỗi 0,5 giây**. VFX `LavaGolem_Fireball` và `LavaGolem_LavaPool`. |
| **Yeti · Tundra** | **Ném cầu tuyết** | 6 giây | Ném một cầu tuyết về phía người chơi. VFX `Yeti_Snowball`. |
| **Yeti · Tundra** | **Nhà tù băng** | 12 giây | Tạo vòng cảnh báo quanh người chơi trong **0,5–1 giây**. Nếu còn trong vùng, dự kiến bị đông cứng **1,5 giây**, khóa di chuyển và bắn. VFX `Yeti_FreezeWarning` và `Yeti_IcePrison`. |
| **Yeti · Tundra** | **Bão tuyết** | 20 giây | Gồng trước khi tạo bão tuyết, dự kiến giảm **40% tốc chạy** của người chơi trong **3 giây**. Quy tắc gồng tăng công hay thủ còn chưa chốt. VFX `Yeti_Snowflake`. |

Kế hoạch bốn map ghi **4 mạng mỗi boss**, với **300 HP/mạng** cho Xương Khô, **450 HP/mạng** cho Golem và **600 HP/mạng** cho Yeti. Mỗi mạng mới dự kiến bắt đầu với đầy HP. Đây là thông số của bản kế hoạch chi tiết. Ghi chú phác thảo trước đó có số mạng khác. Sát thương trực tiếp, phạm vi và thời gian báo đòn còn thiếu ở các dòng tương ứng. [Thiết kế bốn map](KE_HOACH_BOT_4_MAP.md) · [Phác thảo ban đầu](../game_bot.txt) · [Bảng mốc VFX và âm thanh](../audio/HEXCORE_AUDIO_SPOTTING.md)

## Cách kiểm tra trong Unity

- **Lính thường.** Mở `GameScene.unity`. Đứng sát tới khi lính giơ dao, rồi bước ra để so lần trúng với lần hụt. Nhấn **M** để chuyển nhanh qua Forest, Moon, Inferno và Tundra. [Scene chính](../../Assets/Scenes/GameScene.unity)
- **Cung thủ.** Trong Unity, mở prefab Tuyết để xem các trường `Retreat Distance`, `Fire Range`, `Windup Time` và prefab mũi tên. Để kiểm tra phát bắn, kéo prefab vào một scene thử có Player gắn tag `Player` và `PlayerHealth`, rồi quan sát ở ngoài và trong tầm **6 đơn vị**. [Prefab Cung thủ Tuyết](../../Assets/Prefabs/Enemy/Bow/Snow/Enemy_Bow_Snow.prefab)
- **Boss sân thử.** Mở `GunSkillTest.unity`, chọn **Boss tấn công · 2.500 HP**. Có thể tắt **Tự bắn** để quan sát trọn một vòng quạt rồi lao. `AudioPreviewScene` có minh họa VFX cho 9 chiêu boss bản đồ ở các mục **117–125**. [Sân thử](../../Assets/Scenes/GunSkillTest.unity) · [Sân preview âm thanh](../../Assets/Scenes/AudioPreviewScene.unity)
- **Needs verification.** Nội dung trên đã đối chiếu tĩnh mã, scene, prefab và các file art. Chưa xác minh trong Play Mode ở lượt này. Dự án có `Temp/UnityLockfile` khi kiểm tra.
