# Chi tiết kỹ năng hệ Súng HEXCORE

Hệ Súng có ba chuyên nhánh **Shotgun**, **SMG** và **Rocket**. Tổng cộng có **22 kỹ năng** gồm 3 bị động chung, 9 lựa chọn Lõi 1, 6 lựa chọn Lõi 2 và 4 chiêu cuối. Mỗi nhánh còn có 3 thẻ nâng cấp cách bắn. Các bảng dưới dùng thông số của mã hiện tại cho sân tiến trình `Gameplay.unity`. [Scene Gameplay](../../Assets/Scenes/Gameplay.unity) · [Danh sách kỹ năng](../../Assets/Scripts/Weapon/GunSkills/GunSkillTestArena.cs)

## Điều khiển và mốc mở khóa

Mở `Assets/Scenes/Gameplay.unity` rồi nhấn **Play**. Người chơi bắt đầu với Súng cơ bản, tự bắn theo chuột và di chuyển bằng **WASD**. Tới cấp 4, chọn **Súng** rồi chọn chuyên nhánh. Khi dùng **Q/E** cho kỹ năng cần mục tiêu, trò chơi chọn quái sống gần con trỏ nhất trong bán kính **5 đơn vị Unity** quanh điểm ngắm. Kỹ năng theo hướng và kỹ năng tự cường hóa có thể dùng không cần quái, tùy chiêu. [Điều khiển và thẻ](../../Assets/Scripts/Core/CharacterProgressionTest.cs) · [Chọn mục tiêu kỹ năng](../../Assets/Scripts/Weapon/GunSkills/GunSkillTestArena.cs)

| Cấp | Mở khóa | Hồi chiêu |
| --- | --- | --- |
| 4 | Chọn hệ Súng và một chuyên nhánh | |
| 6, 12, 24, 32, 45 | Chọn một thẻ nâng cấp nhánh, tối đa 5 bậc cho mỗi thẻ | |
| 8, 11, 14, 19, 23, 30, 34, 37 | Chọn và tăng bậc một bị động chung | |
| 15 | **Q** chọn 1 trong 3 Lõi 1 của nhánh | 4 giây |
| 28 | **E** chọn 1 trong 2 Lõi 2 của nhánh | 6 giây |
| 40 | **R** chọn 1 trong 3 thẻ được đưa ra từ nhóm 4 chiêu cuối | Tùy chiêu |

Hồi chiêu Q/E tính từ lần dùng thành công. Cấp tối đa là **50**. Mỗi mốc tăng chỉ số cộng **10% HP tối đa**, **2,5% tốc chạy** và **10% sát thương** trên giá trị gốc. Sau khi chọn chuyên nhánh, chí mạng bắt đầu ở **30%**, tăng **1 điểm phần trăm** mỗi mốc chỉ số tiếp theo và chạm trần **65%**. Một hit chí mạng nhân **×1,5**. Đạn và các nhịp sát thương lõi đi qua cùng hàm tính hệ số theo cấp và chí mạng. [Quy tắc tiến trình](../../Assets/Scripts/Core/GameplayProgressionRules.cs) · [Tính sát thương](../../Assets/Scripts/Weapon/GunSkills/GunSkillWeapon.cs)

## Đòn thường và nâng cấp chuyên nhánh

Sát thương trong bảng là giá trị gốc **mỗi viên**, trước hệ số theo cấp và chí mạng. Thời gian bắn dùng giá trị trong runtime của sân Súng. [Nhịp bắn và sát thương](../../Assets/Scripts/Weapon/GunSkills/GunSkillWeapon.cs)

| Súng | Sát thương gốc | Nhịp bắn và số viên bậc 0 |
| --- | ---: | --- |
| Cơ bản | 10 | Một viên mỗi **0,50 giây**. |
| Shotgun | 13 | Ba viên bắn đồng thời, tỏa **60°**, mỗi loạt cách **1,25 giây**. |
| SMG | 10 | Năm viên mỗi loạt, cách nhau **0,32 giây**. Chờ **1,20 giây** từ viên cuối đến loạt sau. |
| Rocket | 18 | Một tên lửa mỗi **1,75 giây**. Khi có thêm viên, tên lửa trong cùng loạt lệch nhau **5°**. |

