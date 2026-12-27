// <copyright file="CampaignRecipientConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CampaignRecipient"/> to "comm_campaign_recipients".</summary>
public sealed class CampaignRecipientConfiguration : IEntityTypeConfiguration<CampaignRecipient>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CampaignRecipient> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_campaign_recipients");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CampaignId);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.LeadId);
        _ = builder.Property(e => e.Address).HasMaxLength(255);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SuppressionReason).HasMaxLength(40);
        _ = builder.Property(e => e.DeliveryLogId);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.Property(e => e.SentAt);
        _ = builder.HasOne<CommunicationCampaign>().WithMany().HasForeignKey(e => e.CampaignId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.CampaignId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
