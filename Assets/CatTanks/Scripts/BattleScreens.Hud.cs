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

        // ===== MÀN DỌC 900×1600 =====
        // y 0..170: bảng trên (tạm dừng, tên ải, giờ, máu pháo đài, máu bầy quái).
        // y 170..1070: chiến trường (1 đơn vị thế giới = 1 điểm; phần xa pháo đài vẽ co lại, xem BattleTuning.ViewX).
        // y 1070..1600: bảng điều khiển (năng lượng, mục tiêu, kỹ năng, di chuyển và lồng).
        static readonly Color DeckColor = StudioCanvas.C("#140c30");
        void HudTopBar()
        {
            // Hai bảng tràn ra ngoài khung 900×1600: màn không phải 9:16 chỉ lộ thêm chiến trường ở hai bên.
            ui.SpriteBox(-500, -500, 1900, 670, "", DeckColor, false, "scrim");
            ui.SpriteBox(-500, 166, 1900, 4, "", StudioCanvas.C("#5b3fd0"), false, "scrim");
            if (ui.IllustratedButton(8,
                6,
                80,
                74,
                "II",
                BattleIcon("IconPause", "Pause"),
                content: StudioButtonLayout.Content.Symbol,
                normalSpriteKey: "blue"))
                game.paused = !game.paused;
            BattleFrame(ui.lastButton, "PauseGold");
            // Dải tên ải: tên ải, thời gian, số quái đã xuất hiện.
            BattlePlate(92, 10, 796, 66, "TitleStrip");
            ui.Art(106, 21, 44, 44, "Battle");
            ui.Text(158, 10, 392, game.battle.classic
                ? $"THỬ THÁCH • ĐỢT {game.battle.wave + 1}/6"
                : game.battle.arena
                ? "ĐẤU TRƯỜNG • MÔ PHỎNG"
                : $"ẢI {game.battle.stage.index} • {game.battle.stage.name}", ui.subtitle, 66, align: TextAnchor.MiddleLeft, size: 23);
            string clock = $"{Mathf.FloorToInt(game.battle.time / 60):00}:{Mathf.FloorToInt(game.battle.time % 60):00}";
            ui.Art(560, 24, 38, 38, BattleIcon("IconClock", "Interface/Cats/Speed"));
            ui.Text(604, 10, 84, clock, ui.subtitle, 66, align: TextAnchor.MiddleLeft);
            ui.Art(700, 24, 38, 38, BattleIcon("IconPaw", "Interface/Cats/Tab-monsters"));
            ui.Text(744,
                10,
                136, $"{game.battle.spawned}/{game.battle.waves[game.battle.wave].count} quái",
                ui.subtitle,
                66,
                align: TextAnchor.MiddleLeft,
                size: 26);
            // Xu và số quái đã hạ: nổi trên góc trái của chiến trường, không có khung.
            // Xu chỉ nhặt được ở ải thường; Đấu trường và Thử thách trăng không rơi xu nên không hiện bộ đếm.
            if (game.battle.CaptureEnabled)
            {
                ui.Art(14, 182, 46, 46, StudioCanvas.RewardIcon(ResourceId.Coins));
                ui.Text(68, 178, 240, CatTanksGame.N(game.battle.coins) + " xu", ui.subtitle);
                ui.Text(68, 214, 300, game.battle.kills + " mục tiêu bị hạ", ui.small, 32);
            }
            else
                ui.Text(16, 180, 300, game.battle.kills + " mục tiêu bị hạ", ui.small, 32);
        }

        // Máu pháo đài (trái) và tổng máu quái (phải) nằm trong bảng trên; năng lượng nằm đầu bảng điều khiển.
        void HudHealthBars()
        {
            ui.Art(14, 90, 54, 54, BattleIcon("IconFortressCat", "cat-0"));
            ui.Text(76, 86, 360, $"PHÁO ĐÀI   {CatTanksGame.N(game.battle.hp)} / {CatTanksGame.N(game.battle.maxHp)}", ui.small, 28);
            tutorial.GuideWidget("fort-hp");
            ui.Bar(76, 120, 352, 24, game.battle.hp / game.battle.maxHp, StudioCanvas.C("#81e65a"));
            float hp = game.battle.enemies.Where(e => !e.dead).Sum(e => e.hp), max = game.battle.enemies.Where(e => !e.dead).Sum(e => e.maxHp);
            ui.Art(462, 92, 50, 50, BattleIcon("IconHorde", "Skull"));
            ui.Text(522, 86, 360, game.battle.enemies.Count(e => !e.dead) + " QUÁI ĐANG TIẾN ĐẾN", ui.small, 28);
            ui.Bar(522, 120, 362, 24, hp / Mathf.Max(1, max), StudioCanvas.C("#ff6973"));
            // Bảng điều khiển phía dưới.
            ui.SpriteBox(-500, 1070, 1900, 1030, "", DeckColor, false, "scrim");
            ui.SpriteBox(-500, 1070.5f, 1900, 4, "", StudioCanvas.C("#5b3fd0"), false, "scrim");
            ui.Art(16, 1086, 46, 46, BattleIcon("IconEnergy", "Interface/Cats/PowerIcon"));
            ui.Text(72, 1080, 500, $"NĂNG LƯỢNG   {CatTanksGame.N(game.battle.energy)} / 600", ui.small, 32);
            ui.Bar(72, 1112, 812, 22, game.battle.energy / 600, ui.gold);
        }

        // Hàng kỹ năng lớn vừa ngón tay; hàng dưới: nút lùi, hai lồng, nút tiến.
        void HudSkillBar()
        {
            int count = game.battle.skills.Count;
            const float slotGap = 12, slotY = 1232, slotH = 170;
            float slotW = Mathf.Min(208, (868 - (count - 1) * slotGap) / Mathf.Max(1, count));
            float slotX = 450 - (count * (slotW + slotGap) - slotGap) / 2;
            float art = Mathf.Min(84, slotW - 50);
            for (int i = 0; i < count; i++)
            {
                var skill = game.battle.skills[i];
                float x = slotX + i * (slotW + slotGap), cd = game.battle.Cooldown(skill.id);
                bool available = cd <= 0 && game.battle.energy >= skill.cost && !game.paused && game.modal == ModalId.None;
                if (ui.Button(x, slotY, slotW, slotH, "", available))
                    game.battle.UseSkill(skill.id);
                tutorial.GuideButton("skill-" + skill.id);
                string frame = SkillFrame(skill.id);
                if (BattleSprite(frame))
                    BattleFrame(ui.lastButton, frame);
                else if (!ui.dispatchOnly && available)
                    ui.SetButtonSprite(ui.lastButton, "cats-tab-selected");
                if (!ui.dispatchOnly)
                {
                    var tint = ui.lastButton.button.colors;
                    tint.disabledColor = Color.white;
                    ui.lastButton.button.colors = tint;
                }

                ui.Art(x + (slotW - art) / 2, slotY + 10, art, art, "skill-" + skill.id);
                SkillShade(x, slotY, slotW, slotH, frame, cd > 0
                    ? (skill.cooldown > 0 ? Mathf.Clamp01(cd / skill.cooldown) : 1)
                    : game.battle.energy < skill.cost
                    ? 1
                    : 0);
                ui.Text(x + 4, slotY + 96, slotW - 8, skill.name, ui.subtitle, 36, align: TextAnchor.MiddleCenter, size: 25);
                string price = cd > 0 ? Mathf.CeilToInt(cd) + "s hồi" : skill.cost + " NL", priceIcon = cd > 0 ? "IconHourglass" : "IconEnergy";
                if (BattleSprite(priceIcon))
                {
                    ui.Art(x + slotW / 2 - 48, slotY + 134, 26, 26, "Interface/Battle/" + priceIcon);
                    ui.Text(x + slotW / 2 - 16, slotY + 132, 96, price, ui.hudText, 32, align: TextAnchor.MiddleLeft, size: 23);
                }
                else
                    ui.Text(x + 4, slotY + 132, slotW - 8, price, ui.hudText, 32, align: TextAnchor.MiddleCenter, size: 23);
            }

            // Hàng dưới cùng: di chuyển pháo đài (thay phím A/D) ở hai mép, lồng thú và lồng trăng ở giữa.
            const float rowY = 1418, rowH = 168;
            ui.IllustratedButton(16, rowY, 150, rowH, "‹", "UiBack", !game.paused, content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue");
            if (!ui.dispatchOnly && ui.lastButton.layout)
                ui.lastButton.layout.iconSize = 84;
            ui.IllustratedButton(734, rowY, 150, rowH, "›", "UiNext", !game.paused, content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue");
            if (!ui.dispatchOnly && ui.lastButton.layout)
                ui.lastButton.layout.iconSize = 84;
            if (game.battle.CaptureEnabled)
            {
                if (ui.IllustratedButton(182, rowY, 262, rowH, $"Lồng thú ×{game.battle.cages}", "item-beastCage", !game.paused
                    && game.battle.cages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(false);
                BattleFrame(ui.lastButton, "SkillBlue");
                ui.Enlarge(26);
                if (ui.IllustratedButton(456,
                    rowY,
                    262,
                    rowH, $"Lồng trăng ×{game.battle.moonCages}",
                    "item-moonCage",
                    !game.paused
                    && game.battle.moonCages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(true);
                BattleFrame(ui.lastButton, "SkillBlue");
                ui.Enlarge(26);
            }
        }

        // Ô mục tiêu đang khoá (giữa năng lượng và kỹ năng) và số sát thương bay lên.
        void HudTargetAndDamageText()
        {
            var target = game.battle.enemies.Find(e => e.id == game.battle.targetId && !e.dead);
            ui.Surface(16, 1146, 868, 74, Color.white, catsFrame: "Ink");
            if (target != null)
            {
                ui.Art(26, 1152, 62, 62, target.def.asset);
                ui.Text(98, 1146, 500, target.def.name + " • " + (target.hp / target.maxHp).ToString("P0") + " HP", ui.subtitle, 38, size: 27);
                ui.Bar(610, 1160, 258, 18, target.hp / target.maxHp, StudioCanvas.C("#ff6973"));
                if (game.battle.CaptureEnabled)
                    ui.Text(98, 1182, 770, CaptureHint(target).Replace(" [C]", "").Replace(" [Shift+C]", "").Replace("[C] / [Shift+C]", ""), ui.small, 28);
            }
            else
                ui.Text(16, 1146, 868, "Chạm vào một con quái để khoá mục tiêu cho cả đội", ui.small, 74, align: TextAnchor.MiddleCenter);

            int floating = 0;
            foreach (var fx in game.battle.effects)
            {
                if (fx.kind != FxKind.Text)
                    continue;
                var p = Camera.main.WorldToScreenPoint(BattleTuning.ViewPoint(fx.position, game.battle.playerX) + Vector2.up * (1 - fx.life / fx.maxLife) * 50);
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
            ui.PopupFrame(60, 500, 780, 520, "Tạm dừng", false);
            ui.Art(92, 566, 200, 200, "cat-0");
            ui.Text(310, 580, 500, "Nghỉ một chút nhé!", ui.subtitle, 40);
            ui.Text(310, 630, 500, (game.battle.classic
                ? "Thử thách trăng"
                : game.battle.arena
                ? "Đấu trường"
                : $"Ải {game.battle.stage.index:00}") + $" · {Mathf.FloorToInt(game.battle.time / 60):00}:{Mathf.FloorToInt(game.battle.time % 60):00}\nPháo đài {CatTanksGame.N(game.battle.hp)} / {CatTanksGame.N(game.battle.maxHp)} HP",
                    ui.small,
                    70);
            if (ui.IllustratedButton(92, 790, 716, 100, "TIẾP TỤC", "Play", primary: true))
                game.paused = false;
            ui.Enlarge(28);
            if (ui.IllustratedButton(92, 908, 350, 80, "Cài đặt", "Interface/Cats/SettingsIcon", normalSpriteKey: "blue"))
                game.modal = ModalId.Settings;
            if (ui.Button(458, 908, 350, 80, "Rút lui"))
                popupUi.ReturnFromBattle();
        }
    }
}
