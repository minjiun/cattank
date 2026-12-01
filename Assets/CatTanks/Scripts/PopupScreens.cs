using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    // Popup Rương AFK (chạm rương trên màn chính, như bảng chiến lợi phẩm của game idle) và Bách khoa dạng
    // sổ tay sưu tầm (lưới thẻ bên trái, chi tiết bên phải). Chỉ lấy cách sắp xếp; art vẫn là của CatTanks.
    public sealed partial class PopupScreens : GamePart
    {
        internal const string ChestModal = "afk";
        int bookPick;
        internal bool backToPrebattle;
        // ---- Rương AFK ----
        internal void ChestPopup()
        {
            float elapsed = Mathf.Clamp(Profile.Now - game.profile.lastIdle, 0, 43200);
            var rewards = game.profile.Idle(Profile.Now);
            ui.PopupFrame(300, 150, 1000, 610, "Rương AFK", true);
            ui.Art(340, 214, 300, 250, "item-afkChest");
            ui.Text(320,
                470,
                340, $"{Mathf.FloorToInt(elapsed / 3600):00}:{Mathf.FloorToInt(elapsed % 3600 / 60):00}:{Mathf.FloorToInt(elapsed % 60):00}",
                ui.title,
                60,
                align: TextAnchor.UpperCenter,
                size: 44);
            ui.Text(320, 530, 340, "TÍCH LŨY TỐI ĐA 12 GIỜ", ui.small, 28, align: TextAnchor.UpperCenter);
            ui.Bar(340, 566, 300, 20, elapsed / 43200, ui.gold);
            ui.Text(320, 600, 340, "Vượt thêm ải để tăng thu nhập.", ui.small, 30, align: TextAnchor.UpperCenter);
            ui.Surface(680, 206, 580, 410, Color.white, catsFrame: "Roster");
            ui.Text(700, 218, 540, "CHIẾN LỢI PHẨM ĐANG CHỜ", ui.subtitle, 36);
            var gains = rewards.Where(r => r.Value > 0).Take(6).ToList();
            if (gains.Count == 0)
                ui.Text(700, 380, 540, "Chưa có gì để nhận · quay lại sau ít phút nhé!", ui.label, 40, align: TextAnchor.UpperCenter);
            for (int i = 0; i < gains.Count; i++)
            {
                float x = 700 + i % 2 * 276, y = 266 + i / 2 * 112;
                string icon = StudioCanvas.RewardIcon(gains[i].Key);
                ui.Surface(x, y, 262, 100, Color.white, catsFrame: "Tile");
                if (icon != null)
                    ui.Art(x + 12, y + 18, 64, 64, icon);
                ui.Text(x + 86, y + 18, 166, "+" + CatTanksGame.N(gains[i].Value), ui.subtitle, 36);
                ui.Text(x + 86, y + 54, 166, CatTanksGame.Currency(gains[i].Key), ui.small, 28);
            }

            if (ui.IllustratedButton(680, 636, 580, 90, elapsed < 60
                ? "ĐANG TÍCH LŨY • ĐỢI 1 PHÚT"
                : "NHẬN TOÀN BỘ", "item-afkChest", elapsed >= 60, true))
            {
                townUi.ClaimIdle();
                game.modal = ModalId.None;
            }

            ui.Enlarge(26);
        }

        // ---- Bách khoa ----
        internal struct BookEntry
        {
            public string asset, name, info;
        }

        List<BookEntry> BookEntries()
        {
            if (game.bookTab == 3)
                return game.db.monsters.Select(d => new BookEntry { asset = d.asset, name = d.name, info = $"HP {CatTanksGame.N(d.hp)} · ATK {CatTanksGame.N(d.damage)}" + (d.armor > 0
                    ? $" · Giáp {d.armor:0%}"
                    : "") + $"\n\n{d.description}" }).ToList();
            if (game.bookTab == 4)
                return game.db.cats.Select(d => new BookEntry { asset = d.id, name = d.name, info = $"{d.rarity} · {BarracksScreens.RoleName(d.role)}\n{(d.specialty == "operator" ? "Chuyên vận hành pháo" : "Chuyên bộ binh")}" }).ToList();
            string prefix = game.bookTab == 0 ? "turret" : game.bookTab == 1 ? "gun" : "pack";
            return game.db.weapons.Where(w => w.id.StartsWith(prefix)).Select(d => new BookEntry { asset = d.asset, name = d.name, info = $"ATK {CatTanksGame.N(d.damage)} · {d.rate:0.##}s/phát\n\n{d.description}" }).ToList();
        }

        internal void Book()
        {
            ui.PopupFrame(98, 90, 1404, 740, "Bách khoa trăng xanh", true);
            string[] names =
            {
                "THÁP PHÁO",
                "VŨ KHÍ MÈO",
                "CHIM CHIẾN",
                "QUÁI VẬT",
                "MÈO"
            };
            string[] icons =
            {
                "turret-0",
                "gun-0",
                "pack-0",
                "bug-0",
                "cat-0"
            };
            for (int i = 0; i < 5; i++)
                if (ui.TabButton(134 + i * 268, 165, 258, 54, names[i], game.bookTab == i, icons[i]))
                {
                    game.bookTab = i;
                    bookPick = 0;
                    game.scroll = Vector2.zero;
                }

            var entries = BookEntries();
            ui.Surface(124, 232, 900, 575, Color.white, catsFrame: "Roster");
            game.scroll = ui.BeginScroll(new Rect(140, 248, 868, 543), game.scroll, new Rect(0, 0, 850, Mathf.Ceil(entries.Count / 5f) * 190));
            for (int i = 0; i < entries.Count; i++)
            {
                if (ui.IllustratedButton(i % 5 * 172,
                    i / 5 * 190,
                    164,
                    180,
                    entries[i].name,
                    entries[i].asset,
                    content: StudioButtonLayout.Content.Tile,
                    selected: bookPick == i))
                    bookPick = i;
                ui.Enlarge(17);
            }

            ui.EndScroll();
            ui.Surface(1040, 232, 436, 575, Color.white, catsFrame: "Detail");
            if (entries.Count == 0)
                return;
            bookPick = Mathf.Clamp(bookPick, 0, entries.Count - 1);
            var pick = entries[bookPick];
            ui.Text(1062, 246, 392, pick.name, ui.title, 56, size: 34);
            ui.Art(1070, 310, 376, 220, pick.asset);
            ui.Text(1064, 546, 388, pick.info, ui.small, 250);
        }

        // ---- Quay về sau trận: trận đấu trường về lại Đấu trường, còn lại về màn chính ----
        internal void ReturnFromBattle()
        {
            bool arena = game.battle != null && game.battle.arena;
            game.Hub();
            if (arena)
            {
                game.page = PageId.Town;
                game.tab = TabId.Arena;
            }
            else
                game.page = PageId.March;
            game.scroll = Vector2.zero;
        }


        void ToggleSound()
        {
            game.muted = !game.muted;
            PlayerPrefs.SetInt("CatTanks.Muted", game.muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        internal void Settings()
        {
            ui.PopupFrame(430, 120, 740, 620, "Cài đặt", true);
            ui.SettingRow(170, "Tên chỉ huy", ui.MascotArt("mascot_commander"));
            ui.NameInput(740, 182, 374, 50);
            ui.SettingRow(256, "Âm thanh", "UI/music");
            if (ui.TogglePill(256, !game.muted))
                ToggleSound();
            ui.SettingRow(342, "Toàn màn hình", "Setting");
            if (ui.TogglePill(342, Screen.fullScreen))
                Screen.fullScreen = !Screen.fullScreen;
            ui.SettingRow(428, "Giảm chuyển động", "Interface/Cats/Speed");
            if (ui.TogglePill(428, ui.reduceMotion))
            {
                ui.reduceMotion = !ui.reduceMotion;
                PlayerPrefs.SetInt("CatTanks.ReducedMotion", ui.reduceMotion ? 1 : 0);
                PlayerPrefs.Save();
            }

            if (!game.inBattle
                && ui.IllustratedButton(470, 526, 320, 64, "Thử thách trăng · 6 đợt", "Badge_Crown", normalSpriteKey: "blue")
                && unlocks.FeatureGate(FeatureId.Classic))
                game.StartBattle(true);
            // Trong trận, Bách khoa mở từ đây (nút trên HUD đã bỏ); phím B vẫn dùng được.
            if (game.inBattle && ui.IllustratedButton(470, 526, 320, 64, "Bách khoa", "Book_1_Purple", normalSpriteKey: "blue"))
                game.modal = ModalId.Book;
            if (ui.Button(810, 526, 320, 64, "Xuất hồ sơ JSON"))
            {
                game.profile.Save();
                string path = Path.Combine(Application.persistentDataPath, "cattanks-export-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
                File.WriteAllText(path, JsonConvert.SerializeObject(game.profile, Formatting.Indented));
                game.Notify("Đã xuất: " + path);
            }

            ui.Text(470, 598, 660, "Tiến trình tự lưu trên máy  ·  Esc hoặc chạm ra ngoài để đóng", ui.small, 28, align: TextAnchor.UpperCenter);
            if (ui.Button(470, 638, 660, 80, "LƯU & ĐÓNG", true, true))
            {
                game.profile.Save();
                game.modal = ModalId.None;
            }

            ui.Enlarge(26);
        }

        internal void ToggleBook()
        {
            if (game.modal == ModalId.Book)
                game.modal = ModalId.None;
            else if (game.modal == ModalId.None && (!game.inBattle || (!game.paused && !game.resolved)))
                game.modal = ModalId.Book;
        }
    }
}
