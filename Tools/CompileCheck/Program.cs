// Chương trình kiểm tra nhanh logic match-3 và battle engine.
// Chỉ minh hoạ cú pháp/hành vi cơ bản khi `dotnet run` — không phải test thay Unity.
using System;
using MatchHero.Core;
using MatchHero.Data;

internal static class Program
{
    private static int _failures;

    private static void Main()
    {
        TestGrid();
        TestBattle();

        Console.WriteLine(_failures == 0 ? "ALL OK" : $"{_failures} FAILED");
        Environment.Exit(_failures == 0 ? 0 : 1);
    }

    private static void TestGrid()
    {
        var settings = new GameSettings();
        var grid = new MatchGrid(settings.rows, settings.cols);
        grid.GenerateRandom();
        Check(grid.FindAllMatches().Count == 0, "GenerateRandom không tạo match");

        // ép một trạng thái biết trước: hàng 0 toàn Sword -> phải tìm được 1 match
        for (int c = 0; c < grid.Cols; c++)
            grid.Tiles[0][c] = TileType.Sword;
        var m = grid.FindAllMatches();
        Check(m.Count >= 1, "Cụm hàng toàn Sword phải cho match");
        Check(m[0].Size == grid.Cols, "Kích thước match hàng phải bằng số cột");

        // remove + collapse: hàng 0 bị xoá thì hàng 1.. dồn lên, hàng 0 là ô mới
        var toRemove = new System.Collections.Generic.HashSet<UnityEngine.Vector2Int>();
        for (int c = 0; c < grid.Cols; c++) toRemove.Add(new UnityEngine.Vector2Int(0, c));
        grid.RemoveAndCollapse(toRemove);
        // không crash là đạt; kiểm tra col 0 sau khi dồn
        Check(grid.Tiles[grid.Rows - 1][0] != TileType.Empty, "Sau collapse không được còn ô Empty");
    }

    private static void TestBattle()
    {
        var settings = new GameSettings();
        var engine = new BattleEngine(settings);
        Check(engine.PlayerHp == settings.playerMaxHp, "HP khởi tạo đúng");

        // match 3 Sword -> địch bị trừ damage
        var m = new Match(TileType.Sword,
            new System.Collections.Generic.List<UnityEngine.Vector2Int>
            { new(0, 0), new(0, 1), new(0, 2) }, 3);
        var result = engine.ApplyMatches(new[] { m });
        int expectDamage = settings.damagePerMatchedSword * 3;
        Check(result.PlayerAttack == expectDamage, "Sát thương 3 kiếm đúng");
        Check(engine.EnemyHp == settings.enemyMaxHp - expectDamage, "Enemy HP giảm đúng");

        // tuyệt chiêu khi đủ năng lượng: cần 2 match YinYang size3 (2*3 * x2 = 12 năng lượng)
        engine = new BattleEngine(settings);
        var yy1 = new Match(TileType.YinYang,
            new System.Collections.Generic.List<UnityEngine.Vector2Int>
            { new(0,0), new(0,1), new(0,2) }, 3);
        var yy2 = new Match(TileType.YinYang,
            new System.Collections.Generic.List<UnityEngine.Vector2Int>
            { new(1,0), new(1,1), new(1,2) }, 3);
        engine.ApplyMatches(new[] { yy1, yy2 });
        int gained = settings.energyPerYinYang * 3 * 2;
        Check(engine.Energy == gained, "Năng lượng tích đúng 12");
        bool cast = engine.TryCastUltimate();
        Check(cast, "Phải tung được tuyệt chiêu khi đủ năng lượng");
        Check(engine.EnemyHp == settings.enemyMaxHp - settings.ultimateDamage, "Tuyệt chiêu gây đúng sát thương");
    }

    private static void Check(bool cond, string msg)
    {
        if (!cond)
        {
            _failures++;
            Console.WriteLine("[FAIL] " + msg);
        }
        else
        {
            Console.WriteLine("[OK] " + msg);
        }
    }
}