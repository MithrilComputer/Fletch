using System.Collections;

namespace Fletch.Core.Collections
{
    public readonly struct ReadOnlyList<T> : IReadOnlyList<T>
    {
        private readonly List<T> items;

        public ReadOnlyList(List<T> items)
        {
            this.items = items;
        }

        public int Count => items.Count;

        public T this[int index] => items[index];

        public List<T>.Enumerator GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return items.GetEnumerator();
        }
    }
}
