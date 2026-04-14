namespace DataStructureLibrary.Graph;

public static class LinkedListExtension
{
    public static void RemoveAll<T>(this LinkedList<T> linkedList, Func<T, bool> predicate)
    {
        if (linkedList != null)
        {
            for (LinkedListNode<T> node = linkedList.First!; node != null; )
            {
                LinkedListNode<T> next = node.Next!;

                if (predicate(node.Value))
                {
                    linkedList.Remove(node);
                }
                node = next;
            }
        }
    }
}