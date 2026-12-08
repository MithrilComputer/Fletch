using Fletch.Core.Math.Geometry;

namespace Fletch.UnitTests.Core.Math.Geometry
{
    public class RectangleFloatTests
    {
        [Fact]
        public void Constructor_AssignProperties()
        {
            RectangleFloat rect = new RectangleFloat(10, 20, 30, 40);

            Assert.Equal(10f, rect.X);
            Assert.Equal(20f, rect.Y);
            Assert.Equal(30f, rect.Width);
            Assert.Equal(40f, rect.Height);
        }

        [Fact]
        public void Boundaries_ReturnCorrectValues()
        {
            RectangleFloat rect = new RectangleFloat(10, 20, 30, 40);

            Assert.Equal(10f, rect.Left);
            Assert.Equal(20f, rect.Top);
            Assert.Equal(40f, rect.Right);
            Assert.Equal(60f, rect.Bottom);
        }

        [Theory]
        [InlineData(25, 40, true)]
        [InlineData(10, 20, true)]
        [InlineData(40, 20, true)]
        [InlineData(10, 60, true)]
        [InlineData(40, 60, true)]
        [InlineData(10, 40, true)]
        [InlineData(40, 40, true)]
        [InlineData(25, 20, true)]
        [InlineData(25, 60, true)]
        [InlineData(9, 40, false)]
        [InlineData(41, 40, false)]
        [InlineData(25, 19, false)]
        [InlineData(25, 61, false)]
        public void Contains_ReturnsCorrectResult(
            float x, float y, bool expected)
        {
            RectangleFloat rect = new RectangleFloat(10, 20, 30, 40);

            Assert.Equal(expected, rect.Contains(x, y));
        }

        [Theory]
        [InlineData(20f, 30f, 30f, 40f, true, true)]
        [InlineData(15f, 25f, 10f, 10f, true, true)]
        [InlineData(0f, 0f, 100f, 100f, true, true)]
        [InlineData(10f, 20f, 30f, 40f, true, true)]
        [InlineData(0f, 30f, 10f, 10f, true, true)]
        [InlineData(40f, 30f, 10f, 10f, true, true)]
        [InlineData(20f, 10f, 10f, 10f, true, true)]
        [InlineData(20f, 60f, 10f, 10f, true, true)]
        [InlineData(40f, 60f, 10f, 10f, true, true)]
        [InlineData(-1f, 30f, 10f, 10f, false, false)]
        [InlineData(41f, 30f, 10f, 10f, false, false)]
        [InlineData(20f, 9f, 10f, 10f, false, false)]
        [InlineData(20f, 61f, 10f, 10f, false, false)]
        [InlineData(39.5f, 30f, 10f, 10f, true, true)]
        [InlineData(40.5f, 30f, 10f, 10f, false, true)]
        public void Intersects_ReturnsCorrectResult(
            float x, float y, float width, float height, bool expectedFloat, bool expectedInt)
        {
            RectangleFloat rect = new RectangleFloat(10, 20, 30, 40);
            RectangleFloat other = new RectangleFloat(x, y, width, height);
            RectangleInt otherInt = new RectangleInt((int)x, (int)y, (int)width, (int)height);

            Assert.Equal(expectedFloat, rect.Intersects(other));
            Assert.Equal(expectedFloat, other.Intersects(rect));

            Assert.Equal(expectedInt, rect.Intersects(otherInt));
            Assert.Equal(expectedInt, otherInt.Intersects(rect));
        }

        [Fact]
        public void ZeroSizeRectangle_ContainsOnlyItsPosition()
        {
            RectangleFloat rect = new RectangleFloat(10, 20, 0, 0);

            Assert.True(rect.Contains(10, 20));
            Assert.False(rect.Contains(11, 20));
            Assert.False(rect.Contains(10, 21));
        }

        [Fact]
        public void NegativePosition_ReturnsCorrectResults()
        {
            RectangleFloat rect = new RectangleFloat(-20, -20, 10, 10);

            Assert.Equal(-10f, rect.Right);
            Assert.Equal(-10f, rect.Bottom);

            Assert.True(rect.Contains(-15, -15));
            Assert.False(rect.Contains(0, 0));

            Assert.True(rect.Intersects(new RectangleFloat(-15, -15, 10, 10)));
            Assert.True(rect.Intersects(new RectangleInt(-15, -15, 10, 10)));
            Assert.False(rect.Intersects(new RectangleFloat(0, 0, 10, 10)));
            Assert.False(rect.Intersects(new RectangleInt(0, 0, 10, 10)));
        }
    }
}
