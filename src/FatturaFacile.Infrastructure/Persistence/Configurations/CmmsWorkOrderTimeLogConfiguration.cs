// <copyright file="CmmsWorkOrderTimeLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsWorkOrderTimeLog"/>.</summary>
public sealed class CmmsWorkOrderTimeLogConfiguration : IEntityTypeConfiguration<CmmsWorkOrderTimeLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsWorkOrderTimeLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_work_order_time_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MaintenanceWorkOrder>().WithMany().HasForeignKey(e => e.WorkOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.WorkOrderId, e.UserId });
    }
}
