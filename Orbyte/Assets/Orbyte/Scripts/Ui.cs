using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Orbyte
{
    public static class Ui
    {
        public static readonly Color Ink = Hex("15173a"), Card = Hex("171a3d"), Soft = Hex("262a5c"), Text = Hex("f2f3ff"),
            Muted = Hex("b8bbe0"), Orange = Hex("ff7a59"), Yellow = Hex("ffe066");

        static Font bold, regular;
        static Sprite panel;

        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out Color c);
            return c;
        }

        public static Sprite Sprite(string name) => Resources.Load<Sprite>("Sprites/" + name);

        static readonly Dictionary<Texture, Material> materials = new Dictionary<Texture, Material>();

        /// Oyun alanında görsel atamanın tek yolu. Her dokunun kendi malzemesi olur; hepsi tek malzemeyi
        /// paylaşınca Unity farklı görselleri birlikte çizip dokularını karıştırabiliyordu.
        public static void SetSprite(SpriteRenderer r, string name)
        {
            Sprite s = Sprite(name);
            if (!materials.TryGetValue(s.texture, out Material m) || m == null)
            {
                m = new Material(Shader.Find("Sprites/Default")) { name = s.texture.name, mainTexture = s.texture };
                materials[s.texture] = m;
            }
            r.sprite = s;
            r.sharedMaterial = m;
        }

        public static RectTransform CreateCanvas()
        {
            bold = Resources.Load<Font>("Fonts/Inter-Bold");
            regular = Resources.Load<Font>("Fonts/Inter-Medium");
            Texture2D t = Sprite("panel").texture;
            panel = UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect,
                Vector4.one * (t.width * 0.45f));

            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = (float)Screen.width / Screen.height > 0.5625f ? 1f : 0f;

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            var safe = Rect("Safe", go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Rect s = Screen.safeArea;
            safe.anchorMin = new Vector2(s.xMin / Screen.width, s.yMin / Screen.height);
            safe.anchorMax = new Vector2(s.xMax / Screen.width, s.yMax / Screen.height);
            return safe;
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = min;
            r.anchorMax = max;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            return r;
        }

        public static RectTransform At(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h) =>
            Rect(name, parent, anchor, anchor, new Vector2(x, y), new Vector2(w, h));

        public static Image Panel(RectTransform r, Color color, bool blocks = true)
        {
            var i = r.gameObject.AddComponent<Image>();
            i.sprite = panel;
            i.type = Image.Type.Sliced;
            i.color = color;
            i.raycastTarget = blocks;
            return i;
        }

        public static Image Dim(Transform parent)
        {
            var r = Rect("Dim", parent, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(800, 1200));
            var i = r.gameObject.AddComponent<Image>();
            i.color = new Color(0.02f, 0.02f, 0.1f, 0.75f);
            return i;
        }

        public static Image Picture(Transform parent, string sprite, Vector2 anchor, float x, float y, float size)
        {
            var i = At(sprite, parent, anchor, x, y, size, size).gameObject.AddComponent<Image>();
            i.sprite = Sprite(sprite);
            i.preserveAspect = true;
            i.raycastTarget = false;
            return i;
        }

        public static Text Label(Transform parent, string text, Vector2 anchor, float x, float y, float w, float h, int size,
            Color color, bool heavy = true)
        {
            var t = At("Text", parent, anchor, x, y, w, h).gameObject.AddComponent<Text>();
            t.font = heavy ? bold : regular;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button Button(Transform parent, string text, Vector2 anchor, float x, float y, float w, float h, Color back,
            Color front, Action onClick, int size = 48)
        {
            var r = At("Button", parent, anchor, x, y, w, h);
            Panel(r, back);
            var b = r.gameObject.AddComponent<Button>();
            b.onClick.AddListener(() => { Sfx.Play("tik", 0.5f); onClick(); });
            if (!string.IsNullOrEmpty(text)) Label(r, text, Vector2.one * 0.5f, 0, 0, w, h, size, front);
            return b;
        }

        public static Button IconButton(Transform parent, string icon, Vector2 anchor, float x, float y, Color back, Color front,
            Action onClick)
        {
            var b = Button(parent, null, anchor, x, y, 124, 124, back, front, onClick);
            Picture(b.transform, icon, Vector2.one * 0.5f, 0, 0, 68).color = front;
            return b;
        }

        public static void Stars(Transform parent, int count, float y, float size, float gap)
        {
            for (int i = 0; i < 3; i++)
                Picture(parent, "yildiz", Vector2.one * 0.5f, (i - 1) * gap, y, size).color = i < count ? Yellow : Hex("444a86");
        }
    }
}
