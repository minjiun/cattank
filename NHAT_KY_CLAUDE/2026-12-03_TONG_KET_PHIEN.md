# 03/12/2026 — Tổng kết phiên, việc để làm tiếp

## Trạng thái cuối ngày

- Nhánh `man-hinh-doc` (giao diện dọc 900×1600) đã gộp vào `main` bằng fast-forward và đã xoá ở cả máy lẫn GitHub. Giờ chỉ còn `main`.
- `main` trên máy khớp `origin/main` tại `9c08c225`. Người dùng tự push (tài khoản GitHub trên máy này, `ducminh0301-cloud`, không có quyền ghi vào kho).
- File nhật ký này chưa commit.
- Mọi thay đổi C# chỉ qua `Tools/TypeCheck/check.ps1` (0 lỗi mới, 10 lỗi Editor đã biết), chưa chạy trong Unity.

## Đã xong trong ngày (commit `9c08c225`)

| Việc | Chi tiết |
| --- | --- |
| Nới ba nút hẹp | Mũi tên chuyển chương ở bản đồ rộng 50 → 64; tab bản đồ 224×72; mũi tên lật trang ở Đội hình 74×60 |
| Bỏ dân quân | Trận chỉ còn mèo đã xếp vào ô đã mở. Hồ sơ mới ra trận với 3 mèo (1 vận hành, 2 bộ binh). Ô trống hiện dấu cộng. Xoá `BattleTuning.EmptyInfantryDamage` và `balance.militia` |
| HP của mèo có tác dụng | Tổng HP của mèo ra trận cộng vào máu pháo đài: `Profile.CrewHp`, `Profile.BattleMaxHp`. Màn Pháo đài và Chuẩn bị xuất kích hiện đúng số trong trận |
| Đấu trường | Đối thủ có bộ kỹ năng riêng (`Battle.Setup.cs`: `ArenaKit`, `BuildEnemySkills`): 4 chiêu đầu đã mở theo tiến độ người chơi, ở cấp kỹ năng cao nhất của người chơi |
| Thử thách trăng | Lần thắng đầu mỗi ngày trả xu và bụi bằng 3 lần thưởng lặp của ải cao nhất đã qua, cộng 25 XP chỉ huy (`Battle.Rewards.cs`, khoá ngày `classic`) |
| Xu nhặt trong trận | Chỉ rơi và chỉ hiện bộ đếm ở ải thường |
| Chim chiến | Màn Pháo đài báo "chim không ra trận" khi pháo chưa lắp hoặc tầng còn khoá |
| Màn kết quả | Hiện tới 12 phần thưởng (lưới 4 × 3) thay vì 6 — lỗi cũ từ nhật ký 01/12 |
| Độ khó 300 ải | Chạy lại `Tools/BalanceSim/gen300.js` theo luật mới, ghi vào `catalog.json`. Thưởng và lực chiến đề nghị giữ nguyên |

### Độ khó sau khi tính lại

HP và ATK quái so với trước: ải 1–8 giảm 15%, 9–20 giảm 7%, 21–40 không đổi, 41–100 tăng 4%, 101–200 tăng 6%, 201–300 tăng 3%.

`journey.js`, 3 lượt mỗi mức: chơi 2 giờ/ngày xong ngày 5 (hết ngày 4 tới ải 296; trước là ngày 4 / 4 / 5); 2,5 giờ xong ngày 4; 3 giờ xong ngày 4 / 3 / 4. Đội đúng cấp thắng 98% số trận, trung bình 66 giây một ải. Bốn ải đội đúng cấp thắng dưới 7/10: 50, 116, 119, 142.

Đã thử tăng `REWARD_SHARE` lên .62 và .65 để kéo người chơi 2 giờ về ngày 4, nhưng người chơi 3 giờ khi đó xong ngay ngày 3, nên giữ .6.

## Việc làm tiếp (04/12)

1. **Điều chỉnh bộ ảnh xem trước** ở `C:\Users\trieu\Desktop\xem trc\Man-doc-toan-bo` (25 màn). Người dùng sẽ nói cụ thể cần chỉnh gì. Tình trạng bộ ảnh:
   - Đã chụp lại hôm nay sau khi sửa: 01, 02, 03, 04, 05, 08, 13.
   - 18 ảnh còn lại (06, 07, 09–12, 14–25) chụp ngày 02/12, trước các thay đổi hôm nay.
   - Màn kết quả (05) mới chụp với 6 phần thưởng; chưa có ảnh trường hợp 12 món ở ải trùm.
   - Trong thư mục còn 7 ảnh `_soat-*.png` từ đợt soát 02/12.
   - Lệnh chụp: `& "C:\Users\trieu\Desktop\xem trc\Man-doc-thu\_cong-cu-chup\chup.ps1" -Only "02,08" -Out "C:\Users\trieu\Desktop\xem trc\Man-doc-toan-bo"`. Giá trị `-Only` phải để trong ngoặc kép, không thì ra 0 ảnh.
2. Commit file nhật ký này cùng đợt đó.

## Cần xem trong Unity

- Chạy Validate Port: bài kiểm hồ sơ mới trong `ProjectSetup.cs` giờ đòi 3 đơn vị và máu trận bằng `BattleMaxHp`.
- Đấu trường: đối thủ dùng kỹ năng khi người chơi không lắp chiêu nào; mức khó khi đối thủ có đủ 4 chiêu.
- Thử thách trăng: thắng lần đầu trong ngày có thưởng, lần sau hiện "Đã nhận thưởng Thử thách trăng hôm nay."
- Màn kết quả ở ải trùm với 12 phần thưởng: chữ có tràn ô không.
- Mức máu pháo đài mới có làm trận quá dài không (hồ sơ thử cấp 40: 21.442 → 34.639 HP).
- Bốn ải 50, 116, 119, 142.

## Chưa kiểm được

- Đấu trường và Thử thách trăng không có trong bộ mô phỏng, mới chỉ qua biên dịch.
- `journey.js` vẫn chưa mô phỏng trang bị, chim, di vật, xu rơi.

## Lỗi và câu hỏi còn mở (chuyển từ 01/12, chưa đụng tới)

- Mèo vận hành chỉ được cộng thưởng sở trường vào HP, không vào ATK.
- Thanh máu quái hiện màu vàng vì `Bar()` chọn ảnh theo kênh màu.
- `CatTanksGame.cs` truyền `profile.selected` làm chỉ số nền trận.
- `MockupGameUIBuilder.cs` còn tìm nút kỹ năng theo id cũ.
- Trang bị cùng loại khác độ hiếm: thẻ thông số có đủ để phân biệt không.
- Hồi chiêu Lá chắn / Tiếp viện / Drone ngắn hơn thời gian hiệu lực: đang giữ nguyên.
