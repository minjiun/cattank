using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Kết thúc trận: ghi tiến trình và phát thưởng.

        public const int ArenaPaidWins = 5;
        public const string ClassicDailyKey = "classic";
        // Sao của trận thắng: còn từ 70% máu pháo đài là 3 sao, từ 35% là 2 sao, thắng là 1 sao.
        public int Stars => state != BattleState.Won ? 0 : hp >= maxHp * .7f ? 3 : hp >= maxHp * .35f ? 2 : 1;
        // Kim cương cho sao thứ 1, 2, 3 của một ải (chỉ trả lần đầu đạt được).
        static readonly int[] StarGems = { 2, 3, 5 };
        // Số sao mới đạt thêm ở trận này so với kỷ lục cũ của ải; màn kết quả dùng để báo "kỷ lục mới".
        public int starsGained;
        public Dictionary<string, int> Finish()
        {
            if (finishedRewards != null)
                return finishedRewards;
            var reward = new Dictionary<string, int>();
            foreach (var id in seen)
                if (!profile.seen.Contains(id))
                    profile.seen.Add(id);
            if (state == BattleState.Won)
                foreach (var id in caught)
                    profile.GainPet(id, db);
            if (arena)
            {
                bool won = state == BattleState.Won, retreated = state == BattleState.Retreated;
                ArenaSeason.Refresh(profile, DateTime.Now);
                profile.rating = Mathf.Max(0, profile.rating + RatingDelta(profile.rating, opponentRating, won));
                profile.seasonPeak = Mathf.Max(profile.seasonPeak, profile.rating);
                profile.seasonGames++;
                // Rút lui vẫn tính thua (mất điểm) nhưng không có huy hiệu an ủi, để không vào-thoát lấy đủ 40 huy hiệu.
                int cap = profile.daily.TryGetValue("arenaTokens", out int n)
                    ? n
                    : 0, earned = Mathf.Min(BattleTuning.ArenaDailyTokenCap - cap, won
                        ? BattleTuning.ArenaWinTokens
                        : retreated
                        ? 0
                        : BattleTuning.ArenaLossTokens);
                // Xu, bụi và XP chỉ cho 5 trận thắng đầu mỗi ngày, tính theo ải cao nhất đã qua, để đấu trường không thành chỗ cày vô hạn.
                int wins = profile.daily.TryGetValue("arenaWins", out int aw) ? aw : 0;
                bool paid = won && wins < ArenaPaidWins;
                var basis = db.stages[Mathf.Clamp(profile.highestCleared, 1, db.stages.Count) - 1].repeatRewards;
                reward[ResourceId.ArenaToken] = earned;
                reward[ResourceId.Coins] = paid ? 3 * (basis.TryGetValue("coins", out int ac) ? ac : 0) : 0;
                reward[ResourceId.SpiritDust] = paid ? 3 * (basis.TryGetValue("spiritDust", out int ad) ? ad : 0) : 0;
                reward[ResourceId.AccountXp] = paid ? 25 : 0;
                profile.daily["arenaTokens"] = cap + earned;
                if (won)
                    profile.daily["arenaWins"] = wins + 1;
                if (!retreated)
                    profile.Track("pvp");
            }
            else if (classic)
            {
                if (state == BattleState.Won)
                {
                    profile.classicCleared = true;
                    // Lần thắng đầu mỗi ngày trả thưởng theo ải cao nhất đã qua (cùng mức một trận thắng đấu trường).
                    profile.RefreshDay();
                    if (!profile.daily.ContainsKey(ClassicDailyKey))
                    {
                        var basis = db.stages[Mathf.Clamp(profile.highestCleared, 1, db.stages.Count) - 1].repeatRewards;
                        reward[ResourceId.Coins] = 3 * (basis.TryGetValue("coins", out int cc) ? cc : 0);
                        reward[ResourceId.SpiritDust] = 3 * (basis.TryGetValue("spiritDust", out int cd) ? cd : 0);
                        reward[ResourceId.AccountXp] = 25;
                        profile.daily[ClassicDailyKey] = 1;
                    }
                }
            }
            else if (tower)
            {
                // Tháp: xu nhặt trong trận luôn được giữ; thưởng tầng chỉ trả lần đầu qua tầng đó.
                reward[ResourceId.Coins] = coins;
                if (state == BattleState.Won && stage.index > profile.towerFloor)
                {
                    foreach (var r in stage.firstClearRewards)
                        reward[r.Key] = reward.TryGetValue(r.Key, out int v) ? v + r.Value : r.Value;
                    profile.towerFloor = stage.index;
                    profile.Track("wins");
                }
            }
            else
            {
                reward[ResourceId.Coins] = coins;
                if (state == BattleState.Won)
                {
                    bool first = !profile.clears.ContainsKey(stage.id);
                    foreach (var r in first ? stage.firstClearRewards : stage.repeatRewards)
                        reward[r.Key] = reward.TryGetValue(r.Key, out int v) ? v + r.Value : r.Value;
                    // Sao: lưu kỷ lục của ải, mỗi sao mới đạt được trả kim cương một lần — lý do để quay lại ải cũ khi đội mạnh hơn.
                    int best = first ? 0 : profile.StarsOf(stage);
                    if (profile.stars == null)
                        profile.stars = new Dictionary<string, int>();
                    if (Stars > best)
                    {
                        starsGained = Stars - best;
                        int gems = 0;
                        for (int n = best; n < Stars; n++)
                            gems += StarGems[n];
                        reward[ResourceId.Gem] = gems;
                        profile.stars[stage.id] = Stars;
                    }

                    profile.clears[stage.id] = first ? 1 : profile.clears[stage.id] + 1;
                    profile.highestCleared = Mathf.Max(profile.highestCleared, stage.index);
                    reward[ResourceId.BeastCage] = (first ? 2 : 1) + (UnityEngine.Random.value < .15f ? 1 : 0);
                    reward[ResourceId.MonsterChow] = 8 + kills / 5;
                    if (stage.boss && UnityEngine.Random.value < .08f)
                        reward[ResourceId.MoonCage] = 1;
                    if (first && stage.moduleReward != null && !profile.modules.Contains(stage.moduleReward))
                        profile.modules.Add(stage.moduleReward);
                    if (first && stage.gearReward != null)
                        profile.gear.Add(new Gear { id = stage.gearReward, rarity = string.IsNullOrEmpty(stage.gearRarity)
                            ? "COMMON"
                            : stage.gearRarity });
                    if (first && stage.boss)
                        profile.artifacts.Add(new Artifact { id = "artifact-" + stage.index, name = "Huy hiệu Trăng " + stage.index, maxHp = 8 * stage.index, atk = Mathf.Max(1,
                            stage.index / 5) });
                    profile.Track("wins");
                }
            }

            profile.Grant(reward);
            profile.Save();
            finishedRewards = reward;
            return reward;
        }
    }
}
