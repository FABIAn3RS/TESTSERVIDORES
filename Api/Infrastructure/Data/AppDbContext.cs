using Api.Application.Common.Data;
using Api.Domain.Entities;
using Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Data;

public class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .HasMaxLength(150)
                .IsRequired();

            // Mapeo del Objeto de Valor Sku (Vogen)
            entity.Property(p => p.Sku)
                .HasConversion<Sku.EfCoreValueConverter>()
                .HasColumnName("Sku")
                .HasMaxLength(50)
                .IsRequired();

            // Mapeo del Objeto de Valor PriceAmount (Vogen)
            entity.Property(p => p.PriceAmount)
                .HasConversion<MoneyAmount.EfCoreValueConverter>()
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();

            // Mapeo del Objeto de Valor PriceCurrency (Vogen)
            entity.Property(p => p.PriceCurrency)
                .HasConversion<Currency.EfCoreValueConverter>()
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        // Configuración de la entidad User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.LastName)
                .HasMaxLength(100)
                .IsRequired();

            // Mapeo del Objeto de Valor Email (Vogen)
            entity.Property(u => u.Email)
                .HasConversion<Email.EfCoreValueConverter>()
                .HasColumnName("Email")
                .HasMaxLength(255)
                .IsRequired();

            entity.HasIndex(u => u.Email).IsUnique();
        });
    }
}
