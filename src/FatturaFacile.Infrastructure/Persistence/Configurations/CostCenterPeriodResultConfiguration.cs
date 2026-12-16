// <copyright file="CostCenterPeriodResultConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CostCenterPeriodResult"/> to the Laravel table "cost_center_period_results".</summary>
public sealed class CostCenterPeriodResultConfiguration : IEntityTypeConfiguration<CostCenterPeriodResult>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CostCenterPeriodResult> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_center_period_results");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.PrimaryFixedCosts).HasPrecision(18, 4);
        _ = builder.Property(e => e.PrimaryVariableCosts).HasPrecision(18, 4);
        _ = builder.Property(e => e.KalkulatorischeCosts).HasPrecision(18, 4);
        _ = builder.Property(e => e.SecondaryReceivedCosts).HasPrecision(18, 4);
        _ = builder.Property(e => e.SecondaryCededCosts).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalAllocatedCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualHours).HasPrecision(18, 6);
        _ = builder.Property(e => e.StandardHoursAllowed).HasPrecision(18, 6);
        _ = builder.Property(e => e.CapacityNormalHours).HasPrecision(18, 6);
        _ = builder.Property(e => e.ActualHourlyRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.StandardHourlyRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.PriceVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.EfficiencyVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.VolumeAbsorptionVariance).HasPrecision(18, 4);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasIndex(e => e.CostCenterId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
