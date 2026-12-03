using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CatTanks
{
    // Mở dần tính năng theo số ải đã vượt. Mốc nằm ở balance.unlocks trong catalog.json;
    // tính năng không có mốc coi như mở từ đầu.
    public sealed partial class FeatureUnlocks : GamePart
    {
        // Công cụ editor duyệt mọi màn bằng hồ sơ mới nên cần bỏ qua khóa.
        public static bool UnlockAllFeatures;
        internal const string UnlockModal = "unlock";
        internal sealed class Feature
        {
            public string id, label, icon, blurb, page, tab, modal;
        }

        // Thứ tự trong bảng cũng là thứ tự thông báo khi nhiều tính năng mở cùng một ải.
        static readonly Feature[] Features =
        {
            new Feature
            {
                id = FeatureId.Afk,
                label = "Rương AFK",
                icon = "item-afkChest",
                blurb = "Pháo đài tự gom chiến lợi phẩm khi bạn vắng mặt.",
                page = PageId.March,
                modal = "afk"
            },
            new Feature
            {
                id = FeatureId.Monsters,
                label = "Quái thú",
                icon = "Interface/Cats/Tab-monsters",
                blurb = "Mở lồng, nuôi quái và cho chúng ra trận cùng đội.",
                page = PageId.Barracks,
                tab = TabId.Monsters
            },
            new Feature
            {
                id = FeatureId.Book,
                label = "Bách khoa",
                icon = "Book_1_Purple",
                blurb = "Tra cứu pháo, vũ khí, chim chiến, quái và mèo.",
                page = PageId.March,
                modal = "book"
            },
            new Feature
            {
                id = FeatureId.Skills,
                label = "Kỹ năng",
                icon = "Interface/Cats/Tab-skills",
                blurb = "Xếp bộ 4 kỹ năng và nâng cấp chúng.",
                page = PageId.Barracks,
                tab = TabId.Skills
            },
            new Feature
            {
                id = FeatureId.Quests,
                label = "Nhiệm vụ",
                icon = "Calendar_Check",
                blurb = "Nhiệm vụ mỗi ngày và rương thưởng.",
                page = PageId.Quests
            },
            new Feature
            {
                id = FeatureId.Town,
                label = "Thành mèo",
                icon = "Interface/Cats/Tab-fortress",
                blurb = "Khu phố với cửa tiệm, quán gọi đồng đội và đấu trường.",
                page = PageId.Town,
                tab = TabId.Hub
            },
            new Feature
            {
                id = FeatureId.Shop,
                label = "Tiếp tế",
                icon = "item-coins",
                blurb = "Cửa hàng làm mới mỗi ngày.",
                page = PageId.Town,
                tab = TabId.Shop
            },
            new Feature
            {
                id = FeatureId.Fortress,
                label = "Pháo đài",
                icon = "Gear",
                blurb = "Gia cố pháo đài, nâng pháo và lắp chim chiến.",
                page = PageId.Barracks,
                tab = TabId.Fortress
            },
            new Feature
            {
                id = FeatureId.Summon,
                label = TownScreens.SummonTabLabel,
                icon = "item-summonScroll",
                blurb = "Dùng vé để gọi thêm mèo về đội.",
                page = PageId.Town,
                tab = TabId.Summon
            },
            new Feature
            {
                id = FeatureId.Arena,
                label = "Đấu trường",
                icon = "item-arenaToken",
                blurb = "Thách đấu đội khác để leo hạng.",
                page = PageId.Town,
                tab = TabId.Arena
            },
            new Feature
            {
                id = FeatureId.Nexus,
                label = "Cộng hưởng",
                icon = "Interface/Cats/Tab-nexus",
                blurb = "Năm mèo neo kéo cấp cho cả đội.",
                page = PageId.Barracks,
                tab = TabId.Nexus
            },
            new Feature
            {
                id = FeatureId.Presets,
                label = "Đội lưu",
                icon = "Interface/Cats/Tab-presets",
                blurb = "Lưu sẵn 3 đội hình để đổi nhanh.",
                page = PageId.Barracks,
                tab = TabId.Presets
            },
            new Feature
            {
                id = FeatureId.Classic,
                label = "Thử thách trăng",
                icon = "Badge_Crown",
                blurb = "Trụ qua 6 đợt quái với bộ kỹ năng riêng, thưởng cho lần thắng đầu mỗi ngày. Vào từ nút Thử thách ở màn chính.",
                page = PageId.March
            },
        };
        internal static Feature FeatureInfo(string id) => Features.FirstOrDefault(f => f.id == id);
        // Số ải phải vượt để mở; 0 nghĩa là mở từ đầu.
        internal int FeatureStage(string id)
        {
            var token = (game.db.balance["unlocks"] as JObject)?[id];
            return token == null ? 0 : token.Value<int>();
        }

        // Lúc dựng prefab (authoringUi) cũng tắt khóa để không nướng trạng thái khóa vào prefab.
        internal bool LocksOff => UnlockAllFeatures || ui.authoringUi;

        internal bool FeatureOpen(string id) => LocksOff || string.IsNullOrEmpty(id) || game.profile.highestCleared >= FeatureStage(id);
        internal string FeatureLockText(string id) => "Mở sau ải " + FeatureStage(id);
        string FeatureLockToast(string id) => (FeatureInfo(id)?.label ?? "Tính năng") + " mở sau ải " + FeatureStage(id);
        // Dùng ở các nút chạy hành động ngay (không đổi page/tab/modal) nên chốt chặn chung không bắt được.
        internal bool FeatureGate(string id)
        {
            if (!FeatureOpen(id))
            {
                game.Notify(FeatureLockToast(id));
                return false;
            }

            VisitFeature(id);
            return true;
        }

        static string ModalFeature(string modal) => modal == "book" ? "book" : modal == PopupScreens.ChestModal ? "afk" : null;
        static string PageFeature(string page, string tab)
        {
            if (page == PageId.Quests)
                return "quests";
            if (page == PageId.Town)
                return tab is TabId.Summon or TabId.Shop or TabId.Arena ? tab : "town";
            if (page == PageId.Barracks)
                return tab is TabId.Skills or TabId.Fortress or TabId.Monsters or TabId.Nexus or TabId.Presets ? tab : null;
            return null;
        }

        // ---- Đã báo / đã vào ----
        // featuresSeen: đã hiện popup "Tính năng mới". featuresVisited: người chơi đã tự vào ít nhất một lần.
        // Hồ sơ chưa có hai danh sách này (save cũ) thì coi mọi tính năng đang mở là đã báo và đã vào,
        // để người chơi cũ không bị dồn popup và chấm đỏ.
        List<string> OpenFeatureIds() => Features.Where(f => FeatureOpen(f.id)).Select(f => f.id).ToList();
        internal List<string> SeenFeatures => game.profile.featuresSeen ??= OpenFeatureIds();

        List<string> VisitedFeatures => game.profile.featuresVisited ??= OpenFeatureIds();

        IEnumerable<Feature> UnseenFeatures() => LocksOff
            ? Enumerable.Empty<Feature>()
            : Features.Where(f => FeatureOpen(f.id) && !SeenFeatures.Contains(f.id));
        internal bool FeatureNew(string id) => !LocksOff && !string.IsNullOrEmpty(id) && FeatureOpen(id) && !VisitedFeatures.Contains(id);
        bool AnyFeatureNew(params string[] ids) => ids.Any(FeatureNew);
        void VisitFeature(string id)
        {
            if (LocksOff || string.IsNullOrEmpty(id) || !FeatureOpen(id) || VisitedFeatures.Contains(id))
                return;
            VisitedFeatures.Add(id);
            // Lần đầu vào: mèo trợ lý nói một câu cách dùng (TutorialGuide.cs).
            if (!tutorial.TutorialActive && TutorialGuide.FeatureGuides.ContainsKey(id))
                tutorial.featureGuideQueue.Enqueue(id);
        }

        // Mọi lối điều hướng đều gán thẳng page/tab/modal, nên chặn một lần ở đầu mỗi lượt vẽ.
        internal void GuardNavigation()
        {
            if (LocksOff)
                return;
            // Chốt hai danh sách trước khi trận đầu tiên kịp đổi highestCleared.
            _ = SeenFeatures;
            _ = VisitedFeatures;
            if (game.inBattle || titleUi.titleScreen)
                return;
            string locked = ModalFeature(game.modal);
            if (locked != null && !FeatureOpen(locked))
            {
                game.modal = ModalId.None;
                game.Notify(FeatureLockToast(locked));
            }

            locked = PageFeature(game.page, game.tab);
            if (locked != null && !FeatureOpen(locked))
            {
                if (game.page == PageId.Town && game.tab != TabId.Hub && FeatureOpen(FeatureId.Town))
                    game.tab = TabId.Hub;
                else if (game.page == PageId.Barracks)
                    game.tab = game.tab == TabId.Presets ? TabId.Squad : TabId.Cats;
                else
                {
                    game.page = PageId.March;
                    game.tab = TabId.Cats;
                }

                game.scroll = Vector2.zero;
                game.Notify(FeatureLockToast(locked));
            }

            VisitFeature(ModalFeature(game.modal));
            VisitFeature(PageFeature(game.page, game.tab));
            if (game.page == PageId.Town)
                VisitFeature("town");
            // Đang hướng dẫn tân thủ thì hoãn popup "Tính năng mới" tới khi hướng dẫn xong.
            if (game.modal == ModalId.None && !tutorial.TutorialActive && UnseenFeatures().Any())
                game.modal = UnlockModal;
        }

        // ---- Popup "Tính năng mới": hiện khi về màn chính sau trận vừa mở khóa ----
        internal void UnlockPopup()
        {
            var waiting = UnseenFeatures().ToList();
            if (waiting.Count == 0)
            {
                game.modal = ModalId.None;
                return;
            }

            var f = waiting[0];
            ui.PopupFrame(60, 480, 780, 580, "Tính năng mới", false);
            ui.Text(90, 542, 720, "Vượt ải " + FeatureStage(f.id) + "  ·  Bạn vừa mở khóa", ui.small, 30, align: TextAnchor.UpperCenter);
            ui.Surface(340, 590, 220, 190, Color.white, catsFrame: "Tile");
            ui.Art(375, 610, 150, 150, f.icon);
            ui.Text(90, 790, 720, f.label, ui.title, 64, align: TextAnchor.MiddleCenter, size: 40);
            ui.Text(100, 858, 700, f.blurb, ui.label, 70, align: TextAnchor.UpperCenter, size: 22);
            if (ui.Button(92, 950, 330, 84, waiting.Count > 1 ? "XEM TIẾP" : "ĐỂ SAU", normalSpriteKey: "blue"))
            {
                SeenFeatures.Add(f.id);
                game.profile.Save();
                game.modal = ModalId.None;
            }

            ui.Enlarge(24);
            if (ui.Button(440, 944, 368, 96, "ĐI NGAY", true, true))
            {
                // Các tính năng còn chờ vẫn có chấm đỏ ở lối vào, nên không bật thêm popup đè lên màn vừa tới.
                foreach (var other in waiting)
                    SeenFeatures.Add(other.id);
                game.profile.Save();
                game.page = f.page ?? PageId.March;
                game.tab = f.tab ?? TabId.Cats;
                game.modal = f.modal ?? ModalId.None;
                game.scroll = Vector2.zero;
            }

            ui.Enlarge(28);
            if (waiting.Count > 1)
                ui.Text(60,
                    1074,
                    780,
                    "Còn " + (waiting.Count - 1) + " tính năng mới nữa  ·  tiếp theo: " + waiting[1].label,
                    ui.small,
                    30,
                    align: TextAnchor.UpperCenter);
        }

        // Dòng báo ở màn kết quả, ngay sau trận vừa mở khóa.
        internal string UnlockedSummary()
        {
            var names = UnseenFeatures().Select(f => f.label).ToList();
            return names.Count == 0 ? null : "<color=#ffe461>MỞ KHÓA:</color> " + string.Join(", ", names);
        }
    }
}
