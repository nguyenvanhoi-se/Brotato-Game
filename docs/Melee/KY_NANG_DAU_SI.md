# Chi tiết kỹ năng Đấu Sĩ HEXCORE

Trong dự án, **Đấu Sĩ** tương ứng với hệ **Cận chiến**, gồm ba chuyên nhánh **Sát thủ**, **Đao sĩ** và **Kiếm khí**. Hệ này có 18 kỹ năng riêng theo nhánh, 3 bị động chung và 3 chiêu cuối chung. **Kiếm sĩ** là form có thể xem trong sân trình diễn, còn màn chọn Cận chiến trong `Gameplay` đưa người chơi thẳng vào một trong ba chuyên nhánh. [Scene Gameplay](../../Assets/Scenes/Gameplay.unity) · [Scene trình diễn](../../Assets/Scenes/HexcoreSkillPreview.unity)

## Cách vào trận và mở kỹ năng

Mở `Assets/Scenes/Gameplay.unity` trong Unity rồi nhấn **Play**. Lượt thử bắt đầu bằng Súng cơ bản. Khi lên cấp 4, chọn **Cận chiến** rồi chọn chuyên nhánh. Dùng **WASD** hoặc phím mũi tên để di chuyển. Đòn thường tự nhắm quái gần nhất trong tầm. Dùng chuột để ngắm và nhấn **Q**, **E** hoặc **R** để tung kỹ năng đã chọn. Scene `GameScene.unity` trong Build Profiles dùng `WeaponAim` và vòng chơi theo đợt quái, nên để thử bộ kỹ năng Cận chiến cần mở trực tiếp `Gameplay.unity`. [Điều khiển và tiến trình](../../Assets/Scripts/Core/CharacterProgressionTest.cs) · [Cấu hình build](../../ProjectSettings/EditorBuildSettings.asset)

| Cấp | Lựa chọn | Hồi chiêu |
| --- | --- | --- |
| 4 | Chọn hệ Cận chiến và chuyên nhánh | |
| 6, 12, 24, 32, 45 | Chọn một nâng cấp đòn thường | |
| 8, 11, 14, 19, 23, 30, 34, 37 | Chọn một bị động dùng chung. Lựa chọn mới trở thành bị động đang dùng | Theo điều kiện của từng bị động |
| 15 | **Q** chọn một trong ba kỹ năng Lõi 1 của nhánh | 5 giây |
| 28 | **E** chọn một trong ba kỹ năng Lõi 2 của nhánh | 5 giây |
| 40 | **R** chọn một trong ba chiêu cuối dùng chung | 12 giây |

Hồi chiêu tính từ lúc tung thành công. Ký hiệu `E1–E3` và `F1–F3` trong catalog lần lượt chỉ nhóm **Q** và **E** của `Gameplay`. Rê chuột chọn điểm đặt với những chiêu dùng vùng ngắm. Mã giới hạn khoảng cách tâm ngắm trong khoảng **1,2–5,8 đơn vị Unity**, còn tầm thật của đòn phụ thuộc từng kỹ năng. Cấp tối đa là **50**. [Mốc và hồi chiêu](../../Assets/Scripts/Core/GameplayProgressionRules.cs) · [Ánh xạ nhóm và ngắm chuột](../../Assets/Prefabs/Player/Melee/Scripts/MeleeController.cs)

## Đòn thường và chỉ số

| Chuyên nhánh | Chuỗi đánh tự động |
| --- | --- |
| **Sát thủ** | Hai nhát cắt bằng dao và một nhát đâm theo hướng mục tiêu. Nhát đâm có vùng hẹp hơn hai nhát đầu. |
| **Đao sĩ** | Một nhát quét rộng rồi một nhát bổ theo làn thẳng. |
| **Kiếm khí** | Hai nhát phát hai sóng bán nguyệt riêng. Mỗi sóng bay **2,15 đơn vị trong 0,21 giây** trước hệ số tầm và có thể chạm nhiều quái, mỗi quái tối đa một lần trên mỗi sóng. |

Mỗi nhát hoặc sóng có **7 sát thương gốc**. Một chuỗi có thời lượng gốc **0,90 giây** trước nâng cấp Nhịp đánh và dừng khung khi trúng. Tầm kiểm tra để tự đánh trong `Gameplay` ở bậc 0 khoảng **2,00 đơn vị** cho Sát thủ và Đao sĩ, hoặc **2,79 đơn vị** cho Kiếm khí khi tải được bộ hiệu ứng. Trúng nhiều quái bằng cùng một nhát hoặc một sóng vẫn chỉ cộng một lần vào bộ đếm bị động. [Tự đánh và hệ số tầm](../../Assets/Prefabs/Player/Melee/Scripts/MeleeController.cs) · [Vùng trúng của đòn thường](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs)

