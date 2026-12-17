// <copyright file="CmmsWorkOrderDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsWorkOrderDetail"/>.</summary>
public sealed class CmmsWorkOrderDetailConfiguration : IEntityTypeConfiguration<CmmsWorkOrderDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsWorkOrderDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_work_order_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId).IsRequired();
        _ = builder.Property(e => e.CycleKey).HasMaxLength(160);
        _ = builder.Property(e => e.WaitingReason).HasMaxLength(5000);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedToUserId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenanceWorkOrder>().WithMany().HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.WorkOrderId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.CycleKey }).IsUnique().HasFilter("cycle_key IS NOT NULL AND deleted_at IS NULL");
    }
}
