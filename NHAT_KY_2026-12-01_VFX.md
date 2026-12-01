# 01/12/2026 — Codex bàn giao BattleVFX

Đã tạo đủ 96 sprite raster bằng ImageGen tích hợp. Ba tấm PNG RGBA8 trong suốt dùng ô 256 × 256 px, đánh số từ trái sang phải rồi từ trên xuống dưới theo bản giao việc.

| Tệp Unity | Lưới và kích thước | Ảnh xem trước |
| --- | --- | --- |
| [projectiles.png](Assets/CatTanks/Resources/BattleVFX/projectiles.png) | 4 × 4, 1024 × 1024 px | [preview-projectiles.png](Captures/BattleVfx/preview-projectiles.png) |
| [impacts.png](Assets/CatTanks/Resources/BattleVFX/impacts.png) | 8 × 8, 2048 × 2048 px, 16 hiệu ứng × 4 khung | [preview-impacts.png](Captures/BattleVfx/preview-impacts.png) |
| [markers.png](Assets/CatTanks/Resources/BattleVFX/markers.png) | 4 × 4, 1024 × 1024 px | [preview-markers.png](Captures/BattleVfx/preview-markers.png) |

## Ảnh nguồn theo thứ tự ô

Các ảnh nguồn là bản cắt theo alpha ở độ phân giải gốc từ ImageGen. Tên trong danh sách có đuôi `.png`.

- [ArtSource/BattleVfx/projectiles/](ArtSource/BattleVfx/projectiles) gồm 16 tệp. `bullet`, `shell`, `pellet`, `fireball`, `mortar`, `bomb`, `plasma`, `gravity`, `ice`, `poison`, `saw`, `drill`, `claw`, `crystal`, `energybolt`, `spikeball`.
- [ArtSource/BattleVfx/impacts/](ArtSource/BattleVfx/impacts) gồm 64 tệp, hậu tố `-1` đến `-4` cho mỗi hiệu ứng. `hit-metal`, `blast`, `fire-hit`, `ice-shatter`, `poison-splash`, `plasma-burst`, `electric-zap`, `gravity-implode`, `slash`, `web-splat`, `death-poof`, `dust-puff`, `muzzle-gun`, `muzzle-cannon`, `muzzle-energy`, `portal`.
- [ArtSource/BattleVfx/markers/](ArtSource/BattleVfx/markers) gồm 16 tệp. `stun-star`, `frost`, `poison`, `burn`, `daze`, `warning`, `charge`, `rage`, `armor`, `heal-plus`, `rally`, `coin`, `cage`, `moon-cage`, `web-ball`, `kamikaze-cat`.

[Tools/BattleVfx/pack.cjs](Tools/BattleVfx/pack.cjs) cắt ảnh nguồn, ghép atlas, tạo ảnh xem trước và kiểm tra PNG. Script dùng Node.js và `pngjs` từ `Tools/ArtSlicer`. Chạy `npm ci --prefix Tools/ArtSlicer` nếu chưa cài dependency sẵn có. Sau khi thay ảnh nguồn của một ô, chạy `node Tools/BattleVfx/pack.cjs pack ArtSource/BattleVfx <thu-muc-atlas-moi> <thu-muc-preview-moi>` để ghép vào thư mục mới. Chạy `node Tools/BattleVfx/pack.cjs verify` để kiểm ba tấm bàn giao. Script từ chối ghi đè đầu ra.

## Tham khảo đã xem

