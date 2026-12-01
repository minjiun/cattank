using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Bắt quái bằng lồng.

        internal bool CaptureEnabled => !classic && !arena;

        internal static float CaptureHealthThreshold(bool boss) => boss ? .1f : .25f;
        internal static bool IsWeakEnoughToCapture(Actor target)
        {
            float ratio = target.hp / target.maxHp;
            float threshold = CaptureHealthThreshold(target.def.boss);
            return target.def.boss ? ratio < threshold : ratio <= threshold;
        }

        bool CanDaze(Actor e) => CaptureEnabled
            && dazeTime > 0
            && e.id == targetId
            && throwsUsed < BattleTuning.MaxCagesPerBattle
            && (e.def.boss ? moonCages > 0 : cages + moonCages > 0);
        internal bool IsDazed(Actor e) => !e.dead && e.dazeStart >= 0 && e.id == targetId && time - e.dazeStart < dazeTime;
        internal float DazeLeft(Actor e) => IsDazed(e) ? dazeTime - (time - e.dazeStart) : 0;

        public bool Catch(bool moon)
        {
            if (!CaptureEnabled || state != BattleState.Playing)
                return false;
            var e = enemies.Find(v => v.id == targetId && !v.dead);
            if (e == null)
            {
                message = "Chọn mục tiêu trước khi ném lồng";
                return false;
            }

            if (throwsUsed >= BattleTuning.MaxCagesPerBattle || (moon ? moonCages : cages) <= 0)
            {
                message = "Hết lồng đã mang";
                return false;
            }

            if (e.def.boss && !moon)
            {
                message = "Cần Lồng trăng";
                return false;
            }

            if (!IsWeakEnoughToCapture(e))
            {
                message = e.def.boss ? "Cần giảm HP của trùm xuống dưới 10%" : "Cần giảm máu mục tiêu xuống 25%";
                return false;
            }

            float ratio = e.hp / e.maxHp, threshold = CaptureHealthThreshold(e.def.boss);
            var entry = db.monsterBook.First(x => (string)x["speciesId"] == e.asset);
            string rarity = (string)entry["catchRarity"];
            float chance = e.def.boss
                ? db.B("monsters.capture.bossBaseChance")
                : db.B("monsters.capture.baseChance." + (moon ? "moonCage" : "beastCage") + "." + rarity);
            chance *= .45f + .55f * (threshold - ratio) / threshold;
            throwsUsed++;
            if (moon)
            {
                moonCages--;
                moonUsed++;
                profile.Add(ResourceId.MoonCage, -1);
            }
            else
            {
                cages--;
                cageUsed++;
                profile.Add(ResourceId.BeastCage, -1);
            }

            profile.Save();
            bool success = UnityEngine.Random.value < Mathf.Min(.9f, chance);
            WebEffect((moon ? "mooncage" : "cage") + (success ? "" : "-miss"), new Vector2(playerX + 60, 420), life: .75f, end: e.position);
            if (success)
            {
                caught.Add(e.asset);
                e.dead = true;
                e.deathTime = e.age;
                kills++;
                targetId = -1;
                message = "Đã bắt tạm " + e.def.name + " · Thắng trận để nhận!";
                Effect(FxKind.Ring, e.position, Vector2.zero, "#ffce75", e.def.size, .8f, visual: "capture");
                return true;
            }

            e.stun = .4f;
            message = "Thoát rồi!";
            return false;
        }
    }
}
