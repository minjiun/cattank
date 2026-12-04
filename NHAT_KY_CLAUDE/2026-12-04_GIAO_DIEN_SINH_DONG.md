# 04/12/2026 — Giao diện sinh động: chuyển động, màn Gọi đồng đội, Bản đồ, HUD trận, cửa sổ giải thích, tranh minh hoạ

Làm theo năm quyết định của người dùng sau buổi góp ý giao diện, rồi hai việc nối tiếp: soát lại bố cục/luồng và giao Codex vẽ thêm tranh. Chưa commit (người dùng tự push). Máy không có Unity: mọi thứ mới qua TypeCheck (0 lỗi, 10 lỗi Editor đã biết) và bộ chụp ngoài `Desktop\xem trc\Man-doc-thu\_cong-cu-chup`; ảnh chụp ở `Desktop\xem trc\Man-doc-04-12`. **Chưa chạy trong Unity.**

## Đợt 1 — theo năm quyết định

| Việc | Làm gì | File chính |
| --- | --- | --- |
| Lớp chuyển động | `PopIn`, `Punch`, `PunchOnChange`, `Rolling` (số chạy), `Bob`, `Pulse`, `Spin`, `Shake`, `Confetti`, `Sparkle`, `FlyIcons`, hiệu ứng vào màn/popup, nút lún khi bấm. Chỉ chạy trên widget đang có hiệu ứng; tắt hết khi bật "Giảm chuyển động". | `StudioCanvas.Motion.cs`, `StudioPress.cs` |
| Màn chính | **Không thêm chuyển động nền** (theo ý người dùng về hiệu năng). Chỉ có phản hồi theo sự kiện: nút lún, số ví chạy, xu bay khi nhận rương AFK. | `HubScreens.cs` |
| Gọi đồng đội | Sân cổng phép (ảnh Codex), xoáy quay, nạp 1,05 giây đổi màu theo độ hiếm cao nhất, loé trắng, mèo bật ra; gọi 10 hiện lưới 5×2; nút "Gọi n lần nữa". | `TownScreens.cs`, `Profile.cs` |
| Bản đồ chiến dịch | 10 tấm bản đồ vùng (2 nền trận/vùng), đường đá uốn lượn theo bezier, mốc ải mở/đã qua/khoá/trùm, ghim mèo chỉ huy trượt tới ải đang chọn; một nút "XUẤT KÍCH". | `BattleScreens.cs` |
| Trận đấu | Số sát thương gộp theo quái trong 0,45 giây, đòn lớn chữ to; thanh máu quái có viền, ẩn khi đầy (trừ trùm); thanh máu pháo đài/đàn quái có vệt trễ; bảng điều khiển gọn lại (bắt đầu từ y=1170), hồi chiêu dạng quét tròn. | `Battle.Weapons.cs`, `BattleView.cs`, `BattleScreens.Hud.cs`, `BattleTuning.cs` |
| Chấm đỏ | Chỉ hiện khi có thứ nhận được ngay; bỏ chấm trên thẻ mèo (đè lên sao). | `FeatureUnlocks.Badges.cs`, `BarracksScreens.cs` |
| Dáng mèo ở Doanh trại | Giữ nguyên theo quyết định. | — |

## Đợt 2 — soát bố cục và luồng

Kết luận sau khi xem lại 27 màn:

- **Giữ toàn màn hình:** màn chính, Doanh trại và các trang con, Gọi đồng đội (kể cả kết quả), Tiếp tế, Đấu trường, Nhiệm vụ, Thành mèo.
- **Giữ dạng popup:** Bản đồ, Chuẩn bị xuất kích, Rương AFK, Bách khoa, Cài đặt, Tạm dừng, Kết quả, chọn chim/trang bị.
- **Chuyển sang cửa sổ phụ giải thích:** các đoạn luật chơi 2–3 dòng nằm lẫn trong màn (tỉ lệ gọi, luật đấu trường, luật xếp đội, cách bắt quái, tầng pháo đài, dòng "IV HP/ATK/DEF/SPD" của quái).

Đã làm:

- `PopupScreens.Help.cs` — cửa sổ giải thích dùng chung, 9 chủ đề (gọi mèo, đấu trường, đội hình, bắt quái, nuôi quái, pháo đài, nuôi mèo, cộng hưởng, kỹ năng). Mở bằng nút "?" (`popupUi.HelpButton`) hoặc `game.help = <chủ đề>`; nằm trên cả popup khác và không đóng popup bên dưới; chạm ra ngoài, nút X, "ĐÃ HIỂU" hoặc Esc để đóng.
- Gọi đồng đội: bỏ hai dòng tỉ lệ ở đáy, thay bằng nút "Tỉ lệ & bảo hiểm".
- Chuẩn bị xuất kích: bỏ đoạn chữ bắt quái, thay bằng nút "Cách bắt quái".
- Đấu trường, Đội hình, Pháo đài, Quái thú: rút đoạn chữ còn một dòng, thêm nút "?".
- Quái thú: dòng thông số viết lại cho đọc được ("Đặc tính: không có", "Tư chất HP 9 · ATK 12 …").
- Thành mèo: ba thẻ bị kéo giãn dọc và lệch nhãn (code giả định ảnh cao 941, ảnh thật cao 845) — sửa tỉ lệ và khung cắt.

## Đợt 3 — tranh minh hoạ (giao Codex)

