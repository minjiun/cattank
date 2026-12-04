# 2026-12-04 — Ảnh UI Gọi đồng đội và Bản đồ chiến dịch

Đã tạo 20 ảnh cho Unity và lưu 20 ảnh PNG nguồn được chọn từ ImageGen tích hợp. Các ảnh nguồn là bản xuất từ công cụ, được đối chiếu SHA-256 với bản gốc. Tham chiếu gồm ba ảnh màn hình hiện tại, `Commander.png` và 20 ảnh `StagePreviews`, ghép hai nền trận liên tiếp cho mỗi vùng.

## File giao

- `Assets/CatTanks/Resources/Art/Interface/Summon/` chứa bốn ảnh và `layout.txt`.
- `Assets/CatTanks/Resources/Art/Interface/Map/` chứa mười ảnh vùng và sáu sprite.
- `ArtSource/Summon/` và `ArtSource/Map/` chứa ảnh nguồn PNG tương ứng theo tên.
- [Bảng xem chung](Captures/Codex/2026-12-04-goi-meo-ban-do.png) có kích thước 1720×2580 px. Bảng hiển thị từng PNG trên nền tối và nền sáng. Bản phối vùng 02 dùng đúng khung 828×660 px, với năm mốc, đường đá dấu chân và ghim mèo ở kích thước hiển thị trong giao việc.

| File dùng trong Unity | Kích thước giao (px) | Kích thước PNG nguồn (px) |
| --- | ---: | ---: |
| `Summon/Stage.jpg` | 1302×1320 | 1240×1269 |
| `Summon/Swirl.png` | 512×512 | 1254×1254 |
| `Summon/Glow.png` | 512×512 | 1254×1254 |
| `Summon/Rays.png` | 512×512 | 1254×1254 |
| `Map/NodeOpen.png` | 256×256 | 1254×1254 |
| `Map/NodeDone.png` | 256×256 | 1254×1254 |
| `Map/NodeLocked.png` | 256×256 | 1254×1254 |
| `Map/NodeBoss.png` | 256×256 | 1254×1254 |
| `Map/PathStep.png` | 96×96 | 1254×1254 |
| `Map/CatMarker.png` | 256×300 | 1159×1358 |
| `Map/region-01.jpg` | 1242×990 | 1405×1120 |
| `Map/region-02.jpg` | 1242×990 | 1405×1120 |
| `Map/region-03.jpg` | 1242×990 | 1404×1120 |
| `Map/region-04.jpg` | 1242×990 | 1405×1120 |
| `Map/region-05.jpg` | 1242×990 | 1405×1120 |
| `Map/region-06.jpg` | 1242×990 | 1404×1120 |
| `Map/region-07.jpg` | 1242×990 | 1404×1120 |
| `Map/region-08.jpg` | 1242×990 | 1405×1120 |
| `Map/region-09.jpg` | 1242×990 | 1404×1120 |
| `Map/region-10.jpg` | 1242×990 | 1405×1120 |

## Hậu kỳ và kiểm tra

- Đo lòng cổng trên `Stage.jpg` đã xuất. Biên ngang ở giữa xấp xỉ x=354–941, biên dọc ở giữa xấp xỉ y=194–767. Dùng đường kính trung bình làm tròn đến 10 px. File `layout.txt` ghi đúng một dòng.

```text
portal cx=648 cy=481 d=580
```

- Xuất 11 JPG RGB ở chất lượng 88. Kiểm tra chín PNG RGBA trên hai nền, kiểm tra màu trắng thuần ở mọi pixel có alpha của `Glow.png` và `Rays.png`. Làm đều độ suy giảm alpha theo bán kính cho `Glow.png` và loại màn sương alpha mỏng còn lại giữa các tia của `Rays.png`.
- Dùng bản tạo lại cho `NodeOpen.png` và `Rays.png`. Ở `NodeDone.png`, khôi phục alpha đục và làm phẳng màu lục ở giữa mặt bệ vì ảnh nguồn do công cụ tạo vẫn có vệt alpha. Giữa `NodeBoss.png` còn sắc độ đỏ sẫm nhẹ. Số bệ trùm vẫn đọc rõ ở cỡ 150×150 px trong bảng xem.
- `Stage.jpg` được tăng nhẹ từ nguồn 1240×1269 lên 1302×1320. Phần lát sân hoàn toàn trống chiếm khoảng một phần ba chiều cao và tâm, cỡ lòng cổng bám sát thông số yêu cầu. Vùng 06 là vùng sáng nhất do địa hình tuyết. Đã xem bản phối tĩnh, phần chạy trong Unity chưa được kiểm thử.
- Không tạo `.meta`, không sửa code, prefab hay catalog, không commit và không push.

