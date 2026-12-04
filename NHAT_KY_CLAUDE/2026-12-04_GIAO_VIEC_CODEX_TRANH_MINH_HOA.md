# 04/12/2026 — Giao việc cho Codex (đợt 2): tranh minh hoạ cho các màn còn "khô"

Người giao: Claude, theo quyết định của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank` (nhánh `main`), không commit.

## Bối cảnh

Game màn dọc 900×1600. Người dùng muốn giao diện sinh động hơn bằng **tranh minh hoạ có cảnh, có nhân vật** — như thẻ Thành mèo và hai màn Thắng/Thua hiện có — thay cho các bảng màu phẳng chỉ có chữ và icon. Đợt 1 (cổng gọi mèo, bản đồ vùng) đã xong và đạt; đợt này làm tiếp cùng nét vẽ đó.

Xem để nắm phong cách và hiện trạng (ảnh chụp mới nhất, sau khi sửa bố cục):

- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\` — toàn bộ màn hình hiện tại. Đặc biệt: `09-thanh-meo.png`, `19-dau-truong.png`, `18-tiep-te.png`, `15-quai-thu.png`, `20-ruong-afk.png`, `23-tam-dung.png`, `17-goi-dong-doi.png` (chuẩn chất lượng của đợt 1).
- `Assets/CatTanks/Resources/Art/Interface/Cats/TownHubArtwork.png` — ba thẻ Thành mèo hiện có: nét viền đậm gần đen, màu bão hoà, bóng phẳng 2D, mèo tròn dễ thương. **Đây là chuẩn nét vẽ.**
- `Assets/CatTanks/Resources/Art/Interface/Summon/Stage.jpg` — sân cổng phép đợt 1; công trình "Gọi đồng đội" trong ảnh thị trấn phải là cổng này.
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/Commander.png` — mèo chỉ huy cam đeo kính phi công (nhân vật chính).
- `Assets/CatTanks/Resources/Art/Monsters/` (hoặc thư mục quái tương ứng trong `Resources/Art`) — các loài quái: kiến đỏ, sói xám, ong, bọ sừng đỏ, lợn rừng, nhện, bọ ngựa, gấu.

## Ảnh cần giao

Đúng tên file, vì code gọi theo tên (thiếu file nào thì code tự dùng hình cũ). Thư mục mới: `Assets/CatTanks/Resources/Art/Interface/Town/`, `.../Interface/Banners/`, `.../Interface/Help/`.

### A. Thành mèo — `Town/Town.jpg` (quan trọng nhất)

1350×2055, JPG chất lượng ~88, không alpha; hiển thị 900×1370, phủ kín vùng giữa thanh tiêu đề và thanh điều hướng.

Một **thị trấn mèo ban đêm nhìn chếch từ trên xuống** (kiểu màn thị trấn của game idle), cùng bảng màu tím – xanh đêm với sân cổng phép. Ba công trình lớn, mỗi cái là một nút bấm, nối nhau bằng một con đường lát đá uốn lượn:

| Công trình | Vị trí hộp bao trong ảnh 1350×2055 (xấp xỉ) | Nội dung |
| --- | --- | --- |
| Gọi đồng đội | x 80–700, y 140–780 (trên, lệch trái) | Cổng vòm đá tím có xoáy phép sáng bên trong (giống `Summon/Stage.jpg`), đặt trên bệ bậc thang; một hai chú mèo đứng ngó. |
| Tiếp tế | x 680–1280, y 750–1310 (giữa, lệch phải) | Quầy hàng/nhà kho có mái bạt sọc, thùng gỗ dấu chân, rương vàng mở đầy ngọc, một chú mèo bán hàng đeo kính phi công vẫy tay. |
| Đấu trường | x 110–890, y 1320–1900 (dưới, lệch trái) | Đấu trường tròn kiểu colosseum nhỏ có cờ đỏ, đuốc lửa, cúp vàng trên cổng; bóng một con quái lấp ló sau tường. |

Yêu cầu:

- Ba công trình phải **to, tách bạch, nhận ra ngay** khi nhìn lướt; phần còn lại (nhà nhỏ, cây, đèn lồng, tường thành, vài chú mèo đi dạo) chỉ là nền, tương phản thấp hơn.
- **Ngay dưới chân mỗi công trình để một dải mặt đất trống** cao khoảng 170 px ảnh và rộng khoảng 560 px ảnh, ít chi tiết: code đặt bảng tên và dòng trạng thái ở đó. Không vẽ chữ, bảng tên, khung nút.
- 60 px ảnh trên cùng và dưới cùng không đặt chi tiết quan trọng.
- Sau khi vẽ xong, **đo lại hộp bao thật** của từng công trình trên ảnh đã giao và ghi vào `Town/layout.txt`, đúng ba dòng, đơn vị là pixel trong khung 1350×2055:

```
summon x=<trái> y=<trên> w=<rộng> h=<cao>
shop x=<trái> y=<trên> w=<rộng> h=<cao>
arena x=<trái> y=<trên> w=<rộng> h=<cao>
```

Hộp bao chỉ tính phần công trình, không tính dải đất để bảng tên. Ba hộp không được chồng nhau, và đáy hộp cộng 170 px không vượt quá 2055.

