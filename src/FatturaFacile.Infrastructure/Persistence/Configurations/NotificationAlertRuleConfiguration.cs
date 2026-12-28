// <copyright file="NotificationAlertRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationAlertRule"/>.</summary>
public sealed class NotificationAlertRuleConfiguration : IEntityTypeConfiguration<NotificationAlertRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationAlertRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_alert_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.RecipientsJson);
        _ = builder.Property(e => e.Name).HasMaxLength(160);
        _ = builder.Property(e => e.Metric).HasMaxLength(40);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.Category).HasMaxLength(20);
        _ = builder.Property(e => e.Threshold).HasPrecision(18, 2);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
