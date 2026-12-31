// <copyright file="AssociationFeeCampaignItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationFeeCampaignItem"/>.</summary>
public sealed class AssociationFeeCampaignItemConfiguration : IEntityTypeConfiguration<AssociationFeeCampaignItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeeCampaignItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_campaign_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.BaseAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.DiscountAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.FinalAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.PaymentChannel).HasMaxLength(20).IsRequired();

        // Two runs of the same campaign cannot both charge a member: the second save of the item is refused.
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.PaymentReference).HasMaxLength(40);
        _ = builder.Property(e => e.WaiveReason).HasMaxLength(30);
        _ = builder.Property(e => e.FailureReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.CampaignId, e.MemberId }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
