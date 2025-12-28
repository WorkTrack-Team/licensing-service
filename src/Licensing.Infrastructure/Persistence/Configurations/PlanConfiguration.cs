namespace Licensing.Infrastructure.Persistence.Configurations;

using Ardalis.GuardClauses;
using Licensing.Domain.Entities;
using Licensing.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Конфигурация EF Core для сущности Plan.
/// </summary>
public sealed class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("plans");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired()
            .HasConversion(new PlanNameValueConverter());

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(p => p.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Связь с фичами настроена через навигационное свойство
        // Внешний ключ PlanId в Feature маппится на Guid через HasConversion

        // Индексы
        builder.HasIndex(p => p.Name)
            .HasDatabaseName("idx_plans_name");

        builder.HasIndex(p => p.IsActive)
            .HasDatabaseName("idx_plans_is_active");
    }
}
