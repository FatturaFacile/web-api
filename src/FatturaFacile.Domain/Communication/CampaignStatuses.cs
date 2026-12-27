// <copyright file="CampaignStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The states of a campaign.</summary>
public static class CampaignStatuses
{
    /// <summary>Being written.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for its time.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Being sent.</summary>
    public const string Sending = "sending";

    /// <summary>Sent.</summary>
    public const string Completed = "completed";

    /// <summary>Given up before sending.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Could not be sent when due, for example because its segment is gone.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Scheduled, Sending, Completed, Cancelled, Failed];
}
