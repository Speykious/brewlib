using System;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

using Key = OpenTK.Windowing.GraphicsLibraryFramework.Keys;

namespace BrewLib.Input
{
    public class GamepadManager
    {
        private GameWindow window;

        private int gamepadIndex;
        private GamepadState state;
        private bool gamepadIsConnected;
        private KeyboardState? keyboardState;
        private Vector2 thumb;
        private Vector2 thumbAlt;
        private float triggerLeft;
        private float triggerRight;
        private GamepadButton previousPressedButtons;
        private GamepadButton pressedButtons;

        public int PlayerIndex => gamepadIndex;
        public float TriggerLeft => triggerLeft;
        public float TriggerRight => triggerRight;
        public Vector2 Thumb => thumb;
        public Vector2 ThumbAlt => thumbAlt;

        public bool IsDown(GamepadButton button) => (pressedButtons & button) != 0;

        public bool IsPressed(GamepadButton button) =>
            (previousPressedButtons & button) == 0 && (pressedButtons & button) != 0;

        public bool IsReleased(GamepadButton button) =>
            (previousPressedButtons & button) != 0 && (pressedButtons & button) == 0;

        public event EventHandler<GamepadEventArgs> OnConnected;
        public event EventHandler<GamepadButtonEventArgs> OnButtonDown;
        public event EventHandler<GamepadButtonEventArgs> OnButtonUp;

        public float TriggerInnerDeadzone = 0.1f;
        public float TriggerOuterDeadzone = 0.1f;
        public float AxisInnerDeadzone = 0.3f;
        public float AxisOuterDeadzone = 0.1f;

        private const int GLFW_GAMEPAD_BUTTON_A = 0;
        private const int GLFW_GAMEPAD_BUTTON_B = 1;
        private const int GLFW_GAMEPAD_BUTTON_X = 2;
        private const int GLFW_GAMEPAD_BUTTON_Y = 3;
        private const int GLFW_GAMEPAD_BUTTON_LEFT_BUMPER = 4;
        private const int GLFW_GAMEPAD_BUTTON_RIGHT_BUMPER = 5;
        private const int GLFW_GAMEPAD_BUTTON_BACK = 6;
        private const int GLFW_GAMEPAD_BUTTON_START = 7;
        private const int GLFW_GAMEPAD_BUTTON_GUIDE = 8;
        private const int GLFW_GAMEPAD_BUTTON_LEFT_THUMB = 9;
        private const int GLFW_GAMEPAD_BUTTON_RIGHT_THUMB = 10;
        private const int GLFW_GAMEPAD_BUTTON_DPAD_UP = 11;
        private const int GLFW_GAMEPAD_BUTTON_DPAD_RIGHT = 12;
        private const int GLFW_GAMEPAD_BUTTON_DPAD_DOWN = 13;
        private const int GLFW_GAMEPAD_BUTTON_DPAD_LEFT = 14;
        
        private const int GLFW_GAMEPAD_AXIS_LEFT_X = 0;
        private const int GLFW_GAMEPAD_AXIS_LEFT_Y = 1;
        private const int GLFW_GAMEPAD_AXIS_RIGHT_X = 2;
        private const int GLFW_GAMEPAD_AXIS_RIGHT_Y = 3;
        private const int GLFW_GAMEPAD_AXIS_LEFT_TRIGGER = 4;
        private const int GLFW_GAMEPAD_AXIS_RIGHT_TRIGGER = 5;

        private const byte GLFW_GAMEPAD_BUTTON_STATE_RELEASED = 0;
        private const byte GLFW_GAMEPAD_BUTTON_STATE_PRESSED = 1;

        public GamepadManager(GameWindow window, int gamepadIndex)
        {
            this.window = window;
            this.gamepadIndex = gamepadIndex;

            gamepadIsConnected = GLFW.GetGamepadState(gamepadIndex, out state);
        }

