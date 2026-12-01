# 01/12/2026 — Icon còn lệch và nút chồng nhau

Người dùng báo: vẫn còn nhiều chỗ cùng một vật nhưng khác hình, và có nút đè lên nhau. Rà tĩnh toàn bộ code dựng UI và các prefab đang dùng (máy không có Unity). Chưa commit.

## Cùng một vật, khác hình — đã sửa

| Vật | Trước | Sau |
| --- | --- | --- |
| Thanh trên của trang con (Quay lại, xu, ngọc, vé, Cài đặt) | Ba kiểu: nút chữ `‹` và ví khung tối (danh sách mèo, Đội hình, Quái thú, quán gọi mèo, Tiếp tế, Đấu trường, Nhiệm vụ); icon vẽ sẵn trong ảnh `TownCatHeader` (Thành mèo, chi tiết mèo); kiểu của Kỹ năng / Pháo đài / Cộng hưởng | Mọi trang con dùng `BarracksSectionChrome`. Ảnh `TownCatHeader` không còn được gọi (file vẫn giữ) |
| Thanh điều hướng đáy ở Thành mèo | Icon kiểu cũ vẽ sẵn trong `TownHubArtwork`, vùng bấm trong suốt đặt lên trên | Vẽ thanh thật như các màn khác, phủ kín phần vẽ sẵn (nền thanh kéo lên y=762) |
| Sao (độ hiếm mèo, sao pháo, sao quái) | Chữ `★` / `☆` ở danh sách mèo, Pháo đài, Quái thú; icon ở chi tiết mèo và ô trang bị | Hàm `Stars()` vẽ icon `Star` ở mọi chỗ; sao chưa đạt vẽ mờ |
| Mũi tên lật trang / đổi mèo | Chữ `‹ ›` (danh sách mèo, chi tiết mèo, Đội hình, bản đồ); icon ở màn chính | Icon `Back` / `Next` ở mọi chỗ |
| Pháo đài | Lâu đài ở cột nút Doanh trại (trùng Thành mèo), bánh răng ở popup mở khóa, cờ lê búa (`Gear_Sword`) ở nút GIA CỐ | Bánh răng `Gear` ở cả ba |
| Bánh răng Cài đặt | `Settings` ở nút, `SettingAlt` ở dòng "Toàn màn hình" | `Settings` |
| Chỉ huy | Mèo `cat-0` ở dòng "Tên chỉ huy" | Mèo chỉ huy `Commander` |
| Thời gian trận | Giày có cánh ở màn kết quả, đồng hồ ở HUD | Đồng hồ `IconClock` |
| Thử thách trăng | Nút trong Cài đặt không có icon | Vương miện như ở màn chính |
| Đội lưu | Popup mở khóa dùng icon của Bố trí | Dùng icon của tab Đội lưu |
| Cộng hưởng | Tiêu đề "Ô cộng hưởng" dùng hình rương | Icon Cộng hưởng |
| Rương ngày | Dùng hình rương AFK | Rương riêng (`PremiumChest`) |

## Nút chồng nhau — nguyên nhân và cách sửa

1. **Widget dùng lại theo toạ độ giữ trạng thái cũ** (nguyên nhân chính). Nút có hình để lại ảnh con và kiểu bố cục trên widget; khi một nút chữ được vẽ đúng toạ độ đó thì hình cũ vẫn hiện bên dưới chữ. Gặp ở: thanh kỹ năng trong trận (số ô đổi khi mở tính năng bắt quái hoặc khác số kỹ năng, ô Lồng trùng chỗ ô kỹ năng của trận trước); tab chương ở bản đồ (ổ khóa còn lại sau khi mở chương hoặc lật nhóm chương); nút ở Cài đặt (Bách khoa trong trận / Thử thách ngoài trận). `Button()` giờ xoá hình, huy hiệu, kiểu bố cục, cỡ icon và màu nền trước khi vẽ.
2. **Khung chạm tab đang mở ở thanh đáy** (tab nhô lên tới y=762):
   - Danh sách mèo: cột nút bên phải kết thúc ở 766, khung danh sách ở 774 → cột nút cao 98 cách 106 (kết thúc 748), khung kết thúc 756.
   - Đấu trường: 6 dòng đối thủ kết thúc ở 768, bảng hồ sơ ở 772 → dòng cao 90 cách 98 (kết thúc 752), bảng kết thúc 752.
   - Nhiệm vụ: dòng cuối kết thúc đúng 762 → cách 102 (kết thúc 754).

Đã kiểm 8 prefab đang dùng (`Screen_battle`, 6 popup, toast trong `UI/Mockup`): không có vật trang trí không gắn binding, không có id widget cũ trùng toạ độ với bố cục mới.

## Còn lại

- Chưa có icon kiểu mới: Đội lưu (`Tab-presets`), lồng thú, lồng trăng, lõi kỹ năng, tinh chất, đá rèn, cổ vật. Mỗi vật vẫn chỉ có một hình, nhưng nét vẽ khác bộ IconRefresh.
- Một hình còn dùng cho hai nghĩa: đồng xu (xu và tính năng Tiếp tế ở popup mở khóa); tinh chất (tiền tệ và ô Cộng hưởng trống); `Power` (lực chiến và dòng tốc độ bắn trong thẻ chọn vũ khí).
- Sao viết trong câu (ví dụ "Mũ giáp 3★", dòng chi tiết quái) vẫn là chữ.
- Hai id trong `MockupGameUIValidation.cs` đã lệch từ trước lần này (`button::128:370`, `button::1186:369`); chưa sửa.

## Kiểm tra

Chỉ kiểm cú pháp bằng Roslyn (0 lỗi). Chưa biên dịch, chưa chạy trong Unity, không có ảnh xem trước. Cần xem trong Unity: thanh trên ở Thành mèo và chi tiết mèo; đáy màn Thành mèo; mũi tên icon trong nút nhỏ 38×44; hàng sao trên thẻ mèo; thanh kỹ năng khi vào trận thường rồi trận Thử thách.
