// <copyright file="PeriodCloseTaskStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a task of the close checklist of a fiscal period.
/// </summary>
public static class PeriodCloseTaskStatuses
{
    /// <summary>
    /// The task is not done yet.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// The task is done.
    /// </summary>
    public const string Done = "done";

    /// <summary>
    /// The task is waived, with the reason in the note.
    /// </summary>
    public const string Waived = "waived";

    /// <summary>
    /// Gets the statuses a task can be moved to.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Open, Done, Waived];

    /// <summary>
    /// Determines whether a value is a task status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a status.</returns>
    public static bool IsValid(string? value) => All.Contains(value, StringComparer.Ordinal);
}
