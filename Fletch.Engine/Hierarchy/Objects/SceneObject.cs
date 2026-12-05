using Fletch.Engine.Systems.Scenes;

namespace Fletch.Engine.Hierarchy.Objects
{
    public abstract class SceneObject
    {
        public string Name { get; set; }

        public uint ID { get; internal set; }

        protected Scene HostScene { get; }

        public bool IsDisposed { get; private set; }

        protected SceneObject(uint id, string name, Scene hostScene)
        {
            ID = id;
            Name = name;
            HostScene = hostScene;
        }

        public abstract void Destroy();

        internal void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;

            OnDispose();
        }

        protected virtual void OnDispose() { }
    }


    public abstract class SceneObject<T> : SceneObject where T : SceneObject<T>
    {
        protected readonly List<T> children = new();

        public T? Parent { get; protected set; }

        public IReadOnlyList<T> Children => children;

        public bool IsRoot => Parent == null;

        public int ChildCount => children.Count;

        public void SetParent(T? parent)
        {
            ObjectDisposedException.ThrowIf(IsDisposed, this);

            if (Parent == parent)
                return;

            if (parent != null)
            {
                ObjectDisposedException.ThrowIf(parent.IsDisposed, parent);

                if (parent.HostScene != HostScene)
                    throw new InvalidOperationException("Cannot parent objects across scenes.");
            }

            T self = (T)this;

            Parent?.children.Remove(self);

            Parent = parent;

            Parent?.children.Add(self);

            OnParentChanged();

            HostScene.OnHierarchyChange(this);
        }

        protected virtual void OnParentChanged() { }

        protected SceneObject(uint id, string name, Scene hostScene) : base(id, name, hostScene) {}
    }
}
