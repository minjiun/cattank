using UnityEngine;

namespace CatTanks
{
    public sealed partial class HubScreens : GamePart
    {
        // Màn chính kiểu game: cảnh ải và pháo đài làm nền, nút lớn hai bên, chọn ải ở góc dưới.
        // Các trang con mở toàn màn hình; phần chrome (Back, tiêu đề, tiền tệ) vẽ ở view "hub-chrome" phía trên.
        internal const string HomeView = "home", MapView = "map";
        const string TownCatChromeView = "town-cat-chrome";
        // Khung nội dung cũ (254,125)-(1576,865) được dời/thu phóng vào vùng trống sau khi bỏ sidebar và header.
        const float SubPageScale = 1.06f, SubPageLeft = 100, SubPageTop = 98;
        internal void HubUI()
        {
            if (game.page == PageId.March)
            {
                HomeUI();
                return;
            }

            ui.Backdrop(new Color(.17f, .13f, .42f, .97f));
            if (IsRuntimeView(ui.renderViewKey))
            {
                // Các màn theo bố cục game idle: view tạo lúc chạy, toạ độ 900×1600 không thu phóng.
                ui.useCodeGeometry = true;
                if (ui.renderViewKey is not (TownScreens.TownHubView or BarracksScreens.CatView or BarracksScreens.SkillView or BarracksScreens.FortView or BarracksScreens.CrystalView))
                    ui.Surface(4, 92, 892, 1400, Color.white, catsFrame: "Board");
                switch (ui.renderViewKey)
                {
                    case BarracksScreens.CatView:
                        barracksUi.CatDetailUI();
                        break;
                    case TownScreens.TownHubView:
                        townUi.TownHubUI();
                        break;
                    case TownScreens.TavernView:
                        townUi.TavernUI();
                        break;
                    case TownScreens.StoreView:
                        townUi.StoreUI();
                        break;
                    case TownScreens.PvpView:
                        townUi.PvpUI();
                        break;
                    case TownScreens.QuestView:
                        townUi.QuestBoardUI();
                        break;
                    case BarracksScreens.FortView:
                        barracksUi.FortWorkshopUI();
                        break;
                    case BarracksScreens.TeamView:
                        barracksUi.TeamUI();
                        break;
                    case BarracksScreens.SavesView:
                        barracksUi.SavesUI();
                        break;
                    case BarracksScreens.SkillView:
                        barracksUi.SkillDeckUI();
                        break;
                    case BarracksScreens.PetView:
                        barracksUi.PetStorageUI();
                        break;
                    case BarracksScreens.CrystalView:
                        barracksUi.CrystalUI();
                        break;
                    default:
                        barracksUi.RosterUI();
                        break;
                }

                SubPageChrome();
                return;
            }

            ui.Surface(254, 125, 1322, 740, StudioCanvas.C("#17243e"), "BluePanel", ui.UsesCatsArt ? "Board" : "CommandBoard");
            ui.Art(264, 108, 1324, 780, ui.UsesCatsArt ? "Interface/Cats/BoardAccent" : "Interface/Cats/CommandAccent");
            SubPageChrome();
        }

