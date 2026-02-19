using System;
using System.Collections.Generic;
using System.Text;

namespace SharedKernel;

public sealed class PagedResponse<T>
{
    public int TotalCount { get; set; }
    public int TotalPagesCount { get; set; }
    public List<T> Items { get; set; } = [];
}
