using UnityEngine;
using UnityEngine.UI;

namespace MatchHero.UI
{
    /// <summary>
    /// Bộ công cụ dựng giao diện uGUI bằng code + tự sinh sprite hình học (round-rect,
    /// tròn, kim cương, tam giác, nhẫn, trái tim) — đúng phong cách "phẳng, do code vẽ".
    /// Tất cả sprite độ nét Full HD, dùng chung, cache lại để không tạo lại mỗi frame.
    /// </summary>
    public static class UIFactory
    {
        // ---- Bảng màu tông cartoon/2D (pastel, dễ thương) ----
        public static readonly Color BgPaper = Hex(0xF4, 0xE4, 0xC1);        // nền giấy ấm
        public static readonly Color WoodFrame = Hex(0x8B, 0x5A, 0x2B);       // viền gỗ
        public static readonly Color Panel = Hex(0xFF, 0xF8, 0xE7);           // panel trắng ngà
        public static readonly Color PanelBorder = Hex(0x6B, 0x4E, 0x2A);     // viền panel
        public static readonly Color TextDark = Hex(0x3B, 0x26, 0x16);        // chữ nâu đậm
        public static readonly Color Token = Hex(0x2E, 0x6B, 0x8A);           // màu mực chủ đạo

        // màu nền từng loại ô
        public static readonly Color TileSword = Hex(0xE2, 0x54, 0x5B);
        public static readonly Color TileFire = Hex(0xF2, 0x9E, 0x3E);
        public static readonly Color TileHeart = Hex(0xE8, 0x5D, 0x8F);
        public static readonly Color TileYinYang = Hex(0x6F, 0x6F, 0xC8);
        public static readonly Color TileRice = Hex(0xF0, 0xC9, 0x5A);
        public static readonly Color TileGold = Hex(0xE0, 0xB4, 0x2E);

        private static readonly Sprite s_roundRect = MakeRoundRect(32);
        private static Sprite s_circle;
        private static Sprite s_diamond;
        private static Sprite s_triangle;
        private static Sprite s_ring;
        private static Sprite s_heart;

