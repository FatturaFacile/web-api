// <copyright file="CampaignRecipientStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The outcomes of one recipient of a campaign.</summary>
public static class CampaignRecipientStatuses
{
    /// <summary>Not yet attempted.</summary>
    public const string Pending = "pending";

    /// <summary>Handed to the driver.</summary>
    public const string Sent = "sent";

    /// <summary>The attempt failed.</summary>
    public const string Failed = "failed";

    /// <summary>Deliberately not sent.</summary>
    public const string Suppressed = "suppressed";

    /// <summary>Gets every outcome.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Sent, Failed, Suppressed];
}
