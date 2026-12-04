# 04/12/2026 — Thẻ cường hoá giữa các đợt quái

Người dùng muốn game hấp dẫn hơn nhiều. Sau khi đọc lại các nhật ký gameplay, `Battle*.cs` và `catalog.json`, kết luận là trận đấu tự chơi và 300 ải là cùng một trận với hệ số khác nhau. Việc đầu tiên được chọn: **mỗi ải có ba đợt, trước đợt 2 và đợt 3 người chơi chọn 1 trong 3 thẻ cường hoá** có tác dụng tới hết trận. Chưa commit (người dùng tự push). Máy không có Unity: mới qua TypeCheck (0 lỗi mới, 10 lỗi Editor đã biết), bộ chụp ngoài và mô phỏng JS. **Chưa chạy trong Unity.**

## Luật

- Ba "đợt" chính là ba nhóm `bursts` đã có của mỗi ải; dữ liệu ải không đổi cấu trúc. Ngay trước khi con quái đầu tiên của nhóm 2 và nhóm 3 ra, trận dừng (`Battle.Choosing`), hiện ba thẻ. Không có nút bỏ qua.
- Chỉ có ở chiến dịch. Đấu trường và Thử thách trăng không có thẻ (`Battle.cardsEnabled`).
- Mỗi thẻ chỉ nhận một lần mỗi trận. Thẻ chỉ được đưa ra khi có tác dụng thật: "Phòng không" chỉ ra ở ải có quái bay, "Thợ săn" ở ải có trùm hoặc quái giáp, "Sửa chữa khẩn" khi pháo đài dưới 80% máu (dưới 45% thì dễ ra hơn nhiều), "Hồi chiêu nhanh" khi có lắp kỹ năng.
- Tỉ lệ ra theo độ hiếm: Thường 6, Hiếm 3,5, Huyền thoại 1,6 (trọng số).

| Độ hiếm | Thẻ | Tác dụng |
| --- | --- | --- |
| Thường | Thuốc súng | Cả đội +15% sát thương |
| Thường | Nạp đạn nhanh | Cả đội bắn nhanh hơn 15% |
| Thường | Pháo quá tải | Pháo trên các tầng +30% sát thương |
| Thường | Bộ binh tinh nhuệ | Mèo bộ binh +30% sát thương |
| Thường | Giáp gia cố | Pháo đài nhận ít hơn 18% sát thương |
| Thường | Lõi năng lượng | +150 năng lượng ngay, hồi năng lượng nhanh hơn 40% |
| Thường | Sửa chữa khẩn | Hồi ngay 25% máu pháo đài |
| Hiếm | Thuốc nổ mạnh | Vùng nổ rộng hơn 40%, đạn nổ +10% |
| Hiếm | Đạn lửa | Đạn bắn trúng làm quái cháy 3 giây |
| Hiếm | Đạn băng | Đạn bắn trúng làm quái chậm 0,8 giây |
| Hiếm | Thợ săn | +35% lên trùm và quái có giáp |
| Hiếm | Phòng không | +50% lên quái bay |
| Hiếm | Hồi chiêu nhanh | Kỹ năng hồi nhanh hơn 30% |
| Hiếm | Tiền thưởng | Xu rơi gấp đôi, tự bay về pháo đài |
| Hiếm | Chiến lợi phẩm | Mỗi quái bị hạ hồi 0,5% máu pháo đài |
| Huyền thoại | Chí mạng | Mỗi phát bắn 20% gây gấp đôi (số sát thương cam, to) |
| Huyền thoại | Bắn kép | Mỗi phát bắn 25% bắn thêm ngay một phát |
| Huyền thoại | Kết liễu | Quái thường dưới 12% máu bị hạ ngay (trừ con đang giữ để bắt) |
| Huyền thoại | Cuồng nộ | Càng mất máu càng mạnh, tối đa +50% sát thương |

Đạn lửa / Đạn băng không áp cho tia, bắn tỉa và sét (các loại này không đi qua va chạm của viên đạn).

## File

