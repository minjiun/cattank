# 04/12/2026 — Đợt quái có chủ đề và đạn pháo né được

Làm tiếp sau [thẻ cường hoá](2026-12-04_THE_CUONG_HOA.md), theo lời người dùng "cứ làm tiếp đi". Chưa commit. Máy không có Unity: mới qua TypeCheck (0 lỗi mới, 10 lỗi Editor đã biết), bộ chụp ngoài và mô phỏng JS. **Chưa chạy trong Unity.**

## 1. Đợt có chủ đề

Trước đây ba nhóm quái của một ải dùng chung một danh sách loài, nên chọn thẻ hay xếp súng không gắn với thứ sắp tới. Giờ mỗi nhóm (`bursts[i]` trong `catalog.json`) có `theme` và `types` riêng:

- Đợt 1 luôn là **Hỗn hợp** (mọi loài của vùng).
- Đợt 2 và đợt 3 mỗi đợt một họ quái, xoay vòng theo số ải để hai ải liền nhau không giống nhau. Ải trùm: đợt 3 là **Trùm** cùng đàn hộ tống hỗn hợp.
- Mỗi đợt chủ đề lấy ba loài mới nhất của họ đó trong vùng. Số con được chỉnh để tổng máu gần bằng đợt hỗn hợp cũ: bầy đàn thì đông và dồn dập, thiết giáp thì ít mà trâu.

| Chủ đề | Loài | Khắc chế (đếm trong đội) |
| --- | --- | --- |
| Bầy đàn | Kiến, Sói, Lợn rừng, Bọ ngựa, Ấu trùng, Hổ kiếm | Nổ lan: súng có `splash` hoặc sét |
| Không kích | Ong, Bướm, Đại bàng sư tử | Chống bay: súng có hệ số `combat.antiAir` > 1 |
| Thiết giáp | Bọ sừng, Gấu, Rùa dung nham, Tê giác, Bọ chúa | Xuyên giáp: bắn tỉa, khoan, tia, độc, tên |
| Pháo kích | Nhện, Bọ cạp, Khỉ băng, Bọ tinh thạch, Hươu | Lá chắn / Mồi nhử đã lắp, và né (mục 2) |

Hiển thị:

- **Chuẩn bị xuất kích:** hàng ba ô "1 · HỖN HỢP / 2 · THIẾT GIÁP / 3 · PHÁO KÍCH", mỗi ô có hình con quái tiêu biểu và dòng khắc chế ("Xuyên giáp ×1" màu xanh, ×0 màu cam). Lưới loài bên dưới thu nhỏ lại, loài của đợt chủ đề đứng trước.
- **Màn chọn thẻ:** "ĐỢT 2/3 SẮP TỚI: THIẾT GIÁP", một câu mô tả và dòng khắc chế. Thẻ Thợ săn / Phòng không giờ xét các đợt còn lại chứ không xét cả ải.
- **HUD trận:** "ĐỢT 2/3 · THIẾT GIÁP"; thông báo "Đợt 2: THIẾT GIÁP!" khi đợt bắt đầu.
- **Súng:** dòng đặc tính ở các bảng chọn (`WeaponTraits`) thêm "chống bay", "xuyên giáp" ở đầu; bảng nâng cấp pháo thêm dòng "Khắc chế: …".

## 2. Đạn pháo của quái né được

Trước đây đạn quái bay thẳng và vùng trúng đi theo pháo đài, nên lùi / tiến không né được gì. Giờ quái **mặt đất đánh xa** (họ Pháo kích, Bọ chúa, trùm) bắn đạn cầu vồng vào chỗ pháo đài đang đứng lúc bắn:

- Bay 2 giây (`BattleTuning.LobFlight`), mặt đất có vòng đỏ báo chỗ rơi, đậm dần và co lại.
- Lúc rơi, thân pháo đài còn đè lên vòng thì trúng (kèm độc / tơ / băng như cũ); đã ra khỏi thì hiện "NÉ!" và nhận 8 năng lượng. `Battle.dodges` đếm số viên né được.
- Pháo đài đi nhanh hơn: 110 → 140 đơn vị/giây. Cần đi khoảng 175 đơn vị để thoát, tức còn khoảng 0,75 giây để phản ứng. Bị tơ nhện làm chậm thì gần như không né kịp.
- Trùm bắn ba viên rải ngang: không né hết được, nhưng tránh được một phần.
- Quái bay vẫn bắn thẳng (phải dùng Lá chắn). Thử thách trăng giữ luật cũ.

