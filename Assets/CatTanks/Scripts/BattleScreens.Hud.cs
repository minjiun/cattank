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
        // y 170..1170: chiến trường (1 đơn vị thế giới = 1 điểm; phần xa pháo đài vẽ co lại, xem BattleTuning.ViewX).
        // y 1170..1600: bảng điều khiển (năng lượng, mục tiêu, kỹ năng, di chuyển và lồng). Thu gọn 04/12/2026:
        // bảng thấp đi 100 điểm (BattleTuning.DeckTop) để chiến trường rộng hơn.
        static readonly Color DeckColor = StudioCanvas.C("#140c30");
        const float Deck = BattleTuning.DeckTop;
        // Hàng dưới cùng; CatTanksGame đọc vùng hai nút ‹ › để lùi / tiến pháo đài khi giữ.
        internal const float MoveRowY = Deck + 292, MoveRowH = 126, MoveLeftX = 16, MoveRightX = 734, MoveW = 150;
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
                : game.battle.tower
                ? $"THÁP HẮC NGUYỆT • TẦNG {game.battle.stage.index}"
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
                ui.PunchOnChange(game.battle.coins, .3f);
                ui.Text(68, 178, 240, CatTanksGame.N(game.battle.coins) + " xu", ui.subtitle);
                ui.Text(68, 214, 300, game.battle.kills + " mục tiêu bị hạ", ui.small, 32);
            }
            else
                ui.Text(16, 180, 300, game.battle.kills + " mục tiêu bị hạ", ui.small, 32);
            HudPhaseAndCards();
        }

        // Thanh máu có vệt sáng tụt chậm phía sau: mất bao nhiêu máu trong vài giây gần đây nhìn là thấy.
        Battle trailBattle;
        float fortTrail = 1, hordeTrail = 1, trailClock;
        void TrailBar(float x, float y, float w, float h, float ratio, ref float trail, Color color)
        {
            ratio = Mathf.Clamp01(ratio);
            trail = ui.reduceMotion ? ratio : Mathf.Max(ratio, trail);
            ui.SpriteBox(x, y, w, h, "bar", Color.white);
            if (!ui.dispatchOnly)
            {
                // Lệch 0,5 để vệt sáng không trùng định danh widget với ruột thanh.
                var glow = ui.GetWidget("image", x + 3, y + 3.5f, Mathf.Max(1, (w - 6) * trail), h - 7, true);
                glow.image.sprite = null;
                glow.image.type = Image.Type.Simple;
                glow.image.color = new Color(1, .96f, .82f, .92f);
                glow.image.raycastTarget = false;
                glow.image.enabled = trail > ratio + .004f;
            }

            ui.BarFill(x, y, w, h, ratio, color);
        }

        // Máu pháo đài (trái) và tổng máu quái (phải) nằm trong bảng trên; năng lượng nằm đầu bảng điều khiển.
        void HudHealthBars()
        {
            if (!ui.dispatchOnly)
            {
                float now = Time.unscaledTime, step = Mathf.Clamp(now - trailClock, 0, .25f);
                trailClock = now;
                if (trailBattle != game.battle)
                {
                    trailBattle = game.battle;
                    fortTrail = hordeTrail = 1;
                    skillReady.Clear();
                }

                fortTrail -= step * .28f;
                hordeTrail -= step * .28f;
            }

            ui.Art(14, 90, 54, 54, BattleIcon("IconFortressCat", "cat-0"));
            ui.Text(76, 86, 360, $"PHÁO ĐÀI   {CatTanksGame.N(game.battle.hp)} / {CatTanksGame.N(game.battle.maxHp)}", ui.small, 28);
            tutorial.GuideWidget("fort-hp");
            float fortRatio = game.battle.hp / game.battle.maxHp;
            TrailBar(76, 120, 352, 24, fortRatio, ref fortTrail, fortRatio < .3f ? StudioCanvas.C("#ff6973") : StudioCanvas.C("#81e65a"));
            float hp = game.battle.enemies.Where(e => !e.dead).Sum(e => e.hp), max = game.battle.enemies.Where(e => !e.dead).Sum(e => e.maxHp);
            ui.Art(462, 92, 50, 50, BattleIcon("IconHorde", "Skull"));
            ui.Text(522, 86, 360, game.battle.enemies.Count(e => !e.dead) + " QUÁI ĐANG TIẾN ĐẾN", ui.small, 28);
            // Bầy quái đổi liên tục (con mới vào, con cũ chết) nên chỉ giữ vệt khi tỉ lệ đang giảm.
            float hordeRatio = hp / Mathf.Max(1, max);
            if (hordeRatio > hordeTrail)
                hordeTrail = hordeRatio;
            TrailBar(522, 120, 362, 24, hordeRatio, ref hordeTrail, StudioCanvas.C("#ff6973"));
            // Bảng điều khiển phía dưới.
            ui.SpriteBox(-500, Deck, 1900, 1030, "", DeckColor, false, "scrim");
            ui.SpriteBox(-500, Deck + .5f, 1900, 4, "", StudioCanvas.C("#5b3fd0"), false, "scrim");
            // Năng lượng trên một dòng: icon, số, thanh.
            ui.Art(16, Deck + 10, 40, 40, BattleIcon("IconEnergy", "Interface/Cats/PowerIcon"));
            ui.Text(62, Deck + 8, 300, $"NĂNG LƯỢNG  {CatTanksGame.N(game.battle.energy)} / {BattleTuning.EnergyCap}", ui.small, 44, align: TextAnchor.MiddleLeft, size: 23);
            ui.Bar(366, Deck + 20, 518, 20, game.battle.energy / BattleTuning.EnergyCap, ui.gold);
        }

        // Hàng kỹ năng lớn vừa ngón tay; hàng dưới: nút lùi, hai lồng, nút tiến.
        readonly Dictionary<string, bool> skillReady = new Dictionary<string, bool>();
        void HudSkillBar()
        {
            int count = game.battle.skills.Count;
            const float slotGap = 12, slotY = Deck + 134, slotH = 150;
            float slotW = Mathf.Min(208, (868 - (count - 1) * slotGap) / Mathf.Max(1, count));
            float slotX = 450 - (count * (slotW + slotGap) - slotGap) / 2;
            float art = Mathf.Min(78, slotW - 50);
            for (int i = 0; i < count; i++)
            {
                var skill = game.battle.skills[i];
                float x = slotX + i * (slotW + slotGap), cd = game.battle.Cooldown(skill.id);
                bool ready = cd <= 0 && game.battle.energy >= skill.cost;
                bool available = ready && !game.paused && game.modal == ModalId.None;
                if (ui.Button(x, slotY, slotW, slotH, "", available))
                    game.battle.UseSkill(skill.id);
                // Vừa hồi xong hoặc vừa đủ năng lượng: nút nảy một cái để báo dùng được.
                if (!ui.dispatchOnly)
                {
                    if (ready && skillReady.TryGetValue(skill.id, out bool was) && !was)
                        ui.Punch(.14f, .4f);
                    skillReady[skill.id] = ready;
                }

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

                ui.Art(x + (slotW - art) / 2, slotY + 6, art, art, "skill-" + skill.id);
                // Đang hồi: lớp tối quét vòng như kim đồng hồ rồi rút hết. Thiếu năng lượng: phủ kín.
                SkillShade(x, slotY, slotW, slotH, frame, cd > 0
                    ? (skill.cooldown > 0 ? Mathf.Clamp01(cd / skill.cooldown) : 1)
                    : game.battle.energy < skill.cost
                    ? 1
                    : 0, cd > 0);
                ui.Text(x + 4, slotY + 84, slotW - 8, skill.name, ui.subtitle, 34, align: TextAnchor.MiddleCenter, size: 25);
                string price = cd > 0 ? Mathf.CeilToInt(cd) + "s" : skill.cost + " NL", priceIcon = cd > 0 ? "IconHourglass" : "IconEnergy";
                if (BattleSprite(priceIcon))
                {
                    ui.Art(x + slotW / 2 - 44, slotY + 118, 26, 26, "Interface/Battle/" + priceIcon);
                    ui.Text(x + slotW / 2 - 12, slotY + 115, 96, price, ui.hudText, 32, align: TextAnchor.MiddleLeft, size: 23);
                }
                else
                    ui.Text(x + 4, slotY + 115, slotW - 8, price, ui.hudText, 32, align: TextAnchor.MiddleCenter, size: 23);
            }

            // Hàng dưới cùng: di chuyển pháo đài (thay phím A/D) ở hai mép, lồng thú và lồng trăng ở giữa.
            const float rowY = MoveRowY, rowH = MoveRowH;
            ui.IllustratedButton(MoveLeftX, rowY, MoveW, rowH, "‹", "UiBack", !game.paused, content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue");
            if (!ui.dispatchOnly && ui.lastButton.layout)
                ui.lastButton.layout.iconSize = 64;
            ui.IllustratedButton(MoveRightX, rowY, MoveW, rowH, "›", "UiNext", !game.paused, content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue");
            if (!ui.dispatchOnly && ui.lastButton.layout)
                ui.lastButton.layout.iconSize = 64;
            if (game.battle.CaptureEnabled)
            {
                if (ui.IllustratedButton(182, rowY, 262, rowH, $"Lồng thú ×{game.battle.cages}", "item-beastCage", !game.paused
                    && game.battle.cages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(false);
                BattleFrame(ui.lastButton, "SkillBlue");
                ui.Enlarge(25);
                if (ui.IllustratedButton(456,
                    rowY,
                    262,
                    rowH, $"Lồng trăng ×{game.battle.moonCages}",
                    "item-moonCage",
                    !game.paused
                    && game.battle.moonCages > 0, content: StudioButtonLayout.Content.Tile))
                    game.battle.Catch(true);
                BattleFrame(ui.lastButton, "SkillBlue");
                ui.Enlarge(25);
            }
        }

        // Ô mục tiêu đang khoá (giữa năng lượng và kỹ năng) và số sát thương bay lên.
        void HudTargetAndDamageText()
        {
            var target = game.battle.enemies.Find(e => e.id == game.battle.targetId && !e.dead);
            const float plateY = Deck + 58;
            ui.Surface(16, plateY, 868, 70, Color.white, catsFrame: "Ink");
            if (target != null)
            {
                ui.Art(26, plateY + 6, 58, 58, BossRoster.Art(target.def));
                ui.Text(94, plateY, 500, target.def.name + " • " + (target.hp / target.maxHp).ToString("P0") + " HP", ui.subtitle, 36, size: 26);
                ui.Bar(610, plateY + 12, 258, 18, target.hp / target.maxHp, StudioCanvas.C("#ff6973"));
                if (game.battle.CaptureEnabled)
                    ui.Text(94, plateY + 35, 770, CaptureHint(target).Replace(" [C]", "").Replace(" [Shift+C]", "").Replace("[C] / [Shift+C]", ""), ui.small, 30);
            }
            else
                ui.Text(16, plateY, 868, "Chạm vào một con quái để khoá mục tiêu cho cả đội", ui.small, 70, align: TextAnchor.MiddleCenter);

            int floating = 0;
            foreach (var fx in game.battle.effects)
            {
                if (fx.kind != FxKind.Text)
                    continue;
                var p = Camera.main.WorldToScreenPoint(BattleTuning.ViewPoint(fx.position, game.battle.playerX) + Vector2.up * (1 - fx.life / fx.maxLife) * 64);
                var point = CatTanksGame.ToUI(new Vector2(p.x, Screen.height - p.y));
                // Số nằm sau hai bảng HUD thì không vẽ.
                if (point.y < BattleTuning.FieldTop + 20 || point.y > Deck - 20)
                    continue;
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

        void SkillShade(float x, float y, float w, float h, string frame, float amount, bool sweep)
        {
            if (ui.dispatchOnly)
                return;
            var item = ui.GetWidget("image", x, y, w, h);
            var sprite = BattleSprite(frame);
            item.image.sprite = sprite ? sprite : ui.CatsFrame("Violet");
            item.image.overrideSprite = null;
            item.image.preserveAspect = false;
            item.image.type = Image.Type.Filled;
            if (sweep)
            {
                item.image.fillMethod = Image.FillMethod.Radial360;
                item.image.fillOrigin = (int)Image.Origin360.Top;
                item.image.fillClockwise = false;
            }
            else
            {
                item.image.fillMethod = Image.FillMethod.Vertical;
                item.image.fillOrigin = (int)Image.OriginVertical.Top;
            }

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
                return $"Kiệt sức · còn {game.battle.DazeLeft(target):0.0}s để ném " + (boss ? "Lồng trăng!" : "lồng!");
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
            if (ui.HasArt("Interface/Banners/Pause"))
                ui.Art(78, 548, 228, 228, "Interface/Banners/Pause");
            else
                ui.Art(92, 566, 200, 200, "cat-0");
            ui.Bob(3, 2.6f);
            ui.Text(310, 580, 500, "Nghỉ một chút nhé!", ui.subtitle, 40);
            ui.Text(310, 630, 500, (game.battle.classic
                ? "Thử thách trăng"
                : game.battle.arena
                ? "Đấu trường"
                : game.battle.tower
                ? $"Tháp · tầng {game.battle.stage.index}"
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
