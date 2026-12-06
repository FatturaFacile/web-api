// <copyright file="PayablesInvoiceHoldGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Adapter of the invoice matching on the supplier ledger (Laravel "MatchingHoldGateway"): a blocked match blocks the open item of
/// the invoice, a credit note request puts it in dispute, and a resolved or overridden match releases it. A hold of someone else is
/// left alone; the history of the open item records every change with the reason.
/// </summary>
/// <param name="items">The open items of the supplier ledger.</param>
/// <param name="holds">The holds of the supplier ledger.</param>
public sealed class PayablesInvoiceHoldGateway(IRepository<PayableOpenItem> items, PayableItemHolds holds) : IInvoiceHoldGateway
{
    private const string ChangedReason = "Match status changed";

    /// <inheritdoc/>
    public Task<bool> HoldAsync(Guid passiveInvoiceId, bool dispute, string reason, CancellationToken cancellationToken) =>
        HoldCoreAsync(passiveInvoiceId, dispute, reason, cancellationToken);

    /// <inheritdoc/>
    public Task<bool> ReleaseAsync(Guid passiveInvoiceId, string reason, CancellationToken cancellationToken) =>
        ReleaseCoreAsync(passiveInvoiceId, reason, cancellationToken);

    private static bool PlacedByMatching(PayableOpenItem item) =>
        item.HoldReason?.StartsWith(IInvoiceHoldGateway.ReasonPrefix, StringComparison.Ordinal) == true;

    private async Task<PayableOpenItem?> ItemAsync(Guid passiveInvoiceId, CancellationToken cancellationToken) =>
        (await items.ListAsync(i => i.PassiveInvoiceId == passiveInvoiceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<bool> HoldCoreAsync(Guid passiveInvoiceId, bool dispute, string reason, CancellationToken cancellationToken)
    {
        var item = await ItemAsync(passiveInvoiceId, cancellationToken).ConfigureAwait(false);
        if (item is null || string.Equals(item.Status, PayableItemStatuses.Paid, StringComparison.Ordinal) || !item.HasOpenBalance)
        {
            return false;
        }

        var target = dispute ? PayableItemStatuses.Disputed : PayableItemStatuses.Blocked;
        if (item.IsHeld)
        {
            if (!PlacedByMatching(item) || string.Equals(item.Status, target, StringComparison.Ordinal))
            {
                return false;
            }

            _ = await holds.ReleaseAsync(item.Id, ChangedReason, cancellationToken).ConfigureAwait(false);
        }

        _ = await holds.HoldAsync(item.Id, dispute, IInvoiceHoldGateway.ReasonPrefix + reason, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<bool> ReleaseCoreAsync(Guid passiveInvoiceId, string reason, CancellationToken cancellationToken)
    {
        var item = await ItemAsync(passiveInvoiceId, cancellationToken).ConfigureAwait(false);
        if (item?.IsHeld != true || !PlacedByMatching(item))
        {
            return false;
        }

        _ = await holds.ReleaseAsync(item.Id, IInvoiceHoldGateway.ReasonPrefix + reason, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