## Prompt đã dùng

Ảnh màn Thành mèo là tham chiếu thiết kế vòm cho `Stage`. `Commander.png` là tham chiếu nhân vật cho `CatMarker`. Mỗi vùng dùng hai JPG nền trận theo đúng thứ tự trái và phải. Các prompt dưới đây là bản dùng cho ảnh đã chọn.

<details>
<summary>Gọi đồng đội và các sprite bản đồ</summary>

**Stage**

Reference is our CatTanks interface, use only the design language of the gray violet paw arch in top left card. Create full-bleed almost-square raster game background, 1302:1320. Front-on night courtyard of a cute cat fortress, stylized 2D mobile game with thick near-black outlines, saturated purple-blue cel shading. Very large ROUND inner aperture like a stone ring portal, exactly centered at 50% across and 36% down, diameter 46% of full width, dark nearly uniform midnight purple interior with at most 4 dim tiny stars. No active magic inside. Segmented chunky gray-violet masonry, keystone with pale violet cat paw emblem, framed above and beside by deep blue fortress backdrop, small warm lanterns and violet paw banners at far edges. Ground starts at 65% canvas height, fill bottom 35% with vacant flat softly lit blue-violet stone paving, broad shallow perspective surfaces, room for cats to land. No characters, letters, UI, border. Portal interior centered at y=36% and clearly visible entire circular boundary.

**Swirl**

A single circular magical portal vortex FX texture for a cute 2D game, on genuinely transparent alpha, no floor or shadow. Perfectly centered circular silhouette viewed straight on, symmetrical in weight and centered on exact canvas center, no tilt. Saturated violet, hot pink and teal spiral bands winding in toward small white core, each rounded graphic band, expressive curved motion; feather off outside into fully transparent soft outer edge. Outer effect fills 92% of square, safe margin. No hard outline, no isolated particles, no labels.

**Glow**

One centered pure white circular smooth radial glow game VFX sprite on genuine transparent alpha. Fully white RGB color at all visible pixels, alpha highest at the exact center, monotonically and smoothly falls off evenly to zero at edge of a circle nearly filling square. Round symmetrical soft smooth falloff only, no discernible rings, no halo outline, no texture, no sparkles, no grey color, no shadow. It will be tinted in a game engine.

**Rays**

A perfectly square 1:1 isolated alpha-only white cartoon radial burst sprite, exactly centered. SINGLE COLOR WHITE. Draw 14 clean bright tapered-edged wedge beams, seven long and seven short alternating, emanating from the centered white point. The sides of each wedge are straight; their tips fade with their own alpha smoothly away from the center, strongest near center. Between wedges the image is completely empty clear transparent alpha throughout, like an isolated vector sunburst. No overall background glow, cloud, mist, haze, texture, ambient illumination, gray values, ring, or background of any kind. As clean as a game engine texture, visibly distinct rays. Square with clear alpha margin on all sides.

**NodeOpen**

Remove every bit of dark blurry marking from the upper face of this exact gold stone pedestal. Apply a flat consistent bright golden amber fill to the entire inner ellipse all the way to the narrow pale yellow rim. Upper oval uniformly vivid amber like solid cel paint, no shadow gradient, no dark center, no icon, no pattern. Keep the existing pale rim light, 45 degree perspective, geometry, stone sides, dimensions, original thick clean outline and transparent alpha outside. Artwork of one stage node. Empty top is essential.

**NodeDone**

Make the jade-green completed state of this same CatTanks stone pedestal sprite. Keep exact disc perspective, proportions, thick side facets and outline. Replace gold face with vivid solid jade enamel, an UNIFORMLY OPAQUE flat jade ellipse throughout, including dead center. Jade face perfectly smooth even solid paint from edge to edge. Bright mint jade thin rim, deeper blue-green stone sides. Add one SMALL emerald flag with a cream paw at the REAR EDGE of the disk, projecting upward with a short pole, behind the disk's surface. Keep all of front and all of center face clear, every pixel on the face fully opaque. No center outlines, no center shadows, no texture, no center symbol. True transparent alpha OUTSIDE the pedestal and the little flag only. Square icon centered.

**NodeLocked**

Use case stylized-concept, a single isolated CatTanks campaign map UI sprite on genuinely transparent alpha. Flat cute hand-drawn 2D game icon with thick near-black outline and solid cel shadows, centered, square safe margins, no lettering or numerals or cast shadow, bold clean simple geometry. One squat round stone stage pedestal, fixed camera 45 degrees down, ellipse top whose height is about 65% of width, chunky thick slab visible along front. Overall disk fills 88% of square width. Smooth unobstructed flat center for white stage number overlay, any motif remains at very edge. Dark muted gray-violet upper face, dark slate-purple edge, a little translucent lavender haze hugging only lower sides. Empty smooth upper face, no padlock.

