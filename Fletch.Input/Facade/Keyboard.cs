using Fletch.Input.Model;

namespace Fletch.Input.Facade
{
    /// <summary>
    /// Provides access to Keyboard related input.
    /// </summary>
    public static class Keyboard
    {
        /// <summary>
        /// Gets the current state of the specified key.
        /// </summary>
        public static bool GetKey(KeyCode key) => InputService.InputBackend.KeyboardDevice.GetKey(key);

        /// <summary>
        /// Gets whether the specified key was pressed this frame.
        /// </summary>
        public static bool GetKeyDown(KeyCode key) => InputService.InputBackend.KeyboardDevice.GetKeyDown(key);

        /// <summary>
        /// Gets whether the specified key was released this frame.
        /// </summary>
        public static bool GetKeyUp(KeyCode key) => InputService.InputBackend.KeyboardDevice.GetKeyUp(key);
    }
}
