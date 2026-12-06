// <copyright file="PaymentRunPlanCleaner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Deletes the plan of a draft payment run (its rows, transfers and offsets) before it is worked out again (Laravel
/// "PaymentRunService::clear"). The deletion is saved at once, so the items the run released are visible to the next selection.
/// </summary>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="transfers">The transfers of the runs.</param>
/// <param name="offsets">The credit note offsets of the runs.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PaymentRunPlanCleaner(
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRunTransfer> transfers,
    IRepository<PayablePaymentRunOffset> offsets,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Deletes the plan of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="rows">The rows of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the plan is deleted and saved.</returns>
    public Task ClearAsync(PayablePaymentRun run, IReadOnlyList<PayablePaymentRunItem> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(rows);
        return ClearCoreAsync(run, rows, cancellationToken);
    }

    private async Task ClearCoreAsync(PayablePaymentRun run, IReadOnlyList<PayablePaymentRunItem> rows, CancellationToken cancellationToken)
    {
        foreach (var offset in await offsets.ListAsync(o => o.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false))
        {
            offsets.Remove(offset);
        }

        foreach (var row in rows)
        {
            runItems.Remove(row);
        }

        foreach (var transfer in await transfers.ListAsync(t => t.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false))
        {
            transfers.Remove(transfer);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
