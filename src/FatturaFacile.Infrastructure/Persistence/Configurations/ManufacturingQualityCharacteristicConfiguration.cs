// <copyright file="ManufacturingQualityCharacteristicConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingQualityCharacteristic"/>.</summary>
public sealed class ManufacturingQualityCharacteristicConfiguration : IEntityTypeConfiguration<ManufacturingQualityCharacteristic>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingQualityCharacteristic> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_quality_characteristics");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CharacteristicName).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.TargetValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.MinTolerance).HasPrecision(18, 4);
        _ = builder.Property(e => e.MaxTolerance).HasPrecision(18, 4);
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.InspectionMethod).HasMaxLength(100);
        _ = builder.HasIndex(e => new { e.TenantId, e.QualityPlanId });
    }
}
