# BalancingTest · Kết quả chơi thử và kế hoạch nâng chất lượng demo

## Việc nên làm trước

Đo khả năng sống sót ở Forest và độ chính xác khi ra lệnh Q/E/R trước khi chỉnh tiếp máu boss. Hai lượt tự chơi đã chết trước map thứ hai; các bài kiểm tra tách riêng vẫn vào được cả ba trận boss và trả về màn thắng. Hai kết quả trả lời hai câu hỏi khác nhau.

## Những gì đã chạy trong Unity 6000.3.22f1

- Hai lượt bắt đầu từ sảnh và thử chức năng chơi lại. Bot chạy một quỹ đạo vuông, ngắm quái gần, chọn thẻ tự động; đồng hồ gameplay tăng tốc 5×. Không cấp EXP, vàng, chìa hay bất tử ở hai lượt này. Lượt đầu Game Over tại Forest sau 15,2 giây gameplay, cấp 1. Lượt sau 35,0 giây, cấp 4. Cả hai có 0 xu lúc chết. Quỹ đạo và khả năng ngắm của bot giới hạn giá trị suy luận về độ khó đối với người chơi thật.
- 30 cấu hình cấp 50, gồm 10 chuyên nhánh × 3 cách chọn thẻ, mỗi ca xử lý 18 lựa chọn. Bài thử cấp EXP, chọn thẻ qua hàm gameplay rồi gọi Q/E/R trực tiếp. Có xác nhận Game Over cho cả ba nghề. Các cấu hình là mẫu của những thẻ được mời, chưa bao phủ mọi hoán vị.
- 10 ca chẩn đoán bổ sung tách Q/E/R cách nhau 2 giây. Cả ba nhánh cận chiến nhận đủ ba lệnh. Khi gọi sát nhau trước đó, 9/9 ca chỉ nhận Q. Các ca Gun phụ thuộc vị trí con trỏ; cần đặt con trỏ thật lên boss khi kiểm chứng. Việc nhận lệnh chưa chứng minh hiệu ứng đúng vị trí hay sát thương đúng số.
- Boss đang chạy có tổng HP 6.000 / 12.000 / 24.000. Khi kết liễu bằng công cụ thử rồi nhặt sao, Moon và Inferno sang MapClear, Tundra sang Victory. Đây là kiểm tra điều kiện qua màn; chưa đo thời gian tự đánh hạ boss.
- Bài thử gán ba chìa và 60 xu, xác nhận phân ba minigame khác nhau, dừng/tiếp tục trận, phí 10/20/30, khóa lượt thứ tư, thưởng/phạt. Kết quả từng trò được kích qua controller để kiểm đường trả kết quả. Chưa xác nhận trải nghiệm chơi tay đủ ba minigame.
- Ảnh camera 800 × 450 cho thấy hạt sáng hình chữ nhật ở đầu đạn Hỏa và nền dung nham cạnh Golem. Ảnh camera được lấy riêng nên thiếu HUD; một camera trong ca cận chiến chỉ trả nền map. Cần so Game View cuối cùng trước khi kết luận lỗi camera.
- Thời gian frame ghi trong Editor batch không đại diện cho FPS của người chơi. Chưa nghe âm thanh trực tiếp, chưa profile GPU hay đo độ trễ input trên bản build.

## Lộ trình theo thứ tự thực hiện

### 1 · Điều khiển và mục tiêu

**Gameplay · ưu tiên trước khi cân bằng sát thương**

Cận chiến nhận Q/E/R khi cách nhau hai giây; chuỗi bấm nhanh chỉ nhận Q ở cả chín ca. Kiểm tra freeCasting và thời điểm mở lại input. Súng tìm địch trong bán kính 5 unit quanh điểm ngắm; ở lượt thử không đưa con trỏ lên boss, một số lõi từ chối kích hoạt. HUD cần phân biệt đang thi triển, thiếu mục tiêu và đang hồi.

**Thực hiện.** Thêm phản hồi tại tâm ngắm khi thiếu mục tiêu; thử đệm một lệnh trong 120–180 ms cuối animation. Kiểm tra thao tác chuột thật ở giữa, bốn cạnh map và khi hai quái đứng sát nhau. Dùng đúng camera và vị trí nội bộ của Cận chiến khi viết bài thử.

**Nghiệm thu.** Đối chiếu từng lượt nhấn với mục tiêu, thời điểm nhận lệnh và lần trừ hồi chiêu. Không kích hoạt hai lần, không trừ hồi khi chiêu bị từ chối. Bắn, chém và đặt vùng phải trúng điểm ngắm ở mọi mép map.

### 2 · Boss và nhịp chiến đấu

**Gameplay + cân bằng · sau khi xác nhận đòn trúng**

Tổng HP hiện là 6.000 / 12.000 / 24.000. Golem có thể hồi 30% HP mỗi mạng, tối đa một lần mỗi mạng: tối đa 1.200 × 3 HP hồi thêm. Trong cùng trận, một lần thắng minigame lấy 3.000 HP. Hai cơ chế này đủ lớn để ảnh hưởng rõ thời gian hạ boss.

**Thực hiện.** Đo thời gian đánh, DPS thực trúng, thời gian né và số lần Golem hồi ở cùng cấp trang bị. Chạy từng hệ với 0 và 1 lần thắng minigame; thêm ca 3 lần thắng để kiểm tra giới hạn. Chỉ chỉnh nhịp hồi hoặc khoảng trống phản công sau khi có phân bố thực tế.