**NodeBoss**

Use case stylized-concept, a single isolated CatTanks campaign map UI sprite on genuinely transparent alpha. Flat cute hand-drawn 2D game icon with thick near-black outline and solid cel shadows, centered, square safe margins, no lettering or numerals or cast shadow, bold clean simple geometry. One squat round stone stage pedestal, fixed camera 45 degrees down, ellipse top whose height is about 65% of width, chunky thick slab visible along front. Overall disk fills 88% of square width. Smooth unobstructed flat center for white stage number overlay, any motif remains at very edge. Deep crimson upper face, warm antiqued gold narrow rim and dark red rugged stone front, pair of curved short charcoal horns at far left and right. Form reads as regal menacing final-stage marker, large clean disk face remains unobstructed.

**PathStep**

Use case stylized-concept, a single isolated CatTanks campaign map UI sprite on genuinely transparent alpha. Flat cute hand-drawn 2D game icon with thick near-black outline and solid cel shadows, centered, square safe margins, no lettering or numerals or cast shadow, bold clean simple geometry. One flattened round beige-ivory stepping stone in 45-degree view, sculpted chunky edge with dark charcoal thick outline and slightly darker ivory sides. Center graphic is one clearly visible dark umber embossed cat paw print. Almost white flat top for game color tint. Reads immediately at 26 pixels.

**CatMarker**

Use case stylized-concept, a single isolated CatTanks campaign map UI sprite on genuinely transparent alpha. Flat cute hand-drawn 2D game icon with thick near-black outline and solid cel shadows, centered, square safe margins, no lettering or numerals or cast shadow, bold clean simple geometry. Single golden orange teardrop-shaped map pin centered in 256:300 portrait framing with lower tip pointing straight down at center, very close to bottom edge. Thick near black outline. Inside the round upper pin show ONLY the smiling face of the orange tabby from the attached CatTanks Commander character reference, cheek stripes and cream muzzle. Give him golden aviator goggles with rich blue lenses resting on his forehead with dark navy aviator cap. Friendly happy face, bold simple shapes, centered. No torso or props.

</details>

<details>
<summary>Mười vùng chiến dịch</summary>

**Phần chung**

Use case stylized-concept. Single full-bleed landscape background plate for CatTanks campaign region map, aspect 1242:990 (5:4). Render an oblique top-down adventure world map with camera about 55 degrees above ground. Ground fills the full frame, with a periphery of raised landforms. Keep center 60 percent as a wide calm continuous ground surface with scarcely any objects and weak tonal contrast so the game can overlay five gold pins with white numbers. Place large objects near four outer edges and corners only. Render two connected biomes, smoothly blending left to right with no seam. Reference image 1 provides the left biome landmarks/palette, image 2 right biome. Translate them from side view to an overhead map. Maintain original CatTanks bold 2D shapes, smooth near-black contours and flat cel shadows, attractive clear silhouette, restrained medium-dark values and moderate saturation. No glaring bright white, no drawn trail, path, road, rail, steps, course lines, stage markers, pins, flags, labels, text, numbers, border, compass, UI, people or living animals. Environments only.

**region-01** — `stage-01.jpg` và `stage-02.jpg`

Left edge: glacial teal waterfall, pine forests and timber lookout towers, weathered stone aqueduct on high bank under a bluish full moon. Right edge: rolling cyan hills and little warmly lit windmill hamlet amid low fences, a crescent moon motif expressed only as a night lighting palette. Quiet slate-teal meadow across the middle.

**region-02** — `stage-03.jpg` và `stage-04.jpg`

Left: dense blue-green forest, giant twisting oak with giant roots and tiny blue flowers at upper-left border. Right: ancient violet-gray carved stone gate, fragments of a low aqueduct, moonlit mossy stones on outer border. Major palette deep emerald and midnight blue. Center quiet shaded grass and soft topography.

**region-03** — `stage-05.jpg` và `stage-06.jpg`

Left: fossil badlands with an oversized fossilized ribcage and skull, violet purple dusk and thin glowing seams restricted to lower-left edge. Right: terracotta mesa canyon and rust sandstone arches, dusty muted reddish dusk palette. Big empty soft mauve-brown sandstone flats through the middle. No living monster.

**region-04** — `stage-07.jpg` và `stage-08.jpg`

Left: abandoned moonlit machine yard at edge, pair of large cogs mounted on timber, cranes and amber lamps, navy iron blue and muted ochre. Right: purple mushroom marsh at edge with broad caps, jade reeds, still lily pool and hanging moss. Center is a huge quiet flat violet-blue damp lawn, no planked walkway.

