// <copyright file="DsoReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Calculates the days sales outstanding (Laravel "DsoService"): the open receivables divided by the net invoiced sales of the
/// period, times the days of the period, with the DSO calculator of the domain.
/// </summary>
/// <param name="synchronizer">Keeps the open items aligned with the invoices.</param>
/// <param name="items">The open items.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="settings">The settings of the tenant.</param>
public sealed class DsoReader(
    ReceivableItemSynchronizer synchronizer,
    IRepository<ReceivableOpenItem> items,
    IRepository<Invoice> invoices,
    ReceivablesSettings settings)
{
    /// <summary>
    /// Calculates the DSO.
    /// </summary>
    /// <param name="today">The last day of the period.</param>
    /// <param name="customerId">Restricts the calculation to a customer.</param>
    /// <param name="periodDays">The length of the period (1 to 3660).</param>
    /// <param name="currency">The currency; the default currency of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public async Task<DsoDto> CalculateAsync(DateOnly today, Guid? customerId, int periodDays, string? currency, CancellationToken cancellationToken)
    {
        var days = Math.Clamp(periodDays, 1, DsoCalculator.MaxPeriodDays);
        var code = currency ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        var writtenOff = ReceivableStatus.WrittenOff.ToWire();
        var open = (await items.ListAsync(
                i => i.Currency == code && i.Status != writtenOff && (customerId == null || i.CustomerId == customerId),
                cancellationToken).ConfigureAwait(false))
            .Where(i => i.OpenAmount > 0m && i.IssueDate <= today)
            .ToList();
        var from = today.AddDays(1 - days);
        var documents = (await invoices.ListAsync(
                i => i.Currency == code && (customerId == null || i.ContactId == customerId) && i.Date >= from,
                cancellationToken).ConfigureAwait(false))
            .Where(i => i.Date <= today && !i.IsProforma && ReceivableItemSynchronizer.IsIssued(i))
            .ToList();
        var receivables = open.Sum(i => i.OpenAmount);
        var sales = documents.Sum(i => i.IsCreditNote ? -i.TotalGross : i.TotalGross);
        var dso = DsoCalculator.Calculate(receivables, sales, days);
        return new DsoDto(
            today,
            days,
            code,
            ReceivablesMath.Round(receivables),
            ReceivablesMath.Round(sales > 0m ? sales : 0m),
            ReceivablesText.MoneyOrNull(dso));
    }
}