        private static Color Hex(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        // ---- Sprite chung ----
        public static Sprite RoundRect => s_roundRect;
        public static Sprite Circle => s_circle ??= MakeFilled(64, (x, y, w, h) => IsInCircle(x, y, w, h, 0.98f));
        public static Sprite Diamond => s_diamond ??= MakeFilled(64, (x, y, w, h) => IsInDiamond(x, y, w, h));
        public static Sprite Triangle => s_triangle ??= MakeFilled(64, (x, y, w, h) => IsInTriangle(x, y, w, h));
        public static Sprite Ring => s_ring ??= MakeRing(64);
        public static Sprite Heart => s_heart ??= MakeHeart(64);

        private static Sprite MakeRoundRect(int radius)
        {
            return MakeFilled(radius * 2, (x, y, w, h) => IsInRoundRect(x, y, w, h, radius));
        }

        private static bool IsInRoundRect(int x, int y, int w, int h, int radius)
        {
            int r = radius / 2;
            // tâm của các góc bo (4 ô vuông vùng bo)
            // toạ độ pixel 0..w-1, 0..h-1
            int x0 = r, y0 = r, x1 = w - 1 - r, y1 = h - 1 - r;
            if (x >= x0 && x <= x1 && y >= y0 && y <= y1)
                return true; // thân giữa
            // kiểm tra 4 góc nếu nằm ngoài thân
            int cx = x < x0 ? x0 : (x > x1 ? x1 : x);
            int cy = y < y0 ? y0 : (y > y1 ? y1 : y);
            int dx = x - cx, dy = y - cy;
            return dx * dx + dy * dy <= r * r;
        }

        private static bool IsInCircle(int x, int y, int w, int h, float f)
        {
            float cx = w / 2f, cy = h / 2f;
            float rx = w / 2f * f, ry = h / 2f * f;
            float dx = (x - cx) / rx, dy = (y - cy) / ry;
            return dx * dx + dy * dy <= 1f;
        }

        private static bool IsInDiamond(int x, int y, int w, int h)
        {
            float half = w / 2f;
            float cx = w / 2f, cy = h / 2f;
            return Mathf.Abs(x - cx) + Mathf.Abs(y - cy) <= half - 1;
        }

        private static bool IsInTriangle(int x, int y, int w, int h)
        {
            // tam giác ngược: đỉnh giữa đáy trên, hai cạnh xuống đáy dưới
            float b = w / 2f;
            float cx = w / 2f;
            float yNorm = (h - y) / (float)h; // 0 ở dưới đáy, 1 ở trên
            float halfWidthAtY = b * yNorm;
            float dy = x - cx;
            return yNorm > 0.05f && Mathf.Abs(dy) <= halfWidthAtY;
        }

        private static Sprite MakeRing(int size)
        {
            return MakeFilled(size, (x, y, w, h) =>
            {
                float cx = w / 2f, cy = h / 2f;
                float outer = w / 2f - 1;
                float inner = outer * 0.62f;
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                return d <= outer && d >= inner;
            });
        }

        private static Sprite MakeHeart(int size)
        {
            return MakeFilled(size, (x, y, w, h) =>
            {
                float cx = w / 2f;
                float cy = h / 2f;
                // hai vòng tròn đỉnh
                float r = w * 0.24f;
                float d1 = Mathf.Sqrt((x - (cx - r)) * (x - (cx - r)) + (y - (cy - r)) * (y - (cy - r)));
                float d2 = Mathf.Sqrt((x - (cx + r)) * (x - (cx + r)) + (y - (cy - r)) * (y - (cy - r)));
                if (d1 <= r || d2 <= r) return true;
                // tam giác đáy
                return y <= cy && Mathf.Abs(x - cx) + Mathf.Abs(y - (cy + r)) <= r * 1.5f + 1;
            });
        }

        private static Sprite MakeFilled(int size, System.Func<int, int, int, int, bool> test)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = test(x, y, size, size)
                        ? Color.white
                        : new Color(0f, 0f, 0f, 0f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        // ---- Dựng UI helpers ----
        public static GameObject New(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        public static RectTransform AddRect(GameObject go, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPos, Vector2 size)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image AddImage(GameObject go, Sprite sprite, Color color)
        {
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return img;
        }

        public static Image AddRoundRectImage(GameObject go, Color color)
        {
            return AddImage(go, RoundRect, color);
        }

        public static Text AddText(GameObject go, string content, int fontSize, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = false)
        {
            var txt = go.AddComponent<Text>();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = anchor;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static Button AddButton(GameObject go, Sprite sprite, Color color)
        {
            AddImage(go, sprite, color);
            return go.AddComponent<Button>();
        }

        /// <summary>Tạo ui text có nền bo góc — dùng cho HUD.</summary>
        public static void MakeBorderedPanel(GameObject go, Color fill, Color border, float borderWidth)
        {
            // panel nền + viền: dùng hai image xếp chồng (viền là image đen lớn hơn ẩn dưới)
            var borderGo = New("Border", go.transform);
            var borderImg = AddRoundRectImage(borderGo, border);
            var br = borderGo.GetComponent<RectTransform>();
            br.anchorMin = Vector2.zero;
            br.anchorMax = Vector2.one;
            br.offsetMin = Vector2.zero - Vector2.one * borderWidth;
            br.offsetMax = Vector2.zero + Vector2.one * borderWidth;

            var fillGo = New("Fill", go.transform);
            AddRoundRectImage(fillGo, fill);
            var fr = fillGo.GetComponent<RectTransform>();
            fr.anchorMin = Vector2.zero;
            fr.anchorMax = Vector2.one;
            fr.offsetMin = Vector2.zero;
            fr.offsetMax = Vector2.zero;
        }
    }
}