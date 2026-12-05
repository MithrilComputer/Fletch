using System.Numerics;

namespace Fletch.Core.Math.Geometry
{
    public static class Rectangles
    {
        public static RectangleFloat CalculateAABB(
            Vector2 position,
            Vector2 size,
            Vector2 origin,
            float rotation)
        {
            Vector2 centerOffset = size * (new Vector2(0.5f) - origin);
            
            Vector2 halfSize = Vector2.Abs(size) * 0.5f;

            if (rotation == 0f)
            {
                Vector2 min = position + centerOffset - halfSize;

                return new RectangleFloat(
                    min.X,
                    min.Y,
                    halfSize.X * 2f,
                    halfSize.Y * 2f
                );
            }

            float cos = MathF.Cos(rotation);
            float sin = MathF.Sin(rotation);

            Vector2 center = position + new Vector2(
                centerOffset.X * cos - centerOffset.Y * sin,
                centerOffset.X * sin + centerOffset.Y * cos
            );

            float absCos = MathF.Abs(cos);
            float absSin = MathF.Abs(sin);

            Vector2 extents = new Vector2(
                halfSize.X * absCos + halfSize.Y * absSin,
                halfSize.X * absSin + halfSize.Y * absCos
            );

            return new RectangleFloat(
                center.X - extents.X,
                center.Y - extents.Y,
                extents.X * 2f,
                extents.Y * 2f
            );
        }
    }
}
