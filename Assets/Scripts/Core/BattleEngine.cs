using System.Collections.Generic;
using UnityEngine;
using MatchHero.Data;

namespace MatchHero.Core
{
    /// <summary>
    /// Engine trận đấu: giữ trạng thái 2 phe, áp dụng hiệu ứng của các bộ match,
    /// quản lý lượt, lương thực, năng lượng tuyệt chiêu, phần thưởng.
    /// Pure C# để dễ kiểm thử, không phụ thuộc MonoBehaviour.
    /// </summary>
    public class BattleEngine
    {
        public GameSettings Settings { get; }

        public int PlayerHp { get; private set; }
        public int EnemyHp { get; private set; }
        public int Food { get; private set; }
        public int Energy { get; private set; }
        public int Gold { get; private set; }
        public int Xp { get; private set; }
        public int TurnNumber { get; private set; }

        public bool IsPlayerTurn { get; private set; } = true;
        public bool IsOver { get; private set; }

        public bool Victory { get; private set; }

        // tiêu thụ mỗi lượt — dùng để thông báo
        public int ExtraTurnsThisRound { get; private set; }
        public int ItemsEarnedThisRound { get; private set; }

        public BattleEngine(GameSettings settings)
        {
            Settings = settings;
            PlayerHp = settings.playerMaxHp;
            EnemyHp = settings.enemyMaxHp;
            Food = settings.startingFood;
            Energy = 0;
            Gold = 0;
            Xp = 0;
            TurnNumber = 0;
        }

        /// <summary>
        /// Áp dụng kết quả của TẤT CẢ các matches tìm được trong một nước đi (sau collapse có thể có thêm match, gọi lại).
        /// Trả về tổng sát thương 2 phe để hiển thị.
        /// </summary>
        public BattleResult ApplyMatches(IReadOnlyList<Match> matches)
        {
            var res = new BattleResult();
            ExtraTurnsThisRound = 0;
            ItemsEarnedThisRound = 0;

            foreach (var m in matches)
            {
                switch (m.Type)
                {
                    case TileType.Sword:
                    {
                        int dmg = Settings.damagePerMatchedSword * m.Size;
                        res.PlayerAttack += dmg;
                        EnemyHp -= dmg;
                        break;
                    }
                    case TileType.FireSword:
                    {
                        // tính gộp: mỗi FireSword trong bộ cộng bonus, còn lại như sword
                        int basePer = Settings.damagePerMatchedSword;
                        int dmg = basePer * m.Size + Settings.fireSwordBonus; // nổ vùng + bonus
                        res.PlayerAttack += dmg;
                        EnemyHp -= dmg;
                        break;
                    }
                    case TileType.Heart:
                    {
                        int heal = Settings.healPerMatchedHeart * m.Size;
                        res.PlayerHeal += heal;
                        PlayerHp = Mathf.Min(PlayerHp + heal, Settings.playerMaxHp);
                        break;
                    }
                    case TileType.YinYang:
                    {
                        int gain = Settings.energyPerYinYang * m.Size;
                        res.EnergyGained += gain;
                        Energy += gain;
                        break;
                    }
                    case TileType.Gold:
                    {
                        int gain = Settings.goldPerMatchedGold * m.Size;
                        res.GoldGained += gain;
                        Gold += gain;
                        break;
                    }
                    case TileType.RiceCake:
                    {
                        int gain = Settings.xpPerMatchedRiceCake * m.Size;
                        res.XpGained += gain;
                        Xp += gain;
                        break;
                    }
                }

                if (m.Size >= Settings.sizeForExtraTurn) ExtraTurnsThisRound++;
                if (m.Size >= Settings.sizeForItemBonus) ItemsEarnedThisRound++;
            }

            Clamp();
            return res;
        }

        /// <summary>Kết thúc lượt của người chơi: hao lương thực, chuyển lượt.</summary>
        public void EndPlayerTurn()
        {
            if (!IsPlayerTurn || IsOver) return;
            TurnNumber++;
            ApplyFoodCost();
            IsPlayerTurn = false;
            ExtraTurnsThisRound = 0;
            ItemsEarnedThisRound = 0;
            // Enemy đánh trả cơ bản (AI đơn giản): sau đó quay lại lượt người
            EnemyTurn();
        }

        private void ApplyFoodCost()
        {
            Food += Settings.foodPerTurn;
            if (Food <= 0)
            {
                // hết lương thực: mất HP mỗi lượt
                PlayerHp -= 3;
                Food = 0;
            }
            Clamp();
        }

        /// <summary>AI đơn giản: tấn công người chơi một lượng tăng theo turn.</summary>
        private void EnemyTurn()
        {
            int enemyHit = 2 + TurnNumber / 4; // tăng dần độ khó
            PlayerHp -= enemyHit;
            IsPlayerTurn = true;
            ClampEndCheck();
        }

        /// <summary>Tung tuyệt chiêu: tiêu tốn năng lượng, gây sát thương lớn.</summary>
        public bool TryCastUltimate()
        {
            if (IsOver) return false;
            if (Energy < Settings.ultimateEnergyCost) return false;
            Energy -= Settings.ultimateEnergyCost;
            EnemyHp -= Settings.ultimateDamage;
            ClampEndCheck();
            return true;
        }

        private void Clamp()
        {
            PlayerHp = Mathf.Max(0, PlayerHp);
            EnemyHp = Mathf.Max(0, EnemyHp);
        }

        private void ClampEndCheck()
        {
            Clamp();
            if (EnemyHp <= 0)
            {
                IsOver = true;
                Victory = true;
                Xp += Settings.xpPerEnemyDefeated;
            }
            else if (PlayerHp <= 0)
            {
                IsOver = true;
                Victory = false;
            }
        }
    }

    /// <summary>Kết quả của một nước đi để hiển thị / cân bằng.</summary>
    public class BattleResult
    {
        public int PlayerAttack;
        public int PlayerHeal;
        public int EnergyGained;
        public int GoldGained;
        public int XpGained;
    }
}