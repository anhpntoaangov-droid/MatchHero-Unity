// Stub-light cho phép biên dịch script core + UI uGUI bằng `dotnet` mà không cần thư viện UnityEngine.
// Chỉ để kiểm tra CÚ PHÁP / resolve tên. KHÔNG mô phỏng đúng hành vi Unity.
namespace UnityEngine
{
    public static class Mathf
    {
        public static int Min(int a, int b) => a < b ? a : b;
        public static int Max(int a, int b) => a > b ? a : b;
        public static int Abs(int a) => a < 0 ? -a : a;
        public static float Abs(float a) => a < 0 ? -a : a;
        public static float Sqrt(float a) => (float)System.Math.Sqrt(a);
    }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static readonly Vector2 zero = new Vector2(0, 0);
        public static readonly Vector2 one = new Vector2(1, 1);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y);
        public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y);
        public static Vector2 operator *(Vector2 a, float d) => new Vector2(a.x * d, a.y * d);
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static readonly Vector3 one = new Vector3(1, 1, 1);
    }

    public struct Vector2Int
    {
        public int x;
        public int y;
        public Vector2Int(int x, int y) { this.x = x; this.y = y; }
        public override bool Equals(object obj) => obj is Vector2Int v && v.x == x && v.y == y;
        public override int GetHashCode() => (x << 16) ^ y;
        public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);
    }

    public struct Rect
    {
        public float x, y, width, height;
        public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; }
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b) { this.r = r; this.g = g; this.b = b; a = 1f; }
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static readonly Color white = new Color(1f, 1f, 1f);
        public static readonly Color yellow = new Color(1f, 1f, 0f);
        public static readonly Color gray = new Color(0.5f, 0.5f, 0.5f);
    }

    public enum FilterMode { Point, Bilinear, Trilinear }
    public enum TextureWrapMode { Repeat, Clamp }
    public enum TextureFormat { RGBA32 }

    public class Texture2D
    {
        public FilterMode filterMode;
        public TextureWrapMode wrapMode;
        public Texture2D(int w, int h, TextureFormat fmt, bool mip) { }
        public void SetPixel(int x, int y, Color c) { }
        public void Apply() { }
    }

    public class Sprite
    {
        public static Sprite Create(Texture2D tex, Rect rect, Vector2 pivot) => new Sprite();
    }

    public class Object
    {
        public static T FindObjectOfType<T>() where T : Object => null;
    }

    public class Component : Object
    {
        public GameObject gameObject { get; }
        public Transform transform { get; }
        public T GetComponent<T>() where T : class => null;
    }

    public class GameObject : Object
    {
        public Transform transform { get; }
        public GameObject(string name, params System.Type[] components) { }
        public T AddComponent<T>() where T : Component, new() => new T();
        public T GetComponent<T>() where T : class => null;
        public void SetActive(bool value) { }
    }

    public class Behaviour : Component
    {
    }

    public class MonoBehaviour : Behaviour
    {
        protected virtual void Awake() { }
        protected virtual void Update() { }
    }

    public class Transform : Component
    {
        public Vector3 localScale;
        public void SetParent(Transform parent, bool worldPositionStays) { }
    }

    public class RectTransform : Transform
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 pivot;
        public Vector2 anchoredPosition;
        public Vector2 sizeDelta;
        public Vector2 offsetMin;
        public Vector2 offsetMax;
    }

    public static class Resources
    {
        public static T GetBuiltinResource<T>(string path) where T : Object => null;
    }

    public delegate void UnityAction();

    public enum TextAnchor
    {
        UpperLeft, UpperCenter, UpperRight,
        MiddleLeft, MiddleCenter, MiddleRight,
        LowerLeft, LowerCenter, LowerRight
    }
    public enum FontStyle { Normal, Bold, Italic, BoldAndItalic }

    public class Font : Object { public Font(string name) { } }
}

namespace UnityEngine.UI
{
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }

    public class Canvas : Component { public RenderMode renderMode; }
    public class GraphicRaycaster { }

    public class CanvasScaler : Behaviour
    {
        public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize }
        public enum ScreenMatchMode { MatchWidthOrHeight, Expand, Shrink }
        public ScaleMode uiScaleMode;
        public Vector2 referenceResolution;
        public ScreenMatchMode screenMatchMode;
        public float matchWidthOrHeight;
    }

    public class Graphic : Behaviour { public Color color; public RectTransform rectTransform; }

    public class Image : Graphic
    {
        public enum Type { Simple, Sliced, Tiled, Filled }
        public enum FillMethod { Horizontal, Vertical, Radial90, Radial180, Radial360 }
        public Sprite sprite;
        public Type type;
        public FillMethod fillMethod;
        public int fillOrigin;
        public float fillAmount;
    }

    public class Text : Graphic
    {
        public string text;
        public int fontSize;
        public TextAnchor alignment;
        public Font font;
        public FontStyle fontStyle;
        public HorizontalWrapMode horizontalOverflow;
        public VerticalWrapMode verticalOverflow;
    }

    public enum HorizontalWrapMode { Wrap, Overflow }
    public enum VerticalWrapMode { Truncate, Overflow }

    public struct ColorBlock
    {
        public Color normalColor;
        public Color highlightedColor;
        public Color pressedColor;
        public Color selectedColor;
        public Color disabledColor;
        public float colorMultiplier;
    }

    public class Selectable : Behaviour
    {
        public ColorBlock colors;
        public Graphic targetGraphic;
    }

    public class Button : Selectable
    {
        public class ButtonClickedEvent
        {
            public void AddListener(UnityAction call) { }
        }
        public ButtonClickedEvent onClick = new ButtonClickedEvent();
    }
}

namespace UnityEngine.EventSystems
{
    public class EventSystem : Behaviour { }
    public class StandaloneInputModule { }
}