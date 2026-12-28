// <copyright file="NotificationCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The fixed channels, categories and frequencies of the notification preferences.</summary>
public static class NotificationCatalog
{
    /// <summary>The in-app inbox channel.</summary>
    public const string InAppChannel = "database";

    /// <summary>The outbound webhook channel; it is configured by administrators, not by preferences.</summary>
    public const string WebhookChannel = "webhook";

    /// <summary>Delivered at once.</summary>
    public const string Immediate = "immediate";

    /// <summary>Gets the channels.</summary>
    public static IReadOnlyList<string> Channels { get; } = [InAppChannel, "mail", "push", "telegram", "whatsapp"];

    /// <summary>Gets the categories.</summary>
    public static IReadOnlyList<string> Categories { get; } = ["general", "billing", "crm", "inventory", "hr", "system"];

    /// <summary>Gets the frequencies offered to the user.</summary>
    public static IReadOnlyList<string> Frequencies { get; } = [Immediate, "daily_digest", "weekly_digest"];

    /// <summary>Gets the frequencies accepted on save; "digest" is the legacy alias.</summary>
    public static IReadOnlyList<string> AcceptedFrequencies { get; } = [.. Frequencies, "digest"];
}
