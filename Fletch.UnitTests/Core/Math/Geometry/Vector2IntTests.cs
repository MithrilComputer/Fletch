using Fletch.Core.Math.Geometry;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fletch.UnitTests.Core.Math.Geometry
{
    public class Vector2IntTests
    {
        [Theory]
        [InlineData(0, 0)]
        [InlineData(10, 20)]
        [InlineData(-10, 20)]
        [InlineData(10, -20)]
        [InlineData(-10, -20)]
        [InlineData(0, 10)]
        [InlineData(10, 0)]
        [InlineData(int.MinValue, int.MaxValue)]
        [InlineData(int.MaxValue, int.MinValue)]
        public void Constructor_AssignsComponents(int x, int y)
        {
            Vector2Int vector = new Vector2Int(x, y);

            Assert.Equal(x, vector.X);
            Assert.Equal(y, vector.Y);
        }

        [Fact]
        public void DefaultConstructor_InitializesToZero()
        {
            Vector2Int vector = new Vector2Int();

            Assert.Equal(0, vector.X);
            Assert.Equal(0, vector.Y);
        }
    }
}
