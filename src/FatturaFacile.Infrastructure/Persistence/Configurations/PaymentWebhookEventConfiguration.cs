// <copyright file="PaymentWebhookEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PaymentWebhookEvent"/>; an event is processed once.</summary>
public sealed class PaymentWebhookEventConfiguration : IEntityTypeConfiguration<PaymentWebhookEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentWebhookEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_webhook_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Provider).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.EventId).HasMaxLength(PaymentWebhookEvent.EventIdMaxLength).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Provider, e.EventId }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
