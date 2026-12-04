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
            e.guard = Mathf.Max(0, e.guard - dt);
            e.haste = Mathf.Max(0, e.haste - dt);
            if (e.burn > 0)
                Damage(e, (e.burnDps > 0 ? e.burnDps : BattleTuning.BurnDps) * dt, WeaponKind.Flame);
            if (e.poison > 0)
                Damage(e, (e.poisonDps > 0 ? e.poisonDps : BattleTuning.PoisonDps) * dt, WeaponKind.Poison);
            if (e.dead)
                return;
            if (IsDazed(e))
                e.stun = Mathf.Max(e.stun, .1f);
            var d = e.def;
            // Kỳ nhông lửa tự hồi máu (ngừng khi đang choáng chờ bắt, để không tự thoát khỏi ngưỡng ném lồng).
            if (d.behavior == MonsterBehavior.Regen && !IsDazed(e))
                e.hp = Mathf.Min(e.maxHp, e.hp + e.maxHp * BattleTuning.RegenPerSecond * dt);
            float ratio = e.hp / e.maxHp;
            if (d.boss && !classic)
                BossPhases(e, d, ratio, dt);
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
            if (d.behavior == MonsterBehavior.Shell && ratio < BattleTuning.ShellBreak)
                speed *= BattleTuning.ShellBrokenSpeed;
            if (e.haste > 0)
                speed *= BattleTuning.DrumHaste;
            if (e.slow > 0 || Buff(BuffId.Freeze) > 0)
                speed *= .35f;
            if (e.stun > 0)
                speed = 0;
            float stop = playerX + (d.range > 0 ? d.range : 150) + d.size * .25f;
            e.position = new Vector2(e.position.x - (e.position.x > stop ? speed * dt : 0), y);
            // Báo bóng ma: mỗi BlinkEvery giây dịch chuyển một quãng về phía pháo đài (không vượt quá chỗ nó dừng để đánh).
            if (d.behavior == MonsterBehavior.Blink && e.stun <= 0 && (int)(e.age / BattleTuning.BlinkEvery) > e.blinks)
            {
                e.blinks = (int)(e.age / BattleTuning.BlinkEvery);
                if (e.position.x > stop)
                {
                    Effect(FxKind.Ring, e.position, e.position, d.color, d.size * .5f, .35f);
                    e.position = new Vector2(Mathf.Max(stop, e.position.x - BattleTuning.BlinkStep), y);
                    Effect(FxKind.Ring, e.position, e.position, d.color, d.size * .7f, .45f);
                }
            }

            AttackFortress(e, d, ratio, stop);

            SupportAllies(e, d, ratio);
        }

        // Tới tầm thì đánh: bắn đạn nếu có tầm xa hoặc biết bay, còn lại lao vào cận chiến.
        void AttackFortress(Actor e, MonsterDef d, float ratio, float stop)
        {
            if (e.attack <= 0 && e.position.x < stop + 25 && e.stun <= 0)
            {
                e.attack = d.behavior == MonsterBehavior.Mortar ? BattleTuning.MortarInterval : d.flying ? 2.4f : 1.8f;
                float damage = d.damage * (classic ? 1 : waves[wave].enemyAtkMult);
                // Chuồn chuồn kim và Dơi hút máu biết bay nhưng lao vào cận chiến.
                bool diver = d.behavior == MonsterBehavior.Dive || d.behavior == MonsterBehavior.Leech;
                if (d.range > 0 || (d.flying && !diver))
                {
                    int count = d.behavior == MonsterBehavior.Moth || d.behavior == MonsterBehavior.Griffin || d.behavior == MonsterBehavior.Spike ? 3 : d.boss ? d.region?.volley ?? 3 : 1;
                    // Quái mặt đất đánh xa bắn đạn cầu vồng né được; quái bay vẫn bắn thẳng. Thử thách trăng giữ luật cũ.
                    bool lob = !classic && !d.flying;
                    for (int i = 0; i < count; i++)
                    {
                        float a = Mathf.Atan2(300 + UnityEngine.Random.value * 280 - e.position.y,
                            playerX - e.position.x) + (i - (count - 1) / 2f) * .14f;
                        string kind = d.region?.shell != null
                            ? d.region.shell
                            : d.behavior == MonsterBehavior.Frost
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
                        if (lob)
                        {
                            // Trùm bắn ba viên rải ngang: né hết thì khó, nhưng lùi / tiến vẫn tránh được một phần.
                            var shell = new Weapon { kind = kind, color = d.color, damage = damage, speed = 280, range = 1900 };
                            bullets.Add(new Projectile { id = nextId++, position = e.position, previous = e.position, start = e.position, end = new Vector2(playerX + (i - (count - 1) / 2f) * 150, 190), angle = Mathf.PI, weapon = shell, enemy = true, lob = true, pierce = 1, flight = BattleTuning.LobFlight });
                            continue;
                        }

                        MakeBullet(e.position,
                            a,
                            new Weapon { kind = kind, color = d.color, damage = damage, speed = 280, range = 1900 },
                            null,
                            true);
                    }
                }
                else
                {
                    bool bomber = d.behavior == MonsterBehavior.Bomber;
                    EnemyHit(e.position, damage * (e.charging ? 2 : 1) * (d.behavior == MonsterBehavior.Enrage ? 2 - ratio : 1) * (bomber ? BattleTuning.BomberBlast : 1));
                    if (d.behavior == MonsterBehavior.Leech)
                        e.hp = Mathf.Min(e.maxHp, e.hp + e.maxHp * BattleTuning.LeechHeal);
                    // Chuột bom nổ một lần rồi chết: không rơi xu, không tính là hạ gục.
                    if (bomber)
                    {
                        e.dead = true;
                        e.deathTime = e.age;
                        Effect(FxKind.Impact, e.position, e.position, "#ff9b4a", 90, .45f, visual: useWebEffects ? "fire" : null);
                        WebEffect("shake", Vector2.zero, size: 3);
                    }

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
                        // Hươu thần (trùm vùng) hồi theo phần trăm, vì 180 máu không đáng gì ở ải cao.
                        o.hp = Mathf.Min(o.maxHp, o.hp + (d.boss ? o.maxHp * (o == e ? BattleTuning.BossHealSelf : BattleTuning.BossHealAllies) : 180));
                    }

                e.summon = 3;
                Effect(FxKind.Ring, e.position, e.position, "#99ffc0", 150, .6f, visual: useWebEffects ? "web-aura" : null);
            }

            // Hào quang: Ếch trống thúc đồng bọn chạy nhanh, Bọ khiên che cho đồng bọn (không tự che mình).
            if (d.behavior == MonsterBehavior.Drummer || d.behavior == MonsterBehavior.Guard)
                foreach (var o in enemies)
                    if (o != e && !o.dead && Vector2.Distance(o.position, e.position) < BattleTuning.AuraRadius)
                    {
                        if (d.behavior == MonsterBehavior.Guard)
                            o.guard = BattleTuning.AuraTime;
                        else
                            o.haste = BattleTuning.AuraTime;
                    }

            if ((d.behavior == MonsterBehavior.Queen || d.boss) && e.summon <= 0)
            {
                string minion = d.region?.minion ?? d.spawn ?? "bug-0";
                Spawn(minion, e.position.x - 100);
                Spawn(d.boss && ratio < .35f ? d.region?.burst ?? "bug-4" : minion, e.position.x + 30);
                e.summon = d.boss && ratio < .35f ? 6 : 11;
            }
        }

        // Trùm đổi pha theo máu. Pha 2 gọi bầy ong; pha 3 định kỳ tung đòn lớn có báo trước.
        void BossPhases(Actor e, MonsterDef d, float ratio, float dt)
        {
            int phase = ratio > BattleTuning.BossPhase2 ? 1 : ratio > BattleTuning.BossPhase3 ? 2 : 3;
            if (phase > e.bossPhase)
            {
                if (e.bossPhase < 2)
                {
                    string burst = d.region?.burst ?? "bug-4";
                    int count = d.region?.burstCount ?? BattleTuning.BossPhase2Bees;
                    for (int i = 0; i < count; i++)
                        Spawn(burst, e.position.x - 60 + i * 50);
                    message = d.name + " gọi " + db.Monster(burst).name + "!";
                }

                if (phase == 3)
                {
                    e.slam = BattleTuning.BossSlamFirst;
                    message = d.name + " nổi điên!";
                }

                e.bossPhase = phase;
                Effect(FxKind.Ring, e.position, e.position, "#ff5a4a", d.size * .9f, .8f);
                WebEffect("shake", Vector2.zero, size: 5);
            }

            if (e.bossPhase < 3 || e.stun > 0 || IsDazed(e))
                return;
            e.slam -= dt;
            if (e.slam > 0)
                return;
            e.slam = BattleTuning.BossSlamEvery;
            message = "Đòn lớn sắp rơi — bật Lá chắn!";
            float damage = d.damage * waves[wave].enemyAtkMult * BattleTuning.BossSlamDamage;
            for (int i = -2; i <= 2; i++)
            {
                var shell = new Weapon { kind = d.region?.shell ?? WeaponKind.Flame, color = "#ff5a4a", damage = damage, speed = 280, range = 1900 };
                bullets.Add(new Projectile { id = nextId++, position = e.position, previous = e.position, start = e.position, end = new Vector2(playerX + i * 150, 190), angle = Mathf.PI, weapon = shell, enemy = true, lob = true, pierce = 1, flight = BattleTuning.BossSlamFlight });
            }
        }

        // Đạn pháo của quái: bay cầu vồng tới điểm đã ngắm lúc bắn. Pháo đài còn nằm trong vòng rơi thì trúng, đã ra khỏi thì né được.
        void UpdateLob(Projectile b)
        {
            float t = Mathf.Min(1, b.age / b.flight);
            Vector2 next = Vector2.Lerp(b.start, b.end, t) + Vector2.up * Mathf.Sin(t * Mathf.PI) * BattleTuning.LobArc;
            if ((next - b.position).sqrMagnitude > .0001f)
                b.angle = Mathf.Atan2(next.y - b.position.y, next.x - b.position.x);
            b.position = next;
            if (t < 1)
                return;
            b.dead = true;
            var w = b.weapon;
            float offset = playerX - b.end.x;
            bool hit = offset < BattleTuning.LobRadius + BattleTuning.FortressBack && offset > -BattleTuning.LobRadius - BattleTuning.FortressFront;
            Effect(FxKind.Impact, b.end, b.end, w.color, 45, .35f, visual: ImpactVisual(w));
            if (!hit)
            {
                dodges++;
                energy = Mathf.Min(BattleTuning.EnergyCap, energy + BattleTuning.DodgeEnergy);
                Effect(FxKind.Text, new Vector2(playerX, 470), Vector2.zero, "#9af08a", 22, .8f, "NÉ!");
                return;
            }

            EnemyHit(new Vector2(b.end.x, 300), w.damage);
            if (w.kind == WeaponKind.Poison)
                buffs[BuffId.Poison] = 4;
            if (w.kind == WeaponKind.Web)
                buffs[BuffId.Slow] = 4;
            if (w.kind == WeaponKind.Ice)
                buffs[BuffId.Frost] = 4;
        }

        void HurtPlayer(float amount)
        {
            if (state != BattleState.Playing)
                return;
            bool shielded = Buff(BuffId.Shield) > 0;
            hp = Mathf.Max(0, hp - amount * cardArmor * (shielded ? BattleTuning.ShieldDamageTaken : 1) * (1 - fortressDefense));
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