**region-05** — `stage-09.jpg` và `stage-10.jpg`

Left: turquoise and lilac crystal outcrops, terraced rocks and waterfalls hugging the left margin under blue aurora glow. Right: muted blood-red wasteland with deep crimson mesas and warm maroon moonlit atmosphere. Broad dim dusty violet central basin blending blue to burgundy. No boss or figures.

**region-06** — `stage-11.jpg` và `stage-12.jpg`

Left: snow covered evergreen slopes along edges, blue glacial shelves and distant snow-capped ridges with aurora tones. Right: cobalt ice-cavern mouth at outer edge with hanging icicles and wooden mine hoist under amber lamps, omit rails. Low-contrast periwinkle snowy middle, no white glare.

**region-07** — `stage-13.jpg` và `stage-14.jpg`

Left: humid lush jade woods, enormous mossy orange brown trunk at the edge, orange mushrooms, soft sea-green lighting. Right: eerie violet grove with angular leafless trees and ochre grass tufts along borders, violet moon glow. Middle is a dark smooth grassy transition, green to purple. Trees frame periphery.

**region-08** — `stage-15.jpg` và `stage-16.jpg`

Left: dark teal thunderstorm jungle with scarred boulders and small teal cascades far from center, shaded saturated greenery. Right: moonlit indigo castle ramparts at right and top edge, squared towers with tiny warm windows. Broad quiet bluish-green lowland in center. No creature or banners.

**region-09** — `stage-17.jpg` và `stage-18.jpg`

Left: violet misty mountain pass with towering smooth slate cliffs and umbrella pines on outer ridges. Right: fortified moonlit navy-and-gold cat city at the edge, warmly lit golden paw gate and squat towers. Open deep mauve stone valley through middle, level and quiet. No cannons or flags.

**region-10** — `stage-19.jpg` và `stage-20.jpg`

Left: turquoise moonlit mossy pale ruins with rounded broken arches and sparse fallen pillars along edges. Right: sinister deep-magenta obsidian caldera with jagged hooked rock formations at outer edges, purple moonlight and subtle violet glow. Muted dark teal-to-plum central lowland, no creature or lava river.

</details>

## Đợt 2 — Tranh Thành mèo, banner và cửa sổ giải thích

Dùng ImageGen tích hợp để vẽ tám tranh CatTanks. Nét viền, màu và dáng mèo dựa trên `TownHubArtwork.png`. Cổng Thành mèo bám mẫu `Summon/Stage.jpg`. Rương AFK, sói và lồng bắt quái dùng mẫu tương ứng trong `Resources/Art`. Đã đối chiếu các màn chụp Thành mèo, Đấu trường, Tiếp tế, Quái thú, Rương AFK, Tạm dừng và Gọi đồng đội.

| File trong `Assets/CatTanks/Resources/Art/Interface/` | Kích thước giao (px) | File nguồn | Kích thước nguồn (px) |
| --- | ---: | --- | ---: |
| `Town/Town.jpg` | 1350×2055 | `ArtSource/Town/Town.png` | 885×1777 |
| `Banners/Arena.jpg` | 1284×483 | `ArtSource/Banners/Arena.png` | 2046×769 |
| `Banners/Shop.jpg` | 1302×156 | `ArtSource/Banners/Shop.png` | 2172×724 |
| `Banners/Monsters.jpg` | 1290×252 | `ArtSource/Banners/Monsters.png` | 2172×724 |
| `Banners/Afk.jpg` | 1182×387 | `ArtSource/Banners/Afk.png` | 2170×725 |
| `Banners/Pause.png` | 456×456 | `ArtSource/Banners/Pause.png` | 1254×1254 |
| `Help/Guide.png` | 420×420 | `ArtSource/Help/Guide.png` | 1254×1254 |
| `Help/Capture.jpg` | 1140×360 | `ArtSource/Help/Capture.png` | 2231×705 |

Đã đo hộp bao trên bố cục đã xuất ở hệ tọa độ 1350×2055. Các khung tính phần công trình và phụ kiện gắn với công trình. Tường thành cạnh cổng, đèn đứng rời cạnh quầy và phần đất dành cho bảng tên nằm ngoài hộp. Cả ba hộp không giao nhau và còn ít nhất 170 px từ đáy hộp đến mép dưới ảnh.

```text
summon x=190 y=137 w=562 h=458
shop x=505 y=783 w=765 h=380
arena x=47 y=1376 w=774 h=456
```

[Bảng xem chung](Captures/Codex/2026-12-04-tranh-minh-hoa.png) có kích thước 1832×1608 px. Thành mèo hiển thị ở 900×1370 px với ba khung đỏ đọc từ `Town/layout.txt`. Các tranh còn lại đúng cỡ hiển thị ghi trong giao việc. Hai sprite được kiểm trên cả nền sáng và nền tối.

