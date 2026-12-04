using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace CatTanks
{
    public sealed partial class BattleScreens : GamePart
    {
        // Thẻ cường hoá giữa các đợt quái (luật ở Battle.Cards). Ảnh riêng nằm ở Resources/Art/Interface/Cards:
        // <id>.png là hình của thẻ, Frame-common / Frame-rare / Frame-epic là khung. Thiếu ảnh nào thì dùng icon và khung có sẵn.
        // View của màn chọn thẻ chưa có trong prefab: tạo lúc chạy (HubScreens.IsRuntimeView).
        internal const string CardsView = "cards";
        const string CardArt = "Interface/Cards/";
        string CardIcon(BattleCard card) => ui.HasArt(CardArt + card.id) ? CardArt + card.id : card.icon;
        static string TierName(string tier) => tier == CardTier.Epic ? "HUYỀN THOẠI" : tier == CardTier.Rare ? "HIẾM" : "THƯỜNG";
        static Color TierColor(string tier) => StudioCanvas.C(tier == CardTier.Epic ? "#ffd25e" : tier == CardTier.Rare ? "#c9a2ff" : "#9fe0ff");
        static string TierFallbackFrame(string tier) => tier == CardTier.Epic ? "SkillGold" : tier == CardTier.Rare ? "SkillViolet" : "SkillBlue";

        // Góc phải trên của chiến trường: đang ở đợt mấy và các thẻ đã chọn trong trận.
        void HudPhaseAndCards()
        {
            var battle = game.battle;
            if (battle.classic)
                return;
            string theme = battle.BurstAt(battle.Phase - 1)?.theme;
            ui.Text(430,
                178,
                454, $"ĐỢT {battle.Phase}/{battle.PhaseCount}" + (string.IsNullOrEmpty(theme) ? "" : " · " + BattleTheme.Name(theme)),
                ui.subtitle,
                40,
                align: TextAnchor.UpperRight,
                size: 26);
            ui.PunchOnChange(battle.Phase, .3f);
            for (int i = 0; i < battle.picked.Count; i++)
            {
                float x = 884 - (i + 1) * 62;
                CardFrame(x, 222, 56, 56, battle.picked[i].tier, true);
                ui.Art(x + 6, 228, 44, 44, CardIcon(battle.picked[i]));
                ui.PopIn(0, null, .4f, .35f);
            }
        }

        // Khung thẻ theo độ hiếm. small: ô nhỏ trên HUD, chỉ dùng khung 9 lát có sẵn.
        void CardFrame(float x, float y, float w, float h, string tier, bool small)
        {
            if (ui.dispatchOnly)
                return;
            var item = ui.GetWidget("image", x, y, w, h);
            var art = small ? null : ui.ResourceArt(CardArt + "Frame-" + tier);
            if (art)
            {
                item.image.sprite = art;
                item.image.overrideSprite = null;
                item.image.type = Image.Type.Simple;
                item.image.preserveAspect = false;
            }
            else
            {
                var frame = BattleSprite(TierFallbackFrame(tier));
                StudioNineSlice.Apply(item.image, frame ? frame : ui.CatsFrame("Violet"), 18);
            }

            item.image.color = Color.white;
            item.image.raycastTarget = false;
        }

        // Trận đang dừng: ba thẻ xếp ngang, chạm một thẻ để nhận và đánh tiếp. Không có nút bỏ qua.
        internal void CardPopup()
        {
            var battle = game.battle;
            // Mỗi lượt chọn là một "epoch" riêng để ba thẻ bật ra lại ở lượt sau.
            object epoch = battle.GetHashCode() * 4 + battle.picked.Count;
            ui.Text(0, 318, 900, "CHỌN CƯỜNG HOÁ", ui.title, 76, align: TextAnchor.MiddleCenter);
            // Đợt sắp tới: chủ đề, con quái tiêu biểu và đội đang có bao nhiêu súng khắc chế — để chọn thẻ cho đúng.
            int next = Mathf.Min(battle.PhaseCount, battle.Phase + 1);
            var burst = battle.BurstAt(next - 1);
            string nextTheme = burst?.theme;
            if (string.IsNullOrEmpty(nextTheme))
                ui.Text(40, 400, 820, $"Đợt {next}/{battle.PhaseCount} sắp tới · thẻ có tác dụng tới hết trận", ui.subtitle, 40, align: TextAnchor.MiddleCenter, size: 26);
            else
            {
                bool bossNext = nextTheme == BattleTheme.Boss;
                var bossDef = bossNext ? BossRoster.Def(game.db, battle.stage) : null;
                string face = bossNext || burst.types == null || burst.types.Count == 0 ? BossRoster.Art(game.db, battle.stage) : burst.types[burst.types.Count - 1];
                string counter = battle.CounterLine(nextTheme, out bool covered);
                ui.Art(96, 384, 72, 72, face);
                ui.Text(180, 384, 640, $"ĐỢT {next}/{battle.PhaseCount} SẮP TỚI: {(bossDef?.region != null ? bossDef.name.ToUpperInvariant() : BattleTheme.Name(nextTheme))}", ui.subtitle, 38, align: TextAnchor.MiddleLeft, size: 27);
                ui.Text(180, 420, 640, (bossDef?.region?.hint ?? BattleTheme.Hint(nextTheme)) + (counter == null ? "" : " · " + counter), ui.small, 36, align: TextAnchor.MiddleLeft, size: 23);
                if (counter != null && !ui.dispatchOnly)
                    ui.lastWidget.text.color = StudioCanvas.C(covered ? "#9af08a" : "#ffb35e");
            }
            const float w = 276, h = 560, y = 480;
            for (int i = 0; i < battle.offer.Count; i++)
            {
                var card = battle.offer[i];
                float x = 450 - (battle.offer.Count * (w + 12) - 12) / 2 + i * (w + 12), delay = i * .09f;
                bool chosen = ui.Button(x, y, w, h, "");
                if (ui.dispatchOnly)
                {
                    if (chosen)
                    {
                        battle.PickCard(i);
                        return;
                    }

                    continue;
                }

                // Nút trong suốt nhận cú chạm; khung thẻ vẽ đè lên trên.
                ui.lastButton.image.color = Color.clear;
                CardFrame(x, y, w, h, card.tier, false);
                ui.PopIn(delay, epoch, .6f, .32f);
                ui.Text(x + 10, y + 9, w - 20, TierName(card.tier), ui.small, 34, align: TextAnchor.MiddleCenter, size: 22);
                ui.lastWidget.text.color = TierColor(card.tier);
                ui.PopIn(delay, epoch, .6f, .32f);
                ui.Art(x + (w - 150) / 2, y + 76, 150, 150, CardIcon(card));
                ui.PopIn(delay + .08f, epoch, 0, .36f);
                if (card.tier == CardTier.Epic)
                    ui.Pulse(.05f);
                ui.Text(x + 26, y + 250, w - 52, card.name, ui.subtitle, 48, align: TextAnchor.MiddleCenter, size: 28);
                ui.PopIn(delay, epoch, .6f, .32f);
                ui.Text(x + 18, y + 308, w - 36, card.text, ui.label, 170, align: TextAnchor.UpperCenter, size: 24);
                ui.PopIn(delay, epoch, .6f, .32f);
                ui.Text(x + 10, y + h - 72, w - 20, "CHỌN", ui.subtitle, 48, align: TextAnchor.MiddleCenter, size: 28);
                ui.PopIn(delay, epoch, .6f, .32f);
            }

            float left = Mathf.Clamp01(battle.hp / battle.maxHp);
            ui.Text(40,
                1066,
                820, $"Pháo đài còn {left:0%} máu · {battle.kills} quái đã hạ",
                ui.small,
                40,
                align: TextAnchor.MiddleCenter,
                size: 24);
        }
    }
}
