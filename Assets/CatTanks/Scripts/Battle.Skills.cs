using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Kỹ năng người chơi bấm trong trận.

        // Sát thương kỹ năng tăng cùng HP quái kể từ ải mở kỹ năng (scaleFrom), để kỹ năng mở muộn không lỗi thời.
        float SkillScale(SkillDef s)
        {
            if (classic || s.scaleFrom <= 0 || s.scaleFrom > db.stages.Count)
                return 1;
            return Mathf.Max(1, waves[wave].enemyHpMult / db.stages[s.scaleFrom - 1].waves[0].enemyHpMult);
        }

        public bool UseSkill(string id)
        {
            var s = skills.Find(v => v.id == id);
            if (state != BattleState.Playing || s == null)
                return false;
            if (Cooldown(id) > 0)
            {
                message = "Kỹ năng đang hồi chiêu";
                return false;
            }

            if (energy < s.cost)
            {
                message = "Chưa đủ năng lượng";
                return false;
            }

            energy -= s.cost;
            cooldowns[id] = s.cooldown;
            if (s.duration > 0)
                buffs[id] = s.duration;
            if (id == SkillId.Heal)
            {
                CastHeal(s);
            }

            if (id == SkillId.Freeze)
                CastFreeze(s);

            if (id == SkillId.Barrage)
            {
                CastBarrage(s);
            }

            if (id == SkillId.Orbital || id == SkillId.Kamikaze)
            {
                CastStrike(id, s);
            }

            if (id == SkillId.Decoy)
            {
                CastDecoy(s);
            }

            // Nam châm hút mọi quả cầu đang rơi và nhân xu của chúng (coinMult), nên đáng bấm trước khi tới gần.
            if (id == SkillId.Magnet)
                CastMagnet(s);

            if (id != SkillId.Freeze && (!useWebEffects || (id != SkillId.Barrage && id != SkillId.Shield && id != SkillId.Drone)))
                Effect(FxKind.Ring, new Vector2(playerX, 350), Vector2.zero, id == SkillId.Heal
                    ? "#99ffc0"
                    : "#69efff", 240, .7f, visual: id == SkillId.Heal
                    ? "heal"
                    : id == SkillId.Shield
                    ? "shield"
                    : "buff");
            message = s.name;
            return true;
        }

        void CastHeal(SkillDef s)
        {
            hp = Mathf.Min(maxHp, hp + (classic ? BattleTuning.ClassicHealSkill : s.healPct > 0 ? maxHp * s.healPct : s.healVehicle));
            buffs[BuffId.Poison] = 0;
            foreach (var u in units)
                if (!u.dead)
                    u.hp = Mathf.Min(u.maxHp, u.hp + u.maxHp * .4f);
        }

        void CastFreeze(SkillDef s)
        {
            foreach (var e in enemies.Where(e => !e.dead).ToArray())
            {
                e.slow = 6;
                Damage(e, classic ? 120 : s.damage * SkillScale(s), WeaponKind.Ice);
                Effect(FxKind.Impact, e.position, e.position, "#99efff", e.def.size * .4f, .65f, visual: useWebEffects ? "web-freeze" : "ice");
            }
        }

        void CastBarrage(SkillDef s)
        {
            WebEffect("shake", Vector2.zero, size: 7);
            var targets = enemies.Where(e => !e.dead).ToArray();
            for (int i = 0; i < (classic ? 18 : s.rockets) && targets.Length > 0; i++)
            {
                var w = db.Weapon("turret-2").Copy();
                w.damage = classic ? 190 : s.rocketDamage;
                w.splash = 145;
                w.speed = 650;
                MakeBullet(new Vector2(playerX + 80 + i * 40, 950 + i * 18), -Mathf.PI / 2, w, targets[i % targets.Length]);
            }
        }

        // Tia quỹ đạo đánh một mục tiêu; mèo cảm tử nổ lan quanh mục tiêu.
        void CastStrike(string id, SkillDef s)
        {
            var target = enemies.Find(e => !e.dead && e.id == targetId) ?? enemies.Where(e => !e.dead).OrderByDescending(e => e.hp).FirstOrDefault();
            if (target != null)
            {
                if (id == SkillId.Orbital)
                {
                    Damage(target, s.damage * SkillScale(s) * (target.def.boss ? s.bossMult : 1), WeaponKind.Laser);
                    Effect(FxKind.Beam, new Vector2(target.position.x, 1000), target.position, "#87f7ff", 35, .5f);
                }
                else
                    foreach (var e in enemies.Where(e => !e.dead
                        && Vector2.Distance(e.position, target.position) < s.splash + e.def.size * .2f).ToArray())
                        Damage(e, s.damage * SkillScale(s), WeaponKind.Bomb);
                if (id == SkillId.Kamikaze && useWebEffects)
                {
                    // Mèo cảm tử lao từ trên xuống trong 0,25 giây; vụ nổ hiện đúng lúc chạm.
                    WebEffect("kamikaze", target.position + new Vector2(-420, 560), life: .25f, end: target.position);
                    EffectLater(.25f, FxKind.Impact, target.position, target.position, "#ffcf75", 90, .65f, "blast");
                }
                else
                    Effect(FxKind.Impact, target.position, target.position, "#ffcf75", 90, .65f, visual: "blast");
            }
        }

        void CastDecoy(SkillDef s)
        {
            decoy = new Actor
            {
                position = new Vector2(playerX + 150, 220),
                hp = s.hpPct > 0 ? maxHp * s.hpPct : BattleTuning.DecoyHp,
                maxHp = s.hpPct > 0 ? maxHp * s.hpPct : BattleTuning.DecoyHp,
                age = time + s.duration
            };
            WebEffect("decoy", decoy.position, life: .5f);
        }

        void CastMagnet(SkillDef s)
        {
            foreach (var orb in orbs)
            {
                if (!orb.collected)
                    orb.coins = Mathf.RoundToInt(orb.coins * Mathf.Max(1, s.coinMult));
                CollectOrb(orb);
            }
        }
    }
}
