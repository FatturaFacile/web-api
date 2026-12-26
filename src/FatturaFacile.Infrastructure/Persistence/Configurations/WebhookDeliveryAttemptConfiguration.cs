// <copyright file="WebhookDeliveryAttemptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WebhookDeliveryAttempt"/>.</summary>
public sealed class WebhookDeliveryAttemptConfiguration : IEntityTypeConfiguration<WebhookDeliveryAttempt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WebhookDeliveryAttempt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("webhook_delivery_attempts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Error).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.WebhookDeliveryId });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WebhookDelivery>().WithMany().HasForeignKey(e => e.WebhookDeliveryId).OnDelete(DeleteBehavior.Cascade);
    }
}
