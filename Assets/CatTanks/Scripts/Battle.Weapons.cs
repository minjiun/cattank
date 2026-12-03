using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Bắn, đường đạn, va chạm và tính sát thương lên quái.

        public void Fire(Actor u, Actor target)
        {
            var w = u.weapon;
            onFire?.Invoke(w);
            if (useWebEffects)
            {
                var direction = (target.position - u.position).normalized;
                bool tower = u.role == UnitRole.Tower;
                Effect(FxKind.Flash, u.position + direction * (tower ? 76 : 42), u.position, w.color, 24, .12f, weaponKind: w.kind);
                if (tower)
                    WebEffect("casing", u.position + new Vector2(-20, -5));
            }

            if (w.kind == WeaponKind.Laser || w.kind == WeaponKind.Sniper)
            {
                Vector2 dir = (target.position - u.position).normalized;
                var line = enemies.Where(e => !e.dead
                    && Vector2.Dot(e.position - u.position, dir) > 0
                    && Mathf.Abs((e.position.x - u.position.x) * dir.y - (e.position.y - u.position.y) * dir.x) < e.def.size * .38f).OrderBy(e => Vector2.Distance(e.position,
                        u.position)).Take(w.pierce).ToArray();
                foreach (var e in line)
                {
                    Damage(e, w.damage, w.kind, w);
                    if (useWebEffects)
                        Effect(FxKind.Impact, e.position, e.position, w.color, 15, .25f, visual: w.kind == WeaponKind.Laser ? "plasma" : "impact");
                }

                Effect(FxKind.Beam, u.position, u.position + dir * 1500, w.color, w.kind == WeaponKind.Laser ? 12 : 4, .18f);
                return;
            }

            if (w.kind == WeaponKind.Tesla)
            {
                Actor current = target;
                Vector2 origin = u.position;
                var hit = new HashSet<int>();
                for (int i = 0; i < w.chain && current != null; i++)
                {
                    Effect(FxKind.Lightning, origin, current.position, w.color, 5, .22f);
                    Damage(current, w.damage * (1 - i * .14f), WeaponKind.Tesla, w);
                    current.stun = w.stun > 0 ? w.stun : .4f;
                    hit.Add(current.id);
                    origin = current.position;
                    current = enemies.Where(e => !e.dead
                        && !hit.Contains(e.id)
                        && Vector2.Distance(e.position, origin) < 350).OrderBy(e => Vector2.Distance(e.position, origin)).FirstOrDefault();
                }

                return;
            }

            int count = w.kind == WeaponKind.Double ? 2 : Mathf.Max(1, w.count);
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.Atan2(target.position.y - u.position.y, target.position.x - u.position.x);
                if (w.kind == WeaponKind.Shotgun || w.kind == WeaponKind.Crystal || w.kind == WeaponKind.Claw)
                    angle += (i - (count - 1) / 2f) * .09f;
                else if (w.kind == WeaponKind.Rocket)
                    angle += (i - (count - 1) / 2f) * .3f;
                else
                    angle += (UnityEngine.Random.value - .5f) * .035f;
                MakeBullet(u.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (u.role == UnitRole.Tower ? 70 : 40), angle, w, target);
            }

            if (useWebEffects)
                return;
            bool styled = HasWeaponEffects(w.kind);
            Vector2 aim = styled ? (target.position - u.position).normalized : new Vector2(Mathf.Cos(u.angle), Mathf.Sin(u.angle));
            float muzzleDistance = styled ? (u.role == UnitRole.Tower ? 70 : 40) : 55;
            float flashLife = w.kind == WeaponKind.Shell ? .25f : w.kind == WeaponKind.Rocket ? .18f : .1f;
            Effect(FxKind.Flash, u.position + aim * muzzleDistance, u.position, w.color, 24, flashLife, weaponKind: styled ? w.kind : null);
        }

        internal static bool HasWeaponEffects(string kind) => kind == WeaponKind.Rapid || kind == WeaponKind.Shell || kind == WeaponKind.Rocket;
        static float TowerRecoil(string kind) => kind == WeaponKind.Shell ? 16 : kind == WeaponKind.Rocket ? 11 : kind == WeaponKind.Rapid ? 5 : 10;
        public void MakeBullet(Vector2 pos, float angle, Weapon w, Actor target, bool enemy = false)
        {
            bullets.Add(new Projectile { id = nextId++, position = pos, previous = pos, start = pos, end = target?.position ?? pos, angle = angle, weapon = w, target = target, enemy = enemy, pierce = Mathf.Max(1,
                w.pierce), flight = target == null
                ? 1
                : Mathf.Max(.5f, Vector2.Distance(pos, target.position) / w.speed) });
        }

        void UpdateBullet(Projectile b, float dt)
        {
            if (b.dead)
                return;
            b.age += dt;
            b.previous = b.position;
            var w = b.weapon;
            if ((w.kind == WeaponKind.Rocket || w.kind == WeaponKind.Drone) && b.target != null && !b.target.dead)
            {
                float desired = Mathf.Atan2(b.target.position.y - b.position.y, b.target.position.x - b.position.x);
                b.angle += Mathf.Clamp(Mathf.DeltaAngle(b.angle * Mathf.Rad2Deg, desired * Mathf.Rad2Deg) * Mathf.Deg2Rad, -dt * 3.5f, dt * 3.5f);
            }

            b.position += new Vector2(Mathf.Cos(b.angle), Mathf.Sin(b.angle)) * w.speed * dt;
            if (w.kind == WeaponKind.Mortar || w.kind == WeaponKind.Bomb)
            {
                float t = Mathf.Min(1, b.age / b.flight);
                b.position = Vector2.Lerp(b.start, b.end, t) + Vector2.up * Mathf.Sin(t * Mathf.PI) * 220;
                if (t >= 1)
                    Impact(b, b.target);
            }

            if (b.enemy)
            {
                if (b.position.x < playerX + 115 && b.position.x > playerX - 145 && b.position.y > 175 && b.position.y < 700)
                {
                    EnemyHit(b.position, w.damage);
                    if (w.kind == WeaponKind.Poison)
                        buffs[BuffId.Poison] = 4;
                    if (w.kind == WeaponKind.Web)
                        buffs[BuffId.Slow] = 4;
                    if (w.kind == WeaponKind.Ice)
                        buffs[BuffId.Frost] = 4;
                    b.dead = true;
                    Effect(FxKind.Impact, b.position, b.position, w.color, 35, .3f, visual: ImpactVisual(w));
                }
            }
            else if (!b.dead && w.kind != WeaponKind.Mortar && w.kind != WeaponKind.Bomb)
            {
                foreach (var e in enemies)
                {
                    if (e.dead || b.hit.Contains(e.id))
                        continue;
                    Vector2 delta = b.position - b.previous;
                    float q = Mathf.Clamp01(Vector2.Dot(e.position - b.previous, delta) / Mathf.Max(.001f, delta.sqrMagnitude));
                    if (Vector2.Distance(e.position, b.previous + delta * q) < e.def.size * .36f + 7)
                    {
                        Impact(b, e);
                        if (b.dead)
                            break;
                    }
                }
            }

            if (b.age > 6
                || Vector2.Distance(b.position, b.start) > w.range
                || b.position.x < -100
                || b.position.x > 1850
                || b.position.y < 120
                || b.position.y > 1200)
                b.dead = true;
        }

        void Impact(Projectile b, Actor e)
        {
            var w = b.weapon;
            bool styled = HasWeaponEffects(w.kind);
            Vector2 contact = b.position;
            if (!useWebEffects && styled && e != null && w.kind == WeaponKind.Rapid)
            {
                Vector2 travel = b.position - b.previous;
                float along = Vector2.Dot(e.position - b.previous, travel) / Mathf.Max(.001f, travel.sqrMagnitude);
                contact = b.previous + travel * Mathf.Clamp01(along);
            }

            if (e != null && !e.dead)
            {
                b.hit.Add(e.id);
                Damage(e, w.damage, w.kind, w);
                e.slow = Mathf.Max(e.slow, w.slow);
                e.burn = Mathf.Max(e.burn, w.burn);
                e.poison = Mathf.Max(e.poison, w.poison);
                if (w.burn > 0)
                    e.burnDps = Mathf.Max(e.burnDps, Mathf.Max(BattleTuning.BurnDps, w.damage * dotScale));
                if (w.poison > 0)
                    e.poisonDps = Mathf.Max(e.poisonDps, Mathf.Max(BattleTuning.PoisonDps, w.damage * dotScale));
                if (styled)
                    e.weaponHitFlash = .08f;
            }

            if (w.splash > 0)
            {
                foreach (var o in enemies)
                {
                    if (o.dead || o == e || Vector2.Distance(o.position, b.position) > w.splash + o.def.size * .2f)
                        continue;
                    Damage(o, w.damage * .6f, w.kind, w);
                    o.slow = Mathf.Max(o.slow, w.slow);
                    o.poison = Mathf.Max(o.poison, w.poison);
                    if (w.poison > 0)
                        o.poisonDps = Mathf.Max(o.poisonDps, Mathf.Max(BattleTuning.PoisonDps, w.damage * dotScale));
                    if (styled)
                        o.weaponHitFlash = .06f;
                    if (w.kind == WeaponKind.Gravity)
                        o.position = Vector2.Lerp(o.position, b.position, .22f);
                }

                b.dead = true;
            }

            if (--b.pierce <= 0)
                b.dead = true;
            float duration = w.kind == WeaponKind.Rocket ? .58f : w.kind == WeaponKind.Shell ? .48f : w.kind == WeaponKind.Rapid ? .16f : .32f;
            var direction = styled ? new Vector2(Mathf.Cos(b.angle), Mathf.Sin(b.angle)) : Vector2.zero;
            Effect(FxKind.Impact, contact, contact - direction, w.color, w.splash > 0
                ? Mathf.Min(100, w.splash * .55f)
                : w.kind == WeaponKind.Flame
                ? 26
                : 15, duration, visual: ImpactVisual(w), weaponKind: styled
                ? w.kind
                : null);
        }

        static string ImpactVisual(Weapon w)
        {
            switch (w.kind)
            {
                case WeaponKind.Flame:
                    return "fire";
                case WeaponKind.Ice:
                    return "ice";
                case WeaponKind.Poison:
                    return "poison";
                case WeaponKind.Plasma:
                case WeaponKind.Drone:
                case WeaponKind.Crystal:
                    return "plasma";
                case WeaponKind.Gravity:
                    return "gravity";
                case WeaponKind.Saw:
                case WeaponKind.Claw:
                    return "slash";
                case WeaponKind.Web:
                    return "web";
                default:
                    return w.splash > 0 ? "blast" : "impact";
            }
        }

        public void Damage(Actor e, float amount, string kind, Weapon source = null)
        {
            if (e.dead)
                return;
            float defense = e.def.armor;
            if (e.def.flying)
                amount *= AntiAirMult(kind);
            if (kind == WeaponKind.Sniper
                || kind == WeaponKind.Drill
                || kind == WeaponKind.Laser
                || kind == WeaponKind.Poison
                || kind == WeaponKind.Arrow)
                defense *= .2f;
            if (e.def.behavior == MonsterBehavior.Crystal
                && (kind == WeaponKind.Laser
                    || kind == WeaponKind.Plasma
                    || kind == WeaponKind.Tesla
                    || kind == WeaponKind.Ice
                    || kind == WeaponKind.Gravity))
                defense = .58f;
            if (e.def.behavior == MonsterBehavior.Frost && kind == WeaponKind.Ice)
                defense = .8f;
            if (e.burrowed)
                defense = .9f;
            if (e.def.behavior == MonsterBehavior.Tiger && e.age % 5 > 3.8f)
                defense = Mathf.Max(defense, .55f);
            float absorbed = Mathf.Min(enemyDecoyHp, amount);
            enemyDecoyHp -= absorbed;
            amount -= absorbed;
            float dealt = amount * (1 - defense) * (EnemyBuff(BuffId.Shield) > 0 ? .5f : 1);
            // A locked target the player can cage is never killed outright: it drops to 1% HP and stays dazed for a few seconds.
            bool cageable = CanDaze(e);
            if (cageable && (e.dazeStart < 0 || time - e.dazeStart < dazeTime))
                dealt = Mathf.Min(dealt, Mathf.Max(0, e.hp - e.maxHp * .01f));
            e.hp -= dealt;
            e.flash = .1f;
            // Ghi sát thương theo vũ khí (mỗi đơn vị giữ bản sao vũ khí riêng) để màn kết quả chọn MVP.
            if (source != null)
            {
                damageBy.TryGetValue(source, out float sum);
                damageBy[source] = sum + Mathf.Min(dealt, dealt + e.hp);
            }

            if (cageable && e.dazeStart < 0 && IsWeakEnoughToCapture(e))
            {
                e.dazeStart = time;
                message = e.def.name + " kiệt sức · ném lồng ngay!";
            }

            if (amount >= 12)
                Effect(FxKind.Text,
                    e.position + Vector2.up * e.def.size * .3f,
                    Vector2.zero,
                    "#ffe7a2",
                    18,
                    .65f,
                    Mathf.RoundToInt(dealt).ToString());
            if (e.hp > 0)
                return;
            e.dead = true;
            e.deathTime = e.age;
            kills++;
            // Xu chỉ rơi ở ải thường; Đấu trường và Thử thách trăng trả thưởng theo kết quả trận (Battle.Rewards).
            if (CaptureEnabled)
                orbs.Add(new LootOrb { id = nextId++, coins = OrbCoins(e.def.boss), position = new Vector2(e.position.x, 200) });
            energy = Mathf.Min(BattleTuning.EnergyCap, energy + (classic ? BattleTuning.ClassicKillEnergy : BattleTuning.KillEnergy));
            float radius = e.def.size * (useWebEffects ? e.def.boss ? .9f : .6f : .35f);
            Effect(FxKind.Explosion, e.position, e.position, e.def.color, radius, .6f, visual: useWebEffects && e.def.boss ? "web-boss" : null);
            if (targetId == e.id)
                targetId = -1;
        }
        float AntiAirMult(string kind)
        {
            var token = db.balance.SelectToken("combat.antiAir." + kind);
            return token == null ? 1 : (float)token;
        }
    }
}