Ba nâng cấp chung là **Lực đòn** (+8% sát thương đòn thường mỗi bậc), **Nhịp đánh** (+6% tốc độ chạy chuỗi đánh mỗi bậc) và **Tầm đánh** (+4% tầm đòn thường mỗi bậc). Mỗi nâng cấp tối đa **5 bậc**. Các mốc cộng chỉ số tăng riêng **10% HP tối đa**, **2,5% tốc chạy** và **10% sát thương** trên giá trị gốc mỗi mốc. Hút máu bắt đầu ở **10%** khi chọn chuyên nhánh, tăng **0,75 điểm phần trăm** mỗi mốc cộng chỉ số sau cấp 4 và có trần **35%**. Hồi máu tính trên HP quái thật sự mất và phần lẻ được tích đến khi đủ 1 HP. [Thông số cân bằng](../../Assets/Scripts/Core/GameplayProgressionRules.cs) · [Tính sát thương và hút máu](../../Assets/Scripts/Core/CharacterProgressionTest.cs)

## Ba bị động dùng chung

| Bị động | Điều kiện và vùng tác động | Hành vi hiện tại trong Gameplay |
| --- | --- | --- |
| **P1 · Phong Ảnh Trảm** | Sau **5 nhát hoặc sóng đòn thường trúng**, kích hoạt một đường kiếm dài **3,5 đơn vị** theo hướng đánh. | Bộ đếm và sự kiện kích hoạt có trong mã tích hợp. Phần quét gây **12 sát thương gốc** trên đường kiếm hiện nằm trong logic chỉ chạy ở sân trình diễn. |
| **P2 · Hoành Nguyệt Trảm** | Sau **4 nhát hoặc sóng đòn thường trúng**, mở vành kiếm **360°** quanh điểm kích hoạt. Bán kính vành mở đến **2,2 đơn vị** trong **0,56 giây**. | Gây **12 sát thương gốc** mỗi quái khi vành quét qua. Sân trình diễn có đường xử lý vòng tròn dự phòng nếu bộ hiệu ứng chưa tải. |
| **P3 · Phản Kiếm Quyết** | Khi nhận một đòn hợp lệ, tự đỡ và hướng đường phản kiếm **3,2 đơn vị** về nguồn đánh. Hồi nội bộ **2 giây**. | Đòn được đỡ chỉ gây **40% sát thương** lên nhân vật. Sát thương phản kiếm **12** hiện nằm trong logic của sân trình diễn. Khoảng miễn nhận sát thương chung vẫn là **0,75 giây** sau một đòn hợp lệ. |

Thẻ và HUD có ghi bậc bị động. Controller Cận chiến hiện chỉ nhận ID của bị động đang chọn, nên số bậc hiển thị chưa nhân sát thương, đổi ngưỡng tích hay cộng dồn nhiều bị động cùng lúc. [Chọn bị động](../../Assets/Scripts/Core/CharacterProgressionTest.cs) · [Điều kiện kích hoạt và xử lý sát thương](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs)

## Kỹ năng Sát thủ

| Phím | Kỹ năng | Cơ chế, vùng trúng và sát thương gốc | Thời lượng |
| --- | --- | --- | --- |
| Q | **Ám Bộ Trảm** | Lướt **3,15 đơn vị** theo hướng ngắm, quay về phía mục tiêu sau điểm đáp khi có mục tiêu phù hợp, rồi chém thuận và nghịch. Mỗi nhát quét trong tầm **1,82 đơn vị** từ vị trí mới và gây **16**. | 1,31 giây |
| Q | **Huyết Ấn** | Đánh dấu tối đa **5 quái** trong bán kính **1,7 đơn vị** quanh điểm ngắm. Ấn bám theo quái còn sống rồi nổ trong bán kính **1,12 đơn vị** quanh từng quái mang ấn. Gây **19**, tối đa một lần trên mỗi quái trong cùng đợt nổ, kể cả khi các vùng nổ chồng nhau. | 1,53 giây |
| Q | **Dạ Vũ Liên Trảm** | Lao chém **3 lần** theo các đường lần lượt lệch qua hai bên và về phía trước. Mỗi nhịp gây **16**, với vùng trúng riêng theo đường lao. | 1,91 giây |
| E | **Tàng Ảnh** | Ẩn trong khói, dịch **4,75 đơn vị**, rồi chém phục kích tại điểm tái xuất. Vùng quạt phía trước dài **2,9 đơn vị**, gây **16**. | 1,55 giây |
| E | **Đoạt Mệnh** | Lao đâm theo hướng ngắm khoảng **6,5 đơn vị**, gây **26** mỗi quái trong đường đâm. Quái còn **35 HP trở xuống** nhận hệ số **×1,6** trước làm tròn. | 1,37 giây |
| E | **Song Ảnh Truy Sát** | Hai phân thân chém song song hai bên, bản thể phóng dao ở giữa. Ba làn quét dài khoảng **5,05 đơn vị**, dùng chung giới hạn **18 sát thương một lần mỗi quái**. Quái trúng hiện dấu dao **0,50 giây**. | 1,44 giây |

