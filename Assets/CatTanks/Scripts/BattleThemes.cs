using System.Collections.Generic;
using System.Linq;

namespace CatTanks
{
    // Chủ đề của từng đợt quái trong một ải (trường "theme" của mỗi nhóm bursts trong catalog.json, do
    // Tools/BalanceSim/gen300.js sinh). Đợt 1 trộn mọi loài của vùng; đợt 2 và 3 mỗi đợt chỉ ra một họ quái,
    // nên mỗi họ có một kiểu vũ khí khắc chế riêng.
    public static class BattleTheme
    {
        public const string Mixed = "mixed", Swarm = "swarm", Air = "air", Armor = "armor", Siege = "siege", Boss = "boss";

        public static string Name(string theme) => theme switch
        {
            Swarm => "BẦY ĐÀN",
            Air => "KHÔNG KÍCH",
            Armor => "THIẾT GIÁP",
            Siege => "PHÁO KÍCH",
            Boss => "TRÙM",
            _ => "HỖN HỢP"
        };

        // Một câu cho người chơi biết đợt này nguy hiểm ở đâu.
        public static string Hint(string theme) => theme switch
        {
            Swarm => "Nhiều quái nhỏ lao tới nhanh",
            Air => "Quái bay, đạn cầu vồng khó trúng",
            Armor => "Ít quái nhưng giáp dày, máu trâu",
            Siege => "Đạn pháo rơi vào vòng đỏ, giữ ‹ › để né",
            Boss => "Trùm cùng đàn hộ tống",
            _ => "Đủ mọi loài của vùng này"
        };

        // Tên kiểu khắc chế; null nếu chủ đề không có kiểu khắc chế riêng.
        public static string CounterName(string theme) => theme switch
        {
            Swarm => "Nổ lan",
            Air => "Chống bay",
            Armor => "Xuyên giáp",
            Siege => "Lá chắn",
            _ => null
        };

        // Vũ khí này có khắc chế chủ đề không. Khớp với cách Battle.Damage tính: nổ lan và sét đánh nhiều con,
        // năm loại đạn xuyên bỏ 80% giáp, hệ số chống bay lấy từ balance.combat.antiAir.
        public static bool Counters(string theme, Weapon w, Catalog db)
        {
            switch (theme)
            {
                case Swarm:
                    return w.splash > 0 || w.kind == WeaponKind.Tesla;
                case Armor:
                    return w.kind == WeaponKind.Sniper
                        || w.kind == WeaponKind.Drill
                        || w.kind == WeaponKind.Laser
                        || w.kind == WeaponKind.Poison
                        || w.kind == WeaponKind.Arrow;
                case Air:
                    var mult = db.balance.SelectToken("combat.antiAir." + w.kind);
                    return mult != null && (float)mult > 1;
                default:
                    return false;
            }
        }

        // Nhãn vai trò của một vũ khí, để ghi dưới tên súng ở các bảng chọn: "Nổ lan · Chống bay".
        public static string Roles(Weapon w, Catalog db)
        {
            var roles = new List<string>();
            foreach (string theme in new[] { Swarm, Armor, Air })
                if (Counters(theme, w, db))
                    roles.Add(CounterName(theme));
            if (w.slow > 0 || w.stun > 0 || w.kind == WeaponKind.Tesla)
                roles.Add("Khống chế");
            return string.Join(" · ", roles);
        }
    }

    public sealed partial class Battle
    {
        // Nhóm quái thứ index (từ 0) của đợt đang đánh; null khi trận không chia nhóm.
        public Burst BurstAt(int index)
        {
            var list = waves[wave].bursts;
            return list != null && index >= 0 && index < list.Count ? list[index] : null;
        }

        public string ThemeAt(int index) => BurstAt(index)?.theme ?? BattleTheme.Mixed;

        // Số súng trong đội khắc chế được chủ đề. Với Pháo kích là số kỹ năng che chắn đã lắp (Lá chắn, Mồi nhử).
        public int CounterCount(string theme)
        {
            if (theme == BattleTheme.Siege)
                return skills.Count(s => s.id == SkillId.Shield || s.id == SkillId.Decoy);
            return units.Count(u => !u.dead && u.weapon != null && BattleTheme.Counters(theme, u.weapon, db));
        }

        // Dòng "Chống bay ×2" (số súng khắc chế trong đội) cho một chủ đề; null nếu chủ đề không có kiểu khắc chế riêng.
        public string CounterLine(string theme, out bool covered)
        {
            covered = true;
            // Đợt trùm: trùm vùng nào có kiểu khắc chế riêng thì báo theo kiểu đó.
            if (theme == BattleTheme.Boss && !classic)
                theme = db.BossOf(stage)?.counter ?? theme;
            string name = BattleTheme.CounterName(theme);
            if (name == null)
                return null;
            int n = CounterCount(theme);
            covered = n > 0;
            if (theme == BattleTheme.Siege)
                return n > 0 ? "Lá chắn: đã lắp" : "Lá chắn: chưa lắp";
            return $"{name} ×{n}";
        }
    }
}
