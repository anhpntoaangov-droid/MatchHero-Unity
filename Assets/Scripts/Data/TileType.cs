using UnityEngine;

namespace MatchHero.Core
{
    /// <summary>
    /// Các loại ô (tile) trên lưới. Mỗi loại có hiệu ứng riêng khi tạo bộ đôi/ba.
    /// </summary>
    public enum TileType
    {
        // 6 loại cơ bản
        Sword = 0,       // tấn công đối phương
        FireSword = 1,   // tấn công mạnh + nổ vùng, xếp chung với Sword
        Heart = 2,       // hồi máu
        YinYang = 3,     // tích năng lượng tuyệt chiêu
        RiceCake = 4,    // lương thực
        Gold = 5,        // tiền vàng
        // thêm sau:
        Book = 6,        // kinh nghiệm
        Empty = 7        // ô rỗng (dùng nội bộ khi xoá, chưa lấp đầy)
    }

    public static class TileTypeExtensions
    {
        public static bool IsCompatibleGroup(this TileType a, TileType b)
        {
            // FireSword xếp chung được với Sword
            if (a == TileType.FireSword) return b == TileType.FireSword || b == TileType.Sword;
            if (a == TileType.Sword) return b == TileType.Sword || b == TileType.FireSword;
            return a == b;
        }
    }
}