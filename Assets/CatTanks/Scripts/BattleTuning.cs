using UnityEngine;

namespace CatTanks
{
    // Các số cân bằng của trận đấu gom về một chỗ. Số nào lấy từ catalog.json (balance) thì vẫn đọc ở đó;
    // đây là các số trước giờ viết thẳng trong công thức. Tools/BalanceSim (JS) có bản sao của vài số này,
    // đổi ở đây thì nhớ đổi bên đó.
    public static class BattleTuning
    {
        // ---- Giới hạn chung ----
        public const int EnergyCap = 600;
        // Số lồng mang vào và số lần ném tối đa mỗi trận.
        public const int MaxCagesPerBattle = 5;
        // Số hiệu ứng tồn tại cùng lúc; vượt thì bỏ cái cũ nhất.
        public const int EffectLimit = 350;
        // Bước mô phỏng dài nhất (giây), để một khung hình giật không làm đạn xuyên qua quái.
        public const float MaxStep = .05f;

        // ---- Hiển thị chiến trường trên màn dọc ----
        // Màn dọc chỉ thấy khoảng 650 đơn vị bên phải pháo đài (bản ngang thấy 1300). Luật chơi giữ nguyên toạ độ bản ngang;
        // chỉ lúc vẽ, phần nằm xa pháo đài hơn ViewNear được co lại theo ViewScale để điểm sinh quái, quái đánh xa và
        // đường đạn đều nằm trong màn hình. Trong ViewNear (chỗ quái cận chiến đứng đánh) vẽ đúng vị trí thật.
        // Khung 900×1600: bảng trên của HUD cao tới FieldTop, bảng điều khiển bắt đầu ở DeckTop; giữa hai mốc là chiến trường.
        public const float FieldTop = 170;
        public const float DeckTop = 1170;
        public const float FortressHomeX = 290;
        public const float ViewNear = 200;
        public const float ViewScale = .5f;
        public static float ViewX(float x, float fortressX)
        {
            float d = x - fortressX;
            return d <= ViewNear ? x : fortressX + ViewNear + (d - ViewNear) * ViewScale;
        }

        public static Vector2 ViewPoint(Vector2 p, float fortressX) => new Vector2(ViewX(p.x, fortressX), p.y);
        // ---- Thử thách cổ điển ----
        public const int ClassicFortressHp = 48000;
        public const int ClassicUnitHp = 1000;
        public const int ClassicEnergyRegen = 9;
        public const int ClassicWaveHeal = 1600;
        public const int ClassicHealSkill = 9000;

        // ---- Pháo trên các tầng ----
        public const float TurretDamagePerLevel = .08f;
        public const float TurretDamagePerStar = .14f;
        // Pháo không có mèo vận hành chỉ còn 70% sát thương.
        public const float UnmannedTurretDamage = .7f;
        // Công của mèo vận hành: cứ 50 điểm công thêm 50% sát thương pháo, cộng thêm 15% điểm công.
        public const int OperatorAtkStep = 50;
        public const float OperatorAtkBonus = .5f;
        public const float OperatorFlatAtk = .15f;
        // Tốc độ của mèo vận hành: cứ 100 điểm bắn nhanh hơn 25%, tối đa 30%.
        public const int OperatorSpeedStep = 100;
        public const float OperatorSpeedBonus = .25f;
        public const float OperatorSpeedCap = .3f;
        // Không vũ khí nào bắn nhanh hơn mức này (giây mỗi phát).
        public const float MinFireInterval = .15f;
        public const int EmptySlotHp = 240;
        public const int ModuleHp = 300;

        // ---- Bộ binh ----
        public const int InfantryAtkStep = 50;
        public const int InfantrySpeedStep = 500;

        // ---- Đồng hành ----
        public const float FortressDefenseCap = .08f;
        public const float CompanionHpCap = 1.08f;
        public const float EnergyRegenCap = 16.8f;

        // ---- Cấp kỹ năng ----
        public const float SkillCostPerLevel = .06f;
        public const float SkillMinCostFraction = .55f;
        public const float SkillCooldownPerLevel = .25f;
        public const int SkillMinCooldown = 5;
        public const float SkillPowerPerLevel = .1f;

