// <copyright file="PayablesAgingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Draws the payables aging in the contract of the web client (Laravel "AccountingPayablesPresenter::aging").
/// </summary>
public static class PayablesAgingPresenter
{
    /// <summary>
    /// Draws a report.
    /// </summary>
    /// <param name="report">The report.</param>
    /// <returns>The aging of the client contract.</returns>
    public static PayablesAgingDto Map(PayablesAgingReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return new PayablesAgingDto(
            report.AsOf,
            report.Currency,
            report.AvailableCurrencies,
            [.. PayablesAgingBucket.Ranges.Select(r => new PayablesAgingBucketDto(r.Key, r.From, r.To))],
            Buckets(report.Summary.Buckets),
            report.Summary.TotalOpen,
            report.Summary.TotalOverdue,
            [.. report.Suppliers.Select(Supplier)]);
    }

    private static PayablesAgingSupplierDto Supplier(PayablesAgingSupplier s) => new(
        s.SupplierId,
        s.SupplierName ?? string.Empty,
        Buckets(s.Buckets),
        s.TotalOpen,
        s.TotalOverdue,
        s.ItemsCount);

    private static Dictionary<string, string> Buckets(IReadOnlyDictionary<string, decimal> amounts) =>
        PayablesAgingBucket.Keys.ToDictionary(key => key, key => PayableAmounts.Text(amounts[key]), StringComparer.Ordinal);
}
