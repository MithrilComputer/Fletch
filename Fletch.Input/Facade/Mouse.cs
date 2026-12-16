using Fletch.Core.Math.Geometry;
using Fletch.Input.Abstractions.Backends;
using Fletch.Input.Model;

namespace Fletch.Input.Facade
{
    public static class Mouse
    {
        public static int ScrollWheelPosition => Input.InputBackend.MouseDevice.WheelPosition;

        public static int ScrollWheelDelta => Input.InputBackend.MouseDevice.WheelDelta;

        public static float NormalizedScrollWheelDelta => Input.InputBackend.MouseDevice.WheelDeltaNormalized;

        //TODO Wont work until SDL3 migration, Monogame does not expose a native solution. Making my own system without direct access to SDL2, means it would introduce some edge cases.
        public static CursorState CursorState => Input.InputBackend.MouseDevice.CursorState;

        public static Vector2Int MousePosition => new Vector2Int(
            Input.InputBackend.MouseDevice.X,
            Input.InputBackend.MouseDevice.Y);

        public static Vector2Int MousePositionDelta => new Vector2Int(
            Input.InputBackend.MouseDevice.DeltaX,
            Input.InputBackend.MouseDevice.DeltaY);


        public static Vector2Int NormalizedMousePosition => new Vector2Int(
            Input.InputBackend.MouseDevice.X,
            Input.InputBackend.MouseDevice.Y);

        public static Vector2Int NormalizedMousePositionDelta => new Vector2Int(
            Input.InputBackend.MouseDevice.DeltaX,
            Input.InputBackend.MouseDevice.DeltaY);

        public static float GetAxis(MouseAxisCode axis) => Input.InputBackend.MouseDevice.GetAxis(axis);


        public static bool GetMouseButton(MouseButtonCode button) => Input.InputBackend.MouseDevice.GetButton(button);

        public static bool GetMouseButtonDown(MouseButtonCode button) => Input.InputBackend.MouseDevice.GetButtonDown(button);

        public static bool GetMouseButtonUp(MouseButtonCode button) => Input.InputBackend.MouseDevice.GetButtonUp(button);
    }
}
