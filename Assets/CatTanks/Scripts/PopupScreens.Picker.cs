using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    // Một dòng chỉ số trên thẻ chọn: icon, giá trị, và chênh lệch so với món đang dùng.
    // delta > 0 là tốt hơn (mũi tên xanh), < 0 là kém hơn (đỏ), = 0 là ngang; null thì không so.
    // deltaText thay cho con số khi chênh lệch không phải số cộng trừ (ví dụ "nhanh hơn").
    public struct PickStat
    {
        public string icon, value, deltaText;
        public float? delta;
    }

    // Thông tin kèm một lựa chọn: các dòng chỉ số, ghi chú ở đáy thẻ, và có phải món đang dùng không (viền vàng).
    public sealed class PickInfo
    {
        public readonly List<PickStat> rows = new List<PickStat>();
        public string foot;
        public bool current;
        public PickInfo Row(string icon, string value, float? delta = null, string deltaText = null)
        {
            rows.Add(new PickStat { icon = icon, value = value, delta = delta, deltaText = deltaText });
            return this;
        }
    }

    public sealed partial class PopupScreens : GamePart
    {
        string choiceTitle, choiceHeader;
        string[] choiceLabels, choiceIcons;
        PickInfo[] choiceInfos;
        Action<int> choiceAction;
        // Icon chỉ số dùng chung cho thẻ chọn và các dải chọn.
        internal const string StatAtk = "Interface/Cats/Sword", StatHp = "Interface/Cats/Heart", StatDef = "Interface/Cats/Shield", StatSpeed = "Interface/Cats/Speed", StatPower = "Interface/Cats/PowerIcon", StatInfo = "Interface/Cats/InfoIcon";
        // icons (tuỳ chọn): có hình thì popup hiện dạng lưới thẻ như danh sách chọn của game idle; không có thì dạng danh sách.
        // infos (tuỳ chọn, cần có icons): mỗi thẻ hiện thêm chỉ số và chênh lệch; header là dòng nhắc món đang dùng ở đầu bảng.
        internal void Pick(string heading,
            IEnumerable<string> labels,
            Action<int> accept,
            IEnumerable<string> icons = null,
            IEnumerable<PickInfo> infos = null,
            string header = null)
        {
            choiceTitle = heading;
            choiceLabels = labels.ToArray();
            choiceIcons = icons?.ToArray();
            choiceInfos = infos?.ToArray();
            choiceHeader = header;
            choiceAction = accept;
            game.modal = ModalId.Choice;
            game.scroll = Vector2.zero;
        }

        internal void ChoiceModal()
        {
            ui.PopupFrame(286, 150, 1028, 620, choiceTitle, true);
            bool grid = choiceIcons != null && choiceIcons.Length == choiceLabels.Length;
            bool stats = grid && choiceInfos != null && choiceInfos.Length == choiceLabels.Length;
            if (stats)
            {
                ui.Text(312,
                    190,
                    976,
                    "<color=#ffe461>" + (choiceHeader ?? "Ô đang trống") + "</color>",
                    ui.small,
                    28,
                    richText: true,
                    align: TextAnchor.UpperCenter,
                    size: 19);
                ui.Text(312,
                    218,
                    976,
                    "Mũi tên xanh, đỏ là chênh lệch so với món đang dùng · chạm ra ngoài để giữ nguyên",
                    ui.hudMeta,
                    26,
                    align: TextAnchor.UpperCenter);
            }
            else
                ui.Text(312, 200, 976, "Chọn một mục để áp dụng · chạm ra ngoài để giữ nguyên", ui.small, 28, align: TextAnchor.UpperCenter);
            ui.Surface(312, 246, 976, 500, Color.white, catsFrame: "Roster");
            ui.BeginScroll(new Rect(326, 260, 948, 472), game.scroll, new Rect(0, 0, 928, grid
                ? Mathf.Ceil(choiceLabels.Length / 3f) * 186
                : Mathf.Ceil(choiceLabels.Length / 2f) * 80));
            for (int i = 0; i < choiceLabels.Length; i++)
            {
                bool picked = stats
                    ? StatCard(i % 3 * 316, i / 3 * 186, choiceLabels[i], choiceIcons[i], choiceInfos[i])
                    : grid
                    ? ui.IllustratedButton(i % 3 * 316,
                        i / 3 * 186,
                        300,
                        174,
                        choiceLabels[i],
                        choiceIcons[i],
                        content: StudioButtonLayout.Content.Tile)
                    : ui.Button(i % 2 * 466, i / 2 * 80, 450, 68, choiceLabels[i], normalSpriteKey: "blue");
                if (grid && !stats)
                    ui.Enlarge(18);
                if (picked)
                {
                    game.modal = ModalId.None;
                    choiceAction?.Invoke(i);
                }
            }

            ui.EndScroll();
        }

        // Thẻ chọn 300×174 có chỉ số: hình bên trái, tên và tối đa ba dòng chỉ số bên phải, ghi chú ở đáy.
        bool StatCard(float x, float y, string name, string icon, PickInfo info)
        {
            bool picked = ui.Button(x, y, 300, 174, "", normalSpriteKey: "cats-tile");
            if (!ui.dispatchOnly && info.current)
                ui.SetButtonSprite(ui.lastButton, "selected");
            ui.Art(x + 12, y + 14, 112, 112, icon);
            ui.Text(x + 132, y + 8, 160, name, ui.hudText, 46, size: 18);
            for (int k = 0; k < info.rows.Count && k < 3; k++)
            {
                var row = info.rows[k];
                float ry = y + 58 + k * 27;
                ui.Art(x + 128, ry, 22, 22, row.icon);
                ui.Text(x + 154, ry - 2, 142, row.value + DeltaTag(row), ui.hudText, 26, richText: true, align: TextAnchor.MiddleLeft);
            }

            string foot = info.current ? (string.IsNullOrEmpty(info.foot) ? "ĐANG DÙNG" : "ĐANG DÙNG · " + info.foot) : info.foot;
            if (!string.IsNullOrEmpty(foot))
                ui.Text(x + 12, y + 142, 276, "<color=" + (info.current
                    ? "#ffe461"
                    : "#b9c2e6") + ">" + foot + "</color>", ui.hudMeta, 24, richText: true, align: TextAnchor.MiddleCenter);
            return picked;
        }

        static string DeltaTag(PickStat row)
        {
            if (row.delta == null)
                return "";
            float d = row.delta.Value;
            string value = row.deltaText ?? ((d > 0 ? "+" : "") + CatTanksGame.N(d));
            return d > 0 ? " <color=#7dff8a>▲" + value + "</color>" : d < 0 ? " <color=#ff8a8a>▼" + value + "</color>" : " <color=#b9c2e6>=</color>";
        }

        // Lực chiến của một mèo, cùng công thức với Profile.Power.
        internal float CatPower(OwnedCat cat)
        {
            var s = game.profile.Stats(cat, game.db);
            return s["maxHp"] * .15f + s["atk"] * 1.6f + s["def"] * 1.2f + s["speed"] * 2;
        }

        // Sát thương mỗi giây của một vũ khí sau khi nhân hệ số (cấp và sao của tháp pháo).
        internal static float WeaponDps(Weapon w, float mult = 1) => w.damage * mult * Mathf.Max(1, w.count) / Mathf.Max(.05f, w.rate);
        internal static float TurretMult(OwnedTurret t) => (1 + .08f * (t.level - 1)) * (1 + .14f * t.stars);
        internal static string WeaponShot(Weapon w, float mult = 1) => CatTanksGame.N(w.damage * mult) + (w.count > 1 ? " ×" + w.count : "");
        // Hiệu ứng nổi bật của vũ khí, viết ngắn để đặt ở đáy thẻ.
        internal static string WeaponTraits(Weapon w)
        {
            var traits = new List<string>();
            if (w.splash > 0)
                traits.Add("nổ lan");
            if (w.pierce > 1)
                traits.Add("xuyên " + w.pierce);
            if (w.slow > 0)
                traits.Add("làm chậm");
            if (w.burn > 0)
                traits.Add("đốt cháy");
            if (w.poison > 0)
                traits.Add("độc");
            if (w.stun > 0)
                traits.Add("choáng");
            return string.Join(" · ", traits.Take(3));
        }

        // Dải nhỏ đặt trên thẻ ở các dải chọn (Đội hình): nền tối và một dòng chữ.
        internal void StatPill(float x, float y, float w, string richValue)
        {
            ui.Surface(x, y, w, 26, Color.white, catsFrame: "Ink");
            ui.Text(x, y, w, richValue, ui.hudMeta, 26, richText: true, align: TextAnchor.MiddleCenter);
        }
    }
}
