using GlobalEnums;
using Binding = BossSequenceController.ChallengeBindings;
using InControl;
using UnityEngine;

namespace BellheartArena
{
    internal sealed partial class Arena
    {
        bool menu, prompt, closeRequested;
        enum PanelFocus { Roster, Options }
        enum OptionRow { Locks, Start }
        PanelFocus focus;
        OptionRow optionRow;
        int lockCursor;
        float optionsBlend;
        int heldX, heldY;
        float repeatAt;
        bool? padOverride;
        bool mouseHover;
        Vector3 lastMouse;
        PlayMakerFSM bench;
        bool seatedMenu;
        float seatRequestUntil;
        Duel leavingBenchFor;
        string guidance;
        int index;
        const int Rows = 9;
        float previousTime;
        bool pauseAllowed, oldCursor;
        CursorLockMode oldLock;
        static InputDevice Pad => GM.inputHandler.gameController ?? InputDevice.Null;
        static bool PadMode => self && self.menu && self.padOverride.HasValue
            ? self.padOverride.Value
            : GM.inputHandler.lastActiveController == BindingSourceType.DeviceBindingSource;
        static bool PadTogglePressed =>
            Pad.LeftStickButton.IsPressed && Pad.RightStickButton.IsPressed &&
            (Pad.LeftStickButton.WasPressed || Pad.RightStickButton.WasPressed);
        static bool TogglePressed => Input.GetKeyDown(KeyCode.F8) || PadTogglePressed;

        // 原版每帧会锁定鼠标。在试炼菜单内保持鼠标自由，退出时恢复原状态。
        static bool HallClosed() => !self || !self.menu;

        void UsePad()
        {
            padOverride = true;
            mouseHover = false;
            lastMouse = Input.mousePosition;
        }
        void UseKeyboard()
        {
            padOverride = false;
            mouseHover = false;
            lastMouse = Input.mousePosition;
        }
        void UseMouse()
        {
            padOverride = false;
            mouseHover = true;
            lastMouse = Input.mousePosition;
        }
        void EnterOptions()
        {
            focus = PanelFocus.Options;
            optionRow = OptionRow.Locks;
            lockCursor = 0;
            repeatAt = Time.realtimeSinceStartup + .34f;
        }
        void ToggleLock(int k)
        {
            focus = PanelFocus.Options;
            optionRow = OptionRow.Locks;
            lockCursor = k;
            bindings ^= Locks[k];
        }

        void LateUpdate()
        {
            // 开场即受致命伤时，原版会在黑幕上方补播迟到的首领标题。
            if (hiddenHero && AreaTitle.Instance is AreaTitle title && title && title.gameObject.activeSelf)
                title.gameObject.SetActive(false);
            // 在恢复暂停键前让原版处理完本帧的 Esc。
            if (closeRequested) CloseMenu();
        }

        void MenuDirection(InputDevice pad, out int moveX, out int moveY)
        {
            bool keyUp = Input.GetKey(KeyCode.UpArrow), keyDown = Input.GetKey(KeyCode.DownArrow);
            bool keyLeft = Input.GetKey(KeyCode.LeftArrow), keyRight = Input.GetKey(KeyCode.RightArrow);
            bool dUp = pad.DPadUp.IsPressed, dDown = pad.DPadDown.IsPressed;
            bool dLeft = pad.DPadLeft.IsPressed, dRight = pad.DPadRight.IsPressed;
            bool sUp = pad.LeftStickUp.IsPressed, sDown = pad.LeftStickDown.IsPressed;
            bool sLeft = pad.LeftStickLeft.IsPressed, sRight = pad.LeftStickRight.IsPressed;
            // 左摇杆仅取主轴，避免左右选锁时略微偏下误跳到「开始挑战」。
            if (sUp || sDown || sLeft || sRight)
            {
                float sv = Mathf.Max(pad.LeftStickUp.Value, pad.LeftStickDown.Value);
                float sh = Mathf.Max(pad.LeftStickLeft.Value, pad.LeftStickRight.Value);
                if (sv >= sh) sLeft = sRight = false;
                else sUp = sDown = false;
            }
            if (dUp || dDown || dLeft || dRight || sUp || sDown || sLeft || sRight) UsePad();
            else if (keyUp || keyDown || keyLeft || keyRight) UseKeyboard();

            int rawX = (keyRight || dRight || sRight ? 1 : 0) - (keyLeft || dLeft || sLeft ? 1 : 0);
            int rawY = (keyDown || dDown || sDown ? 1 : 0) - (keyUp || dUp || sUp ? 1 : 0);
            moveX = moveY = 0;
            if (rawX == 0 && rawY == 0)
            {
                heldX = heldY = 0;
                return;
            }
            if (rawX != 0 && rawY != 0)
            {
                bool freshX = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) ||
                    pad.DPadLeft.WasPressed || pad.DPadRight.WasPressed ||
                    (sLeft && pad.LeftStickLeft.WasPressed) || (sRight && pad.LeftStickRight.WasPressed);
                bool freshY = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                    pad.DPadUp.WasPressed || pad.DPadDown.WasPressed ||
                    (sUp && pad.LeftStickUp.WasPressed) || (sDown && pad.LeftStickDown.WasPressed);
                if (freshY && !freshX) rawX = 0;
                else if (freshX && !freshY) rawY = 0;
                else if (heldY != 0) rawX = 0;
                else rawY = 0;
            }
            float now = Time.realtimeSinceStartup;
            if (rawX != heldX || rawY != heldY)
            {
                heldX = rawX;
                heldY = rawY;
                moveX = rawX;
                moveY = rawY;
                repeatAt = now + .34f;
            }
            else if (now >= repeatAt)
            {
                moveX = rawX;
                moveY = rawY;
                repeatAt = now + .11f;
            }
        }

