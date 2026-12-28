// <copyright file="NotificationAlertHitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="NotificationAlertHit"/>.</summary>
public sealed class NotificationAlertHitConfiguration : IEntityTypeConfiguration<NotificationAlertHit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationAlertHit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("notification_alert_hits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.FiredAt);
        _ = builder.HasIndex(e => new { e.RuleId, e.SubjectId });
    }
}
