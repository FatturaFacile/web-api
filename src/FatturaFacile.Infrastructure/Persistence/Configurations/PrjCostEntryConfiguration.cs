// <copyright file="PrjCostEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjCostEntry"/>.</summary>
public sealed class PrjCostEntryConfiguration : IEntityTypeConfiguration<PrjCostEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjCostEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_cost_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.TaskId);
        _ = builder.Property(e => e.CostSourceType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.CostSourceId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(300);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsBillable);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.IncurredDate);
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.CostSourceType, e.CostSourceId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
