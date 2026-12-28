// <copyright file="NotificationWebhookConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationWebhook"/>.</summary>
public sealed class NotificationWebhookConfiguration : IEntityTypeConfiguration<NotificationWebhook>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationWebhook> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_webhooks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Name).HasMaxLength(120);
        _ = builder.Property(e => e.Url).HasMaxLength(500);
        _ = builder.Property(e => e.ProtectedSecret);
        _ = builder.Property(e => e.EventKeysJson);
        _ = builder.Property(e => e.TimeoutSeconds);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.LastStatusCode);
        _ = builder.Property(e => e.LastResponseBody).HasMaxLength(2000);
        _ = builder.Property(e => e.LastTriggeredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId });
    }
}