- Chọn bản Thành mèo có dải lát đá rộng hơn dưới ba công trình. Bản nguồn dọc hẹp hơn khung yêu cầu, nên đã cắt bớt phần nền phía dưới và nới tỷ lệ ngang khi xuất. Vị trí và chiều cao các công trình khác nhẹ so với hộp ước lượng trong giao việc. Game lấy vùng chạm và vị trí bảng tên từ số đo thực tế.
- Tạo lại `Shop.jpg` và `Monsters.jpg` với cụm nhân vật nhỏ hơn, sát phải, rồi lấy dải ngang từ nguồn để giữ đủ nhân vật và vùng chữ tối. Tạo lại `Afk.jpg` để đưa rương đồng hồ ra giữa. Cắt viền sáng phía trên và dưới của ảnh nguồn khi xuất.
- Xuất sáu JPG RGB chất lượng 88. `Capture.jpg` được xuất thành ba ô 380×360 px với hai vạch tối rộng 6 px ở x=377–382 và x=757–762. `Pause.png` và `Guide.png` giữ alpha từ ImageGen.
- Đã kiểm tra kích thước, định dạng, alpha, hộp bao và SHA-256 của tám bản nguồn so với đầu ra ImageGen. Đã xem bản phối tĩnh ở cỡ hiển thị. Chưa chạy các màn trong Unity. Không tạo `.meta`, không sửa code, prefab hay catalog, không commit và không push.

<details>
<summary>Prompt ImageGen cho đợt 2</summary>

**Town**

Use case stylized-concept. Create a NEW full-bleed portrait 1350:2055 (roughly 2:3) CatTanks game environment of a blue-violet cat town at night, oblique top-down idle game view. First image is style and character reference only: reproduce the clean very thick near-black ink, saturated color, simple cel shadows, chubby cute cats; ignore all interface in the reference. Second image is exact lavender stone circular portal architecture and navy-violet evening palette; draw its three stairs, paw keystone, masonry, now lit by a vivid lavender magic spiral. One continuous town with a single dark low-detail cobblestone winding S-road, three HUGE distinct buildings in a carefully controlled zigzag. Coordinates refer to the complete 1350x2055 canvas: portal including steps x80 to 700 y140 to 780, with 1–2 little cats at the sides of the steps. Supply store x680 to1280 y750 to1310, bold striped awning, wooden paw crates, open gold chest brimming with gems, round gray-white aviator-goggle merchant waving. Round stone mini-colosseum x110 to890 y1320 to1885, red flags, torches, golden cup above entrance, a subtle monster silhouette peeking from inside wall. VERY IMPORTANT: each building must have a low contrast almost blank 560px wide by 170px tall uninterrupted flat lane immediately below the feet of that building, at approximately x110–670 y780–950, x700–1260 y1310–1480, x220–780 y1885–2055. Keep these horizontal areas clear of objects, stairs, ledges, high contrast details, silhouettes, cats, lights and props. Labels get overlaid separately. Keep the upper/lower 60px quiet. Subdued small homes, trees, lanterns, wall, and a few cats confined to other areas. Let the three attractions dominate. Rollout landscape style with large readable shapes. No lettering, no numbers, no UI, no labels, no plaque, no frames, no border, no panels.

Prompt cho bản chỉnh được chọn

Refine the attached original CatTanks portrait painting into a production vertical town-map plate, full-bleed 1350×2055, same bold black lines, distinct zigzag layout for the EXACT SAME THREE nice landmarks and dark indigo town and stone path. This is an overhead oblique view of the same buildings. Preserve purple spiral stairway portal with its two cats, striped awning with goggle merchant and chest, round colosseum with trophy and red flags and a shadow monster. Main change: UI needs quiet rectangular stretches of empty ground at the feet of each building. Keep the actual buildings a little more vertically compact within their same staggered positions. Shift the portal top down slightly to a y=100–140 safety margin, bring the shop a little away from the right edge, and add 15% more height to EACH quiet ground area by compacting the buildings. Each quiet ground area has at least 170 pixels / 8.3% of TOTAL image height, and at least 570 pixels / 42% width centered on its building. Be sure to leave blank land for that whole rectangle directly below the lowest building feature. First quiet area under portal near x=110–680 y=665–835; second under shop near x=705–1275 y=1170–1340; third under colosseum near x=160–730 y=1800–1970. Make these areas feel like plain matte paving effortlessly continuous with the surrounding landscape, with no visible oval boundaries, sign boxes, or other artificial borders. Keep shop and arena silhouettes from intersecting any of the 3 negative space rectangles. Floor and quiet areas medium dark muted blue-violet. Reduce background accent saturation and brightness by a bit, especially small houses, so the landmarks take precedence. No text, UI, lettering or numerals. Do not crop the base of any of the three structures. Keep the beautiful saturation and charm of the source, build width and bold outlines. Portrait, never a horizontal or a triptych.

