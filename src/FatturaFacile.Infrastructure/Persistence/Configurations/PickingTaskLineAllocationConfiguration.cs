// <copyright file="PickingTaskLineAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingTaskLineAllocation"/> to "picking_task_line_allocations".
/// </summary>
public sealed class PickingTaskLineAllocationConfiguration : IEntityTypeConfiguration<PickingTaskLineAllocation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingTaskLineAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_task_line_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PickingTaskLineId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.SalesOrderItemId);
        _ = builder.Property(e => e.PickingWaveOrderId);
        _ = builder.Property(e => e.TargetCartSlotId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityPicked).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PickingTaskLine>().WithMany().HasForeignKey(e => e.PickingTaskLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PickingTaskLineId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
