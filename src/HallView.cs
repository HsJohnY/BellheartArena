using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TeamCherry.Localization;
using UnityEngine.TextCore.LowLevel;
using Binding = BossSequenceController.ChallengeBindings;

namespace BellheartArena
{
    internal sealed partial class Arena
    {
        static readonly Color Pearl = new Color(.96f, .96f, .92f);
        static readonly Color Gold = new Color(1f, .83f, .48f);
        static readonly Color Mist = new Color(.69f, .77f, .80f);
        static readonly Color Hollow = new Color(.65f, .75f, .78f, .31f);
        static readonly Color Bright = new Color(1f, .95f, .78f);
        static readonly string[] PadKeys = { "LB", "LT", "RT", "RB" };
        static readonly string[] Symbols = { "life", "charm", "silk", "needle" };
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        GUIStyle type, heading;
        int Wins, gildedWins;
        int LockCount
        {
            get
            {
                int count = 0;
                foreach (var kind in Locks) if (Bound(kind)) count++;
                return count;
            }
        }
        string Difficulty => bindings == Binding.None ? Words.Normal : bindings == AllLocks ? Words.All : Words.Locks + " " + LockCount;
        static string ReturnKey => PadMode ? "L3 + R3" : "F8";
        static Color Fade(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

        void PrepareMenu()
        {
            SelectCrest();
            Wins = gildedWins = 0;
            foreach (var medal in medals)
            {
                if (medal.Cleared) Wins++;
                if (medal.Gilded) gildedWins++;
            }
        }

        Texture2D Texture(string name)
        {
            if (art.TryGetValue(name, out var image) && image) return image;
            using var stream = typeof(Arena).Assembly.GetManifestResourceStream(name + ".png");
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            image = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "Bellheart " + name
            };
            image.LoadImage(buffer.ToArray(), true);
            art[name] = image;
            return image;
        }

        void Paint(string name, Rect rect, Color tint)
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.color = tint;
            GUI.DrawTexture(rect, Texture(name));
            GUI.color = Color.white;
        }
        void Icon(string name, float x, float y, float size, Color tint)
        {
            Paint(name, new Rect(x - size / 2, y - size / 2, size, size), tint);
        }
        void Text(Rect rect, string value, int size, Color tint, bool title = false, TextAnchor align = TextAnchor.MiddleCenter)
        {
            if (Event.current.type != EventType.Repaint) return;
            var style = title ? heading : type;
            style.fontSize = size;
            style.alignment = align;
            style.normal.textColor = new Color(0, 0, 0, .65f);
            var content = new GUIContent(value);
            float measured = style.CalcSize(content).x;
            if (measured > rect.width - 4)
                style.fontSize = Mathf.Max(10, Mathf.FloorToInt(size * (rect.width - 4) / measured));
#if ARENA_PROBE
            if (testing && System.Array.IndexOf(args, "-locales") >= 0) CheckLabel(value, rect, style);
#endif
            GUI.Label(new Rect(rect.x + 1, rect.y + 1, rect.width, rect.height), value, style);
            style.normal.textColor = tint;
            GUI.Label(rect, value, style);
        }
        static bool Over(Rect r) => r.Contains(Event.current.mousePosition);
        static bool Press(Rect r) => GUI.Button(r, GUIContent.none, GUIStyle.none);
        bool Link(Rect rect, string caption, int size = 17)
        {
            bool hover = Over(rect);
            if (hover) Paint("glow", rect, Fade(Gold, .22f));
            Text(rect, caption, size, hover ? Gold : Pearl, true);
            return Press(rect);
        }

        // 中央的钟形初印与左右四枚锁印分别点亮。金色日芒只表示四锁同场胜利。
        void DrawMedal(float x, float y, float size, Medal m)
        {
            Color ink = m.Gilded ? Gold : Pearl;
            if (m.Gilded)
            {
                float breath = .82f + Mathf.Sin(Time.realtimeSinceStartup * 2.1f) * .15f;
                Paint("glow", new Rect(x - size * 2.5f, y - size * .83f, size * 5, size * 1.66f), Fade(Gold, .34f * breath));
                Icon("sun", x, y, size * 1.72f, Fade(Gold, breath));
            }
            Icon("bell", x, y, size, m.Cleared ? ink : Hollow);
            for (int k = 0; k < 4; k++)
            {
                bool cleared = (m.Earned & Locks[k]) != 0;
                float offset = (k < 2 ? k - 2 : k - 1) * size * .93f;
                Icon(Symbols[k], x + offset, y, size * .69f, cleared ? ink : Hollow);
            }
        }

