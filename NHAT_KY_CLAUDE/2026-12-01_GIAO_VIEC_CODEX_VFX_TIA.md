# 01/12/2026 — Giao việc cho Codex: ảnh tia và sét (đợt 2 của bộ BattleVFX)

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Thư mục dự án: `F:\cattank_remake\cattank`.

Đây là phần nối tiếp `NHAT_KY_CLAUDE/2026-12-01_GIAO_VIEC_CODEX_VFX.md`. Đọc file đó trước: **phong cách, quy tắc hình, cách làm và giới hạn giữ nguyên** (viền xanh đen `#1b1630`, 2–3 tông phẳng, mép sắc, không quầng mờ, nền trong suốt thật, vẽ bằng ImageGen, không tạo `.meta`, không sửa file đang có, không commit). Ba tấm đã giao ở đợt 1 (`Assets/CatTanks/Resources/BattleVFX/`) là chuẩn nét và màu cho đợt này.

## Mục tiêu

Tia ion, đường đạn bắn tỉa, sét Tesla và cột không kích đang vẽ bằng đoạn thẳng màu. Cần một tấm ảnh dải ngang để mã game kéo giãn giữa điểm đầu và điểm cuối.

## Tham khảo trên mạng

Tìm và xem ảnh tham khảo trước khi vẽ, chỉ để lấy hình dáng, không sao chép; ghi đường dẫn vào nhật ký. Gợi ý từ khóa: "cartoon laser beam sprite game", "stylized lightning bolt vfx 2d sprite", "cartoon orbital strike beam vfx", "bullet tracer cartoon sprite". Nguyên tắc: lõi trắng sáng ở giữa, dải màu bao ngoài, viền đậm ngoài cùng; sét gãy khúc góc nhọn, có 1–2 nhánh phụ ngắn.

## Ảnh cần giao

Một tấm `Assets/CatTanks/Resources/BattleVFX/beams.png`, **1024×1024**, PNG 32-bit nền trong suốt, gồm **8 dải ngang, mỗi dải 1024×128 px**, đánh số 0–7 từ trên xuống.

Quy tắc riêng cho dải:

- Tia chạy **từ mép trái sang mép phải của dải, chạm cả hai mép** (không chừa lề trái/phải). Trục tia nằm đúng giữa dải theo chiều dọc (y = 64 trong dải).
- Chừa lề trong suốt **trên và dưới tối thiểu 10 px**; hình không tràn sang dải bên.
- Mã game sẽ **kéo giãn dải theo chiều ngang** tới 1,5–4 lần. Vì vậy thân tia phải gần như đồng đều dọc chiều dài, không có chi tiết tròn hay họa tiết lặp sẽ bị méo khi kéo.
- Cột trái và cột phải của mỗi dải thân tia (dải 0, 1, 6, 7) phải giống nhau về độ dày và màu, để cắt ở đâu cũng liền.

| Dải | Tên | Dùng cho | Hình | Dày hiển thị |
| --- | --- | --- | --- | --- |
| 0 | `ion-a` | Pháo ion, Sơn ca laser | Thân tia năng lượng: lõi trắng, dải xanh lơ `#69efff`, viền xanh đen; mép trên dưới hơi gợn sóng nhẹ | 46 |
| 1 | `ion-b` | Khung nhấp nháy thứ hai của tia ion | Như dải 0 nhưng gợn sóng lệch pha và lõi trắng dày hơn một chút | 46 |
| 2 | `sniper` | Đường đạn bắn tỉa | Vệt đạn rất mảnh màu vàng trắng, **đầu nhọn sáng ở mép phải**, mảnh và nhạt dần về mép trái (đuôi) | 22 |
| 3 | `bolt-a` | Sét Tesla | Tia sét gãy khúc góc nhọn đi từ điểm giữa mép trái tới điểm giữa mép phải; lõi trắng, vàng nhạt, viền tím oải hương; 1–2 nhánh phụ ngắn | 70 |
| 4 | `bolt-b` | Sét, biến thể 2 | Cùng màu và độ dày, đường gãy khác hẳn dải 3 | 70 |
| 5 | `bolt-c` | Sét, biến thể 3 | Cùng màu và độ dày, đường gãy khác dải 3 và 4 | 70 |
| 6 | `orbital-a` | Cột Không kích (vẽ nằm ngang, mã game xoay dọc) | Thân cột năng lượng dày gần kín dải: lõi trắng rộng, dải xanh ngọc `#87f7ff`, viền xanh đen, vài vệt sáng chạy dọc thân | 120 |
| 7 | `orbital-b` | Khung nhấp nháy thứ hai của cột | Như dải 6, vệt sáng lệch vị trí, lõi hẹp hơn một chút | 120 |

