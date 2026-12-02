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
        // ---- Thành mèo (MÀN DỌC) ----
        // Ba công trình cắt từ ảnh nền ngang hiện có: hai ô trên, một ô dưới giữa. Bản chính thức cần vẽ ảnh thị trấn dọc.
        const float TownCardScale = 430f / 481f;
        internal void TownHubUI()
        {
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
            float[] cardX = { 14, 456, 235 }, cardY = { 124, 124, 720 };
            const float s = TownCardScale, cw = 430, ch = 580;
            for (int i = 0; i < TownCardBounds.Length; i++)
            {
                var card = TownCardBounds[i];
                // Khung cắt: chỉ hiện đúng phần ảnh của công trình này.
                game.scroll = ui.BeginScroll(new Rect(cardX[i], cardY[i], cw, ch), game.scroll, new Rect(0, 0, cw, ch));
                ui.Art(-card.x * s, -card.y * s, 1672 * s, 941 * s, "Interface/Cats/TownHubArtwork");
                if (TownArtworkButton(new Rect(0, 0, cw / TownArtworkX, ch / TownArtworkY), names[i]))
                {
                    game.tab = tabs[i];
                    game.scroll = Vector2.zero;
                }

                ui.Text(35 * s,
                    27 * s,
                    (card.width - 70) * s,
                    status[i],
                    ui.subtitle,
                    55 * s,
                    richText: true,
                    align: TextAnchor.MiddleCenter,
                    size: 23);
                ui.Text((card.width / 2 - 129) * s,
                    583 * s,
                    258 * s,
                    names[i],
                    ui.subtitle,
                    61 * s,
                    align: TextAnchor.MiddleCenter,
                    size: 30);
                ui.EndScroll();
            }

            hubUi.BottomNav();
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

        // ---- Gọi đồng đội (MÀN DỌC): ba linh vật ở giữa, bảo hiểm Elite, hai nút gọi xếp chồng ở đáy ----
        internal void TavernUI()
        {
            bool unlocked = unlocks.FeatureOpen(FeatureId.Summon);
            ui.Text(26, 104, 848, "Một tín hiệu. Một đồng đội mới.", ui.title, 55, size: 34);
            ui.Text(26, 160, 848, unlocked
                ? "Bảo đảm mèo Elite sau 10 lượt. Bản sao giúp đồng đội thăng bậc."
                : unlocks.FeatureLockText(FeatureId.Summon).ToUpper() + " • Nâng cấp ba mèo đầu tiên trong Doanh trại để tiến xa hơn.", ui.label, 70, size: 21);
            ui.Surface(16, 240, 868, 730, Color.white, catsFrame: "Roster");
            ui.Art(60, 610, 320, 320, "cat-2");
            ui.Art(520, 610, 320, 320, "cat-4");
            ui.Art(230, 270, 440, 430, "cat-0");
            ui.Surface(16, 986, 868, 110, Color.white, catsFrame: "Ink");
            ui.Text(32,
                996,
                836, $"{game.profile.Get(ResourceId.SummonScroll)} VÉ ĐANG CÓ   •   Còn {10 - game.profile.pityElite} lượt đến mèo Elite",
                ui.subtitle,
                36,
                align: TextAnchor.UpperCenter);
            ui.Bar(60, 1054, 780, 18, game.profile.pityElite / 10f, ui.gold);
            if (ui.IllustratedButton(16, 1116, 868, 110, "GỌI 1 LẦN  •  1 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && game.profile.Get(ResourceId.SummonScroll) >= 1, normalSpriteKey: "blue"))
            {
                game.Notify(game.profile.Summon(game.db, 1));
                game.Changed(game.toast);
            }

            ui.Enlarge(28);
            if (ui.IllustratedButton(16, 1246, 868, 130, "GỌI 10 LẦN  •  10 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && game.profile.Get(ResourceId.SummonScroll) >= 10, true))
            {
                game.Notify(game.profile.Summon(game.db, 10));
                game.Changed(game.toast);
            }

            ui.Enlarge(30);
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
        // MÀN DỌC: bộ lọc là hàng tab ngang ở trên, lưới hàng 3 cột ở dưới.
        internal void StoreUI()
        {
            game.profile.RefreshDay();
            ui.Text(26, 104, 500, "Trạm tiếp tế", ui.title, 55, size: 36);
            ui.Text(26,
                160,
                848, $"Làm mới mỗi ngày  •  {game.profile.Get(ResourceId.ArenaToken)} huy hiệu  •  {CatTanksGame.N(game.profile.Get(ResourceId.SpiritDust))} bụi",
                ui.small,
                30);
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
            ui.Surface(16, 200, 868, 96, Color.white, catsFrame: "Ink");
            for (int i = 0; i < filters.Length; i++)
                if (ui.TabButton(28 + i * 212, 211, 204, 74, names[i], shopFilter == filters[i], icons[i]))
                {
                    shopFilter = filters[i];
                }

            ui.Surface(16, 306, 868, 1180, Color.white, catsFrame: "Roster");
            int shown = 0;
            for (int i = 0; i < ShopStock.Length; i++)
            {
                var v = ShopStock[i];
                if (shopFilter != "" && v.currency != shopFilter)
                    continue;
                string key = "shop-" + i;
                int bought = game.profile.bought.TryGetValue(key, out int n) ? n : 0;
                float x = 30 + shown % 3 * 282, y = 320 + shown / 3 * 290;
                shown++;
                ui.Surface(x, y, 270, 278, Color.white, catsFrame: "Tile");
                ui.Art(x + 80, y + 12, 110, 110, StudioCanvas.RewardIcon(v.item) ?? "item-" + v.item);
                ui.Text(x + 10, y + 126, 250, v.name, ui.subtitle, 36, align: TextAnchor.UpperCenter, size: 24);
                ui.Text(x + 10, y + 164, 250, $"Còn {v.limit - bought}/{v.limit}", ui.small, 26, align: TextAnchor.UpperCenter);
                bool open = unlocks.FeatureOpen(FeatureId.Shop);
                bool canBuy = open && bought < v.limit && game.profile.Get(v.currency) >= v.price;
                string caption = !open
                    ? unlocks.FeatureLockText(FeatureId.Shop).ToUpper()
                    : bought >= v.limit
                    ? "HẾT HÔM NAY"
                    : game.Cost((v.currency, v.price));
                if (ui.Button(x + 14, y + 202, 242, 62, caption, canBuy, true))
                    if (game.Pay((v.currency, v.price)))
                    {
                        game.profile.Add(v.item, v.amount);
                        game.profile.bought[key] = bought + 1;
                        game.Changed("Đã nhận " + v.name);
                    }
            }
        }

        // ---- Đấu trường (MÀN DỌC): hồ sơ ở trên, danh sách đối thủ ở dưới ----
        internal void PvpUI()
        {
            bool unlocked = unlocks.FeatureOpen(FeatureId.Arena);
            ui.Surface(16, 104, 868, 334, Color.white, catsFrame: "Detail");
            ui.Art(32, 116, 230, 198, ui.MascotArt("mascot_commander"));
            ui.Text(280, 122, 580, game.profile.name, ui.title, 56, size: 36);
            ui.Text(280, 180, 580, $"{CatTanksGame.N(game.profile.rating)} ĐIỂM", ui.subtitle, 40, size: 30);
            ui.Surface(280, 236, 588, 64, Color.white, catsFrame: "Ink");
            ui.Art(296, 244, 48, 48, "item-arenaToken");
            ui.Text(354, 252, 500, $"{game.profile.Get(ResourceId.ArenaToken)} huy hiệu", ui.subtitle, 36);
            ui.Text(32, 322, 836, unlocked
                ? "Đối thủ mô phỏng dùng đội quái theo tiến độ, có AI kỹ năng. Điểm tính theo rating đối thủ. Tối đa 40 huy hiệu mỗi ngày; xu và bụi cho 5 trận thắng đầu."
                : "VƯỢT ẢI " + unlocks.FeatureStage(FeatureId.Arena) + " ĐỂ MỞ KHÓA ĐẤU TRƯỜNG", ui.small, 110);
            ui.Text(26, 446, 700, "Chọn đối thủ", ui.title, 55, size: 34);
            for (int i = 0; i < Opponent.All.Length; i++)
            {
                // 6 dòng, dòng cuối kết thúc ở y=1444 để không chạm thanh điều hướng (y=1462).
                var o = Opponent.All[i];
                float y = 504 + i * 158;
                ui.Surface(16, y, 868, 150, Color.white, catsFrame: game.selectedOpponent == i ? "Roster" : "Tile");
                ui.Art(30, y + 22, 106, 106, "beast-" + i);
                ui.Text(150, y + 14, 440, $"{o.name} · Cấp {o.level}", ui.subtitle, 36);
                ui.Text(150, y + 56, 440, $"{CatTanksGame.N(o.rating)} điểm", ui.small, 30);
                ui.Text(150,
                    y + 94,
                    440, $"Thắng +{Battle.RatingDelta(game.profile.rating, o.rating, true)}  ·  Thua {Battle.RatingDelta(game.profile.rating, o.rating, false)}",
                    ui.small,
                    34);
                if (ui.Button(606, y + 38, 262, 74, "THÁCH ĐẤU", unlocked, true))
                {
                    game.selectedOpponent = i;
                    game.StartBattle(false, true);
                }

                ui.Enlarge(24);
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
            ui.Surface(16, 108, 868, 240, Color.white, catsFrame: "Ink");
            ui.Art(30, 118, 132, 132, "Chest_Gold");
            ui.Text(178, 118, 500, "RƯƠNG NGÀY", ui.title, 48, size: 34);
            int chestCoins = StageScaled("coins",
                3,
                800), chestDust = StageScaled("spiritDust",
                3,
                200), questCoins = StageScaled("coins",
                .3f,
                40), questXp = StageScaled("catXp",
                .3f,
                10);
            ui.Text(178,
                168,
                690, $"{StudioCanvas.CompactNumber(chestCoins)} xu · 20 ngọc · {StudioCanvas.CompactNumber(chestDust)} bụi · 1 vé · 10 thức ăn",
                ui.small,
                30);
            ui.Bar(178, 210, 470, 26, done / (float)total, ui.gold);
            ui.Text(660, 204, 210, $"{done} / {total} NHIỆM VỤ", ui.subtitle, 38, size: 22);
            if (ui.Button(30, 266, 840, 68, bonus ? "ĐÃ NHẬN" : complete ? "MỞ RƯƠNG" : "CHƯA ĐỦ", complete && !bonus, complete && !bonus))
            {
                game.profile.claimed.Add("bonus");
                game.profile.Grant(new Dictionary<string, int> { { "coins", chestCoins }, { "spiritDust", chestDust }, { "gem", 20 }, { "summonScroll", 1 }, { "monsterChow", 10 }, { "accountXp", 150 } });
                game.Changed("Đã nhận rương ngày");
            }

            ui.Enlarge(26);
            for (int i = 0; i < 5; i++)
            {
                // MÀN DỌC: mỗi nhiệm vụ một thẻ cao 2 tầng — tên và tiến độ ở trên, thưởng và nút ở dưới.
                float y = 362 + i * 206;
                int need = i == 1 ? 3 : 1, n = game.profile.daily.TryGetValue(ids[i], out int v) ? v : 0;
                bool claimed = game.profile.claimed.Contains(ids[i]), ready = n >= need && !claimed, lockedQuest = !unlocks.QuestCounts(ids[i]);
                ui.Surface(16, y, 868, 194, Color.white, catsFrame: ready ? "Roster" : "Detail");
                ui.Art(34, y + 18, 96, 96, icons[i]);
                ui.Text(148, y + 14, 700, names[i], ui.subtitle, 40, size: 27);
                ui.Bar(148, y + 66, 560, 26, Mathf.Min(n, need) / (float)need, ui.cyan);
                ui.Text(724, y + 60, 130, $"{Mathf.Min(n, need)}/{need}", ui.subtitle, 36);
                ui.Art(148, y + 116, 56, 56, StudioCanvas.RewardIcon(ResourceId.Coins));
                ui.Text(212, y + 128, 110, StudioCanvas.CompactNumber(questCoins), ui.subtitle, 36);
                ui.Art(330, y + 116, 56, 56, "item-catXp");
                ui.Text(394, y + 128, 110, StudioCanvas.CompactNumber(questXp), ui.subtitle, 36);
                if (ui.Button(586, y + 108, 266, 72, claimed                    ? "ĐÃ NHẬN"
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
