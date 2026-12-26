// <copyright file="WebhookDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WebhookDelivery"/>; the version is the claim token.</summary>
public sealed class WebhookDeliveryConfiguration : IEntityTypeConfiguration<WebhookDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WebhookDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("webhook_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EventName).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(36).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.PayloadVersion).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.LastError).HasMaxLength(500);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.NextAttemptAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.WebhookEndpointId, e.CreatedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WebhookEndpoint>().WithMany().HasForeignKey(e => e.WebhookEndpointId).OnDelete(DeleteBehavior.Cascade);
    }
}
