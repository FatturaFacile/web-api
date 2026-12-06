// <copyright file="PaymentRunLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The approval workflow of the payment runs (Laravel "PaymentRunService"): draft, then the CFO approval, then the execution.
/// <code language="text">
///   draft -> pending_cfo_approval -> authorized -> executed
///                   |                    |
///                   +-> rejected         +-> cancelled   (a draft can be cancelled, a pending run recalled)
/// </code>
/// The run reserves its open items; the CFO who approves cannot be the person who prepared or submitted the run. Every method
/// changes tracked entities and saves nothing.
/// </summary>
/// <param name="runs">The payment runs.</param>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="items">The open items.</param>
/// <param name="guard">The preventive payment block.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="clock">The clock.</param>
public sealed class PaymentRunLifecycle(
    IRepository<PayablePaymentRun> runs,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayableOpenItem> items,
    PaymentRunGuard guard,
    PayableEventLog log,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Finds a run of the tenant.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The run does not exist for the tenant.</exception>
    public async Task<PayablePaymentRun> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayableErrors.RunNotFound();

    /// <summary>
    /// Sends the draft to the CFO.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="actorId">Who submits it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run awaiting approval.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not a draft, an item is held or an item changed.</exception>
    public async Task<PayablePaymentRun> SubmitAsync(Guid runId, Guid? actorId, CancellationToken cancellationToken)
    {
        var run = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        EnsureStatus(run, PaymentRunStatuses.Draft);
        _ = await guard.EnsurePayableAsync(run, PayableItemStatuses.InProposal, cancellationToken).ConfigureAwait(false);
        run.Submit(actorId, clock.UtcNow);
        return run;
    }

    /// <summary>
    /// The CFO authorizes the run: its items become authorized.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="approverId">The CFO.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authorized run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The approver prepared or submitted the run.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not waiting for approval, an item is held or changed.</exception>
    public async Task<PayablePaymentRun> ApproveAsync(Guid runId, Guid approverId, CancellationToken cancellationToken)
    {
        var run = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        EnsureStatus(run, PaymentRunStatuses.PendingCfoApproval);
        if (approverId == run.CreatedBy || approverId == run.SubmittedBy)
        {
            throw PayableErrors.Segregation();
        }

        var tracked = await guard.EnsurePayableAsync(run, PayableItemStatuses.InProposal, cancellationToken).ConfigureAwait(false);
        foreach (var item in tracked)
        {
            item.MoveTo(PayableItemStatuses.Authorized);
            await log.RecordAsync(item, PayableOpenItemEvent.AuthorizedEvent, PayableItemStatuses.InProposal, PayableItemStatuses.Authorized, reason: null, approverId, RunContext(run), cancellationToken).ConfigureAwait(false);
        }

        run.Approve(approverId, clock.UtcNow);
        return run;
    }

    /// <summary>
    /// The CFO refuses the run: its items are free again.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="rejectedBy">The CFO.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not waiting for approval.</exception>
    public async Task<PayablePaymentRun> RejectAsync(Guid runId, Guid rejectedBy, string reason, CancellationToken cancellationToken)
    {
        var run = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        EnsureStatus(run, PaymentRunStatuses.PendingCfoApproval);
        await ReleaseItemsAsync(run, PayableOpenItemEvent.RunRejected, rejectedBy, reason, cancellationToken).ConfigureAwait(false);
        run.Reject(rejectedBy, clock.UtcNow, reason);
        return run;
    }

    /// <summary>
    /// Takes a run back from the CFO to edit it.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not waiting for approval.</exception>
    public async Task<PayablePaymentRun> RecallAsync(Guid runId, CancellationToken cancellationToken)
    {
        var run = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        EnsureStatus(run, PaymentRunStatuses.PendingCfoApproval);
        run.Recall();
        return run;
    }

    /// <summary>
    /// Drops a run that was not executed: its items are free again.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="actorId">Who cancels it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is already executed, rejected or cancelled.</exception>
    public Task<PayablePaymentRun> CancelAsync(Guid runId, Guid? actorId, CancellationToken cancellationToken) =>
        CancelAsync(runId, actorId, reason: null, cancellationToken);

    /// <summary>
    /// Drops a run that was not executed, with the reason audited on its items and appended to its notes.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="actorId">Who cancels it.</param>
    /// <param name="reason">Why, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is already executed, rejected or cancelled.</exception>
    public async Task<PayablePaymentRun> CancelAsync(Guid runId, Guid? actorId, string? reason, CancellationToken cancellationToken)
    {
        var run = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        if (!PaymentRunStatuses.IsActive(run.Status))
        {
            throw PayableErrors.StatusInvalid(run.Status);
        }

        await ReleaseItemsAsync(run, PayableOpenItemEvent.RunCancelled, actorId, reason, cancellationToken).ConfigureAwait(false);
        run.Cancel(reason);
        return run;
    }

    /// <summary>
    /// Frees the items of a run that leaves the pipeline. An item that was put on hold meanwhile keeps its hold.
    /// </summary>
    /// <param name="run">The run that leaves the pipeline.</param>
    /// <param name="eventName">The event written in the history of every item.</param>
    /// <param name="actorId">Who caused the change.</param>
    /// <param name="reason">The audited reason, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are free.</returns>
    public Task ReleaseItemsAsync(PayablePaymentRun run, string eventName, Guid? actorId, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ReleaseItemsCoreAsync(run, eventName, actorId, reason, cancellationToken);
    }

    private static void EnsureStatus(PayablePaymentRun run, string expected)
    {
        if (!string.Equals(run.Status, expected, StringComparison.Ordinal))
        {
            throw PayableErrors.StatusInvalid(run.Status);
        }
    }

    private static Dictionary<string, object?> RunContext(PayablePaymentRun run) => new(StringComparer.Ordinal)
    {
        ["payment_run_id"] = run.Id,
        ["run_number"] = run.RunNumber,
    };

    private async Task ReleaseItemsCoreAsync(PayablePaymentRun run, string eventName, Guid? actorId, string? reason, CancellationToken cancellationToken)
    {
        var rows = await runItems.ListAsync(r => r.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            var item = await items.GetByIdAsync(row.OpenItemId, cancellationToken).ConfigureAwait(false);
            if (item is null)
            {
                continue;
            }

            if (!PayableItemStatuses.IsReserved(item.Status))
            {
                if (item.IsHeld && PayableItemStatuses.IsReserved(item.StatusBeforeHold))
                {
                    item.ForgetReservedStatusBeforeHold();
                }

                continue;
            }

            var from = item.Status;
            item.MoveTo(PayableItemStatuses.Open);
            await log.RecordAsync(item, eventName, from, PayableItemStatuses.Open, reason, actorId, RunContext(run), cancellationToken).ConfigureAwait(false);
        }
    }
}
