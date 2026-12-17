using Fletch.Core.Math.Geometry;
using Fletch.Input.Model;
using System.Numerics;

namespace Fletch.Input.Facade
{
    /// <summary>
    /// Provides access to Mouse related input.
    /// </summary>
    public static class Mouse
    {
        /// <summary>
        /// The current cumulative position of the mouse wheel since the start of the game in ticks.
        /// </summary>
        public static int WheelPosition => InputService.InputBackend.MouseDevice.WheelPosition;

        /// <summary>
        /// The change in the mouse wheel position since the last update.
        /// </summary>
        public static int WheelDelta => InputService.InputBackend.MouseDevice.WheelDelta;

        /// <summary>
        /// The normalized change in the scroll wheel position since the last update.
        /// </summary>
        public static float NormalizedWheelDelta => InputService.InputBackend.MouseDevice.WheelDeltaNormalized;

        //BLOCKED Wont work until SDL3 migration, Monogame does not expose a native solution. Making my own system without direct access to SDL2, means it would introduce some edge cases.
        public static CursorState CursorState => InputService.InputBackend.MouseDevice.CursorState;

        /// <summary>
        /// The current position of the mouse cursor in relation to the window.
        /// </summary>
        /// <remarks> This value is in pixels. </remarks>
        public static Vector2Int Position => new Vector2Int(
            InputService.InputBackend.MouseDevice.X,
            InputService.InputBackend.MouseDevice.Y);


        /// <summary>
        /// Change in the position of the mouse cursor since the last update.
        /// </summary>
        /// <remarks> This value is in pixels. </remarks>
        public static Vector2Int PositionDelta => new Vector2Int(
            InputService.InputBackend.MouseDevice.DeltaX,
            InputService.InputBackend.MouseDevice.DeltaY);

        /// <summary>
        /// The current normalized position of the mouse cursor in relation to the window.
        /// </summary>
        public static Vector2 NormalizedPosition => new Vector2(
            InputService.InputBackend.MouseDevice.NormalizedX,
            InputService.InputBackend.MouseDevice.NormalizedY);

        /// <summary>
        /// Normalized change in the position of the mouse cursor since the last update.
        /// </summary>
        public static Vector2 NormalizedPositionDelta => new Vector2(
            InputService.InputBackend.MouseDevice.NormalizedDeltaX,
            InputService.InputBackend.MouseDevice.NormalizedDeltaY);

        /// <summary>
        /// Gets the state of the specified mouse axis.
        /// </summary>
        public static float GetAxis(MouseAxisCode axis) => InputService.InputBackend.MouseDevice.GetAxis(axis);

        /// <summary>
        /// Gets the state of the specified mouse button.
        /// </summary>
        public static bool GetButton(MouseButtonCode button) => InputService.InputBackend.MouseDevice.GetButton(button);

        /// <summary>
        /// Gets whether the specified mouse button was pressed this frame.
        /// </summary>
        public static bool GetButtonDown(MouseButtonCode button) => InputService.InputBackend.MouseDevice.GetButtonDown(button);

        /// <summary>
        /// Gets whether the specified mouse button was released this frame.
        /// </summary>
        public static bool GetButtonUp(MouseButtonCode button) => InputService.InputBackend.MouseDevice.GetButtonUp(button);
    }
}
