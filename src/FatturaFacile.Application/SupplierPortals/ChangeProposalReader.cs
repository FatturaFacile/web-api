// <copyright file="ChangeProposalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Turns change proposals into what the screens show.</summary>
/// <param name="store">The data.</param>
public sealed class ChangeProposalReader(OrderCollaborationStore store)
{
    /// <summary>Reads proposals with their order, supplier and lines.</summary>
    /// <param name="proposals">The proposals.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposals, in the same order.</returns>
    public Task<IReadOnlyList<ChangeProposalDto>> ReadAsync(IReadOnlyList<OrderChangeProposal> proposals, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposals);
        return LoadAsync(proposals, cancellationToken);
    }

    /// <summary>Reads one proposal.</summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view of the proposal.</returns>
    public async Task<ChangeProposalDto> ReadOneAsync(OrderChangeProposal proposal, CancellationToken cancellationToken) =>
        (await ReadAsync([proposal], cancellationToken).ConfigureAwait(false))[0];

    private static ChangeProposalDto ToDto(OrderChangeProposal p, PurchaseOrder? order, Supplier? supplier, IEnumerable<OrderChangeProposalLine> lines) => new()
    {
        Id = p.Id,
        Status = p.Status,
        PurchaseOrder = order is null ? null : new ProposalOrderDto(order.Id, order.OrderNumber, order.Status, order.Currency),
        PurchaseOrderId = p.PurchaseOrderId,
        SupplierId = p.SupplierId,
        SupplierName = supplier?.CompanyName,
        HeaderNote = p.HeaderNote,
        SubmittedAt = p.SubmittedAt,
        OriginalTotalNet = ProcurementDecimal.Text(p.OriginalTotalNet, 2),
        ProposedTotalNet = ProcurementDecimal.Text(p.ProposedTotalNet, 2),
        TotalVariancePercent = OrderCollaborationRules.Percent(p.OriginalTotalNet, p.ProposedTotalNet),
        DecidedBy = p.DecidedBy,
        DecidedAt = p.DecidedAt,
        DecisionReason = p.DecisionReason,
        WithdrawnAt = p.WithdrawnAt,
        ConfirmationId = p.ConfirmationId,
        CanWithdraw = string.Equals(p.Status, OrderCollaborationRules.Pending, StringComparison.Ordinal),
        Lines = [.. lines.OrderBy(l => l.LineNumber).Select(ToLine)],
        CreatedAt = p.CreatedAt,
    };

    private static ChangeProposalLineDto ToLine(OrderChangeProposalLine l) => new(
        l.Id,
        l.PurchaseOrderLineId,
        l.LineNumber,
        l.Description,
        l.Uom,
        new ProposalValuesDto(ProcurementDecimal.Text(l.OriginalQuantity, 4), ProcurementDecimal.Text(l.OriginalUnitPrice, 4), l.OriginalDeliveryDate),
        new ProposalValuesDto(ProcurementDecimal.Text(l.ProposedQuantity, 4), ProcurementDecimal.Text(l.ProposedUnitPrice, 4), l.ProposedDeliveryDate),
        new ProposalVarianceDto(
            l.ProposedQuantity is { } quantity ? OrderCollaborationRules.Percent(l.OriginalQuantity, quantity) : null,
            l.ProposedUnitPrice is { } price ? OrderCollaborationRules.Percent(l.OriginalUnitPrice, price) : null,
            OrderCollaborationRules.Days(l.OriginalDeliveryDate, l.ProposedDeliveryDate)),
        l.Note);

    private async Task<IReadOnlyList<ChangeProposalDto>> LoadAsync(IReadOnlyList<OrderChangeProposal> proposals, CancellationToken cancellationToken)
    {
        var ids = proposals.Select(p => p.Id).ToList();
        var orderIds = proposals.Select(p => p.PurchaseOrderId).Distinct().ToList();
        var supplierIds = proposals.Select(p => p.SupplierId).Distinct().ToList();
        var lines = await store.ProposalLines.ListAsync(l => ids.Contains(l.ProposalId), cancellationToken).ConfigureAwait(false);
        var orders = (await store.Orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var suppliers = (await store.Suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        return
        [
            .. proposals.Select(p => ToDto(p, orders.GetValueOrDefault(p.PurchaseOrderId), suppliers.GetValueOrDefault(p.SupplierId), lines.Where(l => l.ProposalId == p.Id))),
        ];
    }
}
