using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MedAtlas.Heart
{
    /// <summary>Small helpers to build a clean uGUI interface from code.</summary>
    public static class UIKit
    {
        public static Font Regular, SemiBold, Italic;
        static Sprite rounded, circle;
        // Same palette as the Med Simulation 3D web app (src/style.css): deep violet-navy night, blue accent.
        // Light = the web's light theme (the same "medatlas-theme" browser setting); set before Init().
        // The 3D area and the charts stay dark in both themes, as on the web ("monitor").
        public static bool Light;
        static Color T(Color dark, Color light) => Light ? light : dark;
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
        public static Color Panel => T(C(9, 13, 27, 0.93f), C(255, 255, 255, 0.94f));
        public static Color Card => T(C(13, 19, 37, 0.95f), C(255, 255, 255, 0.97f));
        public static Color Line => T(C(150, 175, 225, 0.22f), C(15, 23, 42, 0.14f));
        public static readonly Color Accent = new Color(78 / 255f, 161 / 255f, 255 / 255f, 1f);
        public static readonly Color Accent2 = new Color(155 / 255f, 123 / 255f, 255 / 255f, 1f);
        public static Color TextMain => T(C(238, 243, 251), C(15, 23, 42));
        public static Color TextDim => T(C(141, 156, 184), C(71, 85, 105));
        public static Color ButtonOff => T(C(22, 31, 56, 0.97f), C(241, 245, 250, 0.98f));
        public static readonly Color ButtonOn = new Color(78 / 255f, 161 / 255f, 255 / 255f, 0.95f);
        public static Color Bg => T(C(8, 12, 23), C(238, 242, 248));
        /// <summary>Plain text at a given strength: white in the dark theme, slate in the light one.</summary>
        public static Color Ink(float a) => Light ? new Color(15 / 255f, 23 / 255f, 42 / 255f, Mathf.Min(1f, a * 1.25f)) : new Color(1, 1, 1, a);
        /// <summary>Body text a little softer than TextMain.</summary>
        public static Color Soft => T(new Color(0.84f, 0.86f, 0.9f), C(51, 65, 85));
        /// <summary>A dark tile in both themes (charts, 3D overlays), as the web's monitor parts.</summary>
        public static readonly Color Monitor = new Color(9 / 255f, 13 / 255f, 27 / 255f, 0.93f);
        public static readonly Color MonitorText = new Color(238 / 255f, 243 / 255f, 251 / 255f, 1f);
        public static readonly Color MonitorDim = new Color(141 / 255f, 156 / 255f, 184 / 255f, 1f);
        /// <summary>A dark tint of a colour for an icon chip (light tint in the light theme).</summary>
        public static Color Tint(Color c, float k = 0.22f, float a = 0.95f) => Light ? new Color(1 - (1 - c.r) * 0.2f, 1 - (1 - c.g) * 0.2f, 1 - (1 - c.b) * 0.2f, a) : new Color(c.r * k, c.g * k, c.b * k, a);
        /// <summary>A bright colour used as text, darker in the light theme so it reads on white.</summary>
        public static Color Readable(Color c) => Light ? new Color(c.r * 0.6f, c.g * 0.6f, c.b * 0.6f, c.a) : c;

        public static Color Hex(string h, Color fallback) => !string.IsNullOrEmpty(h) && ColorUtility.TryParseHtmlString(h, out var c) ? c : fallback;

        public static void Init()
        {
            Regular = Resources.Load<Font>("Fonts/Inter-Regular");
            SemiBold = Resources.Load<Font>("Fonts/Inter-SemiBold");
            Italic = Resources.Load<Font>("Fonts/Inter-Italic");
            var fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (Regular == null) Regular = fallback;
            if (SemiBold == null) SemiBold = Regular;
            if (Italic == null) Italic = Regular;
            rounded = MakeRounded(64, 18);
            circle = MakeRounded(32, 16);
        }

        static Sprite MakeRounded(int size, int radius)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, radius, size - radius), cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float a = Mathf.Clamp01(radius - d + 0.5f);
                    t.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            t.Apply(); t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear;
            return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image PanelImage(RectTransform rt, Color c, bool roundedCorners = true)
        {
            var img = rt.gameObject.AddComponent<Image>();
            if (roundedCorners) { img.sprite = rounded; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1.6f; }
            img.color = c;
            if (roundedCorners)
            {
                // 1 px hairline border like the web cards
                var o = rt.gameObject.AddComponent<Outline>(); o.effectColor = Line; o.effectDistance = new Vector2(1f, -1f); o.useGraphicAlpha = false;
            }
            return img;
        }

        public static Image Dot(Transform parent, Vector2 pos, float size, Color c)
        {
            var rt = Rect("dot", parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), pos, new Vector2(size, size));
            var img = rt.gameObject.AddComponent<Image>(); img.sprite = circle; img.color = c; img.raycastTarget = false;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color, Font font = null, TextAnchor align = TextAnchor.UpperLeft)
        {
            var go = new GameObject("text", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = font ?? Regular; t.fontSize = size; t.color = color; t.text = text; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false; t.lineSpacing = 1.1f;
            return t;
        }

        public static Text LabelAt(Transform parent, string text, int size, Color color, Vector2 pos, Vector2 sz, Font font = null, TextAnchor align = TextAnchor.UpperLeft)
        {
            var t = Label(parent, text, size, color, font, align);
            var rt = t.rectTransform; rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = pos; rt.sizeDelta = sz;
            return t;
        }

        public class Btn
        {
            public Button Button; public Image Bg; public Text Text; bool on;
            public Color OnColor = ButtonOn;
            public bool On { get => on; set { on = value; Bg.color = on ? OnColor : ButtonOff; Text.color = on ? Color.white : TextMain; } }
        }

        public static Btn Button(Transform parent, string label, Vector2 pos, Vector2 size, UnityAction onClick, int fontSize = 17)
        {
            var rt = Rect("btn_" + label, parent, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), pos, size);
            var img = PanelImage(rt, ButtonOff);
            var b = rt.gameObject.AddComponent<Button>();
            var cb = b.colors; cb.highlightedColor = new Color(1.3f, 1.3f, 1.4f, 1f); cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f); b.colors = cb;
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            var t = Label(rt, label, fontSize, TextMain, SemiBold, TextAnchor.MiddleCenter);
            var trt = t.rectTransform; trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
            return new Btn { Button = b, Bg = img, Text = t };
        }

        public static Slider Slider(Transform parent, Vector2 pos, Vector2 size, float min, float max, float value, UnityAction<float> onChange, bool whole = true)
        {
            var rt = Rect("slider", parent, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), pos, size);
            // an invisible hit area over the whole slider: a single tap on the track (not only on the small handle)
            // moves it there, which matters on a phone
            var hit = rt.gameObject.AddComponent<Image>(); hit.color = new Color(1, 1, 1, 0); hit.raycastTarget = true;
            var bg = Rect("bg", rt, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0, 6));
            PanelImage(bg, Ink(0.12f), false);
            var fillArea = Rect("fillArea", rt, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0, 6));
            var fill = Rect("fill", fillArea, Vector2.zero, new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            PanelImage(fill, Accent, false);
            var handleArea = Rect("handleArea", rt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-20, 0));
            var handle = Rect("handle", handleArea, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(22, 22));
            var himg = handle.gameObject.AddComponent<Image>(); himg.sprite = circle; himg.color = Light ? Accent : Color.white;
            var s = rt.gameObject.AddComponent<Slider>();
            // the Slider stretches the handle over the slider's height and adds its sizeDelta on top: keep it a 22-unit
            // circle whatever the slider's height (it used to grow to ~42 and cover the label of the next row)
            handle.sizeDelta = new Vector2(22, 22 - size.y);
            s.fillRect = fill; s.handleRect = handle; s.targetGraphic = himg; s.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            s.wholeNumbers = whole; s.minValue = min; s.maxValue = max; s.value = value;
            s.onValueChanged.AddListener(onChange);
            return s;
        }
    }
}
