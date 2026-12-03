using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Đấu trường: đối thủ máy tự dùng kỹ năng lên đội của người chơi.
        internal float EnemyBuff(string id) => enemyBuffs.TryGetValue(id, out float n) ? n : 0;
        internal float EnemyDecoyHp => enemyDecoyHp;

        public static int RatingDelta(int mine, int theirs, bool won)
        {
            float expected = 1 / (1 + Mathf.Pow(10, (theirs - mine) / BattleTuning.EloSpan));
            return Mathf.FloorToInt(BattleTuning.EloK * ((won ? 1 : 0) - expected) + .5f);
        }

        void HurtUnit(Actor unit, float damage)
        {
            if (unit.dead)
                return;
            unit.hp = Mathf.Max(0,
                unit.hp - damage * BattleTuning.DefenseScale / (BattleTuning.DefenseScale + unit.defense) * (Buff(BuffId.Shield) > 0
                ? BattleTuning.ShieldDamageTaken
                : 1));
            unit.dead = unit.hp <= 0;
            unit.flash = .18f;
        }

        void UpdateEnemyAI(float dt)
        {
            enemyEnergy = Mathf.Min(BattleTuning.EnergyCap, enemyEnergy + dt * BattleTuning.ArenaEnergyRegen);
            enemyClock += dt;
            Tick(enemyCooldowns, dt);
            Tick(enemyBuffs, dt);
            if (EnemyBuff(BuffId.Drone) > 0 && (enemyDroneTimer -= dt) <= 0)
            {
                EnemyHit(new Vector2(playerX + 50, 250), 35);
                enemyDroneTimer = .3f;
            }

            if (enemyClock < .5f)
                return;
            enemyClock = 0;
            var live = units.Where(u => !u.dead).ToArray();
            var liveEnemies = enemies.Where(e => !e.dead).ToArray();
            int near = live.Count(u => u.position.x < 690);
            float health = liveEnemies.Sum(e => e.hp), maximum = Mathf.Max(1, liveEnemies.Sum(e => e.maxHp));
            var conditions = new Dictionary<string, bool>
            {
                [SkillId.Heal] = health < maximum * .5f,
                [SkillId.Shield] = health < maximum * .35f || near >= 3,
                [SkillId.Decoy] = near >= 2,
                [SkillId.Orbital] = live.Any(u => u.hp / u.maxHp > .4f),
                [SkillId.Barrage] = live.Length >= 3,
                [SkillId.Freeze] = live.Length >= 4,
                [SkillId.Kamikaze] = live.Length >= 3,
                [SkillId.Rally] = live.Length >= 3 && health >= maximum * .5f,
                [SkillId.Drone] = true,
                [SkillId.Magnet] = false
            };
            foreach (string id in new[]
            {
                SkillId.Heal,
                SkillId.Shield,
                SkillId.Decoy,
                SkillId.Orbital,
                SkillId.Barrage,
                SkillId.Freeze,
                SkillId.Kamikaze,
                SkillId.Rally,
                SkillId.Drone,
                SkillId.Magnet
            }

            )
            {
                var s = enemySkills.Find(v => v.id == id);
                if (s == null
                    || !conditions[id]
                    || enemyCooldowns.TryGetValue(id, out float cd)
                    && cd > 0
                    || enemyEnergy < s.cost + (id == SkillId.Drone ? 40 : 0))
                    continue;
                enemyEnergy -= s.cost;
                enemyCooldowns[id] = s.cooldown;
                if (id == SkillId.Heal)
                    foreach (var e in liveEnemies)
                        e.hp = Mathf.Min(e.maxHp, e.hp + e.maxHp * .4f);
                if (id == SkillId.Shield || id == SkillId.Freeze || id == SkillId.Rally || id == SkillId.Drone)
                    enemyBuffs[id] = s.duration;
                if (id == SkillId.Barrage)
                    foreach (var u in live)
                        HurtUnit(u, s.rocketDamage * .3f);
                if (id == SkillId.Decoy)
                    enemyDecoyHp = BattleTuning.ArenaDecoyHp;
                if (id == SkillId.Orbital)
                    EnemyHit(new Vector2(playerX + 50, 250), s.damage);
                if (id == SkillId.Kamikaze)
                    foreach (var u in live)
                        HurtUnit(u, s.damage * .3f);
                if (useWebEffects)
                    EnemySkillEffect(id, live, liveEnemies);
                message = opponent.name + ": " + s.name;
                break;
            }
        }

        // Hình cho kỹ năng của đối thủ trong Đấu trường. Chỉ để nhìn; sát thương đã tính ở trên.
        void EnemySkillEffect(string id, Actor[] live, Actor[] foes)
        {
            var tank = new Vector2(playerX + 50, 250);
            var front = new Vector2(1200, 300);
            if (foes.Length > 0)
            {
                front = foes[0].position;
                foreach (var e in foes)
                    if (e.position.x < front.x)
                        front = e.position;
            }

            switch (id)
            {
                case SkillId.Heal:
                    foreach (var e in foes)
                        WebEffect("heal-spot", e.position, size: e.def.size, life: .7f);
                    break;
                case SkillId.Freeze:
                    Effect(FxKind.Impact, tank, tank, "#99efff", 90, .65f, visual: "ice");
                    break;
                case SkillId.Barrage:
                    for (int i = 0; i < live.Length && i < 6; i++)
                        EffectLater(i * .08f, FxKind.Impact, live[i].position, live[i].position, "#ff9a5c", 45, .5f, "blast");
                    break;
                case SkillId.Kamikaze:
                    WebEffect("kamikaze", tank + new Vector2(420, 560), life: .25f, end: tank);
                    EffectLater(.25f, FxKind.Impact, tank, tank, "#ffcf75", 90, .65f, "blast");
                    break;
                case SkillId.Orbital:
                    Effect(FxKind.Beam, new Vector2(tank.x, 1000), tank, "#ff8a7a", 35, .5f, visual: "enemy");
                    Effect(FxKind.Impact, tank, tank, "#ffcf75", 90, .65f, visual: "blast");
                    break;
                default:
                    WebEffect("decoy", front + Vector2.left * 120, life: .5f);
                    break;
            }
        }
    }
}
