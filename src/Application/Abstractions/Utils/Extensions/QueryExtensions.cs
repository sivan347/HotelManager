using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions.Utils.Extensions;

/// PSEUDOCODE / PLAN:
/// 1. Validate `source` is not null.
/// 2. If `source` implements `ICollection<TSource>` (or `IReadOnlyCollection<TSource>`),
///    - get `itemsCount` from the collection's `Count` property (no enumeration).
///    - if count is 0, return empty `PagedList`.
///    - otherwise `Skip`/`Take` directly on the collection and return paged result.
/// 3. If `source` does NOT implement a collection interface:
///    - materialize the sequence once into a `List<TSource>` (`ToList()`).
///    - use the list's `Count` and `Skip`/`Take` on the list (only a single enumeration).
/// 4. This avoids multiple enumerations of the original `IEnumerable<TSource>`
///    and fixes CA1851.
/// 5. Keep the method signature unchanged and do not introduce unrelated changes.

public static class QueryExtensions
{
    public static PagedList<TSource> ToPagedListSafeAsync<TSource>(
        this IEnumerable<TSource> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);

        // Fast path when source already exposes a Count without enumeration
        if (source is ICollection<TSource> collection)
        {
            int itemsCount = collection.Count;
            if (itemsCount == 0)
            {
                return new PagedList<TSource>(Array.Empty<TSource>(), 0, pageSize);
            }

            var result = collection
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedList<TSource>(result, itemsCount, pageSize);
        }

        // Otherwise materialize once to avoid multiple enumerations
        var buffer = source.ToList();
        int bufferCount = buffer.Count;
        if (bufferCount == 0)
        {
            return new PagedList<TSource>([], 0, pageSize);
        }

        var page = buffer
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedList<TSource>(page, bufferCount, pageSize);
    }
}
