using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using TeamCherry.Localization;
using Lang = TeamCherry.Localization.Language;

namespace BellheartArena
{
    internal sealed partial class Arena
    {
        readonly HashSet<string> labelErrors = new HashSet<string>();
        void CheckLabel(string value, Rect box, GUIStyle style)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            string error = null;
            if (value.Contains("!!") || value.Contains("<") || value.Contains("\n")) error = "key";
            else if (!style.font || value.Any(c => !char.IsWhiteSpace(c) && !style.font.HasCharacter(c))) error = "glyph";
            else if (style.CalcSize(new GUIContent(value)).x > box.width + 1) error = "width";
            if (error != null && labelErrors.Add(Words.Code + error + value))
                Report($"locale error {Words.Code} {error} {value}");
        }

        IEnumerator CheckLocales()
        {
            deadline = Time.realtimeSinceStartup + 105;
            // 本机的外部文本插件会在切换英语时把语言字典写入枚举字段。只在本次隔离测试中跳过该回调。
            var switcher = AccessTools.Method(typeof(Lang), "DoSwitch");
            var patches = Harmony.GetPatchInfo(switcher);
            if (patches != null)
                foreach (var patch in patches.Postfixes)
                    if (patch.PatchMethod.DeclaringType?.FullName == "SilkSongTextModder.TextModderPlugin+Patch_Language_DoSwitch")
                        new Harmony(Id).Unpatch(switcher, patch.PatchMethod);
            var npc = FindObjectsByType<QuestBoardInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Single(b => b.gameObject.scene.name == Home);
            var board = (QuestItemBoard)HarmonyLib.AccessTools.Field(typeof(QuestBoardInteractable), "questBoard").GetValue(npc);
            var originalLanguage = Words.Code;
            var languages = Lang.GetLanguages();
            var key = recordKey;
            try
            {
                foreach (var language in languages)
                {
                    Lang.SwitchLanguage(language);
                    yield return null;
                    GM.sceneData.PersistentBools.SetValue(new PersistentItemData<bool> { SceneName = Home, ID = WishKey, Value = false });
                    var offers = board.Quests.OfType<TrialWish>().ToArray();
                    if (offers.Length != 1 || offers[0].DisplayName != Words.Wish)
                        Report($"locale error {language} wish {offers.Length} {wish?.DisplayName}");
                    Unlock(GM.sceneData);
                    OpenMenu();
                    if (!menu || Words.Code.ToString() != language || (key != null && recordKey != key))
                        Report($"locale error {language} menu {menu} {recordKey}");
                    key = recordKey;
                    for (int i = 0; i < Duel.All.Length; i += Rows)
                    {
                        index = i;
                        bindings = i == 0 ? 0 : AllLocks;
                        yield return new WaitForSecondsRealtime(.15f);
                        if (i == 0) ScreenCapture.CaptureScreenshot(Application.consoleLogPath + "-" + language + ".png");
                    }
                    Report($"locale ok {language} {type?.font?.name} {heading?.font?.name} {Duel.All[45].Name} {crestTitle} {Words.Wish}");
                    CloseMenu();
                    yield return null;
                }
            }
            finally { Lang.SwitchLanguage(originalLanguage); }
            // Leave the bench interaction before Unity tears down the game manager.
            Hero.transform.position += Vector3.right * 4;
            yield return new WaitForSecondsRealtime(1f);
            Report("DONE");
            Application.Quit();
        }
    }
}