        void MenuInput(bool toggle)
        {
            float target = focus == PanelFocus.Options ? 1f : 0f;
            optionsBlend = Mathf.MoveTowards(optionsBlend, target, Time.unscaledDeltaTime * 7f);
            if ((Input.mousePosition - lastMouse).sqrMagnitude > 16f)
            {
                lastMouse = Input.mousePosition;
                mouseHover = true;
            }
            var pad = Pad;
            if (toggle || TogglePressed)
            {
                closeRequested = true;
                return;
            }
            bool padCancel = pad.Action2.WasPressed;
            bool keyCancel = Input.GetKeyDown(KeyCode.Escape);
            if (padCancel || keyCancel)
            {
                if (padCancel) UsePad(); else UseKeyboard();
                if (focus == PanelFocus.Options)
                {
                    focus = PanelFocus.Roster;
                    repeatAt = Time.realtimeSinceStartup + .34f;
                }
                else closeRequested = true;
                return;
            }
            bool padConfirm = pad.Action1.WasPressed;
            bool keyConfirm = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space);
            if (padConfirm || keyConfirm)
            {
                if (padConfirm) UsePad(); else UseKeyboard();
                if (focus == PanelFocus.Roster) EnterOptions();
                else if (optionRow == OptionRow.Locks) bindings ^= Locks[lockCursor];
                else Challenge();
                return;
            }
            if (Input.mouseScrollDelta.y > 0) { UseMouse(); focus = PanelFocus.Roster; Page(-1); }
            else if (Input.mouseScrollDelta.y < 0) { UseMouse(); focus = PanelFocus.Roster; Page(1); }

            MenuDirection(pad, out int moveX, out int moveY);
            if (focus == PanelFocus.Roster)
            {
                if (moveY != 0) Select(index + moveY);
                if (moveX != 0) Page(moveX);
                return;
            }

