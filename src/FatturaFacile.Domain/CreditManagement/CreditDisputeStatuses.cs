// <copyright file="CreditDisputeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a dispute and the reasons a customer gives for it.</summary>
public static class CreditDisputeStatuses
{
    /// <summary>The dispute was raised and waits for a review.</summary>
    public const string Open = "open";

    /// <summary>The dispute is being reviewed.</summary>
    public const string UnderReview = "under_review";

    /// <summary>The customer is right.</summary>
    public const string Upheld = "upheld";

    /// <summary>The customer is wrong.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, UnderReview, Upheld, Rejected];

    /// <summary>Gets the statuses of a dispute that is not decided yet.</summary>
    public static IReadOnlyList<string> Undecided { get; } = [Open, UnderReview];

    /// <summary>Gets the outcomes that decide a dispute.</summary>
    public static IReadOnlyList<string> Outcomes { get; } = [Upheld, Rejected];

    /// <summary>Gets the reasons of a dispute.</summary>
    public static IReadOnlyList<string> ReasonCodes { get; } = ["pricing", "quality", "delivery", "duplicate", "other"];
}
