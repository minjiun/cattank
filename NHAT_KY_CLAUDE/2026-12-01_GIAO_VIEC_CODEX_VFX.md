# 01/12/2026 — Giao việc cho Codex: ảnh đạn và hiệu ứng màn chiến đấu

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Thư mục dự án: `F:\cattank_remake\cattank`.

## Mục tiêu

Trong trận, đạn và hiệu ứng đang vẽ bằng hình khối (thanh chữ nhật, đĩa tròn, quầng sáng). Chỉ tên lửa, mũi tên và drone có ảnh. Việc của bạn là vẽ bộ ảnh cho phần còn lại và xếp vào **3 tấm ảnh lưới** theo đúng bố cục dưới đây. Claude sẽ viết mã gắn ảnh vào game; mã cắt ô theo vị trí, nên **vị trí ô và kích thước tấm ảnh phải đúng tuyệt đối**.

Bỏ qua bộ `Assets/CatTanksVfxKit/Resources/CatTanksVfxKit/atlas.png` cũ; không dùng lại hình trong đó.

## Phong cách

Xem trước các ảnh này để khớp phong cách:

- `Captures/SimBattle/battle-stage-12.png` — màn chơi thật: nền đêm xanh tím, nhân vật hoạt hình viền đậm.
- `Assets/CatTanksVfxKit/Resources/CatTanksVfxKit/WebReference/rocket.png`, `arrow.png`, `drone.png` — ba ảnh đạn đang dùng; ảnh mới phải trông cùng một bộ với chúng.
- `Assets/CatTanks/Resources/Art/Interface/IconRefresh/` — bộ icon của game.

Quy tắc hình:

1. **Viền đậm màu xanh đen** (khoảng `#1b1630`), dày đều, giống `rocket.png`. Tô 2–3 tông phẳng, một điểm sáng trắng nhỏ. Không tả thực, không nhiễu hạt, không chữ, không logo.
2. **Mỗi loại một hình dáng riêng**, nhận ra được cả khi bỏ màu: băng thì góc cạnh, độc thì bọt tròn, điện thì gãy khúc, lửa thì hình giọt, trọng lực thì xoáy.
3. **Đọc được ở cỡ rất nhỏ.** Đạn hiển thị chỉ rộng 40–70 px trên màn 1600×900, dấu trạng thái 36–48 px. Thu ảnh về đúng cỡ đó để kiểm; nếu thành một đốm thì đơn giản hình lại.
4. **Nổi trên nền đêm xanh tím.** Tránh xanh dương đậm và tím đậm làm màu chính (trừ loại ghi rõ); dùng màu ấm, sáng, bão hòa.
5. **Không vẽ quầng sáng mờ rộng quanh hình và không đổ bóng.** Mã game tự thêm quầng sáng và hạt; quầng mờ trong ảnh làm bẩn viền và tốn hiệu năng. Mép hình phải sắc.
6. Nền **trong suốt thật** (alpha = 0), không còn viền trắng hay viền nền sót lại quanh hình.
7. Không dùng tên, nhân vật hay hình ảnh của game khác.

## Tham khảo trên mạng

Trước khi vẽ mỗi nhóm, tìm và xem ảnh tham khảo trên mạng cho đúng tính chất từng hiệu ứng (hình dáng, nhịp bùng–tan). Chỉ tham khảo, không sao chép hay ghép lại ảnh của người khác. Ghi các đường dẫn đã xem vào nhật ký. Điểm xuất phát:

