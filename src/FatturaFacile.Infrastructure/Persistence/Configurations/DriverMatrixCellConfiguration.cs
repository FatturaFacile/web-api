// <copyright file="DriverMatrixCellConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DriverMatrixCell"/> to the Laravel table "cost_center_driver_matrices".</summary>
public sealed class DriverMatrixCellConfiguration : IEntityTypeConfiguration<DriverMatrixCell>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DriverMatrixCell> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cost_center_driver_matrices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PeriodYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.SourceCostCenterId);
        _ = builder.Property(e => e.TargetCostCenterId);
        _ = builder.Property(e => e.DriverId);
        _ = builder.Property(e => e.DriverQuantity).HasPrecision(18, 6);
        _ = builder.Property(e => e.AllocationPercentage).HasPrecision(9, 4);
        _ = builder.Property(e => e.IsOverride);
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodYear, e.PeriodMonth });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
