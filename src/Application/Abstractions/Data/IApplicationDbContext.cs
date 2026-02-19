using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<Hotel> Hotels { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
