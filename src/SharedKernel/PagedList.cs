using System.Collections;

namespace SharedKernel;

public class PagedList<T>(IEnumerable<T> items, int itemsCount, int pageSize) : IReadOnlyList<T>
{
    private readonly IList<T> _subset= items as IList<T> ?? [..items];
    public int Count => _subset.Count;
    public int TotalCount { get; } = itemsCount;
    public int TotalPagesCount { get; } = (int)Math.Ceiling(itemsCount / (double)pageSize);
    public T this[int index] => _subset[index];
    public IEnumerator<T> GetEnumerator() => _subset.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _subset.GetEnumerator();
}