| Nhánh | Nâng cấp | Tác dụng từ bậc 1 đến 5 |
| --- | --- | --- |
| Shotgun | **Thêm viên** | Thêm **1 viên mỗi bậc**, từ 3 lên tối đa **8 viên mỗi loạt**. |
| Shotgun | **Đạn hẹp** | Tổng góc tỏa còn **45° / 30° / 15° / 10° / 5°**. |
| Shotgun | **Đẩy lùi** | Mỗi viên trúng đẩy quái còn sống **0,25 đơn vị mỗi bậc** theo hướng đạn. |
| SMG | **Đạn băng** | Làm chậm **15% mỗi bậc**, tối đa **75%**, trong **1,5 giây**. Trúng lại làm mới thời gian. Khi có độc plasma, tốc chạy dùng hiệu ứng chậm mạnh hơn. |
| SMG | **Ném lựu đạn** | Ném **1–5 quả** sau viên cuối của mỗi loạt. Điểm trung tâm được giới hạn **2–8 đơn vị** từ đầu nòng. Mỗi quả bay **0,55 giây** rồi gây **18** trong bán kính **1,15 đơn vị**. |
| SMG | **Thêm đạn** | Thêm **2 viên mỗi bậc**, từ 5 lên tối đa **15 viên mỗi loạt**. |
| Rocket | **Bùng nổ** | Mỗi lần chạm gây nổ quanh điểm trúng. Bán kính **0,8 / 1,1 / 1,4 / 1,7 / 2,0 đơn vị**, sát thương vùng **5 / 8 / 11 / 14 / 17**. Mục tiêu trúng trực tiếp nhận sát thương của tên lửa ở lần chạm đó và được loại khỏi phép tính vùng nổ của chính lần chạm. |
| Rocket | **Đẩy lùi** | Mỗi tên lửa trúng đẩy quái còn sống **0,25 đơn vị mỗi bậc**. |
| Rocket | **Thêm đạn** | Thêm **1 tên lửa mỗi bậc**, từ 1 lên tối đa **6 viên đồng thời**. |

Boss trong sân thử có cờ miễn đẩy lùi thông thường. Đạn của Rocket dùng chung quy tắc xuyên với các nhánh còn lại và cần thẻ **Xuyên thấu** để đi qua nhiều quái. [Xử lý trạng thái quái](../../Assets/Scripts/Weapon/GunSkills/GunSkillTargetEffects.cs) · [Xử lý va chạm đạn](../../Assets/Scripts/Weapon/GunSkills/GunSkillProjectile.cs)

## Ba bị động dùng chung

| Bị động | Tác dụng |
| --- | --- |
| **Đạn nảy** | Sau khi chạm, đạn đổi hướng tới quái sống gần điểm chạm nhất trong số quái viên đó chưa trúng. Tối đa **1 lần nảy mỗi bậc**. |
| **Xuyên thấu** | Cho đạn tiếp tục bay qua quái. Mỗi viên chỉ tính một hit trên mỗi quái. Quái đầu nhận toàn bộ sát thương. Từ quái thứ hai, hệ số là **33,33% ở bậc 1**, tăng **10 điểm phần trăm mỗi bậc** đến tối đa **100%**. |
| **Đạn bung toả** | Khi quái trong scene bị hạ, tung **3 đạn con ở bậc 1**, tăng **1 đạn con mỗi bậc**. Mỗi đạn con có **5 sát thương gốc**, tỏa quanh xác quái và có thể tạo đợt bung mới nếu hạ quái khác. |

Cả ba bị động có thể cùng hoạt động. Khi có cả Đạn nảy và Xuyên thấu, đạn có thể xuyên quái nằm trên đường tới mục tiêu nảy và vẫn giữ quy tắc giảm sát thương từ mục tiêu thứ hai. Đạn con dùng cấu hình cơ bản, nên mỗi viên tự dừng ở quái đầu tiên. [Bậc bị động và sự kiện quái chết](../../Assets/Scripts/Weapon/GunSkills/GunSkillTestArena.cs) · [Quy tắc đạn nảy và xuyên](../../Assets/Scripts/Weapon/GunSkills/GunSkillProjectile.cs)

## Lõi 1 dùng phím Q

