# 01/12/2026 — Giao việc cho Codex: đợt 3 bộ BattleVFX (vẽ lại 5 hình, thêm hạt và lá chắn)

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Thư mục dự án: `F:\cattank_remake\cattank`.

Nối tiếp `NHAT_KY_CLAUDE/2026-12-01_GIAO_VIEC_CODEX_VFX.md` (đợt 1) và `..._VFX_TIA.md` (đợt 2). Đọc hai file đó trước: **phong cách, quy tắc hình và cách làm giữ nguyên** (viền xanh đen `#1b1630`, 2–3 tông phẳng, mép sắc, không quầng mờ, nền trong suốt thật, vẽ bằng ImageGen, tham khảo ảnh trên mạng trước khi vẽ và ghi đường dẫn vào nhật ký). Bốn tấm đã giao trong `Assets/CatTanks/Resources/BattleVFX/` là chuẩn nét và màu.

## Phần A — Vẽ lại 5 hình (người dùng đã duyệt việc thay)

Đợt này **được phép ghi đè** đúng các file sau, không file nào khác: 5 ảnh nguồn nêu dưới đây, `Assets/CatTanks/Resources/BattleVFX/beams.png`, `Assets/CatTanks/Resources/BattleVFX/markers.png`, và ảnh xem trước tương ứng trong `Captures/BattleVfx/`. Giữ nguyên mọi ô/dải khác trong hai tấm đó (ghép lại từ ảnh nguồn cũ). Không đụng các file `.meta` đã có.

| Ảnh nguồn | Vấn đề hiện tại | Yêu cầu mới |
| --- | --- | --- |
| `ArtSource/BattleVfx/beams/ion-a.png`, `ion-b.png` (dải 0, 1) | Tia quá mảnh (46 px), nhạt, không ra vũ khí năng lượng | Phần hình cao **84 px (±4)** trong dải 128 px, chừa lề trên dưới ≥ 18 px. Lõi trắng dày, dải xanh lơ `#69efff` rực, viền xanh đen rõ. Hai mép có **răng năng lượng nhọn thưa** (như lửa điện liếm ra, cách nhau xa để kéo giãn không bị méo). `ion-b` lệch pha răng so với `ion-a`. Vẫn chạm cả hai mép trái phải, đầu và cuối cùng độ dày |
| `ArtSource/BattleVfx/beams/orbital-a.png`, `orbital-b.png` (dải 6, 7) | Chỉ là dải trắng xanh phẳng, đơn điệu | Giữ phần hình cao 108 px. Lõi trắng rộng ở giữa; hai bên là dải xanh ngọc `#87f7ff` rồi một dải xanh đậm hơn; mép ngoài **lởm chởm như lửa năng lượng** có viền xanh đen; trong lõi có vài vệt sáng dài và 3–4 hạt hình thoi nhỏ rải xa nhau. `orbital-b` đổi vị trí vệt và hạt, mép lệch pha |
| `ArtSource/BattleVfx/markers/web-ball.png` (ô 14 của `markers.png`) | Trông như cuộn len | Cục **tơ nhện dính**: khối tơ trắng ngà hình giọt méo, mặt có các ô mạng nhện (đường tơ đan chéo kiểu mạng, không phải sợi quấn song song), 4–5 sợi tơ mảnh kéo dài ra phía trái như đang bay sang phải, vài giọt dính nhỏ. Nhìn là nghĩ tới nhện, không phải len |

## Phần B — Tấm mới `particles.png`: hạt nhỏ

`Assets/CatTanks/Resources/BattleVFX/particles.png`, **512×512**, lưới 4×4, mỗi ô **128×128 px**, đánh số 0–15 từ trái sang phải rồi trên xuống dưới. Hình nằm trong vùng 108×108 giữa ô (lề 10 px). Hạt hiển thị rất nhỏ (16–50 px) nên hình phải cực đơn giản, viền đậm vẫn rõ ở cỡ đó.

