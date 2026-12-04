using System;
using System.Collections.Generic;
using UnityEngine;

namespace CatTanks
{
    // Mùa giải Đấu trường: mỗi tuần (thứ Hai tới Chủ nhật) là một mùa. Hết mùa, người chơi nhận thưởng theo hạng của
    // điểm cao nhất đạt được trong mùa, rồi điểm bị kéo về nửa đường tới 1000 để mùa mới có chỗ leo lại.
    public static class ArenaSeason
    {
        public sealed class Tier
        {
            public string name, color;
            public int rating, gems, tokens;
        }

        public static readonly Tier[] Tiers =
        {
            new Tier { name = "Đồng", color = "#d9925a", rating = 0, gems = 20, tokens = 10 },
            new Tier { name = "Bạc", color = "#c8d6e8", rating = 1050, gems = 40, tokens = 20 },
            new Tier { name = "Vàng", color = "#ffd25e", rating = 1150, gems = 70, tokens = 30 },
            new Tier { name = "Bạch kim", color = "#8ff0d8", rating = 1280, gems = 110, tokens = 40 },
            new Tier { name = "Kim cương", color = "#8ad7ff", rating = 1400, gems = 160, tokens = 60 },
            new Tier { name = "Huyền thoại", color = "#d9a2ff", rating = 1550, gems = 240, tokens = 80 }
        };

        // Hạng (từ 0) của một mức điểm.
        public static int TierOf(int rating)
        {
            int tier = 0;
            for (int i = 0; i < Tiers.Length; i++)
                if (rating >= Tiers[i].rating)
                    tier = i;
            return tier;
        }

        public static string Art(int tier) => "Interface/Arena/Tier-" + (tier + 1);

        static DateTime WeekStart(DateTime now) => now.Date.AddDays(-(((int)now.DayOfWeek + 6) % 7));

        public static string Id(DateTime now) => WeekStart(now).ToString("yyyy-MM-dd");

        // Số ngày còn lại của mùa, tính cả hôm nay (1–7).
        public static int DaysLeft(DateTime now) => 7 - (now.Date - WeekStart(now)).Days;

        // Đối thủ máy lên điểm theo người chơi: khi điểm cao nhất mùa vượt mốc Vàng, cả bảng đối thủ được cộng thêm phần
        // vượt đó, để hạng cao vẫn có đối thủ ngang sức thay vì chỉ còn những trận gần như không được điểm.
        public static int Shift(Profile p) => Mathf.Max(0, (Mathf.Max(p.seasonPeak, p.rating) - Tiers[2].rating) / 10 * 10);

        public static int OpponentRating(Profile p, Opponent o) => o.rating + Shift(p);

        // Gọi mỗi khi vào Đấu trường hoặc kết thúc trận: sang tuần mới thì chốt thưởng mùa cũ và đặt lại điểm.
        public static void Refresh(Profile p, DateTime now)
        {
            string id = Id(now);
            if (p.arenaSeason == id)
            {
                p.seasonPeak = Mathf.Max(p.seasonPeak, p.rating);
                return;
            }

            // Hồ sơ cũ chưa có mùa, hoặc cả mùa không đánh trận nào: không có thưởng.
            if (!string.IsNullOrEmpty(p.arenaSeason) && p.seasonGames > 0)
            {
                p.seasonRewardTier = TierOf(Mathf.Max(p.seasonPeak, p.rating)) + 1;
                p.rating = 1000 + (p.rating - 1000) / 2;
            }

            p.arenaSeason = id;
            p.seasonPeak = p.rating;
            p.seasonGames = 0;
        }

        // Nhận thưởng mùa trước đang chờ; trả về phần thưởng, hoặc null nếu không có gì để nhận.
        public static Dictionary<string, int> Claim(Profile p)
        {
            if (p.seasonRewardTier <= 0)
                return null;
            var tier = Tiers[Mathf.Clamp(p.seasonRewardTier - 1, 0, Tiers.Length - 1)];
            var reward = new Dictionary<string, int> { [ResourceId.Gem] = tier.gems, [ResourceId.ArenaToken] = tier.tokens };
            p.seasonRewardTier = 0;
            p.Grant(reward);
            p.Save();
            return reward;
        }
    }
}
