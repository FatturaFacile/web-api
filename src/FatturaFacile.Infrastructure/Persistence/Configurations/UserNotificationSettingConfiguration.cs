// <copyright file="UserNotificationSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="UserNotificationSetting"/>.</summary>
public sealed class UserNotificationSettingConfiguration : IEntityTypeConfiguration<UserNotificationSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserNotificationSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_notification_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.UserId).IsRequired();
        _ = builder.Property(e => e.QuietHoursEnabled);
        _ = builder.Property(e => e.QuietStart).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.QuietEnd).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Timezone).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.MutedUntil);
        _ = builder.Property(e => e.WhatsappNumber).HasMaxLength(20);
        _ = builder.Property(e => e.TelegramChatId).HasMaxLength(40);
        _ = builder.Property(e => e.TelegramLinkTokenHash).HasMaxLength(64);
        _ = builder.Property(e => e.TelegramLinkTokenExpiresAt);
        _ = builder.HasIndex(e => e.UserId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.TelegramLinkTokenHash);
    }
}
