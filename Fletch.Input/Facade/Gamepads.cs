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
        public static bool AnyConnected => InputService.InputBackend.AnyGamepadConnected;

        /// <summary>
        /// Number of currently connected Gamepad.
        /// </summary>
        public static int NumberOfConnected => InputService.InputBackend.NumberOfConnectedGamepads;

        /// <summary>
        /// Event fired when a Gamepad is connected.
        /// </summary>
        public static event Action<int>? OnConnected
        {
            add => InputService.InputBackend.OnGamepadConnected += value;
            remove => InputService.InputBackend.OnGamepadConnected -= value;
        }

        /// <summary>
        /// Event fired when a Gamepad is disconnected.
        /// </summary>
        public static event Action<int>? OnDisconnected
        {
            add => InputService.InputBackend.OnGamepadDisconnected += value;
            remove => InputService.InputBackend.OnGamepadDisconnected -= value;
        }

        /// <summary>
        /// Checks if a given Gamepad is currently connected.
        /// </summary>
        public static bool IsConnected(int slotIndex) => InputService.InputBackend.GamepadSlots[slotIndex].IsConnected;

        /// <summary>
        /// Checks if the primary Gamepad is currently connected.
        /// </summary>
        public static bool IsConnected() => InputService.InputBackend.GamepadSlots[0].IsConnected;

        /// <summary>
        /// Gets the current state of a specified axis on a given Gamepad.
        /// </summary>
        public static float GetAxis(int slotIndex, GamepadAxisCode axis) => InputService.InputBackend.GamepadSlots[slotIndex].GetAxis(axis);

        /// <summary>
        /// Gets the current state a specified axis on the primary Gamepad.
        /// </summary>
        public static float GetAxis(GamepadAxisCode axis) => InputService.InputBackend.GamepadSlots[0].GetAxis(axis);

        /// <summary>
        /// Gets the current state of a specified button on a given Gamepad.
        /// </summary>
        public static bool GetButton(int slotIndex, GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[slotIndex].GetButton(button);

        /// <summary>
        /// Gets the current state of a specified button on the primary Gamepad.
        /// </summary>
        public static bool GetButton(GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[0].GetButton(button);

        /// <summary>
        /// Gets whether a specified button was pressed this frame on a given Gamepad.
        /// </summary>
        public static bool GetButtonDown(int slotIndex, GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[slotIndex].GetButtonDown(button);

        /// <summary>
        /// Gets whether a specified button was pressed this frame on the primary Gamepad.
        /// </summary>
        public static bool GetButtonDown(GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[0].GetButtonDown(button);

        /// <summary>
        /// Gets whether a specified button was released this frame on a given Gamepad.
        /// </summary>
        public static bool GetButtonUp(int slotIndex, GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[slotIndex].GetButtonUp(button);

        /// <summary>
        /// Gets whether a specified button was released this frame on the primary Gamepad.
        /// </summary>
        public static bool GetButtonUp(GamepadButtonCode button) => InputService.InputBackend.GamepadSlots[0].GetButtonUp(button);
    }
}
