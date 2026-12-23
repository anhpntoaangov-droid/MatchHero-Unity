using System.Collections.Generic;
using UnityEngine;

namespace MatchHero.Core
{
    /// <summary>
    /// Lưới logic match-3 thuần C# (không MonoBehaviour) để dễ kiểm thử.
    /// Quản lý bảng ô, swap, phát hiện bộ, xóa + rơi + lấp đầy.
    /// </summary>
    public class MatchGrid
    {
        public int Rows { get; }
        public int Cols { get; }
        public TileType[][] Tiles; // [row][col], row 0 ở trên cùng

        private readonly int _tileTypeCount;

        public MatchGrid(int rows, int cols, int tileTypeCount = 6)
        {
            Rows = rows;
            Cols = cols;
            _tileTypeCount = tileTypeCount;
            Tiles = new TileType[rows][];
            for (int r = 0; r < rows; r++)
                Tiles[r] = new TileType[cols];
        }

        /// <summary>Tạo lưới ngẫu nhiên đảm bảo không có bộ sẵn.</summary>
        public void GenerateRandom()
        {
            System.Random rng = new System.Random();
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    int cand = rng.Next(_tileTypeCount);
                    // tránh tạo match ngay từ đầu
                    int maxGuard = 200;
                    while (maxGuard-- > 0 && FormsMatchAt(r, c, (TileType)cand))
                        cand = rng.Next(_tileTypeCount);
                    Tiles[r][c] = (TileType)cand;
                }
            }
        }

        private bool FormsMatchAt(int r, int c, TileType t)
        {
            // kiểm tra horizontal (dùng IsCompatibleGroup để chung FireSword/Sword)
            if (c >= 2 && Tiles[r][c - 1].IsCompatibleGroup(t) && Tiles[r][c - 2].IsCompatibleGroup(t)) return true;
            // kiểm tra vertical
            if (r >= 2 && Tiles[r - 1][c].IsCompatibleGroup(t) && Tiles[r - 2][c].IsCompatibleGroup(t)) return true;
            return false;
        }

        /// <summary>Hoán vị 2 ô. Trả về false nếu toạ độ không hợp lệ (không cùng hàng/cột liền nhau).</summary>
        public bool Swap(int r1, int c1, int r2, int c2)
        {
            if (!IsAdjacent(r1, c1, r2, c2)) return false;
            TileType tmp = Tiles[r1][c1];
            Tiles[r1][c1] = Tiles[r2][c2];
            Tiles[r2][c2] = tmp;
            return true;
        }

        private bool IsAdjacent(int r1, int c1, int r2, int c2)
        {
            bool sameRow = r1 == r2 && Mathf.Abs(c1 - c2) == 1;
            bool sameCol = c1 == c2 && Mathf.Abs(r1 - r2) == 1;
            return sameRow || sameCol;
        }

        /// <summary>Quét toàn bộ lưới, trả về danh sách bộ (nhóm ô cùng loại liên tiếp).</summary>
        public List<Match> FindAllMatches()
        {
            var matches = new List<Match>();
            bool[][] visited = new bool[Rows][];
            for (int r = 0; r < Rows; r++) visited[r] = new bool[Cols];

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (visited[r][c]) continue;
                    TileType t = Tiles[r][c];

                    // quét theo chiều ngang
                    int lenH = 1;
                    while (c + lenH < Cols && Tiles[r][c + lenH].IsCompatibleGroup(t)) lenH++;
                    // Chỉ khớp bộ hợp lệ khi cùng đúng loại chuẩn; FireSword/Sword tính chung
                    // (đơn giản: xem lenH >= 3)

                    // quét theo chiều dọc
                    int lenV = 1;
                    while (r + lenV < Rows && Tiles[r + lenV][c].IsCompatibleGroup(t)) lenV++;

                    // ưu tiên nhóm theo chiều dài
                    if (lenV >= 3)
                    {
                        var cells = new List<Vector2Int>();
                        for (int i = 0; i < lenV; i++) cells.Add(new Vector2Int(r + i, c));
                        matches.Add(new Match(t, cells, lenV));
                        for (int i = 0; i < lenV; i++) visited[r + i][c] = true;
                    }
                    if (lenH >= 3)
                    {
                        var cells = new List<Vector2Int>();
                        for (int i = 0; i < lenH; i++) cells.Add(new Vector2Int(r, c + i));
                        matches.Add(new Match(t, cells, lenH));
                        for (int i = 0; i < lenH; i++) visited[r][c + i] = true;
                    }
                }
            }
            return matches;
        }

        /// <summary>Xoá các ô thuộc một tập hợp (cells), sau đó rơi tile xuống và lấp đầy từ trên.</summary>
        public void RemoveAndCollapse(HashSet<Vector2Int> cells)
        {
            System.Random rng = new System.Random();
            for (int c = 0; c < Cols; c++)
            {
                // gom các ô CÒN LẠI (không bị xoá) theo thứ tự từ đáy lên
                List<TileType> remaining = new List<TileType>();
                for (int r = Rows - 1; r >= 0; r--)
                {
                    if (!cells.Contains(new Vector2Int(r, c)))
                        remaining.Add(Tiles[r][c]);
                }

                // viết lại từ đáy lên: giữ các ô còn lại ở dưới, phần trên là ô mới ngẫu nhiên
                int bottom = 0;
                for (; bottom < remaining.Count; bottom++)
                    Tiles[Rows - 1 - bottom][c] = remaining[bottom];

                for (int r = Rows - 1 - bottom; r >= 0; r--)
                    Tiles[r][c] = (TileType)rng.Next(_tileTypeCount);
            }
        }

        /// <summary>Kiểm tra lưới còn nước đi hợp lệ nào không (swap tạo được bộ).</summary>
        public bool HasAnyValidMove()
        {
            int[] dr = { 0, 1, 0, -1 };
            int[] dc = { 1, 0, -1, 0 };
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int nr = r + dr[d];
                        int nc = c + dc[d];
                        if (nr < 0 || nr >= Rows || nc < 0 || nc >= Cols) continue;
                        // thử swap
                        Swap(r, c, nr, nc);
                        bool hasMatch = FindAllMatches().Count > 0;
                        Swap(r, c, nr, nc); // hoàn tác
                        if (hasMatch) return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Làm lại lưới khi không còn nước đi hợp lệ.</summary>
        public void ReshuffleIfStuck()
        {
            if (!HasAnyValidMove())
                GenerateRandom();
        }
    }

    /// <summary>Một bộ (match) tìm được trên lưới.</summary>
    public struct Match
    {
        public TileType Type;
        public List<Vector2Int> Cells;
        public int Size;

        public Match(TileType type, List<Vector2Int> cells, int size)
        {
            Type = type;
            Cells = cells;
            Size = size;
        }
    }
}