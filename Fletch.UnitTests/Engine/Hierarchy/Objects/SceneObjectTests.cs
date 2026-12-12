using Fletch.Engine.Systems.Scenes;
using Fletch.UnitTests.TestDoubles;

namespace Fletch.UnitTests.Engine.Hierarchy.Objects
{
    public class SceneObjectTests
    {
        [Theory]
        [InlineData(1, "Jake")]
        [InlineData(0, "The")]
        [InlineData(uint.MaxValue, "Dog")]
        [InlineData(10, "fiN")]
        [InlineData(18574, "the")]
        [InlineData(7281398, "human")]
        public void Constructor_AssignsIDAndName(uint id, string name)
        {
            TestSceneObject testObject = new TestSceneObject(id, name, null);

            Assert.Equal(id, testObject.ID);
            Assert.Equal(name, testObject.Name);
        }

        [Fact]
        public void Constructor_EnabledByDefault()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.True(testObject.Enabled);
        }

        [Fact]
        public void Constructor_ParentIsNull()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.Null(testObject.Parent);
        }

        [Fact]
        public void Constructor_ChildrenAreEmpty()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.Empty(testObject.Children);
        }

        //TODO Hierarchy , Enable state propagation, and LifeCycle tests

    }
}
