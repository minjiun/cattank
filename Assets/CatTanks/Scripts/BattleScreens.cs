using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    // Luồng vào/ra trận theo bố cục quen thuộc của game idle (chỉ cách sắp xếp, art vẫn là của CatTanks):
    //  • Bản đồ chiến dịch ← bản đồ chương: các ải nối thành đường đi theo chương, bảng chi tiết ải bên phải.
    //  • Chuẩn bị xuất kích ← màn chuẩn bị trận: đội mình bên trái, quái sẽ gặp bên phải, nút XUẤT KÍCH lớn.
    //  • MVP ở màn kết quả ← bảng sát thương sau trận.
    public sealed partial class BattleScreens : GamePart
    {
        const int StagesPerChapter = 5;
        int mapChapter = -1, mapPick = -1, markerChapter = -1;
        Vector2 markerAt;
        float markerClock;
        // Ba kiểu đường đi (tâm 5 mốc trong khung bản đồ 828×660), đổi theo chương để các chương cùng vùng không giống hệt nhau.
        // Mốc thứ năm là ải trùm, luôn nằm phía trên.
        static readonly Vector2[][] MapPaths =
        {
            new[] { new Vector2(120, 566), new Vector2(322, 452), new Vector2(548, 548), new Vector2(452, 300), new Vector2(676, 170) },
            new[] { new Vector2(132, 500), new Vector2(350, 580), new Vector2(560, 446), new Vector2(318, 292), new Vector2(600, 160) },
            new[] { new Vector2(700, 566), new Vector2(478, 470), new Vector2(232, 548), new Vector2(330, 306), new Vector2(610, 176) }
        };
        const float MapX = 36, MapY = 288, MapW = 828, MapH = 660;
        // Ảnh riêng của bản đồ nằm trong Resources/Art/Interface/Map. Thiếu file nào thì phần đó dùng hình cũ.
        readonly Dictionary<string, Sprite> mapSprites = new Dictionary<string, Sprite>();
        Sprite MapSprite(string name)
        {
            if (!mapSprites.TryGetValue(name, out var sprite))
            {
                sprite = Resources.Load<Sprite>("Art/Interface/Map/" + name);
                mapSprites[name] = sprite;
            }

            return sprite;
        }

        // 20 nền trận gom thành 10 vùng (hai nền một vùng); mỗi vùng một tấm bản đồ.
        static int MapRegion(Stage stage) => Mathf.Clamp((stage.Art + 1) / 2, 1, 10);
        // ================= Bản đồ chiến dịch (MÀN DỌC) =================
        // Trên: tab chương. Giữa: bản đồ vùng với đường đi uốn lượn qua 5 ải, mèo chỉ huy đứng ở ải đang chọn.
        // Dưới: chi tiết ải và một nút XUẤT KÍCH (chọn ải rồi sang màn chuẩn bị).
        internal void MapPopup()
        {
            int chapters = Mathf.CeilToInt(game.db.stages.Count / (float)StagesPerChapter);
            if (mapChapter < 0 || mapChapter >= chapters)
                mapChapter = Mathf.Clamp((game.profile.selected - 1) / StagesPerChapter, 0, chapters - 1);
            if (mapPick < 0 || mapPick >= game.db.stages.Count)
                mapPick = game.profile.selected - 1;
            ui.PopupFrame(20, 150, 860, 1300, "Bản đồ chiến dịch", true);
            int tabBase = mapChapter / 3 * 3;
            if (ui.IllustratedButton(36,
                202,
                64,
                72,
                "‹",
                "UiBack",
                tabBase > 0,
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
            {
                mapChapter = tabBase - 3;
                mapPick = mapChapter * StagesPerChapter;
            }

            for (int k = 0; k < 3 && tabBase + k < chapters; k++)
            {
                int c = tabBase + k;
                bool open = c * StagesPerChapter <= game.profile.highestCleared;
                if (ui.TabButton(108 + k * 230, 202, 224, 72, "CHƯƠNG " + (c + 1), mapChapter == c, open ? null : "Lock"))
                {
                    mapChapter = c;
                    mapPick = c * StagesPerChapter;
                }
            }

            if (ui.IllustratedButton(800,
                202,
                64,
                72,
                "›",
                "UiNext",
                tabBase + 3 < chapters,
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
            {
                mapChapter = tabBase + 3;
                mapPick = mapChapter * StagesPerChapter;
            }

            int first = mapChapter * StagesPerChapter;
            MapBoard(first);

            // Chi tiết ải đang chọn.
            var pick = game.db.stages[mapPick];
            bool pickOpen = mapPick <= game.profile.highestCleared;
            float power = game.profile.Power(game.db);
            ui.Surface(36, 960, 828, 322, Color.white, catsFrame: "Detail");
            ui.Art(52, 976, 330, 190, HubScreens.StagePreview(pick));
            ui.Text(398, 972, 450, pick.name, ui.title, 52, size: 34);
            ui.Text(398, 1026, 450, $"ẢI {pick.index:00}" + (pick.boss
                ? "  ·  TRẬN TRÙM"
                : "") + "  ·  " + (mapPick < game.profile.highestCleared
                ? $"ĐÃ QUA · {game.profile.StarsOf(pick)}/3 SAO"
                : pickOpen
                ? "ĐANG MỞ"
                : "CHƯA MỞ"), ui.subtitle, 38, size: 26);
            ui.Text(398,
                1064,
                450, $"Lực chiến đề nghị {CatTanksGame.N(pick.recommendedPower)}\nĐội bạn {CatTanksGame.N(power)} · " + (power >= pick.recommendedPower
                ? "Sẵn sàng"
                : "Nên nâng cấp"), ui.small, 64);
            // Phần thưởng của ải: lần đầu (chưa qua) hoặc đánh lại (đã qua), hiện bằng icon.
            bool repeat = mapPick < game.profile.highestCleared;
            ui.Text(52, 1176, 300, repeat ? "THƯỞNG ĐÁNH LẠI" : "THƯỞNG LẦN ĐẦU", ui.small, 30);
            var loot = (repeat ? pick.repeatRewards : pick.firstClearRewards) ?? new Dictionary<string, int>();
            int shown = 0;
            foreach (var r in loot)
            {
                string icon = StudioCanvas.RewardIcon(r.Key);
                if (r.Value <= 0 || icon == null || shown >= 5)
                    continue;
                float x = 52 + shown * 132;
                ui.Art(x, 1214, 48, 48, icon);
                ui.Text(x + 52, 1214, 78, StudioCanvas.CompactNumber(r.Value), ui.subtitle, 48, align: TextAnchor.MiddleLeft, size: 24);
                shown++;
            }

            var extra = new List<string>();
            if (!repeat && !string.IsNullOrEmpty(pick.gearReward))
                extra.Add("trang bị");
            if (!repeat && !string.IsNullOrEmpty(pick.moduleReward))
                extra.Add("chim " + game.db.Weapon(pick.moduleReward).name);
            if (extra.Count > 0)
                ui.Text(360, 1176, 488, "+ " + string.Join(", ", extra), ui.small, 30, align: TextAnchor.UpperRight);
            if (ui.IllustratedButton(52, 1298, 796, 130, pickOpen ? "XUẤT KÍCH" : "CHƯA MỞ · VƯỢT ẢI " + mapPick + " TRƯỚC", pickOpen ? "Battle" : "Lock", pickOpen, true))
            {
                hubUi.SelectStage(mapPick + 1);
                game.modal = ModalId.Prebattle;
            }

            ui.Enlarge(pickOpen ? 36 : 26);
        }

        // Tấm bản đồ vùng, đường đi, 5 mốc ải và mèo chỉ huy.
        void MapBoard(int first)
        {
            var region = game.db.stages[first];
            var path = MapPaths[mapChapter % MapPaths.Length];
            ui.Surface(MapX, MapY, MapW, MapH, Color.white, catsFrame: "Roster");
            string regionArt = $"region-{MapRegion(region):00}";
            if (MapSprite(regionArt))
                ui.Art(MapX + 6, MapY + 6, MapW - 12, MapH - 12, "Interface/Map/" + regionArt);
            else
            {
                // Chưa có bản đồ vùng: dùng ảnh nền trận làm mờ.
                ui.Art(MapX + 6, MapY + 6, MapW - 12, MapH - 12, HubScreens.StagePreview(region));
                if (!ui.dispatchOnly)
                    ui.lastWidget.image.color = new Color(.55f, .5f, .8f, 1);
            }

            ui.Surface(MapX + 12, MapY + 12, 520, 46, Color.white, catsFrame: "Ink");
            ui.Text(MapX + 12,
                MapY + 12,
                520, $"Vùng {MapRegion(region)}/10  ·  {game.profile.highestCleared}/{game.db.stages.Count} ải  ·  {game.db.stages.Skip(first).Take(StagesPerChapter).Sum(game.profile.StarsOf)}/{StagesPerChapter * 3} sao",
                ui.small,
                46,
                align: TextAnchor.MiddleCenter);
            int count = Mathf.Min(StagesPerChapter, game.db.stages.Count - first);
            // Đường đi: các phiến đá rải theo đường cong giữa hai mốc; đoạn đã qua màu vàng.
            bool stepArt = MapSprite("PathStep");
            for (int k = 0; k + 1 < count; k++)
            {
                Vector2 a = path[k], b = path[k + 1], along = b - a;
                var bend = (a + b) * .5f + new Vector2(-along.y, along.x).normalized * (k % 2 == 0 ? 46 : -46);
                bool walked = first + k < game.profile.highestCleared;
                int steps = Mathf.Max(3, Mathf.RoundToInt(along.magnitude / 36));
                for (int d = 1; d < steps; d++)
                {
                    float t = d / (float)steps;
                    var p = Vector2.Lerp(Vector2.Lerp(a, bend, t), Vector2.Lerp(bend, b, t), t);
                    float px = MapX + p.x - 13, py = MapY + p.y - 13;
                    if (stepArt)
                    {
                        ui.Art(px, py, 26, 26, "Interface/Map/PathStep");
                        if (!ui.dispatchOnly)
                            ui.lastWidget.image.color = walked ? new Color(1, .86f, .3f, 1) : new Color(.62f, .6f, .82f, .85f);
                    }
                    else
                        ui.Surface(px + 5, py + 5, 16, 16, Color.white, catsFrame: walked ? "Gold" : "Ink");
                }
            }

            for (int k = 0; k < count; k++)
            {
                int i = first + k;
                var stage = game.db.stages[i];
                bool unlocked = i <= game.profile.highestCleared, done = i < game.profile.highestCleared, current = i == game.profile.highestCleared;
                float size = stage.boss ? 150 : current ? 124 : 106;
                float x = MapX + path[k].x - size / 2, y = MapY + path[k].y - size / 2;
                string nodeArt = stage.boss ? "NodeBoss" : done ? "NodeDone" : unlocked ? "NodeOpen" : "NodeLocked";
                var sprite = MapSprite(nodeArt);
                if (ui.Button(x, y, size, size, stage.index.ToString(), unlocked, false, done ? "blue" : "button"))
                    mapPick = i;
                if (!ui.dispatchOnly)
                {
                    var node = ui.lastButton;
                    if (sprite)
                    {
                        node.image.sprite = sprite;
                        node.image.type = UnityEngine.UI.Image.Type.Simple;
                        node.image.preserveAspect = true;
                        // Trùm chưa mở thì tối đi; nút khoá không bị phủ xám thêm lần nữa.
                        node.image.color = stage.boss && !unlocked ? new Color(.5f, .48f, .62f, 1) : Color.white;
                        var tint = node.button.colors;
                        tint.disabledColor = Color.white;
                        node.button.colors = tint;
                    }
                    else if (current || mapPick == i)
                        ui.SetButtonSprite(node, "selected");
                    node.text.color = Color.white;
                }

                ui.Enlarge(stage.boss ? 34 : 30);
                ui.PopIn(k * .06f, mapChapter, .3f);
                if (mapPick == i)
                    ui.Pulse(.07f);
                if (!unlocked)
                    ui.Art(x + size - 44, y + 2, 40, 40, "Lock");
                else if (done && stage.boss)
                    ui.Art(x + size - 46, y + 4, 40, 40, "Check");
                // Kỷ lục sao của ải đã qua, ngay dưới mốc.
                if (done)
                    ui.Stars(x + size / 2 - 42, y + size - 16, 28, game.profile.StarsOf(stage), 3);
            }

            MapMarker(first, count, path);
        }

        // Mèo chỉ huy đứng trên ải đang chọn; chọn ải khác trong cùng chương thì mèo chạy sang.
        void MapMarker(int first, int count, Vector2[] path)
        {
            if (ui.dispatchOnly || mapPick < first || mapPick >= first + count)
                return;
            var stage = game.db.stages[mapPick];
            float lift = (stage.boss ? 150 : 110) * .5f - 14;
            var target = new Vector2(MapX + path[mapPick - first].x, MapY + path[mapPick - first].y - lift);
            float now = Time.unscaledTime, step = Mathf.Clamp(now - markerClock, 0, .1f);
            markerClock = now;
            if (markerChapter != mapChapter || ui.reduceMotion)
                markerAt = target;
            else
                markerAt = Vector2.MoveTowards(markerAt, target, step * 1100);
            markerChapter = mapChapter;
            if (markerAt != target)
                ui.KeepAnimating(.15f);
            bool pin = MapSprite("CatMarker");
            float w = pin ? 86 : 80, h = pin ? 100 : 80;
            var item = ui.GetWidget("image", MapX + .5f, MapY + .5f, w, h, true, false);
            StudioCanvas.Place(item.rect, markerAt.x - w / 2, markerAt.y - h, w, h);
            StudioNineSlice.Apply(item.image, pin ? MapSprite("CatMarker") : ui.UiArt("mascot_commander"), 14, true);
            item.image.color = Color.white;
            item.image.raycastTarget = false;
            ui.Rebase();
            ui.Bob(5, 1.6f);
        }

        // ================= Chuẩn bị xuất kích (MÀN DỌC) =================
        // Xếp dọc: đội của bạn → quái sẽ gặp → kỹ năng và lồng → nút XUẤT KÍCH ở đáy, vừa ngón cái.
        // Trận dựng thử từ đội đang xếp, để màn Chuẩn bị đếm được số súng khắc chế từng chủ đề. Dựng lại khi đội hoặc ải đổi.
        Battle planBattle;
        string planKey;
        Battle PrebattlePlan()
        {
            var p = game.profile;
            string key = p.selected + "|" + string.Join(",", p.floors.Take(p.FloorCount).Select(f => f.turret + ":" + f.cat)) + "|" + string.Join(",",
                p.squad) + "|" + string.Join(",", p.skillSlots) + "|" + string.Join(",", p.petSlots);
            if (planBattle == null || planKey != key)
            {
                planBattle = new Battle(game.db, p, p.selected);
                planKey = key;
            }

            return planBattle;
        }

        internal void Prebattle()
        {
            var s = game.db.stages[game.profile.selected - 1];
            float power = game.profile.Power(game.db);
            ui.PopupFrame(20, 120, 860, 1400, $"Ải {s.index:00} · {s.name}", true);
            ui.Text(30,
                170,
                840, $"LỰC CHIẾN ĐỘI BẠN {CatTanksGame.N(power)}   ·   ĐỀ NGHỊ {CatTanksGame.N(s.recommendedPower)}   ·   " + (power >= s.recommendedPower
                ? "SẴN SÀNG"
                : "NÊN NÂNG CẤP"), ui.subtitle, 36, align: TextAnchor.UpperCenter, size: 22);
            ui.Surface(36, 216, 828, 440, Color.white, catsFrame: "Roster");
            ui.Text(54, 226, 600, "ĐỘI CỦA BẠN · chạm để chỉnh", ui.subtitle, 36);
            FortressPortrait(216, 636, Mathf.Min(1.05f, 360f / (game.profile.FloorCount * 80 + 129)));
            ui.Text(420, 270, 430, "PHÁO ĐÀI", ui.subtitle, 36);
            ui.Text(420,
                304,
                430, $"{game.profile.FloorCount}/5 tầng · HP {CatTanksGame.N(game.profile.BattleMaxHp(game.db))}\nChạm một tầng để đổi pháo hoặc mèo vận hành.",
                ui.small,
                124);
            ui.Text(420, 452, 430, "BỘ BINH", ui.subtitle, 36);
            for (int i = 0; i < 5; i++)
            {
                float x = 420 + i * 86;
                bool open = i < game.profile.SquadCount;
                string id = game.profile.squad[i];
                // Ô trống không có ai ra trận, nên vẽ dấu cộng chứ không vẽ mèo.
                if (!open)
                    ui.Art(x + 18, 530, 44, 44, "Lock");
                else if (string.IsNullOrEmpty(id))
                    ui.Art(x + 15, 527, 48, 48, "Interface/Barracks/Plus");
                else
                    ui.Art(x, 506, 78, 90, id);
                if (HotSpot(x, 496, 78, 120))
                    EditFormation("inf-" + i);
            }

            // Ải có chia đợt theo chủ đề: hàng trên là ba đợt (chủ đề + đội có súng khắc chế không), bên dưới là các loài sẽ gặp.
            var bursts = s.waves[0].bursts;
            bool themed = s.waves.Count == 1 && bursts != null && bursts.Count > 0 && bursts.Any(b => !string.IsNullOrEmpty(b.theme));
            var species = (themed && bursts.All(b => b.types != null && b.types.Count > 0)
                // Loài của các đợt có chủ đề đứng trước, để ô nào cũng là con sẽ thật sự ra trận.
                ? bursts.Skip(1).Concat(bursts.Take(1)).SelectMany(b => b.types)
                : s.waves.SelectMany(w => w.types.Select(t => t.ToString()))).Where(t => t != MonsterId.Boss).Distinct().Take(s.boss
                ? 7
                : 8).ToList();
            if (s.boss)
                species.Add(MonsterId.Boss);
            ui.Surface(36, 668, 828, 470, Color.white, catsFrame: "Detail");
            ui.Text(54,
                678,
                790, $"QUÁI SẼ GẶP · {(themed ? bursts.Count : s.waves.Count)} đợt · {s.waves.Sum(w => w.count)} con",
                ui.subtitle,
                36);
            float gridY = 722, tileH = 196;
            if (themed)
            {
                var plan = PrebattlePlan();
                float chipW = (812 - (bursts.Count - 1) * 8f) / bursts.Count;
                for (int k = 0; k < bursts.Count; k++)
                {
                    var b = bursts[k];
                    float x = 44 + k * (chipW + 8);
                    string face = b.theme == BattleTheme.Boss || b.types == null || b.types.Count == 0 ? BossRoster.Art(game.db, s) : b.types[b.types.Count - 1];
                    string counter = plan.CounterLine(b.theme, out bool covered);
                    ui.Surface(x, 720, chipW, 96, Color.white, catsFrame: b.theme == BattleTheme.Boss ? "Gold" : "Ink");
                    ui.Art(x + 6, 730, 76, 76, face);
                    ui.Text(x + 86, 726, chipW - 92, $"{k + 1} · {BattleTheme.Name(b.theme)}", ui.subtitle, 40, align: TextAnchor.MiddleLeft, size: 24);
                    ui.Text(x + 86, 768, chipW - 92, counter ?? b.count + " con", ui.small, 40, align: TextAnchor.MiddleLeft, size: 22);
                    if (counter != null && !ui.dispatchOnly)
                        ui.lastWidget.text.color = StudioCanvas.C(covered ? "#9af08a" : "#ffb35e");
                }

                gridY = 826;
                tileH = 150;
            }

            for (int k = 0; k < species.Count; k++)
            {
                float x = 52 + k % 4 * 200, y = gridY + k / 4 * (tileH + 6);
                bool boss = species[k] == MonsterId.Boss;
                ui.Surface(x, y, 192, tileH, Color.white, catsFrame: boss ? "Gold" : "Tile");
                if (themed)
                {
                    ui.Art(x + 36, y + 4, 120, 96, boss ? BossRoster.Art(game.db, s) : species[k]);
                    ui.Text(x + 6, y + 100, 180, boss ? BossRoster.Def(game.db, s).name : game.db.Monster(species[k]).name, ui.small, 46, align: TextAnchor.MiddleCenter, size: 22);
                }
                else
                {
                    ui.Art(x + 21, y + 6, 150, 120, boss ? BossRoster.Art(game.db, s) : species[k]);
                    ui.Text(x + 6, y + 128, 180, boss ? BossRoster.Def(game.db, s).name : game.db.Monster(species[k]).name, ui.small, 62, align: TextAnchor.MiddleCenter);
                }
            }

            int moonCages = Mathf.Min(5,
                game.profile.Get(ResourceId.MoonCage)), beastCages = Mathf.Min(5 - moonCages,
                game.profile.Get(ResourceId.BeastCage));
            ui.Surface(36, 1150, 828, 128, Color.white, catsFrame: "Ink");
            ui.Text(54, 1154, 300, "KỸ NĂNG", ui.small, 30);
            for (int k = 0; k < 4; k++)
            {
                string id = game.profile.skillSlots[k];
                ui.Surface(54 + k * 92, 1188, 82, 82, Color.white, catsFrame: "Tile");
                if (!string.IsNullOrEmpty(id))
                    ui.Art(61 + k * 92, 1195, 68, 68, "skill-" + id);
            }

            ui.Art(470, 1162, 46, 46, "item-beastCage");
            ui.Text(526, 1168, 320, $"{beastCages} lồng thú", ui.subtitle, 36);
            ui.Art(470, 1220, 46, 46, "item-moonCage");
            ui.Text(526, 1226, 320, $"{moonCages} lồng trăng", ui.subtitle, 36);
            if (ui.IllustratedButton(36, 1292, 828, 130, "XUẤT KÍCH", "Battle", primary: true))
                game.StartBattle();
            ui.Enlarge(38);
            tutorial.GuideButton("prebattle-go");
            if (ui.IllustratedButton(270, 1432, 360, 62, "Cách bắt quái", "Interface/Cats/InfoIcon", normalSpriteKey: "blue"))
                game.help = PopupScreens.HelpTopic.Capture;
            ui.Enlarge(23);
        }        // Vẽ xe pháo đài trong UI theo đúng kích thước khi ghép trong trận (BattleView.Fortress, đơn vị thế giới),
        // thu nhỏ theo scale; (cx, groundY) là tâm ngang và mặt đất. Mỗi tầng có pháo và mèo vận hành.
        void FortressPortrait(float cx, float groundY, float scale)
        {
            int floors = game.profile.FloorCount;
            void Piece(string key,
                float worldY,
                float w,
                float h) => ui.Art(cx - w * scale / 2,
                groundY - (worldY + h / 2) * scale,
                w * scale,
                h * scale,
                key);
            for (int i = 0; i < floors; i++)
                Piece("fortress-floor", 94 + i * 80, 272, 101);
            Piece("fortress-chassis", 35, 320, 73);
            Piece("fortress-roof", floors * 80 + 88, 274, 82);
            for (int i = 0; i < floors; i++)
            {
                var f = game.profile.floors[i];
                float centerY = groundY - (94 + i * 80) * scale;
                // Mèo vận hành dáng nằm, kèm áo và mũ, cùng vị trí như BattleView.ActorView (vai "tower").
                void Worn(string key,
                    float wx,
                    float wy,
                    float w) => ui.Art(cx + (wx - w / 2) * scale,
                    centerY - (wy + w / 2) * scale,
                    w * scale,
                    w * scale,
                    key);
                if (!string.IsNullOrEmpty(f.cat))
                {
                    Worn(f.cat, -63, 8, 74);
                    Worn("uniform-" + i % 10, -61, -4, 44);
                    Worn("hat-" + i % 10, -52, 31, 40);
                }

                ui.Art(cx + (20 - 75) * scale, centerY - 50 * scale, 150 * scale, 94 * scale, game.db.Weapon(f.turret).asset);
                if (HotSpot(cx - 136 * scale, centerY - 40 * scale, 272 * scale, 80 * scale))
                    EditFormation("op-" + i);
            }
        }

        // Vùng chạm trong suốt đặt lên trên hình.
        bool HotSpot(float x, float y, float w, float h)
        {
            bool clicked = ui.Button(x, y, w, h, "");
            if (!ui.dispatchOnly && ui.lastButton != null)
            {
                ui.lastButton.image.color = Color.clear;
                ui.lastButton.text.text = "";
            }

            return clicked;
        }

        void EditFormation(string slot)
        {
            barracksUi.teamSlot = slot;
            game.modal = ModalId.None;
            game.page = PageId.Barracks;
            game.tab = TabId.Squad;
            popupUi.backToPrebattle = true;
        }

        // ================= MVP sau trận =================
        void ResultMvp(float x, float y, float w = 310)
        {
            var rows = game.battle.units.Where(u => u.weapon != null
                && game.battle.damageBy.ContainsKey(u.weapon)).Select(u => (unit: u, damage: game.battle.damageBy[u.weapon])).OrderByDescending(r => r.damage).Take(3).ToList();
            ui.Surface(x, y, w, 188, Color.white, catsFrame: "Ink");
            ui.Text(x + 16, y + 6, w - 30, "MVP · SÁT THƯƠNG", ui.subtitle, 38, size: 26);
            if (rows.Count == 0)
            {
                ui.Text(x + 16, y + 60, w - 30, "Chưa gây sát thương.", ui.small, 30);
                return;
            }

            float max = Mathf.Max(1, rows[0].damage);
            for (int k = 0; k < rows.Count; k++)
            {
                var u = rows[k].unit;
                float ry = y + 46 + k * 46;
                // Số sát thương đếm lên và thanh dài dần, lần lượt từng dòng.
                float shown = ui.RollingFrom("mvp" + k, game.battle, rows[k].damage, .35f + k * .18f, .8f);
                ui.Art(x + 12, ry, 36, 36, UnitIcon(u));
                ui.Text(x + 56, ry - 4, w - 176, UnitName(u), ui.small, 32, size: 22);
                ui.Text(x + w - 118, ry - 4, 104, CatTanksGame.N(shown), ui.small, 32, align: TextAnchor.UpperRight);
                ui.Bar(x + 56, ry + 28, w - 70, 10, shown / max, k == 0 ? ui.gold : ui.cyan);
            }
        }

        string UnitIcon(Actor u) => u.role == UnitRole.Tower
            || u.role == UnitRole.Aux
            ? u.weapon.id
            : string.IsNullOrEmpty(u.asset)
            ? "cat-0"
            : u.asset;
        string UnitName(Actor u)
        {
            if (u.role == UnitRole.Companion)
                return game.db.Monster(u.asset).name;
            if (u.role == UnitRole.Infantry)
                return game.db.Cat(u.asset).name;
            return u.weapon.name;
        }

        // MÀN DỌC: hình + MVP ở trên, ba chỉ số một hàng, phần thưởng, hai nút lớn xếp chồng ở đáy.
        internal void Result()
        {
            bool won = game.battle.state == BattleState.Won;
            object epoch = game.battle;
            float left = Mathf.Clamp01(game.battle.hp / game.battle.maxHp);
            // Sao theo máu pháo đài còn lại (Battle.Stars). Ải chiến dịch lưu kỷ lục sao và trả kim cương cho sao mới.
            int stars = game.battle.Stars;
            ui.PopupFrame(20, 330, 860, 1000, won ? "Chiến thắng!" : "Thất bại", false);
            ui.Art(40, 384, 300, 218, won ? "Screens/victory" : "Screens/defeat");
            ui.PopIn(0, epoch, .5f, .45f);
            if (won)
                ui.Bob(4, 2.2f);
            if (!ui.dispatchOnly && resultShown != game.battle)
            {
                resultShown = game.battle;
                if (won)
                    ui.Confetti(new Vector2(450, 430), 64, 1000);
            }

            if (won)
                for (int i = 0; i < 3; i++)
                {
                    ui.Art(40 + i * 66, 336, 62, 62, "Interface/Cats/CatDetailStar");
                    if (!ui.dispatchOnly)
                        ui.lastWidget.image.color = i < stars ? Color.white : new Color(.2f, .16f, .4f, .85f);
                    ui.PopIn(.35f + i * .2f, epoch, 0, .4f);
                }

            ui.Text(356,
                384,
                490,
                !won
                ? "Pháo đài cần tiếp viện…"
                : game.battle.starsGained > 0
                ? $"Kỷ lục mới: {stars} sao · còn {left:0%} máu"
                : stars < 3 && !game.battle.classic && !game.battle.arena && !game.battle.tower
                ? $"Còn {left:0%} máu · giữ từ {(stars == 2 ? 70 : 35)}% để thêm sao"
                : $"Pháo đài trụ vững · còn {left:0%} máu",
                ui.subtitle,
                40,
                size: 25);
            ResultMvp(356, 426, 488);
            ResultStat(0, "Interface/Cats/Sword", CatTanksGame.N(game.battle.kills), "quái bị hạ");
            ResultStat(1, BattleIcon("IconClock", "Interface/Cats/Speed"), CatTanksGame.N(game.battle.time) + " giây", "thời gian");
            ResultStat(2, "item-beastCage", CatTanksGame.N(game.battle.caught.Count), "quái bắt được");
            // Ải trùm trả tới 12 loại thưởng: lưới 4 cột × 3 hàng để không món nào bị ẩn.
            ui.Surface(36, 726, 828, 270, Color.white, catsFrame: "Roster");
            ui.Text(58, 734, 300, "PHẦN THƯỞNG", ui.small, 32);
            var rewards = (game.receipt ?? new Dictionary<string, int>()).Where(v => v.Value > 0).Take(12).ToList();
            if (rewards.Count == 0)
                ui.Text(58, 786, 780, won && game.battle.classic
                    ? "Đã nhận thưởng Thử thách trăng hôm nay."
                    : "Không có phần thưởng lần này.", ui.label, 36);
            for (int i = 0; i < rewards.Count; i++)
            {
                float x = 52 + i % 4 * 201, y = 776 + i / 4 * 70;
                string icon = StudioCanvas.RewardIcon(rewards[i].Key);
                // Từng món bật ra lần lượt, con số đếm lên từ 0.
                float delay = .7f + i * .1f;
                if (icon != null)
                {
                    ui.Art(x, y + 2, 48, 48, icon);
                    ui.PopIn(delay, epoch);
                }

                int amount = Mathf.RoundToInt(ui.RollingFrom("reward" + i, epoch, rewards[i].Value, delay, .6f));
                ui.Text(x + 54, y - 6, 142, "+" + StudioCanvas.CompactNumber(amount), ui.subtitle, 38, size: 27);
                ui.PopIn(delay, epoch);
                ui.Text(x + 54, y + 30, 142, CatTanksGame.Currency(rewards[i].Key), ui.small, 30, size: 22);
                ui.PopIn(delay, epoch);
            }

            string unlockedLine = unlocks.UnlockedSummary();
            if (unlockedLine != null)
                ui.Text(36, 1006, 828, unlockedLine, ui.subtitle, 44, richText: true, align: TextAnchor.MiddleCenter, size: 24);
            if (ui.Button(36, 1060, 828, 130, game.battle.tower
                ? won ? "TẦNG TIẾP THEO" : "THỬ LẠI"
                : won
                && !game.battle.classic
                && !game.battle.arena
                && game.profile.selected < game.db.stages.Count
                ? "ẢI TIẾP THEO"
                : "THỬ LẠI", true, true))
            {
                bool classic = game.battle.classic, arena = game.battle.arena, tower = game.battle.tower;
                if (game.battle.state == BattleState.Won && !classic && !arena && !tower && game.profile.selected < game.db.stages.Count)
                    game.profile.selected++;
                game.StartBattle(classic, arena, tower);
            }

            ui.Enlarge(36);
            if (ui.Button(36, 1206, 828, 96, game.battle.arena ? "VỀ ĐẤU TRƯỜNG" : "VỀ MÀN CHÍNH", normalSpriteKey: "blue"))
                popupUi.ReturnFromBattle();
            ui.Enlarge(26);
            tutorial.GuideButton("result-home");
        }

        Battle resultShown;
        void ResultStat(int i, string icon, string value, string caption)
        {
            float x = 36 + i * 280;
            ui.Surface(x, 618, 268, 96, Color.white, catsFrame: "Ink");
            ui.PopIn(.15f + i * .1f, game.battle, .6f);
            ui.Art(x + 14, 640, 52, 52, icon);
            ui.Text(x + 76, 622, 186, value, ui.subtitle, 38, size: 28);
            ui.Text(x + 76, 662, 186, caption, ui.small, 32, size: 22);
        }
    }
}