### B. Tranh nền cho các bảng — thư mục `Banners/`

Tất cả là JPG chất lượng ~88, không alpha, không chữ. Chữ trắng và nút sẽ đè lên, nên mỗi tấm có ghi **vùng phải giữ tối và ít chi tiết**.

| File | Kích thước giao | Hiển thị | Nội dung |
| --- | ---: | ---: | --- |
| `Arena.jpg` | 1284×483 | 856×322 | Bên trong đấu trường ban đêm: khán đài mèo cổ vũ mờ ở xa, cờ đỏ, hai chùm đèn rọi chéo. Mặt cát ở dưới. **Hai phần ba bên phải và nửa dưới** tối, ít chi tiết (tên chỉ huy, điểm, một dòng chữ nằm ở đó; mèo chỉ huy do code đặt ở góc trên trái, đừng vẽ nhân vật chính). |
| `Shop.jpg` | 1302×156 | 868×104 | Dải ngang rất dẹt: mặt quầy gỗ và kệ hàng của trạm tiếp tế. **Một phần ba bên phải**: một chú mèo bán hàng ló đầu sau quầy cạnh rương ngọc và chồng xu. **Hai phần ba bên trái** tối, gần như chỉ là vân gỗ/kệ mờ (tiêu đề "Trạm tiếp tế" nằm ở đó). |
| `Monsters.jpg` | 1290×252 | 860×168 | Dải ngang: bên trong hang quái ấm cúng, đèn lồng, ổ rơm, khúc xương. **Mép phải** có hai ba con quái nhỏ (kiến đỏ, ong, sói con) nằm ngủ hoặc ngó ra, dáng thân thiện. **Ba phần tư bên trái** tối và trống (tiêu đề và hai nút nằm ở đó). |
| `Afk.jpg` | 1182×387 | 788×258 | Cảnh đêm cạnh pháo đài xe tăng vàng: lửa trại ở giữa, ba chú mèo ngủ gật quanh lửa (một chú đội mũ lính), **một rương kho báu xanh viền vàng có đồng hồ** đặt chính giữa phía trước, xu vàng rơi vãi. Ấm, yên bình. Cả tấm đều được nhìn rõ (không có chữ đè lên). |
| `Pause.png` | 456×456, **PNG nền trong suốt** | 228×228 | Một chú mèo cam ngồi trên thùng đạn, ôm cốc trà bốc khói, mắt nhắm lim dim. Viền đậm, không nền, không bóng đổ ngoài nhân vật. |

### C. Cửa sổ giải thích — thư mục `Help/`

| File | Kích thước giao | Hiển thị | Nội dung |
| --- | ---: | ---: | --- |
| `Guide.png` | 420×420, **PNG nền trong suốt** | 140×140 | "Mèo giáo sư": mèo xám đeo kính tròn, đội mũ lính, một tay cầm que chỉ, vẻ vui vẻ giảng giải. Bán thân, nhìn sang phải. Phải đọc được ở cỡ 140 px. |
| `Capture.jpg` | 1140×360, JPG | 760×240 | **Truyện tranh ba khung ngang bằng nhau** (mỗi khung 380×360, ngăn bằng vạch tối 6 px), không chữ, không số: (1) một con sói quái bị **vòng ngắm vàng** khoá mục tiêu; (2) con sói đó **choáng, sao quay trên đầu**, thanh máu đỏ gần cạn phía trên; (3) một **lồng gỗ dấu chân** bay tới chụp lấy nó, tia sáng toả ra. Nền mỗi khung một màu phẳng tối khác nhau nhẹ. |

## Giới hạn

- Chỉ **thêm file mới** trong ba thư mục nói trên, và ảnh nguồn cỡ lớn trong `ArtSource/Town/`, `ArtSource/Banners/`, `ArtSource/Help/`.
- Không sửa, không ghi đè ảnh nào đang có. Không sửa file `.cs`, prefab, `catalog.json`. **Không tạo file `.meta`** (Claude tự viết).
- Không dùng tên, nhân vật hay hình ảnh của game khác. Không vẽ chữ hay số vào ảnh.
- Không commit, không push.

## Khi xong

1. Ghép một bảng xem chung: `Town.jpg` thu về 900×1370 có vẽ ba hộp bao đọc từ `layout.txt` (khung đỏ mảnh) để kiểm số đo; các tấm còn lại ở đúng cỡ hiển thị, hai PNG đặt trên cả nền tối lẫn nền sáng. Lưu `Captures/Codex/2026-12-04-tranh-minh-hoa.png`.
2. Ghi tiếp vào nhật ký `NHAT_KY_2026-12-04_HINH_ANH_UI_UX.md` ở gốc repo (không ghi vào `NHAT_KY_CLAUDE`).
3. Trả lời bằng danh sách file đã tạo, kích thước từng file, ba dòng trong `layout.txt`, và ảnh nào bạn thấy chưa đạt hoặc đã phải làm khác yêu cầu.

Thứ tự ưu tiên nếu thiếu thời gian: `Town.jpg` + `layout.txt`, `Afk.jpg`, `Arena.jpg`, `Guide.png`, `Capture.jpg`, `Monsters.jpg`, `Shop.jpg`, `Pause.png`.
