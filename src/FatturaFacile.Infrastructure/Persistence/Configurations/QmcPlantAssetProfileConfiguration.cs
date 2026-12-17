// <copyright file="QmcPlantAssetProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcPlantAssetProfile"/>.</summary>
public sealed class QmcPlantAssetProfileConfiguration : IEntityTypeConfiguration<QmcPlantAssetProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcPlantAssetProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_plant_asset_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId);
        _ = builder.Property(e => e.Criticality).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.OperationalStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NodeType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Manufacturer).HasMaxLength(160);
        _ = builder.Property(e => e.Model).HasMaxLength(160);
        _ = builder.Property(e => e.OperatingHours).HasPrecision(14, 2);
        _ = builder.Property(e => e.CycleCount);
        _ = builder.Property(e => e.HoursMeterCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SpareParts);
        _ = builder.Property(e => e.TechnicalSpecs);
        _ = builder.HasIndex(e => e.AssetId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.OperationalStatus });
    }
}