        // ---- Sát thương nhận vào ----
        // Giáp giảm sát thương theo 80 / (80 + giáp).
        public const int DefenseScale = 80;
        // Khiên chỉ cho 6% sát thương đi qua.
        public const float ShieldDamageTaken = .06f;
        // Sát thương mỗi giây tối thiểu của cháy và độc.
        public const int BurnDps = 24;
        public const int PoisonDps = 30;

        // ---- Đạn pháo của quái (né được) ----
        // Quái mặt đất đánh xa bắn đạn cầu vồng vào chỗ pháo đài đang đứng; vòng đỏ trên mặt đất báo chỗ rơi.
        // Pháo đài (thân từ -145 tới +115 quanh tâm) ra khỏi vòng trước khi đạn rơi thì không mất máu.
        public const float LobFlight = 2f;
        public const float LobArc = 300;
        public const float LobRadius = 45;
        public const float FortressBack = 145, FortressFront = 115;
        // Mỗi viên né được trả lại chút năng lượng.
        public const int DodgeEnergy = 8;
        // Tốc độ lùi / tiến của pháo đài (đơn vị mỗi giây).
        public const float FortressSpeed = 140;

        // ---- Trùm ba pha ----
        // Pha 2 từ 60% máu: gọi bầy ong. Pha 3 từ 30% máu: cứ BossSlamEvery giây tung một loạt đạn rải rộng không né hết được,
        // báo trước BossSlamFlight giây — phải bật Lá chắn hoặc Mồi nhử đúng lúc.
        public const float BossPhase2 = .6f, BossPhase3 = .3f;
        public const int BossPhase2Bees = 4;
        // Trùm có hành vi hồi máu (Hươu thần cổ thụ): mỗi 3 giây hồi chừng này phần máu tối đa cho đồng bọn và cho chính nó.
        public const float BossHealAllies = .06f, BossHealSelf = .006f;

        // ---- 20 loài mới (đợt 04/12) ---- (bản sao: Tools/BalanceSim/battle.js)
        // Chuột bom nổ gấp mấy lần đòn thường; Dơi hút máu hồi bao nhiêu phần máu mỗi cú cắn; Kỳ nhông hồi mỗi giây.
        public const float BomberBlast = 3, LeechHeal = .15f, RegenPerSecond = .02f;
        // Ốc sên vỏ thép: còn trên ngưỡng máu này thì giữ giáp; vỡ vỏ thì hết giáp và nhanh gấp ShellBrokenSpeed.
        public const float ShellBreak = .5f, ShellBrokenSpeed = 1.6f;
        // Hào quang của Ếch trống (tốc độ) và Bọ khiên (sát thương nhận): bán kính, thời gian còn hiệu lực sau khi rời hào quang.
        public const float AuraRadius = 420, AuraTime = .5f, DrumHaste = 1.35f, GuardDamageTaken = .65f;
        // Báo bóng ma: chu kỳ và quãng dịch chuyển. Bọ pháo cối: nhịp bắn (quái đánh xa khác là 1,8 giây).
        public const float BlinkEvery = 5, BlinkStep = 240, MortarInterval = 3.4f;
        public const float BossSlamFirst = 3, BossSlamEvery = 7, BossSlamFlight = 2.6f, BossSlamDamage = 1.5f;

        // ---- Phần thưởng trong trận ----
        public const int WaveClearEnergy = 90;
        public const int KillEnergy = 12;
        public const int ClassicKillEnergy = 6;
        public const int HealerUnitEnergy = 15;

        // ---- Đấu trường ----
        // Chênh 800 điểm hạng thì quái mạnh gấp 10; không yếu hơn 40%.
        public const float ArenaRatingSpan = 800f;
        public const float ArenaMinScale = .4f;
        public const int ArenaEnergyRegen = 16;
        public const int ArenaDecoyHp = 800;
        public const float EloSpan = 400f;
        public const int EloK = 32;
        public const int ArenaDailyTokenCap = 40;
        public const int ArenaWinTokens = 8;
        public const int ArenaLossTokens = 2;
        public const int DecoyHp = 800;
    }
}
