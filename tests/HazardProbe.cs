using System;
using System.Collections;
using System.Linq;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;
using InControl;

namespace BellheartArena
{
    internal sealed partial class Arena
    {
        static bool jumpHeld;
        static bool FeedJump(PlayerAction __instance, ulong __0, float __1)
        {
            if (!jumpHeld || __instance != GM.inputHandler.inputActions.Jump) return true;
            __instance.CommitWithState(true, __0, __1);
            return false;
        }
        IEnumerator TestHazards(int i)
        {
            if (i == 45)
            {
                yield return Simulate(Duel.All[i], i);
                yield break;
            }
            yield return new WaitForSecondsRealtime(1.2f);
            if (i == 1 || i == 32)
            {
                if (i == 1) new Harmony(Id).Patch(AccessTools.Method(typeof(PlayerAction), "Update"),
                    prefix: new HarmonyMethod(typeof(Arena), nameof(FeedJump)));
                var body = Hero.GetComponent<Rigidbody2D>();
                float floor = Hero.transform.position.y;
                float initial = body.gravityScale;
                // 模拟转场中断后物理状态未复原。正常场次作为对照。
                if (i == 32) body.bodyType = RigidbodyType2D.Kinematic;
                jumpHeld = true;
                yield return new WaitForSecondsRealtime(.2f);
                jumpHeld = false;
                float height = Hero.transform.position.y - floor;
                float gravity = body.gravityScale;
                Hero.TakeDamage(Hero.gameObject, CollisionSide.left, 1, HazardType.ENEMY, DamagePropertyFlags.None, false);
                yield return new WaitForSecondsRealtime(2);
                Report($"jump #{i} gravity={initial}/{gravity}/{body.gravityScale} height={height} landed={Hero.cState.onGround} pos={Hero.transform.position} hits={hits} input={Hero.CanInput()} body={body.bodyType}");
                if (height < 1 || gravity <= 0 || !Hero.cState.onGround || !Hero.CanInput() || hits == 0)
                    Report($"trial #{i} jump");
                if (i == 32) body.bodyType = RigidbodyType2D.Dynamic;
                yield break;
            }
            // 用原场景的破裂事件使脚下平台消失，直接调用 TakeDamage 无法覆盖这个问题。
            var tiles = FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None)
                .Where(c => c.name.StartsWith("Song Golem Floor") && c.FsmName == "Control").ToArray();
            var p = GM.playerData;
            for (int n = 1; n <= 2; n++)
            {
                var start = p.hazardRespawnLocation;
                int hp = p.health;
                float until = Time.realtimeSinceStartup + 9;
                while (p.health == hp && Time.realtimeSinceStartup < until && result == null)
                {
                    foreach (var c in tiles) if (c) c.SendEvent("PLAT BREAK");
                    yield return new WaitForSecondsRealtime(.3f);
                }
                bool lava = Hero.cState.hazardDeath;
                while (Time.realtimeSinceStartup < until && result == null &&
                    (Hero.cState.hazardDeath || Hero.cState.hazardRespawning || Hero.DoingHazardRespawn ||
                    !Hero.CanInput() || !Hero.cState.onGround || State(GM.screenFader_fsm) == "Hazard Fade")) yield return null;
                Report($"lava #{i} fall={n} death={lava} hp={hp}->{p.health} marker={start} pos={Hero.transform.position} grounded={Hero.cState.onGround} input={Hero.CanInput()} fader={State(GM.screenFader_fsm)}");
                if (!lava || p.health != hp - 2 || !Hero.CanInput() || !Hero.cState.onGround ||
                    Hero.transform.position.y < 6 || State(GM.screenFader_fsm) == "Hazard Fade")
                {
                    Report($"trial #{i} lava {n}");
                    yield break;
                }
            }
        }
    }
}
