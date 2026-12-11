# Tiến trình 50 cấp trong Gameplay

Mở `Assets/Scripts/Core/GameplayProgressionRules.cs` để chỉnh các thông số. Ví dụ, `0.10f` là 10%. Phần trăm theo cấp cộng dồn tuyến tính trên chỉ số gốc.

## EXP và chỉ số

- `FirstLevelXp` là EXP từ cấp 1 lên 2. `XpIncreasePerLevel` cộng thêm vào ngưỡng sau mỗi cấp. EXP dư được giữ lại tới cấp 50. Các mốc chọn thẻ được xử lý theo thứ tự nếu đạt nhiều cấp cùng lúc.
- Trong prefab quái, trường `experienceReward` của `EnemyHealth.cs` đặt EXP riêng. `-1` dùng `MaxHealth * XpPerEnemyHp` và làm tròn lên, `0` tắt thưởng. Bia boss và boss tấn công trong Gameplay chưa cho EXP.
- `HealthPerStatLevel`, `MovementPerStatLevel` và `DamagePerStatLevel` đặt mức tăng mỗi mốc chỉ số. Mỗi mốc cộng 10% HP, 2,5% tốc chạy và 10% sát thương trên chỉ số gốc. HP tối đa được tính lại theo tổng phần trăm rồi làm tròn.
- **Súng** dùng `GunCriticalAtSelection`, `GunCriticalPerStatLevel` `GunCriticalMax` và `GunCriticalDamageMultiplier`. Bắt đầu với 30% chí mạng, mỗi mốc cộng 1 điểm phần trăm, tối đa 65%. Chí mạng áp dụng cho sát thương đòn bắn, kỹ năng và hiệu ứng của Súng đi qua bộ tính sát thương chung.
- **Cận chiến** dùng `MeleeLifeStealAtSelection` `MeleeLifeStealPerStatLevel` và `MeleeLifeStealMax`. Bắt đầu với 10% hút máu, mỗi mốc cộng 0,75 điểm phần trăm, tối đa 35%. Hút máu tính theo HP quái mất thực tế. Phần hồi máu lẻ được tích lũy.
- **Pháp sư** dùng `MageBonusXpAtSelection` và `MageBonusXpPerStatLevel`. Hệ số EXP mới áp dụng từ lần thưởng EXP tiếp theo.

## Mốc và lõi

Mặc định có 38 mốc cộng chỉ số theo `GivesStats()` và tám mốc bị động theo `OffersPassive()`. Cấp 1 áp dụng khi bắt đầu, cấp 24 dành cho nâng cấp chuyên nhánh Súng và cấp 40 vừa cộng chỉ số vừa chọn chiêu cuối.

Ở cấp 4, chọn một trong ba hệ rồi chọn chuyên nhánh trong cùng lượt lên cấp. Pháp sư có đủ Hỏa, Băng, Quang và Ám. Lõi 1 mở ở **15**, Lõi 2 ở **28**, chiêu cuối ở **40**. Các lượt chọn lõi rút ngẫu nhiên tối đa ba thẻ hợp lệ.

`FillGunCards()`, `FillMeleeCards()` và `FillMageCards()` trong `CharacterProgressionTest.cs` quyết định danh sách thẻ. Mỗi lựa chọn bị động tăng bậc được lưu riêng theo thẻ. Cả ba bị động của Súng hoạt động cùng lúc sau khi mở. Đạn vừa có thể nảy sang quái gần nhất, vừa có thể xuyên qua quái trên đường đi và tiếp tục bay sau khi hết lượt nảy. Cận chiến dùng thẻ bị động vừa chọn, Pháp sư có thể giữ nhiều hiệu ứng đã mở. Với Súng, Đạn nảy bắt đầu ở một lần nảy và thêm một lần mỗi bậc. Sau khi mở Đạn bung toả, mỗi quái chết trong sân Súng bung đạn ngay tại chỗ, kể cả khi chết vì mảnh đạn hoặc hiệu ứng kỹ năng. Bắt đầu ở ba viên và thêm một viên mỗi bậc. Xuyên thấu gây đủ sát thương lên quái đầu tiên. Từ quái thứ hai, sát thương bắt đầu ở 1/3, tăng 10 điểm phần trăm mỗi bậc và giới hạn 100%. Chỉnh hệ số xuyên trong `GunPiercingBaseDamageFraction` và `GunPiercingDamagePerRank`.

Cả ba hệ có năm lượt nâng cấp chuyên nhánh ở cấp **6, 12, 24, 32, 45**, cấu hình tại `OffersBranchUpgrade()`. Mỗi lượt tăng một bậc cho một nâng cấp của chuyên nhánh hiện tại. Mỗi nâng cấp tối đa bậc 5 và được lọc khỏi bảng khi đạt trần. Các mốc tăng chỉ số có trùng lượt chọn vẫn tự cộng chỉ số.

Để sửa chữ trên thẻ, điền **Core Descriptions** ở component **Character Progression Test** trong scene Gameplay hoặc sửa chuỗi mô tả tại các hàm `Fill…Cards()`. `Card Name` phải trùng đúng tên hiện trên thẻ.

## Hồi chiêu

Chỉnh các hằng `…Cooldown` và `GunTornadoRecharge` trong `GameplayProgressionRules.cs`. Pháo đài hồi 7 giây và mỗi trụ tồn tại 15 giây, đủ để đặt ba trụ cùng lúc. HUD đọc thời gian còn lại bên cạnh **Q, E, R**. Lốc hiện số lượt và thời gian nạp, trụ hiện khi đã đủ trụ, Thiên Cầu hiện nhắc bấm R để phóng khi đang tích.

## Kiểm tra

Runtime và Editor biên dịch qua Roslyn. Ca kiểm thử ngoài Unity xác nhận cả 50 cấp, 38 mốc cộng chỉ số, 12 mốc chọn thẻ, EXP dư, thứ tự xử lý và khôi phục thời gian gameplay sau bảng chọn cuối. Play Mode còn chờ kiểm tra trực tiếp vì dự án đang mở trong Unity.
