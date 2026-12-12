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

        [Fact]
        public void SetParent_ValidParent_EstablishesRelationship()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.SetParent(testObjectA);

            Assert.Equal(testObjectA, testObjectB.Parent);
            Assert.Contains(testObjectB, testObjectA.Children);
        }

        [Fact]
        public void SetParent_Null_RemovesRelationship()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.SetParent(testObjectA);

            Assert.Equal(testObjectA, testObjectB.Parent);
            Assert.Contains(testObjectB, testObjectA.Children);

            testObjectB.SetParent(null);

            Assert.Null(testObjectB.Parent);
            Assert.DoesNotContain(testObjectB, testObjectA.Children);
        }

        [Fact]
        public void SetParent_NewParent_UpdatesHierarchy()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(3, "P2", null);

            testObjectB.SetParent(testObjectA);

            Assert.Contains(testObjectB, testObjectA.Children);

            testObjectB.SetParent(testObjectC);

            Assert.DoesNotContain(testObjectB, testObjectA.Children);
            Assert.Contains(testObjectB, testObjectC.Children);
            Assert.Same(testObjectC, testObjectB.Parent);
        }

        [Fact]
        public void SetParent_SameParent_PreventsDuplicateChildren()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.SetParent(testObjectA);
            testObjectB.SetParent(testObjectA);

            Assert.Single(testObjectA.Children);
            Assert.Contains(testObjectB, testObjectA.Children);
            Assert.Equal(testObjectA, testObjectB.Parent);
        }

        [Fact]
        public void SetParent_Self_PreventsParenting()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            testObject.SetParent(testObject);

            Assert.Null(testObject.Parent);
            Assert.Empty(testObject.Children);
        }

        [Fact]
        public void SetParent_Descendant_PreventsCircularHierarchy()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectB);

            testObjectA.SetParent(testObjectC);

            Assert.Null(testObjectA.Parent);
            Assert.Equal(testObjectA, testObjectB.Parent);
            Assert.Equal(testObjectB, testObjectC.Parent);
            Assert.Contains(testObjectB, testObjectA.Children);
            Assert.Contains(testObjectC, testObjectB.Children);
            Assert.Empty(testObjectC.Children);
        }

        [Fact]
        public void SetParent_ChangedParent_InvokesOnParentChanged()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            Assert.Equal(0, testObjectB.ParentChangedCount);

            testObjectB.SetParent(testObjectA);

            Assert.Equal(1, testObjectB.ParentChangedCount);

            testObjectB.SetParent(null);

            Assert.Equal(2, testObjectB.ParentChangedCount);
        }

        //TODO Hierarchy , Enable state propagation, and LifeCycle tests

    }
}