Mất dấu nhân vật trong animation và dấu dao trên mục tiêu là hiệu ứng hình ảnh. [Xử lý kỹ năng Sát thủ](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs)

## Kỹ năng Đao sĩ

| Phím | Kỹ năng | Cơ chế, vùng trúng và sát thương gốc | Thời lượng |
| --- | --- | --- | --- |
| Q | **Chấn Địa Trảm** | Vận lực rồi bổ đao. Điểm chạm tạo một vùng tròn bán kính **1,85 đơn vị**, gây **16**. Mốc choáng **0,45 giây** trong controller được dùng để đổi màu mục tiêu. | 1,28 giây |
| Q | **Hoành Thiên Đao** | Phóng sóng mở dần thành hình quạt **80°**, xa **5 đơn vị** từ điểm phóng. Dải sóng gây **16** một lần mỗi mục tiêu và áp dịch chuyển lùi **0,48 đơn vị** lên quái trúng. Đoạn xử lý này hiện áp đẩy trực tiếp khi trúng. | 1,58 giây |
| Q | **Cuồng Phong Đao** | Xoay đao **hai vòng**, mỗi vòng quét quanh nhân vật với bán kính **2,2 đơn vị** và gây **16**. Một mục tiêu đứng trong vùng cả hai nhịp có thể nhận cả hai lần. | 2,13 giây |
| E | **Bá Vương Đao Vực** | Cắm đao và hút quái trong bán kính **3,8 đơn vị** suốt **0,67 giây** về gần tâm ở phía trước. Dừng kéo khi còn cách tâm **0,78 đơn vị**. Quái có cờ kháng kéo giữ vị trí. Nhát quét kết thúc gây **29** trong bán kính **2,45 đơn vị**. | 2,05 giây |
| E | **Đoạn Sơn Trảm** | Vận lực hai nhịp rồi bổ dọc, tạo khe nứt dài **6,3 đơn vị**, rộng khoảng **1,76 đơn vị**. Gây **26** một lần khi bổ chạm đất. | 1,68 giây |
| E | **Bất Diệt Chiến Ý** | Bật trạng thái cường hóa **5 giây**. Nhát thường trúng chuẩn bị sóng xung kích dài **5,3 đơn vị**, rộng **2 đơn vị**. Sóng gây **13** tại sân trình diễn. `Gameplay` có dấu hiệu cường hóa nhưng phần chạy sóng đang nằm trong logic dành riêng cho sân trình diễn. | 1,79 giây |

[Xử lý kỹ năng Đao sĩ](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs)

## Kỹ năng Kiếm khí

| Phím | Kỹ năng | Cơ chế, vùng trúng và sát thương gốc | Thời lượng |
| --- | --- | --- | --- |
| Q | **Nguyệt Nha Trảm** | Phóng sóng bán nguyệt xuyên quái, bay **5 đơn vị** từ điểm phóng. Gây **14** một lần mỗi quái và đẩy quái thường **0,63 đơn vị**. Quái có cờ kháng kéo vẫn chịu sát thương. | 1,14 giây |
| Q | **Lưỡng Nghi Kiếm** | Hai đường kiếm dài **3,4 đơn vị** cắt chéo quanh điểm ngắm, mỗi đường gây **9**. Điểm giao nổ trong bán kính **1 đơn vị**, gây thêm **15**. Tối đa **33** nếu nhận đủ ba nhịp. | 1,47 giây |
| Q | **Kiếm Vũ Thiên Hà** | Gọi **15 thanh kiếm**, chia **3 đợt** quanh điểm ngắm. Mỗi thanh có vùng đáp bán kính **1,08 đơn vị**. Mỗi quái nhận tối đa **14 mỗi đợt**, tối đa **42** nếu trúng cả ba đợt. | 1,71 giây |
| E | **Thiên Kiếm Xuyên Tâm** | Khóa **một** quái hợp lệ ở phía trước trong tầm **7 đơn vị**, ưu tiên mục tiêu mang cờ kháng kéo trong góc chọn. Đại kiếm giáng vào quái đã khóa, gây **45** một lần nếu mục tiêu còn sống. | 1,76 giây |
| E | **Phi Kiếm Truy Hồn** | Tìm mục tiêu đầu ở phía trước trong tầm **7 đơn vị**, sau đó nảy tối đa **4 lần** tới mục tiêu khác trong khoảng **3,6 đơn vị** mỗi chặng nếu còn thời gian bay. Mỗi mục tiêu chỉ trúng một lần, chịu **21**. | 2,43 giây |
| E | **Hồi Nguyệt Kiếm** | Sóng kiếm bay ra **7,6 đơn vị** gây **17**, rồi quay về vị trí vũ khí đang di chuyển gây **21**. Mỗi lượt tính trúng riêng, cho phép cùng một quái nhận tổng **38**. Có thể di chuyển khi sóng đã phóng. | 1,88 giây |

