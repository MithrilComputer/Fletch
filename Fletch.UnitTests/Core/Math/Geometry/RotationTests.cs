using Fletch.Core.Math.Geometry;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Fletch.UnitTests.Core.Math.Geometry
{
    public class RotationTests
    {
        [Fact]
        public void Constants_ReturnCorrectValues()
        {
            Assert.Equal(57.29578f, Rotation.radToDeg, 4);
            Assert.Equal(0.017453292f, Rotation.degToRad, 7);
        }

        [Fact]
        public void DefaultConstructor_InitializesToZero()
        {
            Rotation rotation = new Rotation();

            Assert.Equal(0f, rotation.Degrees);
            Assert.Equal(0f, rotation.Radians);
        }

        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(90f, 90f)]
        [InlineData(180f, 180f)]
        [InlineData(-180f, -180f)]
        [InlineData(270f, -90f)]
        [InlineData(360f, 0f)]
        [InlineData(-270f, 90f)]
        [InlineData(-360f, 0f)]
        [InlineData(720f, 0f)]
        [InlineData(810f, 90f)]
        public void Constructor_AssignsCorrectRotation(
            float degrees, float expected)
        {
            Rotation rotation = new Rotation(degrees);

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(45f, 45f)]
        [InlineData(-45f, -45f)]
        [InlineData(181f, -179f)]
        [InlineData(-181f, 179f)]
        [InlineData(540f, 180f)]
        [InlineData(-540f, -180f)]
        [InlineData(1080f, 0f)]
        [InlineData(-1080f, 0f)]
        public void SetDegrees_WrapsAndSynchronizesRotation(
            float degrees, float expected)
        {
            Rotation rotation = new Rotation(30f);

            rotation.SetDegrees(degrees);

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(MathF.PI / 2f, MathF.PI / 2f)]
        [InlineData(-MathF.PI / 2f, -MathF.PI / 2f)]
        [InlineData(MathF.PI, MathF.PI)]
        [InlineData(-MathF.PI, -MathF.PI)]
        [InlineData(MathF.PI * 1.5f, -MathF.PI / 2f)]
        [InlineData(-MathF.PI * 1.5f, MathF.PI / 2f)]
        [InlineData(MathF.PI * 2f, 0f)]
        [InlineData(-MathF.PI * 2f, 0f)]
        [InlineData(MathF.PI * 4f, 0f)]
        public void SetRadians_WrapsAndSynchronizesRotation(
            float radians, float expected)
        {
            Rotation rotation = new Rotation(30f);

            rotation.SetRadians(radians);

            Assert.Equal(expected, rotation.Radians, 4);
            Assert.Equal(expected * 180f / MathF.PI, rotation.Degrees, 4);
        }

        [Theory]
        [InlineData(0f, 90f, 90f)]
        [InlineData(90f, 45f, 135f)]
        [InlineData(170f, 20f, -170f)]
        [InlineData(-170f, -20f, 170f)]
        [InlineData(45f, 360f, 45f)]
        [InlineData(45f, -360f, 45f)]
        [InlineData(90f, -90f, 0f)]
        public void RotateDegrees_ReturnsCorrectRotation(
            float initial, float amount, float expected)
        {
            Rotation rotation = new Rotation(initial);

            rotation.RotateDegrees(amount);

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 90f, 90f)]
        [InlineData(90f, 45f, 135f)]
        [InlineData(170f, 20f, -170f)]
        [InlineData(-170f, -20f, 170f)]
        [InlineData(45f, 360f, 45f)]
        [InlineData(45f, -360f, 45f)]
        [InlineData(90f, -90f, 0f)]
        public void RotateRadian_ReturnsCorrectRotation(
            float initial, float amount, float expected)
        {
            Rotation rotation = new Rotation(initial);

            rotation.RotateRadian(amount * MathF.PI / 180f);

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 0f, 1f, 0f, 0f)]
        [InlineData(0f, 0f, 0f, 1f, 90f)]
        [InlineData(0f, 0f, -1f, 0f, 180f)]
        [InlineData(0f, 0f, 0f, -1f, -90f)]
        [InlineData(0f, 0f, 1f, 1f, 45f)]
        [InlineData(0f, 0f, -1f, 1f, 135f)]
        [InlineData(0f, 0f, -1f, -1f, -135f)]
        [InlineData(0f, 0f, 1f, -1f, -45f)]
        [InlineData(10f, 20f, 20f, 30f, 45f)]
        [InlineData(-10f, -20f, -20f, -30f, -135f)]
        [InlineData(10f, 20f, 10f, 20f, 0f)]
        public void PointAt_ReturnsCorrectRotation(
            float startX, float startY,
            float targetX, float targetY,
            float expected)
        {
            Rotation rotation = new Rotation(30f);

            rotation.PointAt(
                new Vector2(startX, startY),
                new Vector2(targetX, targetY)
            );

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 1f, 0f)]
        [InlineData(90f, 0f, 1f)]
        [InlineData(180f, -1f, 0f)]
        [InlineData(-90f, 0f, -1f)]
        [InlineData(45f, 0.70710678f, 0.70710678f)]
        [InlineData(135f, -0.70710678f, 0.70710678f)]
        [InlineData(-135f, -0.70710678f, -0.70710678f)]
        [InlineData(-45f, 0.70710678f, -0.70710678f)]
        [InlineData(360f, 1f, 0f)]
        public void ToVector_ReturnsCorrectUnitVector(
            float degrees, float expectedX, float expectedY)
        {
            Rotation rotation = new Rotation(degrees);

            Vector2 result = rotation.ToVector();

            Assert.Equal(expectedX, result.X, 4);
            Assert.Equal(expectedY, result.Y, 4);
            Assert.Equal(1f, result.Length(), 4);
        }

        [Theory]
        [InlineData(1f, 0f, 0f)]
        [InlineData(0f, 1f, 90f)]
        [InlineData(-1f, 0f, 180f)]
        [InlineData(0f, -1f, -90f)]
        [InlineData(1f, 1f, 45f)]
        [InlineData(-1f, 1f, 135f)]
        [InlineData(-1f, -1f, -135f)]
        [InlineData(1f, -1f, -45f)]
        [InlineData(100f, 100f, 45f)]
        [InlineData(0.001f, 0.001f, 45f)]
        public void SetDirection_ReturnsCorrectRotation(
            float x, float y, float expected)
        {
            Rotation rotation = new Rotation(30f);

            rotation.SetDirection(new Vector2(x, y));

            Assert.Equal(expected, rotation.Degrees, 4);
            Assert.Equal(expected * MathF.PI / 180f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(0.0000001f, 0f)]
        [InlineData(0f, 0.0000001f)]
        [InlineData(0.0000001f, 0.0000001f)]
        public void SetDirection_WithNearZeroVector_PreservesRotation(
            float x, float y)
        {
            Rotation rotation = new Rotation(45f);

            rotation.SetDirection(new Vector2(x, y));

            Assert.Equal(45f, rotation.Degrees);
            Assert.Equal(MathF.PI / 4f, rotation.Radians, 4);
        }

        [Theory]
        [InlineData(0f, 90f, 90f)]
        [InlineData(90f, 0f, -90f)]
        [InlineData(170f, -170f, 20f)]
        [InlineData(-170f, 170f, -20f)]
        [InlineData(0f, 270f, -90f)]
        [InlineData(270f, 0f, 90f)]
        [InlineData(0f, 180f, 180f)]
        [InlineData(180f, 0f, -180f)]
        [InlineData(0f, 360f, 0f)]
        [InlineData(45f, 45f, 0f)]
        [InlineData(720f, 810f, 90f)]
        public void DeltaDegrees_ReturnsShortestSignedDifference(
            float from, float to, float expected)
        {
            float result = Rotation.DeltaDegrees(from, to);

            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData(0f, 90f, 90f)]
        [InlineData(90f, 0f, -90f)]
        [InlineData(170f, -170f, 20f)]
        [InlineData(-170f, 170f, -20f)]
        [InlineData(0f, 270f, -90f)]
        [InlineData(270f, 0f, 90f)]
        [InlineData(0f, 180f, 180f)]
        [InlineData(180f, 0f, -180f)]
        [InlineData(0f, 360f, 0f)]
        [InlineData(45f, 45f, 0f)]
        [InlineData(720f, 810f, 90f)]
        public void DeltaRadians_ReturnsShortestSignedDifference(
            float from, float to, float expected)
        {
            float result = Rotation.DeltaRadians(
                from * Rotation.degToRad,
                to * Rotation.degToRad
            );

            Assert.Equal(expected * MathF.PI / 180f, result, 4);
        }

        [Theory]
        [InlineData(0f, 90f, 0f, 0f)]
        [InlineData(0f, 90f, 0.25f, 22.5f)]
        [InlineData(0f, 90f, 0.5f, 45f)]
        [InlineData(0f, 90f, 0.75f, 67.5f)]
        [InlineData(0f, 90f, 1f, 90f)]
        [InlineData(90f, 0f, 0.5f, 45f)]
        [InlineData(-90f, 90f, 0.5f, 0f)]
        [InlineData(170f, -170f, 0.25f, 175f)]
        [InlineData(170f, -170f, 0.75f, -175f)]
        [InlineData(-170f, 170f, 0.25f, -175f)]
        [InlineData(-170f, 170f, 0.75f, 175f)]
        [InlineData(45f, 45f, 0.5f, 45f)]
        [InlineData(0f, 90f, -0.5f, -45f)]
        [InlineData(0f, 90f, 1.5f, 135f)]
        [InlineData(0f, 90f, 3f, -90f)]
        public void LerpRadians_ReturnsCorrectRotation(
            float from, float to, float alpha, float expected)
        {
            float result = Rotation.LerpRadians(
                from * Rotation.degToRad,
                to * Rotation.degToRad,
                alpha
            );

            Assert.Equal(expected * MathF.PI / 180f, result, 4);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(45f)]
        [InlineData(90f)]
        [InlineData(135f)]
        [InlineData(-45f)]
        [InlineData(-90f)]
        [InlineData(-135f)]
        public void VectorRoundTrip_PreservesRotation(float degrees)
        {
            Rotation original = new Rotation(degrees);
            Rotation reconstructed = new Rotation();

            reconstructed.SetDirection(original.ToVector());

            Assert.Equal(original.Degrees, reconstructed.Degrees, 4);
            Assert.Equal(original.Radians, reconstructed.Radians, 4);
        }
    }
}
