# Brotato 2D · Hướng dẫn bắt đầu dự án cuối kỳ

Brotato 2D là đồ án Unity về một lượt chơi sinh tồn góc nhìn từ trên xuống. Người chơi bắt đầu bằng súng cơ bản, chọn chức nghiệp, xây dựng bộ kỹ năng và vượt qua bốn bản đồ. Mục tiêu của nhóm là có một lượt chơi trọn vẹn từ sảnh đến màn kết quả. Khi nhận việc liên quan đến bản demo cuối kỳ, hãy bắt đầu từ **MainMenu → BalancingTest**.

## Tra cứu theo chủ đề

| Thư mục | Nội dung |
| --- | --- |
| [project](project/) | Quy ước agent, kiến trúc, quyết định, tiến độ và kế hoạch gốc |
| [gameplay](gameplay/) | Luật chơi, EXP, kỹ năng quái và kế hoạch bot |
| [balancing](balancing/) | Hiện trạng, kiểm thử và lộ trình của BalancingTest |
| [Melee](Melee/) | Hướng dẫn Cận chiến, kỹ năng, QA và bản duyệt |
| [weapons](weapons/) | Kỹ năng Súng và hướng dẫn kiểm thử vũ khí |
| [minigames](minigames/) | Tài liệu minigame và nguồn tài nguyên |
| [audio](audio/) | Thiết kế âm thanh, bản nghe thử, kiểm kê và giấy phép |
| [ui](ui/) | Kế hoạch giao diện và thiết kế sảnh |
| [visuals](visuals/) | Phong cách hình ảnh, hoạt ảnh và tài liệu hiệu ứng |

## 1. Mở đúng dự án và chạy thử

1. Trong Unity Hub, mở thư mục chứa `Assets`, `Packages` và `ProjectSettings`. Dùng phiên bản ghi trong [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt). Phiên bản hiện tại là **6000.3.22f1**.
2. Mở [MainMenu.unity](../Assets/Scenes/MainMenu.unity), nhấn **Play** rồi chọn **Bắt đầu**. Đường này kiểm tra được cả sảnh, âm thanh và chuyển cảnh.
3. Để kiểm tra chiến đấu, mở [BalancingTest.unity](../Assets/Scenes/BalancingTest.unity). Di chuyển bằng **WASD**, ngắm bằng chuột. Nhân vật tự đánh. **Q**, **E**, **R** lần lượt kích hoạt lõi 1, lõi 2 và chiêu cuối sau khi mở khóa.
4. Trong Unity Editor, nhấn **L** khi đang chiến đấu để hiện hoặc ẩn các nút cộng EXP, chuyển nhanh đến boss và reset. Khi đánh giá độ khó thực tế, chơi từ sảnh ở tốc độ thường.

## 2. Agent cần đọc gì trước khi sửa?

- Đọc [AGENTS.md](project/AGENTS.md) để nắm quy ước làm việc. Nếu sửa Cận chiến, đọc thêm [hướng dẫn của thư mục Melee](Melee/AGENTS.md).
- Đọc mục mới nhất trong [STATE.md](project/STATE.md) để biết phần đã làm, lỗi còn mở và lần kiểm thử gần nhất. Tra [GAME_DESIGN.md](gameplay/GAME_DESIGN.md) cho luật chơi, [ARCHITECTURE.md](project/ARCHITECTURE.md) cho quan hệ giữa các hệ thống và [DECISIONS.md](project/DECISIONS.md) cho lý do của các quyết định trước.
- [Kế hoạch gốc](project/ke_hoach_do_an_game_2d_brotato_like.md) và các ghi chú về GameScene mô tả những giai đoạn trước. Khi tài liệu khác nhau về phiên bản Unity, scene hoặc chỉ số, đối chiếu yêu cầu mới nhất với ProjectVersion, scene được tải, prefab và mã đang chạy.
- Chạy `git status --short --branch` trước khi chỉnh sửa. Kiểm tra cả giá trị trong Inspector và phần cấu hình khi sinh đối tượng. Ví dụ, HP nhìn thấy trong prefab có thể được EnemySpawner thay thế khi quái vào trận.

