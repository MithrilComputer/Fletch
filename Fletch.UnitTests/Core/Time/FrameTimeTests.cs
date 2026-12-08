using Fletch.Core.Time;

namespace Fletch.UnitTests.Core.Time
{
    public class FrameTimeTests
    {
        [Theory]
        [InlineData(0f, 0)]
        [InlineData(0.01666667f, 1)]
        [InlineData(0.00833333f, 10)]
        [InlineData(0.03333333f, 60)]
        [InlineData(0.1f, 3600)]
        [InlineData(1f, 86400)]
        public void Constructor_AssignsProperties(
            float delta, double totalSeconds)
        {
            TimeSpan total = TimeSpan.FromSeconds(totalSeconds);
            FrameTime frameTime = new FrameTime(delta, total);

            Assert.Equal(delta, frameTime.Delta);
            Assert.Equal(total, frameTime.Total);
            Assert.Equal(0f, frameTime.Alpha);
        }

        [Theory]
        [InlineData(0.01666667f, 1, 0f)]
        [InlineData(0.01666667f, 1, 0.25f)]
        [InlineData(0.01666667f, 1, 0.5f)]
        [InlineData(0.01666667f, 1, 0.75f)]
        [InlineData(0.01666667f, 1, 1f)]
        [InlineData(0.00833333f, 60, 0.33f)]
        public void Constructor_WithAlpha_AssignsProperties(
            float delta, double totalSeconds, float alpha)
        {
            TimeSpan total = TimeSpan.FromSeconds(totalSeconds);
            FrameTime frameTime = new FrameTime(delta, total, alpha);

            Assert.Equal(delta, frameTime.Delta);
            Assert.Equal(total, frameTime.Total);
            Assert.Equal(alpha, frameTime.Alpha);
        }

        [Fact]
        public void DefaultConstructor_InitializesToZero()
        {
            FrameTime frameTime = new FrameTime();

            Assert.Equal(0f, frameTime.Delta);
            Assert.Equal(TimeSpan.Zero, frameTime.Total);
            Assert.Equal(0f, frameTime.Alpha);
        }

        [Fact]
        public void Constructor_PreservesTimeSpanPrecision()
        {
            TimeSpan total = TimeSpan.FromTicks(123456789);

            FrameTime frameTime = new FrameTime(0.02f, total);
            FrameTime interpolatedFrameTime = new FrameTime(0.02f, total, 0.5f);

            Assert.Equal(123456789L, frameTime.Total.Ticks);
            Assert.Equal(123456789L, interpolatedFrameTime.Total.Ticks);
        }
    }
}
