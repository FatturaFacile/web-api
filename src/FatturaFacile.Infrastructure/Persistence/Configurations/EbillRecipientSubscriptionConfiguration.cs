// <copyright file="EbillRecipientSubscriptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EbillRecipientSubscription"/> to the ebill_recipient_subscriptions table.</summary>
public sealed class EbillRecipientSubscriptionConfiguration : IEntityTypeConfiguration<EbillRecipientSubscription>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillRecipientSubscription> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_recipient_subscriptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.BillerProfileId);
        _ = builder.Property(e => e.EbillAccountId).HasMaxLength(64);
        _ = builder.Property(e => e.LookupEmail).HasMaxLength(190);
        _ = builder.Property(e => e.LookupUid).HasMaxLength(20);
        _ = builder.Property(e => e.SubscriptionStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StandingApprovalActive);
        _ = builder.Property(e => e.LastVerifiedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<EbillBillerProfile>().WithMany().HasForeignKey(e => e.BillerProfileId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.BillerProfileId });
    }
}
