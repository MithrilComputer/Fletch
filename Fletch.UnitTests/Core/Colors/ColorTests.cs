using Fletch.Core.Colors;

namespace Fletch.UnitTests.Core.Colors
{
    public class ColorTests
    {
        [Fact]
        public void Constructor_AssignsComponents()
        {
            Color color = new Color(10, 20, 30, 40);

            Assert.Equal(10, color.R);
            Assert.Equal(20, color.G);
            Assert.Equal(30, color.B);
            Assert.Equal(40, color.A);
        }

        [Fact]
        public void Constructor_WithoutAlpha_DefaultsTo255()
        {
            Color color = new Color(10, 20, 30);

            Assert.Equal(255, color.A);
        }

        [Fact]
        public void Default_IsTransparentBlack()
        {
            Color color = default;

            Assert.Equal(0, color.R);
            Assert.Equal(0, color.G);
            Assert.Equal(0, color.B);
            Assert.Equal(0, color.A);
        }

        [Fact]
        public void Colors_HaveCorrectComponetns()
        {
            Assert.Equal(new Color(255, 255, 255, 255),Color.White);
            Assert.Equal(new Color(0, 0, 0, 255), Color.Black);
            Assert.Equal(new Color(255, 0, 0, 255), Color.Red);
            Assert.Equal(new Color(0, 255, 0, 255), Color.Green);
            Assert.Equal(new Color(0, 0, 255, 255), Color.Blue);

            Assert.Equal(new Color(255, 255, 0, 255), Color.Yellow);
            Assert.Equal(new Color(0, 255, 255, 255), Color.Cyan);
            Assert.Equal(new Color(255, 0, 255, 255), Color.Magenta);

            Assert.Equal(new Color(128, 128, 128, 255), Color.Gray);
            Assert.Equal(new Color(211, 211, 211, 255), Color.LightGray);
            Assert.Equal(new Color(64, 64, 64, 255), Color.DarkGray);

            Assert.Equal(new Color(255, 165, 0, 255), Color.Orange);
            Assert.Equal(new Color(128, 0, 128, 255), Color.Purple);
            Assert.Equal(new Color(165, 42, 42, 255), Color.Brown);
            Assert.Equal(new Color(255, 192, 203, 255), Color.Pink);

            Assert.Equal(new Color(100, 149, 237, 255), Color.CornflowerBlue);
            Assert.Equal(new Color(135, 206, 235, 255), Color.SkyBlue);
            Assert.Equal(new Color(50, 205, 50, 255), Color.LimeGreen);

            Assert.Equal(new Color(0, 0, 0, 0), Color.Transparent);
        }
    }
}