| Ô | Tên | Dùng cho | Hình | Cỡ hiển thị |
| --- | --- | --- | --- | --- |
| 0–3 | `smoke-1` … `smoke-4` | Khói đuôi tên lửa, 4 khung liên tiếp | Cụm khói hoạt hình xám trắng: khung 1 nhỏ tròn đặc, khung 2 to nhất bông xốp, khung 3 thủng lỗ tách 2–3 cụm, khung 4 vài sợi mỏng. Cùng tâm, cùng nét | 30–50 |
| 4 | `casing` | Vỏ đạn văng khỏi tháp pháo | Vỏ đạn đồng thau hình trụ ngắn rỗng một đầu, vàng cam, nằm ngang | 16 |
| 5 | `dust-a` | Bụi bánh xe pháo đài | Cụm bụi nhỏ 2 múi màu be nâu nhạt | 26 |
| 6 | `dust-b` | Bụi bánh xe, biến thể | Cụm bụi 3 múi kèm một hạt sỏi nhỏ, cùng màu | 26 |
| 7 | `ember` | Tàn lửa trên quái đang cháy, đuôi đạn lửa | Đốm lửa hình giọt nhỏ, cam lõi vàng | 20 |
| 8 | `ice-shard` | Mảnh băng khi đóng băng | Mảnh băng tam giác nhọn, xanh băng cạnh trắng | 22 |
| 9 | `bubble` | Bọt độc đuôi đạn độc | Bọt tròn xanh lá vàng chanh, một điểm sáng trắng | 18 |
| 10 | `plasma-spark` | Tia nhỏ đuôi đạn plasma | Hình thoi 4 cánh nhọn xanh ngọc lõi trắng | 20 |
| 11 | `star` | Lấp lánh khi hồi máu, nhặt xu | Ngôi sao 4 cánh trắng vàng | 20 |
| 12 | `hex-shard` | Mảnh văng khi lá chắn đỡ đòn | Mảnh lục giác xanh lơ trong, viền sáng, hơi nứt | 26 |
| 13 | `exhaust` | Lửa phụt sau đuôi tên lửa | Ngọn lửa hình giọt nằm ngang: **đầu tròn ở mép phải (sát đuôi tên lửa), nhọn dần về trái**; cam, lõi vàng trắng | 46 |
| 14 | `rubble` | Đất đá văng khi đạn nổ | 2–3 cục đất đá nâu xám góc cạnh | 22 |
| 15 | `hit-spark` | Tia lửa văng khi đạn trúng giáp | Tia lửa dẹt hình con thoi dài, vàng trắng, nằm ngang | 24 |

## Phần C — Ảnh mới `shield.png`: mái chắn năng lượng của pháo đài

`Assets/CatTanks/Resources/BattleVFX/shield.png`, **512×512**, một hình duy nhất, tâm ở giữa, lề 12 px.

- Hình **vòng tròn** (mã game kéo thành elip đứng 410×660 phủ quanh pháo đài), chỉ gồm **đường nét**: vành ngoài dày màu xanh lơ `#79efff` có viền xanh đen, và bên trong là **lưới tổ ong lục giác** nét mảnh xanh lơ nhạt phủ kín lòng vòng.
- **Lòng các ô lục giác để trong suốt hoàn toàn** (alpha = 0) để nhìn xuyên thấy pháo đài; không tô nền mờ. Mã game tự thêm lớp nền mờ.
- Vài ô lục giác (4–6 ô rải rác gần vành) tô đặc màu trắng xanh làm điểm nhấn như ánh phản chiếu.
- Tham khảo: "cartoon energy shield hexagon dome sprite", "stylized force field bubble game vfx".

## Cách giao

