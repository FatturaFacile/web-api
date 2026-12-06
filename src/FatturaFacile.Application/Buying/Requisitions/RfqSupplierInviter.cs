// <copyright file="RfqSupplierInviter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Chooses and invites the suppliers of a draft RFQ (Laravel "CreateRfqHandler" and "Mod045Mod046ConversionAdapter"): the
/// suppliers named by the request, else the first active supplier by name; each must be allowed to receive orders.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="invitations">The supplier invitations.</param>
/// <param name="eligibility">The supplier eligibility check.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqSupplierInviter(
    IRepository<Supplier> suppliers,
    IRepository<RfqInvitation> invitations,
    SupplierOrderEligibility eligibility,
    ITenantProvider tenants)
{
    /// <summary>
    /// Resolves the suppliers to invite and checks that each can receive orders.
    /// </summary>
    /// <param name="requested">The supplier identifiers of the request (empty to take the first active supplier).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suppliers to invite.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A supplier is unknown or not eligible, or none is available (422).</exception>
    public Task<IReadOnlyList<Supplier>> ResolveAsync(IReadOnlyList<Guid> requested, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requested);
        return ResolveCoreAsync(requested, cancellationToken);
    }

    /// <summary>
    /// Adds the invitations of an RFQ (not saved).
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="invited">The suppliers to invite.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the invitations are added.</returns>
    public Task InviteAsync(Rfq rfq, IReadOnlyList<Supplier> invited, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(invited);
        return InviteCoreAsync(rfq, invited, cancellationToken);
    }

    private async Task<IReadOnlyList<Supplier>> ResolveCoreAsync(IReadOnlyList<Guid> requested, CancellationToken cancellationToken)
    {
        var ids = requested.Distinct().ToList();
        var invited = new List<Supplier>();
        if (ids.Count == 0)
        {
            var active = await suppliers.ListAsync(s => s.Status == SupplierStatuses.Active && !s.IsLocked, cancellationToken).ConfigureAwait(false);
            invited.Add(active.OrderBy(s => s.CompanyName, StringComparer.Ordinal).FirstOrDefault()
                ?? throw ProcurementErrors.RuleViolation("supplier_ids", "At least one active supplier is required to create a draft RFQ."));
        }

        for (var index = 0; index < ids.Count; index++)
        {
            invited.Add(await suppliers.GetByIdAsync(ids[index], cancellationToken).ConfigureAwait(false)
                ?? throw ProcurementErrors.RuleViolation("supplier_ids." + index.ToString(CultureInfo.InvariantCulture), "The selected supplier id is invalid."));
        }

        foreach (var supplier in invited)
        {
            await eligibility.RequireAsync(supplier, cancellationToken).ConfigureAwait(false);
        }

        return invited;
    }

    private async Task InviteCoreAsync(Rfq rfq, IReadOnlyList<Supplier> invited, CancellationToken cancellationToken)
    {
        foreach (var supplier in invited)
        {
            var invitation = new RfqInvitation(rfq.Id, supplier.Id);
            invitation.AssignTenant(tenants.TenantId);
            await invitations.AddAsync(invitation, cancellationToken).ConfigureAwait(false);
        }
    }
}
