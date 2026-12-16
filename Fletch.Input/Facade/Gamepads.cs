using Fletch.Input.Model;

namespace Fletch.Input.Facade
{
    /// <summary>
    /// Provides access to the Gamepads and their related input.
    /// </summary>
    public static class Gamepads
    {
        /// <summary>
        /// True if at least one Gamepad is currently connected.
        /// </summary>
        public static bool AnyGamepadConnected => Input.InputBackend.AnyGamepadConnected;

        /// <summary>
        /// Number of currently connected Gamepad.
        /// </summary>
        public static int NumberOfConnectedGamepads => Input.InputBackend.NumberOfConnectedGamepads;

        /// <summary>
        /// Event fired when a Gamepad is connected.
        /// </summary>
        public static event Action<int>? OnGamepadConnected
        {
            add => Input.InputBackend.OnGamepadConnected += value;
            remove => Input.InputBackend.OnGamepadConnected -= value;
        }

        /// <summary>
        /// Event fired when a Gamepad is disconnected.
        /// </summary>
        public static event Action<int>? OnGamepadDisconnected
        {
            add => Input.InputBackend.OnGamepadDisconnected += value;
            remove => Input.InputBackend.OnGamepadDisconnected -= value;
        }

        /// <summary>
        /// Checks if a given Gamepad is currently connected.
        /// </summary>
        public static bool IsGamepadConnected(int slotIndex) => Input.InputBackend.GamepadSlots[slotIndex].IsConnected;

        /// <summary>
        /// Checks if the primary Gamepad is currently connected.
        /// </summary>
        public static bool IsGamepadConnected() => Input.InputBackend.GamepadSlots[0].IsConnected;

        /// <summary>
        /// Gets the current state of a specified axis on a given Gamepad.
        /// </summary>
        public static float GetAxis(int slotIndex, GamepadAxisCode axis) => Input.InputBackend.GamepadSlots[slotIndex].GetAxis(axis);

        /// <summary>
        /// Gets the current state a specified axis on the primary Gamepad.
        /// </summary>
        public static float GetAxis(GamepadAxisCode axis) => Input.InputBackend.GamepadSlots[0].GetAxis(axis);

        /// <summary>
        /// Gets the current state of a specified button on a given Gamepad.
        /// </summary>
        public static bool GetButton(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButton(button);

        /// <summary>
        /// Gets the current state of a specified button on the primary Gamepad.
        /// </summary>
        public static bool GetButton(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButton(button);

        /// <summary>
        /// Gets whether a specified button was pressed this frame on a given Gamepad.
        /// </summary>
        public static bool GetButtonDown(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButtonDown(button);

        /// <summary>
        /// Gets whether a specified button was pressed this frame on the primary Gamepad.
        /// </summary>
        public static bool GetButtonDown(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButtonDown(button);

        /// <summary>
        /// Gets whether a specified button was released this frame on a given Gamepad.
        /// </summary>
        public static bool GetButtonUp(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButtonUp(button);

        /// <summary>
        /// Gets whether a specified button was released this frame on the primary Gamepad.
        /// </summary>
        public static bool GetButtonUp(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButtonUp(button);
    }
}
