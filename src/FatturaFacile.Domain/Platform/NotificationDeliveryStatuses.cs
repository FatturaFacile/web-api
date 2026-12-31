// <copyright file="NotificationDeliveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The states of a delivery.</summary>
public static class NotificationDeliveryStatuses
{
    /// <summary>Held for a digest or the end of the quiet time.</summary>
    public const string Queued = "queued";

    /// <summary>Claimed and being handed to the provider.</summary>
    public const string Sending = "sending";

    /// <summary>Accepted by the provider.</summary>
    public const string Sent = "sent";

    /// <summary>The user read the notification in the app.</summary>
    public const string Opened = "opened";

    /// <summary>Refused by the provider.</summary>
    public const string Failed = "failed";

    /// <summary>The user switched the category off on the channel.</summary>
    public const string SkippedByPreference = "skipped_by_preference";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Sending, Sent, Opened, Failed, SkippedByPreference];
}
