using Fletch.Core.Math.Geometry;
using Fletch.Input.Abstractions.InputDevices;
using Fletch.Input.Model;
using Microsoft.Xna.Framework.Input;

namespace Fletch.Input.MonoGame.Devices
{
    internal class MonoGameMouse : IMouse
    {
        /// <inheritdoc/>
        public CursorState CursorState { get; set; } = CursorState.Visible;

        /// <inheritdoc/>
        public int WheelPosition => currentMouseState.ScrollWheelValue;

        /// <inheritdoc/>
        public int X => currentMouseState.X;

        /// <inheritdoc/>
        public int Y => currentMouseState.Y;

        /// <inheritdoc/>
        public float NormalizedX => currentMouseState.X / windowResolution.X;

        /// <inheritdoc/>
        public float NormalizedY => currentMouseState.Y / windowResolution.Y;

        /// <inheritdoc/>
        public int WheelDelta => currentMouseState.ScrollWheelValue - previousMouseState.ScrollWheelValue;

        /// <inheritdoc/>
        public float WheelDeltaNormalized => WheelDelta / 120f;

        /// <inheritdoc/>
        public int DeltaX => currentMouseState.X - previousMouseState.X;

        /// <inheritdoc/>
        public int DeltaY => currentMouseState.Y - previousMouseState.Y;

        /// <inheritdoc/>
        public float NormalizedDeltaX => (currentMouseState.X - previousMouseState.X) / windowResolution.X;

        /// <inheritdoc/>
        public float NormalizedDeltaY => (currentMouseState.Y - previousMouseState.Y) / windowResolution.Y;


        private MouseState currentMouseState;
        private MouseState previousMouseState;

        private Vector2Int windowResolution;


        public MonoGameMouse(MouseState initialState, Vector2Int windowResolution)
        {
            currentMouseState = initialState;
            previousMouseState = initialState;

            this.windowResolution = windowResolution;
        }

        /// <inheritdoc/>
        public float GetAxis(MouseAxisCode axis)
        {
            return axis switch
            {
                MouseAxisCode.MouseX => DeltaX,
                MouseAxisCode.MouseY => DeltaY,
                MouseAxisCode.ScrollWheel => WheelDelta,
                MouseAxisCode.NormalizedMouseX => NormalizedDeltaX,
                MouseAxisCode.NormalizedMouseY => NormalizedDeltaY,
                MouseAxisCode.NormalizedScrollWheel => WheelDeltaNormalized,
                _ => 0f,
            };
        }

        /// <inheritdoc/>
        public void UpdateMouseState(MouseState mouseState)
        {
            previousMouseState = currentMouseState;
            currentMouseState = mouseState;
        }

        /// <inheritdoc/>
        public bool GetButton(MouseButtonCode buttonCode)
        {
            return GetButtonFromCode(currentMouseState, buttonCode);
        }

        /// <inheritdoc/>
        public bool GetButtonDown(MouseButtonCode buttonCode)
        {
            bool current = GetButtonFromCode(currentMouseState, buttonCode);
            bool previous = GetButtonFromCode(previousMouseState, buttonCode);

            return current && !previous;
        }

        /// <inheritdoc/>
        public bool GetButtonUp(MouseButtonCode buttonCode)
        {
            bool current = GetButtonFromCode(currentMouseState, buttonCode);
            bool previous = GetButtonFromCode(previousMouseState, buttonCode);

            return !current && previous;
        }

        public void OnWindowResize(Vector2Int windowSize)
        {
            windowResolution = windowSize;
        }

        /// <summary>
        /// Gets the state of the specified mouse button from the given mouse state.
        /// </summary>
        private static bool GetButtonFromCode(MouseState state, MouseButtonCode buttonCode)
        {
            return buttonCode switch
            {
                MouseButtonCode.Left => state.LeftButton == ButtonState.Pressed,
                MouseButtonCode.Right => state.RightButton == ButtonState.Pressed,
                MouseButtonCode.Middle => state.MiddleButton == ButtonState.Pressed,
                MouseButtonCode.Button4 => state.XButton1 == ButtonState.Pressed,
                MouseButtonCode.Button5 => state.XButton2 == ButtonState.Pressed,
                _ => false,
            };
        }
    }
}