| Nhánh | Kỹ năng | Cách hoạt động trong Gameplay |
| --- | --- | --- |
| Shotgun | **Lưỡi đạn càn quét** | Tung một vệt kiếm theo hướng súng, tiến đến **5,2 đơn vị**, nửa bề rộng cơ sở **3,4 đơn vị**. Mỗi quái nhận **22** một lần khi vệt đi qua. Có thể tung khi chưa khóa mục tiêu. |
| Shotgun | **Áp lực công phá** | Khóa quái gần điểm ngắm, tụ lực **0,30 giây** rồi phóng **3 cầu lửa**, cách nhau khoảng **0,16 giây**. Mỗi quả nổ bán kính **1 đơn vị**, gây **18**. Mục tiêu khóa còn sống bị rạn giáp **5 giây**, khiến sát thương từ đạn trúng nó nhân **×1,25**. |
| Shotgun | **Phun lửa** | Cần quái hợp lệ để kích hoạt. Sau **0,12 giây**, phun theo hướng đã ngắm trong hình nón **60°**, dài **5,4 đơn vị**. Có **8 nhịp mỗi 0,20 giây**, tổng **18** trên quái ở trong vùng suốt chiêu. |
| SMG | **Kíp nổ liên hoàn** | Phóng kíp bay theo quái đã chọn khoảng **0,66 giây**, rồi nổ nếu quái còn sống. Gây **25** trong bán kính **0,8 đơn vị**. |
| SMG | **Băng đạn cộng hưởng** | Gọi hai súng phụ bên người chơi trong **3 giây**, bám hướng của quái đã chọn. Có **3 lượt bắn đôi**, mỗi viên laser gây **6**. |
| SMG | **Hồi máu** | Gọi slime đi theo **5 giây**, hồi **4 HP mỗi giây**, tối đa **20 HP** mỗi lần gọi và giới hạn bởi HP tối đa. Có thể dùng khi chưa khóa quái. Cần chờ slime cũ hết hiệu lực trước khi gọi lại. |
| Rocket | **Vết rách không gian** | Mở khe lửa theo hướng bắn dài **8 đơn vị** trong **1,35 giây**. Quái có chân cách trục khe trong vòng **0,50 đơn vị** nhận **5 mỗi nhịp**, bắt đầu khoảng **0,28 giây** sau khi mở, các nhịp cách **0,23 giây**. Có thể dùng khi chưa khóa quái. |
| Rocket | **Xuyên kích hồi quy** | Gọi quả cầu sét lượn quanh quái đã chọn. Tối đa **8 lần giật**, mỗi lần **5**, cách nhau **0,30 giây** trong cửa sổ **2,4 giây**. |
| Rocket | **Thiên thương** | Đánh dấu vị trí chân quái lúc tung rồi giáng cột sáng. Vùng tròn bán kính **0,85 đơn vị**, gây **38** sau khoảng **0,31 giây**. Quái di chuyển ra ngoài vùng có thể né. |

[Kích hoạt và thông số Lõi 1](../../Assets/Scripts/Weapon/GunSkills/GunLevel11.cs)

## Lõi 2 dùng phím E

| Nhánh | Kỹ năng | Cách hoạt động trong Gameplay |
| --- | --- | --- |
| Shotgun | **Giáp phản pháo** | Dựng khiên trong **3,6 giây**. Khi nhận một đòn qua luồng tấn công của boss, khiên chặn đòn đó rồi mất và bắn trả **3 viên**, mỗi viên **8**, theo hướng súng. Sát thương chạm thân của quái thường đi thẳng vào `PlayerHealth` trong scene này. |
| Shotgun | **Lưỡi cưa bám đuổi** | Đĩa quay **3 vòng** quanh quái được chọn trong **2,4 giây**. Cứ **0,35 giây**, gây **7** nếu nhân vật đang cách quái tối đa **3,5 đơn vị**. |
| SMG | **Hoả lực leo thang** | Đổi đạn sang plasma **5 giây**. Plasma áp độc **4 giây**, gây **3 mỗi 0,50 giây**, làm chậm tăng từ **10% lên 45%**. Trúng plasma tiếp sẽ gia hạn độc. Có thể bật khi chưa khóa quái. |
| SMG | **Đạn phân rã** | Đánh dấu một quái trong **4,5 giây**. Bắn trúng quái đã chọn trong thời gian hiệu lực gây thêm **4**, với khoảng cách tối thiểu **0,24 giây** giữa các lần sát thương phụ. |
| Rocket | **Cổng xuyên kích** | Mở hai cổng theo hướng bắn ở trước và sau quái được chọn trong **2,5 giây**. Tia giữa hai cổng gây **8 mỗi 0,25 giây** lên quái chạm tia. Đạn Xuyên thấu đi vào cổng đúng hướng có thể ra ở cổng kia và bay ngược lại, tối đa một lần mỗi viên. |
| Rocket | **Mỏ neo xuyên tâm** | Đặt neo và nối sét với quái trong tối đa **2,35 giây**. Khi quái cách neo từ **2,65 đơn vị**, dây đứt, gây **30** lên quái bị neo và choáng **1,25 giây**. Nếu hết hạn khi quái vẫn còn sống trong tầm, neo nổ gây **15** trong bán kính **1,45 đơn vị**. |

