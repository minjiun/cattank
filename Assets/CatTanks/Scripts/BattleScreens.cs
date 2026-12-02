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
        int mapChapter = -1, mapPick = -1;
        static readonly float[] NodeX = { 62, 226, 390, 554, 676 }, NodeY = { 724, 580, 724, 580, 400 }, NodeW = { 150, 150, 150, 150, 170 }, NodeH = { 110, 110, 110, 110, 130 };
        // ================= Bản đồ chiến dịch (MÀN DỌC) =================
        // Trên: tab chương. Giữa: đường đi 5 ải. Dưới: chi tiết ải và hai nút lớn.
        internal void MapPopup()
        {
            int chapters = Mathf.CeilToInt(game.db.stages.Count / (float)StagesPerChapter);
            if (mapChapter < 0 || mapChapter >= chapters)
                mapChapter = Mathf.Clamp((game.profile.selected - 1) / StagesPerChapter, 0, chapters - 1);
            if (mapPick < 0 || mapPick >= game.db.stages.Count)
                mapPick = game.profile.selected - 1;
            ui.PopupFrame(20, 200, 860, 1210, "Bản đồ chiến dịch", true);
            int tabBase = mapChapter / 4 * 4;
            if (ui.IllustratedButton(36,
                252,
                46,
                58,
                "‹",
                "UiBack",
                tabBase > 0,
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
            {
                mapChapter = tabBase - 4;
                mapPick = mapChapter * StagesPerChapter;
            }

            for (int k = 0; k < 4 && tabBase + k < chapters; k++)
            {
                int c = tabBase + k;
                bool open = c * StagesPerChapter <= game.profile.highestCleared;
                if (ui.TabButton(90 + k * 182, 252, 174, 58, "CHƯƠNG " + (c + 1), mapChapter == c, open ? null : "Lock"))
                {
                    mapChapter = c;
                    mapPick = c * StagesPerChapter;
                }
            }

            if (ui.IllustratedButton(818,
                252,
                46,
                58,
                "›",
                "UiNext",
                tabBase + 4 < chapters,
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
            {
                mapChapter = tabBase + 4;
                mapPick = mapChapter * StagesPerChapter;
            }

            ui.Text(36, 318, 828, $"{game.profile.highestCleared} / {game.db.stages.Count} ải đã qua", ui.small, 30, align: TextAnchor.UpperRight);
            ui.Surface(36, 352, 828, 560, Color.white, catsFrame: "Roster");
            int first = mapChapter * StagesPerChapter;
            for (int k = 0; k + 1 < StagesPerChapter && first + k + 1 < game.db.stages.Count; k++)
            {
                Vector2 a = new Vector2(NodeX[k] + NodeW[k] / 2,
                    NodeY[k] + NodeH[k] / 2), b = new Vector2(NodeX[k + 1] + NodeW[k + 1] / 2,
                    NodeY[k + 1] + NodeH[k + 1] / 2);
                for (int d = 1; d < 8; d++)
                {
                    var p = Vector2.Lerp(a, b, d / 8f);
                    ui.Surface(p.x - 8, p.y - 8, 16, 16, Color.white, catsFrame: first + k < game.profile.highestCleared ? "Gold" : "Ink");
                }
            }

            for (int k = 0; k < StagesPerChapter && first + k < game.db.stages.Count; k++)
            {
                int i = first + k;
                var stage = game.db.stages[i];
                bool unlocked = i <= game.profile.highestCleared;
                string badge = !unlocked ? "Lock" : i < game.profile.highestCleared ? "Check" : stage.boss ? "Skull" : null;
                if (ui.IllustratedButton(NodeX[k],
                    NodeY[k],
                    NodeW[k],
                    NodeH[k], $"{stage.index:00}",
                    HubScreens.StagePreview(stage),
                    unlocked,
                    false,
                    StudioButtonLayout.Content.Stage,
                    badge,
                    mapPick == i))
                    mapPick = i;
                ui.Text(NodeX[k] + 6, NodeY[k] + 4, NodeW[k] - 40, stage.name, ui.small, 44, size: 16);
            }

            // Chi tiết ải đang chọn.
            var pick = game.db.stages[mapPick];
            bool pickOpen = mapPick <= game.profile.highestCleared;
            float power = game.profile.Power(game.db);
            ui.Surface(36, 926, 828, 468, Color.white, catsFrame: "Detail");
            ui.Art(52, 942, 360, 208, HubScreens.StagePreview(pick));
            ui.Text(428, 940, 420, pick.name, ui.title, 52, size: 34);
            ui.Text(428, 994, 420, $"ẢI {pick.index:00}" + (pick.boss
                ? "  ·  TRẬN TRÙM"
                : "") + "  ·  " + (mapPick < game.profile.highestCleared
                ? "ĐÃ QUA"
                : pickOpen
                ? "ĐANG MỞ"
                : "CHƯA MỞ"), ui.subtitle, 36, size: 22);
            ui.Text(428,
                1036,
                420, $"Lực chiến đề nghị {CatTanksGame.N(pick.recommendedPower)}\nĐội bạn {CatTanksGame.N(power)} · " + (power >= pick.recommendedPower
                ? "Sẵn sàng"
                : "Nên nâng cấp"), ui.small, 56);
            var firstClear = new List<string>();
            if (!string.IsNullOrEmpty(pick.gearReward))
                firstClear.Add("trang bị");
            if (!string.IsNullOrEmpty(pick.moduleReward))
                firstClear.Add("chim " + game.db.Weapon(pick.moduleReward).name);
            ui.Text(428, 1098, 420, firstClear.Count > 0
                ? "Thưởng lần đầu: " + string.Join(", ", firstClear)
                : "Thưởng: xu, XP mèo, bụi", ui.small, 52);
            if (ui.Button(52, 1166, 796, 70, "CHỌN ẢI NÀY", pickOpen, normalSpriteKey: "blue"))
            {
                game.modal = ModalId.None;
                hubUi.SelectStage(mapPick + 1);
            }

            ui.Enlarge(24);
            if (ui.IllustratedButton(52, 1248, 796, 130, "XUẤT KÍCH", "Battle", pickOpen, true))
            {
                hubUi.SelectStage(mapPick + 1);
                game.modal = ModalId.Prebattle;
            }

            ui.Enlarge(34);
        }

        // ================= Chuẩn bị xuất kích (MÀN DỌC) =================
        // Xếp dọc: đội của bạn → quái sẽ gặp → kỹ năng và lồng → nút XUẤT KÍCH ở đáy, vừa ngón cái.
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
                430, $"{game.profile.FloorCount}/5 tầng · HP {CatTanksGame.N(game.profile.MaxHp)}\nChạm một tầng để đổi pháo hoặc mèo vận hành.",
                ui.small,
                80);
            ui.Text(420, 452, 430, "BỘ BINH", ui.subtitle, 36);
            for (int i = 0; i < 5; i++)
            {
                float x = 420 + i * 86;
                bool open = i < game.profile.SquadCount;
                string id = game.profile.squad[i];
                if (!open)
                    ui.Art(x + 18, 530, 44, 44, "Lock");
                else
                    ui.Art(x, 506, 78, 90, string.IsNullOrEmpty(id) ? "cat-0" : id);
                if (HotSpot(x, 496, 78, 120))
                    EditFormation("inf-" + i);
            }

            var species = s.waves.SelectMany(w => w.types.Select(t => t.ToString())).Where(t => t != MonsterId.Boss).Distinct().Take(s.boss
                ? 7
                : 8).ToList();
            if (s.boss)
                species.Add(MonsterId.Boss);
            ui.Surface(36, 668, 828, 470, Color.white, catsFrame: "Detail");
            ui.Text(54, 678, 790, $"QUÁI SẼ GẶP · {s.waves.Count} đợt · {s.waves.Sum(w => w.count)} con", ui.subtitle, 36);
            for (int k = 0; k < species.Count; k++)
            {
                float x = 52 + k % 4 * 200, y = 722 + k / 4 * 206;
                bool boss = species[k] == MonsterId.Boss;
                ui.Surface(x, y, 192, 196, Color.white, catsFrame: boss ? "Gold" : "Tile");
                ui.Art(x + 21, y + 8, 150, 124, species[k]);
                ui.Text(x + 4, y + 138, 184, boss ? "TRÙM" : game.db.Monster(species[k]).name, ui.small, 52, align: TextAnchor.UpperCenter);
            }

            int moonCages = Mathf.Min(5,
                game.profile.Get(ResourceId.MoonCage)), beastCages = Mathf.Min(5 - moonCages,
                game.profile.Get(ResourceId.BeastCage));
            ui.Surface(36, 1150, 828, 128, Color.white, catsFrame: "Ink");
            ui.Text(54, 1156, 300, "KỸ NĂNG", ui.small, 26);
            for (int k = 0; k < 4; k++)
            {
                string id = game.profile.skillSlots[k];
                ui.Surface(54 + k * 92, 1184, 82, 82, Color.white, catsFrame: "Tile");
                if (!string.IsNullOrEmpty(id))
                    ui.Art(61 + k * 92, 1191, 68, 68, "skill-" + id);
            }

            ui.Art(470, 1162, 46, 46, "item-beastCage");
            ui.Text(526, 1168, 320, $"{beastCages} lồng thú", ui.subtitle, 36);
            ui.Art(470, 1220, 46, 46, "item-moonCage");
            ui.Text(526, 1226, 320, $"{moonCages} lồng trăng", ui.subtitle, 36);
            if (ui.IllustratedButton(36, 1292, 828, 130, "XUẤT KÍCH", "Battle", primary: true))
                game.StartBattle();
            ui.Enlarge(38);
            tutorial.GuideButton("prebattle-go");
            ui.Text(36,
                1434,
                828, $"Bắt quái: khóa mục tiêu, còn {Battle.CaptureHealthThreshold(false):0%} HP (trùm {Battle.CaptureHealthThreshold(true):0%}) thì nó kiệt sức vài giây, lúc đó ném lồng.",
                ui.small,
                60,
                align: TextAnchor.UpperCenter);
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
            ui.Surface(x, y, w, 170, Color.white, catsFrame: "Ink");
            ui.Text(x + 16, y + 8, w - 30, "MVP · SÁT THƯƠNG", ui.subtitle, 34);
            if (rows.Count == 0)
            {
                ui.Text(x + 16, y + 60, w - 30, "Chưa gây sát thương.", ui.small, 30);
                return;
            }

            float max = Mathf.Max(1, rows[0].damage);
            for (int k = 0; k < rows.Count; k++)
            {
                var u = rows[k].unit;
                float ry = y + 46 + k * 40;
                ui.Art(x + 12, ry, 36, 36, UnitIcon(u));
                ui.Text(x + 56, ry - 2, w - 170, UnitName(u), ui.small, 26);
                ui.Text(x + w - 110, ry - 2, 96, CatTanksGame.N(rows[k].damage), ui.small, 26, align: TextAnchor.UpperRight);
                ui.Bar(x + 56, ry + 22, w - 70, 10, rows[k].damage / max, k == 0 ? ui.gold : ui.cyan);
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
                return u.index < game.profile.squad.Length
                    && !string.IsNullOrEmpty(game.profile.squad[u.index])
                    ? game.db.Cat(u.asset).name
                    : "Dân quân";
            return u.weapon.name;
        }

        // MÀN DỌC: hình + MVP ở trên, ba chỉ số một hàng, phần thưởng, hai nút lớn xếp chồng ở đáy.
        internal void Result()
        {
            bool won = game.battle.state == BattleState.Won;
            ui.PopupFrame(20, 330, 860, 930, won ? "Chiến thắng!" : "Thất bại", false);
            ui.Art(40, 384, 300, 218, won ? "Screens/victory" : "Screens/defeat");
            ui.Text(356, 384, 490, won ? "Pháo đài trụ vững dưới trăng!" : "Pháo đài cần tiếp viện…", ui.subtitle, 40);
            ResultMvp(356, 430, 488);
            ResultStat(0, "Interface/Cats/Sword", CatTanksGame.N(game.battle.kills), "quái bị hạ");
            ResultStat(1, BattleIcon("IconClock", "Interface/Cats/Speed"), CatTanksGame.N(game.battle.time) + " giây", "thời gian");
            ResultStat(2, "item-beastCage", CatTanksGame.N(game.battle.caught.Count), "quái bắt được");
            ui.Surface(36, 726, 828, 200, Color.white, catsFrame: "Roster");
            ui.Text(58, 738, 300, "PHẦN THƯỞNG", ui.small, 26);
            var rewards = (game.receipt ?? new Dictionary<string, int>()).Where(v => v.Value > 0).Take(6).ToList();
            if (rewards.Count == 0)
                ui.Text(58, 786, 780, "Không có phần thưởng lần này.", ui.label, 36);
            for (int i = 0; i < rewards.Count; i++)
            {
                float x = 58 + i % 3 * 268, y = 776 + i / 3 * 68;
                string icon = StudioCanvas.RewardIcon(rewards[i].Key);
                if (icon != null)
                    ui.Art(x, y, 52, 52, icon);
                ui.Text(x + 60, y + 2, 200, "+" + CatTanksGame.N(rewards[i].Value), ui.subtitle, 30);
                ui.Text(x + 60, y + 30, 200, CatTanksGame.Currency(rewards[i].Key), ui.small, 24);
            }

            string unlockedLine = unlocks.UnlockedSummary();
            if (unlockedLine != null)
                ui.Text(36, 936, 828, unlockedLine, ui.subtitle, 44, richText: true, align: TextAnchor.MiddleCenter, size: 24);
            if (ui.Button(36, 990, 828, 130, won
                && !game.battle.classic
                && !game.battle.arena
                && game.profile.selected < game.db.stages.Count
                ? "ẢI TIẾP THEO"
                : "THỬ LẠI", true, true))
            {
                bool classic = game.battle.classic, arena = game.battle.arena;
                if (game.battle.state == BattleState.Won && !classic && !arena && game.profile.selected < game.db.stages.Count)
                    game.profile.selected++;
                game.StartBattle(classic, arena);
            }

            ui.Enlarge(36);
            if (ui.Button(36, 1136, 828, 96, game.battle.arena ? "VỀ ĐẤU TRƯỜNG" : "VỀ MÀN CHÍNH", normalSpriteKey: "blue"))
                popupUi.ReturnFromBattle();
            ui.Enlarge(26);
            tutorial.GuideButton("result-home");
        }

        void ResultStat(int i, string icon, string value, string caption)
        {
            float x = 36 + i * 280;
            ui.Surface(x, 618, 268, 96, Color.white, catsFrame: "Ink");
            ui.Art(x + 14, 640, 52, 52, icon);
            ui.Text(x + 76, 626, 186, value, ui.subtitle, 36);
            ui.Text(x + 76, 664, 186, caption, ui.small, 26);
        }
    }
}
