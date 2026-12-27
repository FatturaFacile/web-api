// <copyright file="SaveNotificationSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Changes the do-not-disturb settings; only the members present in the body change.</summary>
public sealed record SaveNotificationSettingsCommand : IRequest<NotificationSettingsDto>
{
    /// <summary>Gets whether the daily window applies.</summary>
    public bool? QuietHoursEnabled { get; init; }

    /// <summary>Gets the start of the window (HH:mm).</summary>
    public string? QuietStart { get; init; }

    /// <summary>Gets the end of the window (HH:mm).</summary>
    public string? QuietEnd { get; init; }

    /// <summary>Gets the IANA time zone.</summary>
    public string? Timezone { get; init; }

    /// <summary>Gets the end of the snooze; an explicit null ends it.</summary>
    public DateTimeOffset? MutedUntil
    {
        get;
        init
        {
            field = value;
            HasMutedUntil = true;
        }
    }

    /// <summary>Gets the WhatsApp number; an explicit null removes it.</summary>
    public string? WhatsappNumber
    {
        get;
        init
        {
            field = value;
            HasWhatsappNumber = true;
        }
    }

    /// <summary>Gets a value indicating whether the snooze was sent.</summary>
    [JsonIgnore]
    public bool HasMutedUntil { get; private init; }

    /// <summary>Gets a value indicating whether the number was sent.</summary>
    [JsonIgnore]
    public bool HasWhatsappNumber { get; private init; }
}
