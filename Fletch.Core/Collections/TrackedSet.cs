using System.Runtime.InteropServices;

namespace Fletch.Core.Collections
{
    public sealed class TrackedSet<T> where T : class
    {
        private readonly List<T> items = new List<T>();
        private readonly HashSet<T> set = new HashSet<T>();
        private readonly HashSet<T> pendingAdds = new HashSet<T>();
        private readonly HashSet<T> pendingRemoves = new HashSet<T>();

        /// <summary>
        /// The current items in the tracked set. Do not modify this list directly; use MarkToAdd and MarkToRemove instead.
        /// </summary>
        public ReadOnlySpan<T> Items => CollectionsMarshal.AsSpan(items);

        /// <summary>
        /// The Items that will be removed on refresh.
        /// </summary>
        public IReadOnlySet<T> PendingRemoves => pendingRemoves;

        /// <summary>
        /// The items that will be added on refresh.
        /// </summary>
        public IReadOnlySet<T> PendingAdds => pendingAdds;

        /// <summary>
        /// Marks an item for addition to the tracked set.
        /// </summary>
        public void MarkToAdd(T item)
        {
            if (item == null) return;
            if (!set.Add(item)) return;
            if (pendingRemoves.Remove(item)) return;

            pendingAdds.Add(item);
        }

        /// <summary>
        /// Marks an item for removal from the tracked set.
        /// </summary>
        public void MarkToRemove(T item)
        {
            if (item == null) return;
            if (!set.Remove(item)) return;
            if (pendingAdds.Remove(item)) return;

            pendingRemoves.Add(item);
        }

        /// <summary>
        /// Refreshes the tracked set by applying all pending additions and removals.
        /// </summary>
        public void Refresh()
        {
            foreach (T item in pendingAdds)
                items.Add(item);

            foreach (T item in pendingRemoves)
                items.Remove(item);

            pendingAdds.Clear();
            pendingRemoves.Clear();
        }

        /// <summary>
        /// Sorts the internal list of items from a comparison method.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public void Sort(Comparison<T> comparison)
        {
            if (comparison == null) throw new ArgumentNullException(nameof(comparison));
            items.Sort(comparison);
        }

        /// <summary>
        /// Removes somthing from the set imediately. Dont use unless you know what your doing.
        /// </summary>
        public void RemoveImmediate(T item)
        {
            items.Remove(item);
            set.Remove(item);
            pendingAdds.Remove(item);
            pendingRemoves.Remove(item);
        }

        /// <summary>
        /// Adds somthing to the set imediately. Dont use unless you know what your doing.
        /// </summary>
        public void AddImediate(T item)
        {
            if(!items.Contains(item))
                items.Add(item);

            set.Add(item);

            pendingAdds.Remove(item);
            pendingRemoves.Remove(item);
        }

        // Clears the collections
        public void Clear()
        {
            items.Clear();
            pendingAdds.Clear();
            pendingRemoves.Clear();
            set.Clear();
        }
    }
}
