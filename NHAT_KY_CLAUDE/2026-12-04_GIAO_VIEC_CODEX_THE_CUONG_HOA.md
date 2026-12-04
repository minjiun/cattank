# 04/12/2026 — Giao việc cho Codex (đợt 5): bộ ảnh thẻ cường hoá trong trận

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank` (nhánh `main`), không commit.

## Bối cảnh

Trận đấu vừa có cơ chế mới: mỗi ải chia ba đợt quái; trước đợt 2 và đợt 3 trận dừng lại, màn hình tối đi và hiện **ba thẻ cường hoá xếp ngang** để người chơi chọn một (luật: `Assets/CatTanks/Scripts/Battle.Cards.cs`, màn chọn: `BattleScreens.Cards.cs`). Hiện thẻ đang dùng tạm icon kỹ năng và khung nút kỹ năng. Cần khung thẻ và hình riêng cho từng thẻ để khoảnh khắc chọn thẻ trông "đã" như rút được bài quý.

## Xem trước khi vẽ

- `C:\Users\trieu\Desktop\xem trc\Man-doc-04-12\04-tran-dau.png` — màn trận hiện tại (màn dọc 900×1600).
- `Assets/CatTanks/Resources/Art/Interface/Battle/SkillGold.png`, `SkillViolet.png`, `SkillBlue.png` — khung nút kỹ năng: chuẩn màu và độ dày viền của HUD trận.
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/*.png` — chuẩn nét của icon trong game: viền đậm gần đen, màu bão hoà, bóng phẳng 2D, một điểm sáng trắng.
- `Assets/CatTanks/Resources/Art/Interface/Summon/` — sân cổng phép và quầng sáng theo độ hiếm (đợt trước): dùng lại cảm giác màu của ba độ hiếm.

Phong cách: đúng nét các đợt trước (hoạt hình 2D, viền đậm, màu bão hoà, mèo tròn dễ thương). Không dùng tên, nhân vật hay hình ảnh của game khác. **Không vẽ chữ, số** trong bất kỳ ảnh nào.

## A. Ba khung thẻ

Thư mục: `Assets/CatTanks/Resources/Art/Interface/Cards/` (tạo mới). PNG nền trong suốt, **552×1120** (hiển thị 276×560, không cắt 9 lát, không kéo giãn).

| File | Độ hiếm | Màu chủ đạo |
| --- | --- | --- |
| `Frame-common.png` | Thường | Thép xanh lam, viền bạc xanh `#9fe0ff` |
| `Frame-rare.png` | Hiếm | Tím hoàng gia, viền tím sáng `#c9a2ff`, vài tinh thể nhỏ ở góc |
| `Frame-epic.png` | Huyền thoại | Vàng kim `#ffd25e`, viền rực hơn, tai mèo nhỏ và vương miện ở đỉnh, tia sáng mảnh sau huy hiệu |

Bố cục giống hệt nhau ở cả ba khung (code vẽ chữ và hình đè lên, tính theo chiều cao 1120 px):

- **0–8% (0–90 px):** dải ruy băng ngang trên cùng, nền đậm trơn — code viết tên độ hiếm vào đây.
- **11–43% (125–480 px):** hốc tròn/huy hiệu tối ở giữa, đường kính khoảng 360 px, tâm ở (276, 302) — code đặt hình thẻ 340×340 px vào đây. Trong hốc là nền tối trơn có quầng sáng nhẹ theo màu độ hiếm, không vẽ vật gì.
- **44–54% (495–605 px):** băng tên ngang, nền đậm hơn thân thẻ — code viết tên thẻ.
- **55–84% (615–940 px):** thân thẻ: mảng tối trơn, gần phẳng (xanh tím than `#1b1340` pha màu độ hiếm), không hoạ tiết rối — code viết 3–4 dòng mô tả màu trắng ở đây, phải đọc rõ.
- **87–97% (975–1085 px):** tấm nút bầu dục ở đáy, sáng hơn thân thẻ — code viết "CHỌN".
- Bo góc khoảng 44 px. Viền ngoài dày 12–16 px. Ngoài viền là trong suốt, không đổ bóng lan ra ngoài quá 8 px.

Ba khung đặt cạnh nhau phải phân biệt được ngay bằng màu và độ lộng lẫy tăng dần, nhưng cùng một bộ.

## B. 19 hình thẻ

