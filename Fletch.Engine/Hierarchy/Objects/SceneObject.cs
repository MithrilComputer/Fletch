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
        protected readonly List<T> children = new List<T>();

        public T? Parent { get; protected set; }

        public IReadOnlyList<T> Children => children;

        public bool IsRoot => Parent == null;

        public int ChildCount => children.Count;

        public bool Enabled
        {
            // Recursive solution, if it proves to be too inefficient then swap to caching later.
            get => enabled && (Parent?.Enabled ?? true);
            set => enabled = value;
        }

        private bool enabled = true;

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

                T? current = parent;

                while (current != null)
                {
                    if (ReferenceEquals(current, this))
                        return;

                    current = current.Parent;
                }
            }

            T self = (T)this;

            Parent?.children.Remove(self);

            Parent = parent;

            Parent?.children.Add(self);

            OnParentChanged();

            HostScene?.OnHierarchyChange(this);
        }

        public bool MoveChildUp(T Component)
        {
            int index = children.IndexOf(Component);

            if (index <= 0)
                return false;

            T temp = children[index - 1];

            children[index - 1] = children[index];

            children[index] = temp;

            return true;
        }

        public bool MoveChildDown(T Component)
        {
            int index = children.IndexOf(Component);

            if (index < 0 || index >= children.Count - 1)
                return false;

            T temp = children[index + 1];

            children[index + 1] = children[index];

            children[index] = temp;

            return true;
        }

        protected virtual void OnParentChanged() { }

        protected sealed override void OnDispose()
        {
            Parent?.children.Remove((T)this);

            Parent = null;

            OnObjectDispose();
        }

        protected virtual void OnObjectDispose() { }

        protected SceneObject(uint id, string name, Scene hostScene) : base(id, name, hostScene) {}
    }
}
