// <copyright file="CashForecastLineBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Builds the operational lines of a cash forecast (Laravel "CashForecastService::seedOperationalForecastLines"). The Laravel generator
/// reads the scheduled receivable collections and the payment batches, which this API does not hold yet: the lines come from the open
/// balances of the issued customer invoices (inflows, category "ar_invoices") and of the supplier invoices (outflows, category
/// "ap_procurement") whose due date falls in the horizon, every one with full confidence.
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
public sealed class CashForecastLineBuilder(IRepository<Invoice> invoices, IRepository<PassiveInvoice> supplierInvoices)
{
    /// <summary>The confidence of an invoice that is due: it is certain.</summary>
    public const decimal FullConfidence = 1m;

    /// <summary>
    /// Builds the lines of a forecast.
    /// </summary>
    /// <param name="forecast">The forecast the lines belong to.</param>
    /// <param name="currency">The currency of the invoices.</param>
    /// <param name="end">The last day of the horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, not stored yet.</returns>
    public Task<IReadOnlyList<CashForecastLine>> BuildAsync(CashForecast forecast, string currency, DateOnly end, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return BuildCoreAsync(forecast, currency, end, cancellationToken);
    }

    private static string Reference(string prefix, string number)
    {
        var text = prefix + number;
        return text.Length > CashForecastLine.ReferenceMaxLength ? text[..CashForecastLine.ReferenceMaxLength] : text;
    }

    private async Task<IReadOnlyList<CashForecastLine>> BuildCoreAsync(CashForecast forecast, string currency, DateOnly end, CancellationToken cancellationToken)
    {
        var start = forecast.CalculationDate;
        var result = new List<CashForecastLine>();
        var receivables = await invoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != InvoiceStatuses.Paid && i.DueDate >= start && i.DueDate <= end,
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in receivables.Where(i => OpenItemFilters.IsCollectable(i) && i.OutstandingAmount > 0m).OrderBy(i => i.DueDate).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal))
        {
            result.Add(new CashForecastLine(forecast.Id, invoice.DueDate!.Value, CashForecastLine.ReceivablesCategory, ForecastFlowTypes.Inflow, FullConfidence, invoice.OutstandingAmount, currency, Reference("AR-", invoice.InvoiceNumber), invoice.Id));
        }

        var payables = await supplierInvoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid && i.DueDate >= start && i.DueDate <= end,
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in payables.Where(i => !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m).OrderBy(i => i.DueDate).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal))
        {
            result.Add(new CashForecastLine(forecast.Id, invoice.DueDate!.Value, CashForecastLine.PayablesCategory, ForecastFlowTypes.Outflow, FullConfidence, invoice.OpenAmount, currency, Reference("AP-", invoice.InvoiceNumber), invoice.Id));
        }

        return result;
    }
}
