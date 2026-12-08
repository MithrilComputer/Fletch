using Fletch.Core.Collections;

namespace Fletch.UnitTests.Core.Collections
{
    public class TrackedSetTests
    {
        [Fact]
        public void Adding_Deferred_Until_Refresh()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);

            Assert.Empty(stringSet.Items.ToArray());
            Assert.Contains(item, stringSet.PendingAdds);

            stringSet.Refresh();

            Assert.Empty(stringSet.PendingAdds);
            Assert.Contains(item, stringSet.Items.ToArray());
        }

        [Fact]
        public void Removing_Deferred_Until_Refresh()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.Refresh();

            stringSet.MarkToRemove(item);

            Assert.Contains(item, stringSet.Items.ToArray());
            Assert.Contains(item, stringSet.PendingRemoves);

            stringSet.Refresh();

            Assert.Empty(stringSet.Items.ToArray());
            Assert.Empty(stringSet.PendingRemoves);
        }

        [Fact]
        public void Duplicate_Additions_Prevented()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.MarkToAdd(item);

            Assert.Single(stringSet.PendingAdds);

            stringSet.Refresh();

            Assert.Single(stringSet.Items.ToArray());

            stringSet.MarkToAdd(item);
            stringSet.Refresh();

            Assert.Single(stringSet.Items.ToArray());
        }

        [Fact]
        public void Adding_Then_Removing_Before_Refresh()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.MarkToRemove(item);

            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            stringSet.Refresh();

            Assert.Empty(stringSet.Items.ToArray());
        }

        [Fact]
        public void Removing_Then_Adding_Before_Refresh()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.Refresh();

            stringSet.MarkToRemove(item);
            stringSet.MarkToAdd(item);

            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            stringSet.Refresh();

            Assert.Single(stringSet.Items.ToArray());
            Assert.Contains(item, stringSet.Items.ToArray());
        }

        [Fact]
        public void Immediate_Removal()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.Refresh();

            stringSet.RemoveImmediate(item);

            Assert.Empty(stringSet.Items.ToArray());
            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            stringSet.MarkToAdd(item);
            stringSet.RemoveImmediate(item);
            stringSet.Refresh();

            Assert.Empty(stringSet.Items.ToArray());
        }

        [Fact]
        public void Readding_Immediately_Removed_Items()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);
            stringSet.Refresh();

            stringSet.RemoveImmediate(item);
            stringSet.MarkToAdd(item);

            Assert.Contains(item, stringSet.PendingAdds);

            stringSet.Refresh();

            Assert.Single(stringSet.Items.ToArray());
            Assert.Contains(item, stringSet.Items.ToArray());
        }

        [Fact]
        public void Clear_All_Collections()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item1 = "TestString1";
            string item2 = "TestString2";
            string item3 = "TestString3";

            stringSet.MarkToAdd(item1);
            stringSet.MarkToAdd(item2);
            stringSet.Refresh();

            stringSet.MarkToRemove(item1);
            stringSet.MarkToAdd(item3);

            stringSet.Clear();

            Assert.Empty(stringSet.Items.ToArray());
            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            stringSet.MarkToAdd(item1);
            stringSet.MarkToAdd(item2);
            stringSet.MarkToAdd(item3);
            stringSet.Refresh();

            Assert.Equal(3, stringSet.Items.Length);
        }

        [Fact]
        public void Pending_Collections_Cleared_After_Refresh()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item1 = "TestString1";
            string item2 = "TestString2";

            stringSet.MarkToAdd(item1);
            stringSet.Refresh();

            stringSet.MarkToAdd(item2);
            stringSet.MarkToRemove(item1);

            stringSet.Refresh();

            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            Assert.DoesNotContain(item1, stringSet.Items.ToArray());
            Assert.Contains(item2, stringSet.Items.ToArray());
        }

        [Fact]
        public void Repeated_Refresh_Calls()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();
            string item = "TestString";

            stringSet.MarkToAdd(item);

            stringSet.Refresh();
            stringSet.Refresh();
            stringSet.Refresh();

            Assert.Single(stringSet.Items.ToArray());
            Assert.Contains(item, stringSet.Items.ToArray());

            stringSet.MarkToRemove(item);

            stringSet.Refresh();
            stringSet.Refresh();
            stringSet.Refresh();

            Assert.Empty(stringSet.Items.ToArray());
        }

        [Fact]
        public void Sorting()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();

            stringSet.MarkToAdd("C");
            stringSet.MarkToAdd("A");
            stringSet.MarkToAdd("B");

            stringSet.Refresh();

            stringSet.Sort(string.CompareOrdinal);

            Assert.Equal("A", stringSet.Items[0]);
            Assert.Equal("B", stringSet.Items[1]);
            Assert.Equal("C", stringSet.Items[2]);

            stringSet.Sort((a, b) => string.CompareOrdinal(b, a));

            Assert.Equal("C", stringSet.Items[0]);
            Assert.Equal("B", stringSet.Items[1]);
            Assert.Equal("A", stringSet.Items[2]);
        }

        [Fact]
        public void Null_Item_Handling()
        {
            TrackedSet<string> stringSet = new TrackedSet<string>();

            stringSet.MarkToAdd(null!);
            stringSet.MarkToRemove(null!);

            Assert.Empty(stringSet.PendingAdds);
            Assert.Empty(stringSet.PendingRemoves);

            stringSet.Refresh();

            Assert.Empty(stringSet.Items.ToArray());
        }
    }
}