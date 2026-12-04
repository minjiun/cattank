# 04/12/2026 — Giao việc cho Codex (đợt 8): 20 hình quái thường mới

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank`, không commit.

## Bối cảnh

Game có 20 loài quái (`bug-0…9`, `beast-0…9`). Thêm **20 loài quái thường mới**, mỗi vùng của chiến dịch ra mắt một loài. Chúng đứng lẫn với quái cũ trong trận, nên phải cùng một nét vẽ.

## Xem trước khi vẽ (bắt buộc)

- `Assets/CatTanks/Resources/Art/bug-0.png … bug-9.png`, `beast-0.png … beast-9.png` — 20 loài hiện có: chuẩn nét, độ dày viền, kiểu bóng, cỡ ảnh.
- `C:\Users\trieu\Desktop\xem trc\Trum-vung-04-12\35-trum-vung-4.png` — màn trận (dọc 900×1600) để hình dung cỡ hiển thị: quái thường khá nhỏ, phải đọc được dáng từ xa.

Phong cách: đúng như các hình quái có sẵn — hoạt hình 2D, **viền ngoài đen dày**, màu bão hoà, bóng phẳng, mắt vàng giận dữ, dễ thương mà dữ. Dáng đơn giản, nhận ra ngay ở cỡ nhỏ. Không dùng tên, nhân vật hay hình của game khác. Không chữ, không số, không nền, không bóng đổ dưới đất.

## Quy cách

- Thư mục: `Assets/CatTanks/Resources/Art/` (cùng chỗ với quái cũ). PNG nền trong suốt thật (alpha).
- Kích thước: cạnh dài **khoảng 380 px** (như ảnh cũ: 326×257 đến 377×286), cắt sát con vật, chừa lề 4–8 px. Ảnh nguồn cỡ lớn lưu `ArtSource/Monsters/`.
- **Nhìn nghiêng, quay mặt sang PHẢI** như mọi hình quái có sẵn (game tự lật). Nguyên con, không cắt cụt.
- Quái mặt đất: chân chạm sát mép dưới. Quái bay (ghi "bay"): dang cánh, canh giữa.
- Một tư thế sẵn sàng tấn công. Không vẽ hiệu ứng rời (tia, khói bay xa) ngoài thân.
- Màu chủ đạo theo cột "Màu"; mỗi con phải **khác hẳn** các loài cũ cùng họ về dáng và màu.

| File | Tên | Màu | Mô tả |
| --- | --- | --- | --- |
| `bug-10.png` | Châu chấu bật nhảy | xanh lá mạ `#9be36a` | Châu chấu nhỏ, chân sau rất to co lại sắp bật, râu dài |
| `beast-10.png` | Chuột bom | xám nâu `#c9a27a` | Chuột nhỏ chạy hết tốc lực, ôm / đeo trên lưng một quả bom tròn đen có ngòi đang cháy đỏ, mắt hoảng mà liều |
| `bug-11.png` | Chuồn chuồn kim (bay) | xanh ngọc `#6fe0d0` | Chuồn chuồn thân dài mảnh, bốn cánh trong, đuôi nhọn như kim chĩa ra trước, đang bổ nhào |
| `beast-11.png` | Nhím gai | nâu cam `#e0a060` | Nhím tròn, lưng dựng đầy gai dài nhọn đầu trắng, vài gai chĩa ra trước như sắp bắn |
| `bug-12.png` | Ốc sên vỏ thép | xám thép + thân tím nhạt `#a9b6c8` | Ốc sên to, vỏ xoắn bằng thép tán đinh có vết nứt nhỏ, thân mềm, hai râu mắt |
| `beast-12.png` | Dơi hút máu (bay) | đỏ sẫm `#d0607a` | Dơi dang cánh màng rộng, tai to, hai nanh dài, thân nhỏ lông đỏ sẫm |
| `bug-13.png` | Bọ mẹ mang trứng | hồng cam `#f0a08a` | Bọ thân mập chậm chạp, trên lưng cõng chùm trứng tròn trong mờ thấy bóng kiến con bên trong |
| `beast-13.png` | Ếch trống trận | xanh rêu `#8fc070` | Ếch béo ngồi, bụng căng tròn như mặt trống có hoa văn, hai tay cầm dùi gõ, má phồng |
| `bug-14.png` | Muỗi đầm lầy (bay) | tím xanh `#a890e0` | Muỗi to chân dài lòng thòng, vòi dài nhọn nhỏ giọt độc xanh lá, bụng căng phát sáng xanh |
| `beast-14.png` | Tuần lộc sừng băng | trắng xanh `#a8dcf0` | Tuần lộc vạm vỡ lông trắng, cặp gạc lớn bằng băng trong suốt, đang cúi đầu lấy đà húc |
| `bug-15.png` | Bọ khiên hộ vệ | xanh dương `#70a0f0` | Bọ cánh cứng đứng chắn, mai trước loe rộng dẹt như một tấm khiên lớn có viền kim loại, chân ngắn chắc |
| `beast-15.png` | Kỳ nhông lửa | đỏ cam `#ff8a50` | Kỳ nhông thân dài bốn chân, da đen đốm cam rực, đuôi cháy lửa nhỏ, mang lông trên đầu |
| `beast-16.png` | Báo bóng ma | tím than nửa trong suốt `#9a8ad8` | Báo mảnh dẻ đang lao, nửa thân sau tan thành khói mờ, mắt sáng trắng xanh |
| `bug-16.png` | Ve sầu sóng âm (bay) | vàng nâu `#e8c060` | Ve sầu thân chắc, cánh trong có gân, bụng có các vòng tròn đồng tâm như loa, đang rung cánh |
| `beast-17.png` | Voi ma mút | nâu đỏ `#b88060` | Ma mút lông xù rất to bè, hai ngà cong dài, trán u, mắt nhỏ giận dữ; con to nhất trong 20 con |
| `bug-17.png` | Bọ pháo cối | xanh ô liu `#a0b060` | Bọ thân thấp bè, trên lưng mọc một ống ngắn to chĩa chếch lên trời như nòng cối (là một phần cơ thể, bằng sừng), bụng phình chứa đạn |
| `beast-18.png` | Linh cẩu bầy đàn | vàng đất đốm nâu `#d8b070` | Linh cẩu lưng dốc, bờm ngắn dựng, miệng cười nhe răng, đốm sẫm, tư thế rình |
| `bug-18.png` | Ong chúa chiến binh (bay) | vàng đen + áo giáp đỏ `#ffc040` | Ong chúa to, bụng dài sọc, đội mũ giáp nhỏ, ngòi lớn như ngọn giáo, cánh rộng |
| `bug-19.png` | Bọ ngựa bóng đêm | tím đen `#8060c0` | Bọ ngựa mảnh, hai càng lưỡi hái dài ánh tím, mắt đỏ, tư thế chém |
| `beast-19.png` | Phi long non (bay) | xanh lam sẫm, bụng vàng `#6090e0` | Rồng bay nhỏ (thằn lằn có cánh màng), cổ dài, miệng há, đuôi có gai; khác hẳn Bạo long tím `beast-8` |

## Giới hạn

- Chỉ thêm 20 file trên trong `Assets/CatTanks/Resources/Art/` và ảnh nguồn trong `ArtSource/Monsters/`. Không tạo `.meta` (Claude viết). Không sửa `.cs`, prefab, `catalog.json`, không đụng ảnh khác.
- Nền trong suốt thật, không viền trắng / ô caro / quầng mờ quanh viền đen. Chạy `Tools/ArtClean` nếu cần.
- Không commit, không push.

## Khi xong

1. Lưu bảng xem `Captures/Codex/2026-12-04-20-quai-moi.png`: lưới 20 con mới trên nền tối `#0a0d18`, hàng dưới cùng đặt 6 con cũ (`bug-0`, `bug-4`, `beast-0`, `beast-2`, `bug-9`, `beast-7`) cùng tỉ lệ để so nét.
2. Trả lời: danh sách file kèm kích thước, hình nào chưa đạt hoặc phải vẽ lại.
