using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Common.Data;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

