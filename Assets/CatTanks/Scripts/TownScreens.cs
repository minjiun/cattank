using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    // Thành mèo, Đấu trường và Nhiệm vụ theo bố cục quen thuộc của game idle (chỉ cách sắp xếp, art vẫn là của CatTanks):
    // Thành mèo là thị trấn với các công trình lớn → Gọi đồng đội / Tiếp tế mở riêng, nút ‹ về thị trấn;
    // Đấu trường là danh sách đối thủ có nút THÁCH ĐẤU từng dòng; Nhiệm vụ có thanh rương ngày ở trên và nút ĐI / NHẬN từng dòng.
    public sealed partial class TownScreens : GamePart
    {
        internal const string TownHubView = "town-hub", TavernView = "town-tavern", StoreView = "town-store", PvpView = "town-pvp", QuestView = "quests-board";
        static readonly string[] TownTabs =
        {
            "hub",
            "summon",
            "shop",
            "arena"
        };
        string shopFilter = "";
        string TownViewKey() => game.tab switch
        {
            TabId.Summon => TavernView,
            TabId.Shop => StoreView,
            TabId.Arena => PvpView,
            _ => TownHubView
        };
        internal string TownTitle => game.tab switch
        {
            TabId.Summon => SummonTabLabel,
            TabId.Shop => "Tiếp tế",
            TabId.Arena => "Đấu trường",
            _ => "Thành mèo"
        };

        internal const float TownArtworkX = 1600f / 1672f;
        internal const float TownArtworkY = 900f / 941f;
        static readonly Rect[] TownCardBounds =
        {
            new Rect(108, 105, 481, 675),
            new Rect(596, 105, 478, 675),
            new Rect(1081, 105, 482, 675)
        };
        // ---- Thị trấn: ba công trình lớn ----
        internal void TownHubUI()
        {
            const float artTop = 96 * TownArtworkY;
            ui.Art(0, artTop, 1600, 900 - artTop, "Interface/Cats/TownHubArtwork");
            string[] tabs =
            {
                "summon",
                "shop",
                "arena"
            };
            string[] names =
            {
                SummonTabLabel,
                "Tiếp tế",
                "Đấu trường"
            };
            string[] status =
            {
                unlocks.FeatureOpen(FeatureId.Summon)
                    ? $"{game.profile.Get(ResourceId.SummonScroll)} vé · còn {10 - game.profile.pityElite} lượt đến <color=#ffe45b>Elite</color>"
                    : unlocks.FeatureLockText(FeatureId.Summon),
                unlocks.FeatureOpen(FeatureId.Shop) ? "Hàng làm mới mỗi ngày" : unlocks.FeatureLockText(FeatureId.Shop),
                unlocks.FeatureOpen(FeatureId.Arena)
                    ? $"{game.profile.rating} điểm · {game.profile.Get(ResourceId.ArenaToken)} huy hiệu"
                    : unlocks.FeatureLockText(FeatureId.Arena)
            };
            for (int i = 0; i < TownCardBounds.Length; i++)
            {
                var card = TownCardBounds[i];
                if (TownArtworkButton(card, names[i]))
                {
                    game.tab = tabs[i];
                    game.scroll = Vector2.zero;
                }

                ui.Text((card.x + 35) * TownArtworkX,
                    132 * TownArtworkY,
                    (card.width - 70) * TownArtworkX,
                    status[i],
                    ui.subtitle,
                    55 * TownArtworkY,
                    richText: true,
                    align: TextAnchor.MiddleCenter,
                    size: 25);
                ui.Text((card.center.x - 129) * TownArtworkX,
                    688 * TownArtworkY,
                    258 * TownArtworkX,
                    names[i],
                    ui.subtitle,
                    61 * TownArtworkY,
                    align: TextAnchor.MiddleCenter,
                    size: 32);
                unlocks.TownCardBadge(card, tabs[i], i == 0 ? unlocks.DotSummon : i == 2 && unlocks.DotArena);
            }

            // Ảnh nền có vẽ sẵn một thanh điều hướng kiểu cũ ở đáy (từ y≈764): phủ kín bằng thanh thật để icon giống mọi màn khác.
            hubUi.BottomNav(762);
        }

        bool TownArtworkButton(Rect bounds, string name)
        {
            bool clicked = ui.Button(bounds.x * TownArtworkX,
                bounds.y * TownArtworkY,
                bounds.width * TownArtworkX,
                bounds.height * TownArtworkY,
                name);
            if (ui.dispatchOnly)
                return clicked;
            StudioNineSlice.Apply(ui.lastButton.image, null);
            ui.lastButton.image.color = Color.white;
            ui.lastButton.text.color = Color.clear;
            var colors = ui.lastButton.button.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(.61f, .83f, 1f, .13f);
            colors.pressedColor = new Color(.04f, .09f, .25f, .25f);
            colors.selectedColor = new Color(.61f, .83f, 1f, .22f);
            colors.disabledColor = Color.clear;
            colors.fadeDuration = 0;
            ui.lastButton.button.colors = colors;
            return clicked;
        }

        // ---- Gọi đồng đội: linh vật lớn ở giữa, bảo hiểm Elite, hai nút gọi ở đáy ----
        internal void TavernUI()
        {
            bool unlocked = unlocks.FeatureOpen(FeatureId.Summon);
            ui.Text(130, 108, 1100, "Một tín hiệu. Một đồng đội mới.", ui.title, 55);
            ui.Text(130, 166, 1340, unlocked
                ? "Bảo đảm mèo Elite sau 10 lượt. Bản sao giúp đồng đội thăng bậc."
                : unlocks.FeatureLockText(FeatureId.Summon).ToUpper() + " • Nâng cấp ba mèo đầu tiên trong Doanh trại để tiến xa hơn.", ui.label, 36);
            ui.Surface(230, 214, 1140, 430, Color.white, catsFrame: "Roster");
            ui.Art(290, 300, 300, 300, "cat-2");
            ui.Art(600, 236, 400, 390, "cat-0");
            ui.Art(1010, 300, 300, 300, "cat-4");
            ui.Surface(400, 656, 800, 84, Color.white, catsFrame: "Ink");
            ui.Text(420,
                664,
                760, $"{game.profile.Get(ResourceId.SummonScroll)} VÉ ĐANG CÓ   •   Còn {10 - game.profile.pityElite} lượt đến mèo Elite",
                ui.subtitle,
                36,
                align: TextAnchor.UpperCenter);
            ui.Bar(440, 708, 720, 18, game.profile.pityElite / 10f, ui.gold);
            if (ui.IllustratedButton(230, 762, 540, 90, "GỌI 1 LẦN  •  1 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && game.profile.Get(ResourceId.SummonScroll) >= 1, normalSpriteKey: "blue"))
            {
                game.Notify(game.profile.Summon(game.db, 1));
                game.Changed(game.toast);
            }

            ui.Enlarge(26);
            if (ui.IllustratedButton(830, 762, 540, 90, "GỌI 10 LẦN  •  10 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && game.profile.Get(ResourceId.SummonScroll) >= 10, true))
            {
                game.Notify(game.profile.Summon(game.db, 10));
                game.Changed(game.toast);
            }

            ui.Enlarge(26);
        }

        // ---- Tiếp tế: danh mục bên trái, lưới hàng bên phải ----
        static readonly (string name, string currency, int price, string item, int amount, int limit)[] ShopStock =
        {
            ("Lồng thú", "coins", 1500, "beastCage", 1, 5),
            ("Lồng thú", "gem", 80, "beastCage", 1, 5),
            ("Lồng trăng", "gem", 250, "moonCage", 1, 2),
            ("10 thức ăn", "coins", 200, "monsterChow", 10, 5),
            ("Vé triệu hồi", "gem", 100, "summonScroll", 1, 10),
            ("100 bụi", "coins", 500, "spiritDust", 100, 3),
            ("150 bụi", "arenaToken", 8, "spiritDust", 150, 5),
            ("20 tinh chất", "arenaToken", 8, "soulEssence", 20, 3),
            ("5 đá rèn", "arenaToken", 10, "forgeStone", 5, 3),
            ("Vé triệu hồi", "arenaToken", 16, "summonScroll", 1, 2),
            ("15 thức ăn", "arenaToken", 6, "monsterChow", 15, 5),
            ("Lõi kỹ năng", "arenaToken", 40, "skillCore", 1, 1)
        };
        internal void StoreUI()
        {
            game.profile.RefreshDay();
            ui.Text(130, 108, 700, "Trạm tiếp tế", ui.title, 55);
            ui.Text(700,
                120,
                780, $"Làm mới mỗi ngày  •  {game.profile.Get(ResourceId.ArenaToken)} huy hiệu  •  {CatTanksGame.N(game.profile.Get(ResourceId.SpiritDust))} bụi",
                ui.small,
                30,
                align: TextAnchor.UpperRight);
            string[] filters =
            {
                "",
                "coins",
                "gem",
                "arenaToken"
            }, names =
            {
                "Tất cả",
                "Xu",
                "Ngọc",
                "Huy hiệu"
            };
            string[] icons =
            {
                "Chest_Gold",
                StudioCanvas.RewardIcon(ResourceId.Coins),
                StudioCanvas.RewardIcon(ResourceId.Gem),
                "item-arenaToken"
            };
            ui.Surface(118, 210, 222, 660, Color.white, catsFrame: "Ink");
            for (int i = 0; i < filters.Length; i++)
                if (ui.TabButton(134, 226 + i * 88, 190, 74, names[i], shopFilter == filters[i], icons[i]))
                {
                    shopFilter = filters[i];
                }

            ui.Surface(356, 210, 1126, 660, Color.white, catsFrame: "Roster");
            int shown = 0;
            for (int i = 0; i < ShopStock.Length; i++)
            {
                var v = ShopStock[i];
                if (shopFilter != "" && v.currency != shopFilter)
                    continue;
                string key = "shop-" + i;
                int bought = game.profile.bought.TryGetValue(key, out int n) ? n : 0;
                float x = 372 + shown % 4 * 276, y = 226 + shown / 4 * 212;
                shown++;
                ui.Surface(x, y, 264, 200, Color.white, catsFrame: "Tile");
                ui.Art(x + 14, y + 14, 76, 76, StudioCanvas.RewardIcon(v.item) ?? "item-" + v.item);
                ui.Text(x + 100, y + 14, 152, v.name, ui.subtitle, 52, size: 24);
                ui.Text(x + 100, y + 72, 152, $"Còn {v.limit - bought}/{v.limit}", ui.small, 26);
                bool open = unlocks.FeatureOpen(FeatureId.Shop);
                bool canBuy = open && bought < v.limit && game.profile.Get(v.currency) >= v.price;
                string caption = !open
                    ? unlocks.FeatureLockText(FeatureId.Shop).ToUpper()
                    : bought >= v.limit
                    ? "HẾT HÔM NAY"
                    : game.Cost((v.currency, v.price));
                if (ui.Button(x + 14, y + 132, 236, 54, caption, canBuy, true))
                    if (game.Pay((v.currency, v.price)))
                    {
                        game.profile.Add(v.item, v.amount);
                        game.profile.bought[key] = bought + 1;
                        game.Changed("Đã nhận " + v.name);
                    }
            }
        }

        // ---- Đấu trường: hồ sơ bên trái, danh sách đối thủ bên phải ----
        internal void PvpUI()
        {
            bool unlocked = unlocks.FeatureOpen(FeatureId.Arena);
            ui.Surface(118, 112, 440, 640, Color.white, catsFrame: "Detail");
            ui.Art(198, 136, 280, 240, ui.MascotArt("mascot_commander"));
            ui.Text(138, 384, 400, game.profile.name, ui.title, 56, align: TextAnchor.UpperCenter, size: 36);
            ui.Text(138, 444, 400, $"{CatTanksGame.N(game.profile.rating)} ĐIỂM", ui.subtitle, 40, align: TextAnchor.UpperCenter, size: 30);
            ui.Surface(150, 500, 376, 64, Color.white, catsFrame: "Ink");
            ui.Art(166, 508, 48, 48, "item-arenaToken");
            ui.Text(224, 516, 290, $"{game.profile.Get(ResourceId.ArenaToken)} huy hiệu", ui.subtitle, 36);
            ui.Text(150, 582, 376, unlocked
                ? "Đối thủ mô phỏng dùng đội quái theo tiến độ, có AI kỹ năng. Điểm tính theo rating đối thủ. Tối đa 40 huy hiệu mỗi ngày; xu và bụi cho 5 trận thắng đầu."
                : "VƯỢT ẢI " + unlocks.FeatureStage(FeatureId.Arena) + " ĐỂ MỞ KHÓA ĐẤU TRƯỜNG", ui.small, 170);
            ui.Text(586, 112, 700, "Chọn đối thủ", ui.title, 55);
            for (int i = 0; i < Opponent.All.Length; i++)
            {
                // 6 dòng, dòng cuối kết thúc ở y=752 để không chạm tab Đấu trường đang nhô lên (y=762).
                var o = Opponent.All[i];
                float y = 172 + i * 98;
                ui.Surface(578, y, 904, 90, Color.white, catsFrame: game.selectedOpponent == i ? "Roster" : "Tile");
                ui.Art(594, y + 7, 76, 76, "beast-" + i);
                ui.Text(684, y + 9, 330, $"{o.name} · Cấp {o.level}", ui.subtitle, 36);
                ui.Text(684, y + 49, 330, $"{CatTanksGame.N(o.rating)} điểm", ui.small, 30);
                ui.Text(1010,
                    y + 15,
                    230, $"Thắng +{Battle.RatingDelta(game.profile.rating, o.rating, true)}\nThua {Battle.RatingDelta(game.profile.rating, o.rating, false)}",
                    ui.small,
                    60);
                if (ui.Button(1260, y + 15, 206, 60, "THÁCH ĐẤU", unlocked, true))
                {
                    game.selectedOpponent = i;
                    game.StartBattle(false, true);
                }

                ui.Enlarge(22);
            }

            hubUi.BottomNav();
        }

        // ---- Nhiệm vụ: rương ngày ở trên, mỗi dòng có tiến độ, phần thưởng và nút ĐI / NHẬN ----
        internal void QuestBoardUI()
        {
            game.profile.RefreshDay();
            string[] ids = FeatureUnlocks.QuestIds;
            string[] names =
            {
                "Thu nhận chiến lợi phẩm AFK",
                "Thắng 3 trận hành quân",
                "Nâng cấp đồng đội hoặc pháo",
                "Mở lồng hoặc bắt một quái",
                "Tham gia một trận đấu trường"
            };
            string[] icons =
            {
                "item-afkChest",
                "Battle",
                "item-catXp",
                "item-beastCage",
                "item-arenaToken"
            };
            // Nhiệm vụ của tính năng còn khóa không tính vào rương ngày.
            var counted = ids.Where(unlocks.QuestCounts).ToList();
            bool complete = counted.All(game.profile.claimed.Contains), bonus = game.profile.claimed.Contains("bonus");
            int done = counted.Count(game.profile.claimed.Contains), total = Mathf.Max(1, counted.Count);
            ui.Surface(118, 108, 1364, 128, Color.white, catsFrame: "Ink");
            // Rương ngày khác rương AFK nên dùng hình rương riêng.
            ui.Art(136, 116, 112, 112, "Chest_Gold");
            ui.Text(266, 118, 500, "RƯƠNG NGÀY", ui.title, 48, size: 34);
            int chestCoins = StageScaled("coins",
                3,
                800), chestDust = StageScaled("spiritDust",
                3,
                200), questCoins = StageScaled("coins",
                .3f,
                40), questXp = StageScaled("catXp",
                .3f,
                10);
            ui.Text(266,
                164,
                620, $"{StudioCanvas.CompactNumber(chestCoins)} xu · 20 ngọc · {StudioCanvas.CompactNumber(chestDust)} bụi · 1 vé · 10 thức ăn",
                ui.small,
                26);
            ui.Bar(266, 196, 640, 24, done / (float)total, ui.gold);
            ui.Text(920, 190, 240, $"{done} / {total} NHIỆM VỤ", ui.subtitle, 36);
            if (ui.Button(1200, 140, 262, 70, bonus ? "ĐÃ NHẬN" : complete ? "MỞ RƯƠNG" : "CHƯA ĐỦ", complete && !bonus, complete && !bonus))
            {
                game.profile.claimed.Add("bonus");
                game.profile.Grant(new Dictionary<string, int> { { "coins", chestCoins }, { "spiritDust", chestDust }, { "gem", 20 }, { "summonScroll", 1 }, { "monsterChow", 10 }, { "accountXp", 150 } });
                game.Changed("Đã nhận rương ngày");
            }

            ui.Enlarge(24);
            for (int i = 0; i < 5; i++)
            {
                // 5 dòng, dòng cuối kết thúc ở y=754 để không dính vào tab Nhiệm vụ đang nhô lên (y=762).
                float y = 250 + i * 102;
                int need = i == 1 ? 3 : 1, n = game.profile.daily.TryGetValue(ids[i], out int v) ? v : 0;
                bool claimed = game.profile.claimed.Contains(ids[i]), ready = n >= need && !claimed, lockedQuest = !unlocks.QuestCounts(ids[i]);
                ui.Surface(118, y, 1364, 96, Color.white, catsFrame: ready ? "Roster" : "Detail");
                ui.Art(138, y + 13, 70, 70, icons[i]);
                ui.Text(226, y + 10, 640, names[i], ui.subtitle, 36);
                ui.Bar(226, y + 56, 420, 20, Mathf.Min(n, need) / (float)need, ui.cyan);
                ui.Text(660, y + 52, 100, $"{Mathf.Min(n, need)}/{need}", ui.small, 28);
                ui.Art(800, y + 24, 46, 46, StudioCanvas.RewardIcon(ResourceId.Coins));
                ui.Text(852, y + 32, 70, StudioCanvas.CompactNumber(questCoins), ui.subtitle, 36);
                ui.Art(930, y + 24, 46, 46, "item-catXp");
                ui.Text(982, y + 32, 70, StudioCanvas.CompactNumber(questXp), ui.subtitle, 36);
                if (ui.Button(1220, y + 18, 242, 60, claimed
                    ? "ĐÃ NHẬN"
                    : ready
                    ? "NHẬN"
                    : lockedQuest
                    ? "ẢI " + unlocks.FeatureStage(FeatureUnlocks.QuestFeature(ids[i]))
                    : "ĐI", !claimed
                    && (ready || !lockedQuest), ready, ready
                    ? "button"
                    : "blue"))
                {
                    if (ready)
                    {
                        game.profile.claimed.Add(ids[i]);
                        game.profile.Add(ResourceId.Coins, questCoins);
                        game.profile.Add(ResourceId.CatXp, questXp);
                        game.Changed("Đã nhận thưởng nhiệm vụ");
                    }
                    else
                        GoToQuest(ids[i]);
                }

                ui.Enlarge(24);
            }

            hubUi.BottomNav();
        }

        // Thưởng nhiệm vụ và rương ngày tính theo thưởng vượt ải lần đầu của ải cao nhất đã qua, để không lỗi thời khi đi sâu.
        int StageScaled(string key, float factor, int min)
        {
            var stage = game.db.stages[Mathf.Clamp(game.profile.highestCleared, 1, game.db.stages.Count) - 1];
            int basis = stage.firstClearRewards.TryGetValue(key, out int v) ? v : 0;
            return Mathf.Max(min, Mathf.RoundToInt(basis * factor / 10f) * 10);
        }

        // Nút ĐI đưa tới nơi làm nhiệm vụ.
        void GoToQuest(string id)
        {
            game.scroll = Vector2.zero;
            switch (id)
            {
                case "upgrade":
                    game.page = PageId.Barracks;
                    game.tab = TabId.Cats;
                    break;
                case "capture":
                    game.page = PageId.Barracks;
                    game.tab = TabId.Monsters;
                    break;
                case "pvp":
                    game.page = PageId.Town;
                    game.tab = TabId.Arena;
                    break;
                default:
                    game.page = PageId.March;
                    game.tab = TabId.Cats;
                    break;
            }
        }


        internal string NormalizeTownTab()
        {
            if (Array.IndexOf(TownTabs, game.tab) < 0)
                game.tab = TabId.Hub;
            return TownViewKey();
        }
    }
}
