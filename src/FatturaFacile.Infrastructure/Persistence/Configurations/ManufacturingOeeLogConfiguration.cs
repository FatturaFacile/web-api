// <copyright file="ManufacturingOeeLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingOeeLog"/>.</summary>
public sealed class ManufacturingOeeLogConfiguration : IEntityTypeConfiguration<ManufacturingOeeLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingOeeLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_oee_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.PlannedDowntimeMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.UnplannedDowntimeMinutes).HasPrecision(18, 3);
        _ = builder.Property(e => e.LossCategory).HasMaxLength(30);
        _ = builder.Property(e => e.GoodUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrapUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReworkUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.Notes).HasMaxLength(5000);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId, e.PeriodStart });
    }
}
