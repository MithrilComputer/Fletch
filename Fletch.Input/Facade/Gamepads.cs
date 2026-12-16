using Fletch.Input.Model;

namespace Fletch.Input.Facade
{
    public static class Gamepads
    {
        public static byte MaxControllerCount => Input.InputBackend.MaxControllerCount;

        public static bool AnyGamepadConnected => Input.InputBackend.AnyGamepadConnected;

        public static int NumberOfConnectedGamepads => Input.InputBackend.NumberOfConnectedGamepads;

        public static event Action<int>? OnControllerConnected
        {
            add => Input.InputBackend.OnControllerConnected += value;
            remove => Input.InputBackend.OnControllerConnected -= value;
        }

        public static event Action<int>? OnControllerDisconnected
        {
            add => Input.InputBackend.OnControllerDisconnected += value;
            remove => Input.InputBackend.OnControllerDisconnected -= value;
        }


        public static bool IsGamepadConnected(int slotIndex) => Input.InputBackend.GamepadSlots[slotIndex].IsConnected;

        public static bool IsGamepadConnected() => Input.InputBackend.GamepadSlots[0].IsConnected;


        public static float GetAxis(int slotIndex, ControllerAxisCode axis) => Input.InputBackend.GamepadSlots[slotIndex].GetAxis(axis);

        public static float GetAxis(ControllerAxisCode axis) => Input.InputBackend.GamepadSlots[0].GetAxis(axis);


        public static bool GetButton(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButton(button);

        public static bool GetButton(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButton(button);

        public static bool GetButtonDown(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButtonDown(button);

        public static bool GetButtonDown(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButtonDown(button);

        public static bool GetButtonUp(int slotIndex, GamepadButtonCode button) => Input.InputBackend.GamepadSlots[slotIndex].GetButtonUp(button);

        public static bool GetButtonUp(GamepadButtonCode button) => Input.InputBackend.GamepadSlots[0].GetButtonUp(button);
    }
}
