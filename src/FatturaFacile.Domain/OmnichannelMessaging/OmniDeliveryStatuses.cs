// <copyright file="OmniDeliveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The delivery states of a message.</summary>
public static class OmniDeliveryStatuses
{
    /// <summary>Not yet handed to the provider.</summary>
    public const string Queued = "queued";

    /// <summary>Accepted by the provider.</summary>
    public const string Sent = "sent";

    /// <summary>Delivered.</summary>
    public const string Delivered = "delivered";

    /// <summary>Read.</summary>
    public const string Read = "read";

    /// <summary>Answered.</summary>
    public const string Replied = "replied";

    /// <summary>Refused or lost.</summary>
    public const string Failed = "failed";

    /// <summary>Replaced by an SMS.</summary>
    public const string FallbackTriggered = "fallback_triggered";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Sent, Delivered, Read, Replied, Failed, FallbackTriggered];
}
