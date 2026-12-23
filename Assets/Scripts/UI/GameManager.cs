using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MatchHero.Core;
using MatchHero.Data;

namespace MatchHero.UI
{
    /// <summary>
    /// Điều khiển trò chơi. Tự dựng toàn bộ giao diện uGUI (Canvas + EventSystem + HUD + lưới)
    /// bằng code trong Awake, chuẩn Full HD (reference 1920×1080), sprite do code vẽ phẳng/hình học.
    /// Chỉ cần gắn script này vào một GameObject trống trong Scene là chạy được.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public GameSettings settings = new GameSettings();

        private MatchGrid _grid;
        private BattleEngine _engine;

        private Vector2Int? _selectedA;
        private Vector2Int? _selectedB;
        private bool _processing;

        // ---- UI cache ----
        private float _cellSize;
        private readonly List<CachedTile> _tiles = new List<CachedTile>();

        private Text _hpPlayerText, _hpEnemyText, _foodText, _energyText;
        private Text _goldText, _xpText, _turnText;
        private Image _playerBar, _enemyBar;
        private Image _ultimateButtonImage;
        private Text _ultimateButtonText;
        private GameObject _gameOverPanel;
        private Text _gameOverTitle, _gameOverXp;

        private Transform _canvasRoot;
        private Transform _boardRoot;

        private void Awake()
        {
            BuildCanvas();
            BuildHud();
            BuildBoard();
            BuildBottomControls();
            StartNewGame();
        }

        private void StartNewGame()
        {
            _grid = new MatchGrid(settings.rows, settings.cols);
            _grid.GenerateRandom();
            _engine = new BattleEngine(settings);
            _grid.ReshuffleIfStuck();
            _selectedA = null;
            _selectedB = null;
            RefreshAll();
        }

        // ================= Canvas =================
        private void BuildCanvas()
        {
            var go = new GameObject("GameCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            _canvasRoot = canvas.transform;

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

        // ================= HUD (top) =================
        private void BuildHud()
        {
            var panel = UIFactory.New("HudPanel", _canvasRoot);
            UIFactory.AddRect(panel, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -95f), new Vector2(0f, 190f));
            UIFactory.MakeBorderedPanel(panel, UIFactory.Panel, UIFactory.PanelBorder, 8f);

            float w = (1920f - 2 * 30f - 40f) / 2f;

            var playerBlock = UIFactory.New("PlayerBlock", panel.transform);
            UIFactory.AddRect(playerBlock, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-(w / 2f + 20f), 20f), new Vector2(w, 130f));
            BuildHeroBlock(playerBlock, "Người chơi", UIFactory.TileSword,
                UIFactory.TextDark,
                out _playerBar, out _hpPlayerText);

            var enemyBlock = UIFactory.New("EnemyBlock", panel.transform);
            UIFactory.AddRect(enemyBlock, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(w / 2f + 20f, 20f), new Vector2(w, 130f));
            BuildHeroBlock(enemyBlock, "Địch", UIFactory.TileFire,
                UIFactory.TextDark,
                out _enemyBar, out _hpEnemyText);

            var info = UIFactory.New("Info", panel.transform);
            UIFactory.AddRect(info, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, -74f), new Vector2(1700f, 32f));

