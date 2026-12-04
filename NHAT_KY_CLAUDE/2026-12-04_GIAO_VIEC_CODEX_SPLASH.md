# 04/12/2026 — Giao việc cho Codex (đợt 4): splash art màn mở đầu

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank` (nhánh `main`), không commit. (Một phiên Codex khác đang vẽ lại `Interface/Town/Town.jpg` — không đụng thư mục `Town`.)

## Yêu cầu của người dùng

"Splash art cho màn hình mở đầu, cảnh quái đánh nhau với mèo, cùng phong cách trong game và **cực kì ngầu**."

## Xem trước khi vẽ

- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\25-man-mo-dau.png` — màn mở đầu hiện tại (nền mờ nhạt, một linh vật đứng giữa): đây là thứ cần thay.
- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\04-tran-dau.png` — một trận thật: pháo đài xe tăng vàng nhiều tầng của mèo ở bên trái, bầy quái tràn tới từ bên phải.
- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\01-man-chinh.png` — pháo đài nhìn gần: khung thép vàng cam, mỗi tầng một khẩu pháo đỏ/xám có huy hiệu mặt mèo và một chú mèo lính vận hành, chim chiến (cú, đại bàng, sẻ) bay quanh.
- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\15-quai-thu.png`, `03-chuan-bi-xuat-kich.png` — các loài quái: kiến đỏ, sói xám, ong, bọ sừng đỏ, lợn rừng bờm đỏ, nhện, bọ ngựa, gấu.
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/Commander.png` — mèo chỉ huy cam (mũ sĩ quan, áo choàng đỏ).
- `Assets/CatTanks/Resources/Art/Interface/Banners/Afk.jpg`, `Interface/Town/Town.jpg` — chuẩn nét vẽ của các đợt trước: viền đậm gần đen, màu bão hoà, bóng phẳng 2D.

## Ảnh cần giao

**`Assets/CatTanks/Resources/Art/Interface/Title/Splash.jpg`** — 1350×2400, JPG chất lượng ~90, không alpha; hiển thị kín màn 900×1600. Ảnh nguồn cỡ lớn lưu `ArtSource/Title/Splash.png`. Vẽ đúng tỉ lệ 9:16 ngay từ đầu, không kéo giãn một chiều.

Nội dung: **khoảnh khắc cao trào của một trận đánh đêm dưới trăng xanh**, kiểu key art/poster game.

- **Phe mèo (nửa dưới, lệch trái, nhìn hất từ dưới lên):** pháo đài xe tăng vàng ba tầng đang khai hoả đồng loạt — nòng pháo loé lửa, tên lửa kéo vệt khói, tia ion xanh. **Mèo chỉ huy cam** đứng trên nóc, áo choàng đỏ bay, tay chỉ thẳng về phía quái, mặt quyết liệt chứ không cười hiền. Các mèo lính ở từng tầng nghiến răng bắn; một hai chim chiến (đại bàng, cú) lao lên.
- **Phe quái (nửa trên bên phải, đổ xuống):** một **con trùm khổng lồ** (bạo long/thú có sừng, bờm đỏ, mắt vàng rực) gầm, chồm tới che một phần mặt trăng; phía trước nó là bầy quái đang lao vào: sói, lợn rừng bờm đỏ, nhện, ong, bọ ngựa — dáng dữ, có chuyển động.
- **Giữa hai phe:** đạn và tia sáng cắt chéo màn hình từ dưới trái lên trên phải, vụ nổ cam vàng, tia lửa, mảnh đá văng, vệt tốc độ. Bố cục chéo, có chiều sâu (tiền cảnh tối, trung cảnh sáng rực, hậu cảnh trăng xanh lam lớn và mây tím).
- Ánh sáng tương phản mạnh: viền sáng xanh từ trăng lên phe quái, ánh cam từ lửa pháo lên phe mèo. "Ngầu" nhưng vẫn là mèo tròn dễ thương của game, không máu me, không kinh dị.

Vùng dành cho giao diện (code vẽ đè lên, đừng đặt mặt nhân vật chính hay chi tiết quan trọng vào):

- **0–22% chiều cao từ trên xuống** (0–530 px ảnh): trời đêm, mây, phần trên mặt trăng, cùng lắm là sừng/chóp đầu con trùm lấn vào — logo game nằm ở đây, nên giữ tương đối tối và ít chi tiết ở dải giữa ngang.
- **75–92% chiều cao** (1800–2200 px ảnh): mặt đất tiền cảnh tối dần (đá, bụi cỏ, khói) — nút "CHẠM ĐỂ BẮT ĐẦU" và khung mẹo nằm ở đây.
- Mặt mèo chỉ huy và mặt con trùm nằm trong khoảng 25–72% chiều cao.

Không vẽ chữ, số, logo, khung nút. Không dùng tên, nhân vật hay hình ảnh của game khác.

## Giới hạn

- Chỉ thêm `Interface/Title/Splash.jpg` và `ArtSource/Title/Splash.png`. Không tạo `.meta`. Không sửa `.cs`, prefab, `catalog.json`, không đụng ảnh khác.
- Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-splash.png`: ảnh thu về 900×1600, kèm một bản có vẽ mờ hai dải dành cho giao diện (0–22% và 75–92%).
2. Ghi tiếp vào nhật ký `NHAT_KY_2026-12-04_HINH_ANH_UI_UX.md` ở gốc repo (phiên Codex kia cũng đang ghi file này: chỉ thêm mục của mình vào cuối, không xoá gì).
3. Trả lời: kích thước ảnh nguồn và ảnh giao, có phải kéo giãn không, chỗ nào chưa đạt. Nếu bản đầu chưa đủ "ngầu" (bố cục phẳng, quái hiền, thiếu cháy nổ) thì vẽ lại trước khi giao.
