// <copyright file="PurchaseOrderEncumbrancePoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Books the commitment of an approved purchase order in the management ledger (Laravel "ProcurementAccountingListener"): debit
/// encumbrance expense 6990, credit reserve for encumbrances 3990. Cancelling the order reverses the commitment it booked. The
/// statutory books are not touched.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The posting accounts.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="logger">The logger.</param>
public sealed partial class PurchaseOrderEncumbrancePoster(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    ITenantCalendar calendar,
    ILogger<PurchaseOrderEncumbrancePoster> logger)
{
    /// <summary>
    /// Books the commitment of an order that has just been approved. As in Laravel, where the commitment is booked after the
    /// approval committed, a ledger that refuses it (no open period, no exchange rate) leaves the approval in place.
    /// </summary>
    /// <param name="order">The approved order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the commitment is booked or skipped.</returns>
    public Task CommitAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.TotalAmount > 0m ? CommitCoreAsync(order, cancellationToken) : Task.CompletedTask;
    }

    /// <summary>
    /// Reverses the commitment of a cancelled order; an order that booked none is left alone.
    /// </summary>
    /// <param name="order">The cancelled order.</param>
    /// <param name="reason">The reason of the cancellation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the commitment is released.</returns>
    /// <exception cref="RequestValidationException">The period of today does not accept the reversal.</exception>
    public Task ReleaseAsync(PurchaseOrder order, string reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(reason);
        return ReleaseCoreAsync(order, reason, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The commitment of purchase order {OrderId} was not booked.")]
    private static partial void LogNotBooked(ILogger logger, Exception exception, Guid orderId);

    private async Task CommitCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var expense = await accounts.ByCodeAsync("6990", "Encumbrance Expense", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var reserve = await accounts.ByCodeAsync("3990", "Reserve for Encumbrances", LedgerAccountTypes.Equity, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await poster.PostAsync(
                new SourcePosting(
                    JournalTypes.PurchaseOrderSource,
                    order.Id,
                    today,
                    "PO Encumbrance Commitment for " + order.OrderNumber,
                    [
                        new() { AccountId = expense, DebitAmount = order.TotalAmount, Currency = order.Currency, Description = "PO Encumbrance" },
                        new() { AccountId = reserve, CreditAmount = order.TotalAmount, Currency = order.Currency, Description = "PO Encumbrance Reserve" },
                    ],
                    order.OrderNumber,
                    "ENC-" + order.OrderNumber)
                {
                    LedgerType = JournalTypes.ManagementLedger,
                },
                cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is RequestValidationException or BusinessRuleViolationException)
        {
            LogNotBooked(logger, exception, order.Id);
        }
    }

    private async Task ReleaseCoreAsync(PurchaseOrder order, string reason, CancellationToken cancellationToken)
    {
        if (await poster.FindAsync(JournalTypes.PurchaseOrderSource, order.Id, cancellationToken).ConfigureAwait(false) is not { IsPosted: true } entry)
        {
            return;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        _ = await poster.ReverseAsync(entry.Id, today, "PO Encumbrance Reversal: " + reason, cancellationToken).ConfigureAwait(false);
    }
}
