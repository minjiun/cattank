using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public enum BattleState
    {
        Playing,
        Won,
        Lost,
        Retreated
    }

    public class Actor
    {
        public int id, index;
        public Vector2 position;
        public float hp, maxHp, age, timer, angle, recoil, defense, slow, burn, poison, stun, attack, summon = 9, flash, deathTime, phase;
        public float weaponHitFlash, burnDps, poisonDps, dazeStart = -1;
        // guard / haste: thời gian còn được Bọ khiên che và Ếch trống thúc; blinks: số lần Báo bóng ma đã dịch chuyển.
        public float guard, haste;
        public int blinks;
        // Trùm: pha hiện tại (1–3) và thời gian tới đòn lớn kế tiếp (Battle.Enemies.BossPhases).
        public int bossPhase = 1;
        public float slam;
        // Con số sát thương đang gộp trên đầu quái này (Battle.Weapons): tổng đã gộp và lúc bắt đầu gộp.
        public BattleEffect hitText;
        public float hitSum, hitTextAt;
        public bool dead, visible = true, burrowed, charging, warning;
        public string role, asset, cat;
        public Weapon weapon;
        public MonsterDef def;
    }

    public class Projectile
    {
        public int id, pierce;
        public Vector2 position, previous, start, end;
        public float angle, age, flight;
        // lob: đạn pháo của quái bay cầu vồng tới "end" rồi mới nổ (Battle.Enemies.UpdateLob).
        public bool dead, enemy, lob;
        public Weapon weapon;
        public Actor target;
        public HashSet<int> hit = new HashSet<int>();
    }

    public class BattleEffect
    {
        public int id;
        public string kind, text, visual, weaponKind;
        public Vector2 position, end;
        public Color color;
        public float size, life, maxLife;
    }

    public class LootOrb
    {
        public int id, coins;
        public Vector2 position;
        public float age;
        public bool collected;
    }

    public class Opponent
    {
        public string name;
        public int rating, level;
        public static readonly Opponent[] All =
        {
            new Opponent
            {
                name = "Bánh Bao",
                rating = 950,
                level = 4
            },
            new Opponent
            {
                name = "Milo",
                rating = 1000,
                level = 7
            },
            new Opponent
            {
                name = "Mực Ống",
                rating = 1060,
                level = 12
            },
            new Opponent
            {
                name = "Gấu Béo",
                rating = 1120,
                level = 18
            },
            new Opponent
            {
                name = "Lúa Mạch",
                rating = 1190,
                level = 25
            },
            new Opponent
            {
                name = "Đậu Đen",
                rating = 1280,
                level = 40
            }
        };
    }

    public sealed partial class Battle
    {
        int nextEffectId = 1;
        public readonly Catalog db;
        public readonly Profile profile;
        public readonly bool classic, arena;
        // Trận trong Tháp Hắc Nguyệt (Tower.cs): "stage" là ải dựng riêng cho tầng, stage.index là số tầng.
        public readonly bool tower;
        // Điểm của đối thủ Đấu trường sau khi cộng phần lên hạng theo mùa (ArenaSeason.OpponentRating).
        public int opponentRating;
        public readonly Stage stage;
        public readonly Opponent opponent;
        public List<Actor> enemies = new List<Actor>(), units = new List<Actor>();
        public readonly Dictionary<Weapon, float> damageBy = new Dictionary<Weapon, float>();
        public List<Projectile> bullets = new List<Projectile>();
        public List<BattleEffect> effects = new List<BattleEffect>();
        public List<string> caught = new List<string>();
        public List<LootOrb> orbs = new List<LootOrb>();
        public Actor decoy;
        public HashSet<string> seen = new HashSet<string>();
        public List<SkillDef> skills = new List<SkillDef>();
        // Bộ kỹ năng của đối thủ trong Đấu trường (Battle.Setup.BuildEnemySkills).
        readonly List<SkillDef> enemySkills = new List<SkillDef>();
        public Dictionary<string, float> cooldowns = new Dictionary<string, float>(), buffs = new Dictionary<string, float>();
        public List<Wave> waves;
        public BattleState state = BattleState.Playing;
        public float time, hp, maxHp, energy, energyMax = BattleTuning.EnergyCap, playerX = 290, move, spawnTimer = .8f, waveGap, droneTimer;
        float energyRegen = 16, enemyEnergy = 200, enemyClock, enemyDroneTimer, enemyDecoyHp, specialtyMult, dotScale, dazeTime, fortressDefense;
        Dictionary<string, float> enemyCooldowns = new Dictionary<string, float>(), enemyBuffs = new Dictionary<string, float>();
        public int wave, spawned, kills, coins, targetId = -1, nextId = 1, bank = -1, throwsUsed, dodges;
        int[] burstCounts;
        float burstTimeOffset, burstClearTimer = 1;
        Dictionary<string, int> finishedRewards;
        public int cages, moonCages, cageUsed, moonUsed;
        public string message;
        public Action<Weapon> onFire;
        internal bool useWebEffects;
        // Hiệu ứng chỉ để nhìn, phát trễ cho khớp hình (mèo cảm tử lao tới rồi mới nổ). Không ảnh hưởng sát thương.
        readonly List<BattleEffect> delayed = new List<BattleEffect>();
        readonly List<float> delayedAt = new List<float>();

        // Xu mỗi quả cầu: cả ải rơi khoảng balance.loot.orbShareOfRepeatCoins lần thưởng xu lặp lại của ải đó.
        int OrbCoins(bool boss)
        {
            var loot = db.balance["loot"];
            if (loot == null)
                return boss ? 10 : 1;
            stage.repeatRewards.TryGetValue("coins", out int repeat);
            int each = Mathf.Max(1, Mathf.RoundToInt(repeat * (float)loot["orbShareOfRepeatCoins"] / Mathf.Max(1, waves.Sum(w => w.count))));
            return boss ? each * (int)loot["bossOrbMult"] : each;
        }

        // Màn dọc: trong lúc vẽ, vị trí của quái, đạn, hiệu ứng và xu rơi tạm đổi sang toạ độ hiển thị
        // (BattleTuning.ViewX), vẽ xong trả lại đúng giá trị cũ. Luật chơi không bao giờ thấy toạ độ hiển thị.
        readonly List<Vector2> viewStash = new List<Vector2>();
        readonly List<float> viewAngles = new List<float>();
        bool inViewSpace;
        public void EnterViewSpace()
        {
            if (inViewSpace)
                return;
            inViewSpace = true;
            viewStash.Clear();
            viewAngles.Clear();
            foreach (var e in enemies)
                e.position = ToView(e.position);
            foreach (var b in bullets)
            {
                viewAngles.Add(b.angle);
                // Trong vùng bị co, đường bay trông thoải hơn nên xoay viên đạn theo hướng đã co.
                if (b.position.x - playerX > BattleTuning.ViewNear)
                    b.angle = Mathf.Atan2(Mathf.Sin(b.angle), Mathf.Cos(b.angle) * BattleTuning.ViewScale);
                b.position = ToView(b.position);
                b.previous = ToView(b.previous);
                b.start = ToView(b.start);
                b.end = ToView(b.end);
            }

            foreach (var fx in effects)
            {
                fx.position = ToView(fx.position);
                fx.end = ToView(fx.end);
            }

            foreach (var orb in orbs)
                orb.position = ToView(orb.position);
        }

        public void LeaveViewSpace()
        {
            if (!inViewSpace)
                return;
            inViewSpace = false;
            int at = 0;
            foreach (var e in enemies)
                e.position = viewStash[at++];
            for (int i = 0; i < bullets.Count; i++)
            {
                var b = bullets[i];
                b.angle = viewAngles[i];
                b.position = viewStash[at++];
                b.previous = viewStash[at++];
                b.start = viewStash[at++];
                b.end = viewStash[at++];
            }

            foreach (var fx in effects)
            {
                fx.position = viewStash[at++];
                fx.end = viewStash[at++];
            }

            foreach (var orb in orbs)
                orb.position = viewStash[at++];
        }

        Vector2 ToView(Vector2 p)
        {
            viewStash.Add(p);
            return BattleTuning.ViewPoint(p, playerX);
        }

        // Quái con chờ nở từ Bọ mẹ mang trứng vừa chết (Battle.Weapons.Damage ghi vào đây).
        readonly List<(string species, float x)> hatching = new List<(string species, float x)>();

        void Hatch()
        {
            foreach (var (species, x) in hatching)
                Spawn(species, x);
            hatching.Clear();
        }

        public Actor Spawn(string species, float x = -1)
        {
            var d = db.Monster(species);
            // Trùm của chiến dịch đổi theo vùng (BossRoster); Thử thách trăng giữ Bạo long gốc.
            if (d.boss && !classic)
                d = BossRoster.Def(db, stage);
            var w = waves[wave];
            float health = d.hp * (classic ? 1 : d.boss ? w.bossHpMult : w.enemyHpMult);
            var e = new Actor
            {
                id = nextId++,
                asset = species,
                def = d,
                role = UnitRole.Enemy,
                position = new Vector2(x < 0 ? 1590 + UnityEngine.Random.value * 100 : x, 175 + d.size * .43f + (d.flying ? 200 : 0)),
                hp = health,
                maxHp = health,
                phase = UnityEngine.Random.value * 6.28f,
                attack = 1.6f + UnityEngine.Random.value * 2
            };
            enemies.Add(e);
            seen.Add(species);
            if (d.region != null)
                message = d.name + ": " + d.region.hint;
            if (e.position.x < 1000)
                WebEffect("spawn", new Vector2(e.position.x, 185), life: .5f);
            return e;
        }

        void AssignBanks()
        {
            int b = Mathf.FloorToInt(time / 10) % 10;
            if (b == bank)
                return;
            bank = b;
            foreach (var u in units)
                u.weapon = db.Weapon(u.role == UnitRole.Tower
                    ? "turret-" + (u.index + bank * 5) % 10
                    : u.role == UnitRole.Infantry
                    ? "gun-" + u.index
                    : "pack-" + (bank * 4 + u.index) % 20).Copy();
        }

        public Actor Target(Actor unit)
        {
            Actor best = null;
            float bestDistance = float.MaxValue;
            int bestPriority = int.MinValue;
            bool sniper = unit.weapon.kind == WeaponKind.Sniper;
            foreach (var enemy in enemies)
            {
                if (enemy.dead || enemy.position.x <= -100 || enemy.position.x >= 1720)
                    continue;
                float distance = Vector2.Distance(enemy.position, unit.position);
                if (distance >= unit.weapon.range)
                    continue;
                if (enemy.id == targetId)
                {
                    if (IsDazed(enemy))
                        continue;
                    return enemy;
                }

                int priority = sniper ? (enemy.def.boss ? 900 : 0) + (enemy.def.armor > 0 ? 200 : 0) : 0;
                if (best == null || (sniper ? (priority > bestPriority || priority == bestPriority && enemy.hp < best.hp) : distance < bestDistance))
                {
                    best = enemy;
                    bestDistance = distance;
                    bestPriority = priority;
                }
            }

            return best;
        }

        public void Step(float dt)
        {
            using (new GamePerformance.Scope(GamePerformance.Area.Simulation))
                StepCore(dt);
        }

        void StepCore(float dt)
        {
            if (state != BattleState.Playing || Choosing)
                return;
            dt = Mathf.Min(dt, BattleTuning.MaxStep);
            time += dt;
            if (classic)
                AssignBanks();
            energy = Mathf.Min(energyMax, energy + dt * (classic ? BattleTuning.ClassicEnergyRegen : energyRegen));
            Tick(cooldowns, dt);
            Tick(buffs, dt);
            if (Buff(BuffId.Poison) > 0)
                HurtPlayer(dt * 52);
            playerX = Mathf.Clamp(playerX + move * BattleTuning.FortressSpeed * dt * (Buff(BuffId.Slow) > 0 ? .42f : 1), 175, 550);
            Hatch();
            UpdateWave(dt);
            if (arena)
                UpdateEnemyAI(dt);
            UpdateUnits(dt);

            UpdateSupportDrone(dt);

            for (int i = 0; i < enemies.Count; i++)
                UpdateEnemy(enemies[i], dt);
            for (int i = 0; i < bullets.Count; i++)
                UpdateBullet(bullets[i], dt);
            if (decoy != null && (decoy.hp <= 0 || time > decoy.age))
            {
                WebEffect("decoy", decoy.position, life: .5f);
                decoy = null;
            }

            foreach (var orb in orbs)
            {
                orb.age += dt;
                if (Mathf.Abs(orb.position.x - playerX) < 150)
                    CollectOrb(orb);
            }

            orbs.RemoveAll(o => o.collected);
            enemies.RemoveAll(e => e.dead && e.age - e.deathTime > .6f);
            bullets.RemoveAll(b => b.dead);
            UpdateEffects(dt);
            if (hp <= 0)
                state = BattleState.Lost;
        }

        // Đơn vị của người chơi: vị trí theo pháo đài, ngắm và bắn.
        void UpdateUnits(float dt)
        {
            foreach (var u in units)
            {
                if (u.dead)
                {
                    u.visible = false;
                    continue;
                }

                u.stun = Mathf.Max(0, u.stun - dt);
                u.recoil = Mathf.Max(0, u.recoil - dt * 55);
                u.flash = Mathf.Max(0, u.flash - dt);
                if (u.role == UnitRole.Tower)
                {
                    u.position = new Vector2(playerX + 35, 258 + u.index * 80);
                    u.visible = true;
                }
                else if (u.role == UnitRole.Aux)
                {
                    u.position = new Vector2(playerX - 88 + u.index % 2 * 172, 232 + u.index / 2 * 214);
                    u.visible = true;
                }
                else if (u.role == UnitRole.Companion)
                    u.position = Vector2.Lerp(u.position, new Vector2(playerX - 70 + u.index * 60, 200 + (db.Monster(u.asset).flying
                        ? 160
                        : 0)), dt * 2.8f);
                else
                {
                    u.visible = !classic || u.index / 5 == Mathf.FloorToInt(time / 18) % 2;
                    u.position = new Vector2(Mathf.Lerp(u.position.x, playerX - 180 + u.index % 5 * 88, dt * 2.8f),
                        194 + Mathf.Abs(Mathf.Sin(time * 9 + u.index * 2)) * 5);
                }

                if (u.stun > 0 || !u.visible)
                    continue;
                u.timer -= dt * cardRate * (Buff(BuffId.Rally) > 0 ? 1.8f : 1) * (Buff(BuffId.Frost) > 0 ? .65f : 1) * (EnemyBuff(BuffId.Freeze) > 0 ? .25f : 1);
                var target = Target(u);
                if (target != null)
                    u.angle = Mathf.Atan2(target.position.y - u.position.y, target.position.x - u.position.x);
                if (u.timer > 0)
                    continue;
                if (u.weapon.kind == WeaponKind.Heal)
                {
                    hp = Mathf.Min(maxHp, hp + u.weapon.damage);
                    energy = Mathf.Min(BattleTuning.EnergyCap, energy + BattleTuning.HealerUnitEnergy);
                    WebEffect("repair", new Vector2(playerX, 350), life: .8f);
                    u.timer = u.weapon.rate;
                    continue;
                }

                if (u.weapon.kind == WeaponKind.Shield)
                {
                    buffs[BuffId.Shield] = Mathf.Max(Buff(BuffId.Shield), 2);
                    u.timer = u.weapon.rate;
                    continue;
                }

                if (target != null)
                {
                    Fire(u, target);
                    // Thẻ "Bắn kép": có cơ hội bắn thêm ngay một phát.
                    u.timer = cardEcho > 0 && UnityEngine.Random.value < cardEcho ? Mathf.Min(.12f, u.weapon.rate) : u.weapon.rate;
                    u.recoil = u.role == UnitRole.Tower ? TowerRecoil(u.weapon.kind) : 5;
                }
            }
        }

        // Kỹ năng Drone: một máy bay bắn hỗ trợ từ trên cao.
        void UpdateSupportDrone(float dt)
        {
            if (Buff(BuffId.Drone) > 0 && (droneTimer -= dt) <= 0)
            {
                var u = new Actor
                {
                    position = new Vector2(playerX + 190, 650),
                    weapon = db.Weapon("gun-9"),
                    role = UnitRole.Drone
                };
                var t = Target(u);
                if (t != null)
                    Fire(u, t);
                droneTimer = .3f;
            }
        }

        // Hiệu ứng hẹn giờ tới lúc thì phát; hiệu ứng hết thời gian thì bỏ.
        void UpdateEffects(float dt)
        {
            for (int i = delayed.Count - 1; i >= 0; i--)
            {
                if (time < delayedAt[i])
                    continue;
                var late = delayed[i];
                late.id = nextEffectId++;
                if (effects.Count >= BattleTuning.EffectLimit)
                    effects.RemoveAt(0);
                effects.Add(late);
                delayed.RemoveAt(i);
                delayedAt.RemoveAt(i);
            }

            foreach (var fx in effects)
                fx.life -= dt;
            effects.RemoveAll(fx => fx.life <= 0);
        }

        readonly List<string> timerKeys = new List<string>(16);
        void Tick(Dictionary<string, float> dict, float dt)
        {
            timerKeys.Clear();
            foreach (string key in dict.Keys)
                timerKeys.Add(key);
            foreach (string key in timerKeys)
                dict[key] = Mathf.Max(0, dict[key] - dt);
        }

        public float Buff(string id) => buffs.TryGetValue(id, out float n) ? n : 0;
        public float Cooldown(string id) => cooldowns.TryGetValue(id, out float n) ? n : 0;

        void UpdateWave(float dt)
        {
            var w = waves[wave];
            spawnTimer -= dt;
            if (classic)
            {
                if (spawned < w.count && spawnTimer <= 0)
                {
                    var d = db.monsters[(int)w.types[spawned % w.types.Count]];
                    Spawn(d.asset, spawned % 3 == 2 && wave < 5 ? 650 + UnityEngine.Random.value * 95 : -1);
                    spawned++;
                    spawnTimer = w.spacing;
                }
            }
            else
            {
                if (burstCounts == null)
                    burstCounts = new int[w.bursts.Count];
                for (int i = 0; i < w.bursts.Count; i++)
                {
                    var b = w.bursts[i];
                    if (burstCounts[i] >= b.count)
                        continue;
                    if (time + burstTimeOffset < b.after)
                    {
                        // A cleared group brings the next scheduled group forward after one second.
                        if (spawned == 0 || enemies.Any(e => !e.dead))
                            burstClearTimer = 1;
                        else
                            burstClearTimer -= dt;
                        if (burstClearTimer > 0)
                            break;
                        burstTimeOffset = b.after - time;
                        spawnTimer = 0;
                    }

                    if (spawnTimer <= 0)
                    {
                        // Trước đợt 2 và đợt 3: dừng trận cho người chơi chọn thẻ cường hoá (Battle.Cards).
                        if (i > 0 && burstCounts[i] == 0 && OfferCards(i))
                            return;
                        if (i > 0 && burstCounts[i] == 0 && !string.IsNullOrEmpty(b.theme))
                            message = $"Đợt {i + 1}: {BattleTheme.Name(b.theme)}!";
                        string species = b.types != null && b.types.Count > 0
                            ? b.types[burstCounts[i] % b.types.Count]
                            : (string)w.types[spawned % w.types.Count];
                        if (w.boss && spawned == w.count - 1)
                            species = MonsterId.Boss;
                        else if (species == MonsterId.Boss)
                            species = (string)w.types.First(t => (string)t != MonsterId.Boss);
                        Spawn(species);
                        spawned++;
                        burstCounts[i]++;
                        spawnTimer = b.spacing;
                        burstClearTimer = 1;
                    }

                    break;
                }
            }

            if (spawned < w.count || enemies.Any(e => !e.dead))
                return;
            if (waveGap <= 0)
            {
                waveGap = 1;
                energy = Mathf.Min(BattleTuning.EnergyCap, energy + BattleTuning.WaveClearEnergy);
                hp = Mathf.Min(maxHp, hp + (classic ? BattleTuning.ClassicWaveHeal : 0));
            }

            waveGap -= dt;
            if (waveGap > 0)
                return;
            if (wave == waves.Count - 1)
            {
                foreach (var orb in orbs)
                    CollectOrb(orb);
                state = BattleState.Won;
                return;
            }

            // Mốc "after" của các nhóm quái tính từ lúc đợt bắt đầu, không phải từ đầu trận.
            wave++;
            spawned = 0;
            spawnTimer = 0;
            burstCounts = null;
            waveGap = 0;
            burstTimeOffset = -time;
            burstClearTimer = 1;
            UpdateWave(0);
        }

        public void Effect(string kind,
            Vector2 pos,
            Vector2 end,
            string color,
            float size,
            float life,
            string text = null,
            string visual = null,
            string weaponKind = null)
        {
            if (effects.Count >= BattleTuning.EffectLimit)
                effects.RemoveAt(0);
            effects.Add(new BattleEffect { id = nextEffectId++, kind = kind, position = pos, end = end, color = Catalog.Color(color), size = size, life = life, maxLife = life, text = text, visual = visual, weaponKind = weaponKind });
        }

        void WebEffect(string visual, Vector2 position, string color = "#ffffff", float size = 0, float life = .12f, Vector2? end = null)
        {
            if (useWebEffects)
                Effect(FxKind.Web, position, end ?? position, color, size, life, visual: visual);
        }

        void EffectLater(float delay, string kind, Vector2 pos, Vector2 end, string color, float size, float life, string visual)
        {
            delayed.Add(new BattleEffect { kind = kind, position = pos, end = end, color = Catalog.Color(color), size = size, life = life, maxLife = life, visual = visual });
            delayedAt.Add(time + delay);
        }

        void CollectOrb(LootOrb orb)
        {
            if (orb.collected)
                return;
            orb.collected = true;
            coins += orb.coins;
            WebEffect("coin", orb.position, life: .45f);
            Effect(FxKind.Text, orb.position, Vector2.zero, "#ffcf75", 18, .8f, "+" + orb.coins + " xu");
        }
    }
}
