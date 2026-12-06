// <copyright file="PaymentRunItemCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Closes the items of an executed run (Laravel "PaymentRunService::closeItem"): the item is paid when nothing is left, else it
/// goes back to open (a credit note used in part).
/// </summary>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="invoices">The received documents.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PaymentRunItemCloser(
    PayableOpenItemSynchronizer synchronizer,
    IRepository<PassiveInvoice> invoices,
    PayableEventLog log,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Refreshes the items from their documents (the payments are saved first, so the balances see them) and closes them.
    /// </summary>
    /// <param name="items">The tracked items of the run.</param>
    /// <param name="run">The executed run.</param>
    /// <param name="actorId">Who executed the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are closed.</returns>
    public Task CloseAsync(IReadOnlyList<PayableOpenItem> items, PayablePaymentRun run, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(run);
        return CloseCoreAsync(items, run, actorId, cancellationToken);
    }

    private async Task CloseItemAsync(PayableOpenItem item, PayablePaymentRun run, Guid? actorId, CancellationToken cancellationToken)
    {
        if (item.PassiveInvoiceId is { } invoiceId
            && await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) is { } invoice)
        {
            _ = await synchronizer.SyncInvoiceAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        var to = item.HasOpenBalance ? PayableItemStatuses.Open : PayableItemStatuses.Paid;
        item.MoveTo(to);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["payment_run_id"] = run.Id,
            ["run_number"] = run.RunNumber,
        };
        await log.RecordAsync(
            item,
            string.Equals(to, PayableItemStatuses.Paid, StringComparison.Ordinal) ? PayableOpenItemEvent.PaidEvent : PayableOpenItemEvent.PartiallyPaidEvent,
            PayableItemStatuses.Authorized,
            to,
            reason: null,
            actorId,
            context,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task CloseCoreAsync(IReadOnlyList<PayableOpenItem> items, PayablePaymentRun run, Guid? actorId, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            await CloseItemAsync(item, run, actorId, cancellationToken).ConfigureAwait(false);
        }
    }
}
