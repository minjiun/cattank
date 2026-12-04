using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class BattleView
    {
        public readonly GameObject root;
        public Camera camera;
        readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        readonly Dictionary<int, Transform> actors = new Dictionary<int, Transform>(), projectiles = new Dictionary<int, Transform>();
        sealed class ActorVisual
        {
            public Transform body, shadow, fill, healthBack, pivot, weapon;
            public float barWidth, barHeight;
            public SpriteRenderer bodyRenderer, weaponRenderer;
            public MonsterSpriteAnimator animation;
        }

        readonly Dictionary<int, ActorVisual> actorVisuals = new Dictionary<int, ActorVisual>();
        readonly Stack<Transform> projectilePool = new Stack<Transform>();
        public int CreatedProjectileViews { get; private set; }

        readonly HashSet<int> alive = new HashSet<int>();
        readonly List<int> retired = new List<int>();
        readonly List<GameObject> spriteFxPool = new List<GameObject>(), lineFxPool = new List<GameObject>();
        int spriteFxCursor, lineFxCursor;
        Transform tank, shield, decoyView, targetRing, targetMarker;
        Sprite square, disk, ring;
        Material lineMaterial;
        Mesh skyMesh;
        Material skyMaterial;
        int shownFloors = -1;
        public CombatVfxPlayer combatVfx;
        readonly MonsterAnimationLibrary monsterAnimations;
        readonly VfxKit.NativeWeaponVfx nativeWeaponVfx;
        readonly VfxKit.WebCombatVfx webVfx;
        readonly VfxKit.BattleArtVfx artVfx;
        static readonly Color UnitHitTint = new Color(1f, .42f, .38f);
        static readonly System.Predicate<BattleEffect> RenderedByWeb = VfxKit.WebCombatVfx.Handles;
        public bool UsesNativeWeaponVfx => nativeWeaponVfx != null;
        public bool UsesWebWeaponVfx => webVfx != null;

        public BattleView(Camera cam, int stageIndex = 0, bool useNativeWeaponVfx = false, bool useWebWeaponVfx = false)
        {
            camera = cam;
            root = new GameObject("Battle World");
            // Hiệu ứng chiến đấu là một chuỗi dự phòng, không phải ba hệ chạy song song:
            //   1. webVfx (+ artVfx phủ ảnh vẽ tay): hệ chính trong trận.
            //   2. nativeWeaponVfx: chỉ dùng khi hệ 1 không tạo được (thiếu shader/ảnh) hoặc bị tắt.
            //   3. Hiệu ứng thủ tục trong BattleView.WeaponEffects và combatVfx: khi cả hai hệ trên vắng mặt
            //      (cảnh nền màn chính, các bài kiểm tra trong Editor).
            combatVfx = new CombatVfxPlayer(root.transform);
            if (useWebWeaponVfx)
                webVfx = VfxKit.WebCombatVfx.Create(root.transform);
            // Ảnh vẽ tay trong Resources/BattleVFX phủ lên hình khối; thiếu tấm nào thì phần đó vẫn dùng hình khối.
            if (webVfx != null)
            {
                artVfx = VfxKit.BattleArtVfx.Create(root.transform);
                webVfx.PaintedImpacts = artVfx != null && artVfx.HasImpacts;
                webVfx.PaintedBeams = artVfx != null && artVfx.HasBeams;
                webVfx.PaintedShield = artVfx != null && artVfx.HasShield;
                webVfx.Art = artVfx;
            }

            if (webVfx == null && useNativeWeaponVfx)
            {
                nativeWeaponVfx = VfxKit.NativeWeaponVfx.Create(root.transform);
                nativeWeaponVfx?.Warm();
            }

            monsterAnimations = Resources.Load<MonsterAnimationLibrary>("MonsterAnimations");
            square = UnityEngine.Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.one * .5f, 1);
            disk = Shape(false);
            ring = Shape(true);
            lineMaterial = new Material(Shader.Find("Sprites/Default"));
            if (!LoadScenery(stageIndex))
                Landscape();
            CreateWorldActors();
        }

        Sprite Shape(bool hollow)
        {
            var tx = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            tx.name = hollow ? "Shield Ring" : "Circle";
            var pixels = new Color[128 * 128];
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(64, 64));
                    float a = Mathf.Clamp01(64 - d) * (hollow ? Mathf.Clamp01(d - 60) : 1);
                    pixels[y * 128 + x] = new Color(1, 1, 1, a);
                }

            tx.SetPixels(pixels);
            tx.Apply();
            return UnityEngine.Sprite.Create(tx, new Rect(0, 0, 128, 128), Vector2.one * .5f, 128);
        }

        const float AuxBirdWidth = 80;
        public Sprite Art(string name)
        {
            if (string.IsNullOrEmpty(name))
                return square;
            if (sprites.TryGetValue(name, out var s))
                return s;
            var tx = Resources.Load<Texture2D>("Art/" + name);
            if (!tx)
                return square;
            s = UnityEngine.Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), Vector2.one * .5f, tx.width);
            sprites[name] = s;
            return s;
        }

        // Hoạt ảnh của trùm vùng: tấm "<skin>-sheet" gồm 4 cột × 4 hàng ô bằng nhau, hàng từ trên xuống là đứng, đi, đánh,
        // trúng đòn. Trong mỗi ô, hình đứng yên là ảnh trùm thu còn 80% bề ngang ô, lề trái/phải và lề trên bằng 10% bề
        // ngang ô (ô 640×480: ảnh 512×384 đặt ở 64,64). Không có tấm này thì trùm là ảnh tĩnh.
        readonly Dictionary<string, MonsterAnimationLibrary.Entry> bossSheets = new Dictionary<string, MonsterAnimationLibrary.Entry>();

        MonsterAnimationLibrary.Entry BossSheet(string skin)
        {
            if (string.IsNullOrEmpty(skin))
                return null;
            if (bossSheets.TryGetValue(skin, out var entry))
                return entry;
            var tx = Resources.Load<Texture2D>("Art/" + skin + "-sheet");
            if (tx && tx.width >= 4 && tx.height >= 4)
            {
                int cw = tx.width / 4, ch = tx.height / 4;
                // MonsterSpriteAnimator đặt điểm neo ở -0,43 cỡ quái; tâm ảnh trùm phải rơi đúng tâm quái như ảnh tĩnh.
                float still = cw * .8f, centerFromBottom = ch - cw * .1f - still * .375f;
                var pivot = new Vector2(.5f, (centerFromBottom - .43f * still) / ch);
                var rows = new Sprite[4][];
                for (int row = 0; row < 4; row++)
                {
                    rows[row] = new Sprite[4];
                    for (int col = 0; col < 4; col++)
                        rows[row][col] = UnityEngine.Sprite.Create(tx, new Rect(col * cw, tx.height - (row + 1) * ch, cw, ch), pivot, cw);
                }

                entry = new MonsterAnimationLibrary.Entry
                {
                    species = skin,
                    idle = rows[0],
                    run = rows[1],
                    attack = rows[2],
                    hit = rows[3],
                    enterRun = new Sprite[0],
                    idleTime = .2f,
                    runTime = .12f,
                    attackTime = .11f,
                    hitTime = .07f,
                    referenceWidth = still,
                    cellWidth = cw
                };
            }

            bossSheets[skin] = entry;
            return entry;
        }

        Transform Sprite(string name, Sprite art, Vector2 pos, Vector2 size, Color color, int order, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent ?? root.transform, false);
            go.transform.localPosition = new Vector3(pos.x, pos.y, 0);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = art;
            sr.color = color;
            sr.sortingOrder = order;
            float ratio = art.rect.height / art.rect.width;
            go.transform.localScale = new Vector3(size.x, size.y / ratio, 1);
            return go.transform;
        }

        Transform Rect(string name,
            Vector2 pos,
            Vector2 size,
            string color,
            int order,
            Transform parent = null) => Sprite(name,
            square,
            pos,
            size,
            Catalog.Color(color),
            order,
            parent);
        Transform Image(string name, Vector2 pos, float width, int order, Transform parent = null, bool flip = false)
        {
            var s = Art(name);
            var t = Sprite(name, s, pos, new Vector2(width, width * s.rect.height / s.rect.width), Color.white, order, parent);
            t.GetComponent<SpriteRenderer>().flipX = flip;
            return t;
        }

        Transform ProjectileSprite(string name, Sprite art, Vector2 pos, Vector2 size, Color color, int order)
        {
            if (projectilePool.Count == 0)
            {
                CreatedProjectileViews++;
                return Sprite(name, art, pos, size, color, order);
            }

            var item = projectilePool.Pop();
            item.gameObject.SetActive(true);
            item.name = name;
            item.localPosition = pos;
            item.localRotation = Quaternion.identity;
            item.localScale = new Vector3(size.x, size.y / (art.rect.height / art.rect.width), 1);
            var renderer = item.GetComponent<SpriteRenderer>();
            renderer.sprite = art;
            renderer.color = color;
            renderer.sortingOrder = order;
            return item;
        }

        void FxSprite(string name,
            Sprite art,
            Vector2 pos,
            float size,
            Color color,
            int order) => FxSprite(name,
            art,
            pos,
            Vector2.one * size,
            color,
            0,
            order);
        void FxSprite(string name, Sprite art, Vector2 pos, Vector2 scale, Color color, float angle, int order)
        {
            if (spriteFxCursor == spriteFxPool.Count)
            {
                var go = new GameObject("Pooled Sprite FX", typeof(SpriteRenderer));
                go.transform.SetParent(root.transform, false);
                spriteFxPool.Add(go);
            }

            var item = spriteFxPool[spriteFxCursor++];
            item.SetActive(true);
            item.name = name;
            item.transform.localPosition = pos;
            item.transform.localScale = new Vector3(scale.x, scale.y, 1);
            item.transform.localRotation = Quaternion.Euler(0, 0, angle);
            var sr = item.GetComponent<SpriteRenderer>();
            sr.sprite = art;
            sr.color = color;
            sr.sortingOrder = order;
        }

        LineRenderer FxLine()
        {
            if (lineFxCursor == lineFxPool.Count)
            {
                var go = new GameObject("Pooled Beam FX", typeof(LineRenderer));
                go.transform.SetParent(root.transform, false);
                var lr = go.GetComponent<LineRenderer>();
                lr.sharedMaterial = lineMaterial;
                lr.sortingOrder = 48;
                lineFxPool.Add(go);
            }

            var item = lineFxPool[lineFxCursor++];
            item.SetActive(true);
            return item.GetComponent<LineRenderer>();
        }

        void Polygon(string name, Vector2[] points, string color, int order)
        {
            // Mountain strip triangulated against the ground line.
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            for (int i = 0; i < points.Length; i++)
            {
                vertices.Add(points[i]);
                vertices.Add(new Vector3(points[i].x, 0, 0));
            }

            for (int i = 0; i < points.Length - 1; i++)
            {
                int a = i * 2;
                indices.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 });
            }

            var mesh = new Mesh
            {
                name = name
            };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"))
            {
                color = Catalog.Color(color)
            };
            renderer.sortingOrder = order;
        }

        void Sky(System.Random rng)
        {
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();
            // Opaque sky samples the white centre of the existing circle texture.
            // Circle quads follow in the original back-to-front drawing order.
            void Quad(Vector2 pos, Vector2 size, Color bottom, Color top, bool circle)
            {
                int start = vertices.Count;
                Vector2 min = pos - size * .5f, max = pos + size * .5f;
                vertices.Add(new Vector3(min.x, min.y));
                vertices.Add(new Vector3(min.x, max.y));
                vertices.Add(new Vector3(max.x, max.y));
                vertices.Add(new Vector3(max.x, min.y));
                colors.Add(bottom);
                colors.Add(top);
                colors.Add(top);
                colors.Add(bottom);
                uvs.Add(circle ? Vector2.zero : Vector2.one * .5f);
                uvs.Add(circle ? Vector2.up : Vector2.one * .5f);
                uvs.Add(circle ? Vector2.one : Vector2.one * .5f);
                uvs.Add(circle ? Vector2.right : Vector2.one * .5f);
                indices.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }

            void Circle(Vector2 pos, Vector2 size, Color color) => Quad(pos, size, color, color, true);
            Color horizon = Catalog.Color("#062b48"), middle = Catalog.Color("#079cc5"), zenith = Catalog.Color("#0872b1");
            Quad(new Vector2(800, 170), new Vector2(2400, 840), horizon, middle, false);
            Quad(new Vector2(800, 870), new Vector2(2400, 560), middle, zenith, false);
            Circle(new Vector2(790, 580), new Vector2(460, 460), new Color(.2f, 1, .9f, .08f));
            Circle(new Vector2(790, 580), new Vector2(354, 354), Catalog.Color("#57e9df"));
            for (int i = 0; i < 18; i++)
                Circle(new Vector2(790 + (float)(rng.NextDouble() - .5) * 240, 580 + (float)(rng.NextDouble() - .5) * 240),
                    new Vector2(28 + i % 4 * 12, 20 + i % 3 * 9),
                    new Color(.2f, .7f, .75f, .13f));
            for (int i = 0; i < 90; i++)
                Circle(new Vector2((float)rng.NextDouble() * 2000 - 200, 400 + (float)rng.NextDouble() * 500),
                    Vector2.one * (1 + i % 3),
                    new Color(1, .95f, .7f, .3f + i % 4 * .15f));
            skyMesh = new Mesh
            {
                name = "Combined Moon Sky"
            };
            skyMesh.SetVertices(vertices);
            skyMesh.SetColors(colors);
            skyMesh.SetUVs(0, uvs);
            skyMesh.SetTriangles(indices, 0);
            skyMesh.RecalculateBounds();
            skyMesh.UploadMeshData(true);
            skyMaterial = new Material(Shader.Find("Sprites/Default"))
            {
                name = "Combined Moon Sky",
                mainTexture = disk.texture
            };
            var go = new GameObject("Blue Moon Sky", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = skyMesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = skyMaterial;
            renderer.sortingOrder = -110;
        }

        void Landscape()
        {
            var theme = Resources.Load<StudioUITheme>("UI/Mockup/MockupGameTheme");
            var background = theme ? theme.Get("bg_battle") : null;
            if (background)
            {
                var go = new GameObject("Mockup Kit Battle Background", typeof(SpriteRenderer));
                go.transform.SetParent(root.transform, false);
                go.transform.localPosition = new Vector3(800, 450, 0);
                go.transform.localScale = new Vector3(1600 / background.bounds.size.x, 900 / background.bounds.size.y, 1);
                var renderer = go.GetComponent<SpriteRenderer>();
                renderer.sprite = background;
                renderer.sortingOrder = -110;
                return;
            }

            var rng = new System.Random(19);
            Sky(rng);
            for (int layer = 0; layer < 3; layer++)
            {
                var points = new List<Vector2>();
                for (float x = -400; x < 2100; x += 100)
                {
                    float y = 400 - layer * 90 + (float)rng.NextDouble() * 150;
                    points.Add(new Vector2(x, y - 80));
                    points.Add(new Vector2(x + 20, y - 30));
                    points.Add(new Vector2(x + 45, y));
                    points.Add(new Vector2(x + 70, y - 25));
                }

                Polygon("Mountain Layer " + layer, points.ToArray(), new[] { "#0c6790", "#0b5477", "#103e5f" }[layer], -100 + layer);
            }

            Rect("Moon Road", new Vector2(800, 150), new Vector2(2400, 50), "#5086a1", -80);
            Rect("Road Edge", new Vector2(800, 72), new Vector2(2400, 105), "#32627f", -79);
            for (int i = 0; i < 100; i++)
                Sprite("Road Stone",
                    disk,
                    new Vector2((float)rng.NextDouble() * 2200 - 300, (float)rng.NextDouble() * 160),
                    new Vector2(5 + i % 6 * 8, 2 + i % 3),
                    Catalog.Color(i % 2 == 0
                    ? "#224d6c"
                    : "#6698aa"), -78);
            foreach (float x in new[]
            {
                42,
                610,
                1000,
                1480
            }

            )
                for (int i = 0; i < 3; i++)
                {
                    var t = Rect("Moon Crystal", new Vector2(x + i * 13, 193 + i * 6), new Vector2(12, 40 + i * 10), i % 2 == 0
                        ? "#70e5e4"
                        : "#42b8d2", -20);
                    t.localEulerAngles = new Vector3(0, 0, (i - 1) * 15);
                }
        }

        void CreateWorldActors()
        {
            tank = new GameObject("Modular Cat Fortress").transform;
            tank.SetParent(root.transform, false);
            shield = Sprite("Energy Shield", ring, new Vector2(290, 440), new Vector2(410, 660), new Color(.4f, 1, 1, .6f), 29);
            decoyView = Image("cat-0", Vector2.zero, 95, 25);
            decoyView.name = "Decoy";
            decoyView.gameObject.SetActive(false);
            targetRing = Sprite("Locked Target", ring, Vector2.zero, Vector2.one * 150, Catalog.Color("#ffcf75"), 49);
            targetRing.gameObject.SetActive(false);
            targetMarker = Sprite("Target Marker", Art("Interface/IconRefresh/Target"), Vector2.zero, Vector2.one * 47, Color.white, 52);
            targetMarker.gameObject.SetActive(false);
        }

        void Fortress(int floors)
        {
            foreach (Transform child in tank)
                Object.Destroy(child.gameObject);
            Sprite("Chassis", Art("fortress-chassis"), new Vector2(0, 35), new Vector2(320, 73), Color.white, 13, tank);
            var deck = Art("fortress-floor");
            for (int i = 0; i < floors; i++)
                Sprite("Floor " + (i + 1), deck, new Vector2(0, 94 + i * 80), new Vector2(272, 101), Color.white, 11, tank);
            Sprite("Command Roof", Art("fortress-roof"), new Vector2(0, floors * 80 + 88), new Vector2(274, 82), Color.white, 13, tank);
            shownFloors = floors;
        }

        Transform ActorView(Actor a)
        {
            var group = new GameObject(a.role + " " + a.id).transform;
            group.SetParent(root.transform, false);
            float barWidth, barHeight;
            if (a.def != null)
            {
                Sprite("Shadow",
                    disk,
                    new Vector2(0, -a.def.size * .4f),
                    new Vector2(a.def.size * .9f, a.def.size * .12f),
                    new Color(0, .1f, .2f, .3f),
                    5,
                    group);
                Image(BossRoster.Art(a.def), Vector2.zero, a.def.size, 16, group, true).name = "Body";
                var sheet = BossSheet(a.def.skin);
                if (sheet != null)
                    group.Find("Body").gameObject.AddComponent<MonsterSpriteAnimator>().fixedEntry = sheet;
                else if (a.def.skin == null && monsterAnimations && monsterAnimations.Find(a.asset) != null)
                    group.Find("Body").gameObject.AddComponent<MonsterSpriteAnimator>().library = monsterAnimations;
                // Thanh máu ngắn, dày, có viền tối: dài theo cỡ quái nhưng có trần, để quái to ở xa không kéo một vạch qua màn hình.
                barWidth = Mathf.Clamp(a.def.size * .5f, 46, a.def.boss ? 190 : 116);
                barHeight = a.def.boss ? 11 : 8;
                Rect("Health Back", new Vector2(0, a.def.size * .52f), new Vector2(barWidth + 6, barHeight + 6), "#0a0d1c", 50, group);
                Rect("Health Fill", new Vector2(0, a.def.size * .52f), new Vector2(barWidth, barHeight), a.def.boss
                    ? "#ffc93c"
                    : "#ff5a6e", 51, group);
            }
            else
            {
                if (!string.IsNullOrEmpty(a.cat))
                {
                    bool tower = a.role == UnitRole.Tower, companion = a.role == UnitRole.Companion;
                    // Mèo dáng nằm (bộ ảnh 25/11): đầu lệch phải và thấp, nên mũ dịch sang phải và hạ xuống, áo ôm phần thân.
                    if (companion)
                        Image(a.cat, new Vector2(-5, 17), 110, 20, group).name = "Body";
                    else
                    {
                        Image(a.cat, tower ? new Vector2(-63, 8) : new Vector2(-8, 14), tower ? 74 : 60, 20, group).name = "Body";
                        Image("uniform-" + a.index % 10, tower ? new Vector2(-61, -4) : new Vector2(-6, 2), tower ? 44 : 38, 21, group);
                        Image("hat-" + a.index % 10, tower ? new Vector2(-52, 31) : new Vector2(2, 33), tower ? 40 : 34, 22, group);
                    }
                }

                if (a.role != UnitRole.Companion)
                {
                    var pivot = new GameObject("Weapon Pivot").transform;
                    pivot.SetParent(group, false);
                    Image(a.weapon.asset, new Vector2(a.role == UnitRole.Tower ? 20 : 13, 0), a.role == UnitRole.Tower
                        ? 117
                        : a.role == UnitRole.Aux
                        ? AuxBirdWidth
                        : 57, 24, pivot, a.weapon.flip).name = "Weapon";
                }

                barWidth = 54;
                barHeight = 6;
                Rect("Health Back", new Vector2(0, a.role == UnitRole.Companion ? 85 : 55), new Vector2(barWidth + 6, barHeight + 6), "#0a0d1c", 50, group);
                Rect("Health Fill", new Vector2(0, a.role == UnitRole.Companion ? 85 : 55), new Vector2(barWidth, barHeight), "#8ef587", 51, group);
            }

            var body = group.Find("Body");
            var pivotView = group.Find("Weapon Pivot");
            var weapon = pivotView ? pivotView.Find("Weapon") : null;
            actorVisuals[a.id] = new ActorVisual
            {
                body = body,
                shadow = group.Find("Shadow"),
                fill = group.Find("Health Fill"),
                barWidth = barWidth,
                barHeight = barHeight,
                healthBack = group.Find("Health Back"),
                pivot = pivotView,
                weapon = weapon,
                bodyRenderer = body ? body.GetComponent<SpriteRenderer>() : null,
                weaponRenderer = weapon ? weapon.GetComponent<SpriteRenderer>() : null,
                animation = body ? body.GetComponent<MonsterSpriteAnimator>() : null
            };
            actors[a.id] = group;
            return group;
        }

        public void Render(Battle b)
        {
            using (new GamePerformance.Scope(GamePerformance.Area.World))
            {
                // Vẽ theo toạ độ hiển thị của màn dọc (xem Battle.EnterViewSpace).
                b.EnterViewSpace();
                try
                {
                    RenderCore(b);
                }
                finally
                {
                    b.LeaveViewSpace();
                }
            }
        }

        void RenderCore(Battle b)
        {
            b.useWebEffects = webVfx != null;
            followX = b.playerX;
            ScrollScenery(b.playerX);
            int floors = b.classic ? 5 : b.profile.FloorCount;
            if (shownFloors != floors)
                Fortress(floors);
            PlaceFortressAndMarkers(b);

            DrawActors(b);

            RetireActors();

            alive.Clear();
            spriteFxCursor = 0;
            lineFxCursor = 0;
            weaponShake = Vector2.zero;
            bool simulated = webVfx == null || webVfx.Begin(b);
            artVfx?.Begin(b, floors, simulated);
            nativeWeaponVfx?.Begin(b);
            bool emitRocketSmoke = webVfx == null && SampleRocketSmoke(b);
            DrawProjectiles(b, emitRocketSmoke);

            if (webVfx == null)
                DrawRocketSmoke(b.time);
            else
            {
                webVfx.End();
                weaponShake = webVfx.CameraKick;
            }

            DrawOrbs(b);

            RetireProjectiles();

            artVfx?.End();
            combatVfx.Render(b, webVfx == null ? null : RenderedByWeb);
            DrawEffects(b);
            if (nativeWeaponVfx != null && nativeWeaponVfx.CameraKick.sqrMagnitude > weaponShake.sqrMagnitude)
                weaponShake = nativeWeaponVfx.CameraKick;
            Resize();
        }

        // Pháo đài, khiên, mồi nhử và vòng khoá mục tiêu.
        void PlaceFortressAndMarkers(Battle b)
        {
            tank.localPosition = new Vector3(b.playerX, 175 + Mathf.Sin(b.time * 9) * .8f, 0);
            shield.gameObject.SetActive(webVfx == null && b.Buff(BuffId.Shield) > 0);
            shield.localPosition = new Vector3(b.playerX, 440, 0);
            decoyView.gameObject.SetActive(b.decoy != null);
            if (b.decoy != null)
            {
                // Mồi nhử nhún nhảy trêu quái thay vì đứng im.
                decoyView.localPosition = b.decoy.position + Vector2.up * (Mathf.Abs(Mathf.Sin(b.time * 6)) * 12);
                decoyView.localEulerAngles = new Vector3(0, 0, Mathf.Sin(b.time * 7) * 7);
            }

            var target = b.enemies.Find(e => !e.dead && e.id == b.targetId);
            targetRing.gameObject.SetActive(target != null);
            targetMarker.gameObject.SetActive(target != null);
            if (target != null)
            {
                targetRing.localPosition = target.position;
                targetRing.localScale = Vector3.one * (target.def.size * 1.1f);
                targetMarker.localPosition = target.position + Vector2.up * (target.def.size * .52f + 28);
            }
        }

        // Quái và đơn vị: tạo hình lần đầu, sau đó cập nhật vị trí, hoạt ảnh và thanh máu.
        void DrawActors(Battle b)
        {
            alive.Clear();
            for (int actorIndex = 0; actorIndex < b.enemies.Count + b.units.Count; actorIndex++)
            {
                var a = actorIndex < b.enemies.Count ? b.enemies[actorIndex] : b.units[actorIndex - b.enemies.Count];
                alive.Add(a.id);
                if (!actors.TryGetValue(a.id, out var t))
                    t = ActorView(a);
                t.gameObject.SetActive(a.visible && (!a.dead || a.def != null));
                t.localPosition = new Vector3(a.position.x, a.position.y, 0);
                var visual = actorVisuals[a.id];
                var body = visual.body;
                if (a.def != null)
                {
                    var sr = visual.bodyRenderer;
                    var animation = visual.animation;
                    if (animation && animation.Sample(a))
                    {
                    }
                    else if (a.asset == "beast-0")
                    {
                        string pose = a.flash > 0
                            ? "hit"
                            : a.position.x > BattleTuning.ViewX(b.playerX + 150 + a.def.size * .25f, b.playerX)
                            ? "run"
                            : a.attack > 1.4f
                            ? "attack"
                            : "idle";
                        sr.sprite = Art("wolf-frames/" + pose + "-" + Mathf.FloorToInt(a.age * 10) % 6);
                        float width = a.def.size * 272 / 235;
                        body.localScale = new Vector3(width, width, 1);
                        body.localPosition = new Vector3(0, -a.def.size * .43f + 89 * a.def.size / 235, 0);
                    }
                    else
                        body.localEulerAngles = new Vector3(0, 0, Mathf.Sin(a.age * 6 + a.phase) * (a.def.flying ? 4 : 2));
                    Color c = a.slow > 0
                        || b.Buff(BuffId.Freeze) > 0
                        ? Catalog.Color("#8ad7ff")
                        : a.poison > 0
                        ? Catalog.Color("#bbf78b")
                        : a.burn > 0
                        ? Catalog.Color("#ffb479")
                        : Color.white;
                    if (webVfx != null && a.flash > 0)
                        c = Color.white;
                    else if (webVfx == null && a.weaponHitFlash > 0)
                        c = Color.Lerp(c, WeaponHitTint, a.weaponHitFlash / .08f);
                    c.a = a.dead ? Mathf.Clamp01(1 - (a.age - a.deathTime) * 2) : a.burrowed ? .25f : 1;
                    sr.color = c;
                    if (a.dead)
                    {
                        body.localPosition += Vector3.down * (a.age - a.deathTime) * 40;
                        body.localEulerAngles = new Vector3(0, 0, (a.age - a.deathTime) * -50);
                    }

                    var shadow = visual.shadow;
                    shadow.localPosition = new Vector3(0, 175 - a.position.y, 0);
                }
                else
                {
                    // Động tác bắn: lính mèo ngả người ra sau theo độ giật, thú đồng hành chồm tới.
                    float kick = Mathf.Min(a.recoil, 10);
                    if (a.role == UnitRole.Companion)
                        t.localPosition += new Vector3(kick * 1.6f, kick * .4f, 0);
                    else if (a.role == UnitRole.Infantry)
                    {
                        t.localPosition += new Vector3(-kick * .8f, 0, 0);
                        t.localEulerAngles = new Vector3(0, 0, kick * 1.1f);
                    }

                    // Mèo, thú đồng hành bị đánh thì nháy đỏ.
                    if (visual.bodyRenderer)
                        visual.bodyRenderer.color = a.flash > 0 ? Color.Lerp(Color.white, UnitHitTint, a.flash / .18f) : Color.white;
                    var pivot = visual.pivot;
                    if (pivot)
                    {
                        var weapon = visual.weaponRenderer;
                        weapon.sprite = Art(a.weapon.asset);
                        weapon.flipX = a.weapon.flip;
                        if (a.role == UnitRole.Aux)
                        {
                            // Module là chim chiến: bay lơ lửng, không xoay theo hướng ngắm.
                            float flap = b.time * 3.2f + a.index * 1.7f;
                            pivot.localEulerAngles = new Vector3(0, 0, Mathf.Sin(flap) * 5);
                            visual.weapon.localPosition = new Vector3(13 - a.recoil * .3f, Mathf.Sin(flap * 1.3f) * 6, 0);
                        }
                        else
                        {
                            pivot.localEulerAngles = new Vector3(0, 0, a.angle * Mathf.Rad2Deg);
                            visual.weapon.localPosition = new Vector3((a.role == UnitRole.Tower ? 20 : 13) - a.recoil, 0, 0);
                        }
                    }
                }

                var fill = visual.fill;
                float full = visual.barWidth, ratio = Mathf.Clamp01(a.hp / a.maxHp);
                fill.localScale = new Vector3(Mathf.Max(.001f, full * ratio), visual.barHeight, 1);
                fill.localPosition = new Vector3(-(1 - ratio) * full / 2, fill.localPosition.y, 0);
                // Còn đầy máu thì chưa cần thanh (trừ trùm): chiến trường đỡ rối, và mèo ở cảnh nền màn chính không đội thanh máu.
                bool hurt = ratio < .999f || (a.def != null && a.def.boss);
                fill.gameObject.SetActive(!a.dead && hurt && (!b.classic || a.def != null));
                visual.healthBack.gameObject.SetActive(fill.gameObject.activeSelf);
            }
        }

        // Quái và đơn vị đã rời trận thì huỷ hình.
        void RetireActors()
        {
            retired.Clear();
            foreach (int id in actors.Keys)
                if (!alive.Contains(id))
                    retired.Add(id);
            foreach (int id in retired)
            {
                Object.Destroy(actors[id].gameObject);
                actors.Remove(id);
                actorVisuals.Remove(id);
            }
        }

        // Đạn đang bay.
        void DrawProjectiles(Battle b, bool emitRocketSmoke)
        {
            foreach (var p in b.bullets)
            {
                Sprite webArt = null;
                if (webVfx != null)
                {
                    webVfx.Projectile(p, artVfx != null && artVfx.Projectile(p));
                    webArt = webVfx.ProjectileArt(p.weapon.kind);
                    if (!webArt)
                        continue;
                }

                if (nativeWeaponVfx != null && nativeWeaponVfx.Draw(p))
                    continue;
                alive.Add(p.id);
                if (!projectiles.TryGetValue(p.id, out var t))
                {
                    if (webArt)
                    {
                        float width = VfxKit.WebCombatVfx.ProjectileWidth(p.weapon.kind);
                        t = ProjectileSprite("Web " + p.weapon.kind,
                            webArt,
                            p.position,
                            new Vector2(width, width * webArt.rect.height / webArt.rect.width),
                            Color.white,
                            36);
                    }
                    else
                        t = CreateProjectileView(p);
                    projectiles[p.id] = t;
                }

                t.localPosition = new Vector3(p.position.x, p.position.y, 0);
                t.localEulerAngles = new Vector3(0, 0, (p.angle - (webArt ? .48f : 0)) * Mathf.Rad2Deg);
                if (webVfx == null && !p.enemy && Battle.HasWeaponEffects(p.weapon.kind))
                    DrawProjectileTrail(p, emitRocketSmoke);
            }
        }

        // Quả cầu xu rơi ra khi quái chết.
        void DrawOrbs(Battle b)
        {
            foreach (var orb in b.orbs)
            {
                if (orb.collected)
                    continue;
                if (artVfx != null && artVfx.Orb(orb))
                    continue;
                alive.Add(orb.id);
                if (!projectiles.TryGetValue(orb.id, out var t))
                {
                    t = ProjectileSprite("Loot Orb", disk, orb.position, Vector2.one * 14, Catalog.Color("#ffcf75"), 40);
                    projectiles[orb.id] = t;
                }

                t.localPosition = orb.position + Vector2.up * Mathf.Sin(orb.age * 4) * 7;
            }
        }

        // Viên đạn không còn trong trận trả hình về pool.
        void RetireProjectiles()
        {
            retired.Clear();
            foreach (int id in projectiles.Keys)
                if (!alive.Contains(id))
                    retired.Add(id);
            foreach (int id in retired)
            {
                var item = projectiles[id];
                item.gameObject.SetActive(false);
                projectilePool.Push(item);
                projectiles.Remove(id);
            }
        }

        // Hiệu ứng một lần (nổ, tia, vòng sáng) lấy từ pool; phần pool thừa thì ẩn đi.
        void DrawEffects(Battle b)
        {
            foreach (var e in b.effects)
            {
                if (e.kind == FxKind.Text || e.kind == FxKind.Web || webVfx != null && RenderedByWeb(e))
                    continue;
                if (Battle.HasWeaponEffects(e.weaponKind))
                {
                    if (nativeWeaponVfx == null || !nativeWeaponVfx.Draw(e))
                        DrawWeaponEffect(e);
                    continue;
                }

                float frac = 1 - e.life / e.maxLife;
                Color color = e.color;
                color.a = Mathf.Clamp01(e.life / e.maxLife);
                if (e.kind == FxKind.Beam || e.kind == FxKind.Lightning)
                {
                    var line = FxLine();
                    line.startColor = line.endColor = color;
                    line.startWidth = line.endWidth = e.size;
                    int count = e.kind == FxKind.Lightning ? 12 : 2;
                    line.positionCount = count;
                    for (int i = 0; i < count; i++)
                    {
                        Vector2 pos = Vector2.Lerp(e.position, e.end, i / (float)(count - 1));
                        if (i > 0 && i < count - 1)
                            pos.y += Mathf.Sin(i * 39 + b.time * 13) * 18;
                        line.SetPosition(i, pos);
                    }
                }
                else
                {
                    if (combatVfx.Handles(e))
                        continue;
                    float size = e.size * (1 + frac * 2);
                    FxSprite(e.kind, e.kind == FxKind.Ring || e.kind == FxKind.Explosion ? ring : disk, e.position, size, color, 46);
                    if (e.kind == FxKind.Explosion || e.kind == FxKind.Impact)
                        for (int i = 0; i < 6; i++)
                        {
                            float a = i * 1.047f;
                            var pos = e.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * e.size * frac;
                            FxSprite("Spark", disk, pos, Mathf.Max(2, 12 * (1 - frac)), color, 47);
                        }
                }
            }

            // Vòng đỏ báo chỗ đạn pháo của quái sắp rơi: đậm dần và co lại khi viên đạn tới gần.
            foreach (var shot in b.bullets)
            {
                if (!shot.lob || shot.dead)
                    continue;
                float near = Mathf.Clamp01(shot.age / shot.flight), wide = BattleTuning.LobRadius * 2;
                var spot = new Vector2(shot.end.x, 186);
                FxSprite("Lob Warning", disk, spot, new Vector2(wide, 30), new Color(1, .2f, .16f, .22f + .4f * near), 0, 45);
                FxSprite("Lob Warning Ring", ring, spot, new Vector2(wide * (1.9f - .9f * near), 30 * (1.9f - .9f * near)), new Color(1, .85f, .3f, .35f + .55f * near), 0, 46);
            }

            for (int i = spriteFxCursor; i < spriteFxPool.Count; i++)
                spriteFxPool[i].SetActive(false);
            for (int i = lineFxCursor; i < lineFxPool.Count; i++)
                lineFxPool[i].SetActive(false);
        }

        public static bool PortraitHub = true;
        // Vị trí pháo đài ở lần vẽ gần nhất: trong trận camera đi theo pháo đài để luôn thấy đủ phần chiến trường bên phải.
        float followX = BattleTuning.FortressHomeX;
        public void Resize()
        {
            camera.orthographic = true;
            // Màn dọc 900×1600. Trận: 1 đơn vị = 1 điểm, chiến trường nằm ở dải y 170..1070, thấy từ pháo đài −250 tới +650.
            // Màn chính: phóng 1,5 lần quanh pháo đài, cảnh phủ từ dưới thanh trên (92) tới thanh điều hướng (1442).
            float zoom = PortraitHub ? 1.55f : 1f, centerX = PortraitHub ? 550 : Mathf.Max(450, followX + 200), groundPx = PortraitHub ? 1486 : BattleTuning.DeckTop;
            // Cảnh phải cùng tỉ lệ và cùng tâm với khung giao diện 900×1600 (CatTanksGame.ToUI), kể cả khi màn hình
            // không phải 9:16 hoặc có tai thỏ: 1 điểm thiết kế = unit pixel, tâm khung nằm ở tâm vùng an toàn.
            Rect safe = Screen.safeArea;
            float unit = Mathf.Min(safe.width / 900f, safe.height / 1600f) * zoom;
            if (!(unit > 0))
                unit = Mathf.Max(1, Screen.height) / 1600f * zoom;
            Vector2 shift = (safe.center - new Vector2(Screen.width, Screen.height) / 2) / unit;
            camera.orthographicSize = Mathf.Max(1, Screen.height) / (2 * unit);
            camera.transform.position = new Vector3(centerX - shift.x + weaponShake.x, (800 - (1600 - groundPx)) / zoom - shift.y + weaponShake.y, -1000);
            camera.transform.rotation = Quaternion.identity;
        }

        public void Dispose()
        {
            Object.Destroy(skyMesh);
            Object.Destroy(skyMaterial);
            DisposeScenery();
            DisposeWeaponEffects();
            nativeWeaponVfx?.Dispose();
            webVfx?.Dispose();
            artVfx?.Dispose();
            Object.Destroy(root);
            foreach (var sprite in sprites.Values)
                Object.Destroy(sprite);
            Object.Destroy(disk.texture);
            Object.Destroy(ring.texture);
            Object.Destroy(disk);
            Object.Destroy(ring);
            Object.Destroy(square);
            Object.Destroy(lineMaterial);
        }
    }
}