- Nguyên tắc dễ đọc (hình bóng rõ, tương phản sáng tối, không chồng nhiều lớp mờ): [League of Legends VFX Style Guide](https://nexus.leagueoflegends.com/wp-content/uploads/2017/10/VFX_Styleguide_final_public_hidpjqwx7lqyx0pjj3ss.pdf), [10 Design Tips from the LoL VFX Style Guide](https://www.vfxapprentice.com/blog/10-league-of-legends-vfx-design-tips).
- Nhịp vụ nổ hoạt hình (chớp → khối đầy → thủng lỗ, vỡ ra → mảnh nhỏ dần rồi tan): [How to Animate Explosion Effects](https://design.tutsplus.com/tutorials/how-to-animate-explosion-effects--cms-30960), [2D explosion animations frame by frame (CC0)](https://opengameart.org/content/2d-explosion-animations-2-frame-by-frame), [CraftPix Cartoon Explosion FX](https://craftpix.net/product/cartoon-explosion-fx/).
- Đạn: mọi viên quay mũi sang phải, đứng yên giữa ô, mã game xoay theo hướng bắn: [Creating projectiles in Unity](https://80.lv/articles/creating-projectiles-in-unity).
- Dấu trạng thái (choáng = sao quay, độc = bọt xanh, băng = bông tuyết/khối băng, cháy = ngọn lửa): [Status effect icons](https://novasypher.itch.io/status-effect-icon), [bàn về icon choáng](https://gamedev.net/forums/topic/663658-34stun-down34-status-effect-icon/5197902/).
- Hạt và hình cơ bản: [Kenney Particle Pack](https://kenney.nl/assets/particle-pack).

Tự tìm thêm cho từng loại, ví dụ "cartoon ice shard projectile game sprite", "stylized poison splash vfx frames", "cartoon muzzle flash sprite", "cartoon slash effect sprite".

## Ảnh cần giao

Ba tấm PNG 32-bit nền trong suốt, đặt trong thư mục mới `Assets/CatTanks/Resources/BattleVFX/`. Mỗi ô **256×256 px**. Ô đánh số từ 0, đi từ trái sang phải rồi từ trên xuống dưới (ô 0 ở góc trái trên). Hình nằm trong vùng 224×224 ở giữa ô (chừa lề 16 px mỗi cạnh), không tràn sang ô bên.

### Tấm 1 — `projectiles.png`, 1024×1024, lưới 4×4: thân đạn

Một ảnh tĩnh mỗi ô. **Mũi đạn quay sang phải**, trục dài nằm ngang, tâm hình trùng tâm ô. Không vẽ vệt đuôi dài hay khói (mã game tự vẽ); riêng đạn lửa có đuôi lửa ngắn là một phần của hình.

| Ô | Tên | Dùng cho | Hình | Cỡ hiển thị (rộng) |
| --- | --- | --- | --- | --- |
| 0 | `bullet` | Gatling, Paw-47, Mini Gatling, Sẻ Gatling | Viên đạn đồng thau ngắn, đầu tròn, vàng cam, một vệt sáng dọc thân | 40 |
| 1 | `shell` | Pháo xuyên giáp, Pháo nòng đôi, Cú đại bác | Đạn pháo mập đầu nhọn màu thép xám xanh, đai đồng vàng, đuôi đỏ | 56 |
| 2 | `pellet` | Shotgun đỏ | Viên bi chì tròn màu đỏ cam nóng, lõi vàng | 26 |
| 3 | `fireball` | Hỏa long, Súng phun lửa, Phượng hoàng lửa, lửa của trùm | Quả cầu lửa hình giọt, đầu tròn bên phải, 2–3 lưỡi lửa ngắn hất về trái; cam, lõi vàng trắng | 64 |
| 4 | `mortar` | Cối cầu vồng, Súng phóng lựu, Toucan súng cối | Đạn cối bầu bĩnh có cánh đuôi, thân xanh ngọc với đai sọc cầu vồng | 54 |
| 5 | `bomb` | Quạ ôm bom | Bom tròn đen có ngòi đang cháy tia vàng, mặt mèo trắng nhỏ trên thân như `rocket.png` | 54 |
| 6 | `plasma` | Súng plasma, Vẹt Ara plasma | Cầu năng lượng xanh ngọc, lõi trắng, 2 vòng cung điện nhỏ ôm quanh | 52 |
| 7 | `gravity` | Hồng hạc trọng lực | Cầu tím đen, vành xoáy tím hồng sáng bao quanh như hố đen nhỏ; đối xứng tâm vì mã game sẽ xoay | 56 |
| 8 | `ice` | Cánh cụt băng, băng ném của Khỉ băng | Mũi băng nhọn nhiều mặt phẳng, xanh băng nhạt, cạnh trắng | 58 |
| 9 | `poison` | Vẹt lá độc, nọc bọ cạp, bụi bướm, đạn bọ chúa | Giọt độc xanh lá vàng chanh, đầu tròn bên phải, 2 bọt nhỏ, đuôi nhọn về trái | 48 |
| 10 | `saw` | Én cưa vòng | Lưỡi cưa tròn thép sáng, răng nhọn đều, tâm vàng; **đối xứng tâm tuyệt đối** vì mã game quay nhanh | 56 |
| 11 | `drill` | Chim ruồi khoan | Mũi khoan hình nón có rãnh xoắn, thép xám với rãnh vàng cam | 52 |
| 12 | `claw` | Mòng biển vuốt thép | Ba lưỡi vuốt cong song song bay ngang, bạc trắng viền hồng đỏ, mũi nhọn sang phải | 60 |
| 13 | `crystal` | Giẻ cùi tinh thạch | Mảnh tinh thể hình thoi dài, hồng tím sáng, nhiều mặt cắt | 50 |
| 14 | `energybolt` | Trạm chỉ huy, Drone bỏ túi, drone kỹ năng | Tia năng lượng ngắn hình viên thuốc, xanh lơ sáng, lõi trắng, hai đầu nhọn | 44 |
| 15 | `spikeball` | Đạn thường của quái (ong, đại bàng sư tử…) | Cầu gai hồng đỏ, lõi sáng hồng nhạt, 6–8 gai ngắn; nhìn là biết của địch | 44 |

### Tấm 2 — `impacts.png`, 2048×2048, lưới 8×8: hiệu ứng 4 khung

16 hiệu ứng, mỗi hiệu ứng **4 khung liên tiếp theo hàng ngang**. Hiệu ứng số `i` (0–15) nằm ở hàng `i ÷ 2` (lấy phần nguyên), bắt đầu từ cột 0 nếu `i` chẵn, cột 4 nếu `i` lẻ. Tức ô đầu của hiệu ứng `i` là ô số `i × 4`.

Nhịp 4 khung cho mọi hiệu ứng nổ/va chạm:

1. **Chớp** — hình nhỏ, sáng nhất, gần trắng.
2. **Đỉnh** — khối đầy, to nhất, màu đặc trưng rõ nhất.
3. **Vỡ** — khối thủng lỗ, tách mảnh, mảnh văng ra xa tâm.
4. **Tan** — chỉ còn vài mảnh nhỏ hoặc sợi khói mỏng, chiếm chưa tới 30% diện tích khung 2.

Bốn khung cùng một tâm (tâm ô), cùng tỉ lệ, cùng độ dày viền, để chạy liên tiếp không giật. Mã game sẽ phóng to dần và làm mờ khung cuối, nên không cần vẽ mờ.

| Số | Tên | Dùng cho | Hình |
| --- | --- | --- | --- |
| 0 | `hit-metal` | Đạn thường trúng đích (Gatling, shotgun, bắn tỉa, mũi tên, khoan, đạn quái) | Ngôi sao va chạm nhọn 6–8 cánh, vàng trắng, vài tia lửa ngắn; nhỏ gọn |
| 1 | `blast` | Đạn pháo, cối, bom, Mèo cảm tử, Không kích | Vụ nổ lửa hoạt hình: lõi vàng, khối cam đỏ tròn u, khung 3–4 chuyển khói xám nâu |
| 2 | `fire-hit` | Lửa trúng đích, dung nham | Lưỡi lửa bùng lên trên, cam đỏ lõi vàng, khung 4 còn tàn lửa nhỏ |
| 3 | `ice-shatter` | Băng trúng đích, kỹ năng Bão băng | Cụm tinh thể băng mọc ra rồi vỡ thành mảnh tam giác, xanh băng và trắng |
| 4 | `poison-splash` | Độc trúng đích | Vũng độc bắn tóe hình vương miện, xanh lá vàng chanh, bọt tròn, khung 4 còn vài bọt |
| 5 | `plasma-burst` | Plasma, tia ion, drone, tinh thạch | Vòng năng lượng xanh ngọc nở ra với lõi trắng, vỡ thành mảnh hình thoi |
| 6 | `electric-zap` | Điểm trúng của Tesla | Chùm tia điện gãy khúc tỏa từ tâm, vàng nhạt và tím oải hương |
| 7 | `gravity-implode` | Trọng lực trúng đích | Xoáy tím hút vào tâm: khung 1 vòng rộng mảnh, khung 2 xoáy dày, khung 3 co nhỏ, khung 4 chấm sáng với vài mảnh (hiệu ứng này co lại chứ không nở ra) |
| 8 | `slash` | Vuốt thép, cưa, đòn cận chiến của sói, hổ, bọ ngựa | Vệt chém hình lưỡi liềm, **phần lồi quay sang phải**, trắng viền hồng đỏ; khung 1 mảnh, khung 2 dày nhất, khung 3–4 đứt đoạn mỏng dần |
| 9 | `web-splat` | Tơ nhện trúng pháo đài | Mạng nhện trắng ngà bung ra từ tâm, sợi dày; khung 4 mạng rách còn vài sợi |
| 10 | `death-poof` | Quái bị hạ | Đám khói bông tròn xám tím nhạt, kèm 3–4 ngôi sao vàng nhỏ văng ra; không máu me |
| 11 | `dust-puff` | Chui đất/trồi lên, đáp đất, lao húc, quái xuất hiện | Bụi đất thấp và rộng ngang, màu be nâu nhạt, nở sang hai bên; đáy hình nằm ở đường giữa ô |
| 12 | `muzzle-gun` | Chớp nòng súng nhỏ (Gatling, shotgun, bắn tỉa, súng bộ binh) | Chớp lửa hình sao nhọn kéo dài sang phải, vàng trắng viền cam; **gốc nòng ở điểm (32, 128) của ô**, lửa phụt sang phải |
| 13 | `muzzle-cannon` | Chớp nòng pháo, cối, tên lửa | Chớp lửa lớn hình quạt sang phải, lõi vàng, cam đỏ, khung 3–4 thành vòng khói xám; **gốc nòng ở (32, 128)** |
| 14 | `muzzle-energy` | Chớp nòng vũ khí năng lượng (ion, plasma, Tesla, băng, độc, trọng lực) | Vòng xung và tia ngắn tỏa sang phải, **chỉ dùng trắng và xám nhạt, viền xám đậm** (mã game nhuộm theo màu vũ khí); gốc nòng ở (32, 128) |
| 15 | `portal` | Quái được triệu hồi, mồi nhử xuất hiện/biến mất | Vòng xoáy cổng tím hồng: khung 1 chấm sáng, khung 2 vòng xoáy mở to, khung 3 vòng mảnh có sao, khung 4 vài tia lấp lánh |

### Tấm 3 — `markers.png`, 1024×1024, lưới 4×4: dấu trạng thái và vật nhỏ

Một ảnh tĩnh mỗi ô, tâm hình trùng tâm ô. Mã game sẽ xoay, nhún, cho bay.

| Ô | Tên | Dùng cho | Hình | Cỡ hiển thị |
| --- | --- | --- | --- | --- |
| 0 | `stun-star` | Quái bị choáng (3 sao quay quanh đầu) | Ngôi sao 5 cánh bầu bĩnh, vàng, viền đậm | 30 |
| 1 | `frost` | Quái bị chậm/đóng băng; pháo đài bị băng | Bông tuyết 6 nhánh dày, xanh băng và trắng | 40 |
| 2 | `poison` | Quái nhiễm độc; pháo đài nhiễm độc | Bọt độc xanh lá có hình đầu lâu nhỏ dễ thương bên trong | 40 |
| 3 | `burn` | Quái đang cháy | Ngọn lửa nhỏ hình giọt, cam lõi vàng | 40 |
| 4 | `daze` | Quái kiệt sức, chờ bị bắt | Vòng xoáy chóng mặt (xoắn ốc), trắng vàng; đối xứng tâm vì sẽ xoay | 48 |
| 5 | `warning` | Lợn rừng, tê giác sắp húc | Dấu chấm than trắng trong tam giác đỏ bo góc | 56 |
| 6 | `charge` | Đang lao húc, hổ tăng tốc | Hai mũi tên chevron đỏ cam xếp liền, **chỉ sang trái** | 60 |
| 7 | `rage` | Gấu, trùm nổi điên khi máu thấp | Dấu nổi gân tức giận kiểu hoạt hình (4 nét cong chụm lại), đỏ | 40 |
| 8 | `armor` | Đòn bị giáp chặn bớt (bọ sừng, tinh thạch, hổ thủ thế, đang chui đất) | Khiên thép nhỏ xám xanh, viền sáng, một vết xước | 40 |
| 9 | `heal-plus` | Hồi máu (pháo đài, quái được hươu hồi) | Dấu cộng bầu bĩnh xanh bạc hà, điểm sáng trắng | 32 |
| 10 | `rally` | Kỹ năng Hiệu triệu đang hiệu lực | Mũi tên kép chỉ lên, vàng cam | 44 |
| 11 | `coin` | Xu rơi từ quái, bay về pháo đài khi nhặt | Đồng xu vàng dập nổi dấu chân mèo, giống đồng xu trên HUD | 34 |
| 12 | `cage` | Lồng thú bay tới mục tiêu khi ném | Lồng sắt vàng đồng có quai, cửa mở; giống icon `item-beastCage` | 70 |
| 13 | `moon-cage` | Lồng trăng | Lồng bạc xanh lam có trăng khuyết trên nóc; giống icon `item-moonCage` | 70 |
| 14 | `web-ball` | Đạn tơ của Nhện giăng tơ | Cục tơ trắng ngà quấn sợi, 3–4 sợi tơ ngắn tua ra | 46 |
| 15 | `kamikaze-cat` | Kỹ năng Mèo cảm tử lao xuống mục tiêu | Mèo đội mũ phi công ôm quả bom/cưỡi tên lửa nhỏ, **đầu lao chéo xuống bên phải 45°**, cùng nét với mèo trong game | 110 |

Icon lồng nằm ở `Assets/CatTanks/Resources/Art/item-beastCage.png` và `item-moonCage.png`; đồng xu xem trên HUD trong ảnh màn chơi.

## Cách làm

- Vẽ bằng công cụ tạo ảnh (ImageGen). Không dựng hình bằng script vector — bộ cũ làm kiểu đó và không đạt. Nếu công cụ tạo ảnh không dùng được trong phiên này thì dừng lại và báo, không thay bằng cách khác.
- Với hiệu ứng 4 khung, nên tạo cả 4 khung trong một lần vẽ để nét và màu đồng nhất, rồi cắt ra từng khung, căn tâm, đưa về 256×256.
- Tách nền cho sạch; kiểm ảnh trên cả nền tối `#1c2147` lẫn nền sáng để chắc không còn viền nền.
- Giữ ảnh nguồn từng ô (cỡ gốc lớn nhất có được) trong `ArtSource/BattleVfx/projectiles/`, `impacts/`, `markers/`, đặt tên theo cột Tên (khung thêm hậu tố `-1` … `-4`). Khi Claude trả lại một ô, chỉ cần vẽ lại ô đó rồi ghép lại tấm lưới.
- Ghép 3 tấm lưới bằng script (để trong `Tools/BattleVfx/`), đúng vị trí ô như bảng.

## Giới hạn

- Chỉ **thêm** file trong `Assets/CatTanks/Resources/BattleVFX/`, `ArtSource/BattleVfx/`, `Tools/BattleVfx/`, `Captures/BattleVfx/`. Không sửa, không ghi đè file nào đang có; không sửa `.cs`, shader, prefab, scene, `catalog.json`.
- **Không tạo file `.meta`**; Claude sẽ viết.
- Không commit, không push.

## Khi xong

1. Ghép ảnh xem trước vào `Captures/BattleVfx/`: `preview-projectiles.png`, `preview-impacts.png`, `preview-markers.png`. Mỗi ảnh đặt các ô lên nền `#1c2147`, kèm một hàng thu về đúng cỡ hiển thị ghi trong bảng (hiệu ứng 4 khung thu về 120 px).
2. Tự kiểm: kích thước ba tấm đúng 1024×1024, 2048×2048, 1024×1024; không ô nào trống; không hình nào chạm mép ô; bốn góc mỗi ô có alpha = 0.
3. Ghi nhật ký vào `NHAT_KY_2026-12-01_VFX.md` ở thư mục gốc dự án (nhật ký của Codex): danh sách file, đường dẫn tham khảo đã xem, ô nào bạn thấy chưa đạt hoặc đã làm khác yêu cầu.
4. Trả lời ngắn bằng danh sách đó.

Thứ tự ưu tiên nếu không kịp hết: `projectiles.png` → `markers.png` → `impacts.png`. Tấm nào giao thì phải đủ ô; ô chưa vẽ để trong suốt và ghi rõ trong nhật ký.

## Kết quả (cùng ngày)

- Codex giao đủ 3 tấm (96 ô) trong `Assets/CatTanks/Resources/BattleVFX/`, 96 ảnh nguồn trong `ArtSource/BattleVfx/`, script ghép `Tools/BattleVfx/pack.cjs`, 3 ảnh xem trước trong `Captures/BattleVfx/`, nhật ký `NHAT_KY_2026-12-01_VFX.md`. Không đụng file nào ngoài phạm vi, không commit.
- Claude kiểm: kích thước đúng (1024, 2048, 1024), `pack.cjs verify` qua cả 96 ô, thứ tự ô khớp bảng, đạn quay mũi sang phải, vệt chém lồi sang phải, chevron chỉ sang trái, bụi có đáy ở giữa ô. Nét và màu khớp `rocket.png`. Không trả lại ô nào.
- Ghi chú hình: `web-ball` trông giống cuộn len hơn là tơ nhện; chấp nhận vì hợp chủ đề mèo, đổi sau nếu người dùng muốn.
- Claude viết `.meta` cho thư mục và 3 tấm ảnh (không mipmap, cỡ tối đa bằng cỡ gốc), 4 guid mới không trùng.

## Nối ảnh vào game (Claude)

- `Assets/CatTanksVfxKit/Runtime/BattleArtVfx.cs` (mới): mỗi tấm ảnh là một mesh, một lượt vẽ; cả trận thêm 3 lượt vẽ, không tạo GameObject cho từng viên đạn hay hiệu ứng. Mọi thứ tính lại mỗi khung hình từ trạng thái trận nên tạm dừng không lệch. Thiếu tấm nào thì phần đó dùng hình khối cũ; xoá thư mục `BattleVFX` là quay về hình cũ.
- `BattleView.cs`: tạo lớp trên khi bật chế độ web (mặc định của `Main.unity`), gọi ở vòng vẽ đạn, cầu xu và cuối khung hình.
- `WebCombatVfx.cs`: đạn đã có ảnh thì chỉ còn quầng sáng bên dưới; chỉ đạn nổ (`blast`) và trùm mới nổ lửa, các loại khác dùng chùm hạt theo màu vũ khí; thêm vòng báo điểm rơi cho cối và bom.
- `Battle.cs` (chỉ phần hiển thị, không đổi sát thương hay nhịp trận): `ImpactVisual` phân biệt plasma, trọng lực, chém, tơ; thêm sự kiện hiển thị cho xu bay, ném lồng (trúng/trượt), mồi nhử hiện/biến mất, quái được hươu hồi máu, lửa dung nham, húc; vụ nổ của Mèo cảm tử hiện trễ 0,25 giây để khớp lúc mèo lao tới (sát thương vẫn tính ngay).
- Nhịp 4 khung: chớp 12% thời gian, đỉnh 38%, vỡ 28%, tan 22% và mờ dần.

Kiểm tra: máy không có Unity. Đã biên dịch `Battle.cs`, `BattleArtVfx.cs`, `WebCombatVfx.cs`, `WebVfxBatch.cs` bằng `dotnet` với lớp giả lập API Unity, không lỗi. `BattleView.cs` chưa biên dịch thử (thêm 7 dòng gọi). Chưa chạy trong Unity, nên vị trí, cỡ và nhịp từng hiệu ứng cần xem lại trong trận thật.

## Còn mở

- Tia ion, bắn tỉa, sét, cột không kích vẫn là đoạn thẳng.
- Mèo trong đội bị đánh, bị đẩy lùi chưa có hiệu ứng.
- Kỹ năng của đối thủ trong Đấu trường chưa có hình.
