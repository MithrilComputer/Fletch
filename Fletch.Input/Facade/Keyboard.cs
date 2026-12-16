using Fletch.Input.Abstractions.Backends;
using Fletch.Input.Model;

namespace Fletch.Input.Facade
{
    public static class Keyboard
    {
        public static bool GetKey(KeyCode key) => Input.InputBackend.KeyboardDevice.GetKey(key);

        public static bool GetKeyDown(KeyCode key) => Input.InputBackend.KeyboardDevice.GetKeyDown(key);

        public static bool GetKeyUp(KeyCode key) => Input.InputBackend.KeyboardDevice.GetKeyUp(key);
    }
}