## 3. Luật chơi cần giữ khi tích hợp

**Tiến trình nhân vật.** Ở cấp 4, người chơi chọn chức nghiệp rồi chọn chuyên nhánh. Súng có chí mạng và ba nhánh Shotgun, SMG, Rocket. Cận chiến có hút máu và ba nhánh Sát thủ, Đao sĩ, Kiếm khí. Pháp sư nhận thêm EXP và có bốn nguyên tố Hỏa, Băng, Quang, Ám. Các thẻ bị động và nâng cấp chuyên nhánh được mở theo cấp. Q mở ở cấp 15, E ở cấp 28 và R ở cấp 40. Từ cấp 51 đến 60 chỉ tăng chỉ số. Tra mốc và hệ số trong [GameplayProgressionRules.cs](../Assets/Scripts/Core/GameplayProgressionRules.cs).

| Bản đồ | Điểm cần kiểm tra |
| --- | --- |
| Forest | Làm quen với di chuyển, ngắm và lên cấp. Bản đồ đầu không có boss và không rơi chìa. |
| Moon | Quái có thể xuất hiện ở hố tối hoặc rìa trong bản đồ. Boss là Skeleton. |
| Inferno | Dung nham gây sát thương khi người chơi đứng trên đó. Boss là Lava Golem. |
| Tundra | Tuyết làm giảm 30% tốc chạy. Hạ Yeti và nhặt sao để hoàn thành hành trình. |

**Trận boss và minigame.** Mỗi lượt chơi xáo FruitSlice, WindGates và KnifeHit giữa ba bản đồ boss, mỗi bản đồ một trò. Ba chìa rơi ở ba lượt hạ được chọn ngẫu nhiên trong năm tinh anh đầu tiên của bản đồ. Nhặt đủ ba chìa và gặp boss sẽ mở nút tham gia. Mỗi lần chơi tốn một chìa, giá lần lượt là 10, 20 và 30 vàng. Chỉ được thử lại sau khi thua nếu còn lượt và đủ tài nguyên. Thua hoặc nhấn Esc để bỏ lượt làm nhân vật giảm 90% tốc chạy trong ba giây. **Thắng một lần sẽ trừ 25% tổng HP của trận boss và khóa minigame trên bản đồ đó.** Hạ boss rồi nhặt sao để qua màn.

**Lưu tiến độ.** Chơi tiếp đưa nhân vật về đầu bản đồ tại điểm lưu, khôi phục cấp, EXP, lựa chọn nâng cấp, vàng và thứ tự minigame. Máu về 0 kết thúc lượt. Khi sửa lưu hoặc chuyển cảnh, kiểm tra cả Chơi mới, Chơi tiếp và Lịch sử từ sảnh.

## 4. Tìm đúng nơi để sửa

| Việc được giao | Nơi bắt đầu |
| --- | --- |
| Sảnh, hướng dẫn, âm thanh | MainMenu là sảnh thật. AudioPreviewScene dùng để nghe thử nhạc và kiểm tra tín hiệu âm thanh. |
| Kỹ năng và hoạt ảnh | GunSkillTest cho Súng, HexcoreSkillPreview cho Cận chiến, Magical cho Pháp sư. Thử riêng trước, sau đó kiểm tra kỹ năng trên quái thật trong BalancingTest. |
| Tiến trình, nút test, điều khiển nhân vật | [CharacterProgressionTest.cs](../Assets/Scripts/Core/CharacterProgressionTest.cs) điều phối các lựa chọn và kỹ năng trong bản tích hợp. |
| Wave, địa hình, quái và boss | [WaveManager.cs](../Assets/Scripts/Wave/WaveManager.cs), [MapManager.cs](../Assets/Scripts/Core/MapManager.cs), [EnemySpawner.cs](../Assets/Scripts/Enemy/EnemySpawner.cs) và [prefab quái BalancingTest](../Assets/Prefabs/BalancingTestEnemies). |
| Chìa, vàng, thưởng/phạt minigame | [BalancingRunPickups.cs](../Assets/Scripts/Core/BalancingRunPickups.cs) và [BalancingBossMinigames.cs](../Assets/Scripts/Core/BalancingBossMinigames.cs). Kiểm tra việc trừ phí và trả quyền điều khiển ở trận chính. |
| Hình ảnh | Tìm bản nguồn trong [public](../public), rồi xác định sprite, atlas hoặc prefab thực tế mà Unity tham chiếu trong Assets. |

