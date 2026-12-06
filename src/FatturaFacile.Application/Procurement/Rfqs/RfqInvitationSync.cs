// <copyright file="RfqInvitationSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Aligns the invitations of a draft RFQ with a new list of suppliers (the supplier loop of the Laravel "UpdateRfqHandler"):
/// the invitations of the suppliers that left are removed, the new suppliers are checked and invited.
/// </summary>
/// <param name="invitations">The invitation repository.</param>
/// <param name="inviter">The supplier inviter.</param>
public sealed class RfqInvitationSync(IRepository<RfqInvitation> invitations, RfqSupplierInviter inviter)
{
    /// <summary>
    /// Aligns the invitations.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="supplierIds">The suppliers that must be invited.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invitations are aligned.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The list is empty, or a new supplier is unknown or cannot receive orders.</exception>
    public Task SyncAsync(Rfq rfq, IReadOnlyList<Guid> supplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(supplierIds);
        return SyncCoreAsync(rfq, supplierIds, cancellationToken);
    }

    private async Task SyncCoreAsync(Rfq rfq, IReadOnlyList<Guid> supplierIds, CancellationToken cancellationToken)
    {
        if (supplierIds.Count == 0)
        {
            throw ProcurementErrors.RuleViolation("supplier_ids", "At least one qualified supplier must be selected.");
        }

        var desired = supplierIds.Distinct().ToList();
        var existing = await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        foreach (var invitation in existing.Where(i => !desired.Contains(i.SupplierId)))
        {
            invitations.Remove(invitation);
        }

        var known = existing.Select(i => i.SupplierId).ToHashSet();
        var added = desired.Where(id => !known.Contains(id)).ToList();
        if (added.Count == 0)
        {
            return;
        }

        var suppliers = await inviter.ResolveAsync(added, cancellationToken).ConfigureAwait(false);
        await inviter.InviteAsync(rfq, suppliers, cancellationToken).ConfigureAwait(false);
    }
}
