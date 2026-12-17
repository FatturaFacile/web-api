// <copyright file="QmcWorkOrderTechnicianConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcWorkOrderTechnician"/>.</summary>
public sealed class QmcWorkOrderTechnicianConfiguration : IEntityTypeConfiguration<QmcWorkOrderTechnician>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcWorkOrderTechnician> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_work_order_technicians");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId);
        _ = builder.Property(e => e.UserId);
        _ = builder.HasIndex(e => new { e.WorkOrderId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
