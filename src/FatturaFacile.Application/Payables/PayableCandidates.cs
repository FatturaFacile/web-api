// <copyright file="PayableCandidates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Selects the open items that may enter a payment run (Laravel "PaymentRunService::candidates"). An item in dispute or under
/// administrative block, or whose received document is not approved for payment, never enters a run.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="invoices">The received documents.</param>
public sealed class PayableCandidates(IRepository<PayableOpenItem> items, IRepository<PassiveInvoice> invoices)
{
    /// <summary>The reason of an item whose received document is not approved for payment.</summary>
    public const string InvoiceNotApproved = "invoice_not_approved";

    /// <summary>The reason of an item under administrative block.</summary>
    public const string AdministrativeBlock = "administrative_block";

    /// <summary>
    /// Gets why a held item is left out of a run.
    /// </summary>
    /// <param name="item">The held item.</param>
    /// <returns>"disputed" or "administrative_block".</returns>
    public static string HoldReason(PayableOpenItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return string.Equals(item.Status, PayableItemStatuses.Disputed, StringComparison.Ordinal) ? PayableItemStatuses.Disputed : AdministrativeBlock;
    }

    /// <summary>
    /// Builds the exclusion of an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="reason">Why it is left out.</param>
    /// <returns>The exclusion.</returns>
    public static PlannedExclusion Exclusion(PayableOpenItem item, string reason)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new PlannedExclusion(item.Id, item.DocumentNumber, item.SupplierId, reason);
    }

    /// <summary>
    /// Loads the candidates of a currency and, optionally, of some suppliers.
    /// </summary>
    /// <param name="currency">The currency, in capitals.</param>
    /// <param name="supplierIds">The suppliers, or <see langword="null"/> for every supplier.</param>
    /// <param name="cutoff">The cutoff date: only due invoices are reported as left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidates.</returns>
    public async Task<PayableCandidateSet> LoadAsync(string currency, IReadOnlyList<Guid>? supplierIds, DateOnly cutoff, CancellationToken cancellationToken)
    {
        var restricted = supplierIds is { Count: > 0 } ? supplierIds.ToList() : null;
        var statuses = new[] { PayableItemStatuses.Open, PayableItemStatuses.Disputed, PayableItemStatuses.Blocked };
        var rows = (await items.ListAsync(
                i => i.Currency == currency && i.OpenAmount > 0m && statuses.Contains(i.Status),
                cancellationToken).ConfigureAwait(false))
            .Where(i => restricted?.Contains(i.SupplierId) ?? true)
            .OrderBy(i => i.DueDate)
            .ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)
            .ToList();
        var documents = await LoadDocumentsAsync(rows, cancellationToken).ConfigureAwait(false);
        var debits = new List<PayableOpenItem>();
        var credits = new List<PayableOpenItem>();
        var excluded = new List<PlannedExclusion>();
        foreach (var item in rows)
        {
            var notApproved = item.PassiveInvoiceId is { } id && documents.GetValueOrDefault(id)?.IsPaymentBlocked == true;
            if (item.IsCreditNote)
            {
                if (string.Equals(item.Status, PayableItemStatuses.Open, StringComparison.Ordinal) && !notApproved)
                {
                    credits.Add(item);
                }

                continue;
            }

            if (item.IsHeld || notApproved)
            {
                if (item.DueDate <= cutoff)
                {
                    excluded.Add(Exclusion(item, item.IsHeld ? HoldReason(item) : InvoiceNotApproved));
                }

                continue;
            }

            debits.Add(item);
        }

        return new PayableCandidateSet(debits, credits, excluded);
    }

    private async Task<Dictionary<Guid, PassiveInvoice>> LoadDocumentsAsync(List<PayableOpenItem> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Where(i => i.PassiveInvoiceId is not null).Select(i => i.PassiveInvoiceId!.Value).Distinct().ToList();
        return ids.Count == 0
            ? []
            : (await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
    }
}
