// <copyright file="QmcWorkOrderTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcWorkOrderTask"/>.</summary>
public sealed class QmcWorkOrderTaskConfiguration : IEntityTypeConfiguration<QmcWorkOrderTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcWorkOrderTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_work_order_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId);
        _ = builder.Property(e => e.Title).HasMaxLength(250).IsRequired();
        _ = builder.Property(e => e.IsRequired);
        _ = builder.Property(e => e.IsDone);
        _ = builder.Property(e => e.DoneBy);
        _ = builder.Property(e => e.DoneAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.HasIndex(e => new { e.TenantId, e.WorkOrderId });
    }
}
