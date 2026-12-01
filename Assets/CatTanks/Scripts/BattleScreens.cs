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
        static readonly float[] NodeX =
        {
            190,
            360,
            530,
            700,
            830
        }, NodeY =
        {
            600,
            440,
            600,
            440,
            240
        }, NodeW =
        {
            150,
            150,
            150,
            150,
            170
        }, NodeH =
        {
            110,
            110,
            110,
            110,
            130
        };
        // ================= Bản đồ chiến dịch =================
        internal void MapPopup()
        {
            int chapters = Mathf.CeilToInt(game.db.stages.Count / (float)StagesPerChapter);
            if (mapChapter < 0 || mapChapter >= chapters)
                mapChapter = Mathf.Clamp((game.profile.selected - 1) / StagesPerChapter, 0, chapters - 1);
            if (mapPick < 0 || mapPick >= game.db.stages.Count)
                mapPick = game.profile.selected - 1;
            ui.PopupFrame(130, 80, 1340, 760, "Bản đồ chiến dịch", true);
            // Nhiều chương: mỗi lần hiện 4 tab, ‹ › lật sang nhóm 4 chương kế.
            int tabBase = mapChapter / 4 * 4;
            if (ui.IllustratedButton(166,
                128,
                40,
                52,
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
                if (ui.TabButton(214 + k * 206, 128, 196, 52, "CHƯƠNG " + (c + 1), mapChapter == c, open ? null : "Lock"))
                {
                    mapChapter = c;
                    mapPick = c * StagesPerChapter;
                }
            }

            if (ui.IllustratedButton(1040,
                128,
                40,
                52,
                "›",
                "UiNext",
                tabBase + 4 < chapters,
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
            {
                mapChapter = tabBase + 4;
                mapPick = mapChapter * StagesPerChapter;
            }

            ui.Text(1110, 140, 330, $"{game.profile.highestCleared} / {game.db.stages.Count} ải đã qua", ui.small, 30, align: TextAnchor.UpperRight);
            // Đường đi các ải trong chương: chấm nối giữa các nút, ải trùm lớn ở cuối.
            ui.Surface(160, 196, 862, 616, Color.white, catsFrame: "Roster");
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
            ui.Surface(1038, 196, 402, 616, Color.white, catsFrame: "Detail");
            ui.Art(1056, 212, 366, 212, HubScreens.StagePreview(pick));
            ui.Text(1058, 432, 362, pick.name, ui.title, 52, size: 34);
            ui.Text(1058, 484, 362, $"ẢI {pick.index:00}" + (pick.boss
                ? "  ·  TRẬN TRÙM"
                : "") + "  ·  " + (mapPick < game.profile.highestCleared
                ? "ĐÃ QUA"
                : pickOpen
                ? "ĐANG MỞ"
                : "CHƯA MỞ"), ui.subtitle, 36);
            ui.Text(1058,
                524,
                362, $"Lực chiến đề nghị {CatTanksGame.N(pick.recommendedPower)}\nĐội bạn {CatTanksGame.N(power)} · " + (power >= pick.recommendedPower
                ? "Sẵn sàng"
                : "Nên nâng cấp"), ui.small, 56);
            var firstClear = new List<string>();
            if (!string.IsNullOrEmpty(pick.gearReward))
                firstClear.Add("trang bị");
            if (!string.IsNullOrEmpty(pick.moduleReward))
                firstClear.Add("chim " + game.db.Weapon(pick.moduleReward).name);
            ui.Text(1058, 586, 362, firstClear.Count > 0
                ? "Thưởng lần đầu: " + string.Join(", ", firstClear)
                : "Thưởng: xu, XP mèo, bụi", ui.small, 56);
            if (ui.Button(1056, 656, 366, 60, "CHỌN ẢI NÀY", pickOpen, normalSpriteKey: "blue"))
            {
                game.modal = ModalId.None;
                hubUi.SelectStage(mapPick + 1);
            }

            ui.Enlarge(22);
            if (ui.IllustratedButton(1056, 726, 366, 76, "XUẤT KÍCH", "Battle", pickOpen, true))
            {
                hubUi.SelectStage(mapPick + 1);
                game.modal = ModalId.Prebattle;
            }

            ui.Enlarge(28);
        }

        // ================= Chuẩn bị xuất kích =================
        internal void Prebattle()
        {
            var s = game.db.stages[game.profile.selected - 1];
            float power = game.profile.Power(game.db);
            ui.PopupFrame(120, 90, 1360, 750, $"Ải {s.index:00} · {s.name}", true);
            ui.Text(150,
                138,
                1300, $"LỰC CHIẾN ĐỘI BẠN {CatTanksGame.N(power)}   ·   ĐỀ NGHỊ {CatTanksGame.N(s.recommendedPower)}   ·   " + (power >= s.recommendedPower
                ? "SẴN SÀNG"
                : "NÊN NÂNG CẤP"), ui.subtitle, 36, align: TextAnchor.UpperCenter);
            // Đội của bạn: chiếc xe pháo đài ghép đúng như trong trận, bộ binh đứng trước xe.
            // Chạm một tầng hoặc một mèo để mở Đội hình đúng ô đó (‹ quay lại đây).
            ui.Surface(150, 184, 640, 430, Color.white, catsFrame: "Roster");
            ui.Text(168, 194, 600, "ĐỘI CỦA BẠN · chạm để chỉnh", ui.subtitle, 36);
            FortressPortrait(330, 594, Mathf.Min(1.05f, 360f / (game.profile.FloorCount * 80 + 129)));
            ui.Text(500, 238, 272, "PHÁO ĐÀI", ui.subtitle, 36);
            ui.Text(500,
                272,
                272, $"{game.profile.FloorCount}/5 tầng · HP {CatTanksGame.N(game.profile.MaxHp)}\nChạm một tầng để đổi pháo hoặc mèo vận hành.",
                ui.small,
                80);
            ui.Text(500, 462, 272, "BỘ BINH", ui.subtitle, 36);
            for (int i = 0; i < 5; i++)
            {
                float x = 500 + i * 56;
                bool open = i < game.profile.SquadCount;
                string id = game.profile.squad[i];
                if (!open)
                    ui.Art(x + 10, 540, 36, 36, "Lock");
                else
                    ui.Art(x, 526, 54, 62, string.IsNullOrEmpty(id) ? "cat-0" : id);
                if (HotSpot(x, 506, 54, 90))
                    EditFormation("inf-" + i);
            }

            // Quái sẽ gặp.
            var species = s.waves.SelectMany(w => w.types.Select(t => t.ToString())).Where(t => t != MonsterId.Boss).Distinct().Take(s.boss
                ? 7
                : 8).ToList();
            if (s.boss)
                species.Add(MonsterId.Boss);
            ui.Surface(810, 184, 640, 430, Color.white, catsFrame: "Detail");
            ui.Text(828, 194, 600, $"QUÁI SẼ GẶP · {s.waves.Count} đợt · {s.waves.Sum(w => w.count)} con", ui.subtitle, 36);
            for (int k = 0; k < species.Count; k++)
            {
                float x = 826 + k % 4 * 154, y = 236 + k / 4 * 186;
                bool boss = species[k] == MonsterId.Boss;
                ui.Surface(x, y, 146, 176, Color.white, catsFrame: boss ? "Gold" : "Tile");
                ui.Art(x + 10, y + 8, 126, 110, species[k]);
                ui.Text(x + 4, y + 122, 138, boss ? "TRÙM" : game.db.Monster(species[k]).name, ui.small, 48, align: TextAnchor.UpperCenter);
            }

            // Kỹ năng mang theo, lồng, và nút xuất kích.
            int moonCages = Mathf.Min(5,
                game.profile.Get(ResourceId.MoonCage)), beastCages = Mathf.Min(5 - moonCages,
                game.profile.Get(ResourceId.BeastCage));
            ui.Surface(150, 628, 640, 120, Color.white, catsFrame: "Ink");
            ui.Text(168, 636, 300, "KỸ NĂNG", ui.small, 26);
            for (int k = 0; k < 4; k++)
            {
                string id = game.profile.skillSlots[k];
                ui.Surface(168 + k * 84, 662, 74, 74, Color.white, catsFrame: "Tile");
                if (!string.IsNullOrEmpty(id))
                    ui.Art(174 + k * 84, 668, 62, 62, "skill-" + id);
            }

            ui.Art(530, 640, 40, 40, "item-beastCage");
            ui.Text(578, 646, 200, $"{beastCages} lồng thú", ui.label, 32);
            ui.Art(530, 690, 40, 40, "item-moonCage");
            ui.Text(578, 696, 200, $"{moonCages} lồng trăng", ui.label, 32);
            if (ui.IllustratedButton(810, 628, 640, 120, "XUẤT KÍCH", "Battle", primary: true))
                game.StartBattle();
            ui.Enlarge(36);
            tutorial.GuideButton("prebattle-go");
            ui.Text(150,
                760,
                1300, $"Bắt quái: khóa mục tiêu, còn {Battle.CaptureHealthThreshold(false):0%} HP (trùm {Battle.CaptureHealthThreshold(true):0%}) thì nó kiệt sức vài giây · ném lồng [C] / Lồng trăng [Shift+C]",
                ui.small,
                28,
                align: TextAnchor.UpperCenter);
        }

        // Vẽ xe pháo đài trong UI theo đúng kích thước khi ghép trong trận (BattleView.Fortress, đơn vị thế giới),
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
        void ResultMvp(float x, float y)
        {
            var rows = game.battle.units.Where(u => u.weapon != null
                && game.battle.damageBy.ContainsKey(u.weapon)).Select(u => (unit: u, damage: game.battle.damageBy[u.weapon])).OrderByDescending(r => r.damage).Take(3).ToList();
            ui.Surface(x, y, 310, 170, Color.white, catsFrame: "Ink");
            ui.Text(x + 16, y + 8, 280, "MVP · SÁT THƯƠNG", ui.subtitle, 34);
            if (rows.Count == 0)
            {
                ui.Text(x + 16, y + 60, 280, "Chưa gây sát thương.", ui.small, 30);
                return;
            }

            float max = Mathf.Max(1, rows[0].damage);
            for (int k = 0; k < rows.Count; k++)
            {
                var u = rows[k].unit;
                float ry = y + 46 + k * 40;
                ui.Art(x + 12, ry, 36, 36, UnitIcon(u));
                ui.Text(x + 56, ry - 2, 150, UnitName(u), ui.small, 26);
                ui.Text(x + 200, ry - 2, 96, CatTanksGame.N(rows[k].damage), ui.small, 26, align: TextAnchor.UpperRight);
                ui.Bar(x + 56, ry + 22, 240, 10, rows[k].damage / max, k == 0 ? ui.gold : ui.cyan);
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

        internal void Result()
        {
            bool won = game.battle.state == BattleState.Won;
            ui.PopupFrame(280, 160, 1040, 580, won ? "Chiến thắng!" : "Thất bại", false);
            ui.Art(326, 200, 270, 196, won ? "Screens/victory" : "Screens/defeat");
            ResultMvp(306, 406);
            ui.Text(640, 214, 650, won ? "Pháo đài trụ vững dưới trăng!" : "Pháo đài cần tiếp viện…", ui.subtitle, 40);
            ResultStat(0, "Interface/Cats/Sword", CatTanksGame.N(game.battle.kills), "quái bị hạ");
            // Thời gian dùng cùng hình đồng hồ với HUD trong trận.
            ResultStat(1, BattleIcon("IconClock", "Interface/Cats/Speed"), CatTanksGame.N(game.battle.time) + " giây", "thời gian");
            ResultStat(2, "item-beastCage", CatTanksGame.N(game.battle.caught.Count), "quái bắt được");
            ui.Surface(640, 362, 650, 180, Color.white, catsFrame: "Roster");
            ui.Text(662, 374, 300, "PHẦN THƯỞNG", ui.small, 26);
            var rewards = (game.receipt ?? new Dictionary<string, int>()).Where(v => v.Value > 0).Take(6).ToList();
            if (rewards.Count == 0)
                ui.Text(662, 420, 600, "Không có phần thưởng lần này.", ui.label, 36);
            for (int i = 0; i < rewards.Count; i++)
            {
                float x = 662 + i % 3 * 208, y = 410 + i / 3 * 62;
                string icon = StudioCanvas.RewardIcon(rewards[i].Key);
                if (icon != null)
                    ui.Art(x, y, 46, 46, icon);
                ui.Text(x + 54, y + 2, 150, "+" + CatTanksGame.N(rewards[i].Value), ui.subtitle, 30);
                ui.Text(x + 54, y + 30, 150, CatTanksGame.Currency(rewards[i].Key), ui.small, 24);
            }

            string unlockedLine = unlocks.UnlockedSummary();
            if (unlockedLine != null)
                ui.Text(640, 546, 650, unlockedLine, ui.subtitle, 36, richText: true, size: 24);
            if (ui.Button(310, 594, 430, 86, game.battle.arena ? "VỀ ĐẤU TRƯỜNG" : "VỀ MÀN CHÍNH", normalSpriteKey: "blue"))
                popupUi.ReturnFromBattle();
            ui.Enlarge(24);
            tutorial.GuideButton("result-home");
            if (ui.Button(770, 588, 520, 98, won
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

            ui.Enlarge(30);
        }

        void ResultStat(int i, string icon, string value, string caption)
        {
            float x = 640 + i * 222;
            ui.Surface(x, 256, 206, 92, Color.white, catsFrame: "Ink");
            ui.Art(x + 14, 276, 48, 48, icon);
            ui.Text(x + 72, 262, 126, value, ui.subtitle, 36);
            ui.Text(x + 72, 300, 126, caption, ui.small, 26);
        }
    }
}
