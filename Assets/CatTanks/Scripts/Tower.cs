using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    // Tháp Hắc Nguyệt: chế độ leo tầng vô tận mở sau khi qua ải cuối chiến dịch. Mỗi tầng mượn các đợt quái của một ải
    // ở nửa sau chiến dịch (nên vẫn có đợt chủ đề, thẻ cường hoá và trùm vùng), mạnh dần theo số tầng và có thêm một
    // "lời nguyền" đổi luật. Chỉ đánh được tầng kế tiếp tầng cao nhất đã qua; mỗi tầng trả thưởng một lần.
    public static class Tower
    {
        // Mỗi tầng quái mạnh hơn tầng trước chừng này (cả máu lẫn công), tính từ độ khó của ải cuối.
        public const float Growth = 1.04f;
        // Tầng mượn đợt quái của các ải từ FirstTemplate tới ải cuối, xoay vòng; cứ 5 tầng là một tầng trùm.
        const int FirstTemplate = 151;

        public sealed class Curse
        {
            public string name, text;
            public float hp = 1, atk = 1, speed = 1, count = 1;
        }

        static readonly Curse None = new Curse { name = "Tầng trùm", text = "Không có lời nguyền — trùm đã đủ mệt." };
        static readonly Curse[] Curses =
        {
            new Curse { name = "Cuồng tốc", text = "Quái chạy nhanh hơn 30%", speed = 1.3f },
            new Curse { name = "Da dày", text = "Quái +30% máu, −20% công", hp = 1.3f, atk = .8f },
            new Curse { name = "Hung bạo", text = "Quái +30% công, −20% máu", atk = 1.3f, hp = .8f },
            new Curse { name = "Đông đảo", text = "Quái đông hơn 30%, −20% máu", count = 1.3f, hp = .8f }
        };

        public static bool Unlocked(Profile p, Catalog db) => p.highestCleared >= db.stages.Count;

        public static bool BossFloor(int floor) => floor % 5 == 0;

        public static Curse CurseOf(int floor) => BossFloor(floor) ? None : Curses[(floor + floor / 5) % Curses.Length];

        static Stage Template(Catalog db, int floor)
        {
            int first = Mathf.Min(FirstTemplate, db.stages.Count), span = db.stages.Count - first + 1;
            return db.stages[first - 1 + (floor - 1) % span];
        }

        // Ải dựng riêng cho một tầng: index là số tầng, art giữ theo ải mẫu để cảnh nền và trùm vùng khớp nhau.
        public static Stage Floor(Catalog db, int floor)
        {
            var template = Template(db, floor);
            var last = db.stages[db.stages.Count - 1].waves[0];
            var curse = CurseOf(floor);
            float scale = Mathf.Pow(Growth, floor);
            var waves = JsonConvert.DeserializeObject<List<Wave>>(JsonConvert.SerializeObject(template.waves));
            foreach (var w in waves)
            {
                w.enemyHpMult = last.enemyHpMult * scale * curse.hp;
                w.bossHpMult = last.bossHpMult * scale * curse.hp;
                w.enemyAtkMult = last.enemyAtkMult * scale * curse.atk;
                w.enemySpeedMult *= curse.speed;
                if (curse.count != 1 && w.bursts != null)
                {
                    foreach (var b in w.bursts)
                        b.count = Mathf.CeilToInt(b.count * curse.count);
                    int total = 0;
                    foreach (var b in w.bursts)
                        total += b.count;
                    w.count = total;
                }
            }

            return new Stage
            {
                id = "tower-" + floor,
                name = "Tháp Hắc Nguyệt",
                index = floor,
                art = template.Art,
                boss = template.boss,
                recommendedPower = template.recommendedPower,
                waves = waves,
                firstClearRewards = Rewards(db, floor),
                // Chỉ để tính xu rơi trong trận (Battle.OrbCoins); tháp không có thưởng lặp lại.
                repeatRewards = new Dictionary<string, int>(db.stages[db.stages.Count - 1].repeatRewards)
            };
        }

        // Thưởng một lần khi qua tầng: ngọc và tài nguyên nuôi đội bằng thưởng lần đầu của một ải thường cuối chiến dịch; tầng trùm thêm cuộn gọi mèo và đá cổ vật.
        public static Dictionary<string, int> Rewards(Catalog db, int floor)
        {
            var basis = db.stages[db.stages.Count - 1].firstClearRewards;
            int Of(string key) => basis.TryGetValue(key, out int v) ? v : 0;
            var reward = new Dictionary<string, int>
            {
                [ResourceId.Gem] = BossFloor(floor) ? 40 : 15,
                [ResourceId.Coins] = Of(ResourceId.Coins),
                [ResourceId.SpiritDust] = Of(ResourceId.SpiritDust),
                [ResourceId.CatXp] = Of(ResourceId.CatXp)
            };
            if (BossFloor(floor))
            {
                reward[ResourceId.SummonScroll] = 1;
                reward[ResourceId.RelicStone] = 2;
            }

            return reward;
        }
    }
}
