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
            new Rect(108, 12, 481, 668),
            new Rect(596, 12, 478, 668),
            new Rect(1081, 12, 482, 668)
        };
        // ---- Thành mèo (MÀN DỌC) ----
        // Ba công trình cắt từ ảnh nền ngang hiện có: hai ô trên, một ô dưới giữa. Bản chính thức cần vẽ ảnh thị trấn dọc.
        const float TownCardScale = 430f / 481f;
        internal void TownHubUI()
        {
            string[] tabs =
            {
                "summon",
                "shop"
            };
            string[] names =
            {
                SummonTabLabel,
                "Tiếp tế"
            };
            string[] status =
            {
                unlocks.FeatureOpen(FeatureId.Summon)
                    ? $"{game.profile.Get(ResourceId.SummonScroll)} vé · còn {10 - game.profile.pityElite} lượt đến <color=#ffe45b>Elite</color>"
                    : unlocks.FeatureLockText(FeatureId.Summon),
                unlocks.FeatureOpen(FeatureId.Shop) ? "Hàng làm mới mỗi ngày" : unlocks.FeatureLockText(FeatureId.Shop)
            };
            // Đấu trường đã có tab riêng ở thanh đáy nên không lặp lại ở đây.
            if (ui.HasArt("Interface/Town/Town"))
            {
                TownScene(tabs, names, status);
                hubUi.BottomNav();
                return;
            }

            float[] cardX = { 14, 456, 235 }, cardY = { 124, 124, 734 };
            const float s = TownCardScale, cw = 430, ch = 596;
            for (int i = 0; i < tabs.Length; i++)
            {
                var card = TownCardBounds[i];
                // Khung cắt: chỉ hiện đúng phần ảnh của công trình này.
                game.scroll = ui.BeginScroll(new Rect(cardX[i], cardY[i], cw, ch), game.scroll, new Rect(0, 0, cw, ch));
                ui.Art(-card.x * s, -card.y * s, 1672 * s, 845 * s, "Interface/Cats/TownHubArtwork");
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

        // Ảnh thị trấn dọc (Interface/Town/Town, 1350×2055) phủ cả vùng giữa đầu trang và thanh điều hướng;
        // ba công trình là ba vùng chạm, toạ độ đọc từ Town/layout.txt (đo trên ảnh). Bảng tên do code vẽ dưới chân công trình.
        const float TownTop = 92, TownHeight = 1370, TownImageW = 1350;
        Rect[] townSpots;
        void LoadTown()
        {
            if (townSpots != null)
                return;
            townSpots = new[] { new Rect(90, 150, 600, 620), new Rect(690, 760, 580, 540), new Rect(120, 1330, 760, 560) };
            string[] keys = { "summon", "shop", "arena" };
            var data = Resources.Load<TextAsset>("Art/Interface/Town/layout");
            if (!data)
                return;
            foreach (string line in data.text.Split('\n'))
            {
                var parts = line.Trim().Split(' ', '\t');
                int at = System.Array.IndexOf(keys, parts[0]);
                if (at < 0)
                    continue;
                var r = townSpots[at];
                foreach (string part in parts)
                {
                    var pair = part.Split('=');
                    if (pair.Length != 2
                        || !float.TryParse(pair[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v))
                        continue;
                    if (pair[0] == "x")
                        r.x = v;
                    else if (pair[0] == "y")
                        r.y = v;
                    else if (pair[0] == "w")
                        r.width = v;
                    else if (pair[0] == "h")
                        r.height = v;
                }

                townSpots[at] = r;
            }
        }

        void TownScene(string[] tabs, string[] names, string[] status)
        {
            LoadTown();
            string[] features = { FeatureId.Summon, FeatureId.Shop, FeatureId.Arena };
            ui.Art(0, TownTop, 900, TownHeight, "Interface/Town/Town");
            const float k = 900 / TownImageW;
            for (int i = 0; i < tabs.Length; i++)
            {
                var spot = townSpots[i];
                float x = spot.x * k, y = TownTop + spot.y * k, w = spot.width * k, h = spot.height * k;
                float px = Mathf.Clamp(x + w / 2 - 170, 10, 550), py = Mathf.Min(y + h - 8, 1462 - 124);
                if (TownSpotButton(x, y, w, h + 100, names[i]))
                {
                    game.tab = tabs[i];
                    game.scroll = Vector2.zero;
                }

                bool open = unlocks.FeatureOpen(features[i]);
                ui.Surface(px, py, 340, 66, Color.white, catsFrame: open ? "Violet" : "Ink");
                ui.PopIn(.08f + i * .1f, null, .6f);
                if (!open)
                    ui.Art(px + 12, py + 12, 42, 42, "Lock");
                ui.Text(px, py, 340, names[i], ui.subtitle, 66, align: TextAnchor.MiddleCenter, size: 29);
                ui.Surface(px - 20, py + 64, 380, 44, Color.white, catsFrame: "Ink");
                ui.Text(px - 20, py + 64, 380, status[i], ui.small, 44, richText: true, align: TextAnchor.MiddleCenter, size: 20);
            }
        }

        bool TownArtworkButton(Rect bounds, string name) => TownSpotButton(bounds.x * TownArtworkX,
            bounds.y * TownArtworkY,
            bounds.width * TownArtworkX,
            bounds.height * TownArtworkY,
            name);

        bool TownSpotButton(float x, float y, float w, float h, string name)
        {
            bool clicked = ui.Button(x, y, w, h, name);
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

        // ---- Gọi đồng đội (MÀN DỌC): sân có cổng phép, bảo hiểm Elite, hai nút gọi ở đáy ----
        // Bấm gọi: cổng xoáy nhanh và sáng dần theo độ hiếm cao nhất của lượt (nạp), loé trắng, rồi mèo bật ra.
        // Ảnh nằm trong Resources/Art/Interface/Summon; thiếu ảnh nào thì phần đó dùng hình cũ.
        sealed class SummonShow
        {
            public readonly List<(string id, string rarity, bool fresh)> cats = new List<(string id, string rarity, bool fresh)>();
            public float start;
            public int serial;
            public bool[] sparked;
        }

        const float ChargeTime = 1.05f;
        const float StageX = 16, StageY = 104, StageW = 868, StageH = 880;
        SummonShow summon;
        int summonSerial;
        float tavernDrawn;
        // Tâm và đường kính lòng cổng theo toạ độ màn hình; đọc từ Summon/layout.txt (đo trên ảnh 1302×1320).
        float[] portal;
        void LoadPortal()
        {
            if (portal != null)
                return;
            float cx = 651, cy = 475, d = 599;
            var data = Resources.Load<TextAsset>("Art/Interface/Summon/layout");
            if (data)
                foreach (string part in data.text.Split(' ', '\n', '\r', '\t'))
                {
                    var pair = part.Split('=');
                    if (pair.Length != 2
                        || !float.TryParse(pair[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v))
                        continue;
                    if (pair[0] == "cx")
                        cx = v;
                    else if (pair[0] == "cy")
                        cy = v;
                    else if (pair[0] == "d")
                        d = v;
                }

            const float k = StageW / 1302f;
            portal = new[] { StageX + cx * k, StageY + cy * k, d * k };
        }

        static Color RarityGlow(string rarity) => rarity == "ELITE"
            ? new Color(1f, .82f, .25f, 1)
            : rarity == "RARE"
            ? new Color(.35f, .72f, 1f, 1)
            : new Color(.92f, .94f, 1f, 1);
        static string RarityLabel(string rarity) => rarity == "ELITE" ? "ELITE" : rarity == "RARE" ? "HIẾM" : "THƯỜNG";
        static string RarityFrame(string rarity) => rarity == "ELITE" ? "Gold" : rarity == "RARE" ? "Blue" : "Ink";
        void Pull(int count)
        {
            var show = new SummonShow
            {
                serial = ++summonSerial
            };
            string result = game.profile.Summon(game.db, count, show.cats);
            if (show.cats.Count == 0)
            {
                game.Notify(result);
                return;
            }

            show.start = Time.unscaledTime - (ui.reduceMotion ? ChargeTime + 1 : 0);
            show.sparked = new bool[show.cats.Count];
            summon = show;
            ui.KeepAnimating(ChargeTime + 2.6f);
        }

        // Vùng chạm trong suốt.
        bool TapZone(float x, float y, float w, float h)
        {
            bool clicked = ui.Button(x, y, w, h, "");
            if (!ui.dispatchOnly)
            {
                ui.lastButton.image.color = Color.clear;
                ui.lastButton.text.text = "";
            }

            return clicked;
        }

        internal void TavernUI()
        {
            bool unlocked = unlocks.FeatureOpen(FeatureId.Summon);
            float now = Time.unscaledTime;
            // Rời màn giữa chừng rồi quay lại thì không diễn tiếp lượt gọi cũ.
            if (now - tavernDrawn > .6f)
                summon = null;
            if (!ui.dispatchOnly)
                tavernDrawn = now;
            LoadPortal();
            float t = summon == null ? -1 : now - summon.start;
            bool charging = summon != null && t < ChargeTime;
            string best = summon == null
                ? ""
                : summon.cats.Exists(c => c.rarity == "ELITE")
                ? "ELITE"
                : summon.cats.Exists(c => c.rarity == "RARE")
                ? "RARE"
                : "COMMON";
            bool stage = ui.HasArt("Interface/Summon/Stage");
            if (stage)
                ui.Art(StageX, StageY, StageW, StageH, "Interface/Summon/Stage");
            else
                ui.Surface(StageX, StageY, StageW, StageH, Color.white, catsFrame: "Roster");
            if (!ui.dispatchOnly && ui.HasArt("Interface/Summon/Glow"))
            {
                // Quầng sáng quanh cổng: tím nhạt lúc nghỉ, lớn dần và đổi màu theo độ hiếm lúc nạp.
                float size = portal[2] * (charging ? Mathf.Lerp(1.3f, 2.9f, t / ChargeTime) : 1.35f);
                var glow = ui.GetWidget("image", StageX + .25f, StageY + .25f, size, size, true, false);
                StudioCanvas.Place(glow.rect, portal[0] - size / 2, portal[1] - size / 2, size, size);
                glow.image.sprite = ui.ResourceArt("Interface/Summon/Glow");
                glow.image.type = UnityEngine.UI.Image.Type.Simple;
                glow.image.raycastTarget = false;
                var aura = summon == null ? new Color(.72f, .5f, 1f, 1) : RarityGlow(best);
                aura.a = charging ? Mathf.Lerp(.5f, 1, t / ChargeTime) : summon == null ? .5f : .75f;
                glow.image.color = aura;
                ui.Rebase();
                if (!charging)
                    ui.Pulse(.06f);
            }

            if (ui.HasArt("Interface/Summon/Swirl"))
            {
                ui.Art(portal[0] - portal[2] / 2, portal[1] - portal[2] / 2, portal[2], portal[2], "Interface/Summon/Swirl");
                ui.Spin(charging ? -540 : -34);
            }

            if (summon == null)
            {
                // Ba vị khách đứng chờ trên sân, nhún nhẹ lệch nhịp.
                string[] guests = { "cat-2", "cat-0", "cat-4" };
                float[] gx = { 84, 340, 596 }, gy = { 716, 748, 716 };
                for (int i = 0; i < guests.Length; i++)
                {
                    ui.Art(gx[i], gy[i], 220, 220, guests[i]);
                    ui.Bob(4 + i, 2.1f + i * .45f);
                }

                if (!stage)
                    ui.Text(26, 116, 848, "Một tín hiệu. Một đồng đội mới.", ui.title, 55, size: 34);
            }

            SummonPityPlate(unlocked);
            if (summon == null)
            {
                SummonButtons(unlocked, 1104);
                return;
            }

            if (charging)
            {
                ui.KeepAnimating(.2f);
                ui.Text(16, 1126, 868, "Cổng đang mở…", ui.title, 70, align: TextAnchor.MiddleCenter, size: 40);
                ui.Text(16, 1200, 868, "Chạm để bỏ qua", ui.small, 40, align: TextAnchor.MiddleCenter);
                if (TapZone(4, 92, 892, 1400))
                    summon.start = now - ChargeTime;
                return;
            }

            SummonReveal(t - ChargeTime, unlocked);
        }

        void SummonPityPlate(bool unlocked)
        {
            ui.Surface(16, 996, 868, 96, Color.white, catsFrame: "Ink");
            ui.Text(32,
                1002,
                836, unlocked
                ? $"{game.profile.Get(ResourceId.SummonScroll)} VÉ ĐANG CÓ   •   Còn {10 - game.profile.pityElite} lượt đến mèo Elite"
                : unlocks.FeatureLockText(FeatureId.Summon).ToUpper(),
                ui.subtitle,
                36,
                align: TextAnchor.UpperCenter);
            ui.Bar(60, 1054, 780, 20, game.profile.pityElite / 10f, ui.gold);
        }

        void SummonButtons(bool unlocked, float y)
        {
            int tickets = game.profile.Get(ResourceId.SummonScroll);
            if (ui.IllustratedButton(16, y, 868, 110, "GỌI 1 LẦN  •  1 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && tickets >= 1, normalSpriteKey: "blue"))
                Pull(1);
            ui.Enlarge(28);
            if (ui.IllustratedButton(16, y + 122, 868, 140, "GỌI 10 LẦN  •  10 VÉ", StudioCanvas.RewardIcon(ResourceId.SummonScroll), unlocked
                && tickets >= 10, true))
                Pull(10);
            ui.Enlarge(32);
            if (ui.IllustratedButton(250, y + 278, 400, 66, "Tỉ lệ & bảo hiểm", "Interface/Cats/InfoIcon", normalSpriteKey: "blue"))
                game.help = PopupScreens.HelpTopic.Summon;
            ui.Enlarge(24);
        }

        // Kết quả một lượt gọi: phủ tối sân, mèo bật ra lần lượt, rồi hai nút Tiếp tục / Gọi nữa.
        void SummonReveal(float r, bool unlocked)
        {
            var cats = summon.cats;
            object epoch = summon.serial;
            ui.SpriteBox(4.5f, 92.5f, 891, 898, "", new Color(.05f, .03f, .15f, .8f), false, "scrim");
            if (cats.Count == 1)
            {
                var c = cats[0];
                var def = game.db.Cat(c.id);
                if (ui.HasArt("Interface/Summon/Rays"))
                {
                    ui.Art(100, 190, 700, 700, "Interface/Summon/Rays");
                    if (!ui.dispatchOnly)
                    {
                        var ray = RarityGlow(c.rarity);
                        ray.a = .85f;
                        ui.lastWidget.image.color = ray;
                    }

                    ui.PopIn(0, epoch, 0, .45f);
                    ui.Spin(22);
                }

                ui.Art(260, 350, 380, 380, c.id);
                ui.PopIn(.04f, epoch, 0, .5f);
                ui.Surface(350, 742, 200, 54, Color.white, catsFrame: RarityFrame(c.rarity));
                ui.PopIn(.25f, epoch);
                ui.Text(350, 742, 200, RarityLabel(c.rarity), ui.subtitle, 54, align: TextAnchor.MiddleCenter, size: 26);
                ui.PopIn(.25f, epoch);
                ui.Text(60, 806, 780, def.name, ui.title, 80, align: TextAnchor.MiddleCenter, size: 52);
                ui.PopIn(.3f, epoch);
                ui.Text(60,
                    888,
                    780,
                    (c.fresh ? "<color=#ffe461>ĐỒNG ĐỘI MỚI!</color>  ·  " : "Đã có  ·  +1 bản sao  ·  ") + BarracksScreens.RoleName(def.role),
                    ui.subtitle,
                    44,
                    richText: true,
                    align: TextAnchor.MiddleCenter,
                    size: 27);
                ui.PopIn(.36f, epoch);
                if (!ui.dispatchOnly && !summon.sparked[0])
                {
                    summon.sparked[0] = true;
                    ui.Sparkle(new Vector2(450, 540), c.rarity == "ELITE" ? 22 : 12, c.rarity == "ELITE" ? 430 : 300);
                    if (c.rarity == "ELITE")
                        ui.Confetti(new Vector2(450, 760), 44);
                }
            }
            else
            {
                int fresh = cats.FindAll(c => c.fresh).Count;
                ui.Text(16, 112, 868, "KẾT QUẢ GỌI " + cats.Count + " LẦN", ui.title, 70, align: TextAnchor.MiddleCenter, size: 40);
                ui.Text(16,
                    178,
                    868,
                    fresh > 0 ? $"<color=#ffe461>{fresh} đồng đội mới</color>  ·  {cats.Count - fresh} bản sao" : cats.Count + " bản sao để thăng bậc",
                    ui.subtitle,
                    40,
                    richText: true,
                    align: TextAnchor.MiddleCenter);
                for (int i = 0; i < cats.Count; i++)
                {
                    var c = cats[i];
                    float x = 30 + i % 5 * 170, y = 240 + i / 5 * 362, delay = i * .13f;
                    ui.Surface(x, y, 160, 344, Color.white, catsFrame: RarityFrame(c.rarity));
                    ui.PopIn(delay, epoch);
                    ui.Art(x + 8, y + 62, 144, 144, c.id);
                    ui.PopIn(delay + .04f, epoch);
                    ui.Text(x + 4, y + 10, 152, c.fresh ? "<color=#ffe461>MỚI</color>" : "bản sao", ui.small, 40, richText: true, align: TextAnchor.MiddleCenter, size: c.fresh ? 26 : 22);
                    ui.PopIn(delay + .08f, epoch);
                    ui.Text(x + 4, y + 216, 152, game.db.Cat(c.id).name, ui.subtitle, 64, align: TextAnchor.MiddleCenter, size: 24);
                    ui.PopIn(delay + .08f, epoch);
                    ui.Text(x + 4, y + 290, 152, RarityLabel(c.rarity), ui.small, 40, align: TextAnchor.MiddleCenter);
                    ui.PopIn(delay + .08f, epoch);
                    if (!ui.dispatchOnly && r >= delay && !summon.sparked[i])
                    {
                        summon.sparked[i] = true;
                        if (c.rarity == "ELITE")
                            ui.Sparkle(new Vector2(x + 80, y + 134), 14, 280);
                    }
                }

                if (r < cats.Count * .13f + .4f)
                    ui.KeepAnimating(.2f);
            }

            int tickets = game.profile.Get(ResourceId.SummonScroll);
            if (ui.Button(16, 1104, 868, 110, "TIẾP TỤC", normalSpriteKey: "blue"))
                summon = null;
            ui.Enlarge(30);
            if (summon != null
                && ui.IllustratedButton(16,
                    1226,
                    868,
                    140, $"GỌI {cats.Count} LẦN NỮA  •  {cats.Count} VÉ",
                    StudioCanvas.RewardIcon(ResourceId.SummonScroll),
                    unlocked && tickets >= cats.Count,
                    true))
                Pull(cats.Count);
            ui.Enlarge(32);
            // Loé trắng lúc cổng bung ra; vẽ sau cùng để nằm trên mọi thứ.
            if (r < .35f && !ui.reduceMotion)
            {
                ui.SpriteBox(-499, -499, 1900, 2600, "", new Color(1, 1, 1, 1 - r / .35f), false, "scrim");
                if (!ui.dispatchOnly)
                    ui.lastWidget.image.raycastTarget = false;
                ui.KeepAnimating(.1f);
            }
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
            if (ui.HasArt("Interface/Banners/Shop"))
                ui.Art(16, 100, 868, 104, "Interface/Banners/Shop");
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
            // Mùa giải theo tuần: sang tuần mới thì chốt thưởng mùa cũ (ArenaSeason).
            ArenaSeason.Refresh(game.profile, System.DateTime.Now);
            int tierIndex = ArenaSeason.TierOf(game.profile.rating), peakIndex = ArenaSeason.TierOf(Mathf.Max(game.profile.seasonPeak, game.profile.rating));
            var tier = ArenaSeason.Tiers[tierIndex];
            var peak = ArenaSeason.Tiers[peakIndex];
            ui.Surface(16, 104, 868, 334, Color.white, catsFrame: "Detail");
            if (ui.HasArt("Interface/Banners/Arena"))
                ui.Art(22, 110, 856, 322, "Interface/Banners/Arena");
            ui.Art(32, 116, 230, 198, ui.MascotArt("mascot_commander"));
            ui.Bob(3, 2.8f);
            ui.Text(280, 122, 580, game.profile.name, ui.title, 56, size: 36);
            bool badge = ui.HasArt(ArenaSeason.Art(tierIndex));
            if (badge)
                ui.Art(280, 176, 56, 56, ArenaSeason.Art(tierIndex));
            ui.Text(badge ? 344 : 280, 180, 520, $"HẠNG {tier.name.ToUpperInvariant()} · {CatTanksGame.N(game.profile.rating)} ĐIỂM", ui.subtitle, 40, size: 28);
            if (!ui.dispatchOnly)
                ui.lastWidget.text.color = StudioCanvas.C(tier.color);
            ui.Surface(280, 236, 588, 64, Color.white, catsFrame: "Ink");
            ui.Art(296, 244, 48, 48, "item-arenaToken");
            ui.Text(354, 252, 500, $"{game.profile.Get(ResourceId.ArenaToken)} huy hiệu", ui.subtitle, 36);
            if (!unlocked)
                ui.Text(32, 322, 836, "VƯỢT ẢI " + unlocks.FeatureStage(FeatureId.Arena) + " ĐỂ MỞ KHÓA ĐẤU TRƯỜNG", ui.label, 100, size: 23);
            else if (game.profile.seasonRewardTier > 0)
            {
                // Thưởng mùa trước đang chờ nhận.
                var won = ArenaSeason.Tiers[Mathf.Clamp(game.profile.seasonRewardTier - 1, 0, ArenaSeason.Tiers.Length - 1)];
                ui.Text(32, 316, 520, $"Mùa trước: hạng {won.name}\n+{won.gems} ngọc · +{won.tokens} huy hiệu", ui.label, 100, size: 23);
                if (ui.Button(566, 326, 302, 86, "NHẬN THƯỞNG MÙA", true, true))
                {
                    ArenaSeason.Claim(game.profile);
                    game.Notify($"Thưởng mùa hạng {won.name}: +{won.gems} ngọc, +{won.tokens} huy hiệu");
                }

                ui.Enlarge(22);
                ui.Pulse();
            }
            else
            {
                int days = ArenaSeason.DaysLeft(System.DateTime.Now);
                string next = peakIndex + 1 < ArenaSeason.Tiers.Length
                    ? $" Lên {ArenaSeason.Tiers[peakIndex + 1].name} ở {CatTanksGame.N(ArenaSeason.Tiers[peakIndex + 1].rating)} điểm."
                    : "";
                ui.Text(32, 316, 836, $"Mùa giải còn {days} ngày · cao nhất mùa: hạng {peak.name} ({CatTanksGame.N(Mathf.Max(game.profile.seasonPeak, game.profile.rating))} điểm)\nThưởng cuối mùa: {peak.gems} ngọc · {peak.tokens} huy hiệu.{next}\nTối đa 40 huy hiệu mỗi ngày từ các trận.", ui.label, 116, size: 22);
            }
            popupUi.HelpButton(812, 116, PopupScreens.HelpTopic.Arena);
            ui.Text(26, 446, 700, "Chọn đối thủ", ui.title, 55, size: 34);
            for (int i = 0; i < Opponent.All.Length; i++)
            {
                // 6 dòng, dòng cuối kết thúc ở y=1444 để không chạm thanh điều hướng (y=1462).
                var o = Opponent.All[i];
                float y = 504 + i * 158;
                ui.Surface(16, y, 868, 150, Color.white, catsFrame: game.selectedOpponent == i ? "Roster" : "Tile");
                ui.Art(30, y + 22, 106, 106, "beast-" + i);
                ui.Text(150, y + 14, 440, $"{o.name} · Cấp {o.level}", ui.subtitle, 36);
                int theirs = ArenaSeason.OpponentRating(game.profile, o);
                ui.Text(150, y + 56, 440, $"{CatTanksGame.N(theirs)} điểm · hạng {ArenaSeason.Tiers[ArenaSeason.TierOf(theirs)].name}", ui.small, 30);
                ui.Text(150,
                    y + 94,
                    440, $"Thắng +{Battle.RatingDelta(game.profile.rating, theirs, true)}  ·  Thua {Battle.RatingDelta(game.profile.rating, theirs, false)}",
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
            if (complete && !bonus)
                ui.Shake(7);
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
                ui.Confetti(new Vector2(96, 200), 40, 800);
                ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.Coins), new Vector2(96, 184), CoinWallet, 8);
                ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.Gem), new Vector2(96, 184), new Vector2(529, 44), 5);
                ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.SummonScroll), new Vector2(96, 184), new Vector2(661, 44), 2);
                game.Changed("Đã nhận rương ngày");
            }

            ui.Enlarge(26);
            // Từ hai nhiệm vụ xong trở lên: một nút nhận hết ở góc bảng rương, khỏi bấm từng dòng.
            var waiting = new List<int>();
            for (int i = 0; i < 5; i++)
                if (unlocks.QuestCounts(ids[i])
                    && !game.profile.claimed.Contains(ids[i])
                    && (game.profile.daily.TryGetValue(ids[i], out int progress) ? progress : 0) >= (i == 1 ? 3 : 1))
                    waiting.Add(i);
            if (waiting.Count >= 2)
            {
                if (ui.Button(660, 118, 210, 64, $"NHẬN HẾT ({waiting.Count})", true, true))
                {
                    foreach (int i in waiting)
                    {
                        game.profile.claimed.Add(ids[i]);
                        game.profile.Add(ResourceId.Coins, questCoins);
                        game.profile.Add(ResourceId.CatXp, questXp);
                        ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.Coins), new Vector2(719, 362 + i * 206 + 144), CoinWallet, 5);
                    }

                    game.Changed("Đã nhận thưởng " + waiting.Count + " nhiệm vụ");
                }

                ui.Enlarge(23);
            }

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
                        ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.Coins), new Vector2(719, y + 144), CoinWallet, 7);
                        game.Changed("Đã nhận thưởng nhiệm vụ");
                    }
                    else
                        GoToQuest(ids[i]);
                }

                ui.Enlarge(24);
            }

            hubUi.BottomNav();
        }

        // Tâm icon ví xu trên thanh trên của trang con (BarracksSectionChrome): đích của xu bay.
        static readonly Vector2 CoinWallet = new Vector2(397, 44);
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
