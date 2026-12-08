// <copyright file="EbillWebhookEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillWebhookEvent"/> to the Laravel table "ebill_webhook_events".
/// </summary>
public sealed class EbillWebhookEventConfiguration : IEntityTypeConfiguration<EbillWebhookEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillWebhookEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_webhook_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.WebhookEventId).HasMaxLength(EbillWebhookEvent.EventIdMaxLength).IsRequired();
        _ = builder.Property(e => e.EventType).HasMaxLength(40);
        _ = builder.Property(e => e.TransmissionId);
        _ = builder.Property(e => e.PayloadHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Payload)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.Property(e => e.Outcome).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.ProcessedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WebhookEventId }).IsUnique();
    }
}
