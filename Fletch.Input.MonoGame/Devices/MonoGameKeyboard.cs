using Fletch.Input.Abstractions.InputDevices;
using Fletch.Input.Model;
using Microsoft.Xna.Framework.Input;

namespace Fletch.Input.MonoGame.Devices
{
    internal class MonoGameKeyboard : IKeyboard
    {
        private KeyboardState currentKeyboardState;
        private KeyboardState previousKeyboardState;

        public MonoGameKeyboard(KeyboardState initialState)
        {
            currentKeyboardState = initialState;
            previousKeyboardState = initialState;
        }

        /// <inheritdoc/>
        public void UpdateKeyboardState(KeyboardState state)
        {
            previousKeyboardState = currentKeyboardState;

            currentKeyboardState = state;
        }

        /// <inheritdoc/>
        public bool GetKey(KeyCode keyCode)
        {
            return currentKeyboardState.IsKeyDown(ConvertKeycodeToKeys(keyCode));
        }

        /// <inheritdoc/>
        public bool GetKeyDown(KeyCode keyCode)
        {
            Keys key = ConvertKeycodeToKeys(keyCode);

            return currentKeyboardState.IsKeyDown(key)
                && previousKeyboardState.IsKeyUp(key);
        }

        /// <inheritdoc/>
        public bool GetKeyUp(KeyCode keyCode)
        {
            Keys key = ConvertKeycodeToKeys(keyCode);

            return currentKeyboardState.IsKeyUp(key)
                && previousKeyboardState.IsKeyDown(key);
        }

        private static Keys ConvertKeycodeToKeys(KeyCode keyCode)
        {
            return (Keys)keyCode;
        }
    }
}
