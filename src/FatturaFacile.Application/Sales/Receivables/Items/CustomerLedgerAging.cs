// <copyright file="CustomerLedgerAging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The aging of a customer ledger (Laravel "CustomerLedgerService::calculateAging").
/// </summary>
public static class CustomerLedgerAging
{
    private const int Buckets = 5;

    /// <summary>
    /// Buckets the outstanding amount of the open invoice entries.
    /// </summary>
    /// <param name="entries">The ledger entries of the customer.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <returns>The buckets.</returns>
    public static LedgerAgingBucketsDto Compute(IEnumerable<CustomerLedgerEntry> entries, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var totals = new decimal[Buckets];
        foreach (var entry in entries.Where(IsOpenInvoice))
        {
            var outstanding = entry.DebitAmount - entry.ClearedAmount;
            if (outstanding > 0m)
            {
                totals[BucketOf(entry.DueDate, today)] += outstanding;
            }
        }

        var overdue = totals[1] + totals[2] + totals[3] + totals[4];
        return new LedgerAgingBucketsDto(
            ReceivablesMath.Round(totals[0]),
            ReceivablesMath.Round(totals[1]),
            ReceivablesMath.Round(totals[2]),
            ReceivablesMath.Round(totals[3]),
            ReceivablesMath.Round(totals[4]),
            ReceivablesMath.Round(overdue),
            ReceivablesMath.Round(totals[0] + overdue));
    }

    private static bool IsOpenInvoice(CustomerLedgerEntry entry) =>
        string.Equals(entry.EntryType, CustomerLedgerEntry.TypeInvoice, StringComparison.Ordinal)
        && (string.Equals(entry.Status, CustomerLedgerEntry.StatusOpen, StringComparison.Ordinal)
            || string.Equals(entry.Status, CustomerLedgerEntry.StatusPartiallyCleared, StringComparison.Ordinal));

    private static int BucketOf(DateOnly? dueDate, DateOnly today)
    {
        var days = dueDate is { } due ? today.DayNumber - due.DayNumber : 0;
        return days switch
        {
            <= 0 => 0,
            <= 30 => 1,
            <= 60 => 2,
            <= 90 => 3,
            _ => 4,
        };
    }
}
