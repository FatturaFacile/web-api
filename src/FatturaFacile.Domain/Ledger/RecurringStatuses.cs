// <copyright file="RecurringStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses and frequencies of a recurring journal (Laravel "RecurringJournal").
/// </summary>
public static class RecurringStatuses
{
    /// <summary>
    /// The maximum length of the name of a template.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of the description of a template.
    /// </summary>
    public const int DescriptionMaxLength = 450;

    /// <summary>
    /// The maximum length of a status and of a frequency.
    /// </summary>
    public const int ClassifierMaxLength = 30;

    /// <summary>
    /// The maximum number of lines of a template.
    /// </summary>
    public const int MaxLines = 200;

    /// <summary>
    /// The template runs at every due date.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// The template is paused.
    /// </summary>
    public const string Paused = "paused";

    /// <summary>
    /// The template ended and never runs again.
    /// </summary>
    public const string Ended = "ended";

    /// <summary>
    /// Gets the statuses a user may choose.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Active, Paused, Ended];

    /// <summary>
    /// Gets the frequencies.
    /// </summary>
    public static IReadOnlyList<string> Frequencies { get; } = ["monthly", "quarterly", "semiannual", "yearly"];

    /// <summary>
    /// Gets the number of months between two runs of a frequency.
    /// </summary>
    /// <param name="frequency">The frequency.</param>
    /// <returns>The months: 1, 3, 6 or 12.</returns>
    public static int MonthsBetweenRuns(string? frequency) => frequency switch
    {
        "monthly" => 1,
        "quarterly" => 3,
        "semiannual" => 6,
        _ => 12,
    };
}