Bản giao: [2026-12-04_GIAO_VIEC_CODEX_TRANH_MINH_HOA.md](2026-12-04_GIAO_VIEC_CODEX_TRANH_MINH_HOA.md). Codex đã giao đủ 8 ảnh (bảng xem: `Captures/Codex/2026-12-04-tranh-minh-hoa.png`), Claude viết `.meta` và gắn vào game; thiếu ảnh nào thì code dùng hình cũ (`ui.HasArt`). `Town.jpg` được Codex nới ngang khoảng 30% từ ảnh nguồn 885×1777 để đủ tỉ lệ — nhìn vẫn ổn, muốn nét hơn thì vẽ lại đúng tỉ lệ. Có tranh hang quái thì hai nút lồng ở Quái thú thu hẹp lại để lộ bầy quái.

| Ảnh | Dùng ở đâu |
| --- | --- |
| `Interface/Town/Town.jpg` + `layout.txt` | Thành mèo thành một cảnh thị trấn, ba công trình là ba vùng chạm (`TownScene`), bảng tên và trạng thái do code vẽ dưới chân công trình |
| `Interface/Banners/Arena.jpg` | Nền bảng hồ sơ Đấu trường |
| `Interface/Banners/Shop.jpg` | Dải đầu trang Tiếp tế |
| `Interface/Banners/Monsters.jpg` | Nền bảng đầu trang Quái thú |
| `Interface/Banners/Afk.jpg` | Cảnh lửa trại trong popup Rương AFK (thay icon rương) |
| `Interface/Banners/Pause.png` | Mèo uống trà trong popup Tạm dừng |
| `Interface/Help/Guide.png` | Mèo giáo sư ở đầu mọi cửa sổ giải thích |
| `Interface/Help/Capture.jpg` | Truyện ba khung trong "Cách bắt quái" |

## Đợt 4 — bỏ thẻ Đấu trường, vẽ lại Thành mèo, splash màn mở đầu

- Người dùng bảo bỏ Đấu trường khỏi Thành mèo (đã có tab ở thanh đáy): `TownScreens.cs` chỉ còn Gọi đồng đội và Tiếp tế.
- Codex vẽ lại `Interface/Town/Town.jpg` chỉ còn hai công trình, đúng tỉ lệ 1350×2055, không kéo giãn; `layout.txt` còn hai dòng. Bản giao: [2026-12-04_GIAO_VIEC_CODEX_THI_TRAN_HAI_CONG_TRINH.md](2026-12-04_GIAO_VIEC_CODEX_THI_TRAN_HAI_CONG_TRINH.md). Bảng "Dùng ở đâu" ở đợt 3 ghi "ba công trình" là theo bản cũ.
- Codex vẽ `Interface/Title/Splash.jpg` (1350×2400): mèo chỉ huy trên pháo đài ba tầng đấu con trùm bờm đỏ và bầy quái. Bản giao: [2026-12-04_GIAO_VIEC_CODEX_SPLASH.md](2026-12-04_GIAO_VIEC_CODEX_SPLASH.md). `TitleScreen.cs`: có splash thì tranh phủ kín màn, logo lên y=96, nút bắt đầu xuống y=1206, bỏ linh vật giữa màn và dòng khẩu hiệu; không có ảnh thì giữ bố cục cũ.
- Sừng và bờm con trùm chạm góc phải dưới của logo — chấp nhận được, chờ người dùng xem.

## Đợt 5 — hoạt ảnh cho 19 trùm vùng

Trùm vùng (xem [2026-12-04_TRUM_VUNG.md](2026-12-04_TRUM_VUNG.md)) trước là ảnh tĩnh. Codex vẽ `Bosses/boss-01…19-sheet.png` (2560×1920, 4×4 ô 640×480: đứng, đi, đánh, trúng đòn), đủ 19 con; bản giao: [2026-12-04_GIAO_VIEC_CODEX_HOAT_ANH_TRUM.md](2026-12-04_GIAO_VIEC_CODEX_HOAT_ANH_TRUM.md), bảng xem `Captures/Codex/boss-frames/`. `BattleView.BossSheet` cắt ô lúc chạy và đưa vào `MonsterSpriteAnimator.fixedEntry`; thiếu tấm sheet thì trùm vẫn là ảnh tĩnh. `.meta` của sheet đặt `maxTextureSize: 4096`. Chưa chạy trong Unity: cần xem chân trùm có chạm đất, cỡ có khớp ảnh tĩnh cũ, nhịp khung (đứng 0,2 s, đi 0,12 s, đánh 0,11 s, trúng 0,07 s) có hợp không.

## Cần xem trong Unity

1. Chuyển động có mượt không, nhất là vào/ra popup và số chạy; bật "Giảm chuyển động" phải đứng yên hết.
2. Màn chính: xác nhận không tụt khung hình so với trước (thanh máu mèo trên pháo đài giờ ẩn khi đầy).
3. Trận: bảng điều khiển thấp hơn trước — vùng chạm di chuyển/kỹ năng có đúng chỗ không; trời có phủ kín phần sân cao thêm không.
4. Gọi đồng đội: trình tự nạp → loé → mèo bật ra; chạm để bỏ qua.
5. Bản đồ: ghim mèo trượt giữa các ải; đổi chương.
6. Nút "?" trên từng màn và cửa sổ giải thích mở trên popup Chuẩn bị xuất kích.

## Điều đã chọn thay người dùng (cần biết)

- "10 tấm bản đồ" = 10 vùng, mỗi vùng gom 2 nền trận; chương vẫn 5 ải.
- Sao ở màn Kết quả tính theo máu pháo đài còn lại (≥70% ba sao, ≥35% hai sao), chỉ để trang trí, không lưu.