Cùng thư mục `Interface/Cards/`. PNG nền trong suốt, **384×384**, vật chính chiếm khoảng 80% khung, canh giữa, đọc được khi thu còn 44×44 (cũng dùng làm ô nhỏ trên HUD). Tên file đúng như bảng (chữ thường).

| File | Thẻ | Tác dụng | Hình gợi ý |
| --- | --- | --- | --- |
| `power.png` | Thuốc súng | Cả đội +15% sát thương | Thùng thuốc súng đỏ có dấu chân mèo, ngòi đang cháy |
| `rapid.png` | Nạp đạn nhanh | Bắn nhanh hơn 15% | Băng đạn vàng với ba vệt tốc độ |
| `tower.png` | Pháo quá tải | Pháo trên tầng +30% | Nòng pháo đỏ nóng rực, toé tia lửa điện |
| `squad.png` | Bộ binh tinh nhuệ | Mèo bộ binh +30% | Mũ sắt mèo lính có tai, hai khẩu súng bắt chéo phía sau |
| `armor.png` | Giáp gia cố | Nhận ít hơn 18% sát thương | Tấm khiên thép tán đinh, hình mặt mèo dập nổi |
| `energy.png` | Lõi năng lượng | +150 năng lượng, hồi nhanh hơn | Lõi pin tinh thể vàng phát sáng, tia sét nhỏ |
| `repair.png` | Sửa chữa khẩn | Hồi 25% máu pháo đài | Cờ lê và búa bắt chéo, dấu cộng xanh lá |
| `blast.png` | Thuốc nổ mạnh | Vùng nổ rộng hơn | Bó thuốc nổ ba thỏi với vụ nổ cam phía sau |
| `fire.png` | Đạn lửa | Đạn làm quái cháy | Viên đạn bọc lửa cam đỏ |
| `frost.png` | Đạn băng | Đạn làm quái chậm | Viên đạn băng xanh lam với bông tuyết |
| `hunter.png` | Thợ săn | +35% lên trùm và quái giáp | Ống ngắm đỏ khoá vào một cái sọ thú có sừng |
| `antiair.png` | Phòng không | +50% lên quái bay | Tên lửa nhỏ bay lên, đôi cánh trong vòng ngắm |
| `haste.png` | Hồi chiêu nhanh | Kỹ năng hồi nhanh hơn 30% | Đồng hồ cát tím với mũi tên xoay vòng |
| `bounty.png` | Tiền thưởng | Xu gấp đôi, tự bay về | Túi xu vàng có dấu chân mèo, vài đồng xu bay ra |
| `lifesteal.png` | Chiến lợi phẩm | Hạ quái hồi máu | Trái tim xanh lá ôm trong móng vuốt mèo |
| `crit.png` | Chí mạng | 20% gây gấp đôi | Vết cào ba móng rực cam trên nền sao nổ |
| `echo.png` | Bắn kép | 25% bắn thêm một phát | Hai viên đạn vàng bay song song, vệt sáng kép |
| `execute.png` | Kết liễu | Quái dưới 12% máu bị hạ ngay | Lưỡi rìu/dao phay sáng loáng chém xuống, tia chớp trắng (không máu me) |
| `fury.png` | Cuồng nộ | Càng mất máu càng mạnh | Mặt mèo giận dữ mắt rực lửa đỏ, quầng lửa quanh đầu |

Màu nền của từng hình không cần theo độ hiếm (khung đã lo việc đó); mỗi hình nên có một màu chủ đạo riêng để ba thẻ cạnh nhau không lẫn.

## Giới hạn

- Chỉ thêm file trong `Assets/CatTanks/Resources/Art/Interface/Cards/`; ảnh nguồn cỡ lớn (nếu có) lưu `ArtSource/Cards/`. Không tạo `.meta` (Claude viết). Không sửa `.cs`, prefab, `catalog.json`, không đụng ảnh khác.
- Nền phải trong suốt thật (alpha), không còn viền trắng hay ô caro. Chạy `Tools/ArtClean` nếu cần làm sạch viền.
- Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-the-cuong-hoa.png`: ba khung cạnh nhau trên nền tối `#0a0d18`, mỗi khung đặt thử một hình thẻ vào hốc; bên dưới là lưới 19 hình ở cỡ 128 và một hàng ở cỡ 44.
2. Ghi thêm một mục vào cuối `NHAT_KY_2026-12-04_HINH_ANH_UI_UX.md` ở gốc repo (không xoá gì của phiên khác).
3. Trả lời: danh sách file đã giao kèm kích thước, hình nào chưa đạt hoặc phải vẽ lại.
