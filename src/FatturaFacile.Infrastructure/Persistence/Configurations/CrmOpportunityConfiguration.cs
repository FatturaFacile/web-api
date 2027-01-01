// <copyright file="CrmOpportunityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmOpportunity"/> to "crm_opportunities".</summary>
public sealed class CrmOpportunityConfiguration : IEntityTypeConfiguration<CrmOpportunity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmOpportunity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_opportunities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OpportunityNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ForecastCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.WinLossReason).HasMaxLength(2000);
        _ = builder.Property(e => e.Competitor).HasMaxLength(150);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.LossReasonCode).HasMaxLength(50);
        _ = builder.Property(e => e.LossNotes).HasMaxLength(2000);
        _ = builder.Property(e => e.Notes).HasMaxLength(8000);
        _ = builder.Property(e => e.Tags).HasMaxLength(4000);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ExpectedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.Probability).HasPrecision(5, 2);
        _ = builder.Property(e => e.DiscountPercentage).HasPrecision(5, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.StageId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpectedCloseDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.PipelineId });
        _ = builder.HasIndex(e => new { e.TenantId, e.OpportunityNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmLead>().WithMany().HasForeignKey(e => e.LeadId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmPipelineStage>().WithMany().HasForeignKey(e => e.StageId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CrmPipeline>().WithMany().HasForeignKey(e => e.PipelineId).OnDelete(DeleteBehavior.SetNull);
    }
}
