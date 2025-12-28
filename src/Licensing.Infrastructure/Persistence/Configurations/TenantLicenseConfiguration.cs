namespace Licensing.Infrastructure.Persistence.Configurations;

using Ardalis.GuardClauses;
using Licensing.Domain.Entities;
using Licensing.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkTrack.Data.EntityFrameworkCore;

/// <summary>
/// Конфигурация EF Core для сущности TenantLicense.
/// </summary>
public sealed class TenantLicenseConfiguration : IEntityTypeConfiguration<TenantLicense>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TenantLicense> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("tenant_licenses");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(l => l.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired()
            .HasConversion(new TenantIdValueConverter());

        builder.Property(l => l.PlanId)
            .HasColumnName("plan_id")
            .HasConversion(new PlanIdNullableValueConverter());

        builder.Property(l => l.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion(new LicenseStatusValueConverter());

        builder.Property(l => l.TrialEndsAt)
            .HasColumnName("trial_ends_at");

        builder.Property(l => l.ExpiresAt)
            .HasColumnName("expires_at");

        builder.Property(l => l.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(l => l.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // Аудит
        builder.EnableWorkTrackAudit();

        // Индексы
        builder.HasIndex(l => l.TenantId)
            .IsUnique()
            .HasDatabaseName("idx_tenant_licenses_tenant_id");

        builder.HasIndex(l => l.Status)
            .HasDatabaseName("idx_tenant_licenses_status");

        builder.HasIndex(l => l.PlanId)
            .HasDatabaseName("idx_tenant_licenses_plan_id");

        builder.HasIndex(l => new { l.TenantId, l.Status })
            .HasDatabaseName("idx_tenant_licenses_tenant_status");
    }
}