**Arena**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Night inside a small CatTanks colosseum, 2.66:1 landscape banner. Very deliberate negative space: almost all clear sandy arena floor in deep charcoal purple fills bottom 55% right through the edges. Entire right 2/3 must be very dark indigo with low contrast and few details throughout because white UI is overlaid; distant spectator cats are faint silhouettes in the narrow upper-left stands and along the upper rim in shadow, a couple subdued red flags near top left, two soft diagonal muted spotlights fading out by the center. No main cat, no foreground character. Keep visual interest and softest lighting predominantly upper left, with roughly even midnight values over the whole right side and floor.

**Shop**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Ultra-wide horizontal shop-header artwork, final aspect 8.35:1. Output widest canvas available. Place ALL key right-side objects entirely INSIDE the central 34% of the canvas vertically, so the final image can be sliced horizontally through the midpoint into a very short strip. In the rightmost 1/3 only, a little round gray-white cat merchant poking its aviator-goggled head over a long wooden supply counter beside a small open purple gem chest and stack of gold coins. Cat head, gems, and coins should fit together side-by-side, in a tight single horizontal row at the exact middle of image height. Left 2/3 is nearly empty, dark blue-violet wood grain counter and nearly indistinct shelving, no bright areas or objects on the left. Full-bleed dark shop interior. No symbols except a paw if visible.

Prompt cho bản chỉnh được chọn

Edit the original CatTanks supply counter illustration into a production ultra-wide game UI banner. Keep the same goggle cat, gems, gold coins and plank counter and same art style and palette. Key correction: on a 3:1 landscape working canvas, make the cast and items SMALLER together and group them in a single horizontal line inside rectangle x=70%–97%, y=35%–65% of complete image. Cat head center near x=76%; gems near x=86%; coins x=94%; counter edge y=62%, with paw mark nearby. The resulting central 35% of the total image height (x from edge to edge) must contain the ENTIRE cat head, all the gems, coin stacks and a thin brown wood counter front. This gives an approximately 8.35:1 safe crop. The first 68% of the image width is very dark, blue-violet, with barely discernible shelves, wooden countertop/wood grain and no characters, props or highlights. Remove lantern and yellow floating attention marks. No lettering, no numerals or UI.

**Monsters**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Ultra-wide panorama of a cozy little monster cave, final aspect 5.12:1. At extreme right, three tiny friendly critters side by side: red ant, round bee, grey wolf cub with spiky fur like reference 2, softly lit by a little lantern near straw and a bone. Confine all the animals and important items to the rightmost quarter and vertically to the central 55% of image height so the graphic can be trimmed to extra wide. Left 75% very dark subdued purple cave wall and darker earth, very empty with almost no texture for white text and two controls. No spikes protruding at left, no windows, no lights at center or left, high contrast on right only. Other refs are supporting creature designs from CatTanks.

Prompt cho bản chỉnh được chọn

Edit the attached original CatTanks illustration for the creature-cave header. Same chubby red ant, bee, grinning grey cub, lantern, straw and bone. Bring ALL the bright subjects much SMALLER as a group and farther RIGHT. On the 3:1 working image make all of them fit the region x=75–99%, y=30–77% of frame. Left 75% wall of dark purple cave is quiet and low contrast, faint simple rock texture and dark earth. Fall off lantern light immediately to left of subjects at x=75%. Within the group the red ant is left, the yellow bee middle and grey pup on right, lantern in upper right over the creatures, bone and straw to their right. Central strip y=22–80% must show all three full silhouettes and visible lantern bulb, straw and bone, will later crop top and bottom to a 5.12:1 header. Top rocks and floor can run to edges. Keep rich saturated colors and thick ink contours. No text, numbers, attention marks, or UI.

**Afk**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Landscape 3.05:1 full bleed banner. Frame the entire important action in the middle horizontal ~55% of canvas height in case the generator renders a taller aspect. Quiet dark blue night near the bulky GOLD cat-tank fortress, softly silhouetted off to the left with warm highlights. Small orange campfire at center just behind the main focus: a large blue gold-trim treasure chest with an analog clock on its front and cat ears, match reference 2. Analog clock has plain little ticks, no numerals. A few gold coins around its base. EXACTLY three small sleeping cats along the same horizontal band around the fire, separated for clear silhouettes, one wearing an olive soldier helmet, heads nodding. Keep all feet, treasure and flames away from top and bottom. Warm peaceful campfire atmosphere. Detailed all across, no overlaid UI.