        void HomeUI()
        {
            var stage = game.db.stages[Mathf.Clamp(game.profile.selected, 1, game.db.stages.Count) - 1];
            int lastOpen = Mathf.Min(game.db.stages.Count, game.profile.highestCleared + 1);
            float power = game.profile.Power(game.db);
            // Thanh trên: chỉ huy (cấp + thanh kinh nghiệm), ví tiền, cài đặt.
            // MÀN DỌC 900×1600: thanh trên một hàng (chỉ huy, 3 ví, cài đặt).
            ui.SpriteBox(-500, -500, 1900, 502, "", StudioCanvas.C("#140c30"), false, "scrim");
            ui.Art(-350, 0, 1600, 92, "Interface/Cats/Header");
            ui.Surface(10, 8, 262, 80, Color.white, catsFrame: "Ink");
            ui.Art(16, 13, 70, 70, ui.MascotArt("mascot_commander"));
            ui.Text(92, 9, 174, game.profile.name, ui.subtitle, 36, size: 26);
            ui.Text(92, 47, 96, "CẤP " + game.profile.accountLevel, ui.small, 32);
            ui.Bar(190, 58, 74, 14, game.profile.accountXp / (float)(15 + game.profile.accountLevel * 4), ui.cyan);
            HomeWallet(280, ResourceId.Coins);
            HomeWallet(436, ResourceId.Gem);
            HomeWallet(592, ResourceId.SummonScroll);
            if (ui.IllustratedButton(752,
                8,
                136,
                76,
                "Cài đặt",
                "Interface/Cats/SettingsIcon",
                normalSpriteKey: "blue",
                content: StudioButtonLayout.Content.Symbol))
                game.modal = ModalId.Settings;
            // Lối tắt phụ bên trái.
            if (HomeShortcut(116, "Bản đồ", "Map"))
                game.modal = MapView;
            if (HomeShortcut(246, "Bách khoa", "Book_1_Purple"))
                popupUi.ToggleBook();
            unlocks.FeatureBadge(14, 246, 122, 122, FeatureId.Book);
            if (HomeShortcut(376, "Thử thách", "Badge_Crown") && unlocks.FeatureGate(FeatureId.Classic))
                game.StartBattle(true);
            unlocks.FeatureBadge(14, 376, 122, 122, FeatureId.Classic);
            // Tháp Hắc Nguyệt: nút luôn hiện để người chơi biết sau ải cuối còn gì; chưa mở thì cửa sổ nói rõ điều kiện.
            if (HomeShortcut(506, "Tháp", ui.HasArt("Interface/Tower/Icon") ? "Interface/Tower/Icon" : "Badge_Crown"))
                game.modal = PopupScreens.TowerModal;
            // Rương AFK ngay trên màn chính: thời gian treo, thanh 12 giờ, phần thưởng đang tích.
            float elapsed = Mathf.Clamp(Profile.Now - game.profile.lastIdle, 0, 43200);
            var idle = game.profile.Idle(Profile.Now);
            // MÀN DỌC: rương AFK (trái) và bảng ải + XUẤT KÍCH (phải) nằm trên mặt đường, ngay trên thanh điều hướng.
            const float ay = 672, sx = -800, sy = 670;
            ui.Surface(14, 546 + ay, 350, 226, Color.white, catsFrame: "Ink");
            tutorial.GuideWidget("afk");
            // Chạm rương để mở bảng chiến lợi phẩm chi tiết.
            if (ui.IllustratedButton(24, 554 + ay, 104, 104, "Rương AFK", "item-afkChest", content: StudioButtonLayout.Content.Symbol))
                game.modal = PopupScreens.ChestModal;
            if (!ui.dispatchOnly && ui.lastButton.image)
                ui.lastButton.image.color = Color.clear;
            ui.Text(134, 554 + ay, 222, "RƯƠNG AFK", ui.subtitle, 38);
            ui.Text(134,
                588 + ay,
                222, $"{Mathf.FloorToInt(elapsed / 3600):00}:{Mathf.FloorToInt(elapsed % 3600 / 60):00}:{Mathf.FloorToInt(elapsed % 60):00}",
                ui.title,
                48,
                size: 34);
            ui.Bar(134, 640 + ay, 218, 14, elapsed / 43200, ui.gold);
            var gains = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, int>>();
            foreach (var r in idle)
                if (r.Value > 0 && gains.Count < 3)
                    gains.Add(r);
            for (int i = 0; i < gains.Count; i++)
            {
                string icon = StudioCanvas.RewardIcon(gains[i].Key);
                if (icon != null)
                    ui.Art(24 + i * 112, 664 + ay, 32, 32, icon);
                ui.Text(58 + i * 112, 662 + ay, 76, "+" + StudioCanvas.CompactNumber(gains[i].Value), ui.small, 36, align: TextAnchor.MiddleLeft, size: 23);
            }

            if (ui.Button(26, 702 + ay, 326, 60, "NHẬN", elapsed >= 60 && unlocks.FeatureOpen(FeatureId.Afk), true))
                townUi.ClaimIdle(new Vector2(76, 1278));
            ui.Enlarge(27);
            unlocks.FeatureBadge(14, 546 + ay, 350, 226, FeatureId.Afk, unlocks.DotAfk, FeatureUnlocks.LockLabel.Long);
            // Ải hiện tại và nút xuất kích ở góc phải dưới.
            ui.Surface(1176 + sx, 548 + sy, 510, 226, Color.white, catsFrame: "Board");
            ui.Text(1196 + sx, 560 + sy, 470, $"ẢI {stage.index:00} / {game.db.stages.Count}   ·   " + (stage.boss
                ? "TRẬN TRÙM"
                : "HÀNH QUÂN"), ui.small, 32, align: TextAnchor.UpperCenter);
            if (ui.IllustratedButton(1196 + sx, 590 + sy, 62, 62, "‹", "UiBack", game.profile.selected > 1, true, StudioButtonLayout.Content.Symbol))
                SelectStage(game.profile.selected - 1);
            ui.Enlarge(36);
            ui.Text(1262 + sx, 592 + sy, 338, stage.name, ui.title, 58, align: TextAnchor.MiddleCenter, size: 30);
            if (ui.IllustratedButton(1604 + sx, 590 + sy, 62, 62, "›", "UiNext", game.profile.selected < lastOpen, true, StudioButtonLayout.Content.Symbol))
                SelectStage(game.profile.selected + 1);
            ui.Enlarge(36);
            ui.Text(1196 + sx,
                648 + sy,
                470, $"Lực chiến {CatTanksGame.N(power)} / {CatTanksGame.N(stage.recommendedPower)}   ·   " + (power >= stage.recommendedPower
                ? "Sẵn sàng"
                : "Nên nâng cấp"), ui.small, 32, align: TextAnchor.UpperCenter);
            if (ui.IllustratedButton(1196 + sx, 684 + sy, 470, 78, "XUẤT KÍCH", "Battle", primary: true))
                game.modal = ModalId.Prebattle;
            ui.Enlarge(30);
            tutorial.GuideButton("deploy");
            BottomNav();
        }

