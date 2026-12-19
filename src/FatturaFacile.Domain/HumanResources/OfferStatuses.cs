// <copyright file="OfferStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a job offer.</summary>
public static class OfferStatuses
{
    /// <summary>The offer is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The offer was sent to the candidate.</summary>
    public const string Sent = "sent";

    /// <summary>The candidate signed the offer.</summary>
    public const string SignedByCandidate = "signed";

    /// <summary>The candidate declined the offer.</summary>
    public const string Declined = "declined";

    /// <summary>The offer expired.</summary>
    public const string Expired = "expired";

    /// <summary>The offer was cancelled.</summary>
    public const string Cancelled = "cancelled";
}
