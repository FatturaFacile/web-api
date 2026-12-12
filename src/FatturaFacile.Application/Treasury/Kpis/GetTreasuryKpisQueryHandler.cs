// <copyright file="GetTreasuryKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Treasury.Kpis;

/// <summary>
/// Handles <see cref="GetTreasuryKpisQuery"/> (Laravel "TreasuryKpiService"):
/// <list type="bullet">
/// <item>DSO = open customer receivables / gross sales of the period x days of the period;</item>
/// <item>DPO = open supplier payables / gross purchases of the period x days of the period;</item>
/// <item>cash conversion cycle = DSO - DPO: the inventory days are not derived, so the cycle is reported without them;</item>
/// <item>overdue receivables and payables, cash, net liquidity (cash + receivables - payables) and quick ratio.</item>
/// </list>
/// Credit notes reduce the sales and the purchases; drafts are not receivables.
/// </summary>
/// <param name="reader">The reader of the cash.</param>
/// <param name="invoices">The customer invoices.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
/// <param name="accountingCurrency">The accounting currency of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTreasuryKpisQueryHandler(
    LiquidityFlowReader reader,
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> supplierInvoices,
    AccountingCurrency accountingCurrency,
    IDateTimeProvider clock)
    : IRequestHandler<GetTreasuryKpisQuery, TreasuryKpisDto>
{
    /// <inheritdoc/>
    public Task<TreasuryKpisDto> Handle(GetTreasuryKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? Days(decimal balance, decimal flow, int periodDays) =>
        flow > 0m ? Math.Round(balance / flow * periodDays, 1, MidpointRounding.AwayFromZero) : null;

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<TreasuryKpisDto> HandleCoreAsync(GetTreasuryKpisQuery query, CancellationToken cancellationToken)
    {
        var asOf = string.IsNullOrEmpty(query.AsOfDate)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(query.AsOfDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var periodDays = string.IsNullOrEmpty(query.PeriodDays) ? GetTreasuryKpisQuery.DefaultPeriodDays : int.Parse(query.PeriodDays, CultureInfo.InvariantCulture);
        var currency = string.IsNullOrEmpty(query.Currency)
            ? await accountingCurrency.CodeAsync(cancellationToken).ConfigureAwait(false)
            : query.Currency.ToUpperInvariant();
        var from = asOf.AddDays(1 - periodDays);

        var sales = await SalesAsync(currency, from, asOf, cancellationToken).ConfigureAwait(false);
        var purchases = await PurchasesAsync(currency, from, asOf, cancellationToken).ConfigureAwait(false);
        var (receivables, overdueReceivables) = await OpenReceivablesAsync(currency, asOf, cancellationToken).ConfigureAwait(false);
        var (payables, overduePayables) = await OpenPayablesAsync(currency, asOf, cancellationToken).ConfigureAwait(false);
        var cash = await reader.OpeningCashAsync(currency, cancellationToken).ConfigureAwait(false);
        var dso = Days(receivables, sales, periodDays);
        var dpo = Days(payables, purchases, periodDays);
        return new TreasuryKpisDto(
            asOf,
            from,
            periodDays,
            currency,
            Round(sales),
            Round(purchases),
            Round(receivables),
            Round(overdueReceivables),
            Round(payables),
            Round(overduePayables),
            Round(cash),
            Round(cash + receivables - payables),
            payables > 0m ? Math.Round((cash + receivables) / payables, 3, MidpointRounding.AwayFromZero) : null,
            dso,
            dpo,
            DioDays: null,
            dso is { } receivableDays && dpo is { } payableDays ? Math.Round(receivableDays - payableDays, 1, MidpointRounding.AwayFromZero) : null,
            IncludesInventory: false);
    }

    private async Task<decimal> SalesAsync(string currency, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = await invoices.ListAsync(i => i.Currency == currency && i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false);
        return rows.Where(OpenItemFilters.IsIssued).Sum(i => i.IsCreditNote ? -i.TotalGross : i.TotalGross);
    }

    private async Task<decimal> PurchasesAsync(string currency, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = await supplierInvoices.ListAsync(i => i.Currency == currency && i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false);
        return rows.Sum(i => OpenItemFilters.IsCreditNote(i) ? -i.TotalAmount : i.TotalAmount);
    }

    private async Task<(decimal Open, decimal Overdue)> OpenReceivablesAsync(string currency, DateOnly asOf, CancellationToken cancellationToken)
    {
        var rows = await invoices.ListAsync(i => i.Currency == currency && i.PaymentStatus != InvoiceStatuses.Paid && i.Date <= asOf, cancellationToken).ConfigureAwait(false);
        var open = rows.Where(i => OpenItemFilters.IsCollectable(i) && i.OutstandingAmount > 0m).ToList();
        return (open.Sum(i => i.OutstandingAmount), open.Where(i => i.DueDate is { } due && due < asOf).Sum(i => i.OutstandingAmount));
    }

    private async Task<(decimal Open, decimal Overdue)> OpenPayablesAsync(string currency, DateOnly asOf, CancellationToken cancellationToken)
    {
        var rows = await supplierInvoices.ListAsync(i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid && i.Date <= asOf, cancellationToken).ConfigureAwait(false);
        var open = rows.Where(i => !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m).ToList();
        return (open.Sum(i => i.OpenAmount), open.Where(i => i.DueDate is { } due && due < asOf).Sum(i => i.OpenAmount));
    }
}
