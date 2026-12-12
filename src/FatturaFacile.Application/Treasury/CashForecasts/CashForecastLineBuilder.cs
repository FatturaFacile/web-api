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
/// reads the scheduled receivable collections, which this API does not hold: the inflows come from the open balances of the issued
/// customer invoices (category "ar_invoices"). The outflows (category "ap_procurement") are the draft and approved payment batches that
/// execute in the horizon, and the open balances of the supplier invoices due in it that no such batch pays; every line has full
/// confidence.
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
/// <param name="paymentBatches">The payment batches.</param>
/// <param name="paymentLines">The payments of the batches.</param>
public sealed class CashForecastLineBuilder(
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> supplierInvoices,
    IRepository<PaymentBatch> paymentBatches,
    IRepository<PaymentLine> paymentLines)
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

        var inBatches = await AddBatchLinesAsync(forecast, currency, start, end, result, cancellationToken).ConfigureAwait(false);
        var payables = await supplierInvoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid && i.DueDate >= start && i.DueDate <= end,
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in payables.Where(i => !inBatches.Contains(i.Id) && !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m).OrderBy(i => i.DueDate).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal))
        {
            result.Add(new CashForecastLine(forecast.Id, invoice.DueDate!.Value, CashForecastLine.PayablesCategory, ForecastFlowTypes.Outflow, FullConfidence, invoice.OpenAmount, currency, Reference("AP-", invoice.InvoiceNumber), invoice.Id));
        }

        return result;
    }

    /// <summary>
    /// Adds the payment batches the bank has not been given yet (drafts and approved ones, except Ri.Ba. collections) that execute in the
    /// horizon, as outflows. The supplier invoices they pay are not counted again as payables.
    /// </summary>
    /// <param name="forecast">The forecast the lines belong to.</param>
    /// <param name="currency">The currency of the batches.</param>
    /// <param name="start">The first day of the horizon.</param>
    /// <param name="end">The last day of the horizon.</param>
    /// <param name="result">The lines built so far, which get the lines of the batches.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier invoices the batches pay.</returns>
    private async Task<HashSet<Guid>> AddBatchLinesAsync(CashForecast forecast, string currency, DateOnly start, DateOnly end, List<CashForecastLine> result, CancellationToken cancellationToken)
    {
        var inHorizon = await paymentBatches.ListAsync(
            b => b.Currency == currency && b.ExecutionDate >= start && b.ExecutionDate <= end && b.PaymentMethod != PaymentBatchMethods.Riba,
            cancellationToken).ConfigureAwait(false);
        var open = inHorizon.Where(b => b.IsIn(PaymentBatchStatuses.Draft, PaymentBatchStatuses.Approved)).ToList();
        var covered = new HashSet<Guid>();
        if (open.Count == 0)
        {
            return covered;
        }

        var batchIds = open.ConvertAll(b => b.Id);
        var payments = await paymentLines.ListAsync(l => batchIds.Contains(l.PaymentBatchId) && l.InvoiceId != null, cancellationToken).ConfigureAwait(false);
        covered.UnionWith(payments.Select(l => l.InvoiceId!.Value));
        foreach (var batch in open.OrderBy(b => b.ExecutionDate).ThenBy(b => b.BatchReference, StringComparer.Ordinal))
        {
            result.Add(new CashForecastLine(forecast.Id, batch.ExecutionDate, CashForecastLine.PayablesCategory, ForecastFlowTypes.Outflow, FullConfidence, batch.TotalAmount, currency, Reference("BATCH-", batch.BatchReference), batch.Id));
        }

        return covered;
    }
}