Mô phỏng JS không mô phỏng việc né (máy đứng yên, đạn nào cũng trúng), nên người chơi biết né sẽ dễ hơn con số bên dưới.

## 3. Độ khó tính lại

Chạy `gen300.js --write` với đợt chủ đề và thẻ. `catalog.json` đổi `bursts` (thêm `theme`, `types`, đổi `count`, `spacing`), `count` của đợt và ba hệ số máu / công; thưởng và lực chiến đề nghị giữ nguyên. So với bản thẻ cường hoá: ải 1 ×1,19, ải 20 ×0,84, ải 50 ×0,94, ải 100 ×1,06, ải 200 ×1,22, ải 300 ×1,27.

`journey.js`, 3 lượt mỗi mức:

| Chơi mỗi ngày | Ải sau ngày 1 / 2 / 3 | Xong 300 ải | Trận thua (cả hành trình, trung bình) |
| --- | --- | --- | --- |
| 2 giờ | ~83 / ~159 / ~233 | ngày 5 | ~11 |
| 2,5 giờ | ~96 / ~183 / ~263 | ngày 4 | ~15 |
| 3 giờ | ~107 / ~197 / ~284 | ngày 4 (1 lượt ngày 3) | ~25 |

## File

| File | Nội dung |
| --- | --- |
| `Scripts/BattleThemes.cs` (mới) | Tên, mô tả, kiểu khắc chế của từng chủ đề; `Battle.BurstAt`, `CounterCount`, `CounterLine` |
| `Scripts/Catalog.cs` | `Burst.types`, `Burst.theme` |
| `Scripts/Battle.cs` | Sinh quái theo loài của từng nhóm; thông báo đầu đợt; tốc độ pháo đài; `dodges` |
| `Scripts/Battle.Enemies.cs`, `Battle.Weapons.cs` | Đạn cầu vồng của quái (`UpdateLob`) |
| `Scripts/BattleView.cs` | Vòng đỏ báo chỗ rơi |
| `Scripts/BattleTuning.cs` | `LobFlight`, `LobArc`, `LobRadius`, `DodgeEnergy`, `FortressSpeed` |
| `Scripts/BattleScreens.cs`, `BattleScreens.Cards.cs` | Hàng ba đợt ở Chuẩn bị xuất kích; dòng đợt sắp tới ở màn chọn thẻ; HUD |
| `Scripts/Battle.Cards.cs` | Thẻ khắc chế xét các đợt còn lại |
| `Scripts/PopupScreens.Picker.cs`, `BarracksScreens.Sections.cs` | Nhãn khắc chế trên súng |
| `Tools/BalanceSim/gen300.js`, `battle.js` | Sinh đợt chủ đề (`THEMES`, `themedBurst`); mô phỏng sinh quái theo nhóm |

Ảnh chụp: `Desktop\xem trc\The-cuong-hoa-04-12` (`03-chuan-bi-xuat-kich.png`, `32-chon-the-cuong-hoa.png`).

## Cần xem trong Unity

1. Né đạn: camera đi theo pháo đài, vòng đỏ đứng yên trên mặt đất — xem có dễ đọc không, 0,75 giây phản ứng có vừa không, nút ‹ › giữ có mượt không.
2. Đợt Bầy đàn cuối ải ra rất dồn dập (ải 17: 13 con, cách nhau 0,2 giây) — xem có giật khung hình không.
3. Ải 1 của tân thủ kết thúc bằng đợt Không kích 12 ong.
4. Hàng ba ô ở Chuẩn bị xuất kích: chữ có vừa ô ở mọi chủ đề không.
5. Save đang đánh dở không bị ảnh hưởng (trận không lưu giữa chừng); Đấu trường dùng lại đợt của ải nên cũng có chủ đề, không có trùm.

## Còn lại trong danh sách đề xuất

