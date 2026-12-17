// <copyright file="ManufacturingMachineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMachine"/>.</summary>
public sealed class ManufacturingMachineConfiguration : IEntityTypeConfiguration<ManufacturingMachine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMachine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_machine_centers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MachineCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.AssetId);
        _ = builder.Property(e => e.MaintenanceScheduleId);
        _ = builder.Property(e => e.Manufacturer).HasMaxLength(120);
        _ = builder.Property(e => e.Model).HasMaxLength(120);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(120);
        _ = builder.Property(e => e.IsIndustria40Enabled).HasColumnName("is_industria_40_enabled");
        _ = builder.Property(e => e.IsTransizione50Enabled).HasColumnName("is_transizione_50_enabled");
        _ = builder.Property(e => e.TelemetryDeviceId).HasMaxLength(120);
        _ = builder.Property(e => e.TelemetryKeyHash).HasMaxLength(64);
        _ = builder.Property(e => e.TelemetryStatus).HasMaxLength(20);
        _ = builder.Property(e => e.TelemetryLastSeenAt);
        _ = builder.Property(e => e.IdealCycleTimeSecondsPerUnit).HasPrecision(10, 4);
        _ = builder.Property(e => e.ParallelCapacityUnits);
        _ = builder.Property(e => e.EfficiencyFactorPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.HourlyMachineRunCostRateOverride).HasPrecision(18, 4);
        _ = builder.Property(e => e.PowerKw).HasPrecision(8, 2);
        _ = builder.Property(e => e.HourlyRate).HasPrecision(18, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.MesProfile).HasMaxLength(8000);
        _ = builder.HasIndex(e => new { e.TenantId, e.MachineCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId });
    }
}
