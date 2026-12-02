using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace CatTanks
{
    // Hướng dẫn tân thủ theo cách quen thuộc của game idle (chỉ lấy cách dẫn dắt, art vẫn là của CatTanks):
    // mèo trợ lý nói trong khung thoại, màn hình tối đi và chỉ còn sáng nút cần bấm.
    //  • Phiên đầu: chào → XUẤT KÍCH → trận đầu (pháo đài, kỹ năng, khóa mục tiêu) → về màn chính
    //    → Doanh trại → nâng cấp một mèo → quay lại Hành quân → Rương AFK → lời chúc.
    //  • Về sau: lần đầu vào một tính năng vừa mở, mèo trợ lý nói một câu cách dùng (FeatureGuides).
    // Nguyên tắc an toàn: bước nào không thấy nút mục tiêu hoặc màn hình không đúng chỗ thì KHÔNG khóa thao tác,
    // và luôn có nút BỎ QUA.
    public sealed partial class TutorialGuide : GamePart
    {
        // Công cụ editor và lượt kiểm thử tự động (hồ sơ riêng) không chạy hướng dẫn.
        public static bool TutorialOff;
        public const string SkipTutorialPref = "CatTanks.SkipTutorial";
        internal const string TutorialView = "tutorial";
        // Thứ tự là thứ tự diễn ra; số lưu trong hồ sơ (profile.tutorialStep).
        internal enum Guide
        {
            Welcome,
            Deploy,
            Prebattle,
            BattleFort,
            BattleWait,
            BattleSkill,
            BattleTarget,
            Fight,
            ResultHome,
            ToBarracks,
            PickCat,
            LevelUp,
            BackToRoster,
            ToMarch,
            Afk,
            Farewell,
            Done
        }

        internal static readonly Dictionary<string, string> FeatureGuides = new Dictionary<string, string>
        {
            {
                "monsters",
                "Trong trận, đánh quái còn ít máu rồi ném lồng để bắt. Quái bắt được sẽ ra trận cùng đội."
            },
            {
                "book",
                "Bách khoa ghi lại pháo, vũ khí, chim chiến, quái và mèo. Ghé xem chỉ số trước khi gặp trùm nhé."
            },
            {
                "skills",
                "Xếp tối đa 4 kỹ năng mang vào trận. Kỹ năng mới mở dần theo ải, dùng lõi kỹ năng để nâng cấp."
            },
            {
                "quests",
                "Làm nhiệm vụ mỗi ngày để nhận thưởng. Nhận hết các nhiệm vụ sẽ mở được rương ngày."
            },
            {
                "town",
                "Thành mèo là nơi gọi thêm đồng đội, mua tiếp tế và vào đấu trường. Các công trình mở dần theo ải."
            },
            {
                "shop",
                "Tiếp tế bán vật phẩm cần thiết và làm mới mỗi ngày. Nhớ ghé qua thường xuyên."
            },
            {
                "fortress",
                "Ở đây bạn gia cố pháo đài để tăng HP, nâng cấp pháo và lắp chim chiến cho từng tầng."
            },
            {
                "summon",
                "Dùng vé để gọi mèo mới. Gọi 10 lần chắc chắn có mèo Elite, mèo trùng thành bản sao để thăng bậc."
            },
            {
                "arena",
                "Chọn một đội để thách đấu. Thắng sẽ lên hạng và nhận huy hiệu đấu trường."
            },
            {
                "nexus",
                "Năm mèo cấp cao nhất là mèo neo. Mèo đặt vào ô cộng hưởng được kéo lên bằng cấp mèo neo thấp nhất."
            },
            {
                "presets",
                "Lưu đội hình đang dùng vào một trong 3 ô để đổi nhanh trước mỗi trận."
            },
        };
        internal readonly Dictionary<string, RectTransform> guideTargets = new Dictionary<string, RectTransform>();
        Guide? shownStep;
        int guidePage, guideLevelSum = -1;
        bool guideBattleSeen, guideShowing, guideHold;
        float guideSkipArmed = -10;
        string guideSkill;
        float guideResumeAt;
        internal readonly Queue<string> featureGuideQueue = new Queue<string>();
        RectTransform guideArrow;
        Vector2 guideArrowBase;
        float guideArrowDir;
        bool GuidanceOff => TutorialOff || unlocks.LocksOff || Profile.TestSavePath != null;

        // Save cũ (đã vượt ải mà chưa từng có bước hướng dẫn) coi như đã xong.
        internal bool TutorialActive => !GuidanceOff
            && !game.profile.tutorialDone
            && !(game.profile.tutorialStep == 0 && game.profile.highestCleared > 0);

        Guide Step
        {
            get => (Guide)game.profile.tutorialStep;
            set
            {
                if (game.profile.tutorialStep != (int)value)
                {
                    game.profile.tutorialStep = (int)value;
                    guidePage = 0;
                }
            }
        }

        // Đang có lớp hướng dẫn che màn hình: khóa phím tắt (Esc, B, P, Space).
        internal bool TutorialBlocksKeys => guideShowing;

        // Trận đứng yên trong lúc mèo trợ lý giải thích.
        internal bool TutorialHoldsBattle => guideShowing && guideHold;

        // ---- Đánh dấu nút / vùng mục tiêu: gọi ngay sau khi vẽ, lấy đúng khung thật trên màn hình ----
        internal void GuideButton(string key, bool keepFirst = false)
        {
            if (ui.dispatchOnly || ui.lastButton == null || (keepFirst && guideTargets.ContainsKey(key)))
                return;
            guideTargets[key] = ui.lastButton.rect;
        }

        internal void GuideWidget(string key)
        {
            if (ui.dispatchOnly || ui.lastWidget == null)
                return;
            guideTargets[key] = ui.lastWidget.rect;
        }

        // Khung của một widget theo toạ độ 900×1600 (gốc trên trái), tính cả view bị thu phóng và layout của prefab.
        Rect ViewRect(RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Vector3 a = ui.uiRoot.InverseTransformPoint(corners[0]), b = ui.uiRoot.InverseTransformPoint(corners[2]);
            return new Rect(a.x + 450, 800 - b.y, b.x - a.x, b.y - a.y);
        }

        bool Target(string key, out Rect rect)
        {
            rect = default;
            if (key == null || !guideTargets.TryGetValue(key, out var rt) || !rt || !rt.gameObject.activeInHierarchy)
                return false;
            rect = ViewRect(rt);
            return rect.width > 4 && rect.height > 4;
        }

        void EndTutorial(string message = null)
        {
            game.profile.tutorialDone = true;
            game.profile.tutorialStep = (int)Guide.Done;
            guideShowing = false;
            // Rương AFK đã được giới thiệu trong hướng dẫn, không báo lại bằng popup.
            if (unlocks.FeatureOpen(FeatureId.Afk) && !unlocks.SeenFeatures.Contains("afk"))
                unlocks.SeenFeatures.Add("afk");
            game.profile.Save();
            if (message != null)
                game.Notify(message);
        }

        // ---- Chuyển bước theo trạng thái game (không dựa vào việc bấm trúng nút nào) ----
        internal void TutorialTick()
        {
            if (!TutorialActive || titleUi.titleScreen)
                return;
            // Số bước lạ (hồ sơ hỏng hoặc từ bản khác): kết thúc luôn để không treo popup mở khóa.
            if (game.profile.tutorialStep < 0 || game.profile.tutorialStep > (int)Guide.Done)
            {
                EndTutorial();
                return;
            }

            bool hub = !game.inBattle;
            for (int guard = 0; guard < 8; guard++)
            {
                Guide before = Step;
                switch (before)
                {
                    case Guide.Welcome:
                        if (game.inBattle)
                            Step = Guide.BattleFort;
                        break;
                    case Guide.Deploy:
                    case Guide.Prebattle:
                        if (game.inBattle)
                            Step = Guide.BattleFort;
                        else
                            Step = game.modal == ModalId.Prebattle ? Guide.Prebattle : Guide.Deploy;
                        break;
                    case Guide.BattleFort:
                    case Guide.BattleWait:
                    case Guide.BattleSkill:
                    case Guide.BattleTarget:
                    case Guide.Fight:
                        if (hub)
                        {
                            Step = guideBattleSeen ? Guide.ToBarracks : Guide.Deploy;
                            break;
                        }

                        guideBattleSeen = true;
                        if (game.resolved)
                        {
                            Step = Guide.ResultHome;
                            break;
                        }

                        if (before == Guide.BattleWait)
                        {
                            // Chờ tới lúc có quái trên sân và đủ năng lượng cho một kỹ năng rồi mới dạy bấm.
                            var ready = game.battle.skills.Where(s => game.battle.Cooldown(s.id) <= 0 && game.battle.energy >= s.cost).ToList();
                            if (game.battle.time >= 4 && ready.Count > 0 && game.battle.enemies.Any(e => !e.dead))
                            {
                                guideSkill = (ready.FirstOrDefault(s => s.id == "barrage") ?? ready[0]).id;
                                Step = Guide.BattleSkill;
                            }
                            else if (game.battle.time >= 25)
                            {
                                guideResumeAt = 0;
                                Step = Guide.BattleTarget;
                            }
                        }
                        // Tung chiêu xong cho trận chạy tiếp vài giây để thấy hiệu quả rồi mới nói câu kế.
                        else if (before == Guide.BattleSkill && (guideSkill == null || game.battle.Cooldown(guideSkill) > 0))
                        {
                            guideResumeAt = game.battle.time + 2.5f;
                            Step = Guide.BattleTarget;
                        }

                        break;
                    case Guide.ResultHome:
                        if (hub)
                            Step = Guide.ToBarracks;
                        break;
                    case Guide.ToBarracks:
                        if (!hub)
                            break;
                        if (game.page == PageId.Barracks)
                            Step = Guide.PickCat;
                        else if (!game.profile.cats.Any(unlocks.CanLevelCat))
                            Step = Guide.Afk;
                        break;
                    case Guide.PickCat:
                        if (!hub)
                            break;
                        if (game.page != PageId.Barracks)
                            Step = Guide.ToBarracks;
                        else if (game.tab == TabId.Cat)
                        {
                            guideLevelSum = game.profile.cats.Sum(c => c.level);
                            Step = Guide.LevelUp;
                        }
                        else if (!game.profile.cats.Any(unlocks.CanLevelCat))
                            Step = Guide.ToMarch;
                        break;
                    case Guide.LevelUp:
                        if (!hub)
                            break;
                        if (game.page != PageId.Barracks)
                            Step = Guide.ToBarracks;
                        else if (game.tab != TabId.Cat)
                            Step = Guide.PickCat;
                        else
                        {
                            if (guideLevelSum < 0)
                                guideLevelSum = game.profile.cats.Sum(c => c.level);
                            var cat = game.profile.cats[Mathf.Clamp(game.selectedCat, 0, game.profile.cats.Count - 1)];
                            if (game.profile.cats.Sum(c => c.level) > guideLevelSum || !unlocks.CanLevelCat(cat))
                                Step = Guide.BackToRoster;
                        }

                        break;
                    case Guide.BackToRoster:
                        if (!hub)
                            break;
                        if (game.page != PageId.Barracks)
                            Step = Guide.Afk;
                        else if (game.tab != TabId.Cat)
                            Step = Guide.ToMarch;
                        break;
                    case Guide.ToMarch:
                        if (hub && game.page != PageId.Barracks)
                            Step = Guide.Afk;
                        break;
                    case Guide.Afk:
                        if (!unlocks.FeatureOpen(FeatureId.Afk))
                            Step = Guide.Farewell;
                        break;
                    case Guide.Done:
                        EndTutorial();
                        return;
                }

                if (Step == before)
                    break;
            }
        }

        // ---- Nội dung từng bước ----
        internal struct GuideView
        {
            public string text, target;
            public bool forced, hold, valid;
        }

        static GuideView Say(string text) => new GuideView
        {
            text = text,
            valid = true
        };
        static GuideView Point(string target, string text) => new GuideView
        {
            text = text,
            target = target,
            forced = true,
            valid = true
        };
        // Trả về valid=false khi màn hình hiện tại không phải chỗ của bước này: lúc đó không vẽ, không khóa gì.
        GuideView CurrentGuide()
        {
            bool home = !game.inBattle && game.page == PageId.March && game.modal == ModalId.None;
            bool fighting = game.inBattle && !game.resolved && !game.paused && game.modal == ModalId.None;
            switch (Step)
            {
                case Guide.Welcome:
                    if (!home)
                        break;
                    return Say(guidePage == 0
                        ? "Chào chỉ huy! Tớ là trợ lý của pháo đài. Lũ quái đang kéo tới dưới ánh trăng xanh đấy!"
                        : "Pháo đài và các bạn mèo sẽ tự chiến đấu. Việc của chỉ huy là dẫn đội vượt từng ải và giúp cả đội mạnh lên.");
                case Guide.Deploy:
                    if (!home)
                        break;
                    return Point("deploy", "Chạm XUẤT KÍCH để vào ải đầu tiên nào!");
                case Guide.Prebattle:
                    if (game.inBattle || game.modal != ModalId.Prebattle)
                        break;
                    return Point("prebattle-go", "Bên trái là đội của bạn, bên phải là lũ quái sẽ gặp. Sẵn sàng rồi thì XUẤT KÍCH!");
                case Guide.BattleFort:
                    if (!fighting || game.battle.time < 1)
                        break;
                    return new GuideView
                    {
                        text = "Pháo đài tự bắn quái đang tiến tới. Để ý thanh HP này: về 0 là thua trận.",
                        target = "fort-hp",
                        hold = true,
                        valid = true
                    };
                case Guide.BattleSkill:
                    if (!fighting || guideSkill == null)
                        break;
                    return new GuideView
                    {
                        text = "Năng lượng tự hồi theo thời gian. Đủ năng lượng rồi, chạm kỹ năng để tung chiêu!",
                        target = "skill-" + guideSkill,
                        forced = true,
                        hold = true,
                        valid = true
                    };
                case Guide.BattleTarget:
                    if (!fighting || game.battle.time < guideResumeAt)
                        break;
                    return new GuideView
                    {
                        text = "Chạm vào một con quái để cả đội dồn hỏa lực vào nó. Phím A / D giúp pháo đài lùi, tiến.",
                        hold = true,
                        valid = true
                    };
                case Guide.ResultHome:
                    if (!game.inBattle || !game.resolved || game.modal != ModalId.None)
                        break;
                    return Point("result-home", game.battle.state == BattleState.Won
                        ? "Thắng rồi! Phần thưởng đã về túi. Giờ về màn chính để nâng cấp mèo nhé."
                        : "Đừng lo! Về màn chính nâng cấp mèo cho mạnh hơn rồi thử lại.");
                case Guide.ToBarracks:
                    if (!home)
                        break;
                    return Point("nav3", "Xu và XP mèo dùng để nâng cấp đội. Vào Doanh trại nào!");
                case Guide.PickCat:
                    if (game.inBattle || game.page != PageId.Barracks || game.tab != TabId.Cats || game.modal != ModalId.None)
                        break;
                    return Point("cat", "Đây là các bạn mèo giữ pháo đài. Chọn bạn mèo có chấm đỏ: bạn ấy đang nâng cấp được.");
                case Guide.LevelUp:
                    if (game.inBattle || game.page != PageId.Barracks || game.tab != TabId.Cat || game.modal != ModalId.None)
                        break;
                    return Point("levelup", "Chạm NÂNG CẤP. Mèo lên cấp thì lực chiến cả đội tăng theo.");
                case Guide.BackToRoster:
                    if (game.inBattle || game.page != PageId.Barracks || game.tab != TabId.Cat || game.modal != ModalId.None)
                        break;
                    return Point("back", "Tuyệt, đội đã mạnh hơn! Chạm ‹ để quay lại.");
                case Guide.ToMarch:
                    if (game.inBattle || game.page != PageId.Barracks || game.modal != ModalId.None)
                        break;
                    return Point("nav2", "Về Hành quân để tiếp tục chiến dịch.");
                case Guide.Afk:
                    if (!home)
                        break;
                    return new GuideView
                    {
                        text = "Rương AFK tự gom chiến lợi phẩm cả khi bạn thoát game, tối đa 12 giờ. Nhớ quay lại bấm NHẬN nhé!",
                        target = "afk",
                        valid = true
                    };
                case Guide.Farewell:
                    if (!home)
                        break;
                    return Say("Mỗi ải vượt qua sẽ mở thêm tính năng mới. Ải nào khó quá thì quay lại nâng cấp mèo. Chúc chỉ huy may mắn!");
            }

            return default;
        }

        // ---- Vẽ lớp hướng dẫn: gọi cuối lượt vẽ, sau mọi màn và popup ----
        internal void TutorialOverlay()
        {
            if (!ui.dispatchOnly)
            {
                guideShowing = false;
                guideHold = false;
                guideArrow = null;
            }

            if (titleUi.titleScreen)
                return;
            if (TutorialActive)
            {
                var g = CurrentGuide();
                if (!g.valid)
                {
                    shownStep = null;
                    return;
                }

                bool found = Target(g.target, out Rect spot);
                // Bước bắt bấm mà không thấy nút: chỉ hiện lời nhắc, không khóa màn hình.
                bool forced = g.forced && found;
                BeginGuideLayer();
                if (!ui.dispatchOnly)
                {
                    guideShowing = true;
                    guideHold = g.hold;
                    shownStep = Step;
                }

                DrawSpotlight(found, spot, forced || g.target != null ? .62f : .45f, forced || !g.forced);
                float boxY = GuideBubble(found, spot, g.text, forced ? null : g.forced ? "Chạm nút được nhắc để tiếp tục" : "Chạm để tiếp tục  ›");
                if (!g.forced && GuideCatcher())
                    AdvanceTalk();
                if (GuideSkipButton(boxY))
                    EndTutorial("Đã bỏ qua hướng dẫn");
                return;
            }

            // Lần đầu vào một tính năng vừa mở: một câu cách dùng.
            if (featureGuideQueue.Count == 0 || GuidanceOff || game.inBattle)
                return;
            string feature = featureGuideQueue.Peek();
            if (!FeatureGuides.TryGetValue(feature, out string tip))
            {
                featureGuideQueue.Dequeue();
                return;
            }

            BeginGuideLayer();
            if (!ui.dispatchOnly)
                guideShowing = true;
            DrawSpotlight(false, default, .45f, true);
            GuideBubble(false, default, tip, "Chạm để tiếp tục  ›", FeatureUnlocks.FeatureInfo(feature)?.label);
            if (GuideCatcher())
                featureGuideQueue.Dequeue();
        }

        void AdvanceTalk()
        {
            switch (Step)
            {
                case Guide.Welcome:
                    if (guidePage == 0)
                        guidePage = 1;
                    else
                        Step = Guide.Deploy;
                    break;
                case Guide.BattleFort:
                    Step = Guide.BattleWait;
                    break;
                case Guide.BattleTarget:
                    Step = Guide.Fight;
                    break;
                case Guide.Afk:
                    Step = Guide.Farewell;
                    break;
                case Guide.Farewell:
                    EndTutorial();
                    break;
            }
        }

        void BeginGuideLayer()
        {
            ui.SelectView(TutorialView, "popup");
            ui.uiInputAllowed = true;
            ui.useCodeGeometry = true;
            if (!ui.dispatchOnly && ui.uiParent.GetSiblingIndex() != ui.uiParent.parent.childCount - 1)
                ui.uiParent.SetAsLastSibling();
        }

        // Ô vẽ tự do của lớp hướng dẫn: định danh theo số thứ tự, vị trí đặt riêng nên di chuyển được mà không sinh widget mới.
        Image GuideBox(int slot, float x, float y, float w, float h, Color color, bool blocks, Sprite sprite = null)
        {
            var item = ui.GetWidget(blocks ? "scrim" : "image", slot, -7000, w, h, true, false);
            StudioCanvas.Place(item.rect, x, y, w, h);
            item.image.sprite = sprite;
            item.image.type = Image.Type.Simple;
            item.image.preserveAspect = sprite != null;
            item.image.color = color;
            item.image.raycastTarget = blocks;
            item.image.enabled = true;
            return item.image;
        }

        // Nền tối chừa một ô sáng quanh mục tiêu. blocks=true thì phần tối chặn chạm, chỉ ô sáng bấm được.
        void DrawSpotlight(bool found, Rect spot, float dim, bool blocks)
        {
            if (ui.dispatchOnly)
                return;
            var shade = new Color(.03f, .02f, .10f, dim);
            if (!found)
            {
                GuideBox(0, -500, -500, 1900, 2600, shade, blocks);
                return;
            }

            const float pad = 8;
            float l = spot.xMin - pad, r = spot.xMax + pad, t = spot.yMin - pad, b = spot.yMax + pad;
            GuideBox(0, -500, -500, 1900, t + 500, shade, blocks);
            GuideBox(1, -500, b, 1900, 2100 - b, shade, blocks);
            GuideBox(2, -500, t, l + 500, b - t, shade, blocks);
            GuideBox(3, r, t, 1400 - r, b - t, shade, blocks);
            // Viền vàng quanh ô sáng.
            var gold = StudioCanvas.C("#ffe461");
            const float line = 5;
            GuideBox(4, l - line, t - line, r - l + line * 2, line, gold, false);
            GuideBox(5, l - line, b, r - l + line * 2, line, gold, false);
            GuideBox(6, l - line, t, line, b - t, gold, false);
            GuideBox(7, r, t, line, b - t, gold, false);
            // Mũi tên nhún: ở trên mục tiêu, hoặc ở dưới (lật ngược) khi mục tiêu sát mép trên.
            var arrow = ui.ResourceArt("Interface/Cats/GuideArrow");
            if (!arrow)
                return;
            bool above = t >= 120;
            // Ô đặt theo góc trên trái nên khi lật ngược phải dời xuống đúng một chiều cao.
            var image = GuideBox(8, spot.center.x - 42, above ? t - 96 : b + 12 + 84, 84, 84, Color.white, false, arrow);
            guideArrow = image.rectTransform;
            guideArrowBase = guideArrow.anchoredPosition;
            guideArrowDir = above ? 1 : -1;
            guideArrow.localScale = new Vector3(1, above ? 1 : -1, 1);
            AnimateGuide();
        }

        // Gọi mỗi khung hình để mũi tên nhún mượt, không phụ thuộc nhịp vẽ lại UI.
        internal void AnimateGuide()
        {
            if (!guideArrow || ui.reduceMotion)
                return;
            guideArrow.anchoredPosition = guideArrowBase + Vector2.up * guideArrowDir * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4.5f)) * 16;
        }

        // Khung thoại của mèo trợ lý, đặt ở nửa màn hình đối diện mục tiêu. Trả về toạ độ y của khung.
        float GuideBubble(bool found, Rect spot, string text, string hint, string heading = null)
        {
            // MÀN DỌC: khung thoại hẹp hơn nên cao hơn (chữ xuống ba dòng).
            const float x = 164, w = 720, h = 204;
            float y = !found ? 1000 : spot.center.y > 800 ? 300 : 1060;
            // Tránh đè lên ô sáng và mũi tên của nó.
            if (found && y < spot.yMax + 110 && y + h > spot.yMin - 110)
                y = spot.center.y > 800 ? Mathf.Max(60, spot.yMin - 120 - h) : Mathf.Min(1600 - h - 10, spot.yMax + 120);
            if (ui.dispatchOnly)
                return y;
            ui.Surface(x, y, w, h, Color.white, catsFrame: "Detail");
            ui.Art(x - 150, y - 46, 230, 230, ui.MascotArt("mascot_ready"));
            ui.Surface(x + 96, y - 30, 300, 54, Color.white, catsFrame: "Violet");
            ui.Text(x + 96, y - 30, 300, heading ?? "TRỢ LÝ MÈO", ui.title, 54, align: TextAnchor.MiddleCenter, size: 26);
            ui.Text(x + 104, y + 34, w - 134, text, ui.subtitle, 130, align: TextAnchor.UpperLeft, size: 26);
            if (hint != null)
                ui.Text(x + 104, y + h - 40, w - 134, hint, ui.small, 30, align: TextAnchor.UpperRight);
            return y;
        }

        // Cả màn hình là một nút trong suốt nằm trên cùng: chạm đâu cũng sang câu tiếp.
        bool GuideCatcher()
        {
            bool clicked = ui.ScrimButton();
            if (!ui.dispatchOnly && ui.lastButton != null && ui.lastButton.image)
                ui.lastButton.image.color = Color.clear;
            return clicked;
        }

        // BỎ QUA phải chạm hai lần trong 3 giây để người mới không lỡ tay tắt hướng dẫn.
        bool GuideSkipButton(float boxY)
        {
            bool armed = Time.unscaledTime - guideSkipArmed < 3;
            bool clicked = ui.Button(708, boxY - 30, 176, 54, armed ? "CHẠM LẦN NỮA" : "BỎ QUA", normalSpriteKey: "blue");
            ui.Enlarge(18);
            if (!clicked)
                return false;
            if (armed)
                return true;
            guideSkipArmed = Time.unscaledTime;
            return false;
        }
    }
}
