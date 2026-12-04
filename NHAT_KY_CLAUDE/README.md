# Nhật ký Claude – CatTanks

Thư mục này chỉ chứa nhật ký công việc của **Claude (Claude Code)**. Nhật ký của Codex là các file `NHAT_KY_*.md` ở thư mục gốc dự án (thư mục cha của thư mục này), không đặt ở đây.

Mỗi phiên làm việc có một file, đặt tên theo mẫu `YYYY-MM-DD_<mảng việc>.md`.

| Ngày | File | Nội dung |
|---|---|---|
| 23/11/2026 | [2026-11-23_UI_UX.md](2026-11-23_UI_UX.md) | Đổi UI từ bố cục kiểu web sang bố cục game: màn chính, popup, trang con |
| 25/11/2026 | [2026-11-25_GAMEPLAY_RA_SOAT.md](2026-11-25_GAMEPLAY_RA_SOAT.md) | Rà soát gameplay và cân bằng, mô phỏng độ khó 20 ải, danh sách điểm cần cải thiện |
| 25/11/2026 | [2026-11-25_GAMEPLAY_CHIEN_DAU.md](2026-11-25_GAMEPLAY_CHIEN_DAU.md) | Thử từng súng, mèo, quái, kỹ năng; phương án cân bằng v1 đã chạy mô phỏng; đề xuất làm game hấp dẫn hơn |
| 25/11/2026 | [2026-11-25_ASSET_NHAN_VAT_MOI.md](2026-11-25_ASSET_NHAN_VAT_MOI.md) | Đưa bộ ảnh mèo, chim, súng, mũ áo, giày, tháp pháo mới vào game; thêm 10 mèo; module thành chim chiến |
| 25/11/2026 | [2026-11-25_UI_UX.md](2026-11-25_UI_UX.md) | Doanh trại, Thành mèo, Đấu trường, Nhiệm vụ theo bố cục game idle (chỉ cách sắp xếp) |
| 25/11/2026 | [2026-11-25_CHUAN_HOA_ANH.md](2026-11-25_CHUAN_HOA_ANH.md) | Quét và làm sạch ảnh nhân vật/đồ/vũ khí/quái: công cụ Tools/ArtClean, cắt lại 20 quái từ ảnh gốc (đã duyệt, đã áp) |
| 25/11/2026 | [2026-11-25_TONG_KET_PHIEN.md](2026-11-25_TONG_KET_PHIEN.md) | Tổng kết phiên gameplay + bộ ảnh mới: cân bằng v1 (a52b0fb2), ảnh nhân vật mới/20 mèo/chim chiến (dc81cf37), trạng thái push, việc còn mở |
| 26/11/2026 | [2026-11-26_MO_PHONG_MAN_CHOI.md](2026-11-26_MO_PHONG_MAN_CHOI.md) | Mô phỏng màn chiến đấu bằng code (không có Unity), chụp ảnh ải 1/3/4 vào Captures/SimBattle, quan sát quái dồn cụm |
| 30/11/2026 | [2026-11-30_MO_KHOA_TINH_NANG.md](2026-11-30_MO_KHOA_TINH_NANG.md) | Mở dần tính năng theo số ải đã vượt: mốc mở, khóa ở mọi lối vào, popup tính năng mới, chấm đỏ (nhánh feat/mo-khoa-tinh-nang, chưa gộp) |
| 30/11/2026 | [2026-11-30_RA_SOAT_TIEN_TRINH.md](2026-11-30_RA_SOAT_TIEN_TRINH.md) | Rà soát gameplay và tiến trình: kinh tế không theo kịp độ khó từ ải 10–13, lỗ hổng vòng chơi, phương án 4 đợt; công cụ Tools/BalanceSim/progress.js |
| 30/11/2026 | [2026-11-30_MO_PHONG_NGUOI_CHOI.md](2026-11-30_MO_PHONG_NGUOI_CHOI.md) | Mô phỏng người chơi thật (Tools/BalanceSim/journey.js): bản 300 ải không có trận thua, xong trong 3 ngày; hạ thưởng vượt ải còn 60% chi phí để xong đúng ngày 4 |
| 01/12/2026 | [2026-12-01_HUONG_DAN_TAN_THU.md](2026-12-01_HUONG_DAN_TAN_THU.md) | Hướng dẫn tân thủ: mèo trợ lý dẫn 14 bước phiên đầu (xuất kích, trận đầu, nâng cấp mèo, rương AFK), câu hướng dẫn khi lần đầu vào tính năng mới (đã gộp vào main 01/12) |
| 01/12/2026 | [2026-12-01_CHUP_MAN_CHOI.md](2026-12-01_CHUP_MAN_CHOI.md) | Chụp lại màn chiến đấu ải 1/12/50/150/300 (không có Unity); HUD vẽ bằng khung, thanh, icon và font thật của game |
| 01/12/2026 | [2026-12-01_GIAO_VIEC_CODEX_HUD.md](2026-12-01_GIAO_VIEC_CODEX_HUD.md) | Bản giao việc cho Codex làm bộ ảnh HUD màn chiến đấu (7 khung, 8 icon), kết quả kiểm và cách nối ảnh vào code |
| 01/12/2026 | [2026-12-01_THONG_SO.md](2026-12-01_THONG_SO.md) | Hiện thông số và chênh lệch ở các bảng chọn (trang bị, di vật, chim chiến, quái đồng hành, mèo cộng hưởng, dải Đội hình) — đợt 1; đã gộp vào main 01/12 cùng HUD trận gọn |
| 01/12/2026 | [2026-12-01_DONG_BO_ICON.md](2026-12-01_DONG_BO_ICON.md) | Đồng bộ icon: mọi màn dùng bộ IconRefresh, mỗi loại tiền một hình, tách các icon dùng chung nhiều nghĩa |
| 01/12/2026 | [2026-12-01_TONG_KET_PHIEN.md](2026-12-01_TONG_KET_PHIEN.md) | Tổng kết phiên 01/12: việc đã gộp, việc làm tiếp (thông số đợt 2–3, icon còn lệch), danh sách cần xem trong Unity, lỗi còn mở |
| 01/12/2026 | [2026-12-01_ICON_VA_NUT_CHONG.md](2026-12-01_ICON_VA_NUT_CHONG.md) | Icon còn lệch (thanh trên, thanh đáy Thành mèo, sao, mũi tên, Pháo đài) và nút chồng nhau (widget giữ trạng thái cũ, khung chạm tab đáy); chưa commit |
| 01/12/2026 | [2026-12-01_GIAO_VIEC_CODEX_VFX.md](2026-12-01_GIAO_VIEC_CODEX_VFX.md) | Giao Codex vẽ 96 ô ảnh đạn, hiệu ứng 4 khung và dấu trạng thái (3 tấm lưới trong Resources/BattleVFX); lớp BattleArtVfx gắn ảnh vào trận, sửa hiệu ứng cho đúng tính chất từng loại vũ khí |
| 01/12/2026 | [2026-12-01_GIAO_VIEC_CODEX_VFX_TIA.md](2026-12-01_GIAO_VIEC_CODEX_VFX_TIA.md) | Đợt 2 bộ BattleVFX: Codex vẽ beams.png (tia ion, bắn tỉa, sét, cột không kích); thêm hiệu ứng mèo bị đánh và hình cho kỹ năng đối thủ Đấu trường |
| 01/12/2026 | [2026-12-01_GIAO_VIEC_CODEX_VFX_DOT3.md](2026-12-01_GIAO_VIEC_CODEX_VFX_DOT3.md) | Đợt 3 bộ BattleVFX: vẽ lại tia ion, cột không kích, đạn tơ; thêm particles.png (16 hạt) và shield.png; hạt vẽ tay, mái chắn tổ ong, động tác bắn của mèo, mồi nhử nhún nhảy |
| 03/12/2026 | [2026-12-03_TONG_KET_PHIEN.md](2026-12-03_TONG_KET_PHIEN.md) | Tổng kết phiên 03/12: bỏ dân quân, sửa lỗi logic trận (HP mèo, Đấu trường, Thử thách trăng, màn kết quả), tính lại độ khó 300 ải, gộp nhánh màn hình dọc vào main (9c08c225); việc 04/12: điều chỉnh bộ ảnh xem trước Man-doc-toan-bo |
| 04/12/2026 | [2026-12-04_GIAO_DIEN_SINH_DONG.md](2026-12-04_GIAO_DIEN_SINH_DONG.md) | Giao diện sinh động: lớp chuyển động, làm lại Gọi đồng đội và Bản đồ chiến dịch, số sát thương/thanh máu/HUD trận, chấm đỏ, cửa sổ giải thích "?", cảnh Thành mèo và tranh nền; chưa commit, chưa chạy trong Unity |
| 04/12/2026 | [2026-12-04_THE_CUONG_HOA.md](2026-12-04_THE_CUONG_HOA.md) | Thẻ cường hoá giữa các đợt quái: mỗi ải ba đợt, trước đợt 2 và 3 chọn 1 trong 3 thẻ (19 thẻ, ba độ hiếm); màn chọn thẻ, mô phỏng lại độ khó; chưa commit, chưa chạy trong Unity |
| 04/12/2026 | [2026-12-04_DOT_CHU_DE_NE_DAN.md](2026-12-04_DOT_CHU_DE_NE_DAN.md) | Đợt quái có chủ đề (bầy đàn, không kích, thiết giáp, pháo kích) hiện trước trận kèm số súng khắc chế; đạn pháo của quái bay cầu vồng, có vòng đỏ báo chỗ rơi, né được; tính lại độ khó; chưa commit, chưa chạy trong Unity |
| 04/12/2026 | [2026-12-04_TRUM_VUNG.md](2026-12-04_TRUM_VUNG.md) | Trùm riêng từng vùng: 19 trùm mới (mảng `bosses` trong catalog, `BossRoster.cs`) mượn hành vi loài gốc, có khắc chế báo trước trận; ảnh Codex vẽ ([bản giao](2026-12-04_GIAO_VIEC_CODEX_TRUM_VUNG.md)); tính lại độ khó; chưa commit, chưa chạy trong Unity |
| 04/12/2026 | [2026-12-04_THAP_VA_MUA_GIAI.md](2026-12-04_THAP_VA_MUA_GIAI.md) | Tháp Hắc Nguyệt (leo tầng vô tận sau ải 300, lời nguyền, thưởng tầng) và mùa giải Đấu trường theo tuần (sáu hạng, thưởng cuối mùa, đối thủ lên điểm theo người chơi); ảnh Codex vẽ ([bản giao](2026-12-04_GIAO_VIEC_CODEX_THAP_MUA_GIAI.md)); chưa mô phỏng cân bằng, chưa commit, chưa chạy trong Unity |
| 04/12/2026 | [2026-12-04_MOC_3_TUAN.md](2026-12-04_MOC_3_TUAN.md) | Kéo chiến dịch từ ~4 ngày lên ~3 tuần: thưởng lần đầu giảm dần theo ải, treo máy 0,15 thưởng ải mỗi giờ, thưởng đánh lại 5%; độ khó giữ nguyên; bảng người chơi giả 0,5–3 giờ/ngày; chưa commit |
| 04/12/2026 | [2026-12-04_20_QUAI_MOI.md](2026-12-04_20_QUAI_MOI.md) | 20 loài quái mới (11 hành vi mới), mỗi vùng ra mắt một loài và chỉ dùng loài của 5 vùng gần nhất; 20 thú nuôi mới; ảnh Codex vẽ ([bản giao](2026-12-04_GIAO_VIEC_CODEX_20_QUAI.md)); độ khó 300 ải tính lại. **Còn dở:** nhịp chiến dịch chậm hơn mốc 3 tuần (xong ở ngày 31–33), chưa tìm ra nguyên nhân |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_THE_CUONG_HOA.md](2026-12-04_GIAO_VIEC_CODEX_THE_CUONG_HOA.md) | Giao Codex vẽ 3 khung thẻ và 19 hình thẻ cường hoá |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_GOI_MEO_BAN_DO.md](2026-12-04_GIAO_VIEC_CODEX_GOI_MEO_BAN_DO.md) | Giao Codex vẽ sân cổng phép, xoáy, quầng sáng, 10 bản đồ vùng, mốc ải, ghim mèo |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_TRANH_MINH_HOA.md](2026-12-04_GIAO_VIEC_CODEX_TRANH_MINH_HOA.md) | Giao Codex vẽ cảnh thị trấn Thành mèo, tranh nền Đấu trường/Tiếp tế/Quái thú/Rương AFK, mèo Tạm dừng, mèo giáo sư và truyện ba khung bắt quái |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_THI_TRAN_HAI_CONG_TRINH.md](2026-12-04_GIAO_VIEC_CODEX_THI_TRAN_HAI_CONG_TRINH.md) | Giao Codex vẽ lại cảnh Thành mèo chỉ còn hai công trình (Gọi đồng đội, Tiếp tế), đúng tỉ lệ |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_SPLASH.md](2026-12-04_GIAO_VIEC_CODEX_SPLASH.md) | Giao Codex vẽ splash art màn mở đầu: pháo đài mèo đấu bầy quái dưới trăng xanh |
| 04/12/2026 | [2026-12-04_GIAO_VIEC_CODEX_HOAT_ANH_TRUM.md](2026-12-04_GIAO_VIEC_CODEX_HOAT_ANH_TRUM.md) | Giao Codex vẽ tấm khung hình 4×4 (đứng, đi, đánh, trúng đòn) cho 19 trùm vùng; game cắt ô lúc chạy (`BattleView.BossSheet`) |
| 04/12/2026 | [2026-12-04_BAN_GIAO_LAM_TIEP.md](2026-12-04_BAN_GIAO_LAM_TIEP.md) | Bàn giao cuối phiên giao diện 04/12: trạng thái lúc dừng, việc chờ người dùng, việc có thể làm tiếp (đọc file này trước khi làm tiếp) |
