// <copyright file="CollectionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>The aging, the dunning levels and the response of the collections.</summary>
public static class CollectionRules
{
    /// <summary>The bucket of receivables not yet due.</summary>
    public const string Current = "current";

    /// <summary>Gets the aging buckets, youngest first.</summary>
    public static IReadOnlyList<string> Buckets { get; } = [Current, "1_30", "31_60", "61_90", "over_90"];

    /// <summary>Gives the bucket of a due date.</summary>
    /// <param name="dueDate">The due date.</param>
    /// <param name="today">The day of the computation.</param>
    /// <returns>The bucket.</returns>
    public static string BucketOf(DateOnly dueDate, DateOnly today) => (today.DayNumber - dueDate.DayNumber) switch
    {
        <= 0 => Current,
        <= 30 => "1_30",
        <= 60 => "31_60",
        <= 90 => "61_90",
        _ => "over_90",
    };

    /// <summary>Gives the dunning level the days overdue call for, zero for none.</summary>
    /// <param name="daysOverdue">The days past due.</param>
    /// <returns>The level.</returns>
    public static int DunningLevelOf(int daysOverdue) => daysOverdue switch
    {
        >= 60 => 3,
        >= 30 => 2,
        >= 10 => 1,
        _ => 0,
    };

    /// <summary>Maps a collection.</summary>
    /// <param name="collection">The collection.</param>
    /// <returns>The response.</returns>
    public static ReceivableCollectionDto Present(ReceivableCollection collection)
    {
        ArgumentNullException.ThrowIfNull(collection);
        return new ReceivableCollectionDto(
            collection.Id,
            collection.CustomerId,
            collection.InvoiceId,
            collection.ExpectedAmount,
            collection.CollectedAmount,
            collection.DueDate,
            collection.CollectionDate,
            collection.PaymentMethod,
            collection.Status,
            collection.AgingBucket,
            collection.DunningLevel,
            collection.CreatedAt);
    }
}
