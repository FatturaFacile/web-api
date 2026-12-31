// <copyright file="UserNotificationPreference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The choice of a user for one category on one channel (table "user_notification_preferences"). It belongs to the person,
/// not to a company. A missing row means enabled and immediate.
/// </summary>
public sealed class UserNotificationPreference : BaseEnterpriseEntity
{
    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the category is received on the channel.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets how often it is received.</summary>
    public string Frequency { get; set; } = NotificationCatalog.Immediate;
}