Ba dải sét phải bắt đầu và kết thúc đúng **giữa** mép trái và mép phải (y = 64), để nối liền khi sét nhảy qua nhiều mục tiêu.

## Cách giao

- Ảnh nguồn từng dải trong `ArtSource/BattleVfx/beams/` (tên theo cột Tên).
- Mở rộng `Tools/BattleVfx/pack.cjs` (file này do bạn tạo ở đợt 1, được phép sửa) để ghép và kiểm `beams.png`; kiểm: đúng 1024×1024, mỗi dải có ảnh, lề trên dưới ≥ 10 px, cột pixel đầu và cuối mỗi dải có alpha > 0 ở vùng giữa.
- Ảnh xem trước `Captures/BattleVfx/preview-beams.png` trên nền `#1c2147`: mỗi dải ở cỡ gốc, và một bản kéo giãn ngang gấp 3 ở đúng độ dày hiển thị trong bảng.
- Ghi tiếp vào `NHAT_KY_2026-12-01_VFX.md` (thêm mục "Đợt 2 — tia và sét").
- Trả lời ngắn: danh sách file, dải nào chưa đạt hoặc làm khác yêu cầu.

## Kết quả (cùng ngày)

- Codex giao `beams.png` (1024×1024, 8 dải), 8 ảnh nguồn trong `ArtSource/BattleVfx/beams/`, `preview-beams.png`, mở rộng `pack.cjs verify` (qua cả 4 tấm).
- Hình vẽ chỉ chiếm phần giữa mỗi dải 128 px (ion 46 px, vệt bắn tỉa 22, sét 70, cột không kích 108), nên mã vẽ ô cao hơn độ dày nhìn thấy. Tia ion mảnh; đã cho hiển thị dày hơn bảng một chút.
- Claude viết `beams.png.meta` (guid mới, không trùng).

## Nối vào game (Claude)

- `BattleArtVfx.cs`: tấm thứ tư (một lượt vẽ nữa, tổng 4). Tia ion và cột không kích nhấp nháy giữa hai khung; đạn bắn tỉa là vệt 420 đơn vị lao dọc đường bắn; sét đổi qua ba hình. Thiếu `beams.png` thì vẫn vẽ đoạn thẳng cũ (`WebCombatVfx.PaintedBeams`).
- `Battle.cs`: mỗi quái bị tia ion/bắn tỉa xuyên qua có hiệu ứng trúng; mèo và thú đồng hành bị đánh thì `flash` (nay có giảm dần) + sự kiện `unit-hit`, bị đẩy lùi có bụi; `EnemySkillEffect` phát hình cho 10 kỹ năng của đối thủ Đấu trường; `EnemyBuff`, `EnemyDecoyHp` mở cho lớp vẽ đọc.
- `BattleView.cs`: thân mèo/thú nháy đỏ theo `flash`.
- Biên dịch thử bằng `dotnet` với lớp giả lập Unity: `Battle.cs`, `BattleArtVfx.cs`, `WebCombatVfx.cs` không lỗi. `BattleView.cs` chưa biên dịch thử. Chưa chạy trong Unity.
