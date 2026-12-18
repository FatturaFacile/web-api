// <copyright file="PrjPoBudgetDerogationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjPoBudgetDerogation"/>.</summary>
public sealed class PrjPoBudgetDerogationConfiguration : IEntityTypeConfiguration<PrjPoBudgetDerogation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjPoBudgetDerogation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_po_budget_derogations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.AuthorizedBudget).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentExposure).HasPrecision(18, 4);
        _ = builder.Property(e => e.OverrunAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionNotes);
        _ = builder.Property(e => e.ChangeOrderId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.Status });
    }
}
