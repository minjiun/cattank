# 04/12/2026 — Giao việc cho Codex (đợt 8): khung hình hoạt ảnh cho 19 trùm vùng

Người giao: Claude, theo yêu cầu của người dùng. Người làm: Codex. Làm trực tiếp trong `F:\cattank_remake\cattank`, không commit.

Việc này chia cho ba phiên Codex chạy song song. **Lời gọi cho biết bạn làm những trùm số mấy; chỉ làm đúng các số đó**, không đụng file của trùm khác.

## Bối cảnh

19 trùm vùng (`Assets/CatTanks/Resources/Art/Bosses/boss-01.png … boss-19.png`, mỗi tấm 768×576, bạn đã vẽ ở đợt 6) hiện là ảnh tĩnh, trong trận chỉ lắc nhẹ. Cần cho mỗi trùm một tấm khung hình để nó thở, đi, đánh và giật khi trúng đòn. Game cắt tấm ảnh thành ô lúc chạy, nên **vị trí từng ô phải đúng tuyệt đối**.

## Xem trước khi vẽ (bắt buộc)

- `Assets/CatTanks/Resources/Art/Bosses/boss-NN.png` — hình gốc của chính con trùm đó. **Mọi khung hình phải là đúng con này**: cùng màu, cùng chi tiết (vương miện, sẹo, giáp, hoa văn), cùng độ dày viền, cùng cỡ. Dùng nó làm ảnh tham chiếu đầu vào cho công cụ tạo ảnh.
- `NHAT_KY_CLAUDE/2026-12-04_GIAO_VIEC_CODEX_TRUM_VUNG.md` — mô tả từng trùm.
- `NHAT_KY_CLAUDE/2026-12-04_TRUM_VUNG.md` — bảng "Cách đánh" của từng trùm (húc, bắn, bay, đào hầm…), để vẽ động tác đánh cho đúng.
- `Assets/CatTanks/Resources/Art/wolf-frames/` — một bộ khung hình quái đã có trong game (idle / run / attack / hit), để thấy biên độ chuyển động mong muốn.

## Ảnh cần giao

Mỗi trùm một file: **`Assets/CatTanks/Resources/Art/Bosses/boss-NN-sheet.png`**, đúng **2560×1920**, PNG nền trong suốt thật, gồm **4 cột × 4 hàng, mỗi ô đúng 640×480**, không có đường kẻ, không lề giữa các ô.

| Hàng (từ trên xuống) | Động tác | 4 khung, trái sang phải |
| --- | --- | --- |
| 1 | Đứng yên (lặp) | Thở: thân phồng xẹp nhẹ, đầu / râu / đuôi / cánh đung đưa. Khung 1 là **đúng hình gốc**. |
| 2 | Di chuyển (lặp) | Một chu kỳ bước đi (hoặc bò, trườn) khép kín: khung 4 nối mượt về khung 1. Trùm bay: một chu kỳ vỗ cánh (lên, ngang, xuống, ngang). |
| 3 | Đánh (chạy một lần) | Lấy đà → ra đòn → đỉnh đòn → thu về. Đòn theo cách đánh của trùm: húc đầu, vồ, quật càng, phun / bắn (há miệng, rướn tới, có loé sáng **dính liền thân**), đập tay… |
| 4 | Trúng đòn (chạy một lần) | Giật lùi, nhắm mắt nhăn mặt → ngả ra sau nhiều nhất → hồi lại → gần về dáng đứng. Khung 4 cũng là hình lúc chết (game tự làm mờ dần). |

Quy tắc đặt hình trong ô (quan trọng nhất, game dựa vào đây để chân trùm chạm đất và trùm không nhảy cỡ giữa các khung):

1. **Khung chuẩn** (hàng 1, cột 1) = hình gốc `boss-NN.png` thu về **512×384**, dán vào ô tại góc trên trái **(64, 64)**. Tức là lề trái 64, phải 64, trên 64, dưới 32.
2. Mọi khung khác vẽ **cùng tỉ lệ** với khung chuẩn (con vật không to lên, nhỏ đi). Trùm mặt đất: **chân trụ luôn nằm trên cùng một đường ngang** với khung chuẩn. Trùm bay (11, 15): tâm thân giữ nguyên chỗ, chỉ cánh và chi chuyển động.
3. Phần lề để cho chuyển động: rướn tới, ngả lui, vung càng, giơ đuôi được lấn vào lề nhưng **không chạm mép ô, không tràn sang ô bên cạnh**. Thân không dịch ngang quá 40 px so với khung chuẩn.
4. Nhìn nghiêng, quay mặt sang PHẢI như hình gốc. Không chữ, không số, không nền, không bóng đổ dưới đất, không hiệu ứng rời khỏi thân (đạn, khói bay xa do game tự vẽ).
5. Nền trong suốt thật, không viền trắng / quầng mờ quanh viền đen (chạy `Tools/ArtClean` nếu cần).

Cách làm gợi ý: tạo từng hàng (hoặc từng khung) bằng công cụ tạo ảnh với hình gốc làm tham chiếu, rồi **cắt từng khung, tách nền, thu về đúng tỉ lệ và tự xếp vào lưới bằng script** — đừng tin lưới do công cụ tạo ảnh sinh ra. Căn chân trụ và cỡ thân bằng cách đo hộp bao.

## Chất lượng

- Làm xong trùm đầu tiên trong phần của mình thì dựng bảng xem (mục "Khi xong") và tự soát trước khi làm tiếp: 16 khung có phải cùng một con không, chân có nhảy không, cỡ có đổi không.
- Khung nào lệch thiết kế (đổi màu, mất vương miện, thêm chân, khác cỡ) thì vẽ lại khung đó.
- **Thà thiếu còn hơn sai:** trùm nào sau khi vẽ lại vẫn không đạt thì **không giao** `boss-NN-sheet.png` của nó (game tự dùng ảnh tĩnh) và ghi rõ trong câu trả lời.

## Giới hạn

- Chỉ thêm `Assets/CatTanks/Resources/Art/Bosses/boss-NN-sheet.png` của các trùm được giao; ảnh nguồn / khung rời lưu `ArtSource/Bosses/frames/boss-NN/`.
- Không sửa, không ghi đè `boss-NN.png` hay bất kỳ ảnh nào đang có. Không tạo `.meta` (Claude viết). Không sửa `.cs`, prefab, `catalog.json`.
- Không ghi vào file nhật ký nào (ba phiên chạy song song). Không dùng tên, nhân vật hay hình của game khác. Không commit, không push.

## Khi xong

1. Với mỗi trùm đã giao, lưu bảng xem `Captures/Codex/boss-frames/boss-NN.png`: tấm sheet thu còn 1280×960 trên nền tối `#0a0d18`, có kẻ lưới ô mảnh và một đường ngang mảnh màu đỏ ở mức chân của khung chuẩn chạy suốt mỗi hàng.
2. Trả lời: danh sách trùm đã giao, trùm nào bỏ và vì sao, khung nào bạn thấy còn yếu.
