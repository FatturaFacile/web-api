// <copyright file="NotificationDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationDelivery"/>.</summary>
public sealed class NotificationDeliveryConfiguration : IEntityTypeConfiguration<NotificationDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.NotificationId);
        _ = builder.Property(e => e.WebhookId);
        _ = builder.Property(e => e.Digest);
        _ = builder.Property(e => e.DueAt);
        _ = builder.Property(e => e.AttemptCount);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.OpenedAt);
        _ = builder.Property(e => e.FailedAt);
        _ = builder.Property(e => e.EventKey).HasMaxLength(100);
        _ = builder.Property(e => e.Category).HasMaxLength(20);
        _ = builder.Property(e => e.Channel).HasMaxLength(20);
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.Body).HasMaxLength(2000);
        _ = builder.Property(e => e.Url).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.Error).HasMaxLength(1000);
        _ = builder.Property(e => e.ProviderReference).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.CreatedAt });
        _ = builder.HasIndex(e => new { e.Status, e.DueAt });
    }
}
