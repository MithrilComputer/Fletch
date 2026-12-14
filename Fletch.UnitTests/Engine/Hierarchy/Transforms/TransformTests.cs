using Fletch.Engine.Hierarchy.Transforms;
using System.Numerics;

namespace Fletch.UnitTests.Engine.Hierarchy.Transforms
{
    public class TransformTests
    {
        [Fact]
        public void Constructor_AssignsParent()
        {
            Transform transformA = new Transform(null);
            Transform transformB = new Transform(transformA);

            Assert.Null(transformA.Parent);
            Assert.Equal(transformA, transformB.Parent);
        }

        [Fact]
        public void Constructor_AssignsDefaultTransformValues()
        {
            Transform transform = new Transform(null);

            Assert.Equal(Vector2.Zero, transform.LocalPosition);
            Assert.Equal(Vector2.One, transform.LocalScale);
            Assert.Equal(0f, transform.LocalRotation.Radians);
        }

        [Fact]
        public void SetParent_NewParent_UpdatesParent()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);
            Transform testTransformC = new Transform(null);

            Assert.Same(testTransformA, testTransformB.Parent);

            testTransformB.SetParent(testTransformC);

            Assert.Same(testTransformC, testTransformB.Parent);
        }

        [Fact]
        public void SetParent_Null_RemovesParent()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);

            Assert.Same(testTransformA, testTransformB.Parent);

            testTransformB.SetParent(null);

            Assert.Null(testTransformB.Parent);
        }

        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(10f, 20f)]
        [InlineData(-5f, 15f)]
        [InlineData(-20f, -30f)]
        [InlineData(1.5f, 2.5f)]
        public void WorldPosition_NoParent_EqualsLocalPosition(float x, float y)
        {
            Transform testTransform = new Transform(null);

            testTransform.LocalPosition = new Vector2(x, y);

            Assert.Equal(testTransform.LocalPosition, testTransform.WorldPosition);
        }

        [Fact]
        public void WorldPosition_TranslatedParent_InheritsTranslation()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);

            testTransformA.LocalPosition = new Vector2(10, 20);
            testTransformB.LocalPosition = new Vector2(5, 10);

            Assert.Equal(new Vector2(15, 30), testTransformB.WorldPosition);
        }

        [Fact]
        public void WorldPosition_ScaledParent_InheritsScale()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);

            testTransformA.LocalScale = new Vector2(2, 3);
            testTransformB.LocalPosition = new Vector2(5, 10);

            Assert.Equal(new Vector2(10, 30), testTransformB.WorldPosition);
        }

        [Fact]
        public void WorldPosition_RotatedParent_InheritsRotation()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);

            testTransformA.LocalRotation.SetDegrees(90);
            testTransformB.LocalPosition = new Vector2(10, 0);

            Assert.Equal(0f, testTransformB.WorldPosition.X, 4);
            Assert.Equal(10f, testTransformB.WorldPosition.Y, 4);
        }

        [Fact]
        public void WorldPosition_NestedHierarchy_InheritsAncestorTransforms()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);
            Transform testTransformC = new Transform(testTransformB);

            testTransformA.LocalPosition = new Vector2(10, 20);
            testTransformA.LocalScale = new Vector2(2, 2);
            testTransformA.LocalRotation.SetDegrees(90);

            testTransformB.LocalPosition = new Vector2(5, 0);
            testTransformC.LocalPosition = new Vector2(5, 0);

            Assert.Equal(10f, testTransformC.WorldPosition.X, 4);
            Assert.Equal(40f, testTransformC.WorldPosition.Y, 4);
        }

        [Theory]
        [InlineData(0f, 0f, 1f, 1f, 0f)]
        [InlineData(10f, 20f, 2f, 3f, 90f)]
        [InlineData(-5f, 15f, 3f, 2f, 45f)]
        [InlineData(-20f, -30f, 0.5f, 0.5f, 180f)]
        [InlineData(1.5f, 2.5f, 1.5f, 2.5f, 270f)]
        public void WorldTransform_NoParent_EqualsLocalTransform(float x, float y, float scaleX, float scaleY, float rotation)
        {
            Transform testTransform = new Transform(null);

            testTransform.LocalPosition = new Vector2(x, y);
            testTransform.LocalScale = new Vector2(scaleX, scaleY);
            testTransform.LocalRotation.SetDegrees(rotation);

            Assert.Equal(testTransform.LocalPosition, testTransform.WorldPosition);
            Assert.Equal(testTransform.LocalScale, testTransform.WorldScale);
            Assert.Equal(testTransform.LocalRotation.Degrees, testTransform.WorldRotation.Degrees);
        }

        [Fact]
        public void WorldTransform_NestedHierarchy_InheritsScaleAndRotation()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);
            Transform testTransformC = new Transform(testTransformB);

            testTransformA.LocalScale = new Vector2(2, 3);
            testTransformB.LocalScale = new Vector2(4, 5);
            testTransformC.LocalScale = new Vector2(0.5f, 2);

            testTransformA.LocalRotation.SetDegrees(30);
            testTransformB.LocalRotation.SetDegrees(45);
            testTransformC.LocalRotation.SetDegrees(15);

            Assert.Equal(new Vector2(4, 30), testTransformC.WorldScale);
            Assert.Equal(90f, testTransformC.WorldRotation.Degrees, 4);
        }

        [Fact]
        public void LocalMatrix_CombinedTransform_AppliesScaleRotationTranslation()
        {
            Transform testTransform = new Transform(null);

            testTransform.LocalPosition = new Vector2(10, 20);
            testTransform.LocalScale = new Vector2(2, 3);
            testTransform.LocalRotation.SetDegrees(90);

            Vector2 point = new Vector2(1, 2);

            Vector2 result = Vector2.Transform(point, testTransform.LocalMatrix);

            Assert.Equal(4f, result.X, 4);
            Assert.Equal(22f, result.Y, 4);
        }

        [Fact]
        public void WorldMatrix_NestedHierarchy_CombinesTransforms()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);
            Transform testTransformC = new Transform(testTransformB);

            testTransformA.LocalPosition = new Vector2(10, 20);
            testTransformA.LocalScale = new Vector2(2, 3);
            testTransformA.LocalRotation.SetDegrees(90);

            testTransformB.LocalPosition = new Vector2(5, 0);
            testTransformB.LocalScale = new Vector2(1, 2);

            testTransformC.LocalPosition = new Vector2(1, 2);
            testTransformC.LocalScale = new Vector2(2, 1);
            testTransformC.LocalRotation.SetDegrees(90);

            Vector2 point = new Vector2(1, 0);

            Vector2 result = Vector2.Transform(point, testTransformC.WorldMatrix);

            Assert.Equal(-14f, result.X, 4);
            Assert.Equal(32f, result.Y, 4);
        }

        [Fact]
        public void SetParent_NewParent_PreservesLocalTransform()
        {
            Transform testTransformA = new Transform(null);
            Transform testTransformB = new Transform(testTransformA);
            Transform testTransformC = new Transform(null);

            testTransformB.LocalPosition = new Vector2(5, 10);
            testTransformB.LocalScale = new Vector2(2, 3);
            testTransformB.LocalRotation.SetDegrees(45);

            testTransformB.SetParent(testTransformC);

            Assert.Equal(new Vector2(5, 10), testTransformB.LocalPosition);
            Assert.Equal(new Vector2(2, 3), testTransformB.LocalScale);
            Assert.Equal(45f, testTransformB.LocalRotation.Degrees, 4);
        }
    }
}
