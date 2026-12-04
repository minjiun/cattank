# 04/12/2026 — Giao việc cho Codex: ảnh màn Gọi đồng đội và Bản đồ chiến dịch

Người giao: Claude, theo quyết định của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank` (nhánh `main`), không commit.

## Bối cảnh

Game màn dọc 900×1600. Hai màn đang nhạt nhất và sẽ được làm lại:

- **Gọi đồng đội** (gacha): hiện chỉ có ba hình mèo trên nền tím phẳng. Bản mới là một sân có cổng phép; khi gọi, cổng xoáy, loé sáng theo độ hiếm, mèo nhảy ra.
- **Bản đồ chiến dịch**: hiện là các ô vuông trên nền phẳng. Bản mới có 10 tấm bản đồ vùng, code vẽ đường đi uốn lượn, các mốc ải và một chú mèo đánh dấu ải hiện tại lên trên.

Xem để nắm phong cách (nét viền đậm gần đen, màu bão hoà, bóng hoạt hoạ 2D phẳng, dễ thương):

- `C:\Users\trieu\Desktop\xem trc\Man-doc-toan-bo\09-thanh-meo.png` — thẻ "Gọi đồng đội" có cổng phép tím: cổng mới phải cùng họ với cổng này.
- `C:\Users\trieu\Desktop\xem trc\Man-doc-toan-bo\17-goi-dong-doi.png` và `02-ban-do-chien-dich.png` — hiện trạng hai màn.
- `Assets/CatTanks/Resources/Art/StagePreviews/stage-01.jpg` … `stage-20.jpg` — 20 nền trận; bản đồ vùng phải gợi đúng cảnh của các nền này.
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/` — bộ icon chuẩn của game (nét, màu, bóng).
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/Commander.png` — mèo chỉ huy cam; mèo đánh dấu trên bản đồ là nhân vật này.

## Ảnh cần giao

Đúng tên file, vì code gọi theo tên. Thư mục mới: `Assets/CatTanks/Resources/Art/Interface/Summon/` và `Assets/CatTanks/Resources/Art/Interface/Map/`.

### A. Gọi đồng đội — thư mục `Summon/`

| File | Kích thước giao | Hiển thị | Nội dung |
| --- | ---: | ---: | --- |
| `Stage.jpg` | 1302×1320, JPG chất lượng ~88, không alpha | 868×880 | Sân đá ban đêm của thành mèo với một **cổng vòm đá lớn** ở giữa phía trên (cùng kiểu cổng trong thẻ Gọi đồng đội: vòm đá xám tím, dấu chân mèo ở đỉnh vòm). **Lòng cổng để tối** (tím than gần đen, hơi có sao), vì xoáy phép là ảnh riêng đặt lên. Tâm lòng cổng ở khoảng (50%, 36%) tính từ góc trên trái, đường kính lòng cổng khoảng 46% chiều rộng ảnh. Phần 35% dưới là mặt sân lát đá trống, phẳng, sáng hơn một chút (mèo sẽ nhảy xuống đây). Hai bên có thể có cờ dấu chân, đèn lồng, thùng gỗ, nhưng không che lòng cổng và không chiếm mặt sân. Không có nhân vật, không có chữ. |
| `Swirl.png` | 512×512, nền trong suốt | ~400×400, code xoay liên tục | Xoáy phép hình tròn nhìn chính diện: tím – hồng – xanh ngọc – lõi trắng, các dải xoắn về tâm. Phải gần đối xứng tròn để xoay không thấy lệch tâm. Mép ngoài mờ dần về trong suốt, không có viền cứng. |
| `Glow.png` | 512×512, nền trong suốt | tới 900×900, code đổi màu | Quầng sáng tròn mềm, **trắng thuần**, đậm nhất ở tâm và mờ dần đều ra mép (alpha 0 ở mép). Không có hoạ tiết. Code nhân màu vàng/xanh/trắng theo độ hiếm. |
| `Rays.png` | 512×512, nền trong suốt | ~700×700, code xoay chậm | Chùm tia sáng kiểu hoạt hoạ toả từ tâm (12–16 tia hình nêm xen kẽ dài ngắn), **trắng thuần**, alpha giảm dần ra mép. Tâm ảnh là tâm chùm tia. |

Sau khi có `Stage.jpg`, **đo lại** tâm và đường kính lòng cổng trên ảnh đã giao (toạ độ pixel trong khung 1302×1320) và ghi vào `Assets/CatTanks/Resources/Art/Interface/Summon/layout.txt` theo đúng một dòng: `portal cx=<x> cy=<y> d=<đường kính>`. Code dùng số này để đặt xoáy.

### B. Bản đồ chiến dịch — thư mục `Map/`

**10 tấm bản đồ vùng.** `region-01.jpg` … `region-10.jpg`, mỗi tấm 1242×990, JPG chất lượng ~88, không alpha; hiển thị 828×660.

Vùng `k` gom hai nền trận `stage-(2k-1)` và `stage-(2k)` (vùng 1 = nền 01 + 02, vùng 2 = nền 03 + 04, … vùng 10 = nền 19 + 20). Mở hai ảnh nền tương ứng trong `StagePreviews` rồi vẽ một **bản đồ phiêu lưu nhìn từ trên xuống chếch** (kiểu bản đồ thế giới trong game) của vùng đất đó: địa hình, cây cỏ, công trình, màu trời và bảng màu lấy theo hai nền; nửa trái nghiêng về nền lẻ, nửa phải nghiêng về nền chẵn, chuyển tiếp mềm.

Yêu cầu chung cho cả 10 tấm:

- **Không vẽ đường đi, mốc, cờ, chữ, số, khung viền, la bàn.** Code tự vẽ đường uốn lượn và các mốc ải lên trên.
- Chi tiết nổi bật (núi, lâu đài, cây lớn, hồ) dồn ra **bốn mép và bốn góc**; dải giữa rộng khoảng 60% ảnh để thoáng, ít chi tiết, ít tương phản, vì đường đi và 5 mốc ải sẽ nằm ở đó, chạy dích dắc từ góc dưới trái lên góc trên phải.
- Độ sáng trung bình–tối, bão hoà vừa phải, để mốc ải vàng và chữ trắng nổi lên trên. Không có vùng trắng loá.
- Mười tấm phải khác nhau rõ khi nhìn lướt (bảng màu và địa hình), nhưng cùng một nét vẽ.

**Mốc ải và chi tiết đường đi** (PNG nền trong suốt):

| File | Kích thước | Hiển thị | Nội dung |
| --- | ---: | ---: | --- |
| `NodeOpen.png` | 256×256 | 120×120 | Bệ đá tròn nhìn chếch từ trên (hình đĩa dày có cạnh bên), mặt **vàng sáng**, viền đậm, có vòng sáng mảnh quanh mép. Giữa mặt bệ để trống phẳng cho code vẽ số ải. |
| `NodeDone.png` | 256×256 | 104×104 | Cùng bệ đó, mặt **xanh lá ngọc**, cắm một lá cờ nhỏ dấu chân ở mép sau; giữa mặt vẫn trống cho số. |
| `NodeLocked.png` | 256×256 | 104×104 | Cùng bệ đó, mặt **xám tím tối**, phủ sương nhẹ; giữa mặt trống cho số. Không vẽ ổ khoá (code đặt icon khoá riêng). |
| `NodeBoss.png` | 256×256 | 150×150 | Bệ lớn hơn và dữ hơn: mặt **đỏ thẫm**, hai sừng cong hoặc gai đá nhô ở hai bên, viền vàng; giữa mặt trống cho số. |
| `PathStep.png` | 96×96 | 26×26, code nhân màu | Một phiến đá lát tròn dẹt có in dấu chân mèo, màu **kem rất sáng gần trắng** (để code nhân màu vàng khi đã qua, xám khi chưa), viền đậm. |
| `CatMarker.png` | 256×300 | 86×100 | Ghim bản đồ hình giọt nước màu vàng cam, viền đậm, mũi nhọn chĩa xuống ở **đáy giữa** ảnh; trong ghim là mặt mèo chỉ huy cam đeo kính phi công (nhân vật trong `Commander.png`), vui vẻ. |

Bốn bệ phải cùng một phối cảnh, cùng kích thước đĩa (trừ bệ trùm to hơn), đọc được ở cỡ hiển thị. Thu nhỏ về đúng cỡ đó để kiểm.

## Giới hạn

- Chỉ **thêm file mới** trong hai thư mục `Summon/`, `Map/` nói trên, và ảnh nguồn (bản gốc cỡ lớn từ công cụ tạo ảnh) trong `ArtSource/Summon/`, `ArtSource/Map/`.
- Không sửa, không ghi đè ảnh nào đang có. Không sửa file `.cs`, prefab, `catalog.json`. **Không tạo file `.meta`** (Claude tự viết).
- Không dùng tên, nhân vật hay hình ảnh của game khác.
- Không commit, không push.

## Khi xong

1. Ghép một bảng xem chung (mọi ảnh mới, PNG trong suốt đặt trên cả nền tối lẫn nền sáng; mốc ải và ghim mèo đặt thử lên một tấm bản đồ ở đúng cỡ hiển thị), lưu `Captures/Codex/2026-12-04-goi-meo-ban-do.png`.
2. Ghi nhật ký vào `NHAT_KY_2026-12-04_HINH_ANH_UI_UX.md` ở gốc repo (nhật ký của Codex, không ghi vào `NHAT_KY_CLAUDE`).
3. Trả lời bằng danh sách file đã tạo, kích thước từng file, số đo trong `layout.txt`, và ảnh nào bạn thấy chưa đạt hoặc đã phải làm khác yêu cầu.

Thứ tự ưu tiên nếu thiếu thời gian: `Stage.jpg`, `Swirl.png`, `Glow.png`, `Rays.png`, 4 bệ + `PathStep.png` + `CatMarker.png`, rồi 10 bản đồ vùng theo thứ tự 01 → 10.
