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
        // ---- Rương AFK (MÀN DỌC: rương và đồng hồ ở trên, chiến lợi phẩm ở dưới) ----
        internal void ChestPopup()
        {
            float elapsed = Mathf.Clamp(Profile.Now - game.profile.lastIdle, 0, 43200);
            var rewards = game.profile.Idle(Profile.Now);
            ui.PopupFrame(30, 300, 840, 1000, "Rương AFK", true);
            bool scene = ui.HasArt("Interface/Banners/Afk");
            if (scene)
                ui.Art(56, 344, 788, 258, "Interface/Banners/Afk");
            else
                ui.Art(300, 352, 300, 250, "item-afkChest");
            // Rương đầy (đủ 12 giờ) thì lắc từng đợt để giục nhận; chưa đầy thì nhún nhẹ.
            if (scene)
            {
            }
            else if (elapsed >= 43200 - 60)
                ui.Shake(7);
            else
                ui.Bob(3, 2.8f);
            ui.Text(280,
                604,
                340, $"{Mathf.FloorToInt(elapsed / 3600):00}:{Mathf.FloorToInt(elapsed % 3600 / 60):00}:{Mathf.FloorToInt(elapsed % 60):00}",
                ui.title,
                60,
                align: TextAnchor.UpperCenter,
                size: 44);
            ui.Text(280, 664, 340, "TÍCH LŨY TỐI ĐA 12 GIỜ", ui.small, 28, align: TextAnchor.UpperCenter);
            ui.Bar(200, 700, 500, 20, elapsed / 43200, ui.gold);
            ui.Text(130, 730, 640, "Vượt thêm ải để tăng thu nhập.", ui.small, 30, align: TextAnchor.UpperCenter);
            ui.Surface(56, 776, 788, 390, Color.white, catsFrame: "Roster");
            ui.Text(76, 788, 748, "CHIẾN LỢI PHẨM ĐANG CHỜ", ui.subtitle, 36);
            var gains = rewards.Where(r => r.Value > 0).Take(6).ToList();
            if (gains.Count == 0)
                ui.Text(76, 940, 748, "Chưa có gì để nhận · quay lại sau ít phút nhé!", ui.label, 40, align: TextAnchor.UpperCenter);
            for (int i = 0; i < gains.Count; i++)
            {
                float x = 76 + i % 2 * 378, y = 836 + i / 2 * 106;
                string icon = StudioCanvas.RewardIcon(gains[i].Key);
                ui.Surface(x, y, 366, 96, Color.white, catsFrame: "Tile");
                ui.PopIn(.08f + i * .06f, null, .5f);
                if (icon != null)
                {
                    ui.Art(x + 12, y + 16, 64, 64, icon);
                    ui.PopIn(.12f + i * .06f);
                }

                ui.Text(x + 86, y + 14, 270, "+" + CatTanksGame.N(gains[i].Value), ui.subtitle, 36);
                ui.Text(x + 86, y + 52, 270, CatTanksGame.Currency(gains[i].Key), ui.small, 28);
            }

            if (ui.IllustratedButton(56, 1182, 788, 96, elapsed < 60
                ? "ĐANG TÍCH LŨY • ĐỢI 1 PHÚT"
                : "NHẬN TOÀN BỘ", "item-afkChest", elapsed >= 60, true))
            {
                townUi.ClaimIdle(new Vector2(450, 480));
                game.modal = ModalId.None;
            }

            ui.Enlarge(28);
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
                    : "") + $"\n\n{d.description}" })
                    // Trùm riêng từng vùng (BossRoster) xếp sau các loài thường.
                    .Concat((game.db.bosses ?? new List<BossDef>()).Select(b =>
                    {
                        var stage = game.db.stages.FirstOrDefault(s => s.Art == b.art && s.boss);
                        var d = BossRoster.Def(game.db, stage);
                        string zone = stage == null ? "" : " · " + stage.name.Substring(0, stage.name.LastIndexOf(' '));
                        return new BookEntry { asset = BossRoster.Art(d), name = d.name, info = $"TRÙM VÙNG {b.art}{zone}" + (d.flying ? " · Bay" : "") + (d.armor > 0 ? $" · Giáp {d.armor:0%}" : "") + "\n\n" + b.hint };
                    })).ToList();
            if (game.bookTab == 4)
                return game.db.cats.Select(d => new BookEntry { asset = d.id, name = d.name, info = $"{d.rarity} · {BarracksScreens.RoleName(d.role)}\n{(d.specialty == "operator" ? "Chuyên vận hành pháo" : "Chuyên bộ binh")}" }).ToList();
            string prefix = game.bookTab == 0 ? "turret" : game.bookTab == 1 ? "gun" : "pack";
            return game.db.weapons.Where(w => w.id.StartsWith(prefix)).Select(d => new BookEntry { asset = d.asset, name = d.name, info = $"ATK {CatTanksGame.N(d.damage)} · {d.rate:0.##}s/phát\n\n{d.description}" }).ToList();
        }

        // MÀN DỌC: tab ngang, lưới thẻ 5 cột ở trên, chi tiết ở dưới.
        internal void Book()
        {
            ui.PopupFrame(14, 150, 872, 1380, "Bách khoa trăng xanh", true);
            string[] names =
            {
                "PHÁO",
                "VŨ KHÍ",
                "CHIM",
                "QUÁI",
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
                if (ui.TabButton(30 + i * 169, 216, 164, 62, names[i], game.bookTab == i, icons[i]))
                {
                    game.bookTab = i;
                    bookPick = 0;
                    game.scroll = Vector2.zero;
                }

            var entries = BookEntries();
            ui.Surface(30, 290, 840, 640, Color.white, catsFrame: "Roster");
            game.scroll = ui.BeginScroll(new Rect(44, 304, 812, 612), game.scroll, new Rect(0, 0, 804, Mathf.Ceil(entries.Count / 4f) * 190));
            for (int i = 0; i < entries.Count; i++)
            {
                if (ui.IllustratedButton(i % 4 * 203,
                    i / 4 * 190,
                    195,
                    180,
                    entries[i].name,
                    entries[i].asset,
                    content: StudioButtonLayout.Content.Tile,
                    selected: bookPick == i))
                    bookPick = i;
                ui.Enlarge(22);
            }

            ui.EndScroll();
            ui.Surface(30, 940, 840, 574, Color.white, catsFrame: "Detail");
            if (entries.Count == 0)
                return;
            bookPick = Mathf.Clamp(bookPick, 0, entries.Count - 1);
            var pick = entries[bookPick];
            ui.Text(52, 954, 796, pick.name, ui.title, 56, size: 34);
            ui.Art(52, 1020, 340, 240, pick.asset);
            ui.Text(410, 1020, 440, pick.info, ui.small, 470);
        }

        // ---- Quay về sau trận: trận đấu trường về lại Đấu trường, còn lại về màn chính ----
        internal void ReturnFromBattle()
        {
            bool arena = game.battle != null && game.battle.arena, tower = game.battle != null && game.battle.tower;
            game.Hub();
            // Từ tháp về thì mở lại cửa sổ tháp, để thấy tầng kế tiếp ngay.
            if (tower)
                game.modal = TowerModal;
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
            ui.PopupFrame(40, 330, 820, 660, "Cài đặt", true);
            ui.SettingRow(380, "Tên chỉ huy", ui.MascotArt("mascot_commander"));
            ui.NameInput(440, 392, 374, 50);
            ui.SettingRow(466, "Âm thanh", "UI/music");
            if (ui.TogglePill(466, !game.muted))
                ToggleSound();
            ui.SettingRow(552, "Toàn màn hình", "Setting");
            if (ui.TogglePill(552, Screen.fullScreen))
                Screen.fullScreen = !Screen.fullScreen;
            ui.SettingRow(638, "Giảm chuyển động", "Interface/Cats/Speed");
            if (ui.TogglePill(638, ui.reduceMotion))
            {
                ui.reduceMotion = !ui.reduceMotion;
                PlayerPrefs.SetInt("CatTanks.ReducedMotion", ui.reduceMotion ? 1 : 0);
                PlayerPrefs.Save();
            }

            if (!game.inBattle
                && ui.IllustratedButton(70, 736, 372, 70, "Thử thách trăng · 6 đợt", "Badge_Crown", normalSpriteKey: "blue")
                && unlocks.FeatureGate(FeatureId.Classic))
                game.StartBattle(true);
            // Trong trận, Bách khoa mở từ đây (nút trên HUD đã bỏ); phím B vẫn dùng được.
            if (game.inBattle && ui.IllustratedButton(70, 736, 372, 70, "Bách khoa", "Book_1_Purple", normalSpriteKey: "blue"))
                game.modal = ModalId.Book;
            if (ui.Button(458, 736, 372, 70, "Xuất hồ sơ JSON"))
            {
                game.profile.Save();
                string path = Path.Combine(Application.persistentDataPath, "cattanks-export-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
                File.WriteAllText(path, JsonConvert.SerializeObject(game.profile, Formatting.Indented));
                game.Notify("Đã xuất: " + path);
            }

            ui.Text(70, 820, 760, "Tiến trình tự lưu trên máy  ·  chạm ra ngoài để đóng", ui.small, 28, align: TextAnchor.UpperCenter);
            if (ui.Button(70, 862, 760, 100, "LƯU & ĐÓNG", true, true))
            {
                game.profile.Save();
                game.modal = ModalId.None;
            }

            ui.Enlarge(28);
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
