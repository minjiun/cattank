using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class CatTanksGame : MonoBehaviour
    {
        public Catalog db;
        public Profile profile;
        public Battle battle;
        public BattleView view;
        public bool inBattle, paused, muted;
        [SerializeField]
        bool useNativeWeaponVfx = true;
        [SerializeField]
        bool useWebWeaponVfx = true;
        public string page = PageId.March, tab = TabId.Cats, modal = ModalId.None, toast = "";
        public const string FreshStartPref = "CatTanks.FreshStartEachPlay";
        public int selectedCat, selectedTurret, selectedPet, bookTab, selectedOpponent;
        float toastUntil, soundAt;
        bool resolved;
        Dictionary<string, int> receipt;
        AudioSource audioSource;
        AudioClip shot, boom;
        Vector2 scroll;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void EnsureGame()
        {
            if (!PreviewIsolation.IsActive && !FindObjectOfType<CatTanksGame>())
                new GameObject("CatTanks").AddComponent<CatTanksGame>();
        }

        void Awake()
        {
#if UNITY_EDITOR
            EditorTestProfile.Configure();
#endif
            if (PreviewIsolation.IsActive)
            {
                enabled = false;
                return;
            }

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 144;
            db = Catalog.Load();
            profile = Profile.Load(db);
            muted = PlayerPrefs.GetInt("CatTanks.Muted", 0) != 0;
#if UNITY_EDITOR
            // Trong Editor, mỗi lần Play bắt đầu bằng hồ sơ mới (bật/tắt ở menu CatTanks > Chơi lại từ đầu mỗi lần Play).
            // Lượt kiểm thử tự động dùng hồ sơ riêng (TestSavePath) nên không bị đụng tới.
            if (Profile.TestSavePath == null && UnityEditor.EditorPrefs.GetBool(FreshStartPref, true))
            {
                profile = Profile.New(db);
                profile.Save();
            }

            // Menu CatTanks > Bỏ qua hướng dẫn tân thủ khi Play: để thử game mà không phải đi lại hướng dẫn mỗi lần.
            TutorialOff = UnityEditor.EditorPrefs.GetBool(SkipTutorialPref, false);
#endif
            var cam = Camera.main;
            if (!cam)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                cam = go.GetComponent<Camera>();
            }

            cam.backgroundColor = Catalog.Color("#041828");
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.farClipPlane = 3000;
            if (!FindObjectOfType<Light>())
            {
                var light = new GameObject("Moonlight", typeof(Light)).GetComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = .7f;
                light.transform.eulerAngles = new Vector3(35, -30, 0);
            }

            view = new BattleView(cam, profile.selected);
            Preview();
            audioSource = gameObject.AddComponent<AudioSource>();
            shot = Tone("Cannon", 110, .085f);
            boom = Tone("Rocket", 60, .2f);
            var fps = new GameObject("Frame Rate Overlay");
            fps.transform.SetParent(transform, false);
            fps.AddComponent<FrameRateOverlay>();
        }

        AudioClip Tone(string name, float hz, float length)
        {
            int count = Mathf.CeilToInt(22050 * length);
            float[] samples = new float[count];
            var random = new System.Random(23);
            for (int i = 0; i < count; i++)
            {
                float t = i / 22050f, decay = Mathf.Pow(1 - i / (float)count, 2);
                samples[i] = (Mathf.Sin(t * hz * Mathf.PI * 2 * (1 - t * 2)) * .7f + (float)(random.NextDouble() - .5) * .3f) * decay * .3f;
            }

            var clip = AudioClip.Create(name, count, 1, 22050, false);
            clip.SetData(samples, 0);
            return clip;
        }

        void PlayShot(Weapon w)
        {
            if (muted || Time.unscaledTime < soundAt)
                return;
            soundAt = Time.unscaledTime + .08f;
            audioSource.PlayOneShot(w.splash > 0 ? boom : shot, .25f);
        }

        // Ở màn chính pháo đài đứng gần giữa (giới hạn phải của playerX) để không bị các nút hai bên che.
        const float HubFortressX = 550;
        void RebuildHubScene()
        {
            view?.Dispose();
            view = new BattleView(Camera.main, db.stages[Mathf.Clamp(profile.selected, 1, db.stages.Count) - 1].Art);
            Preview();
        }

        void Preview()
        {
            battle = new Battle(db, profile, profile.selected);
            battle.playerX = HubFortressX;
            battle.Step(.001f);
            view.Render(battle);
        }

        public void StartBattle(bool classic = false, bool arena = false)
        {
            titleScreen = false;
            modal = ModalId.None;
            paused = false;
            resolved = false;
            receipt = null;
            inBattle = true;
            battle = new Battle(db, profile, arena
                ? Mathf.Min(db.stages.Count, Mathf.Max(1, profile.highestCleared))
                : profile.selected, classic, arena, selectedOpponent);
            battle.onFire = PlayShot;
            view.Dispose();
            view = new BattleView(Camera.main, classic ? 1 : battle.stage.Art, useNativeWeaponVfx, useWebWeaponVfx);
            profile.Save();
            view.Render(battle);
        }

        void Update()
        {
            using (new GamePerformance.Scope(GamePerformance.Area.Update))
                TickGame();
        }

        void TickGame()
        {
            if (UnityEngine.EventSystems.EventSystem.current
                && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>() is UnityEngine.UI.InputField input
                && input.isFocused)
                return;
            if (Input.GetKeyDown(KeyCode.F))
                Screen.fullScreen = !Screen.fullScreen;
            // Lớp hướng dẫn tân thủ đang che màn hình thì phím tắt không được mở/đóng gì sau lưng nó.
            bool guided = TutorialBlocksKeys;
            if (guided)
            {
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!string.IsNullOrEmpty(modal))
                    modal = ModalId.None;
                else if (inBattle && !resolved)
                    paused = !paused;
                else if (!inBattle && page != PageId.March)
                    StepBack();
            }
            else if (Input.GetKeyDown(KeyCode.B))
                ToggleBook();
            if (!inBattle)
            {
                view.Resize();
                return;
            }

            bool spaceForPause = Input.GetKeyDown(KeyCode.Space)
                && !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject);
            if (!guided && (Input.GetKeyDown(KeyCode.P) || spaceForPause) && !resolved && modal == ModalId.None)
                paused = !paused;
            if (!paused && string.IsNullOrEmpty(modal) && battle.state == BattleState.Playing && !TutorialHoldsBattle)
            {
                battle.move = (Input.GetKey(KeyCode.D)
                    || Input.GetKey(KeyCode.RightArrow)
                    ? 1
                    : 0) - (Input.GetKey(KeyCode.A)
                    || Input.GetKey(KeyCode.LeftArrow)
                    ? 1
                    : 0);
                for (int i = 0; i < battle.skills.Count && i < 6; i++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                        battle.UseSkill(battle.skills[i].id);
                if (battle.CaptureEnabled && Input.GetKeyDown(KeyCode.C))
                    battle.Catch(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
                if (Input.GetMouseButtonDown(0))
                {
                    Vector2 mouse = Input.mousePosition;
                    Vector2 uiPoint = ToUI(new Vector2(mouse.x, Screen.height - mouse.y));
                    if (uiPoint.y > 90
                        && uiPoint.y < 735
                        && !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()))
                    {
                        Vector2 world = Camera.main.ScreenToWorldPoint(mouse);
                        var e = battle.enemies.Where(v => !v.dead
                            && Vector2.Distance(v.position,
                                world) < v.def.size * .55f).OrderBy(v => Vector2.Distance(v.position,
                                world)).FirstOrDefault();
                        if (e != null)
                            battle.targetId = e.id;
                    }
                }

                battle.Step(Time.unscaledDeltaTime);
                if (battle.message != null)
                {
                    Notify(battle.message);
                    battle.message = null;
                }
            }

            view.Render(battle);
            if (!resolved && battle.state != BattleState.Playing)
                Resolve();
        }

        void Resolve()
        {
            receipt = battle.Finish();
            resolved = true;
        }

        void Hub()
        {
            if (!resolved && inBattle)
            {
                battle.state = BattleState.Retreated;
                Resolve();
            }

            inBattle = false;
            paused = false;
            modal = ModalId.None;
            RebuildHubScene();
        }

        void OnApplicationPause(bool pause)
        {
            if (PreviewIsolation.IsActive)
                return;
            if (pause && inBattle)
                paused = true;
            if (pause)
                profile?.Save();
        }

        void OnApplicationQuit()
        {
            if (!PreviewIsolation.IsActive)
                profile?.Save();
        }

        void OnDestroy()
        {
            view?.Dispose();
            if (shot)
                Destroy(shot);
            if (boom)
                Destroy(boom);
        }

        void Notify(string value)
        {
            toast = value;
            toastUntil = Time.unscaledTime + 3.5f;
        }

        bool Pay(params (string key, int amount)[] cost)
        {
            if (profile.Spend(cost))
                return true;
            Notify("Thiếu tài nguyên");
            return false;
        }

        void Changed(string message = "Đã lưu")
        {
            profile.Save();
            Notify(message);
            if (!inBattle)
                RebuildHubScene();
        }

        public static Vector2 ToUI(Vector2 screen)
        {
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1600f, safe.height / 900f);
            return (screen - new Vector2(safe.x + (safe.width - 1600 * scale) / 2,
                Screen.height - safe.yMax + (safe.height - 900 * scale) / 2)) / scale;
        }

        static string N(float n) => n.ToString("N0");
        string Cost(params (string key, int amount)[] costs) => string.Join(" · ", costs.Select(c => N(c.amount) + " " + Currency(c.key)));
        static string Currency(string id)
        {
            switch (id)
            {
                case ResourceId.Coins:
                    return "xu";
                case ResourceId.Gem:
                    return "ngọc";
                case ResourceId.SpiritDust:
                    return "bụi";
                case ResourceId.CatXp:
                    return "XP mèo";
                case ResourceId.ForgeStone:
                    return "đá rèn";
                case ResourceId.SoulEssence:
                    return "tinh chất";
                case ResourceId.SummonScroll:
                    return "vé";
                case ResourceId.SkillCore:
                    return "lõi";
                case ResourceId.BeastCage:
                    return "lồng thú";
                case ResourceId.MoonCage:
                    return "lồng trăng";
                case ResourceId.MonsterChow:
                    return "thức ăn";
                case ResourceId.ArenaToken:
                    return "huy hiệu";
                case ResourceId.RelicStone:
                    return "đá di vật";
                case ResourceId.AccountXp:
                    return "XP chỉ huy";
                default:
                    return id;
            }
        }

        string Rewards(Dictionary<string, int> values) => string.Join("    ",
            values.Where(v => v.Value > 0).Select(v => "+" + N(v.Value) + " " + Currency(v.Key)));


        void RenderPass()
        {
            // Trang Rương AFK cũ giờ là popup trên màn chính.
            if (page == PageId.Chest)
            {
                page = PageId.March;
                modal = ChestModal;
            }

            GuardNavigation();
            if (!dispatchOnly)
                guideTargets.Clear();
            TutorialTick();
            string key = inBattle
                ? "battle"
                : page == PageId.March
                ? HomeView
                : page == PageId.Barracks
                ? NormalizeBarracksTab()
                : page == PageId.Town
                ? NormalizeTownTab()
                : page == PageId.Quests
                ? QuestView
                : page;
            bool title = titleScreen && !inBattle;
            SelectView(key, "screen");
            uiInputAllowed = modal == ModalId.None && !title && (!inBattle || (!paused && !resolved));
            // Màn mở đầu chỉ để lại cảnh ải làm nền, chưa vẽ giao diện màn chính.
            if (inBattle)
            {
                useCodeGeometry = true;
                BattleHUD();
            }
            else if (!title)
                HubUI();
            if (modal != ModalId.None)
            {
                BeginPopup(modal, modal is ModalId.Settings or ModalId.Book or ModalId.Prebattle or ModalId.Choice or MapView or ChestModal);
                if (modal == ModalId.Book)
                    Book();
                else if (modal == ModalId.Settings)
                    Settings();
                else if (modal == ModalId.Prebattle)
                    Prebattle();
                else if (modal == ModalId.Choice)
                    ChoiceModal();
                else if (modal == MapView)
                    MapPopup();
                else if (modal == ChestModal)
                    ChestPopup();
                else if (modal == UnlockModal)
                    UnlockPopup();
            }
            else if (inBattle && resolved)
            {
                BeginPopup("result");
                Result();
            }
            else if (inBattle && paused)
            {
                BeginPopup("pause");
                PausePopup();
            }

            if (title)
                TitleOverlay();
            // Lớp hướng dẫn tân thủ nằm trên mọi màn và popup, chỉ dưới toast.
            TutorialOverlay();
            if (Time.unscaledTime < toastUntil)
            {
                SelectView("toast", "notification");
                Surface(438, 806, 870, 64, C("#183e53"));
                Icon(454, 820, 32, "Check");
                Text(500, 822, 780, toast, label, 40);
            }
        }
    }
}
