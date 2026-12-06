// <copyright file="PurchaseOrderBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The related rows of a batch of purchase orders, loaded by <see cref="PurchaseOrderLoader"/>.
/// </summary>
/// <param name="Suppliers">The supplier resources by supplier.</param>
/// <param name="Lines">The line resources by order.</param>
/// <param name="Links">The converted requisition lines by order.</param>
/// <param name="Receipts">The goods receipts by order.</param>
internal sealed record PurchaseOrderBatch(
    IReadOnlyDictionary<Guid, SupplierDto> Suppliers,
    IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseOrderLineDto>> Lines,
    IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseOrderSourceLinkDto>> Links,
    IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseReceiptDto>> Receipts)
{
    /// <summary>
    /// Presents an order of the batch.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <returns>The resource.</returns>
    public PurchaseOrderDto Map(PurchaseOrder order) =>
        PurchaseOrderPresenter.Map(
            order,
            Suppliers.GetValueOrDefault(order.SupplierId),
            Lines.GetValueOrDefault(order.Id, []),
            Links.GetValueOrDefault(order.Id, []),
            Receipts.GetValueOrDefault(order.Id, []));
}
