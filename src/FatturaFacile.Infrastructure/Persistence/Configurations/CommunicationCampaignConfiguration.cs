// <copyright file="CommunicationCampaignConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CommunicationCampaign"/> to "comm_campaigns".</summary>
public sealed class CommunicationCampaignConfiguration : IEntityTypeConfiguration<CommunicationCampaign>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommunicationCampaign> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_campaigns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Purpose).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AudienceSource).HasMaxLength(10).IsRequired().HasDefaultValue(CampaignAudienceSources.Segment);
        _ = builder.Property(e => e.SegmentId);
        _ = builder.Property(e => e.Subject).HasMaxLength(255);
        _ = builder.Property(e => e.Body).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScheduledAt);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.RecipientsCount);
        _ = builder.Property(e => e.SentCount);
        _ = builder.Property(e => e.FailedCount);
        _ = builder.Property(e => e.SuppressedCount);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ScheduledAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
