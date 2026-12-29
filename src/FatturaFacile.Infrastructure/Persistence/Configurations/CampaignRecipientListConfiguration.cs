// <copyright file="CampaignRecipientListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CampaignRecipientList"/> to "comm_campaign_lists".</summary>
public sealed class CampaignRecipientListConfiguration : IEntityTypeConfiguration<CampaignRecipientList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CampaignRecipientList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("comm_campaign_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CampaignId);
        _ = builder.Property(e => e.Columns).IsRequired();
        _ = builder.Property(e => e.EmailColumn).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Entries).IsRequired();
        _ = builder.Property(e => e.EntryCount);
        _ = builder.HasOne<CommunicationCampaign>().WithMany().HasForeignKey(e => e.CampaignId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.CampaignId).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
