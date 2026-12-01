namespace CatTanks
{
    // Lớp gốc của từng phần giao diện. Mỗi phần giữ tham chiếu tới game và gọi các phần khác qua tên ngắn bên dưới.
    public abstract class GamePart
    {
        protected readonly CatTanksGame game;

        protected GamePart(CatTanksGame owner)
        {
            game = owner;
        }

        protected StudioCanvas ui => game.ui;
        protected HubScreens hubUi => game.hubUi;
        protected PopupScreens popupUi => game.popupUi;
        protected BarracksScreens barracksUi => game.barracksUi;
        protected TownScreens townUi => game.townUi;
        protected BattleScreens battleUi => game.battleUi;
        protected TitleScreen titleUi => game.titleUi;
        protected TutorialGuide tutorial => game.tutorial;
        protected FeatureUnlocks unlocks => game.unlocks;
    }

    public sealed partial class StudioCanvas
    {
        public StudioCanvas(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class HubScreens
    {
        public HubScreens(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class PopupScreens
    {
        public PopupScreens(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class BarracksScreens
    {
        public BarracksScreens(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class TownScreens
    {
        public TownScreens(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class BattleScreens
    {
        public BattleScreens(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class TitleScreen
    {
        public TitleScreen(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class TutorialGuide
    {
        public TutorialGuide(CatTanksGame owner) : base(owner)
        {
        }
    }

    public sealed partial class FeatureUnlocks
    {
        public FeatureUnlocks(CatTanksGame owner) : base(owner)
        {
        }
    }
}
