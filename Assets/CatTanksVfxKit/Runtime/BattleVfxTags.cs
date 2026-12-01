using System.Collections.Generic;

namespace CatTanks.VfxKit
{
    // These keys can be written to BattleEffect.visual without referencing the renderer.
    public static class BattleVfxTags
    {
        static readonly Dictionary<string, WeaponKeys> weaponKeys = new Dictionary<string, WeaponKeys>();
        struct WeaponKeys
        {
            public string muzzle, impact;
        }

        static WeaponKeys Keys(string kind)
        {
            if (string.IsNullOrEmpty(kind))
                return default;
            if (!weaponKeys.TryGetValue(kind, out var keys))
            {
                keys = new WeaponKeys
                {
                    muzzle = "K/Muzzle/" + kind,
                    impact = "K/Impact/" + kind
                };
                weaponKeys.Add(kind, keys);
            }

            return keys;
        }

        public static string Muzzle(string kind) => Keys(kind).muzzle;
        public static string Impact(string kind) => Keys(kind).impact;
        public static string Skill(string id)
        {
            switch (id)
            {
                case SkillId.Heal:
                    return "heal";
                case SkillId.Barrage:
                    return "ignition";
                case SkillId.Shield:
                    return "ward";
                case SkillId.Rally:
                    return "rally";
                case SkillId.Freeze:
                    return "frost";
                case SkillId.Drone:
                    return "pulse";
                case SkillId.Orbital:
                    return "pulse";
                case SkillId.Decoy:
                    return "portal";
                case SkillId.Magnet:
                    return "drop";
                case SkillId.Kamikaze:
                    return "rocketblast";
                default:
                    return null;
            }
        }

        public static string MonsterContact(string behavior)
        {
            switch (behavior)
            {
                case MonsterBehavior.Web:
                    return "web";
                case MonsterBehavior.Venom:
                case MonsterBehavior.Moth:
                case MonsterBehavior.Queen:
                    return "poison";
                case MonsterBehavior.Frost:
                    return "frost";
                case MonsterBehavior.Lava:
                case MonsterBehavior.Boss:
                    return "fire";
                case MonsterBehavior.Crystal:
                    return "crystal";
                case MonsterBehavior.Charge:
                case MonsterBehavior.Rhino:
                    return "dust";
                case MonsterBehavior.Wolf:
                case MonsterBehavior.Tiger:
                case MonsterBehavior.Leap:
                    return "slash";
                default:
                    return "hit";
            }
        }
    }
}
