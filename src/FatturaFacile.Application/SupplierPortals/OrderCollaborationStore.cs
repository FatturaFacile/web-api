// <copyright file="OrderCollaborationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The data the order collaboration reads and writes.</summary>
/// <param name="Orders">The purchase orders.</param>
/// <param name="Lines">The order lines.</param>
/// <param name="Proposals">The change proposals.</param>
/// <param name="ProposalLines">The proposal lines.</param>
/// <param name="Shares">The shared files.</param>
/// <param name="Confirmations">The order confirmations.</param>
/// <param name="Suppliers">The suppliers.</param>
public sealed record OrderCollaborationStore(
    IRepository<PurchaseOrder> Orders,
    IRepository<PurchaseOrderLine> Lines,
    IRepository<OrderChangeProposal> Proposals,
    IRepository<OrderChangeProposalLine> ProposalLines,
    IRepository<OrderAttachmentShare> Shares,
    IRepository<PurchaseOrderConfirmation> Confirmations,
    IRepository<Supplier> Suppliers)
{
    /// <summary>The order with an identifier, whoever the supplier is.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order found.</returns>
    /// <exception cref="EntityNotFoundException">No such order is visible to the caller.</exception>
    public async Task<PurchaseOrder> RequireOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await Orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("order");

    /// <summary>The order of a supplier that the supplier is allowed to see; any other identifier is not found.</summary>
    /// <param name="supplierId">The supplier of the session.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order found.</returns>
    /// <exception cref="EntityNotFoundException">No such order is visible to the caller.</exception>
    public async Task<PurchaseOrder> RequireOwnOrderAsync(Guid supplierId, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await RequireOrderAsync(orderId, cancellationToken).ConfigureAwait(false);
        return order.SupplierId == supplierId && OrderCollaborationRules.VisibleOrderStatuses.Contains(order.Status, StringComparer.Ordinal)
            ? order
            : throw SupplierPortalErrors.Missing("order");
    }

    /// <summary>The lines of an order in their order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<PurchaseOrderLine>> LinesOfAsync(Guid orderId, CancellationToken cancellationToken) =>
        [.. (await Lines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber)];

    /// <summary>The lines as the unit of work holds them, with the changes already made to them and not yet saved.</summary>
    /// <param name="lines">The lines, as read before.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines held, in the same order.</returns>
    public Task<IReadOnlyList<PurchaseOrderLine>> TrackedAsync(IReadOnlyList<PurchaseOrderLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return HeldAsync(lines, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderLine>> HeldAsync(IReadOnlyList<PurchaseOrderLine> lines, CancellationToken cancellationToken)
    {
        var tracked = new List<PurchaseOrderLine>(lines.Count);
        foreach (var line in lines)
        {
            tracked.Add(await Lines.GetByIdAsync(line.Id, cancellationToken).ConfigureAwait(false) ?? line);
        }

        return tracked;
    }

    /// <summary>Whether the order has a proposal waiting for the buyer.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when one is open.</returns>
    public Task<bool> HasOpenProposalAsync(Guid orderId, CancellationToken cancellationToken) =>
        Proposals.AnyAsync(p => p.PurchaseOrderId == orderId && p.Status == OrderCollaborationRules.Pending, cancellationToken);
}