Trùm riêng từng vùng có ba pha; sao có lưu và có thưởng; nội dung sau ải 300.

---

# Bổ sung cùng ngày: sao có lưu và trùm ba pha

Hai mục kế tiếp trong danh sách đề xuất, làm ngay sau phần trên. Cũng chưa commit, chưa chạy trong Unity.

## 4. Sao có lưu, có thưởng

- `Battle.Stars`: thắng là 1 sao, còn từ 35% máu pháo đài là 2, từ 70% là 3 (trước đây chỉ vẽ ở màn Kết quả, không lưu).
- `Profile.stars` lưu kỷ lục sao từng ải chiến dịch. Hồ sơ cũ chưa có trường này: ải đã qua tính 1 sao (`Profile.StarsOf`).
- Mỗi sao **mới đạt** trả ngọc một lần: sao 1 / 2 / 3 = 2 / 3 / 5 ngọc (đủ 3 sao cả 300 ải là 3.000 ngọc, bằng 30 cuộn gọi mèo).
- Màn Kết quả: "Kỷ lục mới: 2 sao · còn 38% máu", hoặc "giữ từ 70% để thêm sao"; ngọc hiện trong lưới phần thưởng.
- Bản đồ: sao dưới mỗi mốc ải đã qua; dải đầu bản đồ thêm "6/15 sao" của chương; ô chi tiết ghi "ĐÃ QUA · 2/3 SAO".

File: `Battle.Rewards.cs`, `Profile.cs`, `BattleScreens.cs`.

## 5. Trùm ba pha

Trước đây 60 ải trùm là một con trùm chỉ bắn ba viên và gọi kiến. Giờ (`Battle.Enemies.BossPhases`, số ở `BattleTuning`):

- **Pha 1 (trên 60% máu):** như cũ, ba viên đạn pháo rải ngang (né được một phần, mục 2).
- **Pha 2 (từ 60%):** gọi ngay 4 Ong sát thủ, thông báo "… gọi bầy ong!".
- **Pha 3 (từ 30%):** "… nổi điên!". Sau 3 giây rồi cứ 7 giây tung **đòn lớn**: năm viên rải rộng 600 đơn vị, bay 2,6 giây, mỗi viên mạnh gấp 1,5; không lùi / tiến thoát hết được nên phải bật Lá chắn hoặc Mồi nhử khi thấy thông báo "Đòn lớn sắp rơi — bật Lá chắn!". Trùm đang choáng hoặc kiệt sức (chờ bắt) thì không ra đòn.
- Thử thách trăng không đổi.

Mô phỏng JS có bản sao (4 ong ở pha 2; pha 3 mỗi 7 giây ba viên trúng). Vẫn chỉ có một hình trùm; trùm riêng từng vùng cần vẽ thêm, chưa làm.

## 6. Độ khó tính lại lần cuối

Chạy lại `gen300.js --write` sau khi thêm pha trùm; so với bản ở mục 3 chỉ ba hệ số máu / công của các ải đổi. `journey.js`, 3 lượt mỗi mức (số này thay bảng ở mục 3):

| Chơi mỗi ngày | Ải sau ngày 1 / 2 / 3 | Xong 300 ải | Trận thua cả hành trình (trung bình) |
| --- | --- | --- | --- |
| 2 giờ | ~83 / ~159 / ~232 | ngày 5 (1 lượt ngày 4) | ~9 |
| 2,5 giờ | ~95 / ~186 / ~269 | ngày 4 | ~14 |
| 3 giờ | ~107 / ~192 / ~278 | ngày 4 | ~31 |

## Cần xem thêm trong Unity

- Trùm pha 3: 2,6 giây báo trước có đủ để bật Lá chắn không; người chưa mở Lá chắn (trước ải 2) không gặp trùm nên không kẹt.
- Màn Kết quả khi nhận ngọc sao cùng 12 phần thưởng ở ải trùm (giờ có thể thành 13 món, lưới chỉ hiện 12).
- Sao dưới mốc ải trên bản đồ có đè lên đường đi không.

## Còn lại

Trùm riêng từng vùng (cần Codex vẽ); nội dung sau ải 300 (tháp vô tận / chế độ khó); Đấu trường có mùa.
