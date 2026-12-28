// <copyright file="NotificationDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>A device a user receives push notifications on (table "notification_devices"). It belongs to the person, not to a company.</summary>
public sealed class NotificationDevice : BaseEnterpriseEntity
{
    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the platform: "ios", "android" or "web".</summary>
    public string Platform { get; set; } = string.Empty;

    /// <summary>Gets or sets the push token.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Gets or sets the name shown to the user.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets when the device was last registered.</summary>
    public DateTime LastSeenAt { get; set; }
}
