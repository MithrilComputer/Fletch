using Fletch.Core.Math.Geometry;
using System.Numerics;

namespace Fletch.UnitTests.Core.Math.Geometry
{
    public class RectanglesTests
    {
        [Theory]
        [InlineData(0, 0, 10, 20, 0, 0, 0, 0, 10, 20)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, -5, -10, 10, 20)]
        [InlineData(0, 0, 10, 20, 1, 1, -10, -20, 10, 20)]
        [InlineData(10, 20, 10, 20, 0, 0, 10, 20, 10, 20)]
        [InlineData(10, 20, 10, 20, 0.5f, 0.5f, 5, 10, 10, 20)]
        [InlineData(-10, -20, 10, 20, 0, 0, -10, -20, 10, 20)]
        [InlineData(0, 0, 10, 20, 0.25f, 0.75f, -2.5f, -15, 10, 20)]
        [InlineData(0, 0, -10, 20, 0, 0, -10, 0, 10, 20)]
        [InlineData(0, 0, 10, -20, 0, 0, 0, -20, 10, 20)]
        [InlineData(0, 0, -10, -20, 0, 0, -10, -20, 10, 20)]
        [InlineData(0, 0, -10, -20, 0.5f, 0.5f, -5, -10, 10, 20)]
        [InlineData(10, 20, 0, 0, 0.5f, 0.5f, 10, 20, 0, 0)]
        [InlineData(0, 0, 0, 20, 0.5f, 0.5f, 0, -10, 0, 20)]
        [InlineData(0, 0, 10, 0, 0.5f, 0.5f, -5, 0, 10, 0)]
        public void CalculateAABB_WithoutRotation_ReturnsCorrectBounds(
            float positionX, float positionY,
            float width, float height,
            float originX, float originY,
            float expectedX, float expectedY,
            float expectedWidth, float expectedHeight)
        {
            RectangleFloat result = Rectangles.CalculateAABB(
                new Vector2(positionX, positionY),
                new Vector2(width, height),
                new Vector2(originX, originY),
                0f
            );

            Assert.Equal(expectedX, result.X);
            Assert.Equal(expectedY, result.Y);
            Assert.Equal(expectedWidth, result.Width);
            Assert.Equal(expectedHeight, result.Height);
        }

        [Theory]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 90, -10, -5, 20, 10)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 180, -5, -10, 10, 20)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 270, -10, -5, 20, 10)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 360, -5, -10, 10, 20)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, -90, -10, -5, 20, 10)]
        [InlineData(0, 0, 10, 20, 0, 0, 90, -20, 0, 20, 10)]
        [InlineData(0, 0, 10, 20, 0, 0, -90, 0, -10, 20, 10)]
        [InlineData(0, 0, 10, 20, 0, 0, 180, -10, -20, 10, 20)]
        [InlineData(0, 0, 10, 20, 1, 1, 90, 0, -10, 20, 10)]
        [InlineData(10, 20, 10, 20, 0.5f, 0.5f, 90, 0, 15, 20, 10)]
        [InlineData(0, 0, -10, 20, 0, 0, 90, -20, -10, 20, 10)]
        [InlineData(0, 0, 10, -20, 0, 0, 90, 0, 0, 20, 10)]
        [InlineData(10, 20, 0, 0, 0.5f, 0.5f, 45, 10, 20, 0, 0)]
        [InlineData(0, 0, 10, 10, 0.5f, 0.5f, 45,
            -7.071068f, -7.071068f, 14.142136f, 14.142136f)]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 45,
            -10.606602f, -10.606602f, 21.213203f, 21.213203f)]
        public void CalculateAABB_WithRotation_ReturnsCorrectBounds(
            float positionX, float positionY,
            float width, float height,
            float originX, float originY,
            float rotationDegrees,
            float expectedX, float expectedY,
            float expectedWidth, float expectedHeight)
        {
            float rotation = rotationDegrees * (MathF.PI / 180f);

            RectangleFloat result = Rectangles.CalculateAABB(
                new Vector2(positionX, positionY),
                new Vector2(width, height),
                new Vector2(originX, originY),
                rotation
            );

            Assert.Equal(expectedX, result.X, 4);
            Assert.Equal(expectedY, result.Y, 4);
            Assert.Equal(expectedWidth, result.Width, 4);
            Assert.Equal(expectedHeight, result.Height, 4);
        }

        [Theory]
        [InlineData(0, 0, 10, 20, 0.5f, 0.5f, 33)]
        [InlineData(10, 20, 10, 20, 0, 0, 72)]
        [InlineData(-10, -20, 10, 20, 1, 1, 137)]
        [InlineData(10, 20, 30, 50, 0.25f, 0.75f, -23)]
        [InlineData(0, 0, -10, 20, 0.5f, 0.5f, 63)]
        [InlineData(0, 0, 10, -20, 0, 0, 115)]
        [InlineData(0, 0, -10, -20, 1, 1, 235)]
        [InlineData(0, 0, 10, 20, -0.5f, 1.5f, 42)]
        [InlineData(0, 0, 0, 20, 0.5f, 0.5f, 45)]
        [InlineData(0, 0, 10, 0, 0.5f, 0.5f, 45)]
        public void CalculateAABB_MatchesTransformedCornerBounds(
            float positionX, float positionY,
            float width, float height,
            float originX, float originY,
            float rotationDegrees)
        {
            Vector2 position = new Vector2(positionX, positionY);
            Vector2 size = new Vector2(width, height);
            Vector2 origin = new Vector2(originX, originY);

            float rotation = rotationDegrees * (MathF.PI / 180f);

            RectangleFloat result = Rectangles.CalculateAABB(
                position, size, origin, rotation
            );

            Matrix3x2 rotationMatrix = Matrix3x2.CreateRotation(rotation);

            Vector2[] corners =
            {
                new Vector2(0, 0),
                new Vector2(width, 0),
                new Vector2(0, height),
                new Vector2(width, height)
            };

            Vector2 min = new Vector2(float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity);

            foreach (Vector2 corner in corners)
            {
                Vector2 local = corner - size * origin;

                Vector2 transformed =
                    Vector2.Transform(local, rotationMatrix) + position;

                min = Vector2.Min(min, transformed);
                max = Vector2.Max(max, transformed);
            }

            Assert.Equal(min.X, result.X, 4);
            Assert.Equal(min.Y, result.Y, 4);
            Assert.Equal(max.X - min.X, result.Width, 4);
            Assert.Equal(max.Y - min.Y, result.Height, 4);
        }
    }
}
