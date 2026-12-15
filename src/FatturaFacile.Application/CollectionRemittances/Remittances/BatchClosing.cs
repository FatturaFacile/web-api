// <copyright file="BatchClosing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The status of a remittance from its receivables.</summary>
public static class BatchClosing
{
    /// <summary>Gets the status.</summary>
    /// <param name="current">The current status.</param>
    /// <param name="items">All the receivables of the remittance.</param>
    /// <returns>The new status.</returns>
    public static string StatusOf(string current, IReadOnlyList<CollectionRemittanceItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var open = items.Any(i => i.Status.IsAnyOf(CollectionItemStatuses.Pending, CollectionItemStatuses.Presented));
        var returned = items.Any(i => i.Status.IsAnyOf(CollectionItemStatuses.UnpaidReturned, CollectionItemStatuses.Recalled));
        var closed = returned ? CollectionBatchStatuses.ClosedWithUnpaids : CollectionBatchStatuses.Settled;
        var partial = items.Any(i => string.Equals(i.Status, CollectionItemStatuses.Collected, StringComparison.Ordinal)) ? CollectionBatchStatuses.PartiallySettled : current;
        return open ? partial : closed;
    }
}
