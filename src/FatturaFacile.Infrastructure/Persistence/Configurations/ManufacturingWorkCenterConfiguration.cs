// <copyright file="ManufacturingWorkCenterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingWorkCenter"/> to mfg_work_centers.</summary>
public sealed class ManufacturingWorkCenterConfiguration : IEntityTypeConfiguration<ManufacturingWorkCenter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingWorkCenter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_work_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkCenterCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.DepartmentCode).HasMaxLength(50);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CapacityHoursPerDay).HasPrecision(6, 2);
        _ = builder.Property(e => e.EfficiencyRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.AvailabilityRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.HourlyCostRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.HourlyOverheadRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.HourlySetupCostRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.HourlyMachineRunCostRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ParentWorkCenterId);
        _ = builder.Property(e => e.ParallelCapacityUnits);
        _ = builder.Property(e => e.OeeTargetPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.AvailabilityTargetPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.PerformanceTargetPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.QualityTargetPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.DefaultQueueWaitMinutes);
        _ = builder.Property(e => e.DefaultMoveTimeMinutes);
        _ = builder.Property(e => e.AlternateWorkCenterIds);
        _ = builder.Property(e => e.WorkingCalendarId);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
