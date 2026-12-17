// <copyright file="PrjChangeOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjChangeOrder"/>.</summary>
public sealed class PrjChangeOrderConfiguration : IEntityTypeConfiguration<PrjChangeOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjChangeOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_change_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.OrderNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ScopeDescription).HasMaxLength(5000).IsRequired();
        _ = builder.Property(e => e.CostImpactAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.RevenueImpactAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ScheduleImpactDays);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.AppliedAt);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.OrderNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
