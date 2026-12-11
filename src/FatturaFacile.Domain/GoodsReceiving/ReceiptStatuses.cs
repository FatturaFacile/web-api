// <copyright file="ReceiptStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The lifecycle of a goods receipt: draft, then posted, in quality inspection or pending tolerance approval, then back to draft when approved.
/// </summary>
public static class ReceiptStatuses
{
    /// <summary>The receipt is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The posting is held until a buyer authorises the out-of-tolerance delivery.</summary>
    public const string PendingToleranceApproval = "pending_tolerance_approval";

    /// <summary>The goods are posted to quarantine and wait for the incoming inspection.</summary>
    public const string InQualityInspection = "in_quality_inspection";

    /// <summary>The goods are posted to stock.</summary>
    public const string Posted = "posted";

    /// <summary>The receipt was cancelled before posting.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingToleranceApproval, InQualityInspection, Posted, Cancelled];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
