// <copyright file="SbcMarketingCampaignConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcMarketingCampaign"/> to "sbc_marketing_campaigns". The tenant cascades on delete.
/// </summary>
public sealed class SbcMarketingCampaignConfiguration : IEntityTypeConfiguration<SbcMarketingCampaign>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcMarketingCampaign> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_marketing_campaigns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.CampaignCode).HasColumnName("campaign_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Channel).HasColumnName("channel").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.RfmRecencyScore).HasColumnName("rfm_recency_score");
        _ = builder.Property(e => e.RfmFrequencyScore).HasColumnName("rfm_frequency_score");
        _ = builder.Property(e => e.RfmMonetaryScore).HasColumnName("rfm_monetary_score");
        _ = builder.Property(e => e.RfmSegment).HasColumnName("rfm_segment").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.JourneyDefinition).HasColumnName("journey_definition");
        _ = builder.Property(e => e.ExcludeInsolventOverdue).HasColumnName("exclude_insolvent_overdue");
        _ = builder.Property(e => e.ExcludedInsolventCount).HasColumnName("excluded_insolvent_count");
        _ = builder.Property(e => e.GdprNlpdLcslConsentVerified).HasColumnName("gdpr_nlpd_lcsl_consent_verified");
        _ = builder.Property(e => e.OptedOutSuppressedCount).HasColumnName("opted_out_suppressed_count");
        _ = builder.Property(e => e.EligibleRecipientsCount).HasColumnName("eligible_recipients_count");
        _ = builder.Property(e => e.CampaignCost).HasColumnName("campaign_cost").HasPrecision(18, 2);
        _ = builder.Property(e => e.AttributedRevenue).HasColumnName("attributed_revenue").HasPrecision(18, 2);
        _ = builder.Property(e => e.RoiPct).HasColumnName("roi_pct").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
