// <copyright file="QmcWorkOrderDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcWorkOrderDetail"/>.</summary>
public sealed class QmcWorkOrderDetailConfiguration : IEntityTypeConfiguration<QmcWorkOrderDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcWorkOrderDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_work_order_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WorkOrderId);
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ExtendedStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FailureCode).HasMaxLength(60);
        _ = builder.Property(e => e.Symptom);
        _ = builder.Property(e => e.Cause);
        _ = builder.Property(e => e.Remedy);
        _ = builder.Property(e => e.NcrId);
        _ = builder.Property(e => e.ConditionRuleId);
        _ = builder.Property(e => e.StopsAsset);
        _ = builder.Property(e => e.ManualDowntimeMinutes);
        _ = builder.Property(e => e.WaitingPartsSince);
        _ = builder.Property(e => e.VerifiedBy);
        _ = builder.Property(e => e.VerifiedAt);
        _ = builder.HasIndex(e => e.WorkOrderId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Kind, e.ExtendedStatus });
    }
}
