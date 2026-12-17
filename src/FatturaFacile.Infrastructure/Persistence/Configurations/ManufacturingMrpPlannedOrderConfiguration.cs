// <copyright file="ManufacturingMrpPlannedOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMrpPlannedOrder"/>.</summary>
public sealed class ManufacturingMrpPlannedOrderConfiguration : IEntityTypeConfiguration<ManufacturingMrpPlannedOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMrpPlannedOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mrp_planned_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlannedOrderNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.MrpRunId);
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.OrderType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.NetRequirement).HasPrecision(15, 4);
        _ = builder.Property(e => e.BomLevel);
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.BomId);
        _ = builder.Property(e => e.RoutingId);
        _ = builder.Property(e => e.ConvertedOrderId);
        _ = builder.Property(e => e.ProcurementDocumentType).HasMaxLength(100);
        _ = builder.Property(e => e.ProcurementDocumentId);
        _ = builder.Property(e => e.ConvertedBy);
        _ = builder.Property(e => e.ConvertedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlannedOrderNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.MrpRunId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