        public void Update()
        {
            var wasConnected = gamepadIsConnected;
            previousPressedButtons = pressedButtons;

            gamepadIsConnected = GLFW.GetGamepadState(gamepadIndex, out state);

            keyboardState = gamepadIndex == 0 && !gamepadIsConnected ? window.KeyboardState : (KeyboardState?)null;
            pressedButtons = 0;

            unsafe
            {
                Vector2 thumbStickLeft = new Vector2(state.Axes[GLFW_GAMEPAD_AXIS_LEFT_X], state.Axes[GLFW_GAMEPAD_AXIS_LEFT_Y]);
                Vector2 thumbStickRight = new Vector2(state.Axes[GLFW_GAMEPAD_AXIS_RIGHT_X], state.Axes[GLFW_GAMEPAD_AXIS_RIGHT_Y]);
                float thumbTriggerLeft = state.Axes[GLFW_GAMEPAD_AXIS_LEFT_TRIGGER];
                float thumbTriggerRight = state.Axes[GLFW_GAMEPAD_AXIS_RIGHT_TRIGGER];

                thumb = applyAxisFilters(thumbStickLeft);
                thumbAlt = applyAxisFilters(thumbStickRight);
                triggerLeft = applyTriggerFilters(thumbTriggerLeft);
                triggerRight = applyTriggerFilters(thumbTriggerRight);

                updateAxis(thumb.X, GamepadButton.ThumbLeft, GamepadButton.ThumbRight, Key.A, Key.D);
                updateAxis(thumb.Y, GamepadButton.ThumbDown, GamepadButton.ThumbUp, Key.S, Key.W);
                updateAxis(thumbAlt.X, GamepadButton.ThumbAltLeft, GamepadButton.ThumbAltRight, Key.Left,
                    Key.Right);
                updateAxis(thumbAlt.Y, GamepadButton.ThumbAltDown, GamepadButton.ThumbAltUp, Key.Down, Key.Up);

                fixed (byte* buttonsState = state.Buttons)
                {
                    updateButton(GLFW_GAMEPAD_BUTTON_A, GamepadButton.A, Key.J);
                    updateButton(GLFW_GAMEPAD_BUTTON_B, GamepadButton.B, Key.K);
                    updateButton(GLFW_GAMEPAD_BUTTON_X, GamepadButton.X, Key.U);
                    updateButton(GLFW_GAMEPAD_BUTTON_Y, GamepadButton.Y, Key.I);
                    updateButton(GLFW_GAMEPAD_BUTTON_LEFT_BUMPER, GamepadButton.LeftShoulder, Key.O);
                    updateButton(GLFW_GAMEPAD_BUTTON_RIGHT_BUMPER, GamepadButton.RightShoulder, Key.L);
                    updateTrigger(triggerLeft, GamepadButton.LeftTrigger, Key.P);
                    updateTrigger(triggerRight, GamepadButton.RightTrigger, Key.Semicolon);
                    updateButton(GLFW_GAMEPAD_BUTTON_LEFT_THUMB, GamepadButton.Thumb, Key.Q);
                    updateButton(GLFW_GAMEPAD_BUTTON_RIGHT_THUMB, GamepadButton.ThumbAlt, Key.E);
                    updateButton(GLFW_GAMEPAD_BUTTON_BACK, GamepadButton.Select, Key.Escape);
                    updateButton(GLFW_GAMEPAD_BUTTON_START, GamepadButton.Start, Key.Enter);
                    updateButton(GLFW_GAMEPAD_BUTTON_GUIDE, GamepadButton.Home, Key.Backspace);
                    updateButton(GLFW_GAMEPAD_BUTTON_DPAD_UP, GamepadButton.DPadUp, Key.T);
                    updateButton(GLFW_GAMEPAD_BUTTON_DPAD_RIGHT, GamepadButton.DPadRight, Key.H);
                    updateButton(GLFW_GAMEPAD_BUTTON_DPAD_DOWN, GamepadButton.DPadDown, Key.G);
                    updateButton(GLFW_GAMEPAD_BUTTON_DPAD_LEFT, GamepadButton.DPadLeft, Key.F);

                }
            }

            if (!gamepadIsConnected)
            {
                if (IsDown(GamepadButton.ThumbLeft)) thumb.X -= 1;
                if (IsDown(GamepadButton.ThumbRight)) thumb.X += 1;
                if (IsDown(GamepadButton.ThumbDown)) thumb.Y -= 1;
                if (IsDown(GamepadButton.ThumbUp)) thumb.Y += 1;
                var thumbLeftLength = thumb.Length;
                if (thumbLeftLength > 0) thumb /= thumbLeftLength;

                if (IsDown(GamepadButton.ThumbAltLeft)) thumbAlt.X -= 1;
                if (IsDown(GamepadButton.ThumbAltRight)) thumbAlt.X += 1;
                if (IsDown(GamepadButton.ThumbAltDown)) thumbAlt.Y -= 1;
                if (IsDown(GamepadButton.ThumbAltUp)) thumbAlt.Y += 1;
                var thumbRightLength = thumbAlt.Length;
                if (thumbRightLength > 0) thumbAlt /= thumbRightLength;

                triggerLeft = IsDown(GamepadButton.LeftTrigger) ? 1 : 0;
                triggerRight = IsDown(GamepadButton.RightTrigger) ? 1 : 0;
            }

            if (wasConnected != gamepadIsConnected)
                OnConnected?.Invoke(this, new GamepadEventArgs(this));

            var changedButtons = pressedButtons ^ previousPressedButtons;
            for (var button = 1; button <= (int)changedButtons; button <<= 1)
            {
                if (((int)changedButtons & button) == 0)
                    continue;

                if (((int)pressedButtons & button) != 0)
                    OnButtonDown?.Invoke(this, new GamepadButtonEventArgs(this, (GamepadButton)button));
                else OnButtonUp?.Invoke(this, new GamepadButtonEventArgs(this, (GamepadButton)button));
            }
        }

