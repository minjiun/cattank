# 04/12/2026 — Giao việc cho Codex (đợt 6): 19 hình trùm riêng từng vùng

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank`, không commit.

## Bối cảnh

Chiến dịch có 20 vùng, mỗi vùng 3 ải trùm. Hiện cả 60 ải trùm dùng chung một hình (`Assets/CatTanks/Resources/Art/beast-8.png`, Bạo long hắc nguyệt). Giờ mỗi vùng có một trùm riêng, là bản "chúa" khổng lồ của loài quái đặc trưng vùng đó. Vùng 20 giữ hình Bạo long cũ; cần vẽ **19 hình mới** cho vùng 1–19.

## Xem trước khi vẽ (bắt buộc)

- `Assets/CatTanks/Resources/Art/beast-8.png` — trùm hiện tại: chuẩn nét, độ dày viền, kiểu bóng.
- `Assets/CatTanks/Resources/Art/bug-0.png … bug-9.png`, `beast-0.png … beast-9.png` — 20 loài quái thường. Mỗi trùm phải **nhìn là biết cùng họ với loài gốc** ghi ở bảng (cùng bảng màu, cùng dáng), nhưng to hơn, dữ hơn, có dấu hiệu "chúa" (vương miện, sừng lớn, giáp, sẹo, hào quang…).
- `C:\Users\trieu\Desktop\xem trc\The-cuong-hoa-04-12\33-tran-dau-sau-khi-chon-the.png` — màn trận (dọc 900×1600) để hình dung cỡ hiển thị.

Phong cách: đúng như các hình quái có sẵn — hoạt hình 2D, **viền ngoài đen dày**, màu bão hoà, bóng phẳng, mắt vàng giận dữ, dễ thương mà dữ. Không dùng tên, nhân vật hay hình của game khác. Không chữ, không số, không nền, không bóng đổ dưới đất.

## Quy cách

- Thư mục: `Assets/CatTanks/Resources/Art/Bosses/` (tạo mới). PNG nền trong suốt thật (alpha).
- Kích thước: **768×576** cho trùm mặt đất, con vật chiếm gần hết khung (chừa lề 12–20 px), chân chạm sát mép dưới. Trùm bay (ghi "bay"): cũng 768×576, canh giữa.
- **Nhìn nghiêng, quay mặt sang PHẢI** như mọi hình quái có sẵn (game tự lật). Nguyên con, không cắt cụt.
- Một tư thế đứng / bay sẵn sàng tấn công. Không vẽ hiệu ứng rời (tia, khói bay xa) ngoài thân.

| File | Vùng | Tên trùm | Loài gốc | Mô tả |
| --- | --- | --- | --- | --- |
| `boss-01.png` | Thung lũng Trăng | Kiến chúa | `bug-0` | Kiến chúa cam đỏ bụng phình to, vương miện nhỏ, càng lớn |
| `boss-02.png` | Đường mòn sương | Bọ sừng thống lĩnh | `bug-1` | Bọ sừng đỏ khổng lồ, sừng chẻ đôi như đinh ba, giáp lưng dày tán đinh |
| `boss-03.png` | Bìa rừng xanh | Lợn rừng vương | `beast-1` | Lợn rừng to bè, bốn nanh dài, bờm dựng, sẹo qua mắt, đang cúi đầu chuẩn bị húc |
| `boss-04.png` | Cổng đá cổ | Nhện nữ hoàng | `bug-2` | Nhện tím bụng to có hoa văn vương miện, tám chân dài nhọn, vài sợi tơ dính ở chân |
| `boss-05.png` | Bạo long thức giấc | Bạo long non | `beast-8` | Rồng tím gai đỏ cùng họ Bạo long nhưng trẻ: đầu to, thân ngắn, gai ngắn, vừa bò khỏi vỏ trứng (mảnh vỏ còn trên lưng) |
| `boss-06.png` | Hẻm núi gió | Gấu vương cuồng nộ | `beast-2` | Gấu đứng hai chân, vai u, móng dài, mắt đỏ rực, lông vai dựng như bờm |
| `boss-07.png` | Xưởng bỏ hoang | Sâu chúa đào hầm | `bug-5` | Ấu trùng khổng lồ chui lên từ ụ đất, miệng tròn nhiều răng, các đốt thân bọc mảnh sắt vụn |
| `boss-08.png` | Đầm lầy tím | Hổ kiếm chúa | `beast-4` | Hổ răng kiếm vàng to gấp đôi, hai nanh rất dài, vằn tím, tư thế vồ |
| `boss-09.png` | Đồi pha lê | Bọ cạp hoàng đế | `bug-6` | Bọ cạp tím, đuôi cong cao có ngòi độc xanh lá phát sáng, hai càng lớn, vài tinh thể mọc trên lưng |
| `boss-10.png` | Trăng máu | Vượn băng khổng lồ | `beast-3` | Vượn lông trắng xanh, tay rất to cầm tảng băng, sừng băng trên trán, hơi thở lạnh |
| `boss-11.png` | Lối mòn băng | Bướm chúa thôi miên (bay) | `bug-7` | Bướm đêm cánh rất rộng có hoa văn hình mắt xoáy, râu lông, thân lông mịn, phấn sáng quanh cánh |
| `boss-12.png` | Khu mỏ sâu | Rùa núi lửa | `beast-5` | Rùa khổng lồ, mai là miệng núi lửa nứt chảy dung nham cam, chân đá |
| `boss-13.png` | Rừng cổ thụ | Tê giác chiến xa | `beast-6` | Tê giác tím bọc giáp tấm kín đầu và vai, sừng bọc thép, tư thế lao tới |
| `boss-14.png` | Bãi săn đêm | Bọ tinh thạch chúa | `bug-8` | Bọ lưng mọc cụm tinh thể vàng lớn phát sáng, càng pha lê |
| `boss-15.png` | Tiếng gầm thứ ba | Sư ưng vương (bay) | `beast-7` | Đại bàng sư tử dang cánh rộng, bờm vàng, mỏ há gầm, móng trước giương ra |
| `boss-16.png` | Thành đá | Hươu thần cổ thụ | `beast-9` | Hươu lớn, gạc như tán cây có lá và quả sáng xanh, rêu phủ lưng, mắt hiền mà nghiêm |
| `boss-17.png` | Đèo sấm | Nữ hoàng giáp gai | `bug-9` | Bọ chúa giáp gai to hơn, mai tím nhiều gai dài, dấu lửa đỏ trên trán lớn hơn, vương miện gai |
| `boss-18.png` | Pháo tuyến cuối | Bọ hung đại pháo | (mới) | Bọ hung thép xám xanh, sừng là nòng pháo lớn chĩa chếch lên, lưng có hòm đạn; không có chữ |
| `boss-19.png` | Thung lũng quên | Sói vương bóng đêm | `beast-0` | Sói tím đen to gấp đôi, bờm khói mờ, mắt vàng, nanh lộ, sẹo, tư thế gầm |

## Giới hạn

- Chỉ thêm file trong `Assets/CatTanks/Resources/Art/Bosses/`; ảnh nguồn cỡ lớn lưu `ArtSource/Bosses/`. Không tạo `.meta` (Claude viết). Không sửa `.cs`, prefab, `catalog.json`, không đụng ảnh khác.
- Nền trong suốt thật, không viền trắng / ô caro / quầng mờ quanh viền đen. Chạy `Tools/ArtClean` nếu cần.
- Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-trum-vung.png`: lưới 19 trùm trên nền tối `#0a0d18`, cạnh mỗi trùm là hình loài gốc ở cỡ tỉ lệ thật (loài gốc bằng khoảng một nửa).
2. Trả lời: danh sách file kèm kích thước, hình nào chưa đạt hoặc phải vẽ lại.
