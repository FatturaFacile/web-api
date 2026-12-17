// <copyright file="ManufacturingNonConformanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingNonConformance"/>.</summary>
public sealed class ManufacturingNonConformanceConfiguration : IEntityTypeConfiguration<ManufacturingNonConformance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingNonConformance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_quality_non_conformances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NcNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DefectType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Disposition).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CorrectiveAction).HasMaxLength(5000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.Severity });
    }
}
