# 04/12/2026 — Bàn giao cuối phiên, để hôm sau làm tiếp

Phiên giao diện của Claude ngày 04/12. Chi tiết từng việc ở [2026-12-04_GIAO_DIEN_SINH_DONG.md](2026-12-04_GIAO_DIEN_SINH_DONG.md) (đợt 1–5). File này chỉ ghi trạng thái lúc dừng và việc còn lại.

## Trạng thái lúc dừng

- **Chưa commit gì.** Người dùng tự commit và push. Cây làm việc còn lẫn thay đổi của các phiên Claude khác trong ngày (thẻ cường hoá, đợt chủ đề, trùm vùng, tháp và mùa giải).
- **Chưa chạy trong Unity** (máy không có Unity). Mọi thứ mới qua `Tools/TypeCheck/check.ps1` (0 lỗi, 10 lỗi Editor đã biết) và bộ chụp ngoài; ảnh chụp ở `Desktop\xem trc\Man-doc-04-12` (33 ảnh).
- Không còn phiên Codex nào đang chạy.

## Đã xong trong phiên

1. Lớp chuyển động, màn Gọi đồng đội, Bản đồ chiến dịch, HUD trận, chấm đỏ (đợt 1).
2. Cửa sổ giải thích "?" dùng chung, rút chữ ở các màn (đợt 2).
3. Tranh minh hoạ: Thành mèo, Đấu trường, Tiếp tế, Quái thú, Rương AFK, Tạm dừng, mèo giáo sư (đợt 3).
4. Bỏ thẻ Đấu trường khỏi Thành mèo, vẽ lại cảnh thị trấn hai công trình, splash art màn mở đầu (đợt 4).
5. Hoạt ảnh 19 trùm vùng: `Bosses/boss-NN-sheet.png` + `BattleView.BossSheet` (đợt 5).

## Việc còn lại

### Chờ người dùng

- Mở Unity và xem theo mục "Cần xem trong Unity" của nhật ký chính, cộng thêm:
  - Màn mở đầu: sừng và bờm con trùm chạm góc phải dưới logo — giữ hay thu nhỏ / đẩy logo lên.
  - Trùm vùng: chân có chạm đất, cỡ có bằng lúc còn ảnh tĩnh, nhịp khung (đứng 0,2 s, đi 0,12 s, đánh 0,11 s, trúng 0,07 s) có hợp không.
- Đọc lại lời trong các cửa sổ giải thích (`PopupScreens.Help.cs`): vài câu là Claude diễn giải luật, chưa được người dùng duyệt.
- Commit và push.

### Có thể làm tiếp nếu người dùng muốn

- Khung hình trùm còn yếu, chưa vẽ lại:
  - 15 Sư ưng vương: khung vỗ cánh xuống nhỏ hơn các khung khác.
  - 16 Hươu thần: mảng xám lẫn trong gạc.
  - 05 Bạo long non: bước thứ ba hạ thân thấp.
  - 02, 08, 11, 14: hai khung đi / vỗ cánh gần giống nhau.
  - Claude mới tự xem 7 bảng (05, 07, 08, 11, 15, 16, 19); 12 con còn lại chỉ dựa vào báo cáo của Codex — nên xem nốt `Captures/Codex/boss-frames/`.
- Trùm vùng vẫn là loài `beast-8` về dữ liệu (bắt bằng Lồng trăng nhận Bạo long) — giới hạn của phiên trùm vùng, chưa ai sửa.
- Bộ chụp ngoài chưa có kịch bản chụp trùm đang phát hoạt ảnh.
- Sao ở màn Kết quả chỉ để trang trí, không lưu.

## Cách làm việc đã dùng (để phiên sau khỏi dò lại)

- Kiểm biên dịch: `powershell -File Tools/TypeCheck/check.ps1`.
- Chụp màn: `Desktop\xem trc\Man-doc-thu\_cong-cu-chup\chup.ps1 [-Only "09,25"] -Out "<thư mục>"`.
- Giao Codex: viết bản giao vào `NHAT_KY_CLAUDE/`, chạy nền `. $PROFILE; codex-work exec -C F:/cattank_remake/cattank -s workspace-write "<lời giao>"`. Việc nhiều ảnh thì chia vài phiên song song theo dải số, mỗi phiên chỉ đụng file của mình. Codex không tạo `.meta`: sao một `.meta` cùng loại, đổi `guid`; tấm ảnh lớn hơn 2048 thì đổi `maxTextureSize: 4096`.
