using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace CatTanks
{
    // Dấu hiệu vẽ đè lên lối vào: khóa (tính năng chưa mở) và chấm đỏ (có việc để làm).
    public sealed partial class FeatureUnlocks : GamePart
    {
        internal enum LockLabel
        {
            None,
            Short,
            Long
        }

        // Ảnh trang trí không bắt chạm, để nút bên dưới vẫn nhận chạm và hiện toast.
        // Lệch 0.25 để định danh widget không trùng với ảnh khác đặt đúng toạ độ này.
        Image Decal(float x, float y, float w, float h, Sprite sprite, Color color)
        {
            var item = ui.GetWidget("image", x + .25f, y + .25f, w, h, true);
            item.image.sprite = sprite;
            item.image.type = Image.Type.Simple;
            item.image.preserveAspect = sprite != null;
            item.image.color = color;
            item.image.raycastTarget = false;
            item.image.enabled = true;
            return item.image;
        }

        static readonly Color LockShade = new Color(.08f, .05f, .19f, .62f);
        static readonly Color LabelPlate = new Color(.08f, .05f, .19f, .94f);
        // Gọi ngay sau khi vẽ nút. Khóa thì phủ mờ + ổ khóa + nhãn mốc; mở thì vẽ chấm đỏ nếu cần.
        internal void FeatureBadge(float x, float y, float w, float h, string id, bool dot = false, LockLabel label = LockLabel.Short)
        {
            if (ui.dispatchOnly || ui.authoringUi)
                return;
            if (FeatureOpen(id))
            {
                RedDot(x, y, w, dot || FeatureNew(id));
                return;
            }

            Decal(x + 3, y + 3, w - 6, h - 6, null, LockShade);
            float s = Mathf.Clamp(h * .45f, 26, 56);
            Decal(x + w - s - 4, y - 8, s, s, ui.ResourceArt("Interface/IconRefresh/Lock"), Color.white);
            if (label == LockLabel.None)
                return;
            string value = label == LockLabel.Long ? FeatureLockText(id) : "Ải " + FeatureStage(id);
            float pw = label == LockLabel.Long ? 156 : 78, px = x + (w - pw) / 2, py = y + h - 36;
            Decal(px, py, pw, 30, null, LabelPlate);
            ui.Text(px + .25f, py + .25f, pw, "<color=#ffe461>" + value + "</color>", ui.small, 30, true, true, TextAnchor.MiddleCenter, 22);
        }

        // Thẻ công trình ở Thành mèo: ổ khóa lớn giữa thẻ, mốc mở đã có ở dòng trạng thái phía trên.
        internal void TownCardBadge(Rect card, string id, bool dot)
        {
            if (ui.dispatchOnly || ui.authoringUi)
                return;
            float x = card.x * TownScreens.TownArtworkX, y = card.y * TownScreens.TownArtworkY, w = card.width * TownScreens.TownArtworkX, h = card.height * TownScreens.TownArtworkY;
            if (FeatureOpen(id))
            {
                RedDot(x + 14, y + 22, w - 28, dot || FeatureNew(id));
                return;
            }

            Decal(x + 14, y + 14, w - 28, h - 28, null, LockShade);
            Decal(x + w / 2 - 70, y + h / 2 - 90, 140, 140, ui.ResourceArt("Interface/IconRefresh/Lock"), Color.white);
        }

        // Thanh điều hướng đáy: 0 Thành mèo, 1 Đấu trường, 2 Hành quân, 3 Doanh trại, 4 Nhiệm vụ.
        internal void NavBadge(int index, float x, float y, float w, float h)
        {
            if (ui.dispatchOnly || ui.authoringUi)
                return;
            game.profile.RefreshDay();
            switch (index)
            {
                case 0:
                    FeatureBadge(x, y, w, h, FeatureId.Town, DotTown);
                    break;
                case 1:
                    FeatureBadge(x, y, w, h, FeatureId.Arena);
                    break;
                case 3:
                    FeatureBadge(x, y, w, h, null, DotBarracks);
                    break;
                case 4:
                    FeatureBadge(x, y, w, h, FeatureId.Quests, DotQuests);
                    break;
            }
        }

        // Chấm đỏ ở góc trên phải của một nút.
        internal void RedDot(float x, float y, float w, bool on)
        {
            if (!on || ui.dispatchOnly || ui.authoringUi)
                return;
            var sprite = ui.ResourceArt("Interface/Cats/RedDot");
            Decal(x + w - 24, y - 6, 30, 30, sprite, sprite ? Color.white : new Color(1f, .23f, .31f));
        }

        // ---- Khi nào có chấm đỏ ----
        // Quy tắc (04/12/2026): chấm đỏ chỉ sáng khi có thứ NHẬN ĐƯỢC NGAY (thưởng đang chờ, lồng mở được) hoặc một
        // tính năng vừa mở mà người chơi chưa vào lần nào. Việc "có thể làm" nhưng không có thưởng chờ sẵn
        // (còn vé gọi mèo, mèo đủ tài nguyên lên cấp, chưa đánh đấu trường hôm nay) không còn chấm, vì chúng gần như
        // lúc nào cũng đúng và làm chấm đỏ mất nghĩa.
        // Rương AFK: đợi đủ 30 phút, vì mốc 60 giây của nút NHẬN sẽ làm chấm gần như luôn sáng.
        internal bool DotAfk => FeatureOpen(FeatureId.Afk) && Profile.Now - game.profile.lastIdle >= 1800;

        internal bool CanLevelCat(OwnedCat cat) => cat.level < (int)game.db.balance["ascension"]["levelCaps"][cat.tier]
            && !game.profile.nexus.Contains(cat.id)
            && game.profile.Get(ResourceId.Coins) >= Mathf.FloorToInt(80 * Mathf.Pow(cat.level, 1.45f))
            && game.profile.Get(ResourceId.CatXp) >= Mathf.FloorToInt(25 * Mathf.Pow(cat.level, 1.22f));
        // Ô kỹ năng còn trống trong khi có kỹ năng đã mở: chỉ chấm ở ô Kỹ năng trong Doanh trại, không đẩy lên thanh điều hướng.
        internal bool DotSkills => FeatureOpen(FeatureId.Skills)
            && game.profile.skillSlots.Any(string.IsNullOrEmpty)
            && game.db.skills.Any(s => game.profile.SkillUnlocked(s) && !game.profile.skillSlots.Contains(s.id));

        static readonly int[] CollectionMarks =
        {
            5,
            10,
            15,
            20
        };
        internal bool DotMonsters => FeatureOpen(FeatureId.Monsters)
            && (game.profile.Get(ResourceId.BeastCage) > 0
                || game.profile.Get(ResourceId.MoonCage) > 0
                || CollectionMarks.Any(n => game.profile.pets.Count >= n && !game.profile.collectionClaimed.Contains(n)));

        bool DotQuests => FeatureOpen(FeatureId.Quests) && (DailyChestReady || QuestIds.Any(QuestReady));

        // Chấm ở nút cha trên thanh điều hướng gom từ các mục con.
        bool DotBarracks => DotMonsters
            || AnyFeatureNew(FeatureId.Skills, FeatureId.Fortress, FeatureId.Monsters, FeatureId.Nexus, FeatureId.Presets);

        bool DotTown => FeatureOpen(FeatureId.Town) && AnyFeatureNew(FeatureId.Town, FeatureId.Shop, FeatureId.Summon);

        // ---- Nhiệm vụ ngày (dùng chung cho bảng nhiệm vụ và chấm đỏ) ----
        internal static readonly string[] QuestIds =
        {
            "idle",
            "wins",
            "upgrade",
            "capture",
            "pvp"
        };
        static int QuestNeed(string id) => id == "wins" ? 3 : 1;
        internal static string QuestFeature(string id) => id switch
        {
            "idle" => "afk",
            "capture" => "monsters",
            "pvp" => "arena",
            _ => null
        };
        // Nhiệm vụ của tính năng còn khóa không tính vào rương ngày, nếu không người chơi mới không bao giờ mở được rương.
        internal bool QuestCounts(string id) => FeatureOpen(QuestFeature(id));
        bool QuestReady(string id) => QuestCounts(id)
            && !game.profile.claimed.Contains(id)
            && (game.profile.daily.TryGetValue(id, out int n) ? n : 0) >= QuestNeed(id);
        bool DailyChestReady => !game.profile.claimed.Contains("bonus") && QuestIds.Where(QuestCounts).All(game.profile.claimed.Contains);
    }
}
