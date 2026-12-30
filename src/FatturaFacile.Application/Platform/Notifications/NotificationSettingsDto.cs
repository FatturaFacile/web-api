// <copyright file="NotificationSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The do-not-disturb settings of the user.</summary>
/// <param name="QuietHoursEnabled">Whether the daily window applies.</param>
/// <param name="QuietStart">The start (HH:mm).</param>
/// <param name="QuietEnd">The end (HH:mm).</param>
/// <param name="Timezone">The time zone.</param>
/// <param name="MutedUntil">The end of the snooze.</param>
/// <param name="WhatsappNumber">The WhatsApp number.</param>
/// <param name="TelegramLinked">Whether a Telegram chat is linked.</param>
public sealed record NotificationSettingsDto(
    bool QuietHoursEnabled,
    string QuietStart,
    string QuietEnd,
    string Timezone,
    DateTimeOffset? MutedUntil,
    string? WhatsappNumber,
    bool TelegramLinked)
{
    /// <summary>Presents the settings.</summary>
    /// <param name="setting">The settings.</param>
    /// <returns>The representation.</returns>
    public static NotificationSettingsDto From(UserNotificationSetting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return new(
            setting.QuietHoursEnabled,
            setting.QuietStart,
            setting.QuietEnd,
            setting.Timezone,
            setting.MutedUntil is { } until ? new DateTimeOffset(DateTime.SpecifyKind(until, DateTimeKind.Utc)) : null,
            setting.WhatsappNumber,
            setting.TelegramChatId is not null);
    }
}