        void OnGUI()
        {
            if (menu || prompt || guidance != null || (phase == Phase.Fighting && result == null)) DrawInterface();
            if (veil <= 0 || Event.current.type != EventType.Repaint) return;
            var depth = GUI.depth;
            var color = GUI.color;
            GUI.depth = -1000;
            GUI.color = new Color(0, 0, 0, Mathf.SmoothStep(0, 1, veil));
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = color;
            GUI.depth = depth;
        }

        // 用 IMGUI 创建字体图集时的参数验证系统字体。加载失败时 Unity 可能重绘上一条文本。
        LanguageCode fontLanguage;
        static char Sample => Words.Code switch
        {
            LanguageCode.ZH => '胜', LanguageCode.ZH_TW => '勝', LanguageCode.JA => 'あ',
            LanguageCode.KO => '한', LanguageCode.RU => 'Ж', _ => 'A'
        };

        static Font NativeFont()
        {
            foreach (var f in Resources.FindObjectsOfTypeAll<Font>())
                if (f.dynamic && f.HasCharacter(Sample)) return f;
            return null;
        }
        static Font FindFont(int size, params string[] families)
        {
            foreach (string family in families)
            {
                if (FontEngine.LoadFontFace(family, "Regular", 90) != FontEngineError.Success ||
                    !FontEngine.TryGetGlyphIndex(Sample, out _)) continue;
                var font = Font.CreateDynamicFontFromOSFont(family, size);
                font.hideFlags = HideFlags.HideAndDontSave;
                return font;
            }
            return null;
        }

        void DrawInterface()
        {
            if (type == null || fontLanguage != Words.Code)
            {
                fontLanguage = Words.Code;
                var titleFont = fontLanguage == LanguageCode.ZH ? FindFont(24, "SimSun") : null;
                var bodyFont = fontLanguage switch
                {
                    LanguageCode.ZH => FindFont(18, "Noto Sans SC", "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Noto Sans CJK SC", "Source Han Sans SC"),
                    LanguageCode.ZH_TW => FindFont(18, "Microsoft JhengHei", "Microsoft YaHei", "Noto Sans TC", "Noto Sans SC"),
                    LanguageCode.JA => FindFont(18, "Yu Gothic", "Meiryo", "MS Gothic", "Noto Sans JP", "Microsoft YaHei"),
                    LanguageCode.KO => FindFont(18, "Malgun Gothic", "Gulim", "Noto Sans KR", "Noto Sans CJK KR"),
                    _ => FindFont(18, "Segoe UI", "Arial", "DejaVu Sans")
                };
                if (!bodyFont) bodyFont = NativeFont();
                type = new GUIStyle(GUI.skin.label) { font = bodyFont ?? titleFont, wordWrap = false, richText = false, padding = new RectOffset() };
                heading = new GUIStyle(type) { font = titleFont ?? bodyFont };
            }
            var matrix = GUI.matrix;
            var old = GUI.color;
            try
            {
                float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
                float width = Screen.width / scale, height = Screen.height / scale;
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
                GUI.color = Color.white;
                if (!menu)
                {
                    DrawPromptOrHealth(width, height);
                    return;
                }
                GUI.color = new Color(.008f, .013f, .032f, .76f);
                GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.BeginGroup(new Rect(width / 2 - 590, height / 2 - 330, 1180, 660));
                try { DrawHall(); } finally { GUI.EndGroup(); }
            }
            finally { GUI.matrix = matrix; GUI.color = old; }
        }

        void DrawPromptOrHealth(float width, float height)
        {
            if (prompt || guidance != null)
            {
                var box = new Rect(width / 2 - 240, height - 115, 480, 78);
                Paint("plaque", box, Color.white);
                Text(box, guidance ?? ReturnKey + "     " + Words.Enter, 20, Pearl, true);
                return;
            }
            var p = GM.playerData;
            float x = width - 311;
            Paint("plaque", new Rect(x, 9, 304, 103), Color.white);
            Text(new Rect(x, 21, 304, 26), Words.Result(result) ?? duel.Name, 17, Bright, true);
            Text(new Rect(x, 46, 304, 23), $"{Words.Hp} {p.health + p.healthBlue}/{p.CurrentMaxHealth}     {Words.Silk} {p.silk}/{p.CurrentSilkMax}", 15, Pearl);
            Text(new Rect(x, 70, 304, 25), $"{Difficulty}  ·  {Words.Hits} {hits}  ·  {ReturnKey} {Words.Back}", 14, Mist);
        }

