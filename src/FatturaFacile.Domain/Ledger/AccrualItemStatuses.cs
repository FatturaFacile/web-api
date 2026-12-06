// <copyright file="AccrualItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of an item of the year-end accruals and deferrals schedule, and of a stored accrual.
/// </summary>
public static class AccrualItemStatuses
{
    /// <summary>
    /// The item is computed and waits for its closing entry.
    /// </summary>
    public const string Calculated = "calculated";

    /// <summary>
    /// The closing entry is posted.
    /// </summary>
    public const string ClosingPosted = "closing_posted";

    /// <summary>
    /// The reversal entry is posted.
    /// </summary>
    public const string ReversalPosted = "reversal_posted";

    /// <summary>
    /// The status of a stored accrual whose entry is posted.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The status of a stored accrual whose entry was reversed.
    /// </summary>
    public const string Reversed = "reversed";

    /// <summary>
    /// The maximum length of the status column.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>
    /// Gets the statuses the schedule can be filtered by.
    /// </summary>
    public static IReadOnlyList<string> Schedule { get; } = [Calculated, ClosingPosted, ReversalPosted];

    /// <summary>
    /// Tells whether a value is a schedule status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for one of the three schedule statuses.</returns>
    public static bool IsSchedule(string? value) => value is not null && Schedule.Contains(value, StringComparer.Ordinal);
}