- Trong dự án, xem `Captures/SimBattle/battle-stage-12.png` để đối chiếu tương phản nền đêm, HUD và dáng mèo. Xem `rocket.png`, `arrow.png`, `drone.png` trong `WebReference`, các icon `Coin`, `Battle`, `Boss` trong `IconRefresh` và hai icon `item-beastCage.png`, `item-moonCage.png` để lấy chuẩn nét viền, đơn giản hóa bề mặt và giữ dấu chân mèo. Toàn bộ sprite mới được vẽ trong ImageGen.
- Hình đạn và nguyên tắc tương phản. [Creating Projectiles in Unity](https://80.lv/articles/creating-projectiles-in-unity), [10 Design Tips from the League of Legends VFX Style Guide](https://www.vfxapprentice.com/blog/10-league-of-legends-vfx-design-tips). Liên kết PDF Riot trong bản giao việc chuyển hướng về trang chủ khi mở.
- Nhịp nổ, khói và mảnh bung. [Envato Tuts+](https://design.tutsplus.com/tutorials/how-to-animate-explosion-effects--cms-30960), [OpenGameArt](https://opengameart.org/content/2d-explosion-animations-2-frame-by-frame), [CraftPix](https://craftpix.net/product/cartoon-explosion-fx/), [Duc Vu](https://ducvu.gumroad.com/l/2d-fx-explosion-pack).
- Hướng chém, tia đầu nòng và dấu trạng thái. [Crescent slash](https://www.behance.net/gallery/204578491/2D-VFX), [Muzzle flash silhouettes](https://depositphotos.com/vector/cartoon-laser-gun-beam-futuristic-shot-effect-blaster-attack-alien-combat-weapon-rays-destructive-plasma-flow-566912230.html), [NovaSypher](https://novasypher.itch.io/status-effect-icon), [Kenney](https://kenney.nl/assets/particle-pack).

## Tạo ảnh và kiểm tra

- Prompt cho đạn và dấu trạng thái yêu cầu lưới 4 × 4, thứ tự đúng bảng, nền alpha thật, viền xanh đen, ít tông phẳng, điểm sáng nhỏ và chừa khoảng trống giữa các ô. Prompt cho đạn định hướng mũi sang phải. Prompt cho dấu trạng thái định hướng chevron sang trái và mèo phi công chéo xuống phải.
- Prompt hiệu ứng chia thành bốn lượt, mỗi lượt bốn chuỗi và mỗi chuỗi đủ bốn khung trên một hàng từ trái sang phải. Mỗi hàng mô tả riêng hình chớp, đỉnh, vỡ, tan và màu tương ứng. Xoáy trọng lực co lại, chém lồi sang phải, bụi có đáy giữa ô, chớp nòng phụt sang phải và chớp năng lượng dùng thang xám.
- Vẽ lại `claw`, `plasma`, `armor` và `moon-cage` để làm rõ mũi vuốt sang phải, cạnh vòng điện, vết xước khiên và màu bạc xanh lồng trăng. Tách các ô theo khoảng trống thật ở ảnh sinh, lọc alpha rác và bỏ viền xám nhẹ trên vài sợi tơ của `web-splat`. Chuẩn hóa đối xứng 180° từng pixel cho `saw`, `gravity`, `daze` khi ghép.
- Căn chớp nòng khung 1–2 tại `(32, 128)`. Ở khung 3–4, mảnh và khói tách ra, lệch về phải từ điểm nòng. Căn đáy của cả bốn khung bụi tại `y = 128`. Khung chớp của `poison-splash` giữ màu vàng chanh để nhận ra độc từ khung đầu. `fire-hit` giữ viền cam và lõi gần trắng.
- Đọc lại PNG từ thư mục Unity. Kết quả đủ 96 ô có ảnh, viền trong suốt tối thiểu 16 px quanh mỗi ô, alpha bốn góc bằng 0. Diện tích có trọng số alpha của khung tan lớn nhất bằng 11,8% khung đỉnh tương ứng, dưới ngưỡng 30%.
- Đã xem trên nền `#1c2147` và nền sáng `#f2f1eb`. Mỗi hàng xem trước gồm bản phóng và hàng hiển thị bên dưới theo kích thước trong bản giao việc. Chuỗi hiệu ứng được thu cả khung về 120 × 120 px để giữ tỉ lệ và khoảng trống của từng nhịp. Góc lao của mèo được căn theo trục tên lửa bằng mắt. Chưa chạy thử nhịp phát trong Unity.

Thay đổi của Codex chỉ gồm bốn thư mục bàn giao và nhật ký gốc này. Không tạo `.meta`, không commit hoặc push.

## Đợt 2 — tia và sét

- [beams.png](Assets/CatTanks/Resources/BattleVFX/beams.png) là atlas PNG RGBA8 trong suốt 1024 × 1024 px, gồm tám dải 1024 × 128 px theo thứ tự bảng giao việc.
- [ArtSource/BattleVfx/beams/](ArtSource/BattleVfx/beams) gồm `ion-a.png`, `ion-b.png`, `sniper.png`, `bolt-a.png`, `bolt-b.png`, `bolt-c.png`, `orbital-a.png` và `orbital-b.png`. Ảnh nguồn được cắt theo alpha từ tấm ImageGen tích hợp, giữ chiều rộng gốc 1254 px.
- [preview-beams.png](Captures/BattleVfx/preview-beams.png) có nền `#1c2147`. Cột trái giữ ô 1024 × 128 px ở tỉ lệ 1:1. Cột phải rộng 3072 px, chiều cao phần hình lần lượt 46, 46, 22, 70, 70, 70, 120 và 120 px. Đã xem thêm bản nền sáng `#f2f1eb`.
- [pack.cjs](Tools/BattleVfx/pack.cjs) có lệnh `node Tools/BattleVfx/pack.cjs pack-beams` để ghép hai tệp đầu ra và `node Tools/BattleVfx/pack.cjs verify-beams` để kiểm atlas. Lệnh `verify` kiểm cả atlas này khi có tệp. Để ghép lại, truyền thư mục nguồn, thư mục atlas mới và thư mục preview mới cho `pack-beams`. Script từ chối ghi đè đầu ra.

### Tham khảo hình dáng và nét

- Tham khảo hình sét gấp góc và dải sáng bên trong qua kết quả tìm ảnh. [Pearly Arts](https://pearlyarts.com/product/lightning-clipart/).
- Tham khảo vệt đạn thuôn từ vệt mỏng sang đầu sáng và cấu trúc thân tia dài. [Dmitry Kurbanau — VFX Portfolio](https://www.behance.net/gallery/50887867/VFX-Portfolio), [Designer_things — Cartoon laser gun beam](https://depositphotos.com/vector/cartoon-laser-gun-beam-futuristic-shot-effect-blaster-attack-alien-combat-weapon-rays-destructive-plasma-566912230.html), [Abstract Blue Energy Blast](https://wallpapers.com/png/abstract-blue-energy-blast-o1hfdkw1vzh27jna.html).
- Đối chiếu ba ảnh xem trước đợt 1, ảnh trận `battle-stage-12.png`, `rocket.png`, `arrow.png`, `drone.png` và icon `Battle.png` của dự án để khớp nét và tương phản nền đêm. Chỉ dùng ảnh xem trước đạn và va chạm của chính dự án làm mẫu phong cách trong ImageGen.

### Prompt ImageGen tích hợp

> Create ONE original square RGBA sprite atlas for a 2D cartoon game, using the attached images only as style references for crisp flat color and ink outlines. Eight very wide isolated horizontal strips in a single column, consistent spacing, centerlines at 6.25%,18.75%,31.25%,43.75%,56.25%,68.75%,81.25%,93.75% of the square height. Genuine transparent background and gutters. All strips extend to both side edges like an endless repeating section cut by canvas, horizontal center of individual rows at edges. Top to bottom: (0) thin continuous ion laser with deep blue-black #1b1630 outline, cyan #69efff shoulder and continuous white center, very subtle slow edge ripples, (1) same thickness ion with ripples shifted in phase and slightly wider white core, (2) very slender pale yellow and white sniper tracer; dim hairline tail at left, expands gently to brightest slim spear tip at far right, aim right, (3) lightning with flat lavender border, pale yellow band and white center, distinctly angular angular jagged path and one or two short attached forks, start and finish at exact same row center height, (4) same lightning colors but different zigzag path and one or two short forks, (5) third distinctly different lightning zigzag with one or two short forks, (6) thick continuous horizontal orbital column with very wide white center, bright aqua #87f7ff band, dark ink exterior, a couple slim long straight white highlights within aqua shoulder, (7) same thick orbital but narrower white core and relocated slim highlights. Thickness proportions within each row: ion 35%, tracer 17%, lightning entire envelope roughly 65%, orbital entire silhouette about 80%. Both ion frames and both orbital frames have identical cross-sectional thickness at left and right edges without caps. Only flat color and sharp edges, no glows, background fill, checkerboard, gradients except tracer getting slightly dimmer toward left, caps, round elements, floating particles, sparks, marks, typography, or extra objects. Wide horizontal shapes occupy full canvas width.

### Căn ảnh và kiểm tra

- Dọn alpha rác ngoài hình và quy màu raster về ba tông chính của từng loại. Dải bắn tỉa được cắt tới đoạn cuối còn màu sáng rồi giảm alpha về phía đuôi. Dùng viền oải hương `#b589e9` cho sét theo yêu cầu riêng của ba dải.
- Căn hai đầu của cả tám dải tại `y = 64`. Cả ba dải sét có lõi trắng tại đúng pixel đó ở hai mép. Hai cột đầu và cuối của từng dải ion và Không kích trùng từng pixel RGBA.
- Đọc lại PNG đã ghi. Lề alpha trên/dưới lần lượt là 41/41, 41/40, 53/53, 29/29, 29/29, 29/29, 10/10 và 10/10 px. Biên alpha của `ion-b` cao 47 px trong atlas do lệch 1 px khi căn mép, bản hiển thị 3× dùng 46 px. Hai dải Không kích dùng tối đa 108 px trong atlas để đủ lề, bản hiển thị 3× dùng 120 px. Đã kiểm lại cả ba atlas đợt 1 bằng `verify`.
- Chỉ thêm atlas, ảnh nguồn và preview đợt 2, rồi cập nhật script ghép và nhật ký theo bản giao việc. Chưa chạy trong Unity. Không tạo `.meta`, không sửa mã game, không commit hoặc push.

## Đợt 3

- Vẽ lại `ion-a.png`, `ion-b.png`, `orbital-a.png`, `orbital-b.png` trong [ArtSource/BattleVfx/beams/](ArtSource/BattleVfx/beams) và [web-ball.png](ArtSource/BattleVfx/markers/web-ball.png). Ghép lại [beams.png](Assets/CatTanks/Resources/BattleVFX/beams.png), [markers.png](Assets/CatTanks/Resources/BattleVFX/markers.png), [preview-beams.png](Captures/BattleVfx/preview-beams.png) và [preview-markers.png](Captures/BattleVfx/preview-markers.png). Các dải 2–5 và 15 ô dấu trạng thái giữ lại trùng từng pixel RGBA với atlas trước.
- Thêm [particles.png](Assets/CatTanks/Resources/BattleVFX/particles.png), [preview-particles.png](Captures/BattleVfx/preview-particles.png) và 16 ảnh nguồn trong [ArtSource/BattleVfx/particles/](ArtSource/BattleVfx/particles). Thứ tự từ ô 0 là `smoke-1`, `smoke-2`, `smoke-3`, `smoke-4`, `casing`, `dust-a`, `dust-b`, `ember`, `ice-shard`, `bubble`, `plasma-spark`, `star`, `hex-shard`, `exhaust`, `rubble`, `hit-spark`.
- Thêm [shield.png](Assets/CatTanks/Resources/BattleVFX/shield.png), [preview-shield.png](Captures/BattleVfx/preview-shield.png) và [ảnh nguồn lá chắn](ArtSource/BattleVfx/shield/shield.png). Phần hình tròn có khung bao 488 × 488 px, chừa 12 px quanh ảnh. Bản xem trước kéo toàn bộ ảnh vào khung 410 × 660 px trên mảng tím `#6f4a7f`, giữ cả lề alpha của texture.
- Cập nhật [pack.cjs](Tools/BattleVfx/pack.cjs). Chạy `node Tools/BattleVfx/pack.cjs verify` để kiểm sáu atlas. Các lệnh `pack-beams`, `pack-markers`, `pack-particles`, `pack-shield` nhận lần lượt thư mục nguồn, thư mục atlas và thư mục preview. Dùng thư mục đầu ra mới khi ghép lại vì script từ chối ghi đè. Thêm đối số `light` để tạo preview nền sáng.

| Dải | Phần hình thực tế | Lề trên và dưới | Chiều cao bản kéo ngang 3× |
| --- | ---: | ---: | ---: |
| 0 — `ion-a` | 84 px | 22 px | 84 px |
| 1 — `ion-b` | 84 px | 22 px | 84 px |
| 6 — `orbital-a` | 108 px | 10 px | 120 px |
| 7 — `orbital-b` | 108 px | 10 px | 120 px |

Hai đầu mỗi dải vẽ lại chạm mép và trùng từng pixel RGBA. Với Không kích, giữ 120 px cho bản xem ở độ dày hiển thị của đợt 2 và dùng 108 px cho ảnh atlas. Khung A có bốn hạt hình thoi, khung B có ba. Tấm hạt 512 × 512 px đủ 16 ô, lề mỗi cạnh ≥ 10 px, góc ô alpha 0. Chọn cỡ xem khói 30, 50, 47 và 35 px theo chiều dài lớn nhất để thấy nhịp nở và tan. Vẽ lại riêng khung 3 để lỗ trong suốt vẫn đọc được ở 47 px. Preview đặt bản gốc từng ô 128 px phía trên và bản cỡ hiển thị phía dưới. Phần mặt xanh lơ của `hex-shard` có alpha 191 ở vùng tô phẳng để nhìn xuyên qua, giữ viền sáng và vết nứt đậm.

Kiểm tra cả nền `#1c2147` và nền sáng `#f2f1eb`. Lá chắn có 116 tâm vùng tổ ong qua phép kiểm alpha 0 và đúng 5 vùng nhấn trắng xanh tô đặc gần vành. Đối chiếu SHA-256 xác nhận chỉ 9 PNG được chỉ định thay đổi trong ba thư mục ảnh. Đã kiểm bằng script và xem preview, chưa chạy trong Unity. Không tạo `.meta`, sửa mã game hay commit.

### Tham khảo hình dáng

- Tia năng lượng với mép nhọn phân lớp. [Designer_things trên VectorStock](https://www.vectorstock.com/royalty-free-vector/cartoon-laser-gun-beam-alien-combat-weapon-rays-vector-45346256), [Abstract Blue Energy Blast](https://wallpapers.com/png/abstract-blue-energy-blast-o1hfdkw1vzh27jna.html).
- Các tia tơ tỏa từ tâm và cầu nối cong giữa các tia. [Canva — Toile d’araignée dessin](https://www.canva.com/fr_fr/elements-graphiques/s/toile-d-araignee-dessin/).
- Hình bóng hạt ở cỡ nhỏ và nhịp tách cụm khói. [Kenney — Particle Pack](https://kenney.nl/assets/particle-pack), [Sinestesia — 2D Explosion Animations #2](https://opengameart.org/content/2d-explosion-animations-2-frame-by-frame).
- Lưới lục giác và vành lá chắn. [CooGee — Sci-fi Shield Effect](https://booth.pm/ja/items/5290026), [ProductionCrate — Sci-fi Forcefield](https://footagecrate.com/search/sci-fi-forcefield-1-full).
- Đối chiếu nền trận 12, `rocket.png` và preview đạn, dấu trạng thái, tia của CatTanks. Ảnh đưa vào ImageGen để tham chiếu nét đều lấy từ dự án.

### Prompt ImageGen tích hợp

<details>
<summary>Năm prompt gốc</summary>

**Bốn dải tia**

> Original CatTanks 2D cartoon game sprites. Genuine transparent RGBA, clean hard edges, bold blue-black #1b1630 ink, two to three simple flat colors plus highlight, no shadows/glow/text. Reference is for style only. A production raster atlas of FOUR isolated continuous horizontal energy beam strips stacked in a SQUARE image, centerlines at 12.5%,37.5%,62.5%,87.5%. Every strip runs completely off BOTH left and right canvas edges, like straight plasma ribbon running the full width, no caps, same thickness at both ends, visibly transparent gutters. Crisp straight horizontal generous white core. Top two bands are ion laser frames A and B, max height ~13% of total image each. White thick core, electric vivid cyan #69efff shoulders, dark outline, just THREE or FOUR widely spaced very pointed short licking flame teeth on each edge, asymmetrical horizontally, shift their locations between the frames. Bottom two bands are stronger thicker orbital strike frames A and B, max height ~18% of full image, white very wide central core edged with bright aqua #87f7ff then deeper blue-teal then dark ink. Jagged attached flame-like spikes on outlines, several elongated subtle ice white strokes and exactly 3–4 tiny turquoise diamond flecks spaced widely INSIDE the white core, change the locations between A and B. Translucency only outside the four strips. Do not terminate the beams in a point, do not draw explosions or emitter.

**Cục tơ nhện**

> Original CatTanks 2D cartoon game sprites. Genuine transparent RGBA, clean hard edges, bold blue-black #1b1630 ink, two to three simple flat colors plus highlight, no shadows/glow/text. Reference is for style only. One sticky spider silk projectile moving horizontally right. A single chunky asymmetrical ivory droplet blob, rounded bulky end at right with ragged pointed rear at left. On the face draw unmistakable spiderweb cells, a sparse radial web with strongly visible inward-curving cross bridges, only 5 spokes and 2 tiers, organically stretching with the surface. Four to five thin separated ivory sticky silk filaments streaming far left with sparse sticky small droplets alongside, analogous to a fast projectile. Cream white main surface, muted taupe web lines and dark ink silhouette. The silhouette should read as an irregular wet droplet of web, never a sphere of string or wound yarn. Isolated fairly wide sprite centered with plenty of alpha margin. No spider, no text, no extra icons.

**Tấm hạt**

> Original CatTanks 2D cartoon game sprites. Genuine transparent RGBA, clean hard edges, bold blue-black #1b1630 ink, two to three simple flat colors plus highlight, no shadows/glow/text. Reference is for style only. One square 4 by 4 sprite sheet with exactly 16 separate sprites, centered precisely one per equally sized quadrant cell and at least 15% clear space inside each cell. Same rendering simplicity at 16–50 pixels. No gridlines, no labels. Row 1 left to right is a four-frame animation of the same grayscale white/light gray cartoon rocket trail smoke: (0) small round solid puff, (1) biggest soft lobed dense cloud, (2) wispy disintegration consisting of two to three puffs and an actual transparent hole, (3) two small thin curved trailing smoke wisps with lots of empty space. Preserve their relative scale. Row 2: (4) short brass spent cartridge casing lying perfectly horizontal, dark clearly visible hollow open end, gold orange with one white shine; (5) small light tan dust puff with exactly two rounded lobes; (6) similar tan dust puff with three rounded lobes plus tiny pebble; (7) tiny pointed orange ember teardrop, yellow center. Row 3: (8) pointed angular triangular pale blue ice fragment with white facet; (9) single round yellow-green lime poison bubble with single white highlight; (10) sharp diamond-like four-point turquoise plasma sparkle with white center; (11) four-point golden yellow star with WHITE center. Row 4: (12) single ice cyan hexagonal shield fragment with one small crack and light inner edge; (13) VERY WIDE orange exhaust horizontal teardrop, ROUND RIGHT end and LONG STRAIGHT POINTED LEFT taper, yellow-white center; (14) cluster of three separate angular grey-brown stones; (15) golden-white very thin horizontal lance-shaped hit spark, long flattened diamond with small orange border. Use only alpha-transparent free space between all sprites, no marks between cells.

**Lá chắn**

> Single original CatTanks cartoon game VFX sprite, precisely square canvas with centered face-on PERFECT CIRCLE filling 94% of width and height. On a genuine transparent background. Circular thick solid bright cyan #79efff rim with blue-black #1b1630 exterior and interior dark outlines, clean flat colors, hard crisp edges. Within circle a continuous honeycomb network of REGULAR HEXAGONS with thin pale cyan strokes, flat face-on, completely covering the inside and physically clipped at the rim with no outside bits. Around 9–10 hexagons across center row, enough actual holes to see the game world through. The polygon interiors are ACTUAL EMPTY ALPHA ZERO CUTOUTS, including central hexagon, like a wire mesh screen. EXACTLY five separated solid pale-white aqua hexagonal inlays distributed at the outer edges just inside the rim, one near top left, one upper right, one middle left, one lower right, one low left. Only the absolute minimum of detail, no glass fill/tint, gradients, glow, lighting, shadow, decorations, no emblems or objects behind the circle. Transparent interior cutouts and transparent exterior, with opaque strokes and five opaque cell highlights. Vector-like sharp raster game effect.

**Khói khung 3**

> Create one ORIGINAL 2D cartoon CatTanks video game particle, matching the attached smoke reference only in style and color. This is frame 3 of the same grayscale rocket smoke dissipating. The largest upper-left smoke fragment is a soft lumpy almost round compact CLOSED RING shaped like a little irregular cloud with one LARGE genuinely TRANSPARENT cutout hole right through its center, visibly looks like smoke punched through. Draw crisp outlines around BOTH outer AND inside edges of the cloud ring. Beside it at lower-right are two clearly separated much smaller rounded puff clusters. The big ring and the two smaller pieces together form a compact balanced group with generous transparent margin. Flat pale gray violet fill with light grey underside and one white highlight, same flat amounts and bold deep navy-black #1b1630 perimeter on all pieces as the reference. Transparent RGBA actual alpha zero in the inner hole AND outside, no checkerboard, matte, opacity haze, glow, text, any other objects. Readable when shrunk to approximately 46px, especially the donut hole. Centered, near square framing, all material contained in canvas.

</details>
