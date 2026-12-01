using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace CatTanks.VfxKit
{
    // Painted projectile bodies, four-frame impacts and status markers from Resources/BattleVFX.
    // Each sheet is one mesh and one draw call. Everything is derived from battle state every frame,
    // so pause, replay and a missing sheet need no bookkeeping.
    public sealed class BattleArtVfx : IDisposable
    {
        const string Path = "BattleVFX/";
        const float Ground = 175;
        // impacts.png: effect i owns cells i * 4 .. i * 4 + 3.
        const int HitMetal = 0, Blast = 1, FireHit = 2, IceShatter = 3, PoisonSplash = 4, PlasmaBurst = 5, Zap = 6, Implode = 7, Slash = 8, WebSplat = 9, DeathPoof = 10, Dust = 11, MuzzleGun = 12, MuzzleCannon = 13, MuzzleEnergy = 14, Portal = 15;
        // markers.png cells.
        const int StunStar = 0, Frost = 1, Poison = 2, Burn = 3, Daze = 4, Warning = 5, Charge = 6, Rage = 7, Armor = 8, HealPlus = 9, Rally = 10, Coin = 11, Cage = 12, MoonCage = 13, WebBall = 14, Kamikaze = 15;
        struct Body
        {
            public int cell;
            public float width, spin;
            public bool marker;
        }

        static readonly Dictionary<string, Body> Bodies = new Dictionary<string, Body>
        {
            ["rapid"] = new Body
            {
                cell = 0,
                width = 40
            },
            ["shell"] = new Body
            {
                cell = 1,
                width = 56
            },
            ["double"] = new Body
            {
                cell = 1,
                width = 50
            },
            ["shotgun"] = new Body
            {
                cell = 2,
                width = 26
            },
            ["flame"] = new Body
            {
                cell = 3,
                width = 64
            },
            ["mortar"] = new Body
            {
                cell = 4,
                width = 54
            },
            ["bomb"] = new Body
            {
                cell = 5,
                width = 54
            },
            ["plasma"] = new Body
            {
                cell = 6,
                width = 52
            },
            ["gravity"] = new Body
            {
                cell = 7,
                width = 56,
                spin = -7
            },
            ["ice"] = new Body
            {
                cell = 8,
                width = 58
            },
            ["poison"] = new Body
            {
                cell = 9,
                width = 48
            },
            ["saw"] = new Body
            {
                cell = 10,
                width = 56,
                spin = 20
            },
            ["drill"] = new Body
            {
                cell = 11,
                width = 52
            },
            ["claw"] = new Body
            {
                cell = 12,
                width = 60
            },
            ["crystal"] = new Body
            {
                cell = 13,
                width = 50
            },
            ["drone"] = new Body
            {
                cell = 14,
                width = 44
            },
            ["enemy"] = new Body
            {
                cell = 15,
                width = 44,
                spin = 5
            },
            ["web"] = new Body
            {
                cell = WebBall,
                width = 58,
                marker = true
            },
        };
        static readonly Color32 White = new Color32(255, 255, 255, 255);
        sealed class Sheet
        {
            const int Capacity = 1024;
            readonly List<Vector3> vertices = new List<Vector3>(Capacity * 4);
            readonly List<Color32> colors = new List<Color32>(Capacity * 4);
            readonly List<Vector2> uvs = new List<Vector2>(Capacity * 4);
            readonly List<int> indices = new List<int>(Capacity * 6);
            readonly Mesh mesh;
            readonly GameObject root;
            readonly Material material;
            readonly int columns, rows;
            readonly float inset;
            public Sheet(Transform parent, Texture2D texture, Shader shader, string label, int order, int columns, int rows)
            {
                this.columns = columns;
                this.rows = rows;
                inset = 1f / Mathf.Max(64, texture.width);
                root = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
                root.transform.SetParent(parent, false);
                mesh = new Mesh
                {
                    name = label
                };
                mesh.MarkDynamic();
                root.GetComponent<MeshFilter>().sharedMesh = mesh;
                material = new Material(shader)
                {
                    name = label,
                    mainTexture = texture
                };
                var renderer = root.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.sortingOrder = order;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            public void Clear()
            {
                vertices.Clear();
                colors.Clear();
                uvs.Clear();
                indices.Clear();
            }

            public void Add(int cell, Vector2 center, Vector2 size, Color32 color, float angle = 0, bool flipX = false, bool flipY = false)
            {
                if (color.a == 0 || vertices.Count >= Capacity * 4)
                    return;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var right = direction * (size.x * .5f);
                var up = new Vector2(-direction.y, direction.x) * (size.y * .5f);
                float u0 = (cell % columns) / (float)columns + inset, u1 = (cell % columns + 1) / (float)columns - inset;
                float v1 = 1 - (cell / columns) / (float)rows - inset, v0 = 1 - (cell / columns + 1) / (float)rows + inset;
                if (flipX)
                {
                    float swap = u0;
                    u0 = u1;
                    u1 = swap;
                }

                if (flipY)
                {
                    float swap = v0;
                    v0 = v1;
                    v1 = swap;
                }

                int v = vertices.Count;
                vertices.Add(center - right - up);
                uvs.Add(new Vector2(u0, v0));
                vertices.Add(center - right + up);
                uvs.Add(new Vector2(u0, v1));
                vertices.Add(center + right + up);
                uvs.Add(new Vector2(u1, v1));
                vertices.Add(center + right - up);
                uvs.Add(new Vector2(u1, v0));
                for (int i = 0; i < 4; i++)
                    colors.Add(color);
                indices.Add(v);
                indices.Add(v + 1);
                indices.Add(v + 2);
                indices.Add(v);
                indices.Add(v + 2);
                indices.Add(v + 3);
            }

            public void Upload()
            {
                mesh.Clear(true);
                if (vertices.Count == 0)
                    return;
                mesh.SetVertices(vertices);
                mesh.SetColors(colors);
                mesh.SetUVs(0, uvs);
                mesh.SetTriangles(indices, 0);
            }

            public void Dispose()
            {
                Object.Destroy(root);
                Object.Destroy(mesh);
                Object.Destroy(material);
            }
        }

        readonly Sheet projectiles, impacts, markers, beams, particles, shield;
        // False on a paused frame: the particle mesh from the last simulated frame stays as it is.
        bool particlesLive;
        Battle battle;
        float time;
        int floors;
        public bool HasImpacts => impacts != null;
        public bool HasBeams => beams != null;
        public bool HasParticles => particles != null;
        public bool HasShield => shield != null;

        BattleArtVfx(Sheet projectiles, Sheet impacts, Sheet markers, Sheet beams, Sheet particles, Sheet shield)
        {
            this.particles = particles;
            this.shield = shield;
            this.beams = beams;
            this.projectiles = projectiles;
            this.impacts = impacts;
            this.markers = markers;
        }

        // Returns null when no sheet has been delivered, which leaves the procedural shapes in charge.
        public static BattleArtVfx Create(Transform parent)
        {
            var shader = Shader.Find("Sprites/Default");
            if (!shader)
                return null;
            Sheet Load(string name, string label, int order, int columns, int rows)
            {
                var texture = Resources.Load<Texture2D>(Path + name);
                return texture ? new Sheet(parent, texture, shader, label, order, columns, rows) : null;
            }

            var shots = Load("projectiles", "Battle art projectiles", 36, 4, 4);
            var hits = Load("impacts", "Battle art impacts", 47, 8, 8);
            var marks = Load("markers", "Battle art markers", 49, 4, 4);
            // beams.png: eight horizontal strips, stretched between the two ends of a beam. The drawing fills only the
            // middle of each 128 px strip (ion 84 px, tracer 22, bolt 70, orbital 108), so quads are taller than the visible beam.
            var rays = Load("beams", "Battle art beams", 45, 1, 8);
            // particles.png: 4 x 4 small motes. shield.png: one dome, stretched over the fortress.
            var motes = Load("particles", "Battle art particles", 43, 4, 4);
            var dome = Load("shield", "Battle art shield", 30, 1, 1);
            return shots == null
                && hits == null
                && marks == null
                && rays == null
                && motes == null
                && dome == null
                ? null
                : new BattleArtVfx(shots, hits, marks, rays, motes, dome);
        }

        public void Begin(Battle current, int fortressFloors, bool simulated = true)
        {
            particlesLive = simulated;
            if (simulated)
                particles?.Clear();
            shield?.Clear();
            battle = current;
            time = current.time;
            floors = fortressFloors;
            projectiles?.Clear();
            impacts?.Clear();
            markers?.Clear();
            beams?.Clear();
        }

        // True when the painted body replaces the procedural one.
        public bool Projectile(Projectile shot)
        {
            if (shot.weapon.kind == WeaponKind.Rocket && particles != null && particlesLive)
            {
                // Exhaust flame behind the rocket sprite; the round end of the art sits against the tail.
                var along = new Vector2(Mathf.Cos(shot.angle), Mathf.Sin(shot.angle));
                float flicker = 1 + Mathf.Sin(shot.age * 60 + shot.id) * .16f;
                particles.Add(13, shot.position - along * (30 + 26 * flicker), new Vector2(58 * flicker, 46), White, shot.angle);
            }

            if (!Bodies.TryGetValue(shot.weapon.kind, out var body))
                return false;
            var sheet = body.marker ? markers : projectiles;
            if (sheet == null)
                return false;
            float angle = shot.angle;
            if (shot.weapon.kind == WeaponKind.Mortar || shot.weapon.kind == WeaponKind.Bomb)
            {
                var movement = shot.position - shot.previous;
                if (movement.sqrMagnitude > .001f)
                    angle = Mathf.Atan2(movement.y, movement.x);
            }

            bool spinning = body.spin != 0;
            sheet.Add(body.cell, shot.position, Vector2.one * (body.width * 1.25f), White, spinning
                ? shot.age * body.spin
                : angle, flipY: !spinning
                && Mathf.Cos(angle) < 0);
            return true;
        }

        // Called by the particle simulation in WebCombatVfx.
        public void Particle(int cell, Vector2 point, float size, float alpha, float angle)
        {
            if (particles != null && particlesLive)
                particles.Add(cell, point, Vector2.one * (size * 1.2f), Fade(alpha), angle);
        }

        public bool Orb(LootOrb orb)
        {
            if (markers == null)
                return false;
            float turn = Mathf.Max(.3f, Mathf.Abs(Mathf.Cos(orb.age * 3 + orb.id)));
            markers.Add(Coin, orb.position + Vector2.up * (8 + Mathf.Sin(orb.age * 4) * 7), new Vector2(42 * turn, 42), White);
            return true;
        }

        public void End()
        {
            if (battle == null)
                return;
            Statuses();
            Fortress();
            foreach (var effect in battle.effects)
            {
                if (effect.maxLife <= 0)
                    continue;
                float t = Mathf.Clamp01(1 - effect.life / effect.maxLife);
                switch (effect.kind)
                {
                    case FxKind.Flash:
                        Muzzle(effect, t);
                        break;
                    case FxKind.Impact:
                        Impact(effect, t);
                        break;
                    case FxKind.Explosion:
                        Flip(DeathPoof, effect.position, Mathf.Clamp(effect.size * 1.5f, 120, 620), t, effect.id);
                        break;
                    case FxKind.Beam:
                        Beam(effect, t);
                        break;
                    case FxKind.Lightning:
                        Bolt(effect, t);
                        Flip(Zap, effect.end, 100, t, effect.id);
                        break;
                    case FxKind.Ring:
                        if (effect.visual == "heal")
                            Pluses(new Vector2(effect.position.x, 330), 150, 190, 9, t, effect.id);
                        else if (effect.visual == "web-aura")
                            Pluses(effect.position, 120, 110, 5, t, effect.id);
                        break;
                    case FxKind.Web:
                        Auxiliary(effect, t);
                        break;
                }
            }

            projectiles?.Upload();
            impacts?.Upload();
            markers?.Upload();
            beams?.Upload();
            if (particlesLive)
                particles?.Upload();
            shield?.Upload();
        }

        static readonly Color32 EnemyRay = new Color32(255, 150, 140, 255);
        void Beam(BattleEffect effect, float t)
        {
            if (beams == null)
                return;
            Vector2 span = effect.end - effect.position;
            float length = span.magnitude;
            if (length < 1)
                return;
            Vector2 direction = span / length;
            float angle = Mathf.Atan2(span.y, span.x);
            int flicker = ((int)(time * 24) + effect.id) & 1;
            var tint = effect.visual == "enemy" ? EnemyRay : White;
            tint.a = (byte)(Mathf.Clamp01(1 - t * t) * 255);
            if (effect.size > 20)
            {
                // Orbital strike: snaps open, then narrows.
                float open = t < .15f ? t / .15f : 1 - (t - .15f) / .85f * .6f;
                beams.Add(6 + flicker, (effect.position + effect.end) * .5f, new Vector2(length, 156 * open), tint, angle);
            }
            else if (effect.size >= 10)
                beams.Add(flicker, (effect.position + effect.end) * .5f, new Vector2(length, 92 * (1 - t * .4f)), tint, angle);
            else
            {
                // Sniper round: a short tracer that races along the line of fire, nose first.
                const float tracer = 420;
                beams.Add(2, effect.position + direction * (tracer * .5f + t * Mathf.Max(0, length - tracer)), new Vector2(tracer, 150), tint, angle);
            }
        }

        void Bolt(BattleEffect effect, float t)
        {
            if (beams == null)
                return;
            Vector2 span = effect.end - effect.position;
            float length = span.magnitude;
            if (length < 1)
                return;
            // Switching between the three drawings makes the bolt crackle.
            int variant = (effect.id + (int)(time * 18)) % 3;
            beams.Add(3 + variant,
                (effect.position + effect.end) * .5f,
                new Vector2(length, 136),
                Fade(1 - t * t),
                Mathf.Atan2(span.y, span.x),
                flipY: (effect.id & 1) == 1);
        }

        void Muzzle(BattleEffect effect, float t)
        {
            Vector2 direction = effect.position - effect.end;
            float distance = direction.magnitude;
            if (distance < .01f)
                return;
            direction /= distance;
            bool tower = distance > 60;
            int kind;
            float size;
            Color32 tint = White;
            switch (effect.weaponKind)
            {
                case WeaponKind.Shell:
                case WeaponKind.Double:
                case WeaponKind.Mortar:
                case WeaponKind.Bomb:
                case WeaponKind.Rocket:
                    kind = MuzzleCannon;
                    size = tower ? 150 : 100;
                    break;
                case WeaponKind.Rapid:
                case WeaponKind.Shotgun:
                case WeaponKind.Sniper:
                case WeaponKind.Arrow:
                case WeaponKind.Drill:
                case WeaponKind.Saw:
                case WeaponKind.Claw:
                    kind = MuzzleGun;
                    size = tower ? 110 : 78;
                    break;
                case WeaponKind.Heal:
                case WeaponKind.Shield:
                case null:
                    return;
                default:
                    kind = MuzzleEnergy;
                    size = tower ? 124 : 86;
                    tint = effect.color;
                    break;
            }

            // The muzzle sits at (32, 128) of the cell, so the quad is pushed forward by 3/8 of its width.
            Flip(kind,
                effect.position + direction * (size * .375f),
                size,
                t,
                effect.id,
                Mathf.Atan2(direction.y, direction.x),
                tint,
                grow: false,
                flipY: direction.x < 0);
        }

        void Impact(BattleEffect effect, float t)
        {
            switch (effect.visual)
            {
                case "web-freeze":
                case "ice":
                    Flip(IceShatter, effect.position, Mathf.Clamp(effect.size * 2.2f, 104, 420), t, effect.id);
                    break;
                case "fire":
                    Flip(FireHit, effect.position + Vector2.up * 14, Mathf.Clamp(effect.size * 3.2f, 100, 240), t, effect.id);
                    break;
                case "poison":
                    Flip(PoisonSplash, effect.position, Mathf.Clamp(effect.size * 2.6f, 100, 260), t, effect.id);
                    break;
                case "plasma":
                    Flip(PlasmaBurst, effect.position, Mathf.Clamp(effect.size * 2.6f, 104, 260), t, effect.id);
                    break;
                case "gravity":
                    Flip(Implode, effect.position, Mathf.Clamp(effect.size * 2.8f, 140, 300), t, effect.id, grow: false);
                    break;
                case "slash":
                    Flip(Slash, effect.position, 124, t, effect.id, grow: false);
                    break;
                case "web":
                    Flip(WebSplat, effect.position, 170, t, effect.id);
                    break;
                case "blast":
                    Flip(Blast, effect.position, Mathf.Clamp(effect.size * 2.8f, 130, 300), t, effect.id);
                    break;
                default:
                    Flip(HitMetal, effect.position, Mathf.Clamp(effect.size * 2.6f, 80, 150), t, effect.id);
                    break;
            }
        }

        void Auxiliary(BattleEffect effect, float t)
        {
            var from = effect.position;
            switch (effect.visual)
            {
                case "spawn":
                    Flip(Portal, from + Vector2.up * 70, 170, t, effect.id);
                    Flip(Dust, from, 150, t, effect.id);
                    break;
                case "decoy":
                    Flip(Portal, from, 190, t, effect.id);
                    break;
                case "dust":
                    Flip(Dust, from, Mathf.Max(120, effect.size), t, effect.id);
                    break;
                case "melee":
                    Flip(Slash, from, 150, t, effect.id, grow: false, flipX: true);
                    break;
                case "ram":
                    Flip(HitMetal, from, 170, t, effect.id);
                    Flip(Dust, new Vector2(from.x, Ground), 190, t, effect.id);
                    break;
                case "unit-hit":
                    Flip(HitMetal, from, 96, t, effect.id);
                    break;
                case "repair":
                    Pluses(new Vector2(from.x, 330), 150, 190, 9, t, effect.id);
                    break;
                case "heal-spot":
                    Pluses(from, Mathf.Max(40, effect.size * .3f), 70, 3, t, effect.id);
                    break;
                case "coin":
                    if (markers == null)
                        break;
                    var home = new Vector2(battle.playerX, 330);
                    var point = Vector2.Lerp(from, home, t * t) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * 70);
                    markers.Add(Coin, point, Vector2.one * Mathf.Lerp(42, 24, t), Fade(1 - t * t * t), t * 9);
                    break;
                case "cage":
                    Throw(Cage, effect, t, true);
                    break;
                case "mooncage":
                    Throw(MoonCage, effect, t, true);
                    break;
                case "cage-miss":
                    Throw(Cage, effect, t, false);
                    break;
                case "mooncage-miss":
                    Throw(MoonCage, effect, t, false);
                    break;
                case "kamikaze":
                    if (markers == null)
                        break;
                    Vector2 dive = effect.end - from;
                    // The art dives at -45 degrees; mirrored for a dive towards the left so the cat stays upright.
                    bool leftward = dive.x < 0;
                    markers.Add(Kamikaze, Vector2.Lerp(from, effect.end, t * t), Vector2.one * 138, White, Mathf.Atan2(dive.y, dive.x) + (leftward
                        ? -Mathf.PI * .25f
                        : Mathf.PI * .25f), flipY: leftward);
                    break;
            }
        }

        // The cage arcs to the target in the first half, then either settles on it or bounces away.
        void Throw(int cell, BattleEffect effect, float t, bool caught)
        {
            if (markers == null)
                return;
            const float arrive = .45f;
            if (t < arrive)
            {
                float fly = t / arrive;
                var point = Vector2.Lerp(effect.position, effect.end, fly) + Vector2.up * (Mathf.Sin(fly * Mathf.PI) * 150);
                markers.Add(cell, point, Vector2.one * 84, White, -fly * 6.283f);
                return;
            }

            float rest = (t - arrive) / (1 - arrive);
            if (caught)
            {
                float squash = 1 + Mathf.Sin(Mathf.Min(1, rest * 3) * Mathf.PI) * .22f;
                markers.Add(cell, effect.end, new Vector2(96 * squash, 96 / squash), Fade((1 - rest) * 4));
            }
            else
            {
                var bounce = effect.end + new Vector2(-150 * rest, 170 * rest - 260 * rest * rest);
                markers.Add(cell, bounce, Vector2.one * 84, Fade(1 - rest), rest * 9);
            }
        }

        void Statuses()
        {
            foreach (var enemy in battle.enemies)
            {
                if (enemy.dead || !enemy.visible)
                    continue;
                var def = enemy.def;
                float size = def.size;
                Vector2 point = enemy.position;
                float feet = point.y - size * .43f;
                bool dash = def.behavior == MonsterBehavior.Tiger && enemy.age % 5 > 3.8f;
                if (def.behavior == MonsterBehavior.Burrow)
                {
                    float cycle = enemy.age % 7;
                    if (cycle < .45f)
                        Flip(Dust, new Vector2(point.x, feet), size * .9f, cycle / .45f, enemy.id);
                    else if (cycle >= 2.4f && cycle < 2.85f)
                        Flip(Dust, new Vector2(point.x, feet), size * .9f, (cycle - 2.4f) / .45f, enemy.id);
                }

                if (enemy.charging || dash)
                    Flip(Dust, new Vector2(point.x + size * .3f, feet), size * .5f, Mathf.Repeat(enemy.age * 2.5f, 1), enemy.id);
                if (markers == null)
                    continue;
                Vector2 head = point + Vector2.up * (size * .36f);
                if (battle.IsDazed(enemy))
                    markers.Add(Daze, head + Vector2.up * 16, Vector2.one * Mathf.Clamp(size * .2f, 48, 84), White, -time * 5);
                else if (enemy.stun > 0)
                    for (int i = 0; i < 3; i++)
                    {
                        float orbit = time * 5 + i * 2.094f;
                        float depth = Mathf.Sin(orbit);
                        markers.Add(StunStar,
                            head + new Vector2(Mathf.Cos(orbit) * size * .2f, depth * size * .06f + 12),
                            Vector2.one * (30 * (.85f - depth * .15f)),
                            White,
                            orbit * .5f);
                    }

                bool guarded = battle.EnemyBuff(BuffId.Shield) > 0, rallied = battle.EnemyBuff(BuffId.Rally) > 0;
                int count = (enemy.slow > 0
                    || battle.Buff(BuffId.Freeze) > 0
                    ? 1
                    : 0) + (enemy.poison > 0
                    ? 1
                    : 0) + (enemy.burn > 0
                    ? 1
                    : 0) + (guarded
                    ? 1
                    : 0) + (rallied
                    ? 1
                    : 0);
                if (count > 0)
                {
                    // Sits above the health bar, and above the target marker when this enemy is locked.
                    float y = point.y + size * .52f + (enemy.id == battle.targetId ? 80 : 30);
                    float x = point.x - (count - 1) * 22;
                    if (enemy.slow > 0 || battle.Buff(BuffId.Freeze) > 0)
                    {
                        Icon(Frost, x, y, 0, enemy.id);
                        x += 44;
                    }

                    if (enemy.poison > 0)
                    {
                        Icon(Poison, x, y, 1, enemy.id);
                        x += 44;
                    }

                    if (guarded)
                    {
                        Icon(Armor, x, y, 2, enemy.id);
                        x += 44;
                    }

                    if (rallied)
                    {
                        Icon(Rally, x, y, 3, enemy.id, EnemyRay);
                        x += 44;
                    }

                    if (enemy.burn > 0)
                        markers.Add(Burn, new Vector2(x, y), Vector2.one * (42 * (1 + Mathf.Sin(time * 17 + enemy.id) * .1f)), White);
                }

                if (enemy.warning)
                    markers.Add(Warning,
                        point + new Vector2(-size * .5f, size * .32f),
                        Vector2.one * (62 * (1 + Mathf.Sin(time * 14) * .14f)),
                        White);
                if (enemy.charging || dash)
                    for (int i = 0; i < 2; i++)
                    {
                        float slide = Mathf.Repeat(time * 2.5f + i * .5f, 1);
                        markers.Add(Charge, point + new Vector2(-size * .5f - slide * 56, 0), Vector2.one * 66, Fade(1 - slide));
                    }

                if ((def.behavior == MonsterBehavior.Enrage || def.boss) && enemy.hp < enemy.maxHp * .5f)
                    markers.Add(Rage,
                        head + new Vector2(size * .2f, size * .1f),
                        Vector2.one * (46 * (1 + Mathf.Sin(time * 10 + enemy.id) * .18f)),
                        White);
                if (enemy.flash > 0 && (enemy.burrowed || dash || def.armor >= .3f))
                    markers.Add(Armor, point + new Vector2(-size * .3f, size * .08f), Vector2.one * 46, Fade(enemy.flash / .1f));
            }
        }

        void Icon(int cell,
            float x,
            float y,
            int slot,
            int seed,
            Color32? tint = null) => markers.Add(cell,
            new Vector2(x, y + Mathf.Sin(time * 4 + seed + slot) * 3),
            Vector2.one * 42,
            tint ?? White);
        void Fortress()
        {
            float x = battle.playerX;
            float guard = battle.Buff(BuffId.Shield);
            if (guard > 0 && shield != null)
            {
                // Brightens and swells for a moment when it soaks a hit (the "shake" event with size 1).
                bool struck = false;
                foreach (var effect in battle.effects)
                    if (effect.kind == FxKind.Web && effect.visual == "shake" && effect.size <= 1)
                    {
                        struck = true;
                        break;
                    }

                float alpha = (struck ? 1 : .72f + Mathf.Sin(time * 8) * .08f) * Mathf.Clamp01(guard * 4);
                shield.Add(0, new Vector2(x, 440), new Vector2(430, 680) * (struck ? 1.03f : 1), Fade(alpha));
            }

            if (battle.Buff(BuffId.Slow) > 0 && impacts != null)
                impacts.Add(WebSplat * 4 + 1, new Vector2(x + 30, 300), Vector2.one * 280, Fade(Mathf.Min(.8f, battle.Buff(BuffId.Slow) * 2)));
            if (markers == null)
                return;
            if (battle.Buff(BuffId.Rally) > 0)
                for (int i = 0; i < 3; i++)
                {
                    float rise = Mathf.Repeat(time * .9f + i / 3f, 1);
                    markers.Add(Rally, new Vector2(x - 150 + i * 150, 230 + rise * 170), Vector2.one * 48, Fade(Mathf.Sin(rise * Mathf.PI)));
                }

            // Debuffs on the fortress line up beside the roof.
            var slotPoint = new Vector2(x + 185, Ground + floors * 80 + 70);
            if (battle.Buff(BuffId.Poison) > 0)
            {
                markers.Add(Poison, slotPoint, Vector2.one * Pulse(54), White);
                slotPoint.x += 56;
            }

            if (battle.Buff(BuffId.Frost) > 0 || battle.EnemyBuff(BuffId.Freeze) > 0)
                markers.Add(Frost, slotPoint, Vector2.one * Pulse(54), White);
            // Crew and companions see stars while knocked back.
            foreach (var unit in battle.units)
            {
                if (unit.dead || !unit.visible || unit.stun <= 0)
                    continue;
                for (int i = 0; i < 3; i++)
                {
                    float orbit = time * 5 + i * 2.094f;
                    markers.Add(StunStar,
                        unit.position + new Vector2(Mathf.Cos(orbit) * 26, 56 + Mathf.Sin(orbit) * 8),
                        Vector2.one * (22 * (.85f - Mathf.Sin(orbit) * .15f)),
                        White,
                        orbit * .5f);
                }
            }

            Opponent();
        }

        // Arena: the opponent's lasting skills, drawn on the enemy side.
        void Opponent()
        {
            if (!battle.arena)
                return;
            var tank = new Vector2(battle.playerX + 50, 250);
            if (battle.EnemyBuff(BuffId.Drone) > 0)
            {
                // A hovering spiked drone that fires a bolt at the fortress every 0.3 s, matching its damage ticks.
                var hover = new Vector2(battle.playerX + 900, 640 + Mathf.Sin(time * 4) * 14);
                markers.Add(Charge, hover + Vector2.left * 60, Vector2.one * 40, Fade(.5f + Mathf.Sin(time * 12) * .3f));
                if (projectiles != null)
                {
                    projectiles.Add(15, hover, Vector2.one * 84, White, time * 3);
                    Vector2 path = tank - hover;
                    projectiles.Add(14, hover + path * Mathf.Repeat(time / .3f, 1), Vector2.one * 56, EnemyRay, Mathf.Atan2(path.y, path.x));
                }
            }

            if (battle.EnemyDecoyHp > 0 && impacts != null)
            {
                float front = float.MaxValue;
                foreach (var enemy in battle.enemies)
                    if (!enemy.dead && enemy.position.x < front)
                        front = enemy.position.x;
                if (front < float.MaxValue)
                    impacts.Add(Portal * 4 + 1, new Vector2(front - 120, 300), Vector2.one * Pulse(170), Fade(.85f), time * 1.5f);
            }
        }

        float Pulse(float size) => size * (1 + Mathf.Sin(time * 6) * .08f);
        // Plus signs that rise and fade; positions come from the seed, so they stay put across frames.
        void Pluses(Vector2 center, float spread, float rise, int count, float t, int seed)
        {
            if (markers == null)
                return;
            for (int i = 0; i < count; i++)
            {
                float offset = Hash(seed, i), delay = Hash(seed, i + 31) * .35f;
                float local = Mathf.Clamp01((t - delay) / (1 - delay));
                if (local <= 0)
                    continue;
                var point = center + new Vector2((offset - .5f) * 2 * spread, (Hash(seed, i + 67) - .5f) * spread * .5f + rise * local);
                markers.Add(HealPlus, point, Vector2.one * (26 + offset * 14), Fade(Mathf.Sin(local * Mathf.PI) * 1.4f));
            }
        }

        // Four frames: flash, peak, break-up, wisps. The last frame fades out.
        void Flip(int effect,
            Vector2 center,
            float size,
            float t,
            int seed,
            float angle = 0,
            Color32? tint = null,
            bool grow = true,
            bool flipX = false,
            bool flipY = false)
        {
            if (impacts == null)
                return;
            // The flash is a small sparkle, so it gets a short beat and the peak holds longest.
            int frame = t < .12f ? 0 : t < .5f ? 1 : t < .78f ? 2 : 3;
            float fade = (t - .78f) / .22f;
            float alpha = frame < 3 ? 1 : 1 - fade * fade;
            var color = tint ?? White;
            color.a = (byte)(Mathf.Clamp01(alpha) * 255);
            if (grow)
                size *= Mathf.Lerp(.84f, 1.12f, t);
            impacts.Add(effect * 4 + frame, center, Vector2.one * size, color, angle, flipX, flipY);
        }

        static Color32 Fade(float alpha) => new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alpha) * 255));
        static float Hash(int seed, int index) => Mathf.Repeat(Mathf.Sin(seed * 12.9898f + index * 78.233f) * 43758.5453f, 1);
        public void Dispose()
        {
            projectiles?.Dispose();
            impacts?.Dispose();
            markers?.Dispose();
            beams?.Dispose();
            particles?.Dispose();
            shield?.Dispose();
        }
    }
}
