// <copyright file="CmmsWorkOrderTaskDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsWorkOrderTaskDetail"/>.</summary>
public sealed class CmmsWorkOrderTaskDetailConfiguration : IEntityTypeConfiguration<CmmsWorkOrderTaskDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsWorkOrderTaskDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_work_order_task_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaskId).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.TaskType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(30);
        _ = builder.Property(e => e.MinValue).HasPrecision(16, 4);
        _ = builder.Property(e => e.MaxValue).HasPrecision(16, 4);
        _ = builder.Property(e => e.ResultValue).HasPrecision(16, 4);
        _ = builder.Property(e => e.ResultText).HasMaxLength(5000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<QmcWorkOrderTask>().WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TaskId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
