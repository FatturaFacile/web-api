// <copyright file="PrjCostCommitmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjCostCommitment"/>.</summary>
public sealed class PrjCostCommitmentConfiguration : IEntityTypeConfiguration<PrjCostCommitment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjCostCommitment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_cost_commitments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.CommittedUninvoicedAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReceivedUninvoicedAccrualAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualInvoicedOrLaborAmount).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.WbsNodeId, e.CostCategory }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
