// <copyright file="AnalyticalCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AnalyticalCenter"/> to the Laravel table "analytical_centers".</summary>
public sealed class AnalyticalCenterConfiguration : IEntityTypeConfiguration<AnalyticalCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AnalyticalCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.NameTranslationsJson).HasColumnName("name_translations");
        _ = builder.Property(e => e.CenterType).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Path).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.Depth);
        _ = builder.Property(e => e.ManagerUserId);
        _ = builder.Property(e => e.ManagerName).HasMaxLength(160);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.DefaultProfitCenterId);
        _ = builder.Property(e => e.DefaultProjectId);
        _ = builder.Property(e => e.DefaultProductLineId);
        _ = builder.Property(e => e.DefaultCostElementType).HasMaxLength(24);
        _ = builder.Property(e => e.MetadataJson).HasColumnName("metadata");
        _ = builder.HasIndex(e => e.ParentId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.CenterType, e.IsActive });
    }
}