        // Thanh điều hướng cố định ở đáy theo bố cục quen thuộc của game idle; Hành quân nằm giữa.
        // top < 782: nền thanh kéo cao lên tới đó, dùng khi cần che phần ảnh nền phía sau (Thành mèo).
        internal void BottomNav(float top = 782)
        {
            // MÀN DỌC: thanh điều hướng 5 ô, mỗi ô 180, hình trên chữ dưới; nằm ở y 1486..1600.
            top += NavShift;
            // Nền tràn ra ngoài khung 900×1600 để màn dài hơn 9:16 không lộ cảnh dưới thanh điều hướng.
            ui.SpriteBox(-500, 786 + NavShift, 1900, 614, "", new Color(.12f, .1f, .33f, 1), false, "scrim");
            ui.SpriteBox(0, top, 900, 788 + NavShift - top, "", StudioCanvas.C("#140c30"), false, "scrim");
            if (NavTab(0, "Thành mèo", "Interface/Cats/Tab-fortress", game.page == PageId.Town && game.tab != TabId.Arena))
            {
                game.page = PageId.Town;
                game.tab = TabId.Hub;
                game.scroll = Vector2.zero;
            }

            if (NavTab(1, "Đấu trường", "item-arenaToken", game.page == PageId.Town && game.tab == TabId.Arena))
            {
                game.page = PageId.Town;
                game.tab = TabId.Arena;
                game.scroll = Vector2.zero;
            }

            if (NavTab(2, "Hành quân", "Map", game.page == PageId.March))
            {
                game.page = PageId.March;
                game.modal = ModalId.None;
            }

            if (NavTab(3, "Doanh trại", "Interface/Cats/Tab-cats", game.page == PageId.Barracks))
            {
                game.page = PageId.Barracks;
                game.tab = TabId.Cats;
                game.scroll = Vector2.zero;
            }

            if (NavTab(4, "Nhiệm vụ", "Calendar_Check", game.page == PageId.Quests))
            {
                game.page = PageId.Quests;
                game.scroll = Vector2.zero;
            }
        }

        // Tab đang mở: ô vàng lớn nhô lên khỏi thanh; các tab khác là nút tím.
        bool NavTab(int index, string value, string icon, bool active)
        {
            if (active)
            {
                bool open = ui.IllustratedButton(index * 180 + 4,
                    762 + NavShift,
                    172,
                    136,
                    value,
                    icon,
                    primary: true,
                    content: StudioButtonLayout.Content.Tile);
                ui.Enlarge(25);
                tutorial.GuideButton("nav" + index);
                unlocks.NavBadge(index, index * 180 + 4, 762 + NavShift, 172, 136);
                return open;
            }

            bool clicked = ui.IllustratedButton(index * 180 + 6, 792 + NavShift, 168, 104, value, icon, content: StudioButtonLayout.Content.Tile);
            if (!ui.dispatchOnly)
                ui.SetButtonSprite(ui.lastButton, "button");
            ui.Enlarge(23);
            tutorial.GuideButton("nav" + index);
            unlocks.NavBadge(index, index * 180 + 6, 792 + NavShift, 168, 104);
            return clicked;
        }

        internal const float NavShift = 700;

        bool HomeShortcut(float y, string value, string icon)
        {
            bool clicked = ui.IllustratedButton(14, y, 122, 122, value, icon, content: StudioButtonLayout.Content.Tile);
            if (!ui.dispatchOnly)
                ui.SetButtonSprite(ui.lastButton, "button");
            ui.Enlarge(22);
            return clicked;
        }

