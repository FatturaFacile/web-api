// <copyright file="PaymentBatchOutcomeApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Applies the outcome of the bank to an exported payment batch (Laravel "PaymentFactoryService::applyBankOutcome"), the only place where
/// a payment becomes real: an executed payment is settled (see <see cref="PaymentLineSettler"/>), a rejected one is closed with the
/// reason of the bank, which frees its invoice for a new run, and the status of the batch follows its payments. The changes are not
/// saved here.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="executions">The exports.</param>
/// <param name="settler">The settlement of the executed payments.</param>
/// <param name="clock">The clock.</param>
public sealed class PaymentBatchOutcomeApplier(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    IRepository<PaymentExecution> executions,
    PaymentLineSettler settler,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Applies an outcome to the payments of a batch that waits for it.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <param name="payments">Every payment of the batch.</param>
    /// <param name="executed">The payments the bank executed.</param>
    /// <param name="rejected">The payments the bank rejected, with the reason.</param>
    /// <param name="outcome">The reference, the status and the answer of the bank.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the outcome is applied.</returns>
    /// <exception cref="FieldRuleViolationException">The batch is a Ri.Ba. collection or has no exported file waiting for an outcome.</exception>
    public Task ApplyAsync(
        PaymentBatch batch,
        IReadOnlyList<PaymentLine> payments,
        IReadOnlySet<Guid> executed,
        IReadOnlyDictionary<Guid, PaymentLineRejection> rejected,
        PaymentBankOutcome outcome,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(payments);
        ArgumentNullException.ThrowIfNull(executed);
        ArgumentNullException.ThrowIfNull(rejected);
        ArgumentNullException.ThrowIfNull(outcome);
        AssertWaiting(batch);
        return ApplyCoreAsync(batch, payments, executed, rejected, outcome, cancellationToken);
    }

    private static void AssertWaiting(PaymentBatch batch)
    {
        if (batch.IsRiba)
        {
            throw TreasuryErrors.BatchIsRiba(batch.BatchReference);
        }

        if (!batch.AwaitsOutcome)
        {
            throw TreasuryErrors.BatchNoOutcomeWaiting(batch.BatchReference);
        }
    }

    private static string StatusOf(IReadOnlyList<PaymentLine> payments)
    {
        var pending = payments.Any(l => string.Equals(l.Status, PaymentLineStatuses.Pending, StringComparison.Ordinal));
        var done = payments.Any(l => string.Equals(l.Status, PaymentLineStatuses.Executed, StringComparison.Ordinal));
        var refused = payments.Any(l => string.Equals(l.Status, PaymentLineStatuses.Rejected, StringComparison.Ordinal));
        return (pending, done, refused) switch
        {
            (true, true, _) => PaymentBatchStatuses.PartiallyExecuted,
            (true, false, _) => PaymentBatchStatuses.Exported,
            (false, true, true) => PaymentBatchStatuses.PartiallyExecuted,
            (false, true, false) => PaymentBatchStatuses.Executed,
            _ => PaymentBatchStatuses.Rejected,
        };
    }

    private async Task ApplyCoreAsync(
        PaymentBatch batch,
        IReadOnlyList<PaymentLine> payments,
        IReadOnlySet<Guid> executed,
        IReadOnlyDictionary<Guid, PaymentLineRejection> rejected,
        PaymentBankOutcome outcome,
        CancellationToken cancellationToken)
    {
        var executedLines = payments.Where(l => executed.Contains(l.Id)).ToList();
        if (executedLines.Count > 0)
        {
            await settler.SettleAsync(batch, executedLines, outcome, cancellationToken).ConfigureAwait(false);
        }

        foreach (var line in payments.Where(l => rejected.ContainsKey(l.Id)))
        {
            var reason = rejected[line.Id];
            line.Reject(reason.Code, reason.Info ?? "Rejected by the bank");
            lines.Update(line);
        }

        batch.Settle(StatusOf(payments));
        batches.Update(batch);
        var execution = (await executions.ListAsync(e => e.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.Id)
            .FirstOrDefault();
        if (execution is not null)
        {
            execution.RecordOutcome(outcome.BankReference, outcome.StatusCode, executedLines.Count > 0 ? clock.UtcNow : null, outcome.PayloadJson);
            executions.Update(execution);
        }
    }
}
