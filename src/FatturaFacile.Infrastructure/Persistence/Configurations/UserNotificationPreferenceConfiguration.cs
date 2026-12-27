// <copyright file="UserNotificationPreferenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="UserNotificationPreference"/>.</summary>
public sealed class UserNotificationPreferenceConfiguration : IEntityTypeConfiguration<UserNotificationPreference>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserNotificationPreference> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_notification_preferences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Enabled);
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.UserId, e.Channel, e.Category }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