        void HomeWallet(float x, string resource)
        {
            ui.Surface(x, 14, 150, 64, Color.white, catsFrame: "Ink");
            ui.Art(x + 6, 24, 44, 44, StudioCanvas.RewardIcon(resource));
            // Ví đổi số: icon nảy, số chạy dần. Chỉ chạy lúc có thay đổi, bình thường màn chính không vẽ thêm gì.
            ui.PunchOnChange(game.profile.Get(resource), .3f);
            ui.Text(x + 54, 24, 90, CatTanksGame.N(Mathf.Round(ui.Rolling("home-" + resource, game.profile.Get(resource)))), ui.subtitle, 44, align: TextAnchor.MiddleLeft, size: 26);
        }

        void SubPageChrome()
        {
            // Mọi trang con dùng chung một thanh trên (BarracksSectionChrome): nút Quay lại, ví và Cài đặt
            // cùng một hình ở mọi màn. Trước đây có ba kiểu; Thành mèo và chi tiết mèo dùng icon vẽ sẵn trong ảnh nền.
            ui.SelectView(TownCatChromeView, "screen");
            // View tạo lúc chạy sau chrome sẽ nằm đè lên; luôn đưa chrome lên trên cùng.
            if (!ui.dispatchOnly && ui.uiParent.GetSiblingIndex() != ui.uiParent.parent.childCount - 1)
                ui.uiParent.SetAsLastSibling();
            ui.useCodeGeometry = true;
            ui.drawingHubChrome = true;
            // Trong Doanh trại, ‹ quay về danh sách mèo trước rồi mới về màn chính.
            // Trong Thành mèo, Gọi đồng đội / Tiếp tế quay về thị trấn.
            barracksUi.BarracksSectionChrome();
        }

        internal void StepBack()
        {
            game.scroll = Vector2.zero;
            // Vào Đội hình từ popup Chuẩn bị xuất kích thì ‹ quay lại popup đó.
            if (popupUi.backToPrebattle && game.page == PageId.Barracks)
            {
                popupUi.backToPrebattle = false;
                game.page = PageId.March;
                game.tab = TabId.Cats;
                game.modal = ModalId.Prebattle;
                return;
            }

            popupUi.backToPrebattle = false;
            if (game.page == PageId.Barracks && game.tab != TabId.Cats)
                game.tab = TabId.Cats;
            else if (game.page == PageId.Town && game.tab is TabId.Summon or TabId.Shop)
                game.tab = TabId.Hub;
            else
            {
                game.page = PageId.March;
                game.tab = TabId.Cats;
            }
        }

        internal string PageTitle => game.page switch
        {
            PageId.Barracks => barracksUi.BarracksTitle,
            PageId.Town => townUi.TownTitle,
            PageId.Chest => "Rương AFK",
            PageId.Quests => "Nhiệm vụ",
            _ => ""
        };

        internal void SelectStage(int index)
        {
            game.profile.selected = Mathf.Clamp(index, 1, game.db.stages.Count);
            game.profile.Save();
            game.RebuildHubScene();
        }
        internal static string StagePreview(Stage stage) => $"StagePreviews/stage-{stage.Art:00}";
        static bool IsSubPage(string key) => !IsRuntimeView(key)
            && (key.StartsWith("barracks-", System.StringComparison.Ordinal)
                || key.StartsWith("town-", System.StringComparison.Ordinal)
                || key is "chest" or "quests");
        internal static bool IsRuntimeView(string key) => key is HomeView or TownCatChromeView or MapView or BarracksScreens.RosterView or BarracksScreens.CatView or TownScreens.TownHubView or TownScreens.TavernView or TownScreens.StoreView or TownScreens.PvpView or TownScreens.QuestView or BarracksScreens.FortView or BarracksScreens.TeamView or BarracksScreens.SavesView or BarracksScreens.SkillView or BarracksScreens.PetView or BarracksScreens.CrystalView or PopupScreens.ChestModal or PopupScreens.TowerModal or PopupScreens.HelpView or TitleScreen.TitleView or FeatureUnlocks.UnlockModal or TutorialGuide.TutorialView or BattleScreens.CardsView;
        // Trang con được dời/thu phóng vào vùng trống; các view khác giữ nguyên khung 900×1600.
        internal static void FrameView(RectTransform rt, string key)
        {
            bool sub = IsSubPage(key);
            var pos = sub ? new Vector2(SubPageLeft - SubPageScale * 254, -(SubPageTop - SubPageScale * 125)) : Vector2.zero;
            var scale = Vector3.one * (sub ? SubPageScale : 1);
            var corner = new Vector2(0, 1);
            if (rt.anchorMin != corner || rt.anchorMax != corner || rt.pivot != corner)
            {
                rt.anchorMin = rt.anchorMax = rt.pivot = corner;
                rt.sizeDelta = new Vector2(900, 1600);
            }

            if (rt.anchoredPosition != pos)
                rt.anchoredPosition = pos;
            if (rt.localScale != scale)
                rt.localScale = scale;
        }
    }
}
