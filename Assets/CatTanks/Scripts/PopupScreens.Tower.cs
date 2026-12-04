using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    // Cửa sổ Tháp Hắc Nguyệt (luật ở Tower.cs): tầng sắp leo, lời nguyền, quái sẽ gặp, thưởng lần đầu.
    public sealed partial class PopupScreens
    {
        internal const string TowerModal = "tower";

        internal void TowerPopup()
        {
            bool open = Tower.Unlocked(game.profile, game.db);
            int floor = game.profile.towerFloor + 1;
            var stage = Tower.Floor(game.db, floor);
            var curse = Tower.CurseOf(floor);
            ui.PopupFrame(30, 250, 840, 1100, "Tháp Hắc Nguyệt", true);
            if (ui.HasArt("Interface/Tower/Banner"))
                ui.Art(56, 296, 788, 286, "Interface/Tower/Banner");
            else
            {
                ui.Surface(56, 296, 788, 286, Color.white, catsFrame: "Ink");
                ui.Art(96, 326, 300, 226, MonsterId.Boss);
            }

            ui.Text(424, 316, 392, "TẦNG " + floor, ui.title, 90, align: TextAnchor.MiddleRight, size: 58);
            ui.Text(424, 410, 392, game.profile.towerFloor > 0 ? $"Đã qua {game.profile.towerFloor} tầng" : "Chưa qua tầng nào", ui.subtitle, 40, align: TextAnchor.MiddleRight, size: 26);
            ui.Text(424, 452, 392, $"Quái mạnh gấp {Mathf.Pow(Tower.Growth, floor):0.00} lần ải {game.db.stages.Count}", ui.small, 36, align: TextAnchor.MiddleRight, size: 23);

            ui.Surface(56, 594, 788, 100, Color.white, catsFrame: "Ink");
            ui.Text(76, 600, 748, (Tower.BossFloor(floor) ? "TẦNG TRÙM · " + BossRoster.Def(game.db, stage).name : "LỜI NGUYỀN · " + curse.name), ui.subtitle, 44, size: 28);
            if (!ui.dispatchOnly)
                ui.lastWidget.text.color = StudioCanvas.C(Tower.BossFloor(floor) ? "#ffd25e" : "#ff9d8a");
            ui.Text(76, 644, 748, Tower.BossFloor(floor) ? BossRoster.Def(game.db, stage).description ?? curse.text : curse.text, ui.small, 40, size: 24);

            // Ba đợt của tầng: chủ đề và con quái tiêu biểu, như màn Chuẩn bị xuất kích.
            var bursts = stage.waves[0].bursts ?? new List<Burst>();
            ui.Surface(56, 706, 788, 150, Color.white, catsFrame: "Detail");
            ui.Text(76, 712, 748, $"QUÁI SẼ GẶP · {stage.waves.Sum(w => w.count)} con", ui.small, 34);
            int chips = Mathf.Min(3, bursts.Count);
            for (int k = 0; k < chips; k++)
            {
                var b = bursts[k];
                float w = (764 - (chips - 1) * 8f) / chips, x = 68 + k * (w + 8);
                bool boss = b.theme == BattleTheme.Boss;
                string face = boss || b.types == null || b.types.Count == 0 ? BossRoster.Art(game.db, stage) : b.types[b.types.Count - 1];
                ui.Surface(x, 752, w, 92, Color.white, catsFrame: boss ? "Gold" : "Ink");
                ui.Art(x + 6, 760, 76, 76, face);
                ui.Text(x + 86, 756, w - 92, $"{k + 1} · {BattleTheme.Name(b.theme)}", ui.subtitle, 40, align: TextAnchor.MiddleLeft, size: 23);
                ui.Text(x + 86, 796, w - 92, b.count + " con", ui.small, 40, align: TextAnchor.MiddleLeft, size: 22);
            }

            ui.Surface(56, 868, 788, 170, Color.white, catsFrame: "Roster");
            ui.Text(76, 874, 748, "THƯỞNG QUA TẦNG (MỘT LẦN)", ui.small, 34);
            var rewards = stage.firstClearRewards.Where(r => r.Value > 0).Take(6).ToList();
            for (int i = 0; i < rewards.Count; i++)
            {
                float x = 72 + i % 3 * 256, y = 914 + i / 3 * 58;
                string icon = StudioCanvas.RewardIcon(rewards[i].Key);
                if (icon != null)
                    ui.Art(x, y, 46, 46, icon);
                ui.Text(x + 54, y, 196, "+" + StudioCanvas.CompactNumber(rewards[i].Value) + " " + CatTanksGame.Currency(rewards[i].Key), ui.small, 46, align: TextAnchor.MiddleLeft, size: 23);
            }

            if (ui.Button(56, 1054, 788, 130, open ? "LEO TẦNG " + floor : $"VƯỢT ẢI {game.db.stages.Count} ĐỂ MỞ", open, true))
                game.StartBattle(tower: true);
            ui.Enlarge(36);
            ui.Text(56,
                1196,
                788,
                open
                ? "Trong tháp vẫn chọn thẻ cường hoá và bắt quái như chiến dịch.\nThua không mất gì — nâng đội rồi leo tiếp."
                : $"Tháp mở khi bạn qua ải {game.db.stages.Count}. Bạn đang ở ải {Mathf.Min(game.db.stages.Count, game.profile.highestCleared + 1)}.",
                ui.small,
                110,
                align: TextAnchor.UpperCenter,
                size: 23);
        }
    }
}