Các giá trị Q/E là giá trị gốc của đường chạy tích hợp. `GunSkillTest` có công thức để bậc thẻ tăng sát thương hoặc phạm vi của một số lõi. Trong `Gameplay`, cập nhật bậc hiện đi vào `GunSkillWeapon` cho phát bắn thường. Hai controller Lõi 1 và Lõi 2 chỉ nhận bậc qua hàm `Select` gọi ở sân thử riêng, nên các hệ số riêng của lõi dùng bậc 0 trong luồng Q/E hiện tại. Hệ số sát thương và chí mạng theo cấp vẫn áp dụng. [Đường cấp bậc cho lõi](../../Assets/Scripts/Weapon/GunSkills/GunSkillTestArena.cs) · [Xử lý Lõi 2](../../Assets/Scripts/Weapon/GunSkills/GunCoreTwo.cs)

## Bốn chiêu cuối dùng phím R

Với chiêu đặt trên mặt đất, điểm đặt được giới hạn **2–8 đơn vị** tính từ đầu nòng. [Xử lý chiêu cuối](../../Assets/Scripts/Weapon/GunSkills/GunHexcoreUltimate.cs) · [Thông số hồi chiêu](../../Assets/Scripts/Core/GameplayProgressionRules.cs)

| Chiêu cuối | Tác dụng | Hồi chiêu |
| --- | --- | --- |
| **Lốc lửa** | Dùng hình lốc băng. Lốc bay theo hướng ngắm **7 giây** với tốc độ **1,1 đơn vị/giây**, kéo quái trong bán kính **1,8 đơn vị** và gây **6 mỗi 0,50 giây**. Boss có thể bị kéo với **55%** tốc độ kéo thường. | Tối đa **3 lượt**, hồi tuần tự **1 lượt mỗi 12 giây**. Hai lần tung cách nhau ít nhất **0,18 giây**. |
| **Mưa thiên thạch** | Gọi **5 thiên thạch** lần lượt quanh điểm ngắm, mỗi lượt cách **0,22 giây**. Mỗi quả gây **47** trong bán kính **1,36 đơn vị** tại điểm đáp. | **5 giây** |
| **Pháo đài cơ động** | Đặt trụ tại điểm ngắm, tồn tại **15 giây**. Phát một xung ngay khi đặt rồi mỗi **1 giây**, gây **12** trong bán kính **4 đơn vị**. Tối đa **3 trụ** đồng thời. | **7 giây** |
| **Lồng đạn Hexcore** | Dựng sáu đỉnh cách tâm **2,6 đơn vị**. Sáu nhịp bắn từng cặp đối diện vào tâm trong hai vòng. Nhịp đầu sau **0,44 giây**, các nhịp tiếp theo cách **0,28 giây**. Mỗi quái trúng nhận **27 mỗi nhịp**, kể cả khi chạm cả hai đường trong cùng cặp. | **5 giây** |

## Kiểm tra trong Unity

- **Thử tiến trình và phím Q/E/R.** Mở `Gameplay.unity`, chọn Súng ở cấp 4 rồi dùng nút **Đủ ngưỡng** trong Unity Editor để đến các cấp mở khóa. Dùng bia còn nhiều HP để quan sát đủ nhịp của kỹ năng. Thử **Giáp phản pháo** với chế độ Boss tấn công để kích hoạt luồng chặn. [Scene Gameplay](../../Assets/Scenes/Gameplay.unity)
- **Xem hiệu ứng trực tiếp.** Mở `GunSkillTest.unity` để chọn nhánh, đổi bậc thẻ **0–5**, bật lõi bằng bảng bên phải và dùng **R** tung chiêu cuối. Sân này kích hoạt Lõi 1/Lõi 2 theo điều kiện phát bắn hoặc số lần trúng, còn `Gameplay` kích hoạt qua phím Q/E. [Scene thử Súng](../../Assets/Scenes/GunSkillTest.unity) · [Hướng dẫn sân thử](HUONG_DAN_TEST_SUNG.md)
- **Scene vào build.** `GameScene.unity` dùng `WeaponAim` và prefab đạn thường **10 sát thương**, chu kỳ **0,20 giây** theo cấu hình đã lưu. Để thử cây kỹ năng 50 cấp, mở trực tiếp `Gameplay.unity`. [Scene vào build](../../Assets/Scenes/GameScene.unity) · [Build Settings](../../ProjectSettings/EditorBuildSettings.asset) · [Prefab đạn](../../Assets/Prefabs/Weapon/Bullet.prefab)
- **Needs verification.** Thông số được đối chiếu tĩnh với mã, prefab và scene. Phần cần chạy lại gồm cách cộng bậc vào lõi Q/E, phạm vi chặn của Giáp phản pháo và tương tác Đạn nảy với Xuyên thấu. Lượt này chưa chạy Play Mode. Thư mục `Temp` có file khóa Unity khi kiểm tra.
