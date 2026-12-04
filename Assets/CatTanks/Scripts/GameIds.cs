// Tên chuỗi dùng chung trong code. Giá trị phải khớp dữ liệu (catalog.json, hồ sơ đã lưu, prefab UI),
// nên chỉ thêm hằng số mới chứ không đổi giá trị cũ.
namespace CatTanks
{
    public static class MonsterId
    {
        // Trùm cuối ải: luôn ra sau cùng trong đợt có trùm.
        public const string Boss = "beast-8";
    }

    public static class BuffId
    {
        public const string Drone = "drone";
        public const string Freeze = "freeze";
        public const string Frost = "frost";
        public const string Poison = "poison";
        public const string Rally = "rally";
        public const string Shield = "shield";
        public const string Slow = "slow";
    }

    public static class FeatureId
    {
        public const string Afk = "afk";
        public const string Arena = "arena";
        public const string Book = "book";
        public const string Classic = "classic";
        public const string Fortress = "fortress";
        public const string Monsters = "monsters";
        public const string Nexus = "nexus";
        public const string Presets = "presets";
        public const string Quests = "quests";
        public const string Shop = "shop";
        public const string Skills = "skills";
        public const string Summon = "summon";
        public const string Town = "town";
    }

    public static class FxKind
    {
        public const string Beam = "beam";
        public const string Explosion = "explosion";
        public const string Flash = "flash";
        public const string Impact = "impact";
        public const string Lightning = "lightning";
        public const string Ring = "ring";
        public const string Text = "text";
        public const string Web = "web";
    }

    public static class ModalId
    {
        public const string None = "";
        public const string Book = "book";
        public const string Choice = "choice";
        public const string Map = "map";
        public const string Prebattle = "prebattle";
        public const string Settings = "settings";
    }

    public static class MonsterBehavior
    {
        public const string Bee = "bee";
        // 11 hành vi của đợt 20 loài mới (Battle.Enemies.cs; bản sao ở Tools/BalanceSim/battle.js).
        public const string Blink = "blink";
        public const string Bomber = "bomber";
        public const string Brood = "brood";
        public const string Dive = "dive";
        public const string Drummer = "drummer";
        public const string Guard = "guard";
        public const string Leech = "leech";
        public const string Mortar = "mortar";
        public const string Regen = "regen";
        public const string Shell = "shell";
        public const string Spike = "spike";
        public const string Boss = "boss";
        public const string Burrow = "burrow";
        public const string Charge = "charge";
        public const string Crystal = "crystal";
        public const string Enrage = "enrage";
        public const string Frost = "frost";
        public const string Griffin = "griffin";
        public const string Healer = "healer";
        public const string Lava = "lava";
        public const string Leap = "leap";
        public const string Moth = "moth";
        public const string Queen = "queen";
        public const string Rhino = "rhino";
        public const string Tiger = "tiger";
        public const string Venom = "venom";
        public const string Web = "web";
        public const string Wolf = "wolf";
    }

    public static class PageId
    {
        public const string Barracks = "barracks";
        public const string Chest = "chest";
        public const string March = "march";
        public const string Quests = "quests";
        public const string Town = "town";
    }

    public static class ResourceId
    {
        public const string AccountXp = "accountXp";
        public const string ArenaToken = "arenaToken";
        public const string Artifact = "artifact";
        public const string BeastCage = "beastCage";
        public const string CatXp = "catXp";
        public const string Coins = "coins";
        public const string ForgeStone = "forgeStone";
        public const string Gem = "gem";
        public const string MonsterChow = "monsterChow";
        public const string MoonCage = "moonCage";
        public const string RelicStone = "relicStone";
        public const string SkillCore = "skillCore";
        public const string SoulEssence = "soulEssence";
        public const string SpiritDust = "spiritDust";
        public const string SummonScroll = "summonScroll";
    }

    public static class SkillId
    {
        public const string Barrage = "barrage";
        public const string Decoy = "decoy";
        public const string Drone = "drone";
        public const string Freeze = "freeze";
        public const string Heal = "heal";
        public const string Kamikaze = "kamikaze";
        public const string Magnet = "magnet";
        public const string Orbital = "orbital";
        public const string Rally = "rally";
        public const string Shield = "shield";
    }

    public static class TabId
    {
        public const string Arena = "arena";
        public const string Cat = "cat";
        public const string Cats = "cats";
        public const string Fortress = "fortress";
        public const string Hub = "hub";
        public const string Monsters = "monsters";
        public const string Nexus = "nexus";
        public const string Presets = "presets";
        public const string Shop = "shop";
        public const string Skills = "skills";
        public const string Squad = "squad";
        public const string Summon = "summon";
    }

    public static class UnitRole
    {
        public const string Aux = "aux";
        public const string Companion = "companion";
        public const string Drone = "drone";
        public const string Enemy = "enemy";
        public const string Infantry = "infantry";
        public const string Tower = "tower";
    }

    public static class WeaponKind
    {
        public const string Arrow = "arrow";
        public const string Bomb = "bomb";
        public const string Claw = "claw";
        public const string Crystal = "crystal";
        public const string Double = "double";
        public const string Drill = "drill";
        public const string Drone = "drone";
        public const string Enemy = "enemy";
        public const string Flame = "flame";
        public const string Gravity = "gravity";
        public const string Gun = "gun";
        public const string Heal = "heal";
        public const string Ice = "ice";
        public const string Laser = "laser";
        public const string Mortar = "mortar";
        public const string Plasma = "plasma";
        public const string Poison = "poison";
        public const string Rapid = "rapid";
        public const string Rocket = "rocket";
        public const string Saw = "saw";
        public const string Shell = "shell";
        public const string Shield = "shield";
        public const string Shotgun = "shotgun";
        public const string Sniper = "sniper";
        public const string Tesla = "tesla";
        public const string Web = "web";
    }
}