## 5. Yêu cầu thiết kế và giới hạn thay đổi

- **Điều khiển.** Hướng đánh phải khớp với con trỏ cả ở giữa và rìa bản đồ. Camera theo người chơi trong giới hạn map. Khi quay mặt hoặc tung chiêu, kiểm tra camera, vị trí nhân vật và tầm đánh thực tế.
- **Hình ảnh và âm thanh.** Giữ phong cách pixel art của dự án. Kiểm tra pivot, hướng, kích thước, nền trong suốt và thứ tự hiển thị trên Game View. Đồng bộ âm thanh với lúc ra đòn hoặc trúng đích. Đối với hiệu ứng Pháp sư, đối chiếu [ART_STYLE.md](visuals/ART_STYLE.md).
- **Cân bằng.** Khi yêu cầu chỉ thay hoạt ảnh, giữ các giá trị sát thương, thời gian tồn tại, số lượng quái và lịch wave. Khi yêu cầu đổi chỉ số, xác định rõ đối tượng, đơn vị và thứ tự áp hệ số. Tách sát thương quái gây ra khỏi sát thương địa hình và phần trăm HP do minigame trừ.
- **Làm việc nhóm.** Giữ các sửa đổi đang dở của thành viên khác. Giới hạn diff theo yêu cầu. Không tự nâng phiên bản Unity, thêm package, xóa scene cũ, đổi GUID hay đẩy thay đổi lên main. Khi di chuyển tài nguyên trong Assets, giữ tệp .meta đi cùng. Không đưa Library, Temp, Logs vào Git.

## 6. Lộ trình hoàn thiện và bàn giao

1. **Xác nhận luồng chơi chính.** Chạy từ sảnh qua chọn nghề, lên cấp, đánh boss, nhặt sao và kết thúc lượt. Kiểm tra chơi tiếp sau khi sang map. Ưu tiên các lỗi có thể chặn người chơi hoàn thành lượt.
2. **Kiểm tra tương tác.** Thử Q/E/R của từng nghề trong BalancingTest. Kiểm tra sát thương, hồi máu, khống chế, hồi chiêu và hoạt ảnh theo tác dụng từng kỹ năng. Với minigame, thử cả thua rồi chơi lại, thắng ngay và hết tài nguyên.
3. **Đo trước khi cân bằng tiếp.** Ghi cấp khi rời Forest, số lần bị hạ và thời gian hạ từng boss theo nghề. Ghi rõ lượt nào có dùng nút test. Xem [kế hoạch cải thiện và kết quả các lượt trước](balancing/KE_HOACH_CAI_THIEN_BALANCINGTEST.md).
4. **Hoàn thiện bản trình diễn.** Kiểm tra HUD ở độ phân giải trình chiếu, nghe âm thanh lúc đông quái và đo thời gian khung hình trên bản build. Dùng số liệu để quyết định phần cần tối ưu.
5. **Bàn giao sau mỗi thay đổi.** Ghi scene, cách tái hiện, kết quả mong đợi và kết quả quan sát. Phân biệt rõ đã biên dịch, đã chạy Play Mode và đã thử bản build. Cập nhật STATE cho thay đổi đáng kể, GAME_DESIGN khi luật chơi đổi, ARCHITECTURE khi quan hệ giữa hệ thống đổi và DECISIONS khi có quyết định cần giải thích cho người sau.
