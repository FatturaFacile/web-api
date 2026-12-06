// <copyright file="PayablesAgingBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The aging buckets of the payables, by days past the due date. The keys are shared by the summary, the supplier rows, the
/// detail lines and the exports.
/// </summary>
public static class PayablesAgingBucket
{
    /// <summary>The invoices not yet due.</summary>
    public const string Current = "current";

    /// <summary>One to thirty days overdue.</summary>
    public const string Days1To30 = "1_30";

    /// <summary>Thirty-one to sixty days overdue.</summary>
    public const string Days31To60 = "31_60";

    /// <summary>Sixty-one to ninety days overdue.</summary>
    public const string Days61To90 = "61_90";

    /// <summary>More than ninety days overdue.</summary>
    public const string Over90 = "over_90";

    /// <summary>
    /// Gets the bucket keys, from the current one to the oldest.
    /// </summary>
    public static IReadOnlyList<string> Keys { get; } = [Current, Days1To30, Days31To60, Days61To90, Over90];

    /// <summary>
    /// Gets the days covered by each bucket: the first day and the last one (<see langword="null"/> for the last bucket).
    /// </summary>
    public static IReadOnlyList<(string Key, int From, int? To)> Ranges { get; } =
    [
        (Current, 0, 0),
        (Days1To30, 1, 30),
        (Days31To60, 31, 60),
        (Days61To90, 61, 90),
        (Over90, 91, null),
    ];

    /// <summary>
    /// Gets the bucket of an item that is a number of days past its due date.
    /// </summary>
    /// <param name="daysPastDue">The days past due; zero or negative when not yet due.</param>
    /// <returns>The bucket key.</returns>
    public static string ForDaysPastDue(int daysPastDue) => daysPastDue switch
    {
        <= 0 => Current,
        <= 30 => Days1To30,
        <= 60 => Days31To60,
        <= 90 => Days61To90,
        _ => Over90,
    };
}