- Ảnh nguồn mới trong `ArtSource/BattleVfx/particles/` (tên theo cột Tên) và `ArtSource/BattleVfx/shield/shield.png`.
- Mở rộng `Tools/BattleVfx/pack.cjs`: ghép và kiểm thêm `particles.png` (512×512, 16 ô có ảnh, lề ≥ 10 px, góc ô alpha 0) và `shield.png` (512×512, lề ≥ 12 px, điểm tâm ô lục giác có alpha 0); phần kiểm `beams` chấp nhận dải ion cao tới 90 px.
- Ảnh xem trước trên nền `#1c2147`: cập nhật `preview-beams.png`, `preview-markers.png`; thêm `preview-particles.png` (mỗi ô ở cỡ gốc và ở cỡ hiển thị trong bảng) và `preview-shield.png` (hình gốc và bản kéo thành elip 410×660 đặt trên một mảng màu để thấy lòng trong suốt).
- Ghi tiếp vào `NHAT_KY_2026-12-01_VFX.md` mục "Đợt 3": file đã thay, file mới, chiều cao phần hình thực tế của 4 dải vẽ lại, đường dẫn tham khảo.
- Không tạo `.meta`, không sửa `.cs`/shader/prefab/scene, không commit.
- Trả lời ngắn: danh sách file, và hình nào chưa đạt hoặc làm khác yêu cầu.

## Kết quả (cùng ngày)

- Codex giao: `beams.png` và `markers.png` ghép lại (4 dải tia và ô tơ nhện vẽ mới, phần còn lại trùng từng pixel bản trước), `particles.png` (16 ô), `shield.png`, ảnh nguồn, 4 ảnh xem trước, `pack.cjs verify` qua cả 6 tấm.
- Claude xem: tia ion dày 84 px có răng năng lượng; cột không kích nhiều lớp, mép lởm chởm, có hạt hình thoi; đạn tơ là khối tơ có ô mạng với sợi kéo về trái; 16 hạt rõ ở cỡ nhỏ; mái chắn tổ ong lòng trong suốt. Không trả lại hình nào.
- Claude viết `.meta` cho `particles.png`, `shield.png` (guid mới, không trùng).

## Nối vào game (Claude)

- `BattleArtVfx.cs`: thêm tấm hạt (một lượt vẽ) và mái chắn (một lượt vẽ); tổng cộng 6 lượt vẽ cho toàn bộ ảnh hiệu ứng. Tia ion vẽ theo chiều cao hình mới. Đạn tơ không xoay nữa mà quay đầu theo hướng bay (hình mới có đầu đuôi).
- `WebCombatVfx.cs`: hạt vẽ tay được mô phỏng chung với hạt cũ (cùng giới hạn 2.400) rồi vẽ qua tấm hạt: khói đuôi tên lửa 4 khung, vỏ đạn, bụi bánh xe, tàn lửa, bọt độc, tia plasma, mảnh băng, đất đá khi nổ, tia lửa khi đạn trúng, sao khi hồi máu, mảnh lục giác khi lá chắn đỡ đòn. Khung hình tạm dừng giữ nguyên lưới hạt của khung trước.
- Lá chắn: mái tổ ong thay vòng elip; sáng lên và phồng nhẹ khi đỡ đòn, mờ dần 0,25 giây cuối.
- `BattleView.cs`: lính mèo ngả người theo độ giật khi bắn, thú đồng hành chồm tới; mồi nhử nhún nhảy. Làm bằng chuyển động, không vẽ khung hình riêng cho từng con.
- Biên dịch thử bằng `dotnet` với lớp giả lập Unity: `Battle.cs`, `BattleArtVfx.cs`, `WebCombatVfx.cs` không lỗi. `BattleView.cs` chỉ soát bằng mắt. Chưa chạy trong Unity.

## Còn mở

- Chưa chạy trong Unity: vị trí, cỡ, nhịp của mọi hiệu ứng cần xem trong trận thật.
- Đường dự phòng (tắt hiệu ứng web) không dùng bộ ảnh mới.
