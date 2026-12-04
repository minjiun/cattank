using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class Battle
    {
        // Dựng trận: đội hình, chỉ số và kỹ năng lấy từ hồ sơ người chơi.
        public Battle(Catalog catalog, Profile save, int stageIndex = 1, bool isClassic = false, bool isArena = false, int opponentIndex = 0, Stage towerStage = null)
        {
            db = catalog;
            profile = save;
            classic = isClassic;
            arena = isArena;
            tower = towerStage != null && !classic && !arena;
            stage = tower ? towerStage : db.stages[Mathf.Clamp(stageIndex - 1, 0, db.stages.Count - 1)];
            waves = classic ? db.waves : stage.waves;
            cardsEnabled = !classic && !arena;
            if (arena)
            {
                opponent = Opponent.All[Mathf.Clamp(opponentIndex, 0, Opponent.All.Length - 1)];
                ArenaSeason.Refresh(save, DateTime.Now);
                opponentRating = ArenaSeason.OpponentRating(save, opponent);
                ScaleWavesToOpponent(save);
            }

            maxHp = classic ? BattleTuning.ClassicFortressHp : save.MaxHp;
            hp = maxHp;
            energy = classic ? BattleTuning.EnergyCap : Mathf.Round(energyMax * db.B("loadoutEnergy.startFrac"));
            specialtyMult = 1 + db.B("cats.specialtyBonus");
            dotScale = db.B("combat.dotScale");
            dazeTime = db.B("monsters.capture.dazeSeconds");
            moonCages = classic || arena ? 0 : Mathf.Min(BattleTuning.MaxCagesPerBattle, profile.Get(ResourceId.MoonCage));
            cages = classic || arena ? 0 : Mathf.Min(BattleTuning.MaxCagesPerBattle - moonCages, profile.Get(ResourceId.BeastCage));
            if (classic)
            {
                BuildClassicTeam();
                return;
            }

            BuildTowers(save);
            BuildInfantry(save);
            BuildCompanions(save);
            // HP của mèo ra trận cộng vào máu pháo đài: quái đánh trúng mèo thì pháo đài chịu, nên máu của mèo nằm ở đây.
            maxHp = Mathf.Floor(Mathf.Min(maxHp, save.MaxHp * BattleTuning.CompanionHpCap)) + save.CrewHp(db);
            hp = maxHp;
            energyRegen = Mathf.Min(BattleTuning.EnergyRegenCap, energyRegen);
            BuildSkills(save);
            if (arena)
                BuildEnemySkills(save);
        }

        // Đấu trường dùng lại các đợt quái của ải, mạnh yếu theo chênh lệch điểm hạng và không có trùm.
        void ScaleWavesToOpponent(Profile save)
        {
            waves = JsonConvert.DeserializeObject<List<Wave>>(JsonConvert.SerializeObject(waves));
            float factor = Mathf.Max(BattleTuning.ArenaMinScale, Mathf.Pow(10, (opponentRating - save.rating) / BattleTuning.ArenaRatingSpan));
            foreach (var w in waves)
            {
                w.enemyHpMult *= factor;
                w.enemyAtkMult *= factor;
                w.boss = false;
                w.types = new Newtonsoft.Json.Linq.JArray(w.types.Where(t => (string)t != MonsterId.Boss));
            }
        }

        // Thử thách cổ điển: đội hình cố định, không phụ thuộc hồ sơ.
        void BuildClassicTeam()
        {
            for (int i = 0; i < 5; i++)
                AddUnit(UnitRole.Tower, i, "cat-" + i, db.Weapon("turret-" + i).Copy(), BattleTuning.ClassicUnitHp);
            for (int i = 0; i < 10; i++)
                AddUnit(UnitRole.Infantry, i, "cat-" + i, db.Weapon("gun-" + i).Copy(), BattleTuning.ClassicUnitHp);
            for (int i = 0; i < 4; i++)
                AddUnit(UnitRole.Aux, i, "", db.Weapon("pack-" + i).Copy(), BattleTuning.ClassicUnitHp);
            skills = db.classicSkills.Select(s => s.Copy()).ToList();
            AssignBanks();
        }

        // Mỗi tầng một pháo, mạnh theo cấp/sao của pháo và chỉ số mèo vận hành; chim chiến (module) đi theo pháo.
        void BuildTowers(Profile save)
        {
            // Hồ sơ cũ có thể còn một chim lắp ở nhiều ô; mỗi chim chỉ ra trận một lần.
            var usedModules = new HashSet<string>();
            for (int i = 0; i < save.FloorCount; i++)
            {
                var f = save.floors[i];
                var turret = save.turrets.Find(t => t.id == f.turret);
                var cat = save.cats.Find(c => c.id == f.cat);
                var w = db.Weapon(turret.id).Copy();
                var stats = cat == null ? null : save.Stats(cat, db);
                float damage = w.damage * (1 + BattleTuning.TurretDamagePerLevel * (turret.level - 1)) * (1 + BattleTuning.TurretDamagePerStar * turret.stars);
                w.damage = stats == null
                    ? damage * BattleTuning.UnmannedTurretDamage
                    : (damage * (1 + stats["atk"] / BattleTuning.OperatorAtkStep * BattleTuning.OperatorAtkBonus) + stats["atk"] * BattleTuning.OperatorFlatAtk) * (db.Cat(cat.id).specialty == "operator"
                        ? specialtyMult
                        : 1);
                if (stats != null)
                    w.rate = Mathf.Max(BattleTuning.MinFireInterval,
                        w.rate / (1 + Mathf.Min(BattleTuning.OperatorSpeedCap,
                            stats["speed"] / BattleTuning.OperatorSpeedStep * BattleTuning.OperatorSpeedBonus)));
                var u = AddUnit(UnitRole.Tower, i, cat?.id, w, stats == null ? BattleTuning.EmptySlotHp : save.Stats(cat, db, "operator")["maxHp"]);
                u.defense = stats == null ? 0 : stats["def"];
                foreach (var id in turret.modules)
                {
                    if (string.IsNullOrEmpty(id) || !usedModules.Add(id))
                        continue;
                    // Modules scale with the host turret so they stay relevant late.
                    var module = db.Weapon(id).Copy();
                    module.damage *= (1 + BattleTuning.TurretDamagePerLevel * (turret.level - 1)) * (1 + BattleTuning.TurretDamagePerStar * turret.stars);
                    AddUnit(UnitRole.Aux, units.Count(a => a.role == UnitRole.Aux), "", module, BattleTuning.ModuleHp);
                }
            }
        }

        // Bộ binh: chỉ những mèo người chơi đã xếp vào ô đã mở. Ô trống hoặc chưa mở thì không có ai ra trận.
        void BuildInfantry(Profile save)
        {
            for (int i = 0; i < save.SquadCount && i < save.squad.Length; i++)
            {
                var c = save.cats.Find(v => v.id == save.squad[i]);
                if (c == null)
                    continue;
                var stats = save.Stats(c, db, "infantry");
                string gun = db.Cat(c.id).gun ?? c.id.Replace("cat-", "gun-");
                if (c.gear.TryGetValue("weapon", out var uid))
                    gun = save.gear.Find(g => g.uid == uid)?.id ?? gun;
                var w = db.Weapon(gun).Copy();
                w.damage *= 1 + stats["atk"] / BattleTuning.InfantryAtkStep;
                w.rate = Mathf.Max(BattleTuning.MinFireInterval, w.rate / (1 + stats["speed"] / BattleTuning.InfantrySpeedStep));
                var u = AddUnit(UnitRole.Infantry, i, c.id, w, stats["maxHp"]);
                u.defense = stats["def"];
            }
        }

        // Quái đồng hành ra trận và cộng nội tại cho pháo đài.
        void BuildCompanions(Profile save)
        {
            for (int i = 0; i < save.PetCount; i++)
            {
                var pet = save.pets.Find(p => p.id == save.petSlots[i]);
                if (pet == null)
                    continue;
                var entry = db.monsterBook.First(e => (string)e["speciesId"] == pet.id);
                var w = entry["weapon"].ToObject<Weapon>();
                w.asset = pet.id;
                var stats = save.PetStats(pet, db);
                w.damage = stats["atk"];
                w.rate = stats["rate"];
                AddUnit(UnitRole.Companion, i, pet.id, w, stats["maxHp"]).defense = stats["def"];
                if (entry["passive"] is Newtonsoft.Json.Linq.JObject passive)
                {
                    if (passive["maxHpPct"] != null)
                        maxHp += save.MaxHp * (float)passive["maxHpPct"];
                    if (passive["energyRegen"] != null)
                        energyRegen += (float)passive["energyRegen"];
                    // Nội tại "giáp pháo đài" (bug-1, beast-6) trước đây có trong dữ liệu nhưng không được đọc.
                    if (passive["fortressDefPct"] != null)
                        fortressDefense = Mathf.Min(BattleTuning.FortressDefenseCap, fortressDefense + (float)passive["fortressDefPct"]);
                }
            }
        }

        // Kỹ năng đã trang bị: cấp càng cao càng rẻ, hồi nhanh và mạnh hơn.
        void BuildSkills(Profile save)
        {
            foreach (var id in save.skillSlots.Where(id => !string.IsNullOrEmpty(id)).Distinct())
            {
                var s = db.skills.Find(v => v.id == id);
                if (s == null || !save.SkillUnlocked(s))
                    continue;
                skills.Add(SkillAtLevel(s, save.skillLevels.TryGetValue(id, out int n) ? n : 1));
            }
        }

        static SkillDef SkillAtLevel(SkillDef s, int level)
        {
            var copy = s.Copy();
            copy.cost = Mathf.FloorToInt(copy.baseCost * Mathf.Max(BattleTuning.SkillMinCostFraction,
                1 - BattleTuning.SkillCostPerLevel * (level - 1)));
            copy.cooldown = Mathf.Max(BattleTuning.SkillMinCooldown, copy.baseCd - BattleTuning.SkillCooldownPerLevel * (level - 1));
            copy.damage *= 1 + BattleTuning.SkillPowerPerLevel * (level - 1);
            copy.healVehicle *= 1 + BattleTuning.SkillPowerPerLevel * (level - 1);
            copy.healPct *= 1 + BattleTuning.SkillPowerPerLevel * (level - 1);
            copy.rocketDamage *= 1 + BattleTuning.SkillPowerPerLevel * (level - 1);
            copy.hpPct *= 1 + BattleTuning.SkillPowerPerLevel * (level - 1);
            return copy;
        }

        // Đấu trường: đối thủ có bộ kỹ năng riêng, không phụ thuộc người chơi đang lắp gì.
        // Lấy tối đa 4 kỹ năng đầu trong ArenaKit mà tiến độ của người chơi đã mở, ở cấp kỹ năng cao nhất của người chơi.
        static readonly string[] ArenaKit =
        {
            SkillId.Heal,
            SkillId.Barrage,
            SkillId.Shield,
            SkillId.Freeze,
            SkillId.Rally,
            SkillId.Drone,
            SkillId.Orbital,
            SkillId.Decoy,
            SkillId.Kamikaze
        };
        void BuildEnemySkills(Profile save)
        {
            int level = Mathf.Clamp(save.skillLevels.Count == 0 ? 1 : save.skillLevels.Values.Max(), 1, 8);
            foreach (string id in ArenaKit)
            {
                var s = db.skills.Find(v => v.id == id);
                if (s == null || !save.SkillUnlocked(s))
                    continue;
                enemySkills.Add(SkillAtLevel(s, level));
                if (enemySkills.Count == 4)
                    break;
            }
        }

        Actor AddUnit(string role, int index, string asset, Weapon w, float health)
        {
            var u = new Actor
            {
                id = nextId++,
                role = role,
                index = index,
                asset = asset,
                cat = asset,
                weapon = w,
                hp = health,
                maxHp = health,
                timer = .15f + index * .24f,
                position = new Vector2(110 + index * 35, 196)
            };
            units.Add(u);
            return u;
        }
    }
}
