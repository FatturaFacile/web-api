// <copyright file="ManufacturingJobCardConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingJobCard"/>.</summary>
public sealed class ManufacturingJobCardConfiguration : IEntityTypeConfiguration<ManufacturingJobCard>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingJobCard> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_shop_floor_executions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExecutionNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ProductionOrderId);
        _ = builder.Property(e => e.ProductionOrderOperationId);
        _ = builder.Property(e => e.WorkCenterId);
        _ = builder.Property(e => e.OperatorId);
        _ = builder.Property(e => e.MachineId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GoodUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScrapUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.DowntimeMinutes).HasPrecision(18, 2);
        _ = builder.Property(e => e.DowntimeReason).HasMaxLength(5000);
        _ = builder.Property(e => e.ConfirmationId);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductionOrderOperationId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkCenterId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ExecutionNumber }).IsUnique();
    }
}
