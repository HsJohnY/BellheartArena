using System.Collections.Generic;
using System.IO;
using UnityEngine;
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
        static readonly string[] Acts = { "", "第一幕", "第二幕", "第三幕", "海湾" };
        static readonly string[] Names = { "生命锁", "护符锁", "灵魂锁", "骨钉锁" };
        static readonly string[] PadKeys = { "LB", "LT", "RT", "RB" };
        static readonly string[] Symbols = { "life", "charm", "silk", "needle" };
        readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();
        GUIStyle type, heading;
        Font bodyFont, titleFont;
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
        string Difficulty => bindings == Binding.None ? "原难度" : bindings == AllLocks ? "四锁全开" : LockCount + " 锁";
        static string ReturnKey => PadMode ? "双摇杆按下" : "F8";
        static Color Fade(Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

        void PrepareMenu()
        {
            SelectCrest();
            Wins = gildedWins = 0;
            foreach (var medal in medals)
            {
                if (medal.Clears != 0) Wins++;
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
            GUI.Label(new Rect(rect.x + 1, rect.y + 1, rect.width, rect.height), value, style);
            style.normal.textColor = tint;
            GUI.Label(rect, value, style);
        }
        bool Over(Rect r) => mouseHover && r.Contains(Event.current.mousePosition);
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
            Icon("bell", x, y, size, m.Normal ? ink : Hollow);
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

        void DrawInterface()
        {
            if (!bodyFont || !titleFont || type == null)
            {
                // Unity TextCore 无法渲染 Windows 自带的 Noto Sans/Serif SC 可变字体（*-VF.ttf），
                // 失败时会残留上一次绘制的文本网格。优先使用静态中文字体。
                bodyFont = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun", "Noto Sans CJK SC", "Arial" }, 18);
                titleFont = Font.CreateDynamicFontFromOSFont(new[] { "SimSun", "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "Noto Sans CJK SC" }, 24);
                bodyFont.hideFlags = titleFont.hideFlags = HideFlags.HideAndDontSave;
                type = new GUIStyle(GUI.skin.label) { font = bodyFont, wordWrap = false, richText = false, padding = new RectOffset() };
                heading = new GUIStyle(type) { font = titleFont };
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
                Text(box, guidance ?? ReturnKey + "     进入钟心试炼场", 20, Pearl, true);
                return;
            }
            var p = GM.playerData;
            float x = width - 311;
            Paint("plaque", new Rect(x, 9, 304, 103), Color.white);
            Text(new Rect(x, 21, 304, 26), result ?? duel.Name, 17, Bright, true);
            Text(new Rect(x, 46, 304, 23), $"生命 {p.health + p.healthBlue} / {p.CurrentMaxHealth}      丝 {p.silk} / {p.CurrentSilkMax}", 15, Pearl);
            Text(new Rect(x, 70, 304, 25), $"{Difficulty}  ·  受击 {hits}  ·  {ReturnKey} 返回", 14, Mist);
        }

        void DrawHall()
        {
            float rightFocus = Mathf.SmoothStep(0f, 1f, optionsBlend);
            float leftFocus = 1f - rightFocus;
            bool inOptions = focus == PanelFocus.Options;

            Paint("hall", new Rect(0, 0, 1180, 660), Color.white);
            if (leftFocus > .001f)
            {
                Paint("glow", new Rect(22, 92, 608, 516), Fade(Pearl, .09f * leftFocus));
                Paint("glow", new Rect(46, 94, 558, 16), Fade(Bright, .32f * leftFocus));
            }
            if (rightFocus > .001f)
            {
                Paint("glow", new Rect(612, 86, 566, 528), Fade(Gold, .16f * rightFocus));
                Paint("glow", new Rect(632, 114, 526, 470), Fade(Bright, .09f * rightFocus));
                Paint("glow", new Rect(648, 94, 492, 16), Fade(Gold, .46f * rightFocus));
            }

            Text(new Rect(426, 26, 328, 62), "钟 心 试 炼 场", 34, Bright, true);
            Text(new Rect(58, 27, 269, 35), crestTitle, 21, Bright, true);
            Text(new Rect(58, 61, 269, 24), $"已胜 {Wins} / {medals.Length}     四锁 {gildedWins}", 14, Mist);
            string backCaption = (PadMode ? "B" : "Esc") + (inOptions ? "   返回列表" : "     返回");
            if (Link(new Rect(914, 35, 218, 47), backCaption, 18))
            {
                UseMouse();
                if (inOptions) focus = PanelFocus.Roster;
                else CloseMenu();
                return;
            }
            int page = index / Rows;
            for (int j = 0; j < Rows; j++)
            {
                int i = page * Rows + j;
                if (i >= Duel.All.Length) break;
                var d = Duel.All[i];
                var row = new Rect(42, 116 + j * 47, 570, 47);
                if (Press(row)) { UseMouse(); index = i; focus = PanelFocus.Roster; }
                bool selected = index == i;
                if (selected || Over(row))
                    Paint("row", row, selected ? Fade(Color.white, Mathf.Lerp(.62f, 1f, leftFocus)) : Fade(Mist, .37f));
                Text(new Rect(67, row.y, 66, 47), Acts[d.Act], 14, selected ? Bright : Mist);
                Text(new Rect(149, row.y, 282, 47), d.Name, 19, selected ? Bright : Pearl, true, TextAnchor.MiddleLeft);
                DrawMedal(516, row.center.y, 32, medals[i]);
            }
            if (Link(new Rect(63, 545, 137, 46), "上一页")) { UseMouse(); focus = PanelFocus.Roster; Page(-1); }
            if (Link(new Rect(453, 545, 137, 46), "下一页")) { UseMouse(); focus = PanelFocus.Roster; Page(1); }
            Text(new Rect(207, 545, 239, 46), $"{page + 1}    /    {(Duel.All.Length + Rows - 1) / Rows}", 19, Bright, true);
            if (rightFocus > .001f)
                Paint("shade", new Rect(22, 102, 603, 496), Fade(Color.white, .56f * rightFocus));

            DrawChoice(rightFocus);
            if (saveWarning != null)
            {
                Text(new Rect(142, 602, 896, 40), saveWarning, 15, Gold);
            }
            else
            {
                Paint("scroll", new Rect(468, 603, 244, 39), Fade(Pearl, .8f));
                DrawFooterHints();
            }
        }

        void DrawFooterHints()
        {
            string ok = PadMode ? "A" : "Enter";
            string back = PadMode ? "B" : "Esc";
            string navHint, actHint;
            if (focus == PanelFocus.Roster)
            {
                navHint = "↑↓  选敌       ←→  翻页";
                actHint = $"{ok}  设定挑战       {back}  关闭";
            }
            else if (optionRow == OptionRow.Locks)
            {
                navHint = "←→  选锁       ↓  开始挑战";
                actHint = $"{ok}  开关锁       {back}  返回列表";
            }
            else
            {
                navHint = bindings != Binding.None
                    ? $"↑  调整锁       {(PadMode ? "Y" : "0")}  解除全部"
                    : "↑  调整锁";
                actHint = $"{ok}  开始挑战       {back}  返回列表";
            }
            Text(new Rect(136, 603, 322, 39), navHint, 14, Mist, false, TextAnchor.MiddleRight);
            Text(new Rect(722, 603, 322, 39), actHint, 14, Pearl, false, TextAnchor.MiddleLeft);
        }

        void DrawChoice(float rightFocus)
        {
            const int x = 643, w = 498, cx = x + w / 2;
            bool inOptions = focus == PanelFocus.Options;
            float pulse = .80f + Mathf.Sin(Time.realtimeSinceStartup * 4.2f) * .20f;
            var selected = Duel.All[index];
            var record = medals[index];
            Text(new Rect(x, 124, w, 51), selected.Name, 27, Color.Lerp(Pearl, Bright, rightFocus), true);
            DrawMedal(cx, 225, 74, record);
            for (int k = 0; k < 4; k++)
            {
                float left = 665 + 117 * k;
                bool active = Bound(Locks[k]);
                bool focused = inOptions && optionRow == OptionRow.Locks && lockCursor == k;
                var hit = new Rect(left, 294, 103, 133);
                bool over = Over(hit);
                float lift = focused ? 4f * rightFocus : 0f;
                var card = new Rect(left, 294 - lift, 103, 133);
                if (focused && rightFocus > .01f)
                    Icon("glow", card.center.x, card.center.y, 198, Fade(active ? Gold : Bright, .38f * pulse * rightFocus));
                else if (active || over)
                    Icon("glow", card.center.x, card.center.y, 164, Fade(active ? Gold : Mist, .15f));
                Paint(active ? "bound" : "lock", card, focused || over || active ? Color.white : Fade(Pearl, .83f));
                if (focused && rightFocus > .01f)
                {
                    var frame = new Rect(card.x - 14f, card.y - 18f, card.width + 28f, card.height + 36f);
                    Paint("lock_focus", frame, Fade(Color.white, (.84f + .16f * pulse) * rightFocus));
                }
                Color ink = active || focused ? Bright : over ? Pearl : Mist;
                Icon(Symbols[k], card.center.x, card.y + 42, 44, ink);
                Text(new Rect(left, card.y + 70, 103, 27), Names[k], 18, ink, true);
                string hint = focused
                    ? (PadMode ? (active ? "A  解除" : "A  开启") : (active ? "Enter 解除" : "Enter 开启"))
                    : (PadMode ? PadKeys[k] : (k + 1).ToString());
                Text(new Rect(left, card.y + 94, 103, 23), hint, focused && !PadMode ? 13 : 15, focused ? Gold : ink);
                string detail = k switch
                {
                    0 => "5 面具",
                    1 => "封蓝黄工具",
                    2 => "9 格丝",
                    _ => "针伤 5"
                };
                Text(new Rect(left - 7, 429, 117, 28), detail, 14, active || focused ? Bright : Mist);
                if (Press(hit)) { UseMouse(); ToggleLock(k); }
            }
            var reset = new Rect(cx - 104, 464, 208, 36);
            if (bindings == Binding.None) Text(reset, "原难度", 17, Pearl, true);
            else if (Link(reset, $"{(PadMode ? "Y" : "0")}   解除全部"))
            {
                UseMouse();
                focus = PanelFocus.Options;
                bindings = Binding.None;
            }
            var start = new Rect(cx - 222, 512, 444, 62);
            bool startFocused = inOptions && optionRow == OptionRow.Start;
            bool startOver = Over(start);
            if (startFocused && rightFocus > .01f)
                Paint("glow", new Rect(start.x - 42, start.y - 26, start.width + 84, start.height + 52), Fade(Gold, .30f * pulse * rightFocus));
            else if (startOver)
                Paint("glow", new Rect(start.x - 24, start.y - 16, start.width + 48, start.height + 32), Fade(Gold, .18f));
            Paint("sash", start, startFocused || startOver ? Color.white : Fade(Pearl, inOptions ? .78f : .86f));
            if (startFocused && rightFocus > .01f)
            {
                var frame = new Rect(start.x - 29.6f, start.y - 17.85f, start.width + 59.2f, start.height + 35.7f);
                Paint("sash_focus", frame, Fade(Color.white, (.84f + .16f * pulse) * rightFocus));
            }
            string startText = startFocused || startOver
                ? "开始挑战     " + (PadMode ? "A" : "Enter")
                : "开始挑战";
            Text(start, startText, 22, startFocused || startOver ? Bright : Fade(Pearl, .88f), true);
            if (Press(start)) { UseMouse(); Challenge(); }
            if (1f - rightFocus > .001f)
                Paint("shade", new Rect(629, 102, 529, 496), Fade(Color.white, .48f * (1f - rightFocus)));
        }

    }
}
