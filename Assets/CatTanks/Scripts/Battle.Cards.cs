using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    public static class CardTier
    {
        public const string Common = "common", Rare = "rare", Epic = "epic";
    }

    // Một thẻ cường hoá: chỉ có tác dụng trong trận đang đánh.
    // icon: ảnh dùng khi chưa có ảnh riêng ở Resources/Art/Interface/Cards/<id>.
    public class BattleCard
    {
        public string id, name, text, tier, icon;
    }

    public sealed partial class Battle
    {
        // Thẻ cường hoá giữa các đợt quái. Mỗi ải có ba đợt (ba nhóm "bursts" của ải); trước đợt 2 và đợt 3 trận dừng lại,
        // người chơi chọn 1 trong 3 thẻ. Chỉ có ở chiến dịch: Đấu trường và Thử thách trăng không dùng.
        public static readonly BattleCard[] AllCards =
        {
            new BattleCard { id = "power", tier = CardTier.Common, icon = "Interface/Cats/Sword", name = "Thuốc súng", text = "Cả đội gây thêm 15% sát thương." },
            new BattleCard { id = "rapid", tier = CardTier.Common, icon = "Interface/Cats/Speed", name = "Nạp đạn nhanh", text = "Cả đội bắn nhanh hơn 15%." },
            new BattleCard { id = "tower", tier = CardTier.Common, icon = "turret-0", name = "Pháo quá tải", text = "Pháo trên các tầng gây thêm 30% sát thương." },
            new BattleCard { id = "squad", tier = CardTier.Common, icon = "gun-0", name = "Bộ binh tinh nhuệ", text = "Mèo bộ binh gây thêm 30% sát thương." },
            new BattleCard { id = "armor", tier = CardTier.Common, icon = "skill-shield", name = "Giáp gia cố", text = "Pháo đài nhận ít hơn 18% sát thương." },
            new BattleCard { id = "energy", tier = CardTier.Common, icon = "Interface/Cats/PowerIcon", name = "Lõi năng lượng", text = "Nhận ngay 150 năng lượng, hồi năng lượng nhanh hơn 40%." },
            new BattleCard { id = "repair", tier = CardTier.Common, icon = "skill-heal", name = "Sửa chữa khẩn", text = "Hồi ngay 25% máu pháo đài." },
            new BattleCard { id = "blast", tier = CardTier.Rare, icon = "skill-barrage", name = "Thuốc nổ mạnh", text = "Vùng nổ rộng hơn 40%, đạn nổ mạnh hơn 10%." },
            new BattleCard { id = "fire", tier = CardTier.Rare, icon = "turret-5", name = "Đạn lửa", text = "Đạn bắn trúng làm quái cháy 3 giây." },
            new BattleCard { id = "frost", tier = CardTier.Rare, icon = "skill-freeze", name = "Đạn băng", text = "Đạn bắn trúng làm quái đi chậm lại." },
            new BattleCard { id = "hunter", tier = CardTier.Rare, icon = "turret-7", name = "Thợ săn", text = "Thêm 35% sát thương lên trùm và quái có giáp." },
            new BattleCard { id = "antiair", tier = CardTier.Rare, icon = "skill-drone", name = "Phòng không", text = "Thêm 50% sát thương lên quái bay." },
            new BattleCard { id = "haste", tier = CardTier.Rare, icon = "skill-rally", name = "Hồi chiêu nhanh", text = "Kỹ năng hồi nhanh hơn 30%." },
            new BattleCard { id = "bounty", tier = CardTier.Rare, icon = "skill-magnet", name = "Tiền thưởng", text = "Xu rơi gấp đôi và tự bay về pháo đài." },
            new BattleCard { id = "lifesteal", tier = CardTier.Rare, icon = "skill-decoy", name = "Chiến lợi phẩm", text = "Mỗi quái bị hạ hồi 0,5% máu pháo đài." },
            new BattleCard { id = "crit", tier = CardTier.Epic, icon = "skill-orbital", name = "Chí mạng", text = "Mỗi phát bắn có 20% cơ hội gây gấp đôi sát thương." },
            new BattleCard { id = "echo", tier = CardTier.Epic, icon = "skill-kamikaze", name = "Bắn kép", text = "Mỗi phát bắn có 25% cơ hội bắn thêm ngay một phát." },
            new BattleCard { id = "execute", tier = CardTier.Epic, icon = "Skull", name = "Kết liễu", text = "Quái thường còn dưới 12% máu bị hạ ngay." },
            new BattleCard { id = "fury", tier = CardTier.Epic, icon = "Interface/Cats/CatDetailStar", name = "Cuồng nộ", text = "Pháo đài càng mất máu, cả đội càng mạnh: tối đa thêm 50% sát thương." }
        };

        // Ba thẻ đang chờ chọn; null khi trận đang chạy bình thường.
        public List<BattleCard> offer;
        public readonly List<BattleCard> picked = new List<BattleCard>();
        public bool cardsEnabled;
        public bool Choosing => offer != null;
        int cardRounds;
        float cardDamage = 1, cardRate = 1, cardArmor = 1, cardHunter = 1, cardAntiAir = 1, cardCrit, cardEcho, cardLifesteal, cardExecute, cardFury;
        bool cardBounty;

        // Đợt đang đánh (từ 1) và tổng số đợt của trận, để HUD hiện "Đợt 2/3".
        public int PhaseCount => classic || waves[wave].bursts == null || waves[wave].bursts.Count == 0 ? waves.Count : waves[wave].bursts.Count;
        public int Phase
        {
            get
            {
                if (classic || waves[wave].bursts == null || waves[wave].bursts.Count == 0)
                    return wave + 1;
                int phase = 1;
                if (burstCounts != null)
                    for (int i = 0; i < burstCounts.Length; i++)
                        if (burstCounts[i] > 0)
                            phase = i + 1;
                return phase;
            }
        }

        // Gọi ngay trước khi nhóm quái thứ "round" (từ 1) bắt đầu ra. Trả về true thì trận dừng chờ người chơi chọn.
        bool OfferCards(int round)
        {
            if (!cardsEnabled || cardRounds >= round)
                return false;
            cardRounds = round;
            var pool = AllCards.Where(CardFits).ToList();
            var cards = new List<BattleCard>();
            while (cards.Count < 3 && pool.Count > 0)
            {
                float total = pool.Sum(CardWeight), roll = UnityEngine.Random.value * total;
                var chosen = pool[pool.Count - 1];
                foreach (var card in pool)
                {
                    roll -= CardWeight(card);
                    if (roll <= 0)
                    {
                        chosen = card;
                        break;
                    }
                }

                cards.Add(chosen);
                pool.Remove(chosen);
            }

            if (cards.Count < 2)
                return false;
            offer = cards;
            move = 0;
            return true;
        }

        float CardWeight(BattleCard card)
        {
            // Pháo đài đang nguy thì thẻ hồi máu dễ ra hơn.
            if (card.id == "repair")
                return hp < maxHp * .45f ? 14 : 5;
            return card.tier == CardTier.Epic ? 1.6f : card.tier == CardTier.Rare ? 3.5f : 6;
        }

        // Thẻ chỉ được đưa ra khi nó có tác dụng thật trong trận này, và mỗi thẻ chỉ nhận một lần.
        bool CardFits(BattleCard card)
        {
            if (picked.Contains(card))
                return false;
            switch (card.id)
            {
                case "repair":
                    return hp < maxHp * .8f;
                case "squad":
                    return units.Any(u => u.role == UnitRole.Infantry);
                case "blast":
                    return units.Any(u => u.weapon.splash > 0);
                case "fire":
                case "frost":
                    return units.Any(u => FiresBullets(u.weapon));
                case "haste":
                    return skills.Count > 0;
                case "bounty":
                    return CaptureEnabled;
                case "hunter":
                    return waves[wave].boss || WaveMonsters().Any(m => m.armor > 0);
                case "antiair":
                    return WaveMonsters().Any(m => m.flying);
                default:
                    return true;
            }
        }

        // Các loài còn sẽ ra từ lượt chọn này trở đi: thẻ khắc chế chỉ được đưa ra khi đợt sắp tới cần nó.
        IEnumerable<MonsterDef> WaveMonsters()
        {
            var w = waves[wave];
            var left = w.bursts.Skip(cardRounds).Where(b => b.types != null && b.types.Count > 0).SelectMany(b => b.types).Distinct().ToList();
            var ids = left.Count > 0 ? left : w.types.Select(t => (string)t).ToList();
            var left2 = ids.Select(id => db.monsters.Find(m => m.asset == id)).Where(m => m != null);
            // Trùm vùng có thể bay hoặc giáp dày: tính cả nó khi xét thẻ khắc chế.
            return w.boss && !classic ? left2.Append(BossRoster.Def(db, stage)) : left2;
        }
        // Tia, bắn tỉa và sét đánh thẳng vào quái, không đi qua va chạm của viên đạn nên không mang được cháy / chậm.
        static bool FiresBullets(Weapon w) => w.kind != WeaponKind.Laser
            && w.kind != WeaponKind.Sniper
            && w.kind != WeaponKind.Tesla
            && w.kind != WeaponKind.Heal
            && w.kind != WeaponKind.Shield;

        public void PickCard(int index)
        {
            if (offer == null || index < 0 || index >= offer.Count)
                return;
            var card = offer[index];
            offer = null;
            picked.Add(card);
            ApplyCard(card.id);
            Effect(FxKind.Ring, new Vector2(playerX, 350), Vector2.zero, "#ffe461", 260, .7f, visual: "buff");
        }

        void ApplyCard(string id)
        {
            switch (id)
            {
                case "power":
                    cardDamage *= 1.15f;
                    break;
                case "rapid":
                    cardRate *= 1.15f;
                    break;
                case "tower":
                    foreach (var u in units.Where(u => u.role == UnitRole.Tower))
                        u.weapon.damage *= 1.3f;
                    break;
                case "squad":
                    foreach (var u in units.Where(u => u.role == UnitRole.Infantry))
                        u.weapon.damage *= 1.3f;
                    break;
                case "armor":
                    cardArmor *= .82f;
                    break;
                case "energy":
                    energyRegen *= 1.4f;
                    energy = Mathf.Min(BattleTuning.EnergyCap, energy + 150);
                    break;
                case "repair":
                    hp = Mathf.Min(maxHp, hp + maxHp * .25f);
                    break;
                case "blast":
                    foreach (var u in units.Where(u => u.weapon.splash > 0))
                    {
                        u.weapon.splash *= 1.4f;
                        u.weapon.damage *= 1.1f;
                    }

                    break;
                case "fire":
                    foreach (var u in units.Where(u => FiresBullets(u.weapon)))
                        u.weapon.burn = Mathf.Max(u.weapon.burn, 3);
                    break;
                case "frost":
                    foreach (var u in units.Where(u => FiresBullets(u.weapon)))
                        u.weapon.slow = Mathf.Max(u.weapon.slow, .8f);
                    break;
                case "hunter":
                    cardHunter = 1.35f;
                    break;
                case "antiair":
                    cardAntiAir = 1.5f;
                    break;
                case "haste":
                    foreach (var s in skills)
                    {
                        s.cooldown *= .7f;
                        if (cooldowns.TryGetValue(s.id, out float left))
                            cooldowns[s.id] = left * .7f;
                    }

                    break;
                case "bounty":
                    cardBounty = true;
                    foreach (var orb in orbs)
                    {
                        if (!orb.collected)
                            orb.coins *= 2;
                        CollectOrb(orb);
                    }

                    break;
                case "lifesteal":
                    cardLifesteal = .005f;
                    break;
                case "crit":
                    cardCrit = .2f;
                    break;
                case "echo":
                    cardEcho = .25f;
                    break;
                case "execute":
                    cardExecute = .12f;
                    break;
                case "fury":
                    cardFury = .5f;
                    break;
            }
        }

        // Hệ số sát thương từ các thẻ đã chọn lên con quái này.
        float CardDamageMult(Actor e)
        {
            float mult = cardDamage;
            if (cardFury > 0)
                mult *= 1 + cardFury * (1 - Mathf.Clamp01(hp / maxHp));
            if (e.def.boss || e.def.armor > 0)
                mult *= cardHunter;
            if (e.def.flying)
                mult *= cardAntiAir;
            return mult;
        }
    }
}
