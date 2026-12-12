// <copyright file="RibaSettler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Closes the payment line of a receipt that reached its outcome and gives the payment batch the status its receipts add up to (Laravel
/// "RibaService::settle"): partially executed while a receipt waits for its outcome or both a paid and an unpaid one exist, executed when
/// every receipt was paid, rejected when none was. The changes are not saved here.
/// </summary>
/// <param name="repositories">The repositories.</param>
public sealed class RibaSettler(RibaRepositories repositories)
{
    /// <summary>The error code a payment line of an unpaid receipt is rejected with.</summary>
    public const string UnpaidCode = "UNPAID";

    /// <summary>
    /// Settles the line and the batch of a receipt whose status was just changed.
    /// </summary>
    /// <param name="receipt">The receipt, with its new status (not saved yet).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the line and the batch are updated.</returns>
    public Task SettleAsync(RibaReceipt receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return SettleCoreAsync(receipt, cancellationToken);
    }

    private static string BatchStatusOf(IReadOnlyList<RibaReceipt> receipts)
    {
        var waiting = receipts.Any(r => string.Equals(r.Status, RibaReceiptStatuses.Presented, StringComparison.Ordinal));
        var hasPaid = receipts.Any(r => string.Equals(r.Status, RibaReceiptStatuses.Paid, StringComparison.Ordinal));
        var hasUnpaid = receipts.Any(r => string.Equals(r.Status, RibaReceiptStatuses.Unpaid, StringComparison.Ordinal));
        return (waiting || (hasPaid && hasUnpaid), hasPaid) switch
        {
            (true, _) => PaymentBatchStatuses.PartiallyExecuted,
            (_, true) => PaymentBatchStatuses.Executed,
            _ => PaymentBatchStatuses.Rejected,
        };
    }

    private async Task SettleCoreAsync(RibaReceipt receipt, CancellationToken cancellationToken)
    {
        var line = await repositories.Lines.GetByIdAsync(receipt.PaymentLineId, cancellationToken).ConfigureAwait(false);
        if (line is not null)
        {
            if (string.Equals(receipt.Status, RibaReceiptStatuses.Paid, StringComparison.Ordinal))
            {
                line.Execute();
            }
            else
            {
                line.Reject(UnpaidCode, receipt.UnpaidReason ?? string.Empty);
            }

            repositories.Lines.Update(line);
        }

        var stored = await repositories.Receipts.ListAsync(r => r.PaymentBatchId == receipt.PaymentBatchId, cancellationToken).ConfigureAwait(false);
        var batch = await repositories.Batches.GetByIdAsync(receipt.PaymentBatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        batch.Settle(BatchStatusOf([.. stored.Select(r => r.Id == receipt.Id ? receipt : r)]));
        repositories.Batches.Update(batch);
    }
}
