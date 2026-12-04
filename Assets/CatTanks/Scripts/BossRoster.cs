using System.Collections.Generic;
using UnityEngine;

namespace CatTanks
{
    // Trùm riêng từng vùng (mảng "bosses" trong catalog.json, khoá theo Stage.Art). Mỗi trùm là bản "chúa" của một loài
    // quái thường: mượn hành vi của loài đó (húc, đào hầm, bay, hồi máu…) rồi cộng thêm ba pha của trùm
    // (Battle.Enemies.BossPhases). Vùng không có mục nào (vùng 20) dùng Bạo long hắc nguyệt gốc.
    // Trùm vùng vẫn là loài beast-8 về mặt dữ liệu: bắt bằng Lồng trăng vẫn nhận Bạo long.
    public static class BossRoster
    {
        static readonly Dictionary<int, MonsterDef> defs = new Dictionary<int, MonsterDef>();
        static readonly Dictionary<string, bool> skins = new Dictionary<string, bool>();

        // Chỉ số của trùm ở ải này: bản sao của beast-8 đã đổi tên, hành vi và chỉ số theo vùng.
        public static MonsterDef Def(Catalog db, Stage stage)
        {
            var origin = db.Monster(MonsterId.Boss);
            var region = stage == null ? null : db.BossOf(stage);
            if (region == null)
                return origin;
            if (defs.TryGetValue(region.art, out var d))
                return d;
            d = new MonsterDef
            {
                name = region.name,
                asset = origin.asset,
                behavior = region.behavior ?? origin.behavior,
                description = region.hint,
                color = region.color ?? origin.color,
                size = region.size > 0 ? region.size : origin.size,
                hp = origin.hp * region.hpMult,
                speed = origin.speed * region.speedMult,
                damage = origin.damage * region.damageMult,
                armor = region.armor >= 0 ? region.armor : origin.armor,
                range = region.range >= 0 ? region.range : origin.range,
                flying = region.flying,
                boss = true,
                region = region,
                skin = HasSkin(region.skin) ? region.skin : null
            };
            defs[region.art] = d;
            return d;
        }

        // Tên ảnh của một con quái: ảnh riêng của trùm vùng nếu đã có, không thì ảnh của loài.
        public static string Art(MonsterDef d) => d.skin ?? d.asset;

        public static string Art(Catalog db, Stage stage) => Art(Def(db, stage));

        static bool HasSkin(string skin)
        {
            if (string.IsNullOrEmpty(skin))
                return false;
            if (!skins.TryGetValue(skin, out bool found))
                skins[skin] = found = Resources.Load<Texture2D>("Art/" + skin) != null;
            return found;
        }
    }
}
