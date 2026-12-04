# 04/12/2026 — Giao việc cho Codex (đợt 7): huy hiệu hạng Đấu trường và ảnh Tháp Hắc Nguyệt

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank`, không commit.

## Bối cảnh

Hai tính năng mới: **mùa giải Đấu trường** (mỗi tuần một mùa, sáu hạng theo điểm) và **Tháp Hắc Nguyệt** (chế độ leo tầng vô tận mở sau ải 300). Code đã có đường lui khi thiếu ảnh; cần 8 ảnh dưới đây.

## Xem trước khi vẽ

- `Assets/CatTanks/Resources/Art/Interface/Cards/*.png` và `Interface/IconRefresh/*.png` — chuẩn nét icon của game: viền đậm gần đen, màu bão hoà, bóng phẳng 2D, một điểm sáng trắng.
- `Assets/CatTanks/Resources/Art/Interface/Banners/` — các tranh đầu màn đã có (cùng kiểu vẽ cho tranh tháp).
- `Assets/CatTanks/Resources/Art/item-arenaToken.png` — huy hiệu đấu trường hiện có.
- `Assets/CatTanks/Resources/Art/beast-8.png` — Bạo long hắc nguyệt, chủ nhân của tháp.

Phong cách: hoạt hình 2D, viền đậm, mèo tròn dễ thương, đúng nét các đợt trước. Không dùng tên, nhân vật hay hình của game khác. **Không chữ, không số** trong ảnh.

## A. Sáu huy hiệu hạng — `Assets/CatTanks/Resources/Art/Interface/Arena/` (tạo mới)

PNG nền trong suốt, **256×256**, huy hiệu chiếm khoảng 88% khung, đọc được ở cỡ 64×64. Cùng một dáng khiên có tai mèo, lộng lẫy tăng dần; đặt cạnh nhau phải phân biệt ngay bằng màu.

| File | Hạng | Mô tả |
| --- | --- | --- |
| `Tier-1.png` | Đồng | Khiên đồng nâu cam, dấu chân mèo dập nổi, trơn |
| `Tier-2.png` | Bạc | Khiên bạc xám xanh, dấu chân mèo, viền kép |
| `Tier-3.png` | Vàng | Khiên vàng kim, dấu chân mèo, hai nhành lá nguyệt quế nhỏ |
| `Tier-4.png` | Bạch kim | Khiên bạch kim ánh xanh ngọc, một đôi cánh nhỏ, ngôi sao trên đỉnh |
| `Tier-5.png` | Kim cương | Khiên pha lê xanh lam trong, cánh lớn hơn, ba viên kim cương |
| `Tier-6.png` | Huyền thoại | Khiên tím hoàng gia viền vàng rực, vương miện, cánh lớn, trăng lưỡi liềm sau lưng, hào quang |

## B. Tháp Hắc Nguyệt — `Assets/CatTanks/Resources/Art/Interface/Tower/` (tạo mới)

| File | Kích thước | Mô tả |
| --- | --- | --- |
| `Icon.png` | 256×256, nền trong suốt | Biểu tượng nút: ngọn tháp đá tím đen nhiều tầng, cửa sổ sáng vàng, trăng lưỡi liềm đen viền tím trên đỉnh. Đọc được ở cỡ 80×80 |
| `Banner.png` | 1656×600, **không** trong suốt (tranh đầy khung, bo góc do code lo) | Cảnh đêm: ngọn tháp đá cao vút xoắn ốc giữa biển mây tím, trăng đen viền sáng phía sau, bóng Bạo long quấn quanh thân tháp ở xa; góc trái dưới là pháo đài mèo nhỏ (xe tháp ba tầng màu vàng đỏ) đang tiến tới chân tháp. Phần giữa và bên phải của tranh giữ tối và ít chi tiết để code đè chữ trắng lên |

## Giới hạn

- Chỉ thêm file trong hai thư mục trên; ảnh nguồn cỡ lớn lưu `ArtSource/Arena/` và `ArtSource/Tower/`. Không tạo `.meta`. Không sửa `.cs`, prefab, `catalog.json`, không đụng ảnh khác.
- Ảnh nền trong suốt phải có alpha thật, không viền trắng / ô caro.
- Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-thap-mua-giai.png`: sáu huy hiệu một hàng ở cỡ 128 và một hàng ở cỡ 64 trên nền `#0a0d18`, icon tháp ở cỡ 128 và 80, tranh tháp thu nhỏ.
2. Trả lời: danh sách file kèm kích thước, ảnh nào chưa đạt.
