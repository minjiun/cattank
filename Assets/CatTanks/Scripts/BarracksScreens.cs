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

        // ---- Danh sách mèo ----
        internal void RosterUI()
        {
            ui.Text(130, 108, 700, "Những người giữ pháo đài", ui.title, 55);
            ui.Text(980, 120, 200, $"{game.profile.cats.Count}/{game.db.cats.Count} mèo", ui.subtitle, 40, align: TextAnchor.UpperRight);
            for (int i = 0; i < RoleKeys.Length; i++)
                if (ui.TabButton(130 + i * 144, 166, 136, 48, RoleName(RoleKeys[i]), rosterRole == RoleKeys[i]))
                {
                    rosterRole = RoleKeys[i];
                    rosterPage = 0;
                }

            // 10 thẻ mỗi trang (lưới 5x2); lật trang khi có hơn 10 mèo khớp bộ lọc.
            int matching = game.profile.cats.Count(c => rosterRole == ""
                || game.db.Cat(c.id).role == rosterRole), pages = Mathf.Max(1, (matching + 9) / 10);
            rosterPage = Mathf.Clamp(rosterPage, 0, pages - 1);
            if (pages > 1)
            {
                // đặt ở hàng tiêu đề, giữa tiêu đề và dòng đếm mèo (hàng tab vai trò đã kín tới x≈1130)
                ui.Text(840, 120, 56, $"{rosterPage + 1}/{pages}", ui.small, 30, align: TextAnchor.UpperCenter);
                if (ui.IllustratedButton(898,
                    108,
                    38,
                    44,
                    "‹",
                    "UiBack",
                    rosterPage > 0,
                    content: StudioButtonLayout.Content.Symbol,
                    normalSpriteKey: "blue"))
                    rosterPage--;
                if (ui.IllustratedButton(940,
                    108,
                    38,
                    44,
                    "›",
                    "UiNext",
                    rosterPage < pages - 1,
                    content: StudioButtonLayout.Content.Symbol,
                    normalSpriteKey: "blue"))
                    rosterPage++;
            }

            int skip = rosterPage * 10;
            // Khung và cột nút bên phải dừng ở y≈756 để không chạm tab Doanh trại đang nhô lên (y=762).
            RosterCardGrid(skip);
            // Lối vào các mục còn lại của Doanh trại.
            RosterSectionLinks();

            hubUi.BottomNav();
        }

        void RosterCardGrid(int skip)
        {
            ui.Surface(118, 226, 1078, 530, Color.white, catsFrame: "Roster");
            int shown = 0;
            for (int i = 0; i < game.profile.cats.Count && shown < 10; i++)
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

                float x = 140 + shown % 5 * 210, y = 246 + shown / 5 * 258;
                shown++;
                int rank = RarityRank(def.rarity);
                if (ui.IllustratedButton(x, y, 196, 244, def.name, c.id, content: StudioButtonLayout.Content.Tile, selected: game.selectedCat == i))
                {
                    game.selectedCat = i;
                    game.tab = TabId.Cat;
                }

                if (!ui.dispatchOnly && game.selectedCat != i)
                    StudioNineSlice.Apply(ui.lastButton.image, ui.CatsFrame(rank >= 3 ? "Violet" : rank == 2 ? "Blue" : "Ink"), 18);
                ui.Enlarge(25);
                if (unlocks.CanLevelCat(c))
                    tutorial.GuideButton("cat", true);
                ui.Text(x + 14, y + 10, 80, "Lv " + c.level, ui.subtitle, 32);
                ui.Stars(x + 186 - rank * 19, y + 10, 18, rank);
                unlocks.RedDot(x, y, 196, unlocks.CanLevelCat(c));
            }

            if (shown == 0)
                ui.Text(140,
                    440,
                    1036,
                    "Chưa có mèo vai trò " + RoleName(rosterRole) + ". Gọi thêm đồng đội ở Thành mèo.",
                    ui.label,
                    40,
                    align: TextAnchor.UpperCenter);
        }

        // Lối vào các mục còn lại của Doanh trại.
        void RosterSectionLinks()
        {
            var anchors = game.profile.cats.OrderByDescending(c => c.level).Take(5).ToList();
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
            string[] info =
            {
                $"{game.profile.FloorCount}/5 tầng",
                $"{game.profile.skillSlots.Count(s => !string.IsNullOrEmpty(s))}/4 ô",
                "HP " + CatTanksGame.N(game.profile.MaxHp),
                $"{game.profile.pets.Count}/20 loài",
                anchors.Count == 5 ? "Cấp " + anchors.Min(c => c.level) : "Cần 5 mèo neo"
            };
            for (int i = 0; i < keys.Length; i++)
            {
                string gate = keys[i] == "squad" ? null : keys[i];
                // Pháo đài dùng bánh răng như ở popup mở khóa; hình lâu đài chỉ dành cho Thành mèo.
                string sectionIcon = keys[i] == "fortress" ? "Gear" : "Interface/Cats/Tab-" + keys[i];
                if (ui.IllustratedButton(1214, 226 + i * 106, 270, 98, names[i] + "\n" + (unlocks.FeatureOpen(gate)
                    ? info[i]
                    : unlocks.FeatureLockText(gate)), sectionIcon))
                {
                    game.tab = keys[i];
                    game.scroll = Vector2.zero;
                }

                if (!ui.dispatchOnly && ui.lastButton.layout)
                    ui.lastButton.layout.iconSize = 74;
                ui.Enlarge(24);
                unlocks.FeatureBadge(1214, 226 + i * 106, 270, 98, gate, keys[i] == "skills"
                    ? unlocks.DotSkills
                    : keys[i] == "monsters"
                    ? unlocks.DotMonsters
                    : keys[i] == "squad"
                    && unlocks.FeatureNew("presets"), FeatureUnlocks.LockLabel.None);
            }
        }

        // ---- Chi tiết một mèo ----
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
            // Bảng thông tin bên phải.
            CatSummaryBlock(cat, def, stats);
            CatAscensionBlock(cat, def);
            // Khối nâng cấp: giá ngay trên nút NÂNG CẤP lớn.
            CatLevelUpBlock(cat);
        }

        // Chân dung mèo, nút đổi mèo và các ô trang bị.
        void CatPortraitAndGear(int count, OwnedCat cat)
        {
            ui.Art(0, 0, 1600, 900, "Interface/Cats/CatDetailHangar");
            if (!ui.dispatchOnly)
            {
                const float portraitWidth = 352;
                const float podiumY = 573;
                var portrait = ui.UiArt(cat.id);
                if (!portrait)
                    portrait = game.view.Art(cat.id);
                float portraitHeight = Mathf.Min(350, portraitWidth * portrait.rect.height / portrait.rect.width);
                ui.Art(329, podiumY - portraitHeight, portraitWidth, portraitHeight, cat.id);
            }

            if (ui.IllustratedButton(108, 382, 66, 105, "‹", "UiBack", count > 1, true, StudioButtonLayout.Content.Symbol))
                game.selectedCat = (game.selectedCat + count - 1) % count;
            if (ui.IllustratedButton(831, 382, 66, 105, "›", "UiNext", count > 1, true, StudioButtonLayout.Content.Symbol))
                game.selectedCat = (game.selectedCat + 1) % count;
            GearSlotButton(194, 200, cat, "weapon", "Vũ khí");
            GearSlotButton(194, 360, cat, "helm", "Mũ");
            GearSlotButton(675, 200, cat, "chest", "Áo giáp");
            GearSlotButton(675, 360, cat, "boots", "Giày");
            ArtifactSlotButton(442, 669, cat);
        }

        // Bảng thông tin bên phải: tên, độ hiếm, lực chiến, chỉ số.
        void CatSummaryBlock(OwnedCat cat, CatDef def, Dictionary<string, float> stats)
        {
            ui.Art(909, 105, 622, 742, "Interface/Cats/CatDetailFrame");
            ui.Text(962, 133, 194, def.name, ui.title, 64, size: 49);
            ui.Surface(1164, 149, 117, 45, Color.white, catsFrame: "Rarity");
            ui.Text(1164, 149, 117, def.rarity, ui.subtitle, 45, align: TextAnchor.MiddleCenter, size: 18);
            ui.Stars(1298, 152, 34, RarityRank(def.rarity));
            ui.Text(964, 198, 520, RoleName(def.role).ToUpper() + "  ·  Bậc " + cat.tier, ui.subtitle, 41, size: 23);
            int cap = (int)game.db.balance["ascension"]["levelCaps"][cat.tier];
            int effective = game.profile.EffectiveLevel(cat);
            ui.Surface(946, 251, 550, 79, Color.white, catsFrame: "Ink");
            ui.Art(968, 263, 52, 52, "Interface/Cats/PowerIcon");
            ui.Text(1028, 257, 200, "LỰC CHIẾN", ui.subtitle, 30, size: 20);
            ui.Text(1028,
                278,
                223,
                CatTanksGame.N(stats["maxHp"] * .15f + stats["atk"] * 1.6f + stats["def"] * 1.2f + stats["speed"] * 2),
                ui.title,
                44,
                size: 34);
            ui.Text(1252, 257, 227, $"Cấp {cat.level} / {cap}" + (effective != cat.level
                ? "\nCộng hưởng " + effective
                : ""), ui.subtitle, 61, align: TextAnchor.MiddleRight, size: 23);
            CatStat(966, 343, "Heart", "HP", stats["maxHp"]);
            CatStat(1243, 343, "Sword", "ATK", stats["atk"]);
            CatStat(966, 388, "Shield", "DEF", stats["def"]);
            CatStat(1243, 388, "Speed", "SPD", stats["speed"]);
        }

        // Thăng bậc, di vật và tái chế bản sao.
        void CatAscensionBlock(OwnedCat cat, CatDef def)
        {
            var tiers = ((JObject)game.db.balance["ascension"]["levelCaps"]).Properties().Select(p => p.Name).ToArray();
            int rank = Array.IndexOf(tiers, cat.tier);
            int copies = rank < 11 ? (int)game.db.balance["ascension"]["needSelf"][rank] : 0;
            int essence = 10 + rank * 15;
            ui.Text(966,
                432,
                515, $"Bản sao {cat.copies}/{copies}  ·  Tinh chất {CatTanksGame.N(game.profile.Get(ResourceId.SoulEssence))}/{essence}  ·  Di vật {cat.relic}/10",
                ui.subtitle,
                38,
                size: 19);
            if (ui.Button(957, 476, 255, 63, "Thăng bậc", rank < tiers.Length - 1))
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
            if (ui.IllustratedButton(1228, 476, 263, 63, $"Di vật · {relicCost} đá", "item-relicStone", cat.relic < 10))
            {
                if (game.Pay(("relicStone", relicCost)))
                {
                    cat.relic++;
                    game.Changed();
                }
            }

            if (ui.Button(957, 548, 534, 55, "Tái chế 1 bản sao · +20 tinh chất", cat.copies > 0, normalSpriteKey: "blue"))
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

        // Khối nâng cấp: giá ngay trên nút NÂNG CẤP lớn.
        void CatLevelUpBlock(OwnedCat cat)
        {
            int goldCost = Mathf.FloorToInt(80 * Mathf.Pow(cat.level, 1.45f)), xpCost = Mathf.FloorToInt(25 * Mathf.Pow(cat.level, 1.22f));
            ui.Surface(945, 617, 554, 182, Color.white, catsFrame: "Ink");
            ui.Art(968, 633, 44, 44, StudioCanvas.RewardIcon(ResourceId.Coins));
            ui.Text(1018, 633, 120, CatTanksGame.N(goldCost), ui.subtitle, 44, align: TextAnchor.MiddleLeft, size: 24);
            ui.Art(1142, 633, 40, 44, "item-catXp");
            ui.Text(1187, 633, 105, CatTanksGame.N(xpCost), ui.subtitle, 44, align: TextAnchor.MiddleLeft, size: 24);
            ui.Text(1298, 633, 181, $"Cấp {cat.level} › {cat.level + 1}", ui.subtitle, 44, align: TextAnchor.MiddleRight, size: 22);
            if (ui.Button(963, 685, 518, 100, "NÂNG CẤP", game.profile.Get(ResourceId.Coins) >= goldCost
                && game.profile.Get(ResourceId.CatXp) >= xpCost, true))
            {
                if (game.profile.LevelCat(cat, game.db))
                    game.Changed("Mèo đã lên cấp");
                else
                    game.Notify("Thiếu tài nguyên hoặc đã đạt giới hạn cấp");
            }

            ui.Enlarge(38);
            tutorial.GuideButton("levelup");
        }

        string GearName(Gear g) => g.id.StartsWith("gun")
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
            ui.Enlarge(20);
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