        private void updateButton(byte buttonState, GamepadButton button, Key key)
        {
            if (buttonState == GLFW_GAMEPAD_BUTTON_STATE_PRESSED || isKeyDown(key)) pressedButtons |= button;
        }

        private void updateTrigger(float triggerState, GamepadButton button, Key key)
        {
            if (triggerState > 0.5f || isKeyDown(key)) pressedButtons |= button;
        }

        private void updateAxis(float axisState, GamepadButton negativeButton, GamepadButton positiveButton,
            Key negativeKey, Key positiveKey)
        {
            if (axisState > 0.5f || isKeyDown(positiveKey)) pressedButtons |= positiveButton;
            if (axisState < -0.5f || isKeyDown(negativeKey)) pressedButtons |= negativeButton;
        }

        private float applyTriggerFilters(float value)
        {
            if (value < TriggerInnerDeadzone) return 0;
            var range = 1f - TriggerOuterDeadzone - TriggerInnerDeadzone;
            var normalizedValue = Math.Min(1f, (value - TriggerInnerDeadzone) / range);
            return normalizedValue / value;
        }

        private Vector2 applyAxisFilters(Vector2 value)
        {
            var length = value.Length;
            if (length < AxisInnerDeadzone) return Vector2.Zero;
            var range = 1.0f - AxisOuterDeadzone - AxisInnerDeadzone;
            var normalizedLength = Math.Min(1f, (length - AxisInnerDeadzone) / range);
            var scale = normalizedLength / length;
            return value * scale;
        }

        private bool isKeyDown(Keys key)
            => keyboardState?.IsKeyDown(key) ?? false;
    }

    public class GamepadEventArgs : EventArgs
    {
        public GamepadManager Manager { get; private set; }

        public GamepadEventArgs(GamepadManager manager)
        {
            Manager = manager;
        }
    }

    public class GamepadButtonEventArgs : GamepadEventArgs
    {
        public GamepadButton Button { get; private set; }

        public GamepadButtonEventArgs(GamepadManager manager, GamepadButton button) : base(manager)
        {
            Button = button;
        }

        public override string ToString() => Button.ToString();
    }

    [Flags]
    public enum GamepadButton
    {
        None = 0,
        DPadLeft = 1 << 0,
        DPadUp = 1 << 1,
        DPadRight = 1 << 2,
        DPadDown = 1 << 3,
        ThumbLeft = 1 << 4,
        ThumbUp = 1 << 5,
        ThumbRight = 1 << 6,
        ThumbDown = 1 << 7,
        ThumbAltLeft = 1 << 8,
        ThumbAltUp = 1 << 9,
        ThumbAltRight = 1 << 10,
        ThumbAltDown = 1 << 11,
        A = 1 << 12,
        B = 1 << 13,
        X = 1 << 14,
        Y = 1 << 15,
        LeftShoulder = 1 << 16,
        RightShoulder = 1 << 17,
        LeftTrigger = 1 << 18,
        RightTrigger = 1 << 19,
        Thumb = 1 << 20,
        ThumbAlt = 1 << 21,
        Start = 1 << 22,
        Select = 1 << 23,
        Home = 1 << 24,
    }
}