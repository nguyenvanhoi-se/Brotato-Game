// Điền thông số cân bằng của Gameplay ở đây. 0.10f tương đương 10%.
internal static class GameplayProgressionRules
{
    // Cấp tối đa của một lượt chơi.
    internal const int MaxLevel = 60;
    internal const int PracticeMaxLevel = 50;
    internal const int LiveFirstLevelXp = 24;
    internal const int LiveXpIncreasePerLevel = 5;
    // EXP cần để lên từ cấp 1 đến cấp 2.
    internal const int FirstLevelXp = 10;
    // Số EXP cộng thêm vào ngưỡng của mỗi cấp kế tiếp.
    internal const int XpIncreasePerLevel = 5;
    // EXP trên mỗi HP tối đa của quái nếu prefab dùng EXP mặc định. Làm tròn lên.
    internal const float XpPerEnemyHp = .25f;

    // Tỷ lệ tăng HP tối đa trên HP gốc ở mỗi mốc cộng chỉ số.
    internal const float HealthPerStatLevel = 0.10f;
    // Tỷ lệ tăng tốc chạy trên tốc độ gốc ở mỗi mốc cộng chỉ số.
    internal const float MovementPerStatLevel = 0.025f;
    // Tỷ lệ tăng sát thương trên sát thương gốc ở mỗi mốc cộng chỉ số.
    internal const float DamagePerStatLevel = 0.10f;

    // Xác suất chí mạng khi chọn xong chuyên nhánh Súng.
    internal const float GunCriticalAtSelection = 0.30f;
    // Xác suất chí mạng cộng thêm ở mỗi mốc chỉ số sau khi chọn Súng.
    internal const float GunCriticalPerStatLevel = 0.01f;
    // Giới hạn xác suất chí mạng của Súng.
    internal const float GunCriticalMax = 0.65f;
    // Hệ số sát thương khi chí mạng. 
    internal const float GunCriticalDamageMultiplier = 1.5f;
    // Tỷ lệ EXP thưởng khi chọn xong chuyên nhánh Pháp sư.
    internal const float MageBonusXpAtSelection = 0.2f;
    // Tỷ lệ EXP thưởng cộng thêm ở mỗi mốc chỉ số sau khi chọn Pháp sư.
    internal const float MageBonusXpPerStatLevel = 0.02f;
    // Tỷ lệ hút máu khi chọn xong chuyên nhánh Cận chiến. Tính trên HP quái thực tế mất.
    internal const float MeleeLifeStealAtSelection = 0.10f;
    // Tỷ lệ hút máu cộng thêm ở mỗi mốc chỉ số sau khi chọn Cận chiến.
    internal const float MeleeLifeStealPerStatLevel = 0.0075f;
    // Giới hạn tỷ lệ hút máu của Cận chiến.
    internal const float MeleeLifeStealMax = 0.35f;

    // Tỷ lệ sát thương từ mục tiêu thứ hai trở đi ở bậc 1 của Xuyên thấu.
    internal const float GunPiercingBaseDamageFraction = 1f / 3f;
    // Tỷ lệ sát thương xuyên thấu cộng thêm mỗi bậc sau bậc 1.
    internal const float GunPiercingDamagePerRank = 0.10f;
    // Số viên bung ra từ quái bị hạ ở bậc 1.
    internal const int GunScatterBaseFragments = 3;

    internal static float GunPiercingDamageFraction(int rank) =>
        System.Math.Min(1f, GunPiercingBaseDamageFraction + (rank - 1) * GunPiercingDamagePerRank);

    // Số giây hồi Lõi 1 của Súng (Q).
    internal const float GunCoreOneCooldown = 4f;
    // Số giây hồi Lõi 2 của Súng (E).
    internal const float GunCoreTwoCooldown = 6f;
    // Số giây hồi Lõi 1 của Cận chiến (Q).
    internal const float MeleeCoreOneCooldown = 5f;
    // Số giây hồi Lõi 2 của Cận chiến (E).
    internal const float MeleeCoreTwoCooldown = 5f;
    // Số giây hồi chiêu cuối Cận chiến (R).
    internal const float MeleeUltimateCooldown = 12f;
    // Số giây để nạp lại một lượt Lốc (R).
    internal const float GunTornadoRecharge = 12f;
    // Số giây hồi Mưa thiên thạch (R).
    internal const float GunMeteorsCooldown = 5f;
    // Số giây chờ giữa hai lần đặt Pháo đài cơ động (R).
    internal const float GunTurretCooldown = 7f;
    // Số giây hồi Lồng đạn Hexcore (R).
    internal const float GunCageCooldown = 5f;
    // Số giây hồi Hồi phục, dùng ở Q hoặc E tùy lựa chọn.
    internal const float MageHealCooldown = 5f;
    // Số giây hồi Sóng xung kích, dùng ở Q hoặc E tùy lựa chọn.
    internal const float MageShockwaveCooldown = 5f;
    // Số giây hồi Vùng trọng lực, dùng ở Q hoặc E tùy lựa chọn.
    internal const float MageGravityCooldown = 12f;
    // Số giây hồi Ngưng Đọng Thời Gian (R), tính từ lúc tung chiêu.
    internal const float MageTimeStopCooldown = 12f;
    // Số giây hồi Thiên Tinh Giáng Lâm (R), tính từ lúc tung chiêu.
    internal const float MageStarFallCooldown = 12f;
    // Số giây hồi Thiên Cầu Ma Lực (R), tính từ lúc phóng quả cầu.
    internal const float MageArcaneOrbCooldown = 12f;

    // Các mốc tự cộng HP, tốc chạy, sát thương và chỉ số riêng của hệ.
    internal static bool GivesStats(int level) => level is
        (>= 1 and <= 3) or (>= 5 and <= 7) or (>= 9 and <= 10) or (>= 12 and <= 13) or
        (>= 16 and <= 18) or (>= 20 and <= 22) or (>= 25 and <= 27) or 29 or
        (>= 31 and <= 33) or (>= 35 and <= 36) or (>= 38 and <= 39) or (>= 40 and <= MaxLevel);

    // Mỗi lõi nâng cấp chuyên nhánh trong Gameplay tăng tối đa năm bậc.
    internal const int MaxBranchUpgradeRank = 5;
    // Hệ số cộng dồn theo bậc trên đòn đánh thường của Cận chiến.
    internal const float MeleeBasicDamagePerUpgrade = 0.08f;
    internal const float MeleeBasicSpeedPerUpgrade = 0.06f;
    internal const float MeleeBasicReachPerUpgrade = 0.04f;

    // Năm mốc mở bảng chọn nâng cấp chuyên nhánh.
    internal static bool OffersBranchUpgrade(int level) => level is 6 or 12 or 24 or 32 or 45;

    // Các mốc mở bảng chọn lõi bị động.
    internal static bool OffersPassive(int level) => level is 8 or 11 or 14 or 19 or 23 or 30 or 34 or 37;
}
