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

            Assert.True(testObjectA.IsRoot);
            Assert.False(testObjectB.IsRoot);

            Assert.Equal(1, testObjectA.ChildCount);
            Assert.Equal(0, testObjectB.ChildCount);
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

        [Fact]
        public void Enabled_DisabledSelf_ReturnsFalse()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.True(testObject.Enabled);

            testObject.Enabled = false;

            Assert.False(testObject.Enabled);
        }

        [Fact]
        public void Enabled_ReenabledSelf_ReturnsTrue()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            testObject.Enabled = false;

            Assert.False(testObject.Enabled);

            testObject.Enabled = true;

            Assert.True(testObject.Enabled);
        }

        [Fact]
        public void Enabled_DisabledParent_DisablesDescendants()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectB);

            testObjectA.Enabled = false;

            Assert.False(testObjectA.Enabled);
            Assert.False(testObjectB.Enabled);
            Assert.False(testObjectC.Enabled);
        }

        [Fact]
        public void Enabled_ReenabledParent_RestoresDescendants()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectB);

            testObjectA.Enabled = false;

            Assert.False(testObjectB.Enabled);
            Assert.False(testObjectC.Enabled);

            testObjectA.Enabled = true;

            Assert.True(testObjectA.Enabled);
            Assert.True(testObjectB.Enabled);
            Assert.True(testObjectC.Enabled);
        }

        [Fact]
        public void Enabled_ReenabledParent_PreservesDisabledChild()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.SetParent(testObjectA);

            testObjectB.Enabled = false;

            testObjectA.Enabled = false;
            testObjectA.Enabled = true;

            Assert.True(testObjectA.Enabled);
            Assert.False(testObjectB.Enabled);
        }

        [Fact]
        public void Enabled_ReparentedToDisabledParent_ReturnsFalse()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "P2", null);

            testObjectC.Enabled = false;
            testObjectB.SetParent(testObjectA);

            Assert.True(testObjectB.Enabled);

            testObjectB.SetParent(testObjectC);

            Assert.False(testObjectB.Enabled);
        }

        [Fact]
        public void Enabled_ReparentedToEnabledParent_RestoresState()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "P2", null);

            testObjectA.Enabled = false;
            testObjectB.SetParent(testObjectA);

            Assert.False(testObjectB.Enabled);

            testObjectB.SetParent(testObjectC);

            Assert.True(testObjectB.Enabled);
        }

        [Fact]
        public void Enabled_RemovedFromDisabledParent_RestoresState()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectA.Enabled = false;
            testObjectB.SetParent(testObjectA);

            Assert.False(testObjectB.Enabled);

            testObjectB.SetParent(null);

            Assert.True(testObjectB.Enabled);
        }

        [Fact]
        public void Enabled_DisabledChild_DoesNotAffectParentOrSiblings()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectA);

            testObjectB.Enabled = false;

            Assert.True(testObjectA.Enabled);
            Assert.False(testObjectB.Enabled);
            Assert.True(testObjectC.Enabled);
        }

        [Fact]
        public void Dispose_SetsDisposedState()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.False(testObject.IsDisposed);

            testObject.Dispose();

            Assert.True(testObject.IsDisposed);
        }

        [Fact]
        public void Dispose_RemovesFromParent()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.SetParent(testObjectA);

            Assert.Contains(testObjectB, testObjectA.Children);

            testObjectB.Dispose();

            Assert.Null(testObjectB.Parent);
            Assert.DoesNotContain(testObjectB, testObjectA.Children);
        }

        [Fact]
        public void Dispose_InvokesOnDispose()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            Assert.Equal(0, testObject.DisposeCount);

            testObject.Dispose();

            Assert.Equal(1, testObject.DisposeCount);
        }

        [Fact]
        public void Dispose_CalledMultipleTimes_InvokesOnDisposeOnce()
        {
            TestSceneObject testObject = new TestSceneObject(0, "", null);

            testObject.Dispose();
            testObject.Dispose();

            Assert.Equal(1, testObject.DisposeCount);
        }

        [Fact]
        public void SetParent_DisposedSelf_ThrowsException()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectB.Dispose();

            Assert.Throws<ObjectDisposedException>(() => testObjectB.SetParent(testObjectA));
        }

        [Fact]
        public void SetParent_DisposedParent_ThrowsException()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);

            testObjectA.Dispose();

            Assert.Throws<ObjectDisposedException>(() => testObjectB.SetParent(testObjectA));
        }

        [Fact]
        public void MoveComponentUp_ChangesChildOrder()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectA);

            Assert.True(testObjectA.MoveChildUp(testObjectC));

            Assert.Equal(testObjectC, testObjectA.Children[0]);
            Assert.Equal(testObjectB, testObjectA.Children[1]);

            Assert.False(testObjectA.MoveChildUp(testObjectC));
        }

        [Fact]
        public void MoveComponentDown_ChangesChildOrder()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "C2", null);

            testObjectB.SetParent(testObjectA);
            testObjectC.SetParent(testObjectA);

            Assert.True(testObjectA.MoveChildDown(testObjectB));

            Assert.Equal(testObjectC, testObjectA.Children[0]);
            Assert.Equal(testObjectB, testObjectA.Children[1]);

            Assert.False(testObjectA.MoveChildDown(testObjectB));
        }

        [Fact]
        public void MoveComponent_UnknownChild_ReturnsFalse()
        {
            TestSceneObject testObjectA = new TestSceneObject(0, "P", null);
            TestSceneObject testObjectB = new TestSceneObject(1, "C", null);
            TestSceneObject testObjectC = new TestSceneObject(2, "", null);

            testObjectB.SetParent(testObjectA);

            Assert.False(testObjectA.MoveChildUp(testObjectC));
            Assert.False(testObjectA.MoveChildDown(testObjectC));

            Assert.Single(testObjectA.Children);
            Assert.Contains(testObjectB, testObjectA.Children);
        }
    }
}
