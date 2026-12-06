// <copyright file="LedgerAgingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Draws the payables aging in the contract of the "accounts-payable" API (Laravel "PayablesAgingService::report" as it is
/// returned): the whole report, with two-decimal texts for the amounts.
/// </summary>
public static class LedgerAgingPresenter
{
    /// <summary>
    /// Draws a report.
    /// </summary>
    /// <param name="report">The report.</param>
    /// <returns>The aging of the contract.</returns>
    public static LedgerAgingDto Map(PayablesAgingReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var summary = report.Summary;
        return new LedgerAgingDto(
            report.AsOf,
            report.Currency,
            report.AvailableCurrencies,
            [.. PayablesAgingBucket.Ranges.Select(r => new PayablesAgingBucketDto(r.Key, r.From, r.To))],
            new LedgerAgingSummaryDto(
                Buckets(summary.Buckets),
                PayableAmounts.Text(summary.TotalOpen),
                PayableAmounts.Text(summary.TotalOverdue),
                PayableAmounts.Text(summary.CreditNotes),
                PayableAmounts.Text(summary.HeldTotal),
                summary.ItemsCount,
                PayableAmounts.Text(summary.NetTotal),
                PayableAmounts.Text(summary.Buckets[PayablesAgingBucket.Over90]),
                summary.SuppliersCount),
            [.. report.Suppliers.Select(Supplier)]);
    }

    private static LedgerAgingSupplierDto Supplier(PayablesAgingSupplier row) => new(
        row.SupplierId,
        row.SupplierName,
        row.TaxId,
        Buckets(row.Buckets),
        PayableAmounts.Text(row.TotalOpen),
        PayableAmounts.Text(row.TotalOverdue),
        PayableAmounts.Text(row.CreditNotes),
        PayableAmounts.Text(row.HeldTotal),
        row.ItemsCount,
        [.. row.Items.Select(Line)],
        PayableAmounts.Text(row.NetTotal),
        PayableAmounts.Text(row.Buckets[PayablesAgingBucket.Over90]));

    private static LedgerAgingLineDto Line(PayablesAgingLine entry) => new(
        entry.OpenItemId,
        entry.DocumentNumber,
        entry.Kind,
        entry.DocumentDate,
        entry.DueDate,
        entry.DaysPastDue,
        entry.Bucket,
        PayableAmounts.Text(entry.Amount),
        entry.Status,
        entry.OnHold);

    private static Dictionary<string, string> Buckets(IReadOnlyDictionary<string, decimal> amounts) =>
        PayablesAgingBucket.Keys.ToDictionary(key => key, key => PayableAmounts.Text(amounts[key]), StringComparer.Ordinal);
}
