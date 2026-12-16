// <copyright file="WorkOrderPartConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkOrderPart"/> to the Laravel table "eam_work_order_parts".</summary>
public sealed class WorkOrderPartConfiguration : IEntityTypeConfiguration<WorkOrderPart>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkOrderPart> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_work_order_parts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId).IsRequired();
        _ = builder.Property(e => e.ProductId).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(15, 4);
        _ = builder.Property(e => e.TotalCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.StockMovementId);
        _ = builder.Property(e => e.ConsumedByUserId);
        _ = builder.Property(e => e.ConsumedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenanceWorkOrder>().WithMany().HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkOrderId });
    }
}
