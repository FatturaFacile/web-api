// <copyright file="ToleranceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The delivery tolerance outcome of a receipt line.
/// </summary>
public static class ToleranceStatuses
{
    /// <summary>The cumulative quantity is inside the tolerances.</summary>
    public const string WithinTolerance = "within_tolerance";

    /// <summary>Over-delivery, warn only.</summary>
    public const string OverToleranceWarning = "over_tolerance_warning";

    /// <summary>Under-delivery of a final delivery, warn only.</summary>
    public const string UnderToleranceWarning = "under_tolerance_warning";

    /// <summary>Over-delivery held until a buyer authorises it.</summary>
    public const string OverToleranceBlocked = "over_tolerance_blocked";

    /// <summary>Under-delivery of a final delivery held until a buyer authorises it.</summary>
    public const string UnderToleranceBlocked = "under_tolerance_blocked";

    /// <summary>A buyer authorised the blocked line.</summary>
    public const string ApprovedOverride = "approved_override";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [WithinTolerance, OverToleranceWarning, UnderToleranceWarning, OverToleranceBlocked, UnderToleranceBlocked, ApprovedOverride];

    /// <summary>
    /// Determines whether a status holds the posting until a buyer authorises it.
    /// </summary>
    /// <param name="value">The status.</param>
    /// <returns><see langword="true"/> for a blocked status.</returns>
    public static bool IsBlocked(string? value) => string.Equals(value, OverToleranceBlocked, StringComparison.Ordinal) || string.Equals(value, UnderToleranceBlocked, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a status only warns.
    /// </summary>
    /// <param name="value">The status.</param>
    /// <returns><see langword="true"/> for a warning status.</returns>
    public static bool IsWarning(string? value) => string.Equals(value, OverToleranceWarning, StringComparison.Ordinal) || string.Equals(value, UnderToleranceWarning, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a status is an over-delivery.
    /// </summary>
    /// <param name="value">The status.</param>
    /// <returns><see langword="true"/> for an over-delivery status.</returns>
    public static bool IsOver(string? value) => string.Equals(value, OverToleranceBlocked, StringComparison.Ordinal) || string.Equals(value, OverToleranceWarning, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