[Xử lý kỹ năng Kiếm khí](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs)

## Ba chiêu cuối dùng chung

| Chiêu cuối | Cơ chế, vùng trúng và sát thương gốc | Thời lượng |
| --- | --- | --- |
| **R1 · Thiên Vẫn Trảm** | Bật lên, tiến khoảng **0,72 đơn vị** rồi giáng xuống. Điểm đáp tạo xung kích bán kính **3,4 đơn vị**, gây **65** một lần. | 1,75 giây |
| **R2 · Tam Thiên Kiếm Quyết** | Phóng ba sóng tiến xa dần. Tầm lần lượt **3,6 / 4,95 / 6,3 đơn vị**, bề rộng **1,72 / 2,56 / 3,4 đơn vị**, sát thương **19 / 25 / 31**. Mỗi sóng tính trúng riêng, tổng **75** nếu nhận đủ ba sóng. | 2,52 giây |
| **R3 · Vạn Ảnh Tuyệt Sát** | Hai lượt phân thân, mỗi lượt quét bốn đường dài **6,7 đơn vị** và rộng **1,44 đơn vị**. Mỗi quái chỉ nhận **22** một lần trong mỗi lượt dù đứng ở chỗ giao nhau. Nhát kết gây **39** trong bán kính **2,55 đơn vị**, tổng **83** nếu nhận đủ hai lượt và nhát kết. | 2,11 giây |

Thời lượng ở các bảng là timeline thi triển 1× trước khi cộng dừng khung khi trúng. Các số sát thương là giá trị gốc trong mã. Trong `Gameplay`, từng hit còn áp dụng hệ số cấp và làm tròn lên, nên các tổng ở bảng dùng để so kỹ năng. [Timeline và vùng trúng](../../Assets/Prefabs/Player/Melee/Scripts/MeleeSkillController.cs) · [Hệ số sát thương theo cấp](../../Assets/Scripts/Core/CharacterProgressionTest.cs)

## Xem hình và thử trong Unity

- Để xem cả 24 kỹ năng mà không lên cấp, mở `HexcoreSkillPreview.unity`. Chọn nhánh, hướng và kỹ năng. Trong chế độ **Tự do**, dùng **J** đánh thường, **Space** thử kỹ năng, **H** mô phỏng nhận đòn và **R** đặt lại. Có thể bật vùng trúng để xem vị trí và hướng tác động. [Scene preview](../../Assets/Scenes/HexcoreSkillPreview.unity) · [GIF minh họa](HexcoreVisual/V2_1/Rev2/index.html)
- Để thử tiến trình, mở `Gameplay.unity`. Nút **Đủ ngưỡng** trong Unity Editor giúp đến nhanh các cấp 4, 8, 15, 28 và 40. Thử **Q/E/R** trên quái còn đủ HP để quan sát từng nhịp sát thương. [Scene Gameplay](../../Assets/Scenes/Gameplay.unity)
- **Needs verification:** Thông số trong file được đối chiếu tĩnh với C#, cấu hình scene và dữ liệu hiệu ứng. Các trường hợp P1, P3, Bất Diệt Chiến Ý, choáng của Chấn Địa và đẩy mục tiêu kháng kéo bằng Hoành Thiên cần kiểm tra lại trong Play Mode của nhánh hiện tại. Unity của dự án ghi **6000.3.22f1** và thư mục `Temp` đang có file khóa. [Phiên bản Unity](../../ProjectSettings/ProjectVersion.txt)
