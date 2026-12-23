using System;

namespace MatchHero.Data
{
    /// <summary>
    /// Cấu hình cân bằng trận đấu. Tất cả số liệu đều trong một chỗ để dễ chỉnh.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        public int rows = 7;
        public int cols = 8;

        public int playerMaxHp = 100;
        public int enemyMaxHp = 100;

        // Lương thực: mỗi lượt giảm; hết lương thực thì mất HP mỗi lượt
        public int startingFood = 20;
        public int foodPerTurn = -1;

        // Sát thương theo kích thước bộ
        public int damagePerMatchedSword = 2;
        public int fireSwordBonus = 3;
        public int healPerMatchedHeart = 5;

        // Năng lượng tuyệt chiêu
        public int ultimateEnergyCost = 12;
        public int energyPerYinYang = 2;
        public int ultimateDamage = 25;

        // Phần thưởng
        public int goldPerMatchedGold = 2;
        public int xpPerMatchedRiceCake = 1;
        public int xpPerEnemyDefeated = 20;

        // Ngưỡng kích thước để thưởng
        public int sizeForExtraTurn = 4;
        public int sizeForItemBonus = 5;
    }
}