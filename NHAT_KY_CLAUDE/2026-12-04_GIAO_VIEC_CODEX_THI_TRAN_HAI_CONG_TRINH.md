# 04/12/2026 — Giao việc cho Codex (đợt 3): vẽ lại tranh Thành mèo chỉ còn hai công trình

Người giao: Claude, theo quyết định của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank` (nhánh `main`), không commit.

## Vì sao vẽ lại

Người dùng đã bỏ Đấu trường khỏi màn Thành mèo (đã có tab riêng ở thanh đáy). Tranh hiện tại `Assets/CatTanks/Resources/Art/Interface/Town/Town.jpg` vẫn còn toà đấu trường to ở nửa dưới, giờ không bấm được và không có bảng tên, nên người chơi sẽ chạm vào mà không có gì xảy ra. Ngoài ra bản hiện tại được nới ngang khoảng 30% từ ảnh nguồn 885×1777 nên hơi bè.

Xem hiện trạng: `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\09-thanh-meo.png` (ảnh chụp trong game, có bảng tên do code vẽ).

## Việc cần làm

Vẽ lại **`Town/Town.jpg`**, 1350×2055, JPG chất lượng ~88, không alpha; hiển thị 900×1370. **Được phép ghi đè** `Town.jpg` và `Town/layout.txt` hiện có (và ảnh nguồn `ArtSource/Town/Town.png`); không đụng file nào khác.

Giữ nguyên nét vẽ, bảng màu tím – xanh đêm, trăng lưỡi liềm, tường thành, nhà nhỏ có đèn vàng, vài chú mèo đi dạo như bản hiện tại — người dùng đã ưng phong cách đó. Thay đổi:

1. **Chỉ còn hai công trình lớn bấm được**, to hơn bản cũ, nối nhau bằng con đường lát đá uốn lượn:

| Công trình | Vị trí hộp bao trong ảnh 1350×2055 (xấp xỉ) | Nội dung |
| --- | --- | --- |
| Gọi đồng đội | x 150–900, y 140–760 (trên, lệch trái) | Cổng vòm đá tím có xoáy phép sáng, dấu chân mèo trên đỉnh vòm, bậc thang, hai cờ dấu chân, một hai chú mèo đứng ngó — như bản hiện tại. |
| Tiếp tế | x 430–1250, y 1020–1560 (nửa dưới, lệch phải) | Quầy hàng mái bạt sọc tím trắng, thùng gỗ dấu chân, rương vàng đầy ngọc, mèo bán hàng đeo kính phi công vẫy tay — như bản hiện tại. |

2. **Không có đấu trường**, không có công trình lớn thứ ba nào trông như bấm được. Phần còn lại lấp bằng thứ rõ ràng là cảnh nền, nhỏ và tương phản thấp: đài phun nước nhỏ hoặc giếng ở khúc quanh đường, vườn cây, nhà dân, hàng rào, đèn lồng, mèo nằm ngủ.
3. **Vẽ đúng tỉ lệ 1350:2055 (khoảng 2:3) ngay từ đầu**, không nới/ép ảnh theo một chiều. Nếu công cụ chỉ cho ra tỉ lệ khác thì cắt hoặc vẽ thêm nền, không kéo giãn.
4. Ngay dưới chân mỗi công trình để một dải mặt đất trống cao khoảng 170 px ảnh, rộng khoảng 560 px ảnh (code đặt bảng tên và dòng trạng thái ở đó). Không vẽ chữ, số, bảng tên, khung nút.
5. 60 px ảnh trên cùng và dưới cùng không đặt chi tiết quan trọng.

Sau khi vẽ xong, đo lại hộp bao thật của hai công trình trên ảnh đã giao và ghi đè `Town/layout.txt`, đúng hai dòng, đơn vị pixel trong khung 1350×2055:

```
summon x=<trái> y=<trên> w=<rộng> h=<cao>
shop x=<trái> y=<trên> w=<rộng> h=<cao>
```

Hộp bao chỉ tính phần công trình, không tính dải đất để bảng tên. Đáy hộp `summon` cộng 170 px phải nằm trên đỉnh hộp `shop`; đáy hộp `shop` cộng 170 px không vượt quá 2055.

## Giới hạn

- Chỉ ghi đè ba file nêu trên. Không tạo, không sửa file `.meta`. Không sửa `.cs`, prefab, `catalog.json`.
- Không dùng tên, nhân vật hay hình ảnh của game khác. Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-thi-tran-hai-cong-trinh.png`: `Town.jpg` thu về 900×1370 có vẽ hai hộp bao đọc từ `layout.txt` (khung đỏ mảnh).
2. Ghi tiếp vào nhật ký `NHAT_KY_2026-12-04_HINH_ANH_UI_UX.md` ở gốc repo.
3. Trả lời: kích thước ảnh nguồn và ảnh giao, có phải kéo giãn không, hai dòng trong `layout.txt`, chỗ nào chưa đạt.
