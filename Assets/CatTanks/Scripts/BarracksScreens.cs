using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CatTanks
{
    // Doanh trại theo bố cục quen thuộc của game idle (chỉ cách sắp xếp, art vẫn là của CatTanks):
    // danh sách mèo là màn mặc định → bấm thẻ mở trang chi tiết (trang bị quanh mèo, nút NÂNG CẤP lớn);
    // các mục Đội hình, Kỹ năng, Pháo đài, Quái thú, Cộng hưởng vào từ cột phải (xem BarracksScreens.Sections.cs).
    public sealed partial class BarracksScreens : GamePart
    {
        internal const string RosterView = "barracks-roster", CatView = "barracks-cat";
        static readonly string[] BarracksTabs =
        {
            "cats",
            "cat",
            "fortress",
            "squad",
            "skills",
            "monsters",
            "presets",
            "nexus"
        };
        static readonly string[] RoleKeys =
        {
            "",
            "TANK",
            "WARRIOR",
            "RANGER",
            "MAGE",
            "HEALER",
            "ASSASSIN"
        };
        string rosterRole = "";
        int rosterPage;
        string BarracksViewKey() => game.tab == TabId.Cat ? CatView : BarracksSectionView();
        internal static string RoleName(string role) => role switch
        {
            "TANK" => "Đỡ đòn",
            "WARRIOR" => "Chiến binh",
            "RANGER" => "Xạ thủ",
            "MAGE" => "Phép",
            "HEALER" => "Hồi máu",
            "ASSASSIN" => "Sát thủ",
            _ => "Tất cả"
        };
        static int RarityRank(string rarity) => rarity switch
        {
            "RARE" => 2,
            "ELITE" => 3,
            "LEGENDARY" => 4,
            "MYTHIC" => 5,
            _ => 1
        };
        internal string BarracksTitle => game.tab switch
        {
            TabId.Cat => game.profile.cats.Count > 0
                ? game.db.Cat(game.profile.cats[Mathf.Clamp(game.selectedCat, 0, game.profile.cats.Count - 1)].id).name
                : "Doanh trại",
            TabId.Fortress => "Pháo đài",
            TabId.Squad or TabId.Presets => "Đội hình",
            TabId.Skills => "Kỹ năng",
            TabId.Monsters => "Quái thú",
            TabId.Nexus => "Cộng hưởng",
            _ => "Doanh trại"
        };

        // ---- Danh sách mèo (MÀN DỌC) ----
        // Tiêu đề → 7 tab vai trò → lưới 4 cột × 4 hàng → hàng 5 lối vào các mục (vừa ngón cái) → thanh điều hướng.
        const int RosterPerPage = 16;
        internal void RosterUI()
        {
            ui.Text(26, 108, 470, "Những người giữ pháo đài", ui.title, 55, size: 34);
            ui.Text(500, 118, 376, $"{game.profile.cats.Count}/{game.db.cats.Count} mèo", ui.subtitle, 42, align: TextAnchor.UpperRight);
            for (int i = 0; i < RoleKeys.Length; i++)
                if (ui.TabButton(20 + i % 4 * 216, 166 + i / 4 * 70, 208, 62, RoleName(RoleKeys[i]), rosterRole == RoleKeys[i]))
                {
                    rosterRole = RoleKeys[i];
                    rosterPage = 0;
                }

            int matching = game.profile.cats.Count(c => rosterRole == ""
                || game.db.Cat(c.id).role == rosterRole), pages = Mathf.Max(1, (matching + RosterPerPage - 1) / RosterPerPage);
            rosterPage = Mathf.Clamp(rosterPage, 0, pages - 1);
            if (pages > 1)
            {
                ui.Text(668, 236, 72, $"{rosterPage + 1}/{pages}", ui.subtitle, 62, align: TextAnchor.MiddleCenter);
                if (ui.IllustratedButton(744,
                    236,
                    64,
                    62,
                    "‹",
                    "UiBack",
                    rosterPage > 0,
                    content: StudioButtonLayout.Content.Symbol,
                    normalSpriteKey: "blue"))
                    rosterPage--;
                if (ui.IllustratedButton(814,
                    236,
                    64,
                    62,
                    "›",
                    "UiNext",
                    rosterPage < pages - 1,
                    content: StudioButtonLayout.Content.Symbol,
                    normalSpriteKey: "blue"))
                    rosterPage++;
            }

            int skip = rosterPage * RosterPerPage;
            RosterCardGrid(skip);
            RosterSectionLinks();

            hubUi.BottomNav();
        }

        void RosterCardGrid(int skip)
        {
            ui.Surface(16, 306, 868, 1008, Color.white, catsFrame: "Roster");
            int shown = 0;
            for (int i = 0; i < game.profile.cats.Count && shown < RosterPerPage; i++)
            {
                var c = game.profile.cats[i];
                var def = game.db.Cat(c.id);
                if (rosterRole != "" && def.role != rosterRole)
                    continue;
                if (skip > 0)
                {
                    skip--;
                    continue;
                }

                float x = 36 + shown % 4 * 210, y = 322 + shown / 4 * 246;
                shown++;
                int rank = RarityRank(def.rarity);
                if (ui.IllustratedButton(x, y, 198, 236, def.name, c.id, content: StudioButtonLayout.Content.Tile, selected: game.selectedCat == i))
                {
                    game.selectedCat = i;
                    game.tab = TabId.Cat;
                }

                if (!ui.dispatchOnly && game.selectedCat != i)
                    StudioNineSlice.Apply(ui.lastButton.image, ui.CatsFrame(rank >= 3 ? "Violet" : rank == 2 ? "Blue" : "Ink"), 18);
                ui.Enlarge(25);
                if (unlocks.CanLevelCat(c))
                    tutorial.GuideButton("cat", true);
                ui.Text(x + 14, y + 8, 100, "Lv " + c.level, ui.subtitle, 38);
                ui.Stars(x + 188 - rank * 19, y + 10, 18, rank);
            }

            if (shown == 0)
                ui.Text(36,
                    700,
                    828,
                    "Chưa có mèo vai trò " + RoleName(rosterRole) + ". Gọi thêm đồng đội ở Thành mèo.",
                    ui.label,
                    80,
                    align: TextAnchor.UpperCenter);
        }

        // Lối vào các mục còn lại của Doanh trại: một hàng 5 ô ngay trên thanh điều hướng.
        void RosterSectionLinks()
        {
            string[] keys =
            {
                "squad",
                "skills",
                "fortress",
                "monsters",
                "nexus"
            };
            string[] names =
            {
                "Đội hình",
                "Kỹ năng",
                "Pháo đài",
                "Quái thú",
                "Cộng hưởng"
            };
            for (int i = 0; i < keys.Length; i++)
            {
                string gate = keys[i] == "squad" ? null : keys[i];
                string sectionIcon = keys[i] == "fortress" ? "Gear" : "Interface/Cats/Tab-" + keys[i];
                float x = 16 + i * 175;
                if (ui.IllustratedButton(x, 1326, 168, 124, names[i], sectionIcon, content: StudioButtonLayout.Content.Tile, normalSpriteKey: "blue"))
                {
                    game.tab = keys[i];
                    game.scroll = Vector2.zero;
                }

                if (!ui.dispatchOnly)
                    ui.SetButtonSprite(ui.lastButton, "blue");
                ui.Enlarge(24);
                unlocks.FeatureBadge(x, 1326, 168, 124, gate, keys[i] == "skills"
                    ? unlocks.DotSkills
                    : keys[i] == "monsters"
                    ? unlocks.DotMonsters
                    : keys[i] == "squad"
                    && unlocks.FeatureNew("presets"), FeatureUnlocks.LockLabel.None);
            }
        }

        // ---- Chi tiết một mèo (MÀN DỌC) ----
        // Nửa trên: mèo đứng trên bục, 4 ô trang bị hai bên, cổ vật dưới chân. Nửa dưới: bảng chỉ số và nút NÂNG CẤP.
        internal void CatDetailUI()
        {
            if (game.profile.cats.Count == 0)
            {
                game.tab = TabId.Cats;
                return;
            }

            int count = game.profile.cats.Count;
            game.selectedCat = Mathf.Clamp(game.selectedCat, 0, count - 1);
            var cat = game.profile.cats[game.selectedCat];
            var def = game.db.Cat(cat.id);
            var stats = game.profile.Stats(cat, game.db);
            CatPortraitAndGear(count, cat);
            CatSummaryBlock(cat, def, stats);
            CatAscensionBlock(cat, def);
            CatLevelUpBlock(cat);
        }

        // Ảnh nền ngang được phóng 1,11 lần và cắt lấy phần có bục (bản chính thức cần vẽ ảnh nền dọc).
        const float HangarScale = 1.11f;
        static float HX(float x) => (x - 100) * HangarScale;
        static float HY(float y) => (y - 92) * HangarScale + 92;
        void CatPortraitAndGear(int count, OwnedCat cat)
        {
            ui.Art(HX(0), HY(0), 1600 * HangarScale, 900 * HangarScale, "Interface/Cats/CatDetailHangar");
            if (!ui.dispatchOnly)
            {
                const float portraitWidth = 352 * HangarScale;
                float podiumY = HY(573);
                var portrait = ui.UiArt(cat.id);
                if (!portrait)
                    portrait = game.view.Art(cat.id);
                float portraitHeight = Mathf.Min(350 * HangarScale, portraitWidth * portrait.rect.height / portrait.rect.width);
                ui.Art(HX(329), podiumY - portraitHeight, portraitWidth, portraitHeight, cat.id);
                // Mèo nhún nhẹ trên bục; chạm vào hoặc vừa nâng cấp thì nảy một cái.
                ui.Bob(5, 2.6f);
                if (catPoked)
                {
                    catPoked = false;
                    ui.Punch(.13f, .45f);
                }
            }

            if (PortraitTap(HX(329) + 60, HY(573) - 300, 352 * HangarScale - 120, 290))
                catPoked = true;

            if (ui.IllustratedButton(8, HY(382), 76, 120, "‹", "UiBack", count > 1, true, StudioButtonLayout.Content.Symbol))
                game.selectedCat = (game.selectedCat + count - 1) % count;
            if (ui.IllustratedButton(816, HY(382), 76, 120, "›", "UiNext", count > 1, true, StudioButtonLayout.Content.Symbol))
                game.selectedCat = (game.selectedCat + 1) % count;
            GearSlotButton(HX(194), HY(200), cat, "weapon", "Vũ khí");
            GearSlotButton(HX(194), HY(360), cat, "helm", "Mũ");
            GearSlotButton(HX(675), HY(200), cat, "chest", "Áo giáp");
            GearSlotButton(HX(675), HY(360), cat, "boots", "Giày");
            ArtifactSlotButton(HX(442), HY(669), cat);
        }

        bool catPoked;
        Dictionary<string, float> statGain;
        float statGainUntil;
        bool PortraitTap(float x, float y, float w, float h)
        {
            bool clicked = ui.Button(x, y, w, h, "");
            if (!ui.dispatchOnly)
            {
                ui.lastButton.image.color = Color.clear;
                ui.lastButton.text.text = "";
            }

            return clicked;
        }

        void CatSummaryBlock(OwnedCat cat, CatDef def, Dictionary<string, float> stats)
        {
            ui.Surface(10, 916, 880, 676, Color.white, catsFrame: "Detail");
            ui.Text(34, 924, 400, def.name, ui.title, 64, size: 46);
            ui.Surface(450, 936, 130, 46, Color.white, catsFrame: "Rarity");
            ui.Text(450, 936, 130, def.rarity, ui.subtitle, 46, align: TextAnchor.MiddleCenter, size: 22);
            ui.Stars(596, 940, 34, RarityRank(def.rarity));
            ui.Text(36, 984, 600, RoleName(def.role).ToUpper() + "  ·  Bậc " + cat.tier, ui.subtitle, 41, size: 25);
            int cap = (int)game.db.balance["ascension"]["levelCaps"][cat.tier];
            int effective = game.profile.EffectiveLevel(cat);
            ui.Surface(26, 1030, 848, 84, Color.white, catsFrame: "Ink");
            ui.Art(44, 1044, 56, 56, "Interface/Cats/PowerIcon");
            ui.Text(112, 1034, 200, "LỰC CHIẾN", ui.subtitle, 32, size: 22);
            ui.Text(112,
                1060,
                300,
                CatTanksGame.N(stats["maxHp"] * .15f + stats["atk"] * 1.6f + stats["def"] * 1.2f + stats["speed"] * 2),
                ui.title,
                44,
                size: 34);
            ui.Text(540, 1040, 316, $"Cấp {cat.level} / {cap}" + (effective != cat.level
                ? "\nCộng hưởng " + effective
                : ""), ui.subtitle, 64, align: TextAnchor.MiddleRight, size: 24);
            CatStat(46, 1128, "Heart", "HP", stats["maxHp"]);
            CatStat(466, 1128, "Sword", "ATK", stats["atk"]);
            CatStat(46, 1174, "Shield", "DEF", stats["def"]);
            CatStat(466, 1174, "Speed", "SPD", stats["speed"]);
        }

        void CatAscensionBlock(OwnedCat cat, CatDef def)
        {
            var tiers = ((JObject)game.db.balance["ascension"]["levelCaps"]).Properties().Select(p => p.Name).ToArray();
            int rank = Array.IndexOf(tiers, cat.tier);
            int copies = rank < 11 ? (int)game.db.balance["ascension"]["needSelf"][rank] : 0;
            int essence = 10 + rank * 15;
            ui.Text(36,
                1222,
                770, $"Bản sao {cat.copies}/{copies}  ·  Tinh chất {CatTanksGame.N(game.profile.Get(ResourceId.SoulEssence))}/{essence}  ·  Di vật {cat.relic}/10",
                ui.subtitle,
                40,
                size: 23);
            popupUi.HelpButton(826, 1216, PopupScreens.HelpTopic.CatGrowth, 46);
            if (ui.Button(26, 1264, 418, 68, "Thăng bậc", rank < tiers.Length - 1))
            {
                if (cat.copies < copies)
                    game.Notify("Thiếu bản sao");
                else if (game.Pay(("soulEssence", essence)))
                {
                    cat.copies -= copies;
                    cat.tier = tiers[rank + 1];
                    game.Changed("Đã thăng bậc " + cat.tier);
                }
            }

            int relicCost = Mathf.Max(10, cat.relic * 10);
            if (ui.IllustratedButton(456, 1264, 418, 68, $"Di vật · {relicCost} đá", "item-relicStone", cat.relic < 10))
            {
                if (game.Pay(("relicStone", relicCost)))
                {
                    cat.relic++;
                    game.Changed();
                }
            }

            if (ui.Button(26, 1340, 848, 64, "Tái chế 1 bản sao · +20 tinh chất", cat.copies > 0, normalSpriteKey: "blue"))
                popupUi.Pick("Tái chế bản sao " + def.name + "?", new[] { "Giữ lại bản sao", "Tái chế • Nhận 20 tinh chất" }, at =>
                {
                    if (at == 1)
                    {
                        cat.copies--;
                        game.profile.Add(ResourceId.SoulEssence, 20);
                        game.Changed("+20 tinh chất");
                    }
                });
        }

        void CatLevelUpBlock(OwnedCat cat)
        {
            int goldCost = Mathf.FloorToInt(80 * Mathf.Pow(cat.level, 1.45f)), xpCost = Mathf.FloorToInt(25 * Mathf.Pow(cat.level, 1.22f));
            ui.Surface(26, 1410, 848, 172, Color.white, catsFrame: "Ink");
            ui.Art(46, 1418, 44, 44, StudioCanvas.RewardIcon(ResourceId.Coins));
            ui.Text(98, 1418, 150, CatTanksGame.N(goldCost), ui.subtitle, 44, align: TextAnchor.MiddleLeft, size: 24);
            ui.Art(262, 1418, 40, 44, "item-catXp");
            ui.Text(310, 1418, 130, CatTanksGame.N(xpCost), ui.subtitle, 44, align: TextAnchor.MiddleLeft, size: 24);
            ui.Text(600, 1418, 256, $"Cấp {cat.level} › {cat.level + 1}", ui.subtitle, 44, align: TextAnchor.MiddleRight, size: 25);
            if (ui.Button(44, 1468, 812, 104, "NÂNG CẤP", game.profile.Get(ResourceId.Coins) >= goldCost
                && game.profile.Get(ResourceId.CatXp) >= xpCost, true))
            {
                var before = game.profile.Stats(cat, game.db);
                if (game.profile.LevelCat(cat, game.db))
                {
                    var after = game.profile.Stats(cat, game.db);
                    statGain = new Dictionary<string, float>
                    {
                        { "HP", after["maxHp"] - before["maxHp"] },
                        { "ATK", after["atk"] - before["atk"] },
                        { "DEF", after["def"] - before["def"] },
                        { "SPD", after["speed"] - before["speed"] }
                    };
                    statGainUntil = Time.unscaledTime + 2.4f;
                    catPoked = true;
                    ui.Sparkle(new Vector2(450, 520), 18, 340);
                    game.Changed("Mèo đã lên cấp");
                }
                else
                    game.Notify("Thiếu tài nguyên hoặc đã đạt giới hạn cấp");
            }

            ui.Enlarge(38);
            tutorial.GuideButton("levelup");
        }        string GearName(Gear g) => g.id.StartsWith("gun")
            ? game.db.Weapon(g.id).name
            : g.id == "gear-helm"
            ? "Mũ giáp"
            : g.id == "gear-chest"
            ? "Áo giáp"
            : "Giày hành quân";
        // Ô trang bị quanh mèo: bấm để rèn, tháo hoặc đổi món cùng loại.
        void GearSlotButton(float x, float y, OwnedCat cat, string slot, string caption)
        {
            var current = cat.gear.TryGetValue(slot, out var uid) ? game.profile.gear.Find(g => g.uid == uid) : null;
            if (EquipmentSlotButton(x, y, 143, 139, caption, current == null ? null : GearAsset(current)))
                PickGear(cat, slot, caption, current);
            if (current != null)
                ui.Stars(x + 10, y + 8, 18, current.stars);
        }

        bool EquipmentSlotButton(float x, float y, float w, float h, string caption, string icon)
        {
            bool empty = icon == null;
            bool clicked = ui.IllustratedButton(x, y, w, h, empty
                ? caption + "\nÔ trống"
                : caption, icon, content: empty
                ? StudioButtonLayout.Content.Centered
                : StudioButtonLayout.Content.Tile);
            if (!ui.dispatchOnly)
                ui.SetButtonSprite(ui.lastButton, empty ? "blue" : "button");
            ui.Enlarge(23);
            return clicked;
        }

        void PickGear(OwnedCat cat, string slot, string caption, Gear current)
        {
            var options = new List<string>();
            var actions = new List<Action>();
            var icons = new List<string>();
            var infos = new List<PickInfo>();
            // Mỗi loại trang bị cộng một chỉ số; vũ khí còn thay luôn súng của mèo khi ra trận.
            bool weapon = slot == "weapon";
            string statIcon = slot == "weapon"
                ? PopupScreens.StatAtk
                : slot == "helm"
                ? PopupScreens.StatHp
                : slot == "chest"
                ? PopupScreens.StatDef
                : PopupScreens.StatSpeed, statName = slot == "weapon"
                ? "ATK"
                : slot == "helm"
                ? "HP"
                : slot == "chest"
                ? "DEF"
                : "Tốc độ";
            float worn = current != null ? Profile.GearStatValue(current, game.db) : 0;
            string GunLine(Gear g)
            {
                var w = game.db.Weapon(g.id);
                return $"{PopupScreens.WeaponShot(w)} · {w.rate:0.##}s";
            }

            string header = current == null
                ? null
                : $"ĐANG DÙNG   {GearName(current)} {current.stars}★      {statName} +{CatTanksGame.N(worn)}" + (weapon
                    ? "      Súng: " + GunLine(current)
                    : "");
            if (current != null)
            {
                int coin = 200 * (current.stars + 1), stone = 5 + current.stars * 5;
                options.Add(current.stars < 5 ? $"Rèn lên {current.stars + 1}★" : "Đã rèn tối đa 5★");
                icons.Add("item-forgeStone");
                float forged = Profile.GearStatValue(current, game.db, 1);
                infos.Add(current.stars < 5
                    ? new PickInfo { foot = $"{coin} xu · {stone} đá rèn" }.Row(statIcon, "+" + CatTanksGame.N(forged), forged - worn)
                    : new PickInfo().Row(statIcon, "+" + CatTanksGame.N(worn)));
                actions.Add(() =>
                {
                    if (current.stars < 5 && game.Pay(("coins", coin), ("forgeStone", stone)))
                    {
                        current.stars++;
                        game.profile.Track("upgrade");
                        game.Changed("Đã rèn trang bị");
                    }
                });
                options.Add("Tháo " + GearName(current));
                icons.Add(GearAsset(current));
                infos.Add(new PickInfo { foot = weapon ? "Mèo dùng lại súng gốc" : null }.Row(statIcon, "+0", -worn));
                actions.Add(() =>
                {
                    cat.gear.Remove(slot);
                    game.Changed("Đã tháo trang bị");
                });
            }

            foreach (var g in game.profile.gear.Where(v => GearSlot(v) == slot && v != current))
            {
                var owner = game.profile.cats.Find(c => c != cat && c.gear.ContainsValue(g.uid));
                options.Add($"{GearName(g)} {g.stars}★");
                icons.Add(GearAsset(g));
                float value = Profile.GearStatValue(g, game.db);
                var info = new PickInfo
                {
                    foot = owner != null ? "của " + game.db.Cat(owner.id).name : null
                }.Row(statIcon, "+" + CatTanksGame.N(value), value - worn);
                if (weapon)
                {
                    var w = game.db.Weapon(g.id);
                    info.Row(PopupScreens.StatPower, GunLine(g));
                    string traits = PopupScreens.WeaponTraits(w);
                    if (traits != "")
                        info.Row(PopupScreens.StatInfo, traits);
                }

                infos.Add(info);
                actions.Add(() =>
                {
                    foreach (var c in game.profile.cats)
                        foreach (var key in c.gear.Where(v => v.Value == g.uid).Select(v => v.Key).ToArray())
                            c.gear.Remove(key);
                    cat.gear[slot] = g.uid;
                    game.Changed("Đã trang bị");
                });
            }

            if (options.Count == 0)
            {
                game.Notify("Chưa có " + caption.ToLower() + ". Trang bị nhận lần đầu vượt ải " + string.Join(", ",
                    game.db.stages.Where(s => !string.IsNullOrEmpty(s.gearReward)).Select(s => s.index)) + ".");
                return;
            }

            popupUi.Pick(caption + " · " + game.db.Cat(cat.id).name, options, at => actions[at](), icons, infos, header);
        }

        void ArtifactSlotButton(float x, float y, OwnedCat cat)
        {
            var artifact = game.profile.artifacts.Find(a => a.id == cat.artifact);
            if (EquipmentSlotButton(x, y, 152, 141, artifact?.name ?? "Cổ vật", artifact == null ? null : "item-artifact"))
            {
                if (game.profile.artifacts.Count == 0)
                {
                    game.Notify("Chưa có cổ vật.");
                    return;
                }

                var choices = new[]
                {
                    ""
                }.Concat(game.profile.artifacts.Select(a => a.id)).ToArray();
                // Cổ vật cộng HP và ATK; chênh lệch tính so với cổ vật mèo này đang đeo.
                int wornHp = artifact?.maxHp ?? 0, wornAtk = artifact?.atk ?? 0;
                var infos = choices.Select(id =>
                {
                    var a = game.profile.artifacts.Find(v => v.id == id);
                    int hp = a?.maxHp ?? 0, atk = a?.atk ?? 0;
                    var owner = a == null ? null : game.profile.cats.Find(c => c != cat && c.artifact == id);
                    return new PickInfo
                    {
                        current = a != null && a == artifact,
                        foot = owner != null ? "của " + game.db.Cat(owner.id).name : null
                    }.Row(PopupScreens.StatHp,
                        "+" + CatTanksGame.N(hp),
                        hp - wornHp).Row(PopupScreens.StatAtk,
                        "+" + CatTanksGame.N(atk),
                        atk - wornAtk);
                });
                popupUi.Pick("Chọn cổ vật", choices.Select(id => string.IsNullOrEmpty(id)
                    ? "Gỡ cổ vật"
                    : game.profile.artifacts.First(a => a.id == id).name), at =>
                {
                    string next = choices[at];
                    foreach (var c in game.profile.cats)
                        if (c.artifact == next)
                            c.artifact = "";
                    cat.artifact = next;
                    game.Changed("Đã cập nhật cổ vật");
                }, choices.Select(id => "item-artifact"), infos, artifact == null
                    ? null
                    : $"ĐANG ĐEO   {artifact.name}      HP +{CatTanksGame.N(wornHp)}      ATK +{CatTanksGame.N(wornAtk)}");
            }
        }


        internal string NormalizeBarracksTab()
        {
            // Trả về key view; tab "gear" cũ đã gộp vào trang chi tiết mèo.
            if (Array.IndexOf(BarracksTabs, game.tab) < 0)
                game.tab = TabId.Cats;
            return BarracksViewKey();
        }
    }
}
