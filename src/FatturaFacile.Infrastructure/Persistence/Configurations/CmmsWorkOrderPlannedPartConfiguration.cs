// <copyright file="CmmsWorkOrderPlannedPartConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsWorkOrderPlannedPart"/>.</summary>
public sealed class CmmsWorkOrderPlannedPartConfiguration : IEntityTypeConfiguration<CmmsWorkOrderPlannedPart>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsWorkOrderPlannedPart> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_work_order_planned_parts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId).IsRequired();
        _ = builder.Property(e => e.ProductId).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.QuantityConsumed).HasPrecision(14, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenanceWorkOrder>().WithMany().HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkOrderId });
    }
}
