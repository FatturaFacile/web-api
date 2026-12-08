// <copyright file="JournalSubledgerWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Keeps the customer and supplier subledgers in step with the journal (Laravel "DoubleEntryPostingService" subledger methods): a
/// posted line of a receivable or payable account with a partner opens an item, a payment closes the item it settles, and a reversal
/// closes or reopens the items of the entry it cancels.
/// </summary>
/// <param name="customers">The customer subledger repository.</param>
/// <param name="suppliers">The supplier subledger repository.</param>
public sealed class JournalSubledgerWriter(IRepository<CustomerSubledgerItem> customers, IRepository<SupplierSubledgerItem> suppliers)
{
    /// <summary>
    /// The number of days after the posting date an open item falls due when the line states no due date.
    /// </summary>
    public const int DefaultDueDays = 30;

    private const string CustomerType = "customer";
    private const string SupplierType = "supplier";

    /// <summary>
    /// Opens the items of a posted line and settles the item the line pays.
    /// </summary>
    /// <param name="entry">The posted journal.</param>
    /// <param name="line">The line.</param>
    /// <param name="account">The account of the line.</param>
    /// <param name="input">The line as posted, with its due date and the entry it settles.</param>
    /// <param name="opened">The items opened by the earlier lines of the journal, which this call extends.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the subledgers are updated.</returns>
    public Task PostLineAsync(
        JournalEntry entry,
        JournalLine line,
        LedgerAccount account,
        JournalPostingLine input,
        SubledgerOpenItems opened,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(opened);
        return PostLineCoreAsync(entry, line, account, input, opened, cancellationToken);
    }

    /// <summary>
    /// Mirrors a reversal in the subledgers: a reversed payment reopens the item it had settled; any other entry loses its open items,
    /// and only what had already been settled stays as a counter item.
    /// </summary>
    /// <param name="original">The reversed journal.</param>
    /// <param name="reversal">The reversal.</param>
    /// <param name="line">The line of the original.</param>
    /// <param name="reversalLine">The line of the reversal that cancels it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the subledgers are updated.</returns>
    public Task ReverseLineAsync(JournalEntry original, JournalEntry reversal, JournalLine line, JournalLine reversalLine, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(reversal);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(reversalLine);
        return (line.PartnerId, line.PartnerType) switch
        {
            ({ } partnerId, CustomerType) => ReverseCustomerAsync(original, reversal, line, reversalLine, partnerId, cancellationToken),
            ({ } partnerId, SupplierType) => ReverseSupplierAsync(original, reversal, line, reversalLine, partnerId, cancellationToken),
            _ => Task.CompletedTask,
        };
    }

    private static bool IsCustomerLine(LedgerAccount account, JournalLine line) =>
        string.Equals(account.ReconciliationType, CustomerType, StringComparison.Ordinal) || string.Equals(line.PartnerType, CustomerType, StringComparison.Ordinal);

    private static bool IsSupplierLine(LedgerAccount account, JournalLine line) =>
        string.Equals(account.ReconciliationType, SupplierType, StringComparison.Ordinal) || string.Equals(line.PartnerType, SupplierType, StringComparison.Ordinal);

    private static string SettledOrPartial(decimal open) => open == 0m ? SubledgerStatuses.Settled : SubledgerStatuses.Partial;

    private static bool IsUntouched(decimal open, decimal original) => open == original;

