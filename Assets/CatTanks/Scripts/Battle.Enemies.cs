using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Hành vi của quái và sát thương chúng gây lên pháo đài.

        void UpdateEnemy(Actor e, float dt)
        {
            e.age += dt;
            e.weaponHitFlash = Mathf.Max(0, e.weaponHitFlash - dt);
            if (e.dead)
                return;
            e.flash = Mathf.Max(0, e.flash - dt);
            e.attack -= dt;
            e.summon -= dt;
            e.slow = Mathf.Max(0, e.slow - dt);
            e.burn = Mathf.Max(0, e.burn - dt);
            e.poison = Mathf.Max(0, e.poison - dt);
            e.stun = Mathf.Max(0, e.stun - dt);
            if (e.burn > 0)
                Damage(e, (e.burnDps > 0 ? e.burnDps : BattleTuning.BurnDps) * dt, WeaponKind.Flame);
            if (e.poison > 0)
                Damage(e, (e.poisonDps > 0 ? e.poisonDps : BattleTuning.PoisonDps) * dt, WeaponKind.Poison);
            if (e.dead)
                return;
            if (IsDazed(e))
                e.stun = Mathf.Max(e.stun, .1f);
            var d = e.def;
            float ratio = e.hp / e.maxHp;
            e.burrowed = d.behavior == MonsterBehavior.Burrow && e.age % 7 < 2.4f;
            e.charging = (d.behavior == MonsterBehavior.Charge || d.behavior == MonsterBehavior.Rhino) && e.age % 7 > 5.3f;
            e.warning = (d.behavior == MonsterBehavior.Charge || d.behavior == MonsterBehavior.Rhino) && e.age % 7 > 4 && !e.charging;
            float leap = d.behavior == MonsterBehavior.Leap ? Mathf.Max(0, Mathf.Sin(e.age * 2.3f)) * 95 : 0;
            float y = 175 + d.size * .43f + (d.flying ? 190 + Mathf.Sin(e.age * 2 + e.phase) * 58 : leap);
            // Ong lượn sóng phía trên mặt đất: điểm thấp nhất của thân vẫn cao hơn mặt đất 40, để không chui xuống sau hàng nút kỹ năng ở đáy màn hình.
            if (d.behavior == MonsterBehavior.Bee)
                y = 175 + d.size * .43f + 150 + Mathf.Sin(e.age * 1.4f + e.phase) * 110;
            float speed = d.speed * (e.charging ? 5 : 1) * (classic ? 1 : waves[wave].enemySpeedMult);
            if (d.behavior == MonsterBehavior.Tiger && e.age % 5 > 3.8f)
                speed *= 3.5f;
            if (d.behavior == MonsterBehavior.Wolf)
                foreach (var other in enemies)
                    if (other != e && !other.dead && Vector2.Distance(other.position, e.position) < 180)
                    {
                        speed *= 1.45f;
                        break;
                    }

            if (d.behavior == MonsterBehavior.Enrage || d.behavior == MonsterBehavior.Boss)
                speed *= 1 + (1 - ratio) * 1.5f;
            if (e.slow > 0 || Buff(BuffId.Freeze) > 0)
                speed *= .35f;
            if (e.stun > 0)
                speed = 0;
            float stop = playerX + (d.range > 0 ? d.range : 150) + d.size * .25f;
            e.position = new Vector2(e.position.x - (e.position.x > stop ? speed * dt : 0), y);
            AttackFortress(e, d, ratio, stop);

            SupportAllies(e, d, ratio);
        }

        // Tới tầm thì đánh: bắn đạn nếu có tầm xa hoặc biết bay, còn lại lao vào cận chiến.
        void AttackFortress(Actor e, MonsterDef d, float ratio, float stop)
        {
            if (e.attack <= 0 && e.position.x < stop + 25 && e.stun <= 0)
            {
                e.attack = d.flying ? 2.4f : 1.8f;
                float damage = d.damage * (classic ? 1 : waves[wave].enemyAtkMult);
                if (d.range > 0 || d.flying)
                {
                    int count = d.behavior == MonsterBehavior.Moth || d.behavior == MonsterBehavior.Griffin || d.boss ? 3 : 1;
                    for (int i = 0; i < count; i++)
                    {
                        float a = Mathf.Atan2(300 + UnityEngine.Random.value * 280 - e.position.y,
                            playerX - e.position.x) + (i - (count - 1) / 2f) * .14f;
                        string kind = d.behavior == MonsterBehavior.Frost
                            ? WeaponKind.Ice
                            : d.behavior == MonsterBehavior.Venom
                            || d.behavior == MonsterBehavior.Queen
                            || d.behavior == MonsterBehavior.Moth
                            ? WeaponKind.Poison
                            : d.behavior == MonsterBehavior.Web
                            ? WeaponKind.Web
                            : d.boss
                            ? WeaponKind.Flame
                            : WeaponKind.Enemy;
                        MakeBullet(e.position,
                            a,
                            new Weapon { kind = kind, color = d.color, damage = damage, speed = 280, range = 1900 },
                            null,
                            true);
                    }
                }
                else
                {
                    EnemyHit(e.position, damage * (e.charging ? 2 : 1) * (d.behavior == MonsterBehavior.Enrage ? 2 - ratio : 1));
                    WebEffect(d.behavior == MonsterBehavior.Charge
                        || d.behavior == MonsterBehavior.Rhino
                        ? "ram"
                        : "melee", new Vector2(playerX + 100, e.position.y), "#ffd79a", life: .3f);
                }

                if (d.behavior == MonsterBehavior.Lava && e.position.x < playerX + 350)
                {
                    HurtPlayer(120 * (classic ? 1 : waves[wave].enemyAtkMult));
                    if (useWebEffects)
                        Effect(FxKind.Impact, new Vector2(playerX + 90, 250), new Vector2(playerX + 90, 250), d.color, 30, .4f, visual: "fire");
                }
            }
        }

        // Quái hồi máu cho đồng bọn; ong chúa và trùm gọi thêm quái.
        void SupportAllies(Actor e, MonsterDef d, float ratio)
        {
            if (d.behavior == MonsterBehavior.Healer && e.summon <= 0)
            {
                foreach (var o in enemies)
                    if (!o.dead && Vector2.Distance(o.position, e.position) < 460)
                    {
                        if (o != e && o.hp < o.maxHp)
                            WebEffect("heal-spot", o.position, size: o.def.size, life: .7f);
                        o.hp = Mathf.Min(o.maxHp, o.hp + 180);
                    }

                e.summon = 3;
                Effect(FxKind.Ring, e.position, e.position, "#99ffc0", 150, .6f, visual: useWebEffects ? "web-aura" : null);
            }

            if ((d.behavior == MonsterBehavior.Queen || d.boss) && e.summon <= 0)
            {
                Spawn("bug-0", e.position.x - 100);
                Spawn(d.boss && ratio < .35f ? "bug-4" : "bug-0", e.position.x + 30);
                e.summon = d.boss && ratio < .35f ? 6 : 11;
            }
        }

        void HurtPlayer(float amount)
        {
            if (state != BattleState.Playing)
                return;
            bool shielded = Buff(BuffId.Shield) > 0;
            hp = Mathf.Max(0, hp - amount * (shielded ? BattleTuning.ShieldDamageTaken : 1) * (1 - fortressDefense));
            if (amount > 40)
                WebEffect("shake", Vector2.zero, size: shielded ? 1 : 4);
        }

        void EnemyHit(Vector2 position, float amount)
        {
            amount *= EnemyBuff(BuffId.Rally) > 0 ? 1.3f : 1;
            if (decoy != null && Vector2.Distance(position, decoy.position) < 420)
            {
                decoy.hp -= amount;
                return;
            }

            if (!classic)
            {
                var u = units.Where(a => !a.dead
                    && a.visible
                    && a.role != UnitRole.Aux
                    && Vector2.Distance(a.position,
                        new Vector2(Mathf.Min(position.x, playerX + 80), Mathf.Min(position.y, 650))) < 140).OrderBy(a => a.role == UnitRole.Tower
                    ? 1
                    : 0).ThenBy(a => Vector2.Distance(a.position, position)).FirstOrDefault();
                if (u != null)
                {
                    // Hits on a crew member damage the fortress (reduced by that cat's defense); crews are knocked back, never lost for the battle.
                    u.flash = .18f;
                    WebEffect("unit-hit", u.position, life: .25f);
                    if (amount > 100)
                    {
                        if (u.role != UnitRole.Tower)
                            WebEffect("dust", new Vector2(u.position.x, 180), size: 130, life: .4f);
                        u.position += Vector2.left * (u.role == UnitRole.Infantry ? 78 : 130);
                        u.stun = .6f;
                    }

                    HurtPlayer(amount * BattleTuning.DefenseScale / (BattleTuning.DefenseScale + u.defense));
                    return;
                }
            }

            HurtPlayer(amount);
        }
    }
}
