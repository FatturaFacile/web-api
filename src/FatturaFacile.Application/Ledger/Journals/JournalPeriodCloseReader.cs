// <copyright file="JournalPeriodCloseReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Reads the journals of a fiscal period for its close checklist (Laravel "PeriodCloseChecklistService::checks"): the drafts, the
/// journals waiting for approval, the recurring journals and the automatic reversals still due, the posted entries whose lines do not
/// balance, and the customer and supplier control accounts that differ from their open items.
/// </summary>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="recurring">The recurring journal repository.</param>
/// <param name="customers">The customer subledger repository.</param>
/// <param name="suppliers">The supplier subledger repository.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="executor">The query executor.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The ledger tables the period close checklist reads.")]
public sealed class JournalPeriodCloseReader(
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<RecurringJournal> recurring,
    IRepository<CustomerSubledgerItem> customers,
    IRepository<SupplierSubledgerItem> suppliers,
    AccountingCurrency currency,
    IQueryExecutor executor) : IPeriodCloseLedgerReader
{
    private const decimal BalanceTolerance = 0.00005m;
    private const string CustomerType = "customer";
    private const string SupplierType = "supplier";

    /// <inheritdoc/>
    public Task<PeriodCloseFindings> ReadAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return ReadCoreAsync(period, cancellationToken);
    }

    private static decimal Cents(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<PeriodCloseFindings> ReadCoreAsync(FiscalPeriod period, CancellationToken cancellationToken)
    {
        var periodId = period.Id;
        var start = period.StartDate;
        var end = period.EndDate;
        var drafts = await entries.CountAsync(e => e.FiscalPeriodId == periodId && e.Status == JournalStatuses.Draft, cancellationToken).ConfigureAwait(false);
        var pending = await entries.CountAsync(e => e.FiscalPeriodId == periodId && e.Status == JournalStatuses.PendingApproval, cancellationToken).ConfigureAwait(false);
        var reversalsDue = await entries.CountAsync(
            e => e.Status == JournalStatuses.Posted && e.AutoReverseOn != null && e.AutoReverseOn >= start && e.AutoReverseOn <= end,
            cancellationToken).ConfigureAwait(false);
        var recurringDue = await recurring.CountAsync(r => r.Status == RecurringStatuses.Active && r.NextRunDate <= end, cancellationToken).ConfigureAwait(false);
        var unbalanced = await CountUnbalancedAsync(periodId, cancellationToken).ConfigureAwait(false);
        var differences = await ControlDifferencesAsync(end, cancellationToken).ConfigureAwait(false);
        return new PeriodCloseFindings(drafts, pending, recurringDue, reversalsDue, unbalanced, differences);
    }

    private async Task<int> CountUnbalancedAsync(Guid periodId, CancellationToken cancellationToken)
    {
        var query =
            from line in lines.Query()
            join entry in entries.Query() on line.JournalEntryId equals entry.Id
            where entry.FiscalPeriodId == periodId && (entry.Status == JournalStatuses.Posted || entry.Status == JournalStatuses.Reversed)
            select new Movement(entry.Id, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows
            .GroupBy(r => r.EntryId)
            .Count(g => Math.Abs(g.Sum(r => r.FunctionalDebit ?? r.Debit) - g.Sum(r => r.FunctionalCredit ?? r.Credit)) >= BalanceTolerance);
    }

    private async Task<int> ControlDifferencesAsync(DateOnly end, CancellationToken cancellationToken)
    {
        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var differences = 0;
        var customerLedger = await ControlBalanceAsync(CustomerType, end, cancellationToken).ConfigureAwait(false);
        var customerOpen = await CustomerOpenAsync(end, accounting, cancellationToken).ConfigureAwait(false);
        if (Cents(customerLedger) != Cents(customerOpen))
        {
            differences++;
        }

        var supplierLedger = await ControlBalanceAsync(SupplierType, end, cancellationToken).ConfigureAwait(false);
        var supplierOpen = await SupplierOpenAsync(end, accounting, cancellationToken).ConfigureAwait(false);
        if (Cents(-supplierLedger) != Cents(supplierOpen))
        {
            differences++;
        }

        return differences;
    }

    private async Task<decimal> ControlBalanceAsync(string reconciliationType, DateOnly end, CancellationToken cancellationToken)
    {
        var posted = entries.Query()
            .Where(e => e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed)
            .Where(e => e.JournalType != JournalTypes.Opening && e.SourceDocumentType != JournalTypes.FxRevaluationSource)
            .Where(e => e.PostingDate <= end);
        var query =
            from line in lines.Query()
            join entry in posted on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where account.ReconciliationType == reconciliationType
            select new Movement(entry.Id, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows.Sum(r => (r.FunctionalDebit ?? r.Debit) - (r.FunctionalCredit ?? r.Credit));
    }

    private async Task<decimal> CustomerOpenAsync(DateOnly end, string accounting, CancellationToken cancellationToken)
    {
        var items = await customers.ListAsync(i => i.PostingDate <= end, cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var item in items)
        {
            total += await OpenInAccountingAsync(item.OpenAmount, item.Currency, item.JournalEntryId, item.CustomerId, accounting, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }

    private async Task<decimal> SupplierOpenAsync(DateOnly end, string accounting, CancellationToken cancellationToken)
    {
        var items = await suppliers.ListAsync(i => i.PostingDate <= end, cancellationToken).ConfigureAwait(false);
        var total = 0m;
        foreach (var item in items)
        {
            total += await OpenInAccountingAsync(item.OpenAmount, item.Currency, item.JournalEntryId, item.SupplierId, accounting, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }

    private async Task<decimal> OpenInAccountingAsync(decimal open, string itemCurrency, Guid entryId, Guid partnerId, string accounting, CancellationToken cancellationToken)
    {
        if (string.Equals(itemCurrency, accounting, StringComparison.OrdinalIgnoreCase))
        {
            return open;
        }

        var opening = (await lines.ListAsync(l => l.JournalEntryId == entryId && l.PartnerId == partnerId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.LineNumber)
            .FirstOrDefault();
        return Cents(open * (opening?.ExchangeRate ?? 1m));
    }

    private sealed record Movement(Guid EntryId, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