| File | Nội dung |
| --- | --- |
| `Scripts/Battle.Cards.cs` (mới) | Danh sách thẻ, điều kiện và trọng số ra thẻ, `OfferCards`, `PickCard`, `ApplyCard`, `Phase` / `PhaseCount` |
| `Scripts/Battle.cs` | `StepCore` đứng yên khi đang chọn; `UpdateWave` gọi `OfferCards` trước nhóm quái 2 và 3; tốc bắn và "Bắn kép" |
| `Scripts/Battle.Weapons.cs` | `Damage`: hệ số thẻ, chí mạng, kết liễu, xu gấp đôi, hồi máu khi hạ quái |
| `Scripts/Battle.Enemies.cs` | `HurtPlayer`: Giáp gia cố |
| `Scripts/BattleScreens.Cards.cs` (mới) | Màn chọn thẻ (`CardPopup`), dòng "ĐỢT n/3" và ô các thẻ đã chọn trên HUD |
| `Scripts/CatTanksGame.cs` | Vẽ màn chọn thẻ, khoá HUD khi đang chọn, phím 1–3 chọn thẻ |
| `Scripts/HubScreens.cs` | View `cards` tạo lúc chạy (chưa có trong prefab) |
| `Editor/ProjectSetup.cs` | Bài mô phỏng Validate Port tự nhận thẻ đầu, không thì trận đứng mãi |
| `Tools/BalanceSim/battle.js`, `gen300.js`, `journey.js` | Bản sao luật thẻ cho mô phỏng (`flags.cards`, tắt bằng `CARDS=0`); máy chọn ngẫu nhiên 1 trong 3 |

Bộ chụp ngoài repo (`Desktop\xem trc\Man-doc-thu\_cong-cu-chup`): `Fight()` tự nhận thẻ đầu; thêm kịch bản 32 (màn chọn thẻ) và 33 (trận sau khi chọn hai thẻ). Ảnh: `Desktop\xem trc\The-cuong-hoa-04-12`.

## Ảnh (giao Codex)

Bản giao: [2026-12-04_GIAO_VIEC_CODEX_THE_CUONG_HOA.md](2026-12-04_GIAO_VIEC_CODEX_THE_CUONG_HOA.md) — 3 khung thẻ 552×1120 và 19 hình thẻ 384×384 trong `Resources/Art/Interface/Cards`. Chạy bằng `codex-work exec` (hàm trong `$PROFILE`, dùng `CODEX_HOME=~\.codex-company`). Thiếu ảnh nào thì code dùng icon kỹ năng và khung nút kỹ năng có sẵn. Codex đã giao đủ 22 ảnh (bảng xem: `Captures/Codex/2026-12-04-the-cuong-hoa.png`); Claude viết `.meta` và canh lại chữ theo khung.

## Cân lại độ khó

Thẻ làm đội mạnh lên, nên chạy lại `gen300.js --write` với thẻ bật (máy chọn ngẫu nhiên). `catalog.json` chỉ đổi `enemyHpMult` / `enemyAtkMult` / `bossHpMult` của 300 ải: quái mạnh hơn 6–19% tuỳ ải (ải 1: +11%, ải 50: +6%, ải 200: +18%, ải 300: +17%). Thưởng và lực chiến đề nghị giữ nguyên.

`journey.js` (2,5 giờ/ngày, 2 lần nhận treo máy):

| Dữ liệu | Ải sau ngày 1 / 2 / 3 | Xong 300 ải | Trận thua |
| --- | --- | --- | --- |
| Trước khi có thẻ (`CARDS=0`, độ khó cũ) | 93 / 181 / 267 | ngày 4 | 2 |
| Có thẻ, độ khó cũ | 102 / 197 / 289 | ngày 4 | 0 |
| Có thẻ, độ khó tính lại (3 lượt) | ~94 / ~178 / ~260 | ngày 4 | 6–7 |

Chơi 2 giờ/ngày xong ngày 5 (cả 3 lượt), 3 giờ/ngày xong ngày 4, mỗi ngày thua 1–11 trận. Người chơi chọn thẻ có tính toán sẽ nhỉnh hơn máy chọn ngẫu nhiên.

## Cần xem trong Unity

1. Trận dừng đúng lúc đợt 2 và đợt 3 sắp ra; chạm thẻ thì đánh tiếp; phím 1–3; Tạm dừng khi đang chọn thẻ.
2. View `cards` được tạo lúc chạy (không có trong `CatTanksUI.prefab`) — bộ chụp ngoài chạy được, Unity thật chưa thử.
3. Trận đầu của tân thủ: màn chọn thẻ hiện ở khoảng giây 14, xem có chồng lên lời mèo trợ lý không.
4. Cảm giác từng thẻ, nhất là Đạn băng (chậm gần như liên tục với súng bắn nhanh), Bắn kép và Kết liễu.
5. Chạy Validate Port (bài mô phỏng giờ tự nhận thẻ).

## Việc tiếp theo đã đề xuất (chưa làm)

Đợt có chủ đề và phản khắc hiện trước trận; đòn có báo trước để né được; trùm riêng từng vùng có ba pha; sao có lưu và có thưởng; nội dung sau ải 300.
