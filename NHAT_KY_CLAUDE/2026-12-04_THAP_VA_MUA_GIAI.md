# 04/12/2026 — Tháp Hắc Nguyệt và mùa giải Đấu trường

Hai mục cuối trong danh sách đề xuất, làm sau [trùm riêng từng vùng](2026-12-04_TRUM_VUNG.md) theo lời người dùng "làm nốt đi". Chưa commit. Máy không có Unity: mới qua TypeCheck (0 lỗi mới, 10 lỗi Editor đã biết) và bộ chụp ngoài. **Chưa chạy trong Unity; hai chế độ này chưa có mô phỏng cân bằng.**

## 1. Tháp Hắc Nguyệt (nội dung sau ải 300)

Luật ở `Scripts/Tower.cs`:

- Mở khi qua ải cuối chiến dịch (`highestCleared >= 300`). Nút "Tháp" ở cột lối tắt màn chính luôn hiện; chưa mở thì cửa sổ ghi điều kiện.
- Leo từng tầng, không giới hạn. Chỉ đánh được tầng kế tiếp tầng cao nhất đã qua (`Profile.towerFloor`); thua không mất gì.
- Tầng n mượn các đợt quái của ải 151–300 xoay vòng (tầng 1 = ải 151 … tầng 150 = ải 300, rồi lặp), nên vẫn có đợt chủ đề, thẻ cường hoá, bắt quái và trùm vùng 11–20. Cứ 5 tầng là một tầng trùm.
- Độ khó: hệ số máu / công của **ải 300** nhân `1,04^n` (tầng 5 ×1,22, tầng 20 ×2,19, tầng 50 ×7,1).
- Tầng thường có một **lời nguyền** xoay vòng: Cuồng tốc (quái nhanh hơn 30%), Da dày (+30% máu, −20% công), Hung bạo (+30% công, −20% máu), Đông đảo (đông hơn 30%, −20% máu). Tầng trùm không có lời nguyền.
- Thưởng một lần mỗi tầng: 15 ngọc và một lần thưởng lần đầu của ải 300 (xu, bụi, XP mèo; xem [mốc 3 tuần](2026-12-04_MOC_3_TUAN.md)). Tầng trùm: 40 ngọc, thêm 1 vé gọi mèo và 2 đá di vật. Xu nhặt trong trận luôn được giữ. Trong tháp không tính sao.

Giao diện: cửa sổ tháp (`PopupScreens.Tower.cs`, view `tower` tạo lúc chạy) hiện tầng sắp leo, lời nguyền hoặc trùm, ba đợt quái, thưởng; HUD ghi "THÁP HẮC NGUYỆT • TẦNG n"; màn Kết quả có nút "TẦNG TIẾP THEO"; về màn chính thì cửa sổ tháp mở lại.

## 2. Mùa giải Đấu trường

Luật ở `Scripts/ArenaSeason.cs`:

- Mỗi tuần (thứ Hai – Chủ nhật, giờ máy) là một mùa. Sáu hạng theo điểm:

| Hạng | Từ điểm | Thưởng cuối mùa |
| --- | --- | --- |
| Đồng | 0 | 20 ngọc, 10 huy hiệu |
| Bạc | 1.050 | 40 ngọc, 20 huy hiệu |
| Vàng | 1.150 | 70 ngọc, 30 huy hiệu |
| Bạch kim | 1.280 | 110 ngọc, 40 huy hiệu |
| Kim cương | 1.400 | 160 ngọc, 60 huy hiệu |
| Huyền thoại | 1.550 | 240 ngọc, 80 huy hiệu |

- Sang tuần mới: nếu mùa cũ có đánh ít nhất một trận, người chơi được thưởng theo hạng của **điểm cao nhất trong mùa** (nhận bằng nút "NHẬN THƯỞNG MÙA" ở Đấu trường), rồi điểm lùi về nửa đường tới 1.000 (1.215 → 1.107).
- Đối thủ máy lên điểm theo người chơi: khi điểm cao nhất mùa vượt 1.150, cả sáu đối thủ được cộng phần vượt đó (làm tròn 10). Trước đây đối thủ mạnh nhất cố định 1.280 điểm, nên lên cao là hết đối thủ đáng đánh.
- Hồ sơ cũ: lần đầu vào Đấu trường chỉ gắn mã mùa, không có thưởng.

Giao diện Đấu trường: dòng "HẠNG VÀNG · 1.215 ĐIỂM" theo màu hạng (kèm huy hiệu hạng khi có ảnh), số ngày còn lại của mùa, thưởng cuối mùa và mốc hạng kế; mỗi đối thủ ghi hạng. Bảng giải thích luật thêm một dòng về mùa giải.

## File

| File | Nội dung |
| --- | --- |
| `Scripts/Tower.cs` (mới) | Dựng ải cho từng tầng, lời nguyền, thưởng |
| `Scripts/PopupScreens.Tower.cs` (mới) | Cửa sổ tháp |
| `Scripts/ArenaSeason.cs` (mới) | Hạng, mã mùa, chốt và nhận thưởng mùa, điểm đối thủ |
| `Scripts/Profile.cs` | `towerFloor`, `arenaSeason`, `seasonPeak`, `seasonGames`, `seasonRewardTier` |
| `Scripts/Battle.cs`, `Battle.Setup.cs`, `Battle.Rewards.cs` | `Battle.tower`, tham số `towerStage`; `opponentRating`; nhánh thưởng của tháp |
| `Scripts/CatTanksGame.cs`, `HubScreens.cs` | `StartBattle(tower: true)`, modal `tower`, nút Tháp ở màn chính |
| `Scripts/BattleScreens.cs`, `BattleScreens.Hud.cs`, `PopupScreens.cs` | Tên trận, nút Kết quả, đường về của tháp |
| `Scripts/TownScreens.cs`, `PopupScreens.Help.cs` | Giao diện mùa giải |
| `Resources/Art/Interface/Arena/Tier-1…6.png`, `Interface/Tower/Icon.png`, `Banner.png` | Ảnh Codex vẽ ([bản giao](2026-12-04_GIAO_VIEC_CODEX_THAP_MUA_GIAI.md)); thiếu ảnh thì code dùng hình có sẵn |

Bộ chụp ngoài: kịch bản 37–41. Ảnh: `Desktop\xem trc\Thap-mua-giai-04-12`.

## Cần xem trong Unity và cần cân lại

1. **Độ khó tháp chưa được mô phỏng.** `1,04^n` và bốn lời nguyền là số đặt tay; cần một người chơi đã qua ải 300 leo thử để biết tường nằm ở tầng nào. Chỉnh ở `Tower.Growth` và mảng `Curses`.
2. Tháp dùng hệ số của ải 300 cho mọi ải mẫu, trong khi mỗi ải mẫu có đội hình quái khác nhau: độ khó giữa các tầng liền nhau có thể nhấp nhô.
3. Thưởng tháp (15 / 40 ngọc mỗi tầng) và thưởng mùa là nguồn ngọc mới, chưa đưa vào `journey.js`.
4. Mùa giải tính theo giờ máy: chỉnh đồng hồ máy sang tuần sau là chốt mùa sớm được (game chưa có máy chủ, giống cách tính ngày của nhiệm vụ).
5. Nút "Tháp" ở y = 506 cột trái màn chính: xem có đè lên cảnh pháo đài không. View `tower` chưa có trong prefab (tạo lúc chạy như `cards`).
