// <copyright file="CreditAgingBuckets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>The ageing buckets of the credit management (Laravel "ExposureService::bucketFor").</summary>
public static class CreditAgingBuckets
{
    /// <summary>The bucket of the receivables not yet due.</summary>
    public const string Current = "current";

    /// <summary>The bucket of 1 to 30 days past due.</summary>
    public const string Days1To30 = "d1_30";

    /// <summary>The bucket of 31 to 60 days past due.</summary>
    public const string Days31To60 = "d31_60";

    /// <summary>The bucket of 61 to 90 days past due.</summary>
    public const string Days61To90 = "d61_90";

    /// <summary>The bucket of more than 90 days past due.</summary>
    public const string Over90 = "d90_plus";

    /// <summary>Gets the keys of the buckets, the youngest first.</summary>
    public static IReadOnlyList<string> Keys { get; } = [Current, Days1To30, Days31To60, Days61To90, Over90];

    /// <summary>Gets the bucket of a receivable.</summary>
    /// <param name="daysOverdue">The days past due; zero or less when not yet due.</param>
    /// <returns>The key of the bucket.</returns>
    public static string KeyFor(int daysOverdue) => daysOverdue switch
    {
        <= 0 => Current,
        <= 30 => Days1To30,
        <= 60 => Days31To60,
        <= 90 => Days61To90,
        _ => Over90,
    };

    /// <summary>Gets the days a due date is past on a day, never negative.</summary>
    /// <param name="dueDate">The due date.</param>
    /// <param name="today">The day.</param>
    /// <returns>The days past due.</returns>
    public static int DaysOverdue(DateOnly dueDate, DateOnly today) => Math.Max(0, today.DayNumber - dueDate.DayNumber);
}
