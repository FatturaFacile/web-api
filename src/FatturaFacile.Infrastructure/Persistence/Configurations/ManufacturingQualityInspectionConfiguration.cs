// <copyright file="ManufacturingQualityInspectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingQualityInspection"/>.</summary>
public sealed class ManufacturingQualityInspectionConfiguration : IEntityTypeConfiguration<ManufacturingQualityInspection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingQualityInspection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_quality_inspections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InspectionNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.InspectionPoint).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.QuantityInspected).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityAccepted).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityRejected).HasPrecision(18, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId, e.InspectedAt });
    }
}
