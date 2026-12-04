using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CatTanks
{
    // Các mục con của Doanh trại, mỗi mục theo bố cục của một màn quen thuộc trong game cùng dòng
    // (chỉ lấy cách sắp xếp; art, khung và chữ vẫn là của CatTanks):
    //  • Đội hình   ← màn Formation của AFK Arena: ô vị trí ở trên, dải mèo ở dưới, chạm để xếp.
    //  • Cộng hưởng ← Resonating Crystal của AFK Arena: pha lê giữa, 5 mèo neo xếp vòng cung, hàng ô ở dưới.
    //  • Kỹ năng    ← Battle Deck của Clash Royale: bộ đang dùng ở trên, lưới bộ sưu tập, bảng chi tiết.
    //  • Pháo đài   ← Hangar/Workshop của War Robots: danh sách pháo trái, pháo lớn giữa, ô module, bảng nâng cấp phải.
    //  • Quái thú   ← kho quái kiểu Pokémon GO: thanh bộ sưu tập, lưới quái, chi tiết với Huấn luyện / Tiến hóa.
    public sealed partial class BarracksScreens : GamePart
    {
        internal const string FortView = "barracks-fort", TeamView = "barracks-team", SavesView = "barracks-saves", SkillView = "barracks-skill", PetView = "barracks-pet", CrystalView = "barracks-crystal";
        internal string teamSlot = "op-0";
        int skillSlotPick, selectedSkill, teamCatPage;
        static readonly string[] SkillCardFrames =
        {
            "Gold",
            "Violet",
            "Cyan",
            "Blue",
            "Violet",
            "Violet",
            "Blue",
            "Violet",
            "Gold",
            "Detail"
        };
        static readonly Color[] SkillCardColors =
        {
            Color.white,
            StudioCanvas.C("#ff94bf"),
            Color.white,
            StudioCanvas.C("#9ef178"),
            Color.white,
            Color.white,
            StudioCanvas.C("#b7ddff"),
            StudioCanvas.C("#ff9bd9"),
            StudioCanvas.C("#ffaf67"),
            StudioCanvas.C("#ffadba")
        };
        // MÀN DỌC: năm thẻ neo xếp vòng cung ngang hết bề rộng 900.
        static readonly Vector2[] AnchorCards =
        {
            new Vector2(15, 330),
            new Vector2(189, 262),
            new Vector2(363, 228),
            new Vector2(537, 262),
            new Vector2(711, 330)
        };
        string BarracksSectionView() => game.tab switch
        {
            TabId.Fortress => FortView,
            TabId.Squad => TeamView,
            TabId.Presets => SavesView,
            TabId.Skills => SkillView,
            TabId.Monsters => PetView,
            TabId.Nexus => CrystalView,
            _ => RosterView
        };
        void TeamTabs()
        {
            if (ui.TabButton(470, 100, 204, 64, "BỐ TRÍ", game.tab == TabId.Squad, "Interface/Cats/Tab-squad"))
            {
                game.tab = TabId.Squad;
            }

            if (ui.TabButton(682, 100, 204, 64, unlocks.FeatureOpen(FeatureId.Presets)
                ? "ĐỘI LƯU"
                : "ĐỘI LƯU · ẢI " + unlocks.FeatureStage(FeatureId.Presets), game.tab == TabId.Presets, "Interface/Cats/Tab-presets"))
            {
                game.tab = TabId.Presets;
            }

            unlocks.FeatureBadge(682, 100, 204, 64, FeatureId.Presets, label: FeatureUnlocks.LockLabel.None);
        }

        // ================= Đội hình (MÀN DỌC) =================
        // Xếp dọc: 5 tầng pháo đài → 5 ô bộ binh → ô đang chọn → lưới chọn mèo/pháo 5 cột × 2 hàng ở đáy.
        internal void TeamUI()
        {
            ui.Text(26, 108, 436, "Bố trí trước giờ xuất kích", ui.title, 55, size: 30);
            TeamTabs();
            TeamFloors();
            TeamInfantryPanel();
            bool turretSlot = teamSlot.StartsWith("tur-", StringComparison.Ordinal);
            if (ui.Button(636, 992, 234, 64, "Gỡ khỏi ô", !turretSlot && !string.IsNullOrEmpty(TeamSlotValue()), normalSpriteKey: "blue"))
            {
                SetTeamSlot("");
            }

            TeamPickerStrip(turretSlot);
        }

        void TeamFloors()
        {
            ui.Surface(16, 170, 868, 470, Color.white, catsFrame: "Roster");
            for (int i = 0; i < 5; i++)
            {
                float y = 184 + (4 - i) * 90;
                var f = game.profile.floors[i];
                bool open = i < game.profile.FloorCount;
                ui.Text(30, y + 20, 96, "Tầng " + (i + 1), ui.subtitle, 40, align: TextAnchor.MiddleLeft, size: 25);
                if (ui.IllustratedButton(128, y, 364, 80, open
                    ? game.db.Weapon(f.turret).name
                    : "Cấp " + i * 20, open
                    ? f.turret
                    : "Lock", open, selected: teamSlot == "tur-" + i))
                    teamSlot = "tur-" + i;
                bool empty = string.IsNullOrEmpty(f.cat);
                if (ui.IllustratedButton(504, y, 364, 80, !open
                    ? "Chưa mở"
                    : empty
                    ? "Ghế trống"
                    : game.db.Cat(f.cat).name, !open
                    ? "Lock"
                    : empty
                    ? "hat-0"
                    : f.cat, open, selected: teamSlot == "op-" + i, normalSpriteKey: "blue"))
                    teamSlot = "op-" + i;
            }
        }

        void TeamInfantryPanel()
        {
            ui.Surface(16, 652, 868, 322, Color.white, catsFrame: "Detail");
            ui.Text(36, 660, 640, "BỘ BINH", ui.subtitle, 36);
            int[] unlockAt =
            {
                1,
                1,
                8,
                15,
                25
            };
            for (int i = 0; i < 5; i++)
            {
                bool open = i < game.profile.SquadCount;
                string id = game.profile.squad[i];
                if (ui.IllustratedButton(32 + i * 168, 700, 160, 184, !open
                    ? "Cấp " + unlockAt[i]
                    : string.IsNullOrEmpty(id)
                    ? "Ô trống"
                    : game.db.Cat(id).name, !open
                    ? "Lock"
                    : string.IsNullOrEmpty(id)
                    ? "Interface/Barracks/Plus"
                    : id, open, content: StudioButtonLayout.Content.Tile, selected: teamSlot == "inf-" + i))
                    teamSlot = "inf-" + i;
                ui.Enlarge(22);
            }

            float specialty = game.db.B("cats.specialtyBonus");
            ui.Text(36,
                892,
                760, $"Mèo đúng chuyên môn với ô: +{specialty:0%} ATK và HP.\nChạm một ô ở trên, rồi chọn mèo ở dưới để xếp vào.",
                ui.small,
                76);
            popupUi.HelpButton(812, 896, PopupScreens.HelpTopic.Squad);
            ui.Surface(16, 986, 868, 76, Color.white, catsFrame: "Ink");
            ui.Text(34, 1004, 590, "ĐANG CHỌN: " + TeamSlotName(), ui.subtitle, 40, size: 25);
        }

        // Lưới chọn ở đáy: pháo khi đang chọn ô pháo, còn lại là mèo. 5 cột × 2 hàng, mỗi trang 10 ô.
        void TeamPickerStrip(bool turretSlot)
        {
            const float gx = 32, gy = 1136, cw = 160, ch = 214, sx = 168, sy = 226;
            ui.Surface(16, 1074, 868, 518, Color.white, catsFrame: "Ink");
            ui.Text(34, 1084, 560, turretSlot ? "THÁP PHÁO ĐANG CÓ · chạm để đổi" : "MÈO TRONG DOANH TRẠI · chạm để xếp vào ô", ui.subtitle, 40, size: 23);
            if (turretSlot)
            {
                for (int i = 0; i < game.profile.turrets.Count && i < 10; i++)
                {
                    var t = game.profile.turrets[i];
                    int floor = game.profile.floors.FindIndex(v => v.turret == t.id);
                    float x = gx + i % 5 * sx, y = gy + i / 5 * sy;
                    if (ui.IllustratedButton(x,
                        y,
                        cw,
                        ch,
                        "Cấp " + t.level,
                        t.id,
                        content: StudioButtonLayout.Content.Tile,
                        selected: TeamSlotValue() == t.id))
                        SetTeamSlot(t.id);
                    ui.Enlarge(22);
                    if (floor >= 0)
                        ui.Text(x, y + 6, cw, "Tầng " + (floor + 1), ui.small, 26, align: TextAnchor.UpperCenter);
                    popupUi.StatPill(x + 8,
                        y + 142,
                        cw - 16,
                        "<color=#ffe461>" + CatTanksGame.N(PopupScreens.WeaponDps(game.db.Weapon(t.id),
                            PopupScreens.TurretMult(t))) + "</color> /giây");
                }
            }
            else
            {
                int pages = Mathf.Max(1, (game.profile.cats.Count + 9) / 10);
                teamCatPage = Mathf.Clamp(teamCatPage, 0, pages - 1);
                if (pages > 1)
                {
                    ui.Text(636, 1075, 80, $"{teamCatPage + 1}/{pages}", ui.small, 60, align: TextAnchor.MiddleCenter);
                    if (ui.IllustratedButton(720,
                        1075,
                        74,
                        60,
                        "‹",
                        "UiBack",
                        teamCatPage > 0,
                        content: StudioButtonLayout.Content.Symbol,
                        normalSpriteKey: "blue"))
                        teamCatPage--;
                    if (ui.IllustratedButton(800,
                        1075,
                        74,
                        60,
                        "›",
                        "UiNext",
                        teamCatPage < pages - 1,
                        content: StudioButtonLayout.Content.Symbol,
                        normalSpriteKey: "blue"))
                        teamCatPage++;
                }

                for (int k = 0; k < 10; k++)
                {
                    int i = teamCatPage * 10 + k;
                    if (i >= game.profile.cats.Count)
                        break;
                    var c = game.profile.cats[i];
                    string place = TeamPlace(c.id);
                    float x = gx + k % 5 * sx, y = gy + k / 5 * sy;
                    if (ui.IllustratedButton(x,
                        y,
                        cw,
                        ch,
                        game.db.Cat(c.id).name,
                        c.id,
                        content: StudioButtonLayout.Content.Tile,
                        selected: TeamSlotValue() == c.id))
                        SetTeamSlot(c.id);
                    ui.Enlarge(22);
                    if (place != null)
                        ui.Text(x, y + 6, cw, place, ui.small, 26, align: TextAnchor.UpperCenter);
                    bool suited = game.db.Cat(c.id).specialty == (teamSlot.StartsWith("op-", StringComparison.Ordinal) ? "operator" : "infantry");
                    if (suited)
                        ui.Text(x,
                            y + 116,
                            cw,
                            "<color=#7dff8a>Hợp ô này</color>",
                            ui.hudMeta,
                            24,
                            richText: true,
                            align: TextAnchor.MiddleCenter);
                    popupUi.StatPill(x + 8, y + 142, cw - 16, $"Lv {c.level} · <color=#ffe461>{CatTanksGame.N(popupUi.CatPower(c))}</color>");
                }
            }
        }        string TeamSlotName()
        {
            int i = teamSlot[teamSlot.Length - 1] - '0';
            return teamSlot.StartsWith("tur-", StringComparison.Ordinal)
                ? $"Tháp pháo tầng {i + 1}"
                : teamSlot.StartsWith("op-", StringComparison.Ordinal)
                ? $"Mèo vận hành tầng {i + 1}"
                : $"Bộ binh {i + 1}";
        }

        string TeamSlotValue()
        {
            int i = teamSlot[teamSlot.Length - 1] - '0';
            return teamSlot.StartsWith("tur-", StringComparison.Ordinal)
                ? game.profile.floors[i].turret
                : teamSlot.StartsWith("op-", StringComparison.Ordinal)
                ? game.profile.floors[i].cat
                : game.profile.squad[i];
        }

        // Mèo đang ở đâu trong đội hình (để ghi nhãn trên dải chọn).
        string TeamPlace(string id)
        {
            int floor = game.profile.floors.FindIndex(f => f.cat == id);
            if (floor >= 0)
                return "Tầng " + (floor + 1);
            int squad = Array.IndexOf(game.profile.squad, id);
            return squad >= 0 ? "Bộ binh " + (squad + 1) : null;
        }

        void SetTeamSlot(string value)
        {
            int i = teamSlot[teamSlot.Length - 1] - '0';
            if (teamSlot.StartsWith("tur-", StringComparison.Ordinal))
            {
                if (i >= game.profile.FloorCount || string.IsNullOrEmpty(value))
                    return;
                var f = game.profile.floors[i];
                if (f.turret == value)
                    return;
                var other = game.profile.floors.Find(v => v != f && v.turret == value);
                if (other != null)
                    other.turret = f.turret;
                f.turret = value;
                game.Changed("Đã đổi pháo");
                return;
            }

            bool op = teamSlot.StartsWith("op-", StringComparison.Ordinal);
            if (op ? i >= game.profile.FloorCount : i >= game.profile.SquadCount)
            {
                game.Notify("Ô này chưa mở");
                return;
            }

            string current = op ? game.profile.floors[i].cat : game.profile.squad[i];
            if (current == value)
                return;
            // Mỗi mèo chỉ giữ một vị trí: rời chỗ cũ trước khi vào ô mới.
            if (!string.IsNullOrEmpty(value))
            {
                foreach (var f in game.profile.floors)
                    if (f.cat == value)
                        f.cat = "";
                for (int k = 0; k < game.profile.squad.Length; k++)
                    if (game.profile.squad[k] == value)
                        game.profile.squad[k] = "";
            }

            if (op)
                game.profile.floors[i].cat = value;
            else
                game.profile.squad[i] = value;
            game.Changed("Đội hình đã cập nhật");
        }

        // ================= Đội lưu (MÀN DỌC: ba đội xếp chồng) =================
        internal void SavesUI()
        {
            ui.Text(26, 108, 436, "Ba đội hình dự phòng", ui.title, 55, size: 30);
            TeamTabs();
            ui.Text(26, 168, 848, "Lưu bố trí tầng, bộ binh, kỹ năng và quái đồng hành. Nâng cấp nhân vật dùng chung giữa các đội.", ui.label, 68, size: 23);
            for (int i = 0; i < 3; i++)
            {
                float y = 240 + i * 416;
                var p = game.profile.presets[i];
                ui.Surface(16, y, 868, 404, Color.white, catsFrame: p == null ? "Detail" : "Roster");
                ui.Art(32, y + 16, 64, 64, "Interface/Cats/Tab-presets");
                ui.Text(108, y + 16, 330, "ĐỘI " + (i + 1), ui.title, 48, size: 36);
                ui.Text(108, y + 56, 330, p == null ? "Chưa lưu" : "Sẵn sàng", ui.subtitle, 32);
                // Xem nhanh: mèo vận hành và bộ binh của đội đã lưu.
                var cats = p == null
                    ? new List<string>()
                    : p.floors.Select(f => f.cat).Concat(p.squad).Where(id => !string.IsNullOrEmpty(id)).Take(8).ToList();
                if (cats.Count == 0)
                    ui.Text(32, y + 140, 836, p == null
                        ? "Bấm LƯU để ghi lại đội đang dùng."
                        : "Đội này chưa có mèo.", ui.small, 60, align: TextAnchor.UpperCenter);
                for (int k = 0; k < cats.Count; k++)
                {
                    float cx = 32 + k * 105, cy = y + 104;
                    ui.Surface(cx, cy, 98, 102, Color.white, catsFrame: "Tile");
                    ui.Art(cx + 9, cy + 7, 80, 80, cats[k]);
                }

                if (p != null)
                    ui.Text(32,
                        y + 218,
                        836,
                        "Kỹ năng: " + string.Join(", ",
                            p.skills.Where(s => !string.IsNullOrEmpty(s)).Select(s => game.db.skills.Find(d => d.id == s)?.name ?? s)),
                        ui.small,
                        66);
                if (ui.Button(32, y + 304, 400, 80, "LƯU ĐỘI HIỆN TẠI", normalSpriteKey: "blue"))
                {
                    game.profile.SavePreset(i);
                    game.Notify("Đã lưu đội " + (i + 1));
                }

                ui.Enlarge(25);
                if (ui.Button(452, y + 304, 416, 80, "DÙNG ĐỘI NÀY", p != null, true))
                {
                    game.profile.LoadPreset(i);
                    game.Changed("Đã áp dụng đội " + (i + 1));
                }

                ui.Enlarge(26);
            }
        }

        // ================= Kỹ năng =================
        // MÀN DỌC: bốn ô mang vào trận → lưới 5 cột × 2 hàng → bảng chi tiết ở đáy.
        internal void SkillDeckUI()
        {
            SectionBackdrop();
            SkillDeckSlots();

            SkillCardGrid();

            selectedSkill = Mathf.Clamp(selectedSkill, 0, game.db.skills.Count - 1);
            var pick = game.db.skills[selectedSkill];
            bool unlocked = game.profile.SkillUnlocked(pick);
            int level = SkillLevel(pick.id);
            SkillDetailPanel(pick, unlocked, level);
        }

        // Bốn ô kỹ năng mang vào trận.
        void SkillDeckSlots()
        {
            ui.Art(16, 96, 56, 58, "Interface/Cats/Tab-skills");
            ui.Text(80, 100, 560, "Kỹ năng chiến thuật", ui.title, 54, size: 36);
            popupUi.HelpButton(826, 98, PopupScreens.HelpTopic.Skills, 52);
            ui.Art(16, 160, 32, 32, "Interface/Cats/InfoIcon");
            ui.Text(56, 162, 820, "Lõi kỹ năng nhận ở ải trùm · chọn một ô, chọn kỹ năng ở dưới rồi bấm DÙNG", ui.small, 34, size: 22);
            SectionPanel(10, 200, 880, 216);
            ui.Text(28, 208, 400, "BỘ KỸ NĂNG", ui.subtitle, 36, size: 27);
            for (int slot = 0; slot < 4; slot++)
            {
                string id = game.profile.skillSlots[slot];
                var skill = game.db.skills.Find(s => s.id == id);
                float x = 24 + slot * 215;
                string caption = skill == null ? "Ô " + (slot + 1) + " · Trống" : $"[{slot + 1}] {skill.name}";
                if (ui.IllustratedButton(x, 250, 207, 152, caption, skill == null
                    ? "Interface/Barracks/Plus"
                    : "skill-" + id, content: StudioButtonLayout.Content.Tile, selected: skillSlotPick == slot))
                {
                    skillSlotPick = slot;
                    int at = game.db.skills.FindIndex(s => s.id == id);
                    if (at >= 0)
                        selectedSkill = at;
                }

                if (!ui.dispatchOnly)
                {
                    int palette = game.db.skills.IndexOf(skill);
                    if (skillSlotPick != slot && palette >= 0 && palette < SkillCardFrames.Length)
                    {
                        StudioNineSlice.Apply(ui.lastButton.image, ui.CatsFrame(SkillCardFrames[palette]), 18);
                        ui.lastButton.image.color = SkillCardColors[palette];
                    }
                }

                ui.Enlarge(23);
            }
        }

        void SkillCardGrid()
        {
            SectionPanel(10, 424, 880, 516);
            for (int i = 0; i < game.db.skills.Count && i < SkillCardFrames.Length; i++)
            {
                var skill = game.db.skills[i];
                bool open = game.profile.SkillUnlocked(skill);
                float x = 24 + i % 5 * 172, y = 438 + i / 5 * 250;
                bool selected = selectedSkill == i;
                if (SectionTile(x, y, 164, 238, skill.name, "skill-" + skill.id, selected
                    ? "Gold"
                    : SkillCardFrames[i], tint: selected
                    ? Color.white
                    : SkillCardColors[i]))
                    selectedSkill = i;
                ui.Text(x + 11, y + 10, 100, open ? "Lv " + SkillLevel(skill.id) : "KHÓA", ui.subtitle, 36, size: 24);
                int equippedSlot = Array.IndexOf(game.profile.skillSlots, skill.id);
                if (equippedSlot >= 0)
                    ui.Text(x + 96, y + 10, 57, $"[{equippedSlot + 1}]", ui.title, 34, align: TextAnchor.UpperRight, size: 24);
                if (!open)
                    ui.Art(x + 60, y + 138, 43, 47, "Lock");
            }
        }

        // Bảng ở đáy: kỹ năng đang chọn, lắp/gỡ và nâng cấp.
        void SkillDetailPanel(SkillDef pick, bool unlocked, int level)
        {
            SectionPanel(10, 948, 880, 640);
            ui.Surface(26, 964, 848, 250, Color.white, catsFrame: "Blue");
            ui.Text(42, 972, 816, pick.name, ui.title, 58, size: 44);
            ui.Art(342, 1030, 216, 142, "skill-" + pick.id);
            ui.Surface(40, 1158, 147, 44, Color.white, catsFrame: "CombatPlate");
            ui.Text(51, 1163, 125, $"Cấp {level} / 8", ui.subtitle, 37, align: TextAnchor.UpperCenter, size: 23);
            if (unlocked)
            {
                ui.Text(42, 1228, 816, $"{pick.baseCost} năng lượng · Hồi {pick.baseCd}s", ui.subtitle, 36, size: 26);
                ui.Text(42, 1270, 816, pick.duration > 0 ? $"{pick.duration}s hiệu lực" : "Kích hoạt tức thì", ui.label, 36, size: 23);
            }
            else
            {
                string requirement = pick.unlock["stage"] != null ? "ải " + pick.unlock["stage"] : "cấp " + pick.unlock["accountLevel"];
                ui.Text(42, 1228, 816, "Mở tại " + requirement, ui.label, 72, size: 26);
            }

            int inDeck = Array.IndexOf(game.profile.skillSlots, pick.id);
            if (inDeck >= 0)
            {
                if (ui.Button(26, 1326, 848, 88, $"GỠ KHỎI Ô [{inDeck + 1}]", normalSpriteKey: "blue"))
                {
                    if (game.profile.skillSlots.Count(v => !string.IsNullOrEmpty(v)) == 1)
                        game.Notify("Giữ ít nhất một kỹ năng trong đội hình");
                    else
                    {
                        game.profile.skillSlots[inDeck] = "";
                        game.Changed("Đã gỡ kỹ năng");
                    }
                }
            }
            else if (ui.Button(26, 1326, 848, 88, $"DÙNG VÀO Ô [{skillSlotPick + 1}]", unlocked, normalSpriteKey: "blue"))
            {
                game.profile.skillSlots[skillSlotPick] = pick.id;
                game.Changed("Đã đổi kỹ năng");
            }

            ui.Enlarge(27);
            if (ui.IllustratedButton(26, 1432, 848, 130, level >= 8
                ? "ĐẠT CẤP TỐI ĐA"
                : $"NÂNG CẤP · {level} LÕI", "item-skillCore", unlocked
                && level < 8, primary: true)
                && game.Pay(("skillCore", level)))
            {
                game.profile.skillLevels[pick.id] = level + 1;
                game.Changed();
            }

            ui.Enlarge(32);
        }

        int SkillLevel(string id) => game.profile.skillLevels.TryGetValue(id, out int n) ? n : 1;
        // ================= Pháo đài =================
        internal void FortWorkshopUI()
        {
            SectionBackdrop();
            FortArmorAndTurretList();

            game.selectedTurret = Mathf.Clamp(game.selectedTurret, 0, game.profile.turrets.Count - 1);
            var turret = game.profile.turrets[game.selectedTurret];
            var weapon = game.db.Weapon(turret.id);
            int cap = 40 + 8 * turret.stars;
            TurretShowcase(turret);

            TurretUpgradePanel(turret, weapon, cap);
        }

        // MÀN DỌC: giáp pháo đài ở trên cùng; danh sách pháo là dải 5 cột × 2 hàng nằm dưới bệ trưng bày.
        void FortArmorAndTurretList()
        {
            int hpCost = Mathf.FloorToInt(400 * Mathf.Pow(game.profile.hpLevel, 1.4f));
            SectionPanel(10, 100, 880, 180);
            ui.Art(24, 130, 200, 61, "fortress-chassis");
            ui.Text(236,
                110,
                640, $"PHÁO ĐÀI · HP {CatTanksGame.N(game.profile.BattleMaxHp(game.db))} · {game.profile.FloorCount}/5 tầng",
                ui.subtitle,
                39,
                size: 26);
            ui.Text(236, 150, 640, $"Giáp cấp {game.profile.hpLevel} · mèo ra trận +{CatTanksGame.N(game.profile.CrewHp(game.db))} HP", ui.small, 34, size: 22);
            popupUi.HelpButton(822, 106, PopupScreens.HelpTopic.Fortress, 50);
            if (ui.IllustratedButton(236,
                194,
                636,
                72, $"GIA CỐ · {CatTanksGame.N(hpCost)} xu",
                "Gear",
                game.profile.hpLevel < 240,
                normalSpriteKey: "blue")
                && game.Pay(("coins", hpCost)))
            {
                game.profile.hpLevel++;
                game.profile.Track("upgrade");
                game.Changed("Pháo đài được gia cố");
            }

            ui.Enlarge(26);
            SectionPanel(10, 762, 880, 262);
            for (int i = 0; i < game.profile.turrets.Count && i < 10; i++)
            {
                var item = game.profile.turrets[i];
                float x = 24 + i % 5 * 172, y = 776 + i / 5 * 120;
                if (SectionTile(x, y, 164, 111, "Cấp " + item.level, item.id, game.selectedTurret == i ? "Cyan" : "Tile"))
                    game.selectedTurret = i;
                ui.Stars(x + 8, y + 6, 16, item.stars);
            }
        }

        // Pháo đang chọn trên bệ và hai ô chim chiến.
        void TurretShowcase(OwnedTurret turret)
        {
            // MÀN DỌC: pháo ở giữa, hai ô chim chiến hai bên.
            ui.Art(161, 560, 578, 135, "Interface/Barracks/Podium");
            ui.Art(211, 332, 478, 301, turret.id);
            int floor = game.profile.floors.FindIndex(v => v.turret == turret.id);
            ui.Surface(264, 700, 373, 49, Color.white, catsFrame: "CombatPlate");
            // Chim chỉ ra trận cùng pháo đang đặt ở một tầng đã mở, nên báo rõ khi pháo này không ra trận.
            bool fielded = floor >= 0 && floor < game.profile.FloorCount;
            ui.Text(273, 704, 355, fielded
                ? $"ĐANG LẮP Ở TẦNG {floor + 1}"
                : floor >= 0
                ? $"TẦNG {floor + 1} KHÓA · chim không ra trận"
                : "CHƯA LẮP · chim không ra trận", ui.title, 38, align: TextAnchor.UpperCenter, size: 23);
            for (int slot = 0; slot < 2; slot++)
            {
                string id = turret.modules[slot];
                bool empty = string.IsNullOrEmpty(id);
                float x = slot == 0 ? 12 : 698;
                if (SectionTile(x, 340, 190, 201, empty
                    ? $"Lắp chim {slot + 1}"
                    : game.db.Weapon(id).name, empty
                    ? "Interface/Barracks/Plus"
                    : id, "Tile"))
                {
                    var options = new[]
                    {
                        ""
                    }.Concat(game.profile.modules).ToArray();
                    int chosen = slot;
                    // Chim chiến ăn theo cấp và sao của tháp pháo này (Battle.cs), nên số trên thẻ đã nhân hệ số đó.
                    float mult = PopupScreens.TurretMult(turret);
                    var fitted = empty ? null : game.db.Weapon(id);
                    float fittedDps = fitted == null ? 0 : PopupScreens.WeaponDps(fitted, mult);
                    var infos = options.Select(v =>
                    {
                        if (string.IsNullOrEmpty(v))
                            return new PickInfo().Row(PopupScreens.StatPower, "0 /giây", -fittedDps);
                        var w = game.db.Weapon(v);
                        var info = new PickInfo
                        {
                            current = v == id,
                            foot = PopupScreens.WeaponTraits(w)
                        };
                        info.Row(PopupScreens.StatAtk, PopupScreens.WeaponShot(w, mult), fitted != null
                            && fitted.count == w.count
                            ? (w.damage - fitted.damage) * mult
                            : (float? )null);
                        info.Row(PopupScreens.StatSpeed, $"{w.rate:0.##}s", fitted == null
                            ? (float? )null
                            : fitted.rate - w.rate, fitted == null
                            || Mathf.Approximately(fitted.rate, w.rate)
                            ? null
                            : w.rate < fitted.rate
                            ? "nhanh hơn"
                            : "chậm hơn");
                        info.Row(PopupScreens.StatPower,
                            CatTanksGame.N(PopupScreens.WeaponDps(w, mult)) + " /giây",
                            PopupScreens.WeaponDps(w, mult) - fittedDps);
                        return info;
                    });
                    string header = fitted == null
                        ? null
                        : $"ĐANG LẮP   {fitted.name}      {PopupScreens.WeaponShot(fitted, mult)} sát thương      {fitted.rate:0.##} giây/phát      {CatTanksGame.N(fittedDps)} sát thương/giây";
                    popupUi.Pick("Chọn chim " + (slot + 1), options.Select(v => string.IsNullOrEmpty(v) ? "Gỡ chim" : game.db.Weapon(v).name), at =>
                    {
                        EquipModule(turret, chosen, options[at]);
                        game.Changed("Đã đổi chim");
                    }, options.Select(v => string.IsNullOrEmpty(v) ? "Interface/Barracks/Plus" : v), infos, header);
                }

                ui.Text(x + 8, 347, 174, $"CHIM {slot + 1}", ui.subtitle, 33, align: TextAnchor.UpperCenter, size: 22);
            }
        }

        // MÀN DỌC: bảng ở đáy — tên pháo, nâng sao và nâng cấp.
        void TurretUpgradePanel(OwnedTurret turret, Weapon weapon, int cap)
        {
            SectionPanel(10, 1032, 880, 556);
            ui.Text(30, 1044, 560, weapon.name, ui.title, 60, size: 40);
            ui.Stars(30, 1106, 34, turret.stars, 5);
            ui.Text(600, 1056, 270, $"Cấp {turret.level} / {cap}", ui.subtitle, 39, align: TextAnchor.UpperRight, size: 29);
            string roles = BattleTheme.Roles(weapon, game.db);
            ui.Text(30, 1150, 840, (roles == "" ? "" : "Khắc chế: " + roles + "\n") + weapon.description, ui.small, 84, size: 22);
            int coin = Mathf.FloorToInt(60 * Mathf.Pow(turret.level, 1.4f)), dust = Mathf.FloorToInt(30 * Mathf.Pow(turret.level, 1.3f));
            int starCoin = 200 * (turret.stars + 1), starStone = 5 + 5 * turret.stars;
            if (ui.Button(26, 1240, 848, 70, turret.stars < 5
                ? "NÂNG SAO · " + game.Cost(("coins", starCoin), ("forgeStone", starStone))
                : "ĐÃ ĐỦ 5 SAO", turret.stars < 5)
                && game.Pay(("coins", starCoin), ("forgeStone", starStone)))
            {
                turret.stars++;
                game.Changed("Đã nâng sao pháo");
            }

            ui.Enlarge(25);
            ui.Surface(26, 1326, 848, 246, Color.white, catsFrame: "CombatPlate");
            ui.Art(44, 1342, 44, 44, StudioCanvas.RewardIcon(ResourceId.Coins));
            ui.Text(96, 1348, 150, CatTanksGame.N(coin), ui.subtitle, 40, size: 29);
            ui.Art(260, 1342, 44, 44, "item-spiritDust");
            ui.Text(312, 1348, 160, CatTanksGame.N(dust), ui.subtitle, 40, size: 29);
            ui.Text(480, 1350, 376, turret.level >= cap
                ? "Cần nâng sao để tăng giới hạn cấp"
                : $"Cấp {turret.level} → {turret.level + 1}", ui.small, 38, align: TextAnchor.UpperRight, size: 22);
            if (ui.Button(42, 1408, 816, 144, "NÂNG CẤP", turret.level < cap
                && game.profile.Get(ResourceId.Coins) >= coin
                && game.profile.Get(ResourceId.SpiritDust) >= dust, true)
                && game.Pay(("coins", coin), ("spiritDust", dust)))
            {
                turret.level++;
                game.profile.Track("upgrade");
                game.Changed();
            }

            ui.Enlarge(35);
        }

        // ================= Quái thú (kho quái) =================
        // MÀN DỌC: lồng → ô đồng hành → bộ sưu tập → lưới quái 5 cột → chi tiết ở đáy.
        internal void PetStorageUI()
        {
            PetStorageHeader();
            // Ba ô đồng hành.
            PetCompanionSlots();

            // Bộ sưu tập: thanh tới mốc kế tiếp.
            int[] marks =
            {
                5,
                10,
                15,
                20
            };
            int claimable = marks.FirstOrDefault(n => game.profile.pets.Count >= n && !game.profile.collectionClaimed.Contains(n));
            int next = marks.FirstOrDefault(n => !game.profile.collectionClaimed.Contains(n));
            ui.Surface(16, 410, 868, 96, Color.white, catsFrame: "Ink");
            ui.Text(32, 416, 420, $"BỘ SƯU TẬP {game.profile.pets.Count}/20", ui.subtitle, 36);
            ui.Bar(32, 458, 380, 18, next > 0 ? Mathf.Clamp01(game.profile.pets.Count / (float)next) : 1, ui.cyan);
            ui.Text(428, 450, 180, next > 0 ? "Mốc " + next + " loài" : "Đã đủ mốc", ui.small, 30);
            if (ui.Button(624, 424, 244, 68, claimable > 0 ? "NHẬN THƯỞNG" : "CHƯA ĐẠT", claimable > 0, claimable > 0))
            {
                game.profile.collectionClaimed.Add(claimable);
                game.profile.Grant(game.db.balance["monsters"]["rewards"][claimable.ToString()].ToObject<Dictionary<string, int>>());
                game.Changed("Đã nhận thưởng bộ sưu tập");
            }

            // Lưới quái và chi tiết.
            ui.Surface(16, 516, 868, 470, Color.white, catsFrame: "Roster");
            ui.Surface(16, 996, 868, 490, Color.white, catsFrame: "Detail");
            if (game.profile.pets.Count == 0)
            {
                ui.Text(48,
                    690,
                    804,
                    "Chưa có quái. Mở lồng ở trên hoặc làm yếu mục tiêu rồi ném lồng trong trận để bắt quái đầu tiên.",
                    ui.label,
                    100,
                    align: TextAnchor.UpperCenter);
                ui.Text(48, 1210, 804, "Chọn một quái để xem chi tiết.", ui.label, 60, align: TextAnchor.UpperCenter);
                return;
            }

            game.scroll = ui.BeginScroll(new Rect(28, 528, 844, 446),
                game.scroll,
                new Rect(0, 0, 836, Mathf.Ceil(game.profile.pets.Count / 4f) * 176));
            for (int i = 0; i < game.profile.pets.Count; i++)
            {
                var p = game.profile.pets[i];
                float x = i % 4 * 210, y = i / 4 * 176;
                if (ui.IllustratedButton(x,
                    y,
                    202,
                    166,
                    game.db.Monster(p.id).name,
                    p.id,
                    content: StudioButtonLayout.Content.Tile,
                    selected: game.selectedPet == i))
                    game.selectedPet = i;
                ui.Enlarge(23);
                ui.Text(x + 10, y + 4, 90, "Lv " + p.level, ui.subtitle, 36, size: 25);
                ui.Stars(x + 194 - p.stars * 20, y + 10, 19, p.stars);
            }

            ui.EndScroll();
            game.selectedPet = Mathf.Clamp(game.selectedPet, 0, game.profile.pets.Count - 1);
            var chosenPet = game.profile.pets[game.selectedPet];
            ui.Text(40, 1008, 820, game.db.Monster(chosenPet.id).name, ui.title, 56, size: 34);
            ui.Art(40, 1066, 270, 208, chosenPet.id);
            ui.Text(330,
                1070,
                538, $"Cấp {chosenPet.level} · {chosenPet.stars}★ · Tiến hóa {chosenPet.evolution}/2 · Mảnh {chosenPet.shards}\nĐặc tính: {TraitName(chosenPet.trait)}\nTư chất HP {chosenPet.ivs[0]} · ATK {chosenPet.ivs[1]} · DEF {chosenPet.ivs[2]} · SPD {chosenPet.ivs[3]}",
                ui.small,
                110);
            int chow = Mathf.FloorToInt(12 * Mathf.Pow(chosenPet.level, 1.3f));
            int shards = new[]
            {
                20,
                40,
                80,
                160,
                280,
                0
            }[chosenPet.stars];
            if (ui.Button(330, 1200, 264, 64, "Nâng sao · " + shards, chosenPet.stars < 5, normalSpriteKey: "blue"))
            {
                if (chosenPet.shards >= shards)
                {
                    chosenPet.shards -= shards;
                    chosenPet.stars++;
                    game.Changed();
                }
                else
                    game.Notify("Thiếu mảnh quái");
            }

            if (ui.Button(604, 1200, 264, 64, "Tiến hóa", chosenPet.evolution < 2, normalSpriteKey: "blue"))
            {
                bool first = chosenPet.evolution == 0;
                int need = first ? 50 : 100;
                if (chosenPet.stars >= (first ? 3 : 5) && chosenPet.level >= (first ? 40 : 80) && chosenPet.shards >= need)
                {
                    chosenPet.shards -= need;
                    chosenPet.evolution++;
                    game.Changed();
                }
                else
                    game.Notify(first ? "Cần 3★, cấp 40 và 50 mảnh" : "Cần 5★, cấp 80 và 100 mảnh");
            }

            if (ui.Button(32, 1310, 836, 140, $"HUẤN LUYỆN · {chow} thức ăn", chosenPet.level < 20 + 16 * chosenPet.stars, true))
            {
                if (game.Pay(("monsterChow", chow)))
                {
                    chosenPet.level++;
                    game.profile.Track("upgrade");
                    game.Changed();
                }
            }

            ui.Enlarge(30);
        }

        static string TraitName(string trait) => trait switch
        {
            "swift" => "Nhanh nhẹn (+8% SPD)",
            "brutal" => "Hung hãn (+8% ATK)",
            "sturdy" => "Lì đòn (+8% HP)",
            "gifted" => "Thiên phú (+8% DEF)",
            _ => "không có"
        };

        void PetStorageHeader()
        {
            ui.Surface(16, 104, 868, 176, Color.white, catsFrame: "Ink");
            // Có tranh hang quái thì thu hai nút lồng lại, chừa góc phải cho bầy quái trong tranh.
            bool den = ui.HasArt("Interface/Banners/Monsters");
            float cageW = den ? 296 : 410;
            if (den)
                ui.Art(20, 108, 860, 168, "Interface/Banners/Monsters");
            popupUi.HelpButton(den ? 590 : 816, 112, PopupScreens.HelpTopic.Pets, 52);
            ui.Text(32, 108, 836, "Hang quái đồng hành", ui.title, 50, size: 34);
            ui.Text(32,
                156,
                770, $"{game.profile.Get(ResourceId.MonsterChow)} thức ăn · quái bắt được trong trận sẽ về đây",
                ui.small,
                30);
            if (ui.IllustratedButton(32,
                192,
                cageW,
                76, $"Lồng thú ×{game.profile.Get(ResourceId.BeastCage)}",
                "item-beastCage",
                game.profile.Get(ResourceId.BeastCage) > 0))
                OpenCage(false);
            ui.Enlarge(25);
            if (ui.IllustratedButton(den ? 340 : 458,
                192,
                cageW,
                76, $"Lồng trăng ×{game.profile.Get(ResourceId.MoonCage)}",
                "item-moonCage",
                game.profile.Get(ResourceId.MoonCage) > 0,
                true))
                OpenCage(true);
            ui.Enlarge(25);
        }

        // Ba ô đồng hành ra trận.
        void PetCompanionSlots()
        {
            ui.Surface(16, 290, 868, 110, Color.white, catsFrame: "Detail");
            for (int slot = 0; slot < 3; slot++)
            {
                var pet = game.profile.pets.Find(p => p.id == game.profile.petSlots[slot]);
                bool open = slot < game.profile.PetCount;
                string caption = !open
                    ? (slot == 0 ? "Cần có quái" : slot == 1 ? "5 loài / cấp 10" : "10 loài / cấp 25")
                    : pet == null
                    ? $"Đồng hành {slot + 1}: trống"
                    : game.db.Monster(pet.id).name;
                if (ui.IllustratedButton(30 + slot * 282, 304, 276, 82, caption, !open
                    ? "Lock"
                    : pet == null
                    ? "item-beastCage"
                    : pet.id, open, normalSpriteKey: "blue"))
                {
                    var choices = new[]
                    {
                        ""
                    }.Concat(game.profile.pets.Select(p => p.id).Where(id => !game.profile.petSlots.Contains(id)
                        || id == game.profile.petSlots[slot])).ToArray();
                    int chosen = slot;
                    // Chỉ số thật khi ra trận (Profile.PetStats: cấp, sao, tiến hoá, IV, đặc tính); chênh lệch so với quái đang ở ô này.
                    var worn = pet == null ? null : game.profile.PetStats(pet, game.db);
                    float Had(string key) => worn == null ? 0 : worn[key];
                    var infos = choices.Select(v =>
                    {
                        var p = game.profile.pets.Find(q => q.id == v);
                        if (p == null)
                            return new PickInfo().Row(PopupScreens.StatHp, "0", -Had("maxHp")).Row(PopupScreens.StatAtk, "0", -Had("atk"));
                        var s = game.profile.PetStats(p, game.db);
                        var gun = game.db.monsterBook.First(m => (string)m["speciesId"] == p.id)["weapon"];
                        return new PickInfo
                        {
                            current = p == pet,
                            foot = $"Lv {p.level} · {(string)gun["name"]} · tầm {CatTanksGame.N((float)gun["range"])}"}.Row(PopupScreens.StatHp,
                                CatTanksGame.N(s["maxHp"]),
                                s["maxHp"] - Had("maxHp")).Row(PopupScreens.StatAtk,
                                CatTanksGame.N(s["atk"]),
                                s["atk"] - Had("atk")).Row(PopupScreens.StatDef,
                                CatTanksGame.N(s["def"]),
                                s["def"] - Had("def"));
                    });
                    string header = pet == null
                        ? null
                        : $"ĐANG ĐI CÙNG   {game.db.Monster(pet.id).name} Lv {pet.level}      HP {CatTanksGame.N(Had("maxHp"))}      ATK {CatTanksGame.N(Had("atk"))}      DEF {CatTanksGame.N(Had("def"))}";
                    popupUi.Pick("Chọn quái đồng hành", choices.Select(v => string.IsNullOrEmpty(v) ? "Để trống" : game.db.Monster(v).name), at =>
                    {
                        game.profile.petSlots[chosen] = choices[at];
                        game.Changed("Đã đổi đồng hành");
                    }, choices.Select(v => string.IsNullOrEmpty(v) ? "item-beastCage" : v), infos, header);
                }

                ui.Enlarge(22);
            }
        }

        // ================= Cộng hưởng =================
        internal void CrystalUI()
        {
            var anchors = game.profile.cats.OrderByDescending(c => c.level).Take(5).ToList();
            for (int i = 0; i < game.profile.nexus.Length; i++)
                if (anchors.Any(c => c.id == game.profile.nexus[i]))
                    game.profile.nexus[i] = "";
            int level = anchors.Count == 5 ? anchors.Min(c => c.level) : 0;
            SectionBackdrop();
            // MÀN DỌC: vòng cung 5 thẻ neo ở trên, pha lê và cấp ở giữa, 8 ô cộng hưởng 4×2 ở dưới.
            ui.Art(16, 100, 50, 49, "Interface/Barracks/Moon");
            ui.Text(76, 101, 540, "Cộng hưởng ánh trăng", ui.title, 53, size: 36);
            ui.Text(76, 152, 800, "5 mèo cấp cao nhất làm neo", ui.small, 33, size: 22);
            ui.Art(10, 196, 880, 208, "Interface/Barracks/ResonanceArc");
            ui.Art(4, 480, 892, 239, "Interface/Barracks/Podium");
            for (int i = 0; i < AnchorCards.Length; i++)
            {
                var cat = i < anchors.Count ? anchors[i] : null;
                float x = AnchorCards[i].x, y = AnchorCards[i].y;
                ui.Surface(x, y, 174, 188, Color.white, catsFrame: cat == null ? "CombatPlate" : "Violet");
                if (cat != null)
                {
                    ui.Art(x + 21, y + 12, 132, 111, cat.id);
                    ui.Text(x + 7, y + 118, 160, game.db.Cat(cat.id).name, ui.subtitle, 37, align: TextAnchor.UpperCenter, size: 23);
                    ui.Text(x + 7, y + 147, 160, $"Cấp {cat.level}", ui.title, 35, align: TextAnchor.UpperCenter, size: 22);
                }
                else
                {
                    ui.Art(x + 58, y + 37, 58, 65, "Lock");
                    ui.Text(x + 7, y + 121, 160, "Cần thêm mèo", ui.small, 44, align: TextAnchor.UpperCenter, size: 22);
                }
            }

            ui.Art(368, 430, 164, 169, "item-soulEssence");
            ui.Text(250, 606, 400, "CẤP CỘNG HƯỞNG", ui.subtitle, 43, align: TextAnchor.UpperCenter, size: 30);
            ui.Surface(352, 645, 196, 62, Color.white, catsFrame: "Violet");
            ui.Text(363, 638, 174, level.ToString(), ui.title, 67, align: TextAnchor.UpperCenter, size: 54);
            SectionPanel(10, 730, 880, 570);
            ui.Art(28, 746, 45, 45, "Interface/Cats/Tab-nexus");
            ui.Text(86, 750, 780, $"Ô CỘNG HƯỞNG · {game.profile.NexusSlots}/8 ô mở", ui.subtitle, 44, size: 28);
            for (int i = 0; i < 8; i++)
            {
                float x = 30 + i % 4 * 212, y = 804 + i / 4 * 200;
                string current = game.profile.nexus[i];
                bool open = i < game.profile.NexusSlots, empty = string.IsNullOrEmpty(current);
                if (SectionTile(x, y, 204, 190, !open
                    ? "Chưa mở"
                    : empty
                    ? "Trống"
                    : game.db.Cat(current).name, !open
                    ? "Lock"
                    : empty
                    ? "item-soulEssence"
                    : current, empty
                    || !open
                    ? "Tile"
                    : "Violet", open))
                {
                    var options = new[]
                    {
                        ""
                    }.Concat(game.profile.cats.Where(c => !anchors.Contains(c)
                        && (!game.profile.nexus.Contains(c.id) || c.id == current)).Select(c => c.id)).ToArray();
                    int chosen = i;
                    // Cấp gốc của mèo và lực chiến hiện tại; chênh lệch lực chiến so với mèo đang ở ô này.
                    var seated = empty ? null : game.profile.cats.Find(c => c.id == current);
                    float seatedPower = seated == null ? 0 : popupUi.CatPower(seated);
                    var infos = options.Select(id =>
                    {
                        var c = game.profile.cats.Find(v => v.id == id);
                        if (c == null)
                            return new PickInfo().Row(PopupScreens.StatPower, "0", -seatedPower);
                        return new PickInfo
                        {
                            current = c == seated,
                            foot = game.db.Cat(id).specialty == "operator" ? "Giỏi vận hành pháo" : "Giỏi bộ binh"
                        }.Row("Interface/Cats/CatDetailStar",
                            "Cấp " + c.level).Row(PopupScreens.StatPower,
                            CatTanksGame.N(popupUi.CatPower(c)),
                            popupUi.CatPower(c) - seatedPower);
                    });
                    popupUi.Pick("Chọn mèo Cộng hưởng", options.Select(id => string.IsNullOrEmpty(id) ? "Để trống ô" : game.db.Cat(id).name), at =>
                    {
                        game.profile.nexus[chosen] = options[at];
                        game.Changed("Đã cập nhật Cộng hưởng");
                    }, options.Select(id => string.IsNullOrEmpty(id) ? "item-soulEssence" : id), infos, seated == null
                        ? null
                        : $"ĐANG Ở Ô NÀY   {game.db.Cat(current).name}      Cấp {seated.level}      Lực chiến {CatTanksGame.N(seatedPower)}");
                }
            }

            popupUi.HelpButton(826, 98, PopupScreens.HelpTopic.Nexus, 52);
            ui.Art(28, 1214, 31, 31, "Interface/Cats/InfoIcon");
            ui.Text(70,
                1212,
                800,
                "Thêm ô khi vượt ải " + string.Join(" / ",
                    Profile.NexusUnlockStages()) + ". Mèo trong ô nhận cấp của neo thấp nhất, giới hạn theo bậc; không tiêu XP.",
                ui.small,
                82,
                size: 22);
        }

        // Mỗi chim chỉ đậu ở một ô: gỡ khỏi ô cũ (của mọi pháo) trước khi lắp vào ô mới.
        void EquipModule(OwnedTurret turret, int slot, string id)
        {
            if (!string.IsNullOrEmpty(id))
                foreach (var t in game.profile.turrets)
                    for (int k = 0; k < t.modules.Length; k++)
                        if (t.modules[k] == id)
                            t.modules[k] = "";
            turret.modules[slot] = id;
        }

        void SectionBackdrop() => ui.Art(-972, 0, 2844, 1600, "Interface/Barracks/Hangar");
        // MÀN DỌC: thanh trên của trang con — Quay lại, tiêu đề, 3 ví thu gọn, nút Cài đặt chỉ còn hình.
        internal void BarracksSectionChrome()
        {
            ui.Surface(0, 0, 900, 92, Color.white, catsFrame: "Header");
            if (ui.IllustratedButton(6, 6, 90, 78, "‹", "UiBack", primary: true, content: StudioButtonLayout.Content.Symbol))
                hubUi.StepBack();
            tutorial.GuideButton("back");
            ui.Text(102, 3, 262, hubUi.PageTitle, ui.title, 77, align: TextAnchor.MiddleLeft, size: 40);
            SectionWallet(370, "coins", "XU");
            SectionWallet(502, "gem", "NGỌC");
            SectionWallet(634, "summonScroll", "VÉ");
            if (ui.IllustratedButton(768, 6, 126, 78, "Cài đặt", "Interface/Cats/SettingsIcon", normalSpriteKey: "blue", content: StudioButtonLayout.Content.Symbol))
                game.modal = ModalId.Settings;
        }

        void SectionWallet(float x, string resource, string caption)
        {
            ui.Surface(x, 11, 126, 66, Color.white, catsFrame: "CombatPlate");
            ui.Art(x + 4, 19, 46, 50, StudioCanvas.RewardIcon(resource));
            // Ví đổi số: icon nảy, số chạy dần.
            ui.PunchOnChange(game.profile.Get(resource), .3f);
            ui.Text(x + 52, 11, 70, StudioCanvas.CompactNumber(Mathf.RoundToInt(ui.Rolling("wallet-" + resource, game.profile.Get(resource)))), ui.subtitle, 66, align: TextAnchor.MiddleLeft, size: 26);
        }

        void SectionPanel(float x, float y, float width, float height) => ui.Surface(x, y, width, height, Color.white, catsFrame: "BarracksFrame");
        bool SectionTile(float x,
            float y,
            float width,
            float height,
            string caption,
            string icon,
            string frame,
            bool enabled = true,
            Color? tint = null)
        {
            bool clicked = ui.IllustratedButton(x, y, width, height, caption, icon, enabled, content: StudioButtonLayout.Content.Tile);
            if (ui.dispatchOnly)
                return clicked;
            StudioNineSlice.Apply(ui.lastButton.image, ui.CatsFrame(frame), 18);
            ui.lastButton.image.color = tint ?? Color.white;
            ui.Enlarge(height > 180 ? 22 : 20);
            return clicked;
        }
    }
}