Prompt cho bản chỉnh được chọn

Make a focused composition change to this original CatTanks image. Ultrawide 3.05:1. MOVE the entire blue and gold chest and its scattered coins LEFT so the front of the clock sits on the exact vertical centerline, at x=50% of the full image. Move the campfire a little higher and render it visible just BEHIND and peeking out to either side of the chest, also centered on x=50%. The chest sits ahead of the fire in the foreground. Move the grey cat slightly left as needed for clear silhouette. Preserve the three sleeping cats, small soldier helmet, nighttime golden cat-shaped tank fortress at left, bold thick near-black outlines and flat vibrant 2D cel shadows. Keep background mood and width, no letters or digits. Chest clock is plain ticks and hands. Main focus should be exactly at frame center horizontally. Tranquil and cute.

**Pause**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Square single centered fully visible transparent sprite for pause popup. Chubby orange tabby sitting on top of a small military ammunition crate with olive coloration and paw emblem, cuddling a little cup of hot tea with both paws, eyes happily half-closed, one simple curl of steam. Thick near-black outlines, readable few shapes. Center with a modest even transparent margin. Genuine transparent outside, no ground, no external cast shadow. No actual bullets.

**Guide**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Square clean transparent character portrait sprite. Chest-up chubby gray professor cat with round glasses and an olive soldier helmet, looks to the right in 3/4 view, warmly explaining with a smiling face. Holds a very simple short pointer in one paw pointing diagonally to the right, entire pointer head and helmet within canvas. Very strong simple silhouette and thick near-black outlines, clear facial expression at 140px. Saturated cel-flat simple shapes. Fully transparent background, no floor or cast shadow.

**Capture**

Use case illustration-story. Original CatTanks game art. Reference 1 is only for clean very thick near-black outlines, saturated hues, simple flat 2D cel shadows and round expressive chubby cats. Ignore all interface from the reference. No letters, numbers, watermark, labels or UI. Very wide 1140:360 full-bleed strip in three exactly equal almost-square panels, one thin straight dark vertical line at exactly 1/3 and one at exactly 2/3, edges undecorated. Same spiky gray quadrupedal wolf with cheeks and yellow eyes matching reference 2, presented at same readable scale in each frame. Panel left: yellow round crosshair locking onto wolf, large clearly visible yellow outline ring with crosshair prongs. Center panel: dazed same wolf slumping with stars orbiting above head and narrow stylized HP bar above the stars showing only a tiny sliver of RED health, rest empty dark. Right panel: a chunky wooden paw-marked cage like reference 3 flies down and clearly encloses same gray wolf visible through the bars, yellow radial flash behind, motion arcs. Each panel has a simple flat dark colored backdrop, first midnight blue, then aubergine, then muted dark brown. Only the health bar and target as contextual symbols. No text, no digits, no speech bubbles. All key features sit away from top and bottom so final crop can accommodate 3.17:1.

</details>



## Đợt 3 — Thành mèo với hai công trình

Đã vẽ lại Thành mèo bằng ImageGen tích hợp. Hai công trình chính là cổng Gọi đồng đội ở trên lệch trái và quầy Tiếp tế ở dưới lệch phải, nối bằng đường lát đá. Phần còn lại là tường thành, nhà dân, giếng nhỏ, cây cối và mèo. Tranh đã bỏ đấu trường.

- `ArtSource/Town/Town.png` giữ nguyên bản PNG ImageGen 1024×1536 px.
- `Assets/CatTanks/Resources/Art/Interface/Town/Town.jpg` là JPG RGB 1350×2055 px, chất lượng 88. Cắt đối xứng khoảng 7,5 px nguồn ở mỗi cạnh bên, sau đó phóng đều hai chiều khoảng 1,338 lần. Ảnh không bị kéo giãn.
- [Bảng xem hai công trình](Captures/Codex/2026-12-04-thi-tran-hai-cong-trinh.png) là JPG thu về 900×1370 px, lưu dạng PNG với hai khung đỏ đọc từ `Town/layout.txt`.

Hộp bao đo trên JPG đã xuất, tính cả các cờ và hai mèo ở bậc cổng. Hai dải lát đá trống chừa khoảng 560×170 px dưới mỗi công trình. Từ đáy hộp cổng đến đỉnh hộp quầy là 187 px. Từ đáy hộp quầy đến mép dưới ảnh là 510 px. Cổng rộng hơn và xuống thấp hơn hộp phác thảo lần lượt 122 px ở cạnh phải và 100 px ở cạnh dưới. Cạnh trái quầy lệch phải 51 px so với phác thảo.

