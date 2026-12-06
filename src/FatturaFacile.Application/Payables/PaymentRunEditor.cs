// <copyright file="PaymentRunEditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Edits a draft payment run (Laravel "PaymentRunService::removeItem"): an invoice is taken out, then the credit notes, the cash
/// discount and the transfers are worked out again. The last invoice removed cancels the run.
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="items">The open items.</param>
/// <param name="candidates">The candidate selection.</param>
/// <param name="planner">The batch planner.</param>
/// <param name="writer">The run writer.</param>
/// <param name="cleaner">The cleaner of the plan of a run.</param>
public sealed class PaymentRunEditor(
    PaymentRunLifecycle lifecycle,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayableOpenItem> items,
    PayableCandidates candidates,
    PayableBatchPlanner planner,
    PaymentRunWriter writer,
    PaymentRunPlanCleaner cleaner)
{
    /// <summary>
    /// Takes an invoice out of a draft run and plans the rest again.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="openItemId">The open item of the invoice.</param>
    /// <param name="actorId">Who edits the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not a draft.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The run or the item does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The row is a credit note offset.</exception>
    public Task<PayablePaymentRun> RemoveItemAsync(Guid runId, Guid openItemId, Guid? actorId, CancellationToken cancellationToken) =>
        RemoveItemCoreAsync(runId, openItemId, actorId, cancellationToken);

    private async Task<PayablePaymentRun> RemoveItemCoreAsync(Guid runId, Guid openItemId, Guid? actorId, CancellationToken cancellationToken)
    {
        var run = await lifecycle.FindAsync(runId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PaymentRunStatuses.Draft, StringComparison.Ordinal))
        {
            throw PayableErrors.StatusInvalid(run.Status);
        }

        var rows = await runItems.ListAsync(r => r.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        var row = rows.FirstOrDefault(r => r.OpenItemId == openItemId) ?? throw PayableErrors.RunItemMissing();
        if (!string.Equals(row.Kind, PayableKinds.Invoice, StringComparison.Ordinal))
        {
            throw PayableErrors.CreditRowNotRemovable();
        }

        var keep = rows.Where(r => string.Equals(r.Kind, PayableKinds.Invoice, StringComparison.Ordinal) && r.OpenItemId != openItemId).Select(r => r.OpenItemId).ToList();
        await lifecycle.ReleaseItemsAsync(run, PayableOpenItemEvent.RunItemRemoved, actorId, reason: null, cancellationToken).ConfigureAwait(false);
        await cleaner.ClearAsync(run, rows, cancellationToken).ConfigureAwait(false);
        if (keep.Count == 0)
        {
            run.Empty(run.Excluded);
            return run;
        }

        var kept = await LoadAsync(keep, cancellationToken).ConfigureAwait(false);
        var excluded = kept.Where(i => i.IsHeld).Select(i => PayableCandidates.Exclusion(i, PayableCandidates.HoldReason(i))).ToList();
        var debits = kept.Where(i => string.Equals(i.Status, PayableItemStatuses.Open, StringComparison.Ordinal) && i.HasOpenBalance).ToList();
        var set = await candidates.LoadAsync(run.Currency, supplierIds: null, run.CutoffDate, cancellationToken).ConfigureAwait(false);
        var credits = set.Credits.Where(c => debits.Exists(d => d.SupplierId == c.SupplierId)).ToList();
        var criteria = new PayableBatchCriteria(run.Currency, run.CutoffDate, run.ExecutionDate, run.IncludeSkonto, SupplierIds: null, ItemIds: null, SetOffIds: null, run.NetCreditNotes);
        var plan = await planner.PlanSelectedAsync(debits, credits, excluded, criteria, cancellationToken).ConfigureAwait(false);
        if (plan.Items.Count == 0)
        {
            run.Empty(PaymentRunWriter.ExcludedJson(excluded));
            return run;
        }

        await writer.StoreAsync(run, plan, actorId, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<List<PayableOpenItem>> LoadAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var loaded = new List<PayableOpenItem>(ids.Count);
        foreach (var id in ids)
        {
            if (await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } item)
            {
                loaded.Add(item);
            }
        }

        return [.. loaded.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)];
    }
}
