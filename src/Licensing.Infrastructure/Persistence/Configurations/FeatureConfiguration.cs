namespace Licensing.Infrastructure.Persistence.Configurations;

using Ardalis.GuardClauses;
using Licensing.Domain.Entities;
using Licensing.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Конфигурация EF Core для сущности Feature.
/// </summary>
public sealed class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("features");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .HasColumnName("id")
            .IsRequired();

        // Маппим backing field _planId напрямую на колонку plan_id (Guid)
        builder.Property<Guid>("_planId")
            .HasColumnName("plan_id")
            .IsRequired();

        // PlanId как игнорируемое свойство (синхронизируется через backing field с конвертером в getter/setter)
        builder.Ignore(f => f.PlanId);

        // Внешний ключ к Plan через backing field
        builder.HasOne<Plan>()
            .WithMany(p => p.Features)
            .HasForeignKey("_planId")
            .OnDelete(DeleteBehavior.Cascade);

        // FeatureKey как Value Object с использованием конвертера
        builder.Property(f => f.Key)
            .HasColumnName("key")
            .HasMaxLength(100)
            .IsRequired()
            .HasConversion(new FeatureKeyValueConverter());

        builder.Property(f => f.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(f => f.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(f => f.Limit)
            .HasColumnName("limit");

        builder.Property(f => f.IsUnlimited)
            .HasColumnName("is_unlimited")
            .IsRequired();

        // Индексы (используем backing field для PlanId)
        builder.HasIndex("_planId")
            .HasDatabaseName("idx_features_plan_id");

        builder.HasIndex(f => f.Key)
            .HasDatabaseName("idx_features_key");

        // Уникальный индекс по PlanId и Key
        builder.HasIndex("_planId", "Key")
            .IsUnique()
            .HasDatabaseName("idx_features_plan_key_unique");
    }
}
