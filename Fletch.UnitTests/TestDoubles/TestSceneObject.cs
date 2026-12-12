using Fletch.Engine.Hierarchy.Objects;
using Fletch.Engine.Systems.Scenes;

namespace Fletch.UnitTests.TestDoubles
{
    internal sealed class TestSceneObject : SceneObject<TestSceneObject>
    {
        public int ParentChangedCount { get; private set; }

        public int DisposeCount { get; private set; }

        public TestSceneObject(uint id, string name, Scene scene) : base(id, name, scene)
        {



        }

        protected override void OnParentChanged()
        {
            ParentChangedCount++;
        }

        protected override void OnObjectDispose()
        {
            DisposeCount++;
        }

        public override void Destroy()
        {



        }
    }
}
