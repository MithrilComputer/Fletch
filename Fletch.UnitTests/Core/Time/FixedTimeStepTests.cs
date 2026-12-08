using Fletch.Core.Time;

namespace Fletch.UnitTests.Core.Time
{
    public class FixedTimeStepTests
    {
        [Theory]
        [InlineData(0f, 0)]
        [InlineData(0.01666667f, 1)]
        [InlineData(0.02f, 10)]
        [InlineData(0.01f, 60)]
        [InlineData(0.1f, 3600)]
        [InlineData(1f, 86400)]
        public void Constructor_AssignsProperties(
            float delta, double totalSeconds)
        {
            TimeSpan total = TimeSpan.FromSeconds(totalSeconds);
            FixedTimeStep timeStep = new FixedTimeStep(delta, total);

            Assert.Equal(delta, timeStep.Delta);
            Assert.Equal(total, timeStep.Total);
        }

        [Fact]
        public void DefaultConstructor_InitializesToZero()
        {
            FixedTimeStep timeStep = new FixedTimeStep();

            Assert.Equal(0f, timeStep.Delta);
            Assert.Equal(TimeSpan.Zero, timeStep.Total);
        }

        [Fact]
        public void Constructor_PreservesTimeSpanPrecision()
        {
            TimeSpan total = TimeSpan.FromTicks(123456789);
            FixedTimeStep timeStep = new FixedTimeStep(0.02f, total);

            Assert.Equal(123456789L, timeStep.Total.Ticks);
        }
    }
}
