// <copyright file="LiquidityFlowReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Reads the cash and the expected flows of a currency from the live records (Laravel "LiquidityForecastService"):
/// <list type="bullet">
/// <item>opening cash: the balances of the active bank accounts and cash registers in the currency;</item>
/// <item>inflows: the open balances of the issued customer invoices (drafts, credit notes and proformas excluded), on their due date, overdue ones on the first day, plus the recurring inflows;</item>
/// <item>outflows: the open balances of the supplier invoices (credit notes excluded), on their due date, plus the recurring outflows.</item>
/// </list>
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="cashRegisters">The cash registers.</param>
/// <param name="invoices">The customer invoices.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
/// <param name="recurringItems">The recurring items.</param>
public sealed class LiquidityFlowReader(
    IRepository<BankAccount> bankAccounts,
    IRepository<CashRegister> cashRegisters,
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> supplierInvoices,
    IRepository<RecurringCashItem> recurringItems)
{
    /// <summary>
    /// Reads the cash of the active bank accounts and cash registers in a currency.
    /// </summary>
    /// <param name="currency">The currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cash.</returns>
    public Task<decimal> OpeningCashAsync(string currency, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return OpeningCashCoreAsync(currency, cancellationToken);
    }

    /// <summary>
    /// Reads the expected flows of a horizon, before any scenario.
    /// </summary>
    /// <param name="currency">The currency.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flows: receivables, then payables, then recurring items.</returns>
    public Task<IReadOnlyList<LiquidityFlow>> FlowsAsync(string currency, DateOnly start, DateOnly end, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return FlowsCoreAsync(currency, start, end, cancellationToken);
    }

    private static DateOnly OnOrAfter(DateOnly? date, DateOnly start) => date is { } day && day > start ? day : start;

    private async Task<decimal> OpeningCashCoreAsync(string currency, CancellationToken cancellationToken)
    {
        var accounts = await bankAccounts.ListAsync(a => a.IsActive && a.Currency == currency, cancellationToken).ConfigureAwait(false);
        var registers = await cashRegisters.ListAsync(r => r.IsActive && r.Currency == currency, cancellationToken).ConfigureAwait(false);
        return Math.Round(accounts.Sum(a => a.CurrentBalance) + registers.Sum(r => r.CurrentBalance), 2, MidpointRounding.AwayFromZero);
    }

    private async Task<IReadOnlyList<LiquidityFlow>> FlowsCoreAsync(string currency, DateOnly start, DateOnly end, CancellationToken cancellationToken)
    {
        var flows = new List<LiquidityFlow>();
        var receivables = await invoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != InvoiceStatuses.Paid && (i.DueDate == null || i.DueDate <= end),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in receivables.Where(i => OpenItemFilters.IsCollectable(i) && i.OutstandingAmount > 0m))
        {
            flows.Add(new LiquidityFlow(OnOrAfter(invoice.DueDate ?? invoice.Date, start), ForecastFlowTypes.Inflow, "receivable", invoice.InvoiceNumber, invoice.OutstandingAmount));
        }

        var payables = await supplierInvoices.ListAsync(
            i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid && (i.DueDate == null || i.DueDate <= end),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in payables.Where(i => !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m))
        {
            flows.Add(new LiquidityFlow(OnOrAfter(invoice.DueDate ?? invoice.Date, start), ForecastFlowTypes.Outflow, "payable", invoice.InvoiceNumber, invoice.OpenAmount));
        }

        var items = await recurringItems.ListAsync(i => i.IsActive && i.Currency == currency, cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            flows.AddRange(item.OccurrencesBetween(start, end).Select(date => new LiquidityFlow(date, item.Direction, "recurring", item.Name, item.Amount)));
        }

        return flows;
    }
}
