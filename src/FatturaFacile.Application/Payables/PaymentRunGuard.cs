// <copyright file="PaymentRunGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The preventive payment block of a run (Laravel "PaymentRunService::assertPayable"): a run holding an item in dispute or under
/// administrative block cannot move on, a supplier that cannot be paid stops it, and an item whose balance changed since the run
/// was prepared (a payment recorded elsewhere) must be proposed again.
/// </summary>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="items">The open items.</param>
/// <param name="invoices">The received documents.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="gate">The compliance gate of the payments.</param>
public sealed class PaymentRunGuard(
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayableOpenItem> items,
    IRepository<PassiveInvoice> invoices,
    PayableOpenItemSynchronizer synchronizer,
    ISupplierComplianceGate gate)
{
    /// <summary>
    /// Brings the items of the run in line with their documents and refuses the run when it cannot move on.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="expectedStatus">The status every item of the run must have.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked items of the run, oldest due date first.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">An item is held, not approved or changed.</exception>
    public async Task<IReadOnlyList<PayableOpenItem>> EnsurePayableAsync(PayablePaymentRun run, string expectedStatus, CancellationToken cancellationToken)
    {
        var rows = (await runItems.ListAsync(r => r.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.OpenItemId);
        var tracked = await LoadAsync([.. rows.Keys], cancellationToken).ConfigureAwait(false);

        var held = tracked.Where(i => i.IsHeld).ToList();
        if (held.Count > 0)
        {
            throw PayableErrors.HeldItems(Documents(held));
        }

        foreach (var supplierId in tracked.Select(i => i.SupplierId).Distinct())
        {
            await gate.AssertCanBePaidAsync(supplierId, cancellationToken).ConfigureAwait(false);
        }

        await EnsureApprovedAsync(tracked, cancellationToken).ConfigureAwait(false);
        var changed = tracked.FirstOrDefault(i => Changed(i, rows[i.Id], expectedStatus));
        return changed is null ? tracked : throw PayableErrors.ItemChanged(changed.DocumentNumber);
    }

    private static string Documents(IEnumerable<PayableOpenItem> source) => string.Join(", ", source.Select(i => i.DocumentNumber));

    private static bool Changed(PayableOpenItem item, PayablePaymentRunItem row, string expectedStatus)
    {
        var amountChanged = string.Equals(row.Kind, PayableKinds.Invoice, StringComparison.Ordinal)
            ? item.OpenAmount != row.OpenAmount
            : item.OpenAmount < row.CreditUsedAmount;
        return !string.Equals(item.Status, expectedStatus, StringComparison.Ordinal) || amountChanged;
    }

    private async Task<List<PayableOpenItem>> LoadAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var tracked = new List<PayableOpenItem>(ids.Count);
        foreach (var id in ids)
        {
            var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (item is not null)
            {
                tracked.Add(await synchronizer.RefreshAsync(item, cancellationToken).ConfigureAwait(false));
            }
        }

        return [.. tracked.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)];
    }

    private async Task EnsureApprovedAsync(List<PayableOpenItem> tracked, CancellationToken cancellationToken)
    {
        var documentIds = tracked.Where(i => i.PassiveInvoiceId is not null).Select(i => i.PassiveInvoiceId!.Value).ToList();
        if (documentIds.Count == 0)
        {
            return;
        }

        var blocked = (await invoices.ListAsync(i => documentIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .Where(i => i.IsPaymentBlocked)
            .Select(i => i.Id)
            .ToHashSet();
        var notApproved = tracked.Where(i => i.PassiveInvoiceId is { } id && blocked.Contains(id)).ToList();
        if (notApproved.Count > 0)
        {
            throw PayableErrors.UnapprovedInvoices(Documents(notApproved));
        }
    }
}
