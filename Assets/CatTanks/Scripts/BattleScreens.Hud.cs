using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace CatTanks
{
    public sealed partial class BattleScreens : GamePart
    {
        internal void BattleHUD()
        {
            // Bố cục gọn (01/12/2026): bỏ các khung lớn, thông tin dồn lên góc trên, kỹ năng và lồng gom thành một cụm giữa đáy.
            // Bách khoa và Âm thanh nằm trong Cài đặt (Tạm dừng > Cài đặt).
            // Góc trái trên: tạm dừng, xu, số quái đã hạ. Không có khung nền.
            HudTopBar();
            // Máu pháo đài, ngay dưới là năng lượng: icon, nhãn, thanh. Không có khung nền.
            HudHealthBars();
            // Cụm nút giữa đáy: kỹ năng rồi tới lồng thú và lồng trăng, cùng một hàng, canh giữa màn hình.
            HudSkillBar();

            HudTargetAndDamageText();
        }

        // Góc trái trên và dải tên ải.
        void HudTopBar()
        {
            if (ui.IllustratedButton(20,
                12,
                70,
                64,
                "II",
                BattleIcon("IconPause", "Pause"),
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
                game.paused = !game.paused;
            BattleFrame(ui.lastButton, "PauseGold");
            ui.Art(106, 16, 56, 56, StudioCanvas.RewardIcon(ResourceId.Coins));
            ui.Text(170, 12, 190, CatTanksGame.N(game.battle.coins) + " xu", ui.subtitle);
            ui.Text(170, 44, 190, game.battle.kills + " mục tiêu bị hạ", ui.small, 25);
            // Dải tên ải, một dòng, ba ô: tên ải, thời gian, số quái đã xuất hiện.
            BattlePlate(364, 10, 878, 66, "TitleStrip");
            ui.Art(382, 21, 44, 44, "Battle");
            ui.Text(436, 10, 384, game.battle.classic
                ? $"THỬ THÁCH • ĐỢT {game.battle.wave + 1}/6"
                : game.battle.arena
                ? "ĐẤU TRƯỜNG • MÔ PHỎNG"
                : $"ẢI {game.battle.stage.index} • {game.battle.stage.name}", ui.subtitle, 66, align: TextAnchor.MiddleLeft, size: 23);
            string clock = $"{Mathf.FloorToInt(game.battle.time / 60):00}:{Mathf.FloorToInt(game.battle.time % 60):00}";
            if (BattleSprite("IconClock"))
            {
                ui.Art(838, 24, 38, 38, "Interface/Battle/IconClock");
                ui.Text(882, 10, 84, clock, ui.subtitle, 66, align: TextAnchor.MiddleLeft);
            }
            else
                ui.Text(832, 10, 128, clock, ui.subtitle, 66, align: TextAnchor.MiddleCenter);
            ui.Art(972, 24, 38, 38, BattleIcon("IconPaw", "Interface/Cats/Tab-monsters"));
            ui.Text(1018,
                10,
                212, $"{game.battle.spawned}/{game.battle.waves[game.battle.wave].count} đã xuất hiện",
                ui.small,
                66,
                align: TextAnchor.MiddleLeft);
        }

        // Máu pháo đài, năng lượng và tổng máu quái.
        void HudHealthBars()
        {
            ui.Art(30, 100, 50, 50, BattleIcon("IconFortressCat", "cat-0"));
            ui.Text(90, 102, 300, $"PHÁO ĐÀI   {CatTanksGame.N(game.battle.hp)} / {CatTanksGame.N(game.battle.maxHp)} HP", ui.small, 26);
            tutorial.GuideWidget("fort-hp");
            ui.Bar(82, 130, 280, 18, game.battle.hp / game.battle.maxHp, StudioCanvas.C("#81e65a"));
            ui.Art(38, 160, 38, 38, BattleIcon("IconEnergy", "Interface/Cats/PowerIcon"));
            ui.Text(90, 158, 300, $"NĂNG LƯỢNG   {CatTanksGame.N(game.battle.energy)} / 600", ui.small, 26);
            ui.Bar(82, 186, 264, 16, game.battle.energy / 600, ui.gold);
            // Góc phải trên: quái đang tiến đến.
            float hp = game.battle.enemies.Where(e => !e.dead).Sum(e => e.hp), max = game.battle.enemies.Where(e => !e.dead).Sum(e => e.maxHp);
            ui.Art(1268, 100, 48, 48, BattleIcon("IconHorde", "Skull"));
            ui.Text(1326, 102, 250, game.battle.enemies.Count(e => !e.dead) + " QUÁI ĐANG TIẾN ĐẾN", ui.small, 26);
            ui.Bar(1316, 130, 254, 18, hp / Mathf.Max(1, max), StudioCanvas.C("#ff6973"));
        }

        // Cụm nút giữa đáy: kỹ năng rồi tới lồng thú và lồng trăng.
        void HudSkillBar()
        {
            const float slotW = 120, slotH = 112, slotGap = 13, slotY = 748;
            int slots = game.battle.skills.Count + (game.battle.CaptureEnabled ? 2 : 0);
            float slotX = 800 - (slots * (slotW + slotGap) - slotGap) / 2;
            for (int i = 0; i < game.battle.skills.Count; i++)
            {
                var skill = game.battle.skills[i];
                float x = slotX + i * (slotW + slotGap), cd = game.battle.Cooldown(skill.id);
                bool available = cd <= 0 && game.battle.energy >= skill.cost && !game.paused && game.modal == ModalId.None;
                if (ui.Button(x, slotY, slotW, slotH, "", available))
                    game.battle.UseSkill(skill.id);
                tutorial.GuideButton("skill-" + skill.id);
                // Mỗi nhóm kỹ năng một màu khung. Thiếu ảnh mới thì giữ cách cũ (xanh ngọc khi dùng được).
                string frame = SkillFrame(skill.id);
                if (BattleSprite(frame))
                    BattleFrame(ui.lastButton, frame);
                else if (!ui.dispatchOnly && available)
                    ui.SetButtonSprite(ui.lastButton, "cats-tab-selected");
                // Nút kỹ năng không xám cả khối khi chưa bấm được; trạng thái thể hiện bằng lớp phủ hồi chiêu bên dưới.
                if (!ui.dispatchOnly)
                {
                    var tint = ui.lastButton.button.colors;
                    tint.disabledColor = Color.white;
                    ui.lastButton.button.colors = tint;
                }

                ui.Art(x + 36, slotY + 8, 48, 48, "skill-" + skill.id);
                // Hồi chiêu: lớp tối phủ kín nút rồi rút dần lên trên, màu nút hiện lại từ đáy theo thời gian hồi. Thiếu năng lượng thì phủ kín.
                SkillShade(x, slotY, slotW, slotH, frame, cd > 0
                    ? (skill.cooldown > 0 ? Mathf.Clamp01(cd / skill.cooldown) : 1)
                    : game.battle.energy < skill.cost
                    ? 1
                    : 0);
                if (BattleSprite("NumberBadge"))
                {
                    ui.Art(x + 2, slotY + 2, 30, 30, "Interface/Battle/NumberBadge");
                    ui.Text(x + 2, slotY + 2, 30, (i + 1).ToString(), ui.hudMeta, 30, align: TextAnchor.MiddleCenter);
                }
                else
                    ui.Text(x + 8, slotY + 6, 24, (i + 1).ToString(), ui.hudMeta, 24, align: TextAnchor.MiddleCenter);
                ui.Text(x + 4, slotY + 58, slotW - 8, skill.name, ui.hudText, 26, align: TextAnchor.MiddleCenter);
                string price = cd > 0 ? Mathf.CeilToInt(cd) + "s hồi" : skill.cost + " NL", priceIcon = cd > 0 ? "IconHourglass" : "IconEnergy";
                if (BattleSprite(priceIcon))
                {
                    ui.Art(x + 24, slotY + 85, 20, 20, "Interface/Battle/" + priceIcon);
                    ui.Text(x + 48, slotY + 84, 68, price, ui.hudMeta, 22, align: TextAnchor.MiddleLeft);
                }
                else
                    ui.Text(x + 4, slotY + 84, slotW - 8, price, ui.hudMeta, 22, align: TextAnchor.MiddleCenter);
            }

            if (game.battle.CaptureEnabled)
            {
                float cageX = slotX + game.battle.skills.Count * (slotW + slotGap);
                if (ui.IllustratedButton(cageX, slotY, slotW, slotH, $"Lồng thú ×{game.battle.cages}\n[C]", "item-beastCage", !game.paused
                    && game.battle.cages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(false);
                BattleFrame(ui.lastButton, "SkillBlue");
                if (ui.IllustratedButton(cageX + slotW + slotGap,
                    slotY,
                    slotW,
                    slotH, $"Lồng trăng ×{game.battle.moonCages}\n[Shift+C]",
                    "item-moonCage",
                    !game.paused
                    && game.battle.moonCages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(true);
                BattleFrame(ui.lastButton, "SkillBlue");
            }
        }

        // Bảng mục tiêu đang khoá và số sát thương bay lên.
        void HudTargetAndDamageText()
        {
            var target = game.battle.enemies.Find(e => e.id == game.battle.targetId && !e.dead);
            if (target != null)
            {
                ui.Panel(550, 111, 500, 61, .95f);
                ui.Text(570, 116, 460, target.def.name + " • " + (target.hp / target.maxHp).ToString("P0") + " HP", ui.label, 27);
                if (game.battle.CaptureEnabled)
                    ui.Text(570, 141, 460, CaptureHint(target), ui.small, 25);
            }

            int floating = 0;
            foreach (var fx in game.battle.effects)
            {
                if (fx.kind != FxKind.Text)
                    continue;
                var p = Camera.main.WorldToScreenPoint(fx.position + Vector2.up * (1 - fx.life / fx.maxLife) * 50);
                var point = CatTanksGame.ToUI(new Vector2(p.x, Screen.height - p.y));
                ui.FloatingText(floating++, point, fx);
            }
        }

        // Ảnh HUD riêng của màn chiến đấu nằm trong Resources/Art/Interface/Battle. File nào chưa có thì HUD dùng ảnh cũ.
        readonly Dictionary<string, Sprite> battleSprites = new Dictionary<string, Sprite>();
        Sprite BattleSprite(string name)
        {
            if (!battleSprites.TryGetValue(name, out var sprite))
            {
                sprite = Resources.Load<Sprite>("Art/Interface/Battle/" + name);
                battleSprites[name] = sprite;
            }

            return sprite;
        }

        string BattleIcon(string name, string fallback) => BattleSprite(name) ? "Interface/Battle/" + name : fallback;
        void BattleFrame(StudioCanvas.Widget item, string name)
        {
            if (ui.dispatchOnly || item == null)
                return;
            var sprite = BattleSprite(name);
            if (sprite)
                StudioNineSlice.Apply(item.image, sprite, 18);
        }

        void BattlePlate(float x, float y, float w, float h, string name)
        {
            var sprite = BattleSprite(name);
            if (!sprite)
            {
                ui.Panel(x, y, w, h, .97f);
                return;
            }

            if (ui.dispatchOnly)
                return;
            var item = ui.GetWidget("image", x, y, w, h);
            StudioNineSlice.Apply(item.image, sprite, 18);
            item.image.color = Color.white;
        }

        void SkillShade(float x, float y, float w, float h, string frame, float amount)
        {
            if (ui.dispatchOnly)
                return;
            var item = ui.GetWidget("image", x, y, w, h);
            var sprite = BattleSprite(frame);
            item.image.sprite = sprite ? sprite : ui.CatsFrame("Violet");
            item.image.overrideSprite = null;
            item.image.preserveAspect = false;
            item.image.type = Image.Type.Filled;
            item.image.fillMethod = Image.FillMethod.Vertical;
            item.image.fillOrigin = (int)Image.OriginVertical.Top;
            item.image.fillAmount = amount;
            item.image.color = new Color(.04f, .03f, .10f, .66f);
            item.image.raycastTarget = false;
            item.image.enabled = amount > 0;
        }

        static string SkillFrame(string id) => id switch
        {
            SkillId.Heal or SkillId.Rally => "SkillGold",
            SkillId.Barrage or SkillId.Orbital or SkillId.Kamikaze => "SkillRed",
            SkillId.Shield or SkillId.Decoy => "SkillCyan",
            SkillId.Freeze or SkillId.Magnet => "SkillViolet",
            _ => "SkillBlue"
        };
        string CaptureHint(Actor target)
        {
            bool boss = target.def.boss;
            float threshold = Battle.CaptureHealthThreshold(boss);
            if (game.battle.IsDazed(target))
                return $"Kiệt sức · còn {game.battle.DazeLeft(target):0.0}s để ném " + (boss ? "Lồng trăng [Shift+C]." : "lồng [C] / [Shift+C].");
            if (!Battle.IsWeakEnoughToCapture(target))
                return boss ? $"Trùm: dưới {threshold:0%} HP, cần Lồng trăng." : $"Giảm HP còn {threshold:0%} hoặc thấp hơn để bắt.";
            if (!boss && game.battle.cages > 0)
                return "Đủ điều kiện ném Lồng thú [C].";
            if (game.battle.moonCages > 0)
                return "Đủ điều kiện ném Lồng trăng [Shift+C].";
            return boss ? "Cần Lồng trăng để bắt trùm." : "Hết lồng đã mang.";
        }

        internal void PausePopup()
        {
            ui.PopupFrame(480, 230, 640, 450, "Tạm dừng", false);
            ui.Art(512, 290, 170, 170, "cat-0");
            ui.Text(700, 300, 390, "Nghỉ một chút nhé!", ui.subtitle, 40);
            ui.Text(700, 344, 390, (game.battle.classic
                ? "Thử thách trăng"
                : game.battle.arena
                ? "Đấu trường"
                : $"Ải {game.battle.stage.index:00}") + $" · {Mathf.FloorToInt(game.battle.time / 60):00}:{Mathf.FloorToInt(game.battle.time % 60):00}\nPháo đài {CatTanksGame.N(game.battle.hp)} / {CatTanksGame.N(game.battle.maxHp)} HP",
                    ui.small,
                    60);
            if (ui.IllustratedButton(520, 480, 560, 80, "TIẾP TỤC", "Play", primary: true))
                game.paused = false;
            ui.Enlarge(26);
            if (ui.IllustratedButton(520, 578, 270, 66, "Cài đặt", "Interface/Cats/SettingsIcon", normalSpriteKey: "blue"))
                game.modal = ModalId.Settings;
            if (ui.Button(810, 578, 270, 66, "Rút lui"))
                popupUi.ReturnFromBattle();
        }
    }
}