**Nghiệm thu.** Giữ thứ tự sức bền tăng theo map; theo dõi trung vị và P90 theo hệ. Nếu một hệ mất hơn 1,5 lần thời gian của hệ khác, xác định nguyên nhân ở tầm đánh, tỷ lệ hụt hay sát thương trước khi đổi HP.

### 3 · Hình ảnh, animation và âm thanh

**Art + audio · ưu tiên cảnh nhiều hiệu ứng**

Ảnh Moon cho thấy đầu đạn Hỏa có nền sáng hình chữ nhật; ảnh Inferno cho thấy vùng dung nham nền và thân Golem cùng tông đỏ sáng. Ảnh Cận chiến từ camera do bài test chọn có lúc chỉ thấy bản đồ; cần tái hiện ở Game View chính.

**Thực hiện.** Cắt lại phần alpha phát sáng của đạn Hỏa. Giảm tương phản dung nham trang trí; dành viền chuyển động cho vùng gây sát thương. Với từng boss đánh dấu khung báo đòn, khung chạm và khung hồi thế. Dùng âm báo riêng cho vòng băng, Golem hồi máu và nhặt sao; giảm tiếng súng dồn khi có báo đòn.

**Nghiệm thu.** Quay màn hình 60 fps với Súng, Cận chiến, Pháp sư ở bốn hướng. Người thử nhận ra đòn nguy hiểm khi tắt âm; khi bật âm, cue va chạm xuất hiện cùng khung gây sát thương trong dung sai hai khung hình. Kiểm tra 720p và 1080p.

### 4 · Chìa, xu và giao diện

**Gameplay + UI · đo trước khi đổi xác suất**

Nút minigame chỉ hiện sau khi boss sống và đủ ba chìa. Với 35% rơi mỗi elite, nếu hạ đúng năm elite thì xác suất có ít nhất ba chìa chỉ khoảng 23,5%, trước cả việc chạy đi nhặt. Trường eliteBudget không quyết định số elite thực sinh trong đường chọn prefab theo trọng số.

**Thực hiện.** Từ khi vào map boss, cho thấy tiến độ chìa, giải thích nguồn rơi và báo thiếu xu. Ghi số elite sinh/hạ, chìa rơi/nhặt, vàng lúc gặp boss, lượt mua và lý do không vào được. Nếu phần lớn người thử không gặp minigame dù săn elite, thử bảo đảm chìa cuối ở cuối pha farm.

**Nghiệm thu.** Năm người mới tự giải thích đúng cách vào minigame sau map Moon. Kiểm cả trường hợp 2/3 chìa, thiếu một xu, bấm liên tiếp, hết lượt và thoát bằng Esc. Tổng phí ba lần là 60 xu và 3 chìa.

### 5 · Giật, bộ nhớ và thời gian chuyển cảnh

**Kỹ thuật · lập baseline trước khi tối ưu**

EnemySteering có nhiều truy vấn OverlapCircleAll; mỗi lần bind lại danh sách mục tiêu, GetOwnedEnemies tạo mảng. VFX ngắn có đường tạo/hủy GameObject. Mở minigame duyệt renderer và nguồn âm thanh đang chạy. Đây là các vị trí cần đo bằng Profiler.

**Thực hiện.** Dùng Development Build Windows, tắt Deep Profile, cố định độ phân giải, máy, seed và build. Thu ba bản ghi 60 giây cho Forest đầu trận, Tundra khi đông quái, boss khi dùng chiêu cuối; thêm mười vòng vào/ra minigame. Ghi main/render/GPU ms, GC/frame, số VFX và thời gian tới khung hình tương tác đầu tiên. Chỉ thay truy vấn bằng buffer, cache danh sách hoặc pool VFX khi trace xác nhận chi phí.

**Nghiệm thu.** Nếu nhóm chọn mục tiêu 60 FPS, đề xuất P95 ≤16,7 ms, P99 ≤33,3 ms trên máy mục tiêu; báo riêng frame đầu tải asset. Sau mười lượt chuyển scene, số camera/listener và đối tượng tồn tại phải về mức nền; chụp profiler trước/sau bằng cùng kịch bản.

### 6 · Hồi quy và tiêu chí phát demo

**Cả nhóm · chạy lại sau từng đợt**

Kiểm ma trận theo cặp cho nghề × nhánh × bị động × lõi Q/E/R × boss. Tách skill gây damage, heal, khiên và khống chế; HP boss đứng yên có thể là kết quả đúng của skill hỗ trợ.

**Thực hiện.** Mỗi ca lưu seed, build, kỹ năng, mục tiêu, tọa độ chuột, hồi chiêu, HP trước/sau và video ngắn khi lỗi. Bổ sung ca gần chết, trúng đòn khi mở thẻ, nhặt sao sát mép, hết xu, chơi lại sau Game Over và đổi độ phân giải. Cuối đợt cho hai người chơi độc lập đi từ sảnh tới kết thúc bằng input thật.

**Nghiệm thu.** Mỗi skill có ít nhất một ca tác dụng đúng và một ca từ chối hợp lệ. Không còn lỗi khóa trận, mất input, trừ phí hai lần hay camera bỏ nhân vật. Chỉ ký duyệt chất lượng audio/GPU sau khi nghe và đo trên bản build.

## Phân công gợi ý cho nhóm ba người

Trong đợt đầu, một người phụ trách input và ma trận skill, một người đo Forest/boss và kinh tế chìa–xu, người thứ ba dựng cảnh chuẩn để quay VFX và ghi Profiler. Sau khi có số nền, chỉ thay một nhóm thông số mỗi bản, chạy lại cùng kịch bản và lưu kết quả với mã commit. Việc đầu tiên ở buổi chơi tay là ghi nguyên ván Forest của một người mới và một người quen game tại tốc độ 1×.
