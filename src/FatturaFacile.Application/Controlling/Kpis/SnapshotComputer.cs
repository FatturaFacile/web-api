// <copyright file="SnapshotComputer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>
/// Computes the balances of a date from the posted sales invoices, the purchase invoices, the stock movements, the bank accounts
/// and the sales margin facts (Laravel "FinancialKpiService::buildSnapshot"). The bank balances are the current ones.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="purchases">The purchase invoices.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="facts">The sales margin facts.</param>
/// <param name="executor">The query executor.</param>
public sealed class SnapshotComputer(
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> purchases,
    IRepository<StockMovement> movements,
    IRepository<BankAccount> accounts,
    IRepository<SalesMarginFact> facts,
    IQueryExecutor executor)
{
    private const string CancelledStatus = "cancelled";
    private const string VoidStatus = "void";

    /// <summary>Computes the balances.</summary>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances.</returns>
    public async Task<SnapshotValues> ComputeAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var monthStart = new DateOnly(date.Year, date.Month, 1);
        var sales = await executor.ToListAsync(
            invoices.Query()
                .Where(i => i.PostedAt != null && i.Date <= date)
                .Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.Status != CancelledStatus && i.Status != VoidStatus)
                .Select(i => new SalesRow(i.InvoiceType, i.TotalGross, i.TotalPaid, i.DueDate, i.Date, i.ExchangeRate)),
            cancellationToken).ConfigureAwait(false);
        var bills = await executor.ToListAsync(
            purchases.Query()
                .Where(p => p.Date <= date)
                .Select(p => new PurchaseRow(p.DocumentType, p.TotalAmount, p.TotalPaid, p.Date, p.ExchangeRate)),
            cancellationToken).ConfigureAwait(false);
        var endOfDay = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        var stock = await executor.ToListAsync(
            movements.Query().Where(m => m.CreatedAt <= endOfDay).Select(m => new StockRow(m.Type, m.Quantity, m.UnitCost)),
            cancellationToken).ConfigureAwait(false);
        var cash = await executor.ToListAsync(accounts.Query().Select(a => a.CurrentBalance), cancellationToken).ConfigureAwait(false);
        var cogs = await executor.ToListAsync(
            facts.Query().Where(f => f.PostingDate >= monthStart && f.PostingDate <= date).Select(f => f.DirectCogsAmount),
            cancellationToken).ConfigureAwait(false);

        var receivables = sales.Select(s => (Sale: s, Balance: (s.TotalGross - s.TotalPaid) * Rate(s.ExchangeRate) * Sign(s))).ToList();
        return new SnapshotValues
        {
            AccountsReceivableBalance = ControllingMath.Amount(receivables.Sum(r => r.Balance)),
            OverdueReceivablesBalance = ControllingMath.Amount(receivables.Where(r => r.Sale.DueDate < date && r.Balance > 0m).Sum(r => r.Balance)),
            CreditSalesPeriod = ControllingMath.Amount(sales.Where(s => s.Date >= monthStart).Sum(s => s.TotalGross * Rate(s.ExchangeRate) * Sign(s))),
            AccountsPayableBalance = ControllingMath.Amount(bills.Sum(b => (b.TotalAmount - b.TotalPaid) * Rate(b.ExchangeRate) * Sign(b))),
            CreditPurchasesPeriod = ControllingMath.Amount(bills.Where(b => b.Date >= monthStart).Sum(b => b.TotalAmount * Rate(b.ExchangeRate) * Sign(b))),
            InventoryValuationBalance = ControllingMath.Amount(stock.Sum(m => Signed(m) * m.UnitCost)),
            CashAndBankBalance = ControllingMath.Amount(cash.Sum()),
            CogsPeriod = ControllingMath.Amount(cogs.Sum()),
        };
    }

    private static decimal Rate(decimal? value) => value is null or 0m ? 1m : value.Value;

    private static decimal Sign(SalesRow sale) =>
        string.Equals(sale.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -1m : 1m;

    private static decimal Sign(PurchaseRow bill) =>
        string.Equals(bill.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal) ? -1m : 1m;

    private static decimal Signed(StockRow movement) => movement.Type switch
    {
        StockMovement.Out => -movement.Quantity,
        StockMovement.Transfer => 0m,
        _ => movement.Quantity,
    };

    private sealed record SalesRow(string InvoiceType, decimal TotalGross, decimal TotalPaid, DateOnly? DueDate, DateOnly Date, decimal ExchangeRate);

    private sealed record PurchaseRow(string DocumentType, decimal TotalAmount, decimal TotalPaid, DateOnly Date, decimal? ExchangeRate);

    private sealed record StockRow(string Type, decimal Quantity, decimal UnitCost);
}
