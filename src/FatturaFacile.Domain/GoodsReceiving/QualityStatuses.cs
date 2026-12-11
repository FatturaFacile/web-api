// <copyright file="QualityStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The incoming quality-control state of a receipt line.
/// </summary>
public static class QualityStatuses
{
    /// <summary>No incoming inspection is needed.</summary>
    public const string NotRequired = "not_required";

    /// <summary>The goods wait for the inspection in quarantine.</summary>
    public const string PendingInspection = "pending_inspection";

    /// <summary>The inspection passed.</summary>
    public const string Passed = "passed";

    /// <summary>The goods were accepted at a lower grade.</summary>
    public const string Downgraded = "downgraded";

    /// <summary>The goods are rejected and go back to the supplier.</summary>
    public const string RejectedToReturn = "rejected_to_return";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [NotRequired, PendingInspection, Passed, Downgraded, RejectedToReturn];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