            _foodText = MakeInfoLabel(info, "Lương thực: 0", -620f);
            _energyText = MakeInfoLabel(info, "Năng lượng: 0/0", -220f);
            _goldText = MakeInfoLabel(info, "Vàng: 0", 180f);
            _xpText = MakeInfoLabel(info, "Kinh nghiệm: 0", 520f);
            _turnText = MakeInfoLabel(info, "Lượt 0", 760f);
        }

        private void BuildHeroBlock(GameObject parent, string name, Color accent, Color textColor,
            out Image bar, out Text hpText)
        {
            var nameGo = UIFactory.New("Name", parent.transform);
            UIFactory.AddRect(nameGo, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(12f, -16f), new Vector2(300f, 30f));
            UIFactory.AddText(nameGo, name, 28, textColor, TextAnchor.UpperLeft, true);

            var barGo = UIFactory.New("HpBar", parent.transform);
            UIFactory.AddRect(barGo, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f), new Vector2(500f, 28f));

            var bg = UIFactory.AddRoundRectImage(UIFactory.New("Bg", barGo.transform),
                new Color(0.35f, 0.28f, 0.2f));
            SetFill(bg);

            bar = UIFactory.AddRoundRectImage(UIFactory.New("Fg", barGo.transform), accent);
            bar.type = Image.Type.Filled;
            bar.fillMethod = Image.FillMethod.Horizontal;
            bar.fillOrigin = 0;
            bar.fillAmount = 1f;
            SetFill(bar);

            hpText = UIFactory.AddText(UIFactory.New("HpText", barGo.transform),
                "100/100", 24, Color.white, TextAnchor.MiddleCenter, true);
            SetFillText(hpText);
        }

        private static Text MakeInfoLabel(GameObject parent, string text, float x)
        {
            var go = UIFactory.New("InfoLabel", parent.transform);
            UIFactory.AddRect(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, 0f), new Vector2(380f, 30f));
            return UIFactory.AddText(go, text, 26, UIFactory.TextDark, TextAnchor.MiddleLeft);
        }

        // ================= Board =================
        private void BuildBoard()
        {
            _cellSize = 92f;
            float boardW = settings.cols * _cellSize;
            float boardH = settings.rows * _cellSize;

            var root = UIFactory.New("Board", _canvasRoot);
            UIFactory.AddRect(root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -40f), new Vector2(boardW + 24f, boardH + 24f));
            UIFactory.MakeBorderedPanel(root, UIFactory.Panel, UIFactory.PanelBorder, 10f);
            _boardRoot = root.transform;

            for (int r = 0; r < settings.rows; r++)
            {
                for (int c = 0; c < settings.cols; c++)
                {
                    var go = UIFactory.New("Tile", _boardRoot);
                    UIFactory.AddRect(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2((c - (settings.cols - 1) / 2f) * _cellSize,
                                    -(r - (settings.rows - 1) / 2f) * _cellSize),
                        new Vector2(_cellSize - 8f, _cellSize - 8f));

                    var bgGo = UIFactory.New("Bg", go.transform);
                    var bgImage = UIFactory.AddRoundRectImage(bgGo, UIFactory.TileSword);
                    SetFill(bgImage);

                    var iconGo = UIFactory.New("Icon", go.transform);
                    var iconImage = UIFactory.AddImage(iconGo, UIFactory.Ring, Color.white);
                    SetFill(iconImage);

                    var btn = go.AddComponent<Button>();
                    btn.targetGraphic = bgImage;
                    btn.colors = MakeColorBlock();

                    int rr = r, cc = c;
                    btn.onClick.AddListener(() => HandleTap(rr, cc));

                    _tiles.Add(new CachedTile { Bg = bgImage, Icon = iconImage });
                }
            }
        }

        private static ColorBlock MakeColorBlock()
        {
            var cb = new ColorBlock();
            cb.colorMultiplier = 1f;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 1f, 1f, 0.9f);
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            return cb;
        }

        private static void SetFill(Image img)
        {
            var rt = img.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetFillText(Text txt)
        {
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // ================= Input / logic =================
        private void HandleTap(int r, int c)
        {
            if (_processing || _engine.IsOver) return;
            var cell = new Vector2Int(r, c);

            if (_selectedA == null)
            {
                _selectedA = cell;
                HighlightA();
                return;
            }
            if (_selectedB == null)
            {
                var a = _selectedA.Value;
                if (a == cell)
                {
                    _selectedA = null;
                    ClearHighlight();
                    return;
                }
                _selectedB = cell;
                TrySwapAndResolve();
            }
        }

        private void TrySwapAndResolve()
        {
            var a = _selectedA.Value;
            var b = _selectedB.Value;
            _selectedA = null;
            _selectedB = null;
            ClearHighlight();

            if (!_grid.Swap(a.x, a.y, b.x, b.y))
            {
                _engine.EndPlayerTurn();
                _grid.ReshuffleIfStuck();
                RefreshAll();
                return;
            }

            var matches = _grid.FindAllMatches();
            if (matches.Count == 0)
            {
                _grid.Swap(a.x, a.y, b.x, b.y);
                _engine.EndPlayerTurn();
                _grid.ReshuffleIfStuck();
                RefreshAll();
                return;
            }

            _processing = true;
            ResolveChain();
            _engine.EndPlayerTurn();
            _grid.ReshuffleIfStuck();
            _processing = false;
            RefreshAll();
        }

        private void ResolveChain()
        {
            int guard = 0;
            while (guard < 100)
            {
                var matches = _grid.FindAllMatches();
                if (matches.Count == 0) break;
                var toRemove = new HashSet<Vector2Int>();
                foreach (var m in matches)
                    foreach (var c in m.Cells)
                        toRemove.Add(c);
                _engine.ApplyMatches(matches);
                _grid.RemoveAndCollapse(toRemove);
                guard++;
            }
        }

        private void CastUltimate()
        {
            if (_engine.TryCastUltimate())
                RefreshAll();
        }

        // ================= Refresh =================
        private void RefreshAll()
        {
            RefreshHud();
            RefreshBoard();
            RefreshGameOver();
        }

        private void RefreshHud()
        {
            var e = _engine;
            _hpPlayerText.text = $"{e.PlayerHp}/{e.Settings.playerMaxHp}";
            _hpEnemyText.text = $"{e.EnemyHp}/{e.Settings.enemyMaxHp}";
            _playerBar.fillAmount = (float)e.PlayerHp / e.Settings.playerMaxHp;
            _enemyBar.fillAmount = (float)e.EnemyHp / e.Settings.enemyMaxHp;

            _foodText.text = $"Lương thực: {e.Food}";
            _energyText.text = $"Năng lượng: {e.Energy}/{e.Settings.ultimateEnergyCost}";
            _goldText.text = $"Vàng: {e.Gold}";
            _xpText.text = $"Kinh nghiệm: {e.Xp}";
            _turnText.text = $"Lượt {e.TurnNumber}";

            bool ready = e.Energy >= e.Settings.ultimateEnergyCost && !e.IsOver;
            _ultimateButtonImage.color = ready ? UIFactory.TileGold : new Color(0.6f, 0.6f, 0.6f);
            _ultimateButtonText.text = ready
                ? "TUNG TUYỆT CHIÊU"
                : $"Tuyệt chiêu ({e.Energy}/{e.Settings.ultimateEnergyCost})";
        }

        private void RefreshBoard()
        {
            int idx = 0;
            for (int r = 0; r < _grid.Rows; r++)
            {
                for (int c = 0; c < _grid.Cols; c++)
                {
                    var tile = _tiles[idx++];
                    var t = _grid.Tiles[r][c];
                    tile.Bg.color = TileVisuals.TileColor(t);
                    tile.Icon.sprite = TileVisuals.IconSprite(t);
                    tile.Icon.color = TileVisuals.IconTint(t);
                }
            }
        }

        private void HighlightA()
        {
            if (_selectedA == null) { ClearHighlight(); return; }
            int idx = _selectedA.Value.x * settings.cols + _selectedA.Value.y;
            if (idx < 0 || idx >= _tiles.Count) return;
            _tiles[idx].Bg.GetComponent<RectTransform>().localScale = new Vector3(1.15f, 1.15f, 1f);
        }

        private void ClearHighlight()
        {
            foreach (var tile in _tiles)
                tile.Bg.GetComponent<RectTransform>().localScale = Vector3.one;
        }

        private void RefreshGameOver()
        {
            if (_gameOverPanel == null) return;
            bool over = _engine != null && _engine.IsOver;
            _gameOverPanel.SetActive(over);
            if (over)
            {
                _gameOverTitle.text = _engine.Victory ? "CHIẾN THẮNG!" : "THẤT BẠI";
                _gameOverXp.text = $"Kinh nghiệm đạt: {_engine.Xp}";
            }
        }

        // ================= Bottom + game over =================
        private void BuildBottomControls()
        {
            var bottom = UIFactory.New("Bottom", _canvasRoot);
            UIFactory.AddRect(bottom, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 90f), new Vector2(1920f, 150f));
            UIFactory.MakeBorderedPanel(bottom, UIFactory.Panel, UIFactory.PanelBorder, 8f);

            // Nút tuyệt chiêu (trái)
            var ultGo = UIFactory.New("Ultimate", bottom.transform);
            UIFactory.AddRect(ultGo, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(40f, 0f), new Vector2(480f, 78f));
            _ultimateButtonImage = UIFactory.AddRoundRectImage(ultGo, UIFactory.TileGold);
            _ultimateButtonText = UIFactory.AddText(UIFactory.New("Label", ultGo.transform),
                "Tuyệt chiêu", 32, Color.white, TextAnchor.MiddleCenter, true);
            SetFillText(_ultimateButtonText);
            var ultBtn = ultGo.AddComponent<Button>();
            ultBtn.targetGraphic = _ultimateButtonImage;
            ultBtn.colors = MakeColorBlock();
            ultBtn.onClick.AddListener(CastUltimate);

            // Nút chơi lại (phải)
            var retryGo = UIFactory.New("Retry", bottom.transform);
            UIFactory.AddRect(retryGo, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-40f, 0f), new Vector2(300f, 78f));
            var retryImage = UIFactory.AddRoundRectImage(retryGo, UIFactory.Token);
            var retryLabel = UIFactory.AddText(UIFactory.New("Label", retryGo.transform),
                "Chơi lại", 32, Color.white, TextAnchor.MiddleCenter, true);
            SetFillText(retryLabel);
            var retryBtn = retryGo.AddComponent<Button>();
            retryBtn.targetGraphic = retryImage;
            retryBtn.colors = MakeColorBlock();
            retryBtn.onClick.AddListener(StartNewGame);

            // Panel kết quả
            _gameOverPanel = UIFactory.New("GameOver", _canvasRoot);
            UIFactory.AddRect(_gameOverPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(640f, 360f));
            UIFactory.MakeBorderedPanel(_gameOverPanel, UIFactory.Panel, new Color(0.3f, 0.2f, 0.1f), 12f);

            _gameOverTitle = UIFactory.AddText(UIFactory.New("Title", _gameOverPanel.transform),
                "KẾT QUẢ", 60, UIFactory.TextDark, TextAnchor.MiddleCenter, true);
            var gt = _gameOverTitle.GetComponent<RectTransform>();
            gt.anchorMin = new Vector2(0f, 0.7f); gt.anchorMax = new Vector2(1f, 1f);
            gt.offsetMin = Vector2.zero; gt.offsetMax = Vector2.zero;

            _gameOverXp = UIFactory.AddText(UIFactory.New("Xp", _gameOverPanel.transform),
                "", 34, UIFactory.TextDark, TextAnchor.MiddleCenter);
            var gx = _gameOverXp.GetComponent<RectTransform>();
            gx.anchorMin = new Vector2(0.2f, 0.45f); gx.anchorMax = new Vector2(0.8f, 0.6f);
            gx.offsetMin = Vector2.zero; gx.offsetMax = Vector2.zero;

            var goRetry = UIFactory.New("GoRetry", _gameOverPanel.transform);
            UIFactory.AddRect(goRetry, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 42f), new Vector2(300f, 68f));
            var goImage = UIFactory.AddRoundRectImage(goRetry, UIFactory.Token);
            var goLabel = UIFactory.AddText(UIFactory.New("Label", goRetry.transform),
                "Chơi lại", 30, Color.white, TextAnchor.MiddleCenter, true);
            SetFillText(goLabel);
            var goBtn = goRetry.AddComponent<Button>();
            goBtn.targetGraphic = goImage;
            goBtn.colors = MakeColorBlock();
            goBtn.onClick.AddListener(StartNewGame);

            _gameOverPanel.SetActive(false);
        }

        private struct CachedTile
        {
            public Image Bg;
            public Image Icon;
        }
    }

    /// <summary>Map loại ô sang màu + sprite hình học + màu icon — giữ GameManager gọn.</summary>
    public static class TileVisuals
    {
        public static Color TileColor(TileType t)
        {
            switch (t)
            {
                case TileType.Sword: return UIFactory.TileSword;
                case TileType.FireSword: return UIFactory.TileFire;
                case TileType.Heart: return UIFactory.TileHeart;
                case TileType.YinYang: return UIFactory.TileYinYang;
                case TileType.RiceCake: return UIFactory.TileRice;
                case TileType.Gold: return UIFactory.TileGold;
                default: return Color.gray;
            }
        }

        public static Sprite IconSprite(TileType t)
        {
            switch (t)
            {
                case TileType.Sword: return UIFactory.Triangle;
                case TileType.FireSword: return UIFactory.Triangle;
                case TileType.Heart: return UIFactory.Heart;
                case TileType.YinYang: return UIFactory.Circle;
                case TileType.RiceCake: return UIFactory.Diamond;
                case TileType.Gold: return UIFactory.Ring;
                default: return UIFactory.Circle;
            }
        }

        public static Color IconTint(TileType t)
        {
            switch (t)
            {
                case TileType.Sword:
                case TileType.FireSword:
                case TileType.RiceCake:
                case TileType.Gold:
                    return new Color(0.28f, 0.18f, 0.1f);
                default:
                    return Color.white;
            }
        }
    }
}