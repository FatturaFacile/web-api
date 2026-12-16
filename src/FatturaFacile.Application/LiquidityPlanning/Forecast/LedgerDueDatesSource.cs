// <copyright file="LedgerDueDatesSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The certain components (Laravel "LedgerDueDatesSource"): the open customer invoices (accounts receivable) and supplier invoices
/// (accounts payable) on their due date. Credit notes, drafts and proformas are left out; an overdue invoice falls on the first day
/// and the average delay of the customers (setting) postpones the collections.
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
public sealed class LedgerDueDatesSource(IRepository<Invoice> invoices, IRepository<PassiveInvoice> supplierInvoices) : IForecastFlowSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ForecastFlow>> FlowsAsync(FlowContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return FlowsCoreAsync(context, cancellationToken);
    }

    private async Task<IReadOnlyList<ForecastFlow>> FlowsCoreAsync(FlowContext context, CancellationToken cancellationToken)
    {
        List<ForecastFlow> flows = [];
        var delay = context.Settings.CollectionBehaviorDays;
        var cutoff = context.End.AddDays(-delay);
        var currency = context.Currency;
        var receivables = await invoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != InvoiceStatuses.Paid && (i.DueDate == null || i.DueDate <= cutoff),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in receivables.Where(i => OpenItemFilters.IsCollectable(i) && i.OutstandingAmount > 0m))
        {
            flows.Add(new ForecastFlow(context.OnOrAfterStart(invoice.DueDate ?? invoice.Date).AddDays(delay), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", invoice.InvoiceNumber, LiquidityFormat.Round2(invoice.OutstandingAmount), "lpApi.category.receivable"));
        }

        var end = context.End;
        var payables = await supplierInvoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid && (i.DueDate == null || i.DueDate <= end),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in payables.Where(i => !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m))
        {
            flows.Add(new ForecastFlow(context.OnOrAfterStart(invoice.DueDate ?? invoice.Date), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", invoice.InvoiceNumber, LiquidityFormat.Round2(invoice.OpenAmount), "lpApi.category.payable"));
        }

        return flows;
    }
}
