// <copyright file="SupplierDashboardHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The figures of the supplier home.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="rfqs">The requests for quotation of the supplier.</param>
/// <param name="orders">The orders and proposals.</param>
/// <param name="asns">The shipping notices.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="mediator">Reads the compliance matrix.</param>
public sealed class SupplierDashboardHandler(
    SupplierPortalSessions sessions,
    OwnRfqDesk rfqs,
    OrderCollaborationStore orders,
    IRepository<SupplierAsn> asns,
    IRepository<PassiveInvoice> invoices,
    ISender mediator)
    : IRequestHandler<GetSupplierDashboardQuery, SupplierDashboardDto>
{
    /// <inheritdoc/>
    public Task<SupplierDashboardDto> Handle(GetSupplierDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierDashboardDto> HandleCoreAsync(GetSupplierDashboardQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier;
        var supplierId = supplier.Id;
        var contactId = supplier.ContactId ?? supplier.Id;

        var requests = await rfqs.ListAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var proposals = await orders.Proposals.ListAsync(p => p.SupplierId == supplierId && p.Status == OrderCollaborationRules.Pending, cancellationToken).ConfigureAwait(false);
        var sent = await orders.Orders.ListAsync(o => o.SupplierId == supplierId && o.Status == PurchaseOrderStatus.Sent, cancellationToken).ConfigureAwait(false);
        var proposed = proposals.Select(p => p.PurchaseOrderId).ToHashSet();
        var shipping = await asns.ListAsync(a => a.SupplierId == supplierId && (a.Status == SupplierAsnStatuses.Submitted || a.Status == SupplierAsnStatuses.Receiving), cancellationToken).ConfigureAwait(false);
        var matrix = await mediator.Send(new GetOwnComplianceQuery(request.Bearer), cancellationToken).ConfigureAwait(false);
        var received = await invoices.ListAsync(i => i.SupplierId == contactId, cancellationToken).ConfigureAwait(false);

        int Count(string state) => matrix.Count(r => string.Equals(r.State, state, StringComparison.Ordinal));
        return new SupplierDashboardDto(
            requests.Count(r => r.CanQuote),
            sent.Count(o => !proposed.Contains(o.Id)),
            proposals.Count,
            shipping.Count,
            new SupplierComplianceCountersDto(Count("expiring"), Count("expired"), Count("missing"), Count("pending_verification")),
            new SupplierInvoiceCountersDto(
                received.Count,
                received.GroupBy(PortalInvoiceMapping.ProcessingStatus, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
                received.GroupBy(i => i.PaymentStatus, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal)));
    }
}
