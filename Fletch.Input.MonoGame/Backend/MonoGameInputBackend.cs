using Fletch.Core.Math.Geometry;
using Fletch.Input.Abstractions.Backends;
using Fletch.Input.Abstractions.InputDevices;
using Fletch.Input.MonoGame.Devices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Fletch.Input.MonoGame.Backend
{
    internal class MonoGameInputBackend : IInputBackend, IDisposable
    {
        /// <inheritdoc/>
        public IKeyboard KeyboardDevice => keyboardDevice;

        /// <inheritdoc/>
        public IMouse MouseDevice => mouseDevice;

        /// <inheritdoc/>
        public ReadOnlySpan<IGamepad> GamepadSlots => gamepadDevices;

        /// <inheritdoc/>
        public byte MaxControllerCount { get; } = 4;

        /// <inheritdoc/>
        public bool AnyGamepadConnected { get; private set; }

        /// <inheritdoc/>
        public int NumberOfConnectedGamepads { get; private set; }

        /// <inheritdoc/>
        public event Action<int>? OnGamepadDisconnected;

        /// <inheritdoc/>
        public event Action<int>? OnGamepadConnected;

        private readonly MonoGameKeyboard keyboardDevice;
        private readonly MonoGameMouse mouseDevice;
        private readonly MonoGameGamepad[] gamepadDevices;

        private EventHandler<EventArgs>? windowResizeHandler;

        private readonly Game game;

        public MonoGameInputBackend(Game game)
        {
            this.game = game;

            keyboardDevice = new MonoGameKeyboard(Keyboard.GetState());

            Vector2Int windowSize = new Vector2Int(game.Window.ClientBounds.Width, game.Window.ClientBounds.Height);

            mouseDevice = new MonoGameMouse(Mouse.GetState(), windowSize);

            windowResizeHandler = (_, _) => mouseDevice.OnWindowResize(windowSize);
            game.Window.ClientSizeChanged += windowResizeHandler;

            gamepadDevices = new MonoGameGamepad[4];

            for (int gamepadSlot = 0; gamepadSlot < gamepadDevices.Length; gamepadSlot++)
            {
                GamePadState gamepadInitialState = GamePad.GetState(gamepadSlot);

                gamepadDevices[gamepadSlot] = new MonoGameGamepad(gamepadInitialState, gamepadSlot);

                if (gamepadInitialState.IsConnected)
                {
                    OnGamepadConnected?.Invoke(gamepadSlot);
                }
            }
        }

        /// <inheritdoc/>
        public void UpdateBackend()
        {
            keyboardDevice.UpdateKeyboardState(Keyboard.GetState());
            mouseDevice.UpdateMouseState(Mouse.GetState());

            int connectedGamepadsCount = 0;

            AnyGamepadConnected = false;

            for (int gamepadSlot = 0; gamepadSlot < gamepadDevices.Length; gamepadSlot++)
            {
                GamePadState newState = GamePad.GetState(gamepadSlot);

                if (newState.IsConnected && !gamepadDevices[gamepadSlot].IsConnected)
                {
                    OnGamepadConnected?.Invoke(gamepadSlot);
                }
                else if (!newState.IsConnected && gamepadDevices[gamepadSlot].IsConnected)
                {
                    OnGamepadDisconnected?.Invoke(gamepadSlot);
                }

                gamepadDevices[gamepadSlot].UpdateGamepadState(newState);

                if (newState.IsConnected)
                {
                    AnyGamepadConnected = true;
                    connectedGamepadsCount++;
                }
            }

            NumberOfConnectedGamepads = connectedGamepadsCount;
        }

        public void Dispose()
        {
            game.Window.ClientSizeChanged -= windowResizeHandler;
            windowResizeHandler = null;
        }
    }
}
