// <copyright file="PayableBatchPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Plans the payment runs of the supplier ledger (Laravel "PaymentRunService": proposal and the planning of a new run): picks
/// the candidates, narrows them to the items ticked by the user and runs the planner.
/// </summary>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="candidates">The candidate selection.</param>
/// <param name="terms">The cash-discount terms.</param>
/// <param name="items">The open items.</param>
public sealed class PayableBatchPlanner(
    PayableOpenItemSynchronizer synchronizer,
    PayableCandidates candidates,
    SkontoTermsResolver terms,
    IRepository<PayableOpenItem> items)
{
    /// <summary>
    /// What a run with these criteria would contain, without saving it.
    /// </summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan and what it was drawn from.</returns>
    public Task<PayableProposal> ProposeAsync(PayableBatchCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return ProposeCoreAsync(criteria, cancellationToken);
    }

    /// <summary>
    /// Plans the run a user asked for: the items ticked are taken whether or not they are due.
    /// </summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<PaymentRunPlan> PlanNewRunAsync(PayableBatchCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return PlanNewRunCoreAsync(criteria, cancellationToken);
    }

    /// <summary>
    /// Plans a run from the invoices and credit notes the caller already chose: every invoice is taken, whether or not it is due
    /// (the draft run being edited keeps exactly its invoices).
    /// </summary>
    /// <param name="debits">The invoices.</param>
    /// <param name="credits">The credit notes that may be offset.</param>
    /// <param name="excluded">The invoices left out, which the plan reports.</param>
    /// <param name="criteria">The criteria of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<PaymentRunPlan> PlanSelectedAsync(
        IReadOnlyList<PayableOpenItem> debits,
        IReadOnlyList<PayableOpenItem> credits,
        IReadOnlyList<PlannedExclusion> excluded,
        PayableBatchCriteria criteria,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(debits);
        ArgumentNullException.ThrowIfNull(credits);
        ArgumentNullException.ThrowIfNull(excluded);
        ArgumentNullException.ThrowIfNull(criteria);
        return PlanAsync(debits, credits, excluded, criteria, selectAll: true, cancellationToken);
    }

    private static (IReadOnlyList<PayableOpenItem> Debits, IReadOnlyList<PayableOpenItem> Credits, bool ExplicitPick) Restrict(PayableCandidateSet set, PayableBatchCriteria criteria)
    {
        var itemIds = criteria.ItemIds?.ToHashSet();
        var setOffIds = criteria.SetOffIds?.ToHashSet();
        return (
            itemIds is null ? set.Debits : [.. set.Debits.Where(i => itemIds.Contains(i.Id))],
            setOffIds is null ? set.Credits : [.. set.Credits.Where(c => setOffIds.Contains(c.Id))],
            itemIds is not null);
    }

    private async Task<PaymentRunPlan> PlanAsync(
        IReadOnlyList<PayableOpenItem> debits,
        IReadOnlyList<PayableOpenItem> credits,
        IReadOnlyList<PlannedExclusion> excluded,
        PayableBatchCriteria criteria,
        bool selectAll,
        CancellationToken cancellationToken)
    {
        var termsByItem = await terms.ForItemsAsync(debits, cancellationToken).ConfigureAwait(false);
        var shape = new PlanCriteria(criteria.CutoffDate, criteria.ExecutionDate, criteria.IncludeSkonto, criteria.NetCreditNotes, criteria.Currency, selectAll);
        return PaymentRunPlanner.Plan(debits, credits, termsByItem, shape, excluded);
    }

    private async Task<IReadOnlyList<PayableOpenItem>> InRunAsync(PayableBatchCriteria criteria, CancellationToken cancellationToken)
    {
        var cutoff = criteria.CutoffDate;
        var currency = criteria.Currency;
        string[] inRun = [PayableItemStatuses.InProposal, PayableItemStatuses.Authorized];
        var rows = await items.ListAsync(
            i => i.Currency == currency
                && i.Kind == PayableKinds.Invoice
                && inRun.Contains(i.Status)
                && i.DueDate <= cutoff,
            cancellationToken).ConfigureAwait(false);
        return criteria.SupplierIds is { Count: > 0 } restricted
            ? [.. rows.Where(i => restricted.Contains(i.SupplierId))]
            : rows;
    }

    private async Task<PayableProposal> ProposeCoreAsync(PayableBatchCriteria criteria, CancellationToken cancellationToken)
    {
        await synchronizer.EnsureAsync(supplierId: null, cancellationToken).ConfigureAwait(false);
        var set = await candidates.LoadAsync(criteria.Currency, criteria.SupplierIds, criteria.CutoffDate, cancellationToken).ConfigureAwait(false);
        var all = await PlanAsync(set.Debits, set.Credits, set.Excluded, criteria, selectAll: false, cancellationToken).ConfigureAwait(false);
        var selected = all.Items.Where(r => string.Equals(r.Kind, PayableKinds.Invoice, StringComparison.Ordinal)).Select(r => r.OpenItemId).ToHashSet();
        var proposed = set.Debits.Where(i => selected.Contains(i.Id)).ToList();
        var (debits, credits, explicitPick) = Restrict(set, criteria);
        var plan = explicitPick || credits.Count != set.Credits.Count
            ? await PlanAsync(debits, credits, set.Excluded, criteria, explicitPick, cancellationToken).ConfigureAwait(false)
            : all;
        var suppliers = proposed.Select(i => i.SupplierId).ToHashSet();
        return new PayableProposal(
            plan,
            proposed,
            [.. set.Credits.Where(c => suppliers.Contains(c.SupplierId))],
            await InRunAsync(criteria, cancellationToken).ConfigureAwait(false));
    }

    private async Task<PaymentRunPlan> PlanNewRunCoreAsync(PayableBatchCriteria criteria, CancellationToken cancellationToken)
    {
        await synchronizer.EnsureAsync(supplierId: null, cancellationToken).ConfigureAwait(false);
        var set = await candidates.LoadAsync(criteria.Currency, criteria.SupplierIds, criteria.CutoffDate, cancellationToken).ConfigureAwait(false);
        var (debits, credits, explicitPick) = Restrict(set, criteria);
        return await PlanAsync(debits, credits, set.Excluded, criteria, explicitPick, cancellationToken).ConfigureAwait(false);
    }
}