```text
summon x=148 y=145 w=874 h=715
shop x=481 y=1047 w=798 h=498
```

Đã đối chiếu PNG nguồn, kích thước, định dạng ảnh giao, hai dòng layout và bảng xem tĩnh. Chưa chạy Play Mode trong Unity.

<details>
<summary>Prompt ImageGen cho lần chỉnh được chọn</summary>

Use case precise-object-edit. Edit this original CatTanks illustration on its same 1024x1536 2:3 canvas. Make one positional correction: relocate the entire lower merchant stall as a cohesive group so it sits visibly on the RIGHT side of the image and the two landmarks make a clear staggered diagonal. CURRENT stall's brightest roof crest is almost at the page centerline at x510, y775, and the stall extends from about x180 to890. Put the roof crest approximately x660, y780, by moving the whole stall RIGHT by about 145px and drawing it a little smaller proportionally, so its leftmost post is about x325 and its rightmost roof corner at x960, with the full stall and crates comfortably inside the frame. The stall's feet should end around y1170. Move the complete stall with awning, chest, paw boxes and waving goggled cat, preserving all its details and its orientation. Keep at least 130px immediately below the stall clear of objects across a width of 428px centered on it (approximately x430–858), with plain continuous cobblestones at its feet. Keep the foreground stall substantial and dominant. The upper-left magic portal with two flags, cats and steps is already finished, keep its exact placement and silhouette, and keep the clear paving immediately below it. Keep the well, blue-purple night, crescent moon, quiet background cottages, walls, very thick dark outlines and clean cel shadows. Repaint any paving where the old stall was. No third major landmark, no arena, no lettering, no numbers, no labels or UI.

</details>



---

## 2026-12-04 — Splash màn mở đầu CatTanks

- Đã vẽ bằng ImageGen tích hợp, dựa trên màn mở đầu, ảnh trận đánh, pháo đài ba tầng, bộ quái, mèo chỉ huy và phong cách nét viền đậm của art hiện có. Bản chọn là lần chỉnh thứ hai sau khi vẽ. Lần chỉnh đầu làm rõ vẻ quyết liệt của mèo và đưa bánh xe lên sát mép trên dải nút. Lần sau đưa hai chim xuống dưới dải logo và giảm độ sáng ở rìa trên của mặt trăng.
- [PNG nguồn](ArtSource/Title/Splash.png) là bản gốc 941×1672 px của ImageGen, đã so SHA-256. [JPG giao cho Unity](Assets/CatTanks/Resources/Art/Interface/Title/Splash.jpg) là 1350×2400 px, RGB 24-bit, chất lượng 90. Ảnh được cắt tổng cộng 0,5 px theo chiều ngang để khớp 9:16 tuyệt đối, sau đó phóng đồng đều hai trục.
- [Bảng xem](Captures/Codex/2026-12-04-splash.png) đặt hai bản 900×1600 px cạnh nhau, bản phải phủ màu mờ trên dải 0–22% và 75–92%. Mặt mèo chỉ huy và mặt trùm nằm giữa hai dải. Một phần chóp bờm đỏ và sừng trùm lấn vào rìa phải dải trên, còn vùng giữa dành cho logo vẫn tối và thoáng. Đá, bụi và cỏ ở dải dưới có độ tương phản thấp.
- Đã đối chiếu bố cục với tọa độ trong `TitleScreen.cs` và xem bảng xuất. Chưa kiểm thử trong Unity Play Mode. Không tạo `.meta`, không chỉnh mã, không commit hay push.

<details>
<summary>Prompt ImageGen cho bản chọn</summary>

Make a precise local edit of this original CatTanks splash. Keep the same tall true 9:16 full bleed composition. Preserve everything below the upper sky, including all three decks and wheeled base entirely above 75%, every character, all of the characters' expressions, the blazing action with intense orange and cyan highlights, dark violet foreground below, golden tank, ink linework, scale and composition. Change only the two flying birds and the upper blue moon glow: move the small owl and eagle DOWN so that the very tips of their wings are entirely below y=24% of the total canvas (y=0 at top). Keep the owl and eagle flying above and to either side of the commander's cap, decrease their scale very slightly if needed to fit and avoid overlapping the commander. In the top 22% only, make the upper edge of the moon on the right softly muted blue, and extend the quiet dark indigo and subdued violet cloud sky smoothly behind the areas vacated by the birds. Only sky, clouds, a muted partial moon and the boss's horn can enter this top 22% space. Strengthen contrast again below this zone and maintain the moon as electric blue behind the fierce red-maned boss. Keep all five charging minions in place. Keep y=75–100% quiet and dark for overlay. No letters, UI, watermark, logo, border or numbers.

</details>

