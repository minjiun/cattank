using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CatTanks
{
    [Serializable]
    public class Weapon
    {
        public string id, asset, name, kind, description, color = "#ffd675", family;
        public float rate = 1, damage, range = 1500, speed = 780, splash, slow, burn, poison, stun;
        public int count = 1, pierce = 1, chain = 3;
        public bool flip;
        public Weapon Copy() => (Weapon)MemberwiseClone();
    }

    [Serializable]
    public class MonsterDef
    {
        public string name, asset, behavior, description, color;
        public float size, hp, speed, damage, armor, range;
        public bool flying, boss;
        // spawn: loài mà quái này gọi ra (queen) hoặc nở ra khi chết (brood, spawnCount con).
        public string spawn;
        public int spawnCount;
        // Chỉ có ở bản sao dành cho trùm vùng (BossRoster.Def): mục gốc trong "bosses" và tên ảnh riêng nếu đã có.
        [Newtonsoft.Json.JsonIgnore]
        public BossDef region;
        [Newtonsoft.Json.JsonIgnore]
        public string skin;
    }

    // Trùm riêng của một vùng (BossRoster). armor / range âm nghĩa là giữ số của Bạo long gốc.
    [Serializable]
    public class BossDef
    {
        public int art, burstCount = 4, volley = 3;
        // behavior: hành vi mượn của quái thường. shell: loại đạn bắn ra. minion: quái gọi định kỳ. burst: quái gọi khi sang pha 2.
        // counter: chủ đề (BattleTheme) mà kiểu khắc chế của nó cũng khắc chế trùm này. hint: một câu mách người chơi.
        public string name, skin, behavior, shell, minion, burst, counter, hint, color;
        public float armor = -1, range = -1, size, speedMult = 1, hpMult = 1, damageMult = 1;
        public bool flying;
    }

    [Serializable]
    public class CatDef
    {
        public string id, name, specialty, role, rarity, sprite, gun;
        public Dictionary<string, float> baseStats, growth;
    }

    [Serializable]
    public class Burst
    {
        public float after, spacing;
        public int count;
        // types: các loài chỉ ra trong nhóm này (không ghi thì dùng types của cả đợt). theme: chủ đề của nhóm (BattleTheme).
        public List<string> types;
        public string theme;
    }

    [Serializable]
    public class Wave
    {
        public string name;
        public JArray types;
        public int count;
        public float spacing = 1, enemyHpMult = 1, enemyAtkMult = 1, bossHpMult = 1, enemySpeedMult = 1;
        public bool boss;
        public List<Burst> bursts;
    }

    [Serializable]
    public class Stage
    {
        // gearRarity: độ hiếm của món trang bị thưởng lần đầu (không ghi thì COMMON).
        public string id, name, gearReward, gearRarity, moduleReward;
        public int index, art;
        public bool boss;
        public float recommendedPower;
        // Cảnh nền và ảnh thu nhỏ dùng chung theo vùng (15 ải một vùng); dữ liệu cũ không có art thì dùng số ải.
        [Newtonsoft.Json.JsonIgnore]
        public int Art => art > 0 ? art : index;

        public List<Wave> waves;
        public Dictionary<string, int> firstClearRewards, repeatRewards;
    }

    [Serializable]
    public class SkillDef
    {
        public string id, name, kind;
        // scaleFrom: ải mà sát thương kỹ năng bắt đầu tăng theo HP quái (0 = không tăng).
        public int baseCost, cost, rockets, scaleFrom;
        // hpPct: HP mồi nhử theo phần trăm HP pháo đài. coinMult: hệ số xu khi Nam châm hút quả cầu.
        public float baseCd, cooldown, duration, healVehicle, healPct, healUnitPct, slow, damage, rocketDamage, bossMult = 1, splash, hpPct, coinMult = 1;
        public JObject unlock;
        public SkillDef Copy() => (SkillDef)MemberwiseClone();
    }

    public sealed class Catalog
    {
        public List<Weapon> weapons;
        public List<MonsterDef> monsters;
        public List<BossDef> bosses;
        public List<CatDef> cats;
        public List<Stage> stages;
        public List<SkillDef> skills, classicSkills;
        public List<Wave> waves;
        public JObject balance;
        public JArray monsterBook;
        static Catalog current;
        public static Catalog Load() => current ?? (current = JsonConvert.DeserializeObject<Catalog>(Resources.Load<TextAsset>("Data/catalog").text));
        public Weapon Weapon(string id) => weapons.First(w => w.id == id);
        public CatDef Cat(string id) => cats.First(c => c.id == id);
        public MonsterDef Monster(string id) => monsters.First(m => m.asset == id);
        public BossDef BossOf(Stage stage) => bosses?.Find(b => b.art == stage.Art);
        public float B(string path) => balance.SelectToken(path).Value<float>();
        public int I(string path) => Mathf.RoundToInt(B(path));
        public static Color Color(string value) => ColorUtility.TryParseHtmlString(value ?? "#ffffff", out var c) ? c : UnityEngine.Color.white;
    }
}
