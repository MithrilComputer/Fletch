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
        private readonly MonoGameKeyboard keyboardDevice;
        private readonly MonoGameMouse mouseDevice;
        private readonly MonoGameGamepad[] gamepadDevices;

        /// <summary>
        /// The keyboard input device.
        /// </summary>
        public IKeyboard KeyboardDevice => keyboardDevice;

        /// <summary>
        /// The mouse input device.
        /// </summary>
        public IMouse MouseDevice => mouseDevice;

        /// <summary>
        /// All Gamepad slots.
        /// </summary>
        public ReadOnlySpan<IGamepad> GamepadSlots => gamepadDevices;

        /// <summary>
        /// The maximum number of supported controllers.
        /// </summary>
        public byte MaxControllerCount { get; } = 4;

        /// <summary>
        /// If any gamepad is currently connected.
        /// </summary>
        public bool AnyGamepadConnected { get; private set; }

        /// <summary>
        /// Number of currently connected gamepads.
        /// </summary>
        public int NumberOfConnectedGamepads { get; private set; }

        /// <summary>
        /// Fired when a controller is disconnected.
        /// </summary>
        public event Action<int>? OnControllerDisconnected;

        /// <summary>
        /// Fired when a controller is connected.
        /// </summary>
        public event Action<int>? OnControllerConnected;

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
                    OnControllerConnected?.Invoke(gamepadSlot);
                }
            }
        }

        /// <summary>
        /// Updates the states of all input devices, fires connection events, and otherwise syncs the backend with the current input state.
        /// </summary>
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
                    OnControllerConnected?.Invoke(gamepadSlot);
                }
                else if (!newState.IsConnected && gamepadDevices[gamepadSlot].IsConnected)
                {
                    OnControllerDisconnected?.Invoke(gamepadSlot);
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