            if (optionRow == OptionRow.Locks)
            {
                if (moveX != 0) lockCursor = (lockCursor + moveX + Locks.Length) % Locks.Length;
                if (moveY > 0) optionRow = OptionRow.Start;
            }
            else if (moveY < 0)
            {
                optionRow = OptionRow.Locks;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) { UseKeyboard(); ToggleLock(0); }
            if (Input.GetKeyDown(KeyCode.Alpha2)) { UseKeyboard(); ToggleLock(1); }
            if (Input.GetKeyDown(KeyCode.Alpha3)) { UseKeyboard(); ToggleLock(2); }
            if (Input.GetKeyDown(KeyCode.Alpha4)) { UseKeyboard(); ToggleLock(3); }
            if (Input.GetKeyDown(KeyCode.Alpha0)) { UseKeyboard(); bindings = Binding.None; }
            if (pad.LeftBumper.WasPressed) { UsePad(); ToggleLock(0); }
            if (pad.LeftTrigger.WasPressed) { UsePad(); ToggleLock(1); }
            if (pad.RightTrigger.WasPressed) { UsePad(); ToggleLock(2); }
            if (pad.RightBumper.WasPressed) { UsePad(); ToggleLock(3); }
            if (pad.Action4.WasPressed) { UsePad(); bindings = Binding.None; }
        }

        void TownInput(bool toggle = false)
        {
            if (veil > 0) veil = Mathf.Clamp01(1 - (Time.realtimeSinceStartup - revealAt) / .55f);
            prompt = false;
            guidance = null;
            if (menu)
            {
                MenuInput(toggle);
                return;
            }
            if (GM.IsInSceneTransition || GM.GetSceneNameString() != Home || GM.GameState != GameState.PLAYING ||
                GM.isPaused || GM.playerData.isInventoryOpen || Time.timeScale <= 0)
            {
                leavingBenchFor = null;
                seatRequestUntil = 0;
                return;
            }
            var p = GM.playerData;
            if (leavingBenchFor != null)
            {
                // 起身时原版还会处理存档和控制权。等人物真正落地后再快照。
                if (Time.realtimeSinceStartup >= seatRequestUntil || !bench) leavingBenchFor = null;
                else if (!p.atBench && !p.disablePause && Hero.CanInteract() && !Busy)
                {
                    var target = leavingBenchFor;
                    leavingBenchFor = null;
                    seatRequestUntil = 0;
                    Begin(target);
                }
                return;
            }
            if (!p.atBench && (p.disablePause || !Hero.CanInteract())) return;
            var pos = Hero.transform.position;
            if (Mathf.Abs(pos.x - 68.91f) >= 6 || Mathf.Abs(pos.y - 7.8f) >= 3)
            {
                if (Time.realtimeSinceStartup < welcomeUntil) guidance = "余响已唤醒　·　向右前往长椅旁";
                return;
            }
            if (!Unlocked(GM.sceneData))
            {
                guidance = "向左前往愿望板　·　接受「余响之约」";
                return;
            }
            toggle |= TogglePressed;
            if (p.atBench)
            {
                if (!bench) bench = GameObject.Find("RestBench")?.LocateMyFSM("Bench Control");
                // 刚坐下时输入一次也有效，等存档和坐下动画结束再打开。
                if (toggle) seatRequestUntil = Time.realtimeSinceStartup + 5f;
                if (!bench || bench.ActiveStateName != "Resting" || p.disablePause) return;
                toggle |= Time.realtimeSinceStartup < seatRequestUntil;
            }
            else seatRequestUntil = 0;
            prompt = !Busy;
            if (prompt && toggle) OpenMenu();
        }
        void OpenMenu(bool retry = false)
        {
            if (menu || !Unlocked(GM.sceneData)) return;
            seatedMenu = GM.playerData.atBench;
            if (seatedMenu && (!bench || bench.ActiveStateName != "Resting")) return;
            PrepareMenu();
            seatRequestUntil = 0;
            welcomeUntil = 0;
            guidance = null;
            menu = true;
            prompt = false;
            focus = retry ? PanelFocus.Options : PanelFocus.Roster;
            optionRow = retry ? OptionRow.Start : OptionRow.Locks;
            if (!retry) lockCursor = 0;
            optionsBlend = retry ? 1f : 0f;
            heldX = heldY = 0;
            repeatAt = 0;
            padOverride = PadTogglePressed ? true : Input.GetKeyDown(KeyCode.F8) ? false : (bool?)null;
            lastMouse = Input.mousePosition;
            mouseHover = !PadMode;
            pauseAllowed = GM.inputHandler.PauseAllowed;
            GM.inputHandler.PreventPause();
            // 休息中的方向键、跳跃等本来会让角色起身。用长椅自身的让出控制事件暂停监听。
            if (seatedMenu) bench.SendEvent("BENCH RELINQUISH CONTROL");
            else Hero.RelinquishControl();
            previousTime = Time.timeScale;
            GM.SetTimeScale(0);
            oldCursor = Cursor.visible;
            oldLock = Cursor.lockState;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        void CloseMenu()
        {
            if (!menu) return;
            closeRequested = menu = false;
            heldX = heldY = 0;
            repeatAt = 0;
            padOverride = null;
            Cursor.lockState = oldLock;
            Cursor.visible = oldCursor;
            GM.SetTimeScale(previousTime);
            if (pauseAllowed) GM.inputHandler.AllowPause();
            if (seatedMenu)
            {
                if (bench) bench.SendEvent("BENCH REGAIN CONTROL");
                seatedMenu = false;
            }
            else if (Hero) Hero.RegainControl();
        }
        void Challenge()
        {
            if (!menu || Busy) return;
            bool seated = seatedMenu;
            CloseMenu();
            if (!seated) Begin(Duel.All[index]);
            else if (bench)
            {
                leavingBenchFor = Duel.All[index];
                seatRequestUntil = Time.realtimeSinceStartup + 6f;
                bench.SendEvent("GET UP");
            }
        }
        void Select(int i) => index = (i + Duel.All.Length) % Duel.All.Length;
        void Page(int step)
        {
            int pages = (Duel.All.Length + Rows - 1) / Rows;
            index = ((index / Rows + step + pages) % pages) * Rows;
        }
    }
}
