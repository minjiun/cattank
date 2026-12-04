using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    // Vòng đời game, input và luồng vào/ra trận. Giao diện nằm ở các lớp phần (GamePart) bên dưới;
    // RenderPass chọn phần nào được vẽ mỗi lượt.
    public sealed class CatTanksGame : MonoBehaviour
    {
        public readonly StudioCanvas ui;
        public readonly HubScreens hubUi;
        public readonly PopupScreens popupUi;
        public readonly BarracksScreens barracksUi;
        public readonly TownScreens townUi;
        public readonly BattleScreens battleUi;
        public readonly TitleScreen titleUi;
        public readonly TutorialGuide tutorial;
        public readonly FeatureUnlocks unlocks;

        // Các phần chỉ giữ dữ liệu thuần C#, nên tạo được ngay trong constructor (cùng lúc với các field khởi tạo sẵn),
        // kể cả khi Awake chưa chạy như lúc dựng prefab trong Editor.
        public CatTanksGame()
        {
            ui = new StudioCanvas(this);
            hubUi = new HubScreens(this);
            popupUi = new PopupScreens(this);
            barracksUi = new BarracksScreens(this);
            townUi = new TownScreens(this);
            battleUi = new BattleScreens(this);
            titleUi = new TitleScreen(this);
            tutorial = new TutorialGuide(this);
            unlocks = new FeatureUnlocks(this);
        }

        void LateUpdate() => ui.LateUpdate();

        public Catalog db;
        public Profile profile;
        public Battle battle;
        public BattleView view;
        public bool inBattle, paused, muted;
        [SerializeField]
        bool useNativeWeaponVfx = true;
        [SerializeField]
        bool useWebWeaponVfx = true;
        public string page = PageId.March, tab = TabId.Cats, modal = ModalId.None, toast = "", help = "";
        public const string FreshStartPref = "CatTanks.FreshStartEachPlay";
        public int selectedCat, selectedTurret, selectedPet, bookTab, selectedOpponent;
        float toastUntil, soundAt;
        internal bool resolved;
        internal Dictionary<string, int> receipt;
        AudioSource audioSource;
        AudioClip shot, boom;
        internal Vector2 scroll;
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
            TutorialGuide.TutorialOff = UnityEditor.EditorPrefs.GetBool(TutorialGuide.SkipTutorialPref, false);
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
        internal void RebuildHubScene()
        {
            view?.Dispose();
            BattleView.PortraitHub = !inBattle;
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

        public void StartBattle(bool classic = false, bool arena = false, bool tower = false)
        {
            titleUi.titleScreen = false;
            modal = ModalId.None;
            paused = false;
            resolved = false;
            receipt = null;
            inBattle = true;
            battle = new Battle(db, profile, arena
                ? Mathf.Min(db.stages.Count, Mathf.Max(1, profile.highestCleared))
                : profile.selected, classic, arena, selectedOpponent, tower ? Tower.Floor(db, profile.towerFloor + 1) : null);
            battle.onFire = PlayShot;
            view.Dispose();
            BattleView.PortraitHub = false;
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
            BattleView.PortraitHub = !inBattle;
            if (UnityEngine.EventSystems.EventSystem.current
                && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>() is UnityEngine.UI.InputField input
                && input.isFocused)
                return;
            if (Input.GetKeyDown(KeyCode.F))
                Screen.fullScreen = !Screen.fullScreen;
            // Lớp hướng dẫn tân thủ đang che màn hình thì phím tắt không được mở/đóng gì sau lưng nó.
            bool guided = tutorial.TutorialBlocksKeys;
            if (guided)
            {
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (help != "")
                    help = "";
                else if (!string.IsNullOrEmpty(modal))
                    modal = ModalId.None;
                else if (inBattle && !resolved)
                    paused = !paused;
                else if (!inBattle && page != PageId.March)
                    hubUi.StepBack();
            }
            else if (Input.GetKeyDown(KeyCode.B))
                popupUi.ToggleBook();
            if (!inBattle)
            {
                view.Resize();
                return;
            }

            bool spaceForPause = Input.GetKeyDown(KeyCode.Space)
                && !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject);
            if (!guided && (Input.GetKeyDown(KeyCode.P) || spaceForPause) && !resolved && modal == ModalId.None)
                paused = !paused;
            if (!paused && string.IsNullOrEmpty(modal) && battle.state == BattleState.Playing && battle.Choosing)
            {
                // Đang chọn thẻ cường hoá: trận đứng yên, phím 1–3 chọn thẻ.
                for (int i = 0; i < battle.offer.Count && !guided; i++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                    {
                        battle.PickCard(i);
                        break;
                    }
            }
            else if (!paused && string.IsNullOrEmpty(modal) && battle.state == BattleState.Playing && !tutorial.TutorialHoldsBattle)
            {
                battle.move = (Input.GetKey(KeyCode.D)
                    || Input.GetKey(KeyCode.RightArrow)
                    ? 1
                    : 0) - (Input.GetKey(KeyCode.A)
                    || Input.GetKey(KeyCode.LeftArrow)
                    ? 1
                    : 0);
                // MÀN DỌC: giữ nút ‹ / › ở hai góc dưới của HUD (BattleScreens.Hud) để lùi / tiến pháo đài.
                if (battle.move == 0 && Input.GetMouseButton(0))
                {
                    Vector2 held = Input.mousePosition;
                    Vector2 at = ToUI(new Vector2(held.x, Screen.height - held.y));
                    if (at.y >= BattleScreens.MoveRowY && at.y <= BattleScreens.MoveRowY + BattleScreens.MoveRowH)
                        battle.move = at.x >= BattleScreens.MoveLeftX && at.x <= BattleScreens.MoveLeftX + BattleScreens.MoveW
                            ? -1
                            : at.x >= BattleScreens.MoveRightX && at.x <= BattleScreens.MoveRightX + BattleScreens.MoveW
                            ? 1
                            : 0;
                }

                for (int i = 0; i < battle.skills.Count && i < 6; i++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                        battle.UseSkill(battle.skills[i].id);
                if (battle.CaptureEnabled && Input.GetKeyDown(KeyCode.C))
                    battle.Catch(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
                if (Input.GetMouseButtonDown(0))
                {
                    Vector2 mouse = Input.mousePosition;
                    Vector2 uiPoint = ToUI(new Vector2(mouse.x, Screen.height - mouse.y));
                    if (uiPoint.y > BattleTuning.FieldTop
                        && uiPoint.y < BattleTuning.DeckTop
                        && !(UnityEngine.EventSystems.EventSystem.current && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()))
                    {
                        Vector2 world = Camera.main.ScreenToWorldPoint(mouse);
                        // Quái được vẽ ở toạ độ hiển thị (BattleTuning.ViewX) nên so điểm chạm với vị trí đang thấy.
                        var e = battle.enemies.Where(v => !v.dead
                            && Vector2.Distance(BattleTuning.ViewPoint(v.position, battle.playerX),
                                world) < v.def.size * .55f).OrderBy(v => Vector2.Distance(BattleTuning.ViewPoint(v.position, battle.playerX),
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

        internal void Hub()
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

        internal void Notify(string value)
        {
            toast = value;
            toastUntil = Time.unscaledTime + 3.5f;
        }

        internal bool Pay(params (string key, int amount)[] cost)
        {
            if (profile.Spend(cost))
                return true;
            Notify("Thiếu tài nguyên");
            return false;
        }

        internal void Changed(string message = "Đã lưu")
        {
            profile.Save();
            Notify(message);
            if (!inBattle)
                RebuildHubScene();
        }

        public static Vector2 ToUI(Vector2 screen)
        {
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 900f, safe.height / 1600f);
            return (screen - new Vector2(safe.x + (safe.width - 900 * scale) / 2,
                Screen.height - safe.yMax + (safe.height - 1600 * scale) / 2)) / scale;
        }

        internal static string N(float n) => n.ToString("N0");
        internal string Cost(params (string key, int amount)[] costs) => string.Join(" · ", costs.Select(c => N(c.amount) + " " + Currency(c.key)));
        internal static string Currency(string id)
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


        internal void RenderPass()
        {
            // Trang Rương AFK cũ giờ là popup trên màn chính.
            if (page == PageId.Chest)
            {
                page = PageId.March;
                modal = PopupScreens.ChestModal;
            }

            unlocks.GuardNavigation();
            if (!ui.dispatchOnly)
                tutorial.guideTargets.Clear();
            tutorial.TutorialTick();
            string key = inBattle
                ? "battle"
                : page == PageId.March
                ? HubScreens.HomeView
                : page == PageId.Barracks
                ? barracksUi.NormalizeBarracksTab()
                : page == PageId.Town
                ? townUi.NormalizeTownTab()
                : page == PageId.Quests
                ? TownScreens.QuestView
                : page;
            bool title = titleUi.titleScreen && !inBattle;
            ui.SelectView(key, "screen");
            ui.uiInputAllowed = modal == ModalId.None && help == "" && !title && (!inBattle || (!paused && !resolved && !battle.Choosing));
            // Màn mở đầu chỉ để lại cảnh ải làm nền, chưa vẽ giao diện màn chính.
            if (inBattle)
            {
                ui.useCodeGeometry = true;
                battleUi.BattleHUD();
            }
            else if (!title)
                hubUi.HubUI();
            if (modal != ModalId.None)
            {
                ui.BeginPopup(modal,
                    modal is ModalId.Settings or ModalId.Book or ModalId.Prebattle or ModalId.Choice or HubScreens.MapView or PopupScreens.ChestModal or PopupScreens.TowerModal);
                if (modal == ModalId.Book)
                    popupUi.Book();
                else if (modal == ModalId.Settings)
                    popupUi.Settings();
                else if (modal == ModalId.Prebattle)
                    battleUi.Prebattle();
                else if (modal == ModalId.Choice)
                    popupUi.ChoiceModal();
                else if (modal == HubScreens.MapView)
                    battleUi.MapPopup();
                else if (modal == PopupScreens.ChestModal)
                    popupUi.ChestPopup();
                else if (modal == PopupScreens.TowerModal)
                    popupUi.TowerPopup();
                else if (modal == FeatureUnlocks.UnlockModal)
                    unlocks.UnlockPopup();
            }
            else if (inBattle && resolved)
            {
                ui.BeginPopup("result");
                battleUi.Result();
            }
            else if (inBattle && paused)
            {
                ui.BeginPopup("pause");
                battleUi.PausePopup();
            }
            else if (inBattle && battle.Choosing)
            {
                ui.BeginPopup(BattleScreens.CardsView);
                battleUi.CardPopup();
            }

            // Cửa sổ giải thích nằm trên mọi popup khác; chạm ra ngoài để đóng.
            if (inBattle || title)
                help = "";
            if (help != "")
            {
                ui.SelectView(PopupScreens.HelpView, "popup");
                ui.uiInputAllowed = true;
                ui.useCodeGeometry = true;
                if (ui.ScrimButton())
                    help = "";
                else
                    popupUi.HelpPopup();
            }

            if (title)
                titleUi.TitleOverlay();
            // Lớp hướng dẫn tân thủ nằm trên mọi màn và popup, chỉ dưới toast.
            tutorial.TutorialOverlay();
            if (Time.unscaledTime < toastUntil)
            {
                ui.SelectView("toast", "notification");
                float ty = inBattle ? 250 : 100; ui.Surface(110, ty, 680, 64, StudioCanvas.C("#183e53"));
                ui.Icon(126, ty + 14, 32, "Check");
                ui.Text(172, ty + 16, 600, toast, ui.label, 40);
            }
        }
    }
}
