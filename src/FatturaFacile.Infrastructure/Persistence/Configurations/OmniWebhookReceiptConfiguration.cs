// <copyright file="OmniWebhookReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OmniWebhookReceipt"/> to "omni_webhook_receipts".</summary>
public sealed class OmniWebhookReceiptConfiguration : IEntityTypeConfiguration<OmniWebhookReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OmniWebhookReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("omni_webhook_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OmniMessagingAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.AccountId, e.Fingerprint }).IsUnique();
    }
}