        void DrawHall()
        {
            Paint("hall", new Rect(0, 0, 1180, 660), Color.white);
            Text(new Rect(426, 26, 328, 62), Words.Title, 34, Bright, true);
            Text(new Rect(58, 27, 269, 35), crestTitle, 21, Bright, true);
            Text(new Rect(58, 61, 269, 24), $"{Words.Wins} {Wins}/{medals.Length}    {Words.All} {gildedWins}", 14, Mist);
            if (Link(new Rect(914, 35, 218, 47), (PadMode ? "B" : "Esc") + "     " + Words.Back, 18))
            {
                CloseMenu();
                return;
            }
            int page = index / Rows;
            for (int j = 0; j < Rows; j++)
            {
                int i = page * Rows + j;
                if (i >= Duel.All.Length) break;
                var d = Duel.All[i];
                var row = new Rect(42, 116 + j * 47, 570, 47);
                if (Press(row)) index = i;
                bool selected = index == i;
                if (selected || Over(row)) Paint("row", row, selected ? Color.white : Fade(Mist, .37f));
                Text(new Rect(67, row.y, 66, 47), Words.Chapter(d.Act), 14, selected ? Bright : Mist);
                Text(new Rect(149, row.y, 282, 47), d.Name, 19, selected ? Bright : Pearl, true, TextAnchor.MiddleLeft);
                DrawMedal(516, row.center.y, 32, medals[i]);
            }
            if (Link(new Rect(63, 545, 137, 46), "←  " + Words.Prev)) Page(-1);
            if (Link(new Rect(453, 545, 137, 46), Words.Next + "  →")) Page(1);
            Text(new Rect(207, 545, 239, 46), $"{page + 1}    /    {(Duel.All.Length + Rows - 1) / Rows}", 19, Bright, true);
            DrawChoice();
            if (saveWarning != null)
                Text(new Rect(142, 602, 896, 40), saveWarning, 15, Gold);
            else
                Paint("scroll", new Rect(468, 603, 244, 39), Fade(Pearl, .8f));
        }

        void DrawChoice()
        {
            const int x = 643, w = 498, cx = x + w / 2;
            var selected = Duel.All[index];
            var record = medals[index];
            Text(new Rect(x, 124, w, 51), selected.Name, 27, Pearl, true);
            DrawMedal(cx, 225, 74, record);
            for (int k = 0; k < 4; k++)
            {
                float left = 665 + 117 * k;
                var card = new Rect(left, 294, 103, 133);
                bool active = Bound(Locks[k]);
                bool over = Over(card);
                if (active || over) Icon("glow", card.center.x, card.center.y, 164, Fade(active ? Gold : Mist, .15f));
                Paint(active ? "bound" : "lock", card, over || active ? Color.white : Fade(Pearl, .83f));
                Color ink = active ? Bright : over ? Pearl : Mist;
                Icon(Symbols[k], card.center.x, card.y + 42, 44, ink);
                Text(new Rect(left, card.y + 70, 103, 27), k switch { 0 => Words.Life, 1 => Words.Tools, 2 => Words.Soul, _ => Words.Nail }, 18, ink, true);
                Text(new Rect(left, card.y + 94, 103, 23), PadMode ? PadKeys[k] : (k + 1).ToString(), 15, ink);
                string detail = k switch
                {
                    0 => Words.MaxHp,
                    1 => Words.NoTools,
                    2 => Words.MaxSilk,
                    _ => Words.Damage
                };
                Text(new Rect(left - 7, 426, 117, 29), detail, 14, active ? Bright : Mist);
                if (Press(card)) bindings ^= Locks[k];
            }
            var reset = new Rect(cx - 104, 464, 208, 36);
            if (bindings == Binding.None) Text(reset, Words.Normal, 17, Pearl, true);
            else if (Link(reset, $"{(PadMode ? "Y" : "0")}   {Words.Reset}")) bindings = Binding.None;
            var start = new Rect(cx - 222, 512, 444, 62);
            Paint("sash", start, Over(start) ? Color.white : Fade(Pearl, .93f));
            Text(start, Words.Start + "     " + (PadMode ? "A" : "Enter"), 22, Bright, true);
            if (Press(start)) Challenge();
        }

    }
}
