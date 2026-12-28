// <copyright file="UserNotificationSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The do-not-disturb settings and chat links of a user (table "user_notification_settings"), independent of the company.</summary>
public sealed class UserNotificationSetting : BaseEnterpriseEntity
{
    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets a value indicating whether the daily quiet window applies.</summary>
    public bool QuietHoursEnabled { get; set; }

    /// <summary>Gets or sets the start of the quiet window (HH:mm, may be later than the end).</summary>
    public string QuietStart { get; set; } = "20:00";

    /// <summary>Gets or sets the end of the quiet window (HH:mm).</summary>
    public string QuietEnd { get; set; } = "08:00";

    /// <summary>Gets or sets the IANA time zone of the window.</summary>
    public string Timezone { get; set; } = "Europe/Rome";

    /// <summary>Gets or sets until when the user is snoozed.</summary>
    public DateTime? MutedUntil { get; set; }

    /// <summary>Gets or sets the WhatsApp number in international format.</summary>
    public string? WhatsappNumber { get; set; }

    /// <summary>Gets or sets the linked Telegram chat.</summary>
    public string? TelegramChatId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the pending Telegram link token.</summary>
    public string? TelegramLinkTokenHash { get; set; }

    /// <summary>Gets or sets until when the pending link token is accepted.</summary>
    public DateTime? TelegramLinkTokenExpiresAt { get; set; }
}