    /// <summary>
    /// Reads the first item that matches as a tracked entity, so that settling it is saved. Reading through the identifier also
    /// returns the instance that an earlier line of the same unit of work has already changed.
    /// </summary>
    /// <typeparam name="TItem">The subledger item type.</typeparam>
    /// <param name="repository">The subledger repository.</param>
    /// <param name="predicate">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked item, or <see langword="null"/> when none matches.</returns>
    private static async Task<TItem?> TrackedAsync<TItem>(IRepository<TItem> repository, Expression<Func<TItem, bool>> predicate, CancellationToken cancellationToken)
        where TItem : class, IEntity
    {
        var found = (await repository.ListAsync(predicate, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return found is null ? null : await repository.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task PostLineCoreAsync(
        JournalEntry entry,
        JournalLine line,
        LedgerAccount account,
        JournalPostingLine input,
        SubledgerOpenItems opened,
        CancellationToken cancellationToken)
    {
        if (line.PartnerId is { } partnerId)
        {
            var due = input.DueDate ?? entry.PostingDate.AddDays(DefaultDueDays);
            if (IsCustomerLine(account, line))
            {
                var amount = line.DebitAmount > 0m ? JournalAmounts.Ledger(line.DebitAmount) : -JournalAmounts.Ledger(line.CreditAmount);
                var item = new CustomerSubledgerItem(partnerId, entry.Id, entry.PostingDate, due, amount);
                item.UseCurrency(line.Currency);
                await customers.AddAsync(item, cancellationToken).ConfigureAwait(false);
                opened.Customers.Add(item);
            }

            if (IsSupplierLine(account, line))
            {
                var amount = line.CreditAmount > 0m ? JournalAmounts.Ledger(line.CreditAmount) : -JournalAmounts.Ledger(line.DebitAmount);
                var item = new SupplierSubledgerItem(partnerId, entry.Id, entry.PostingDate, due, amount);
                item.UseCurrency(line.Currency);
                await suppliers.AddAsync(item, cancellationToken).ConfigureAwait(false);
                opened.Suppliers.Add(item);
            }
        }

        if (input.SettlesEntryId is { } settledEntryId)
        {
            await SettleAsync(line, settledEntryId, opened, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SettleAsync(JournalLine line, Guid settledEntryId, SubledgerOpenItems opened, CancellationToken cancellationToken)
    {
        if (string.Equals(line.PartnerType, SupplierType, StringComparison.Ordinal))
        {
            var payment = opened.Suppliers.LastOrDefault(i => !string.Equals(i.Status, SubledgerStatuses.Settled, StringComparison.Ordinal));
            var item = await TrackedAsync(suppliers, i => i.JournalEntryId == settledEntryId, cancellationToken).ConfigureAwait(false);
            if (payment is null || item is null)
            {
                return;
            }

            var open = item.OpenAmount + payment.OpenAmount;
            item.Settle(JournalAmounts.Ledger(open), SettledOrPartial(open));
            payment.Settle(0m, SubledgerStatuses.Settled);
            return;
        }

        var customerPayment = opened.Customers.LastOrDefault(i => !string.Equals(i.Status, SubledgerStatuses.Settled, StringComparison.Ordinal));
        var customerItem = await TrackedAsync(customers, i => i.JournalEntryId == settledEntryId, cancellationToken).ConfigureAwait(false);
        if (customerPayment is null || customerItem is null)
        {
            return;
        }

        var customerOpen = customerItem.OpenAmount + customerPayment.OpenAmount;
        customerItem.Settle(JournalAmounts.Ledger(customerOpen), SettledOrPartial(customerOpen));
        customerPayment.Settle(0m, SubledgerStatuses.Settled);
    }

    private async Task ReverseCustomerAsync(JournalEntry original, JournalEntry reversal, JournalLine line, JournalLine reversalLine, Guid partnerId, CancellationToken cancellationToken)
    {
        var counterAmount = line.CreditAmount - line.DebitAmount;
        var originalId = original.Id;
        var item = await TrackedAsync(customers, i => i.JournalEntryId == originalId && i.CustomerId == partnerId, cancellationToken).ConfigureAwait(false);
        var counterOpen = counterAmount;
        if (item is not null && Guid.TryParse(line.ClearingReference, out var settledEntryId))
        {
            var settled = await TrackedAsync(customers, i => i.JournalEntryId == settledEntryId, cancellationToken).ConfigureAwait(false);
            if (settled is not null)
            {
                var open = settled.OpenAmount + counterAmount;
                settled.Settle(JournalAmounts.Ledger(open), IsUntouched(open, settled.OriginalAmount) ? SubledgerStatuses.Open : SettledOrPartial(open));
                counterOpen = 0m;
            }
        }
        else if (item is not null)
        {
            counterOpen = counterAmount + item.OpenAmount;
            item.Settle(0m, SubledgerStatuses.Settled);
        }

        var counter = new CustomerSubledgerItem(partnerId, reversal.Id, reversal.PostingDate, reversal.PostingDate, JournalAmounts.Ledger(counterAmount));
        counter.UseCurrency(reversalLine.Currency);
        counter.Settle(JournalAmounts.Ledger(counterOpen), counterOpen == 0m ? SubledgerStatuses.Settled : SubledgerStatuses.Open);
        await customers.AddAsync(counter, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReverseSupplierAsync(JournalEntry original, JournalEntry reversal, JournalLine line, JournalLine reversalLine, Guid partnerId, CancellationToken cancellationToken)
    {
        var counterAmount = line.DebitAmount - line.CreditAmount;
        var originalId = original.Id;
        var item = await TrackedAsync(suppliers, i => i.JournalEntryId == originalId && i.SupplierId == partnerId, cancellationToken).ConfigureAwait(false);
        var counterOpen = counterAmount;
        if (item is not null && Guid.TryParse(line.ClearingReference, out var settledEntryId))
        {
            var settled = await TrackedAsync(suppliers, i => i.JournalEntryId == settledEntryId, cancellationToken).ConfigureAwait(false);
            if (settled is not null)
            {
                var open = settled.OpenAmount + counterAmount;
                settled.Settle(JournalAmounts.Ledger(open), IsUntouched(open, settled.OriginalAmount) ? SubledgerStatuses.Open : SettledOrPartial(open));
                counterOpen = 0m;
            }
        }
        else if (item is not null)
        {
            counterOpen = counterAmount + item.OpenAmount;
            item.Settle(0m, SubledgerStatuses.Settled);
        }

        var counter = new SupplierSubledgerItem(partnerId, reversal.Id, reversal.PostingDate, reversal.PostingDate, JournalAmounts.Ledger(counterAmount));
        counter.UseCurrency(reversalLine.Currency);
        counter.Settle(JournalAmounts.Ledger(counterOpen), counterOpen == 0m ? SubledgerStatuses.Settled : SubledgerStatuses.Open);
        await suppliers.AddAsync(counter, cancellationToken).ConfigureAwait(false);
    }
}
