// <copyright file="CrmOpportunityStageHistoryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmOpportunityStageHistory"/> to "crm_opportunity_stage_history".</summary>
public sealed class CrmOpportunityStageHistoryConfiguration : IEntityTypeConfiguration<CrmOpportunityStageHistory>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmOpportunityStageHistory> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_opportunity_stage_history");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LossReasonCode).HasMaxLength(50);
        _ = builder.Property(e => e.WinningCompetitor).HasMaxLength(150);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.WeightedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Probability).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.OpportunityId, e.CreatedAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmOpportunity>().WithMany().HasForeignKey(e => e.OpportunityId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmPipelineStage>().WithMany().HasForeignKey(e => e.FromStageId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmPipelineStage>().WithMany().HasForeignKey(e => e.ToStageId).OnDelete(DeleteBehavior.Cascade);
    }
}
