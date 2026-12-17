// <copyright file="PrjWbsNodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjWbsNode"/>.</summary>
public sealed class PrjWbsNodeConfiguration : IEntityTypeConfiguration<PrjWbsNode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjWbsNode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_wbs_nodes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.ParentNodeId);
        _ = builder.Property(e => e.WbsCode).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.NodeType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RequiredRole).HasMaxLength(100);
        _ = builder.Property(e => e.PlannedHours).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualHours).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.PercentComplete).HasPrecision(5, 2);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.Property(e => e.EarlyStart);
        _ = builder.Property(e => e.EarlyFinish);
        _ = builder.Property(e => e.LateStart);
        _ = builder.Property(e => e.LateFinish);
        _ = builder.Property(e => e.TotalFloatDays);
        _ = builder.Property(e => e.FreeFloatDays);
        _ = builder.Property(e => e.IsCritical);
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.CostCenterCode).HasMaxLength(50);
        _ = builder.Property(e => e.DeliverableNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.IsBillableMilestone);
        _ = builder.Property(e => e.BillingAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BillingPercent).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.ParentNodeId });
    }
}
