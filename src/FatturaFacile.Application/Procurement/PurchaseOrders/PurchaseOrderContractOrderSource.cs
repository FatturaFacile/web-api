// <copyright file="PurchaseOrderContractOrderSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Reads the lines of the purchase orders placed on a framework agreement, except the cancelled orders: the figures the
/// live balance of the agreement is computed from.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The lines of the purchase orders.</param>
public sealed class PurchaseOrderContractOrderSource(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderLine> lines) : IContractOrderSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractOrderLine>> ListAsync(Guid supplierContractId, CancellationToken cancellationToken) =>
        ListCoreAsync(supplierContractId, cancellationToken);

    private async Task<IReadOnlyList<ContractOrderLine>> ListCoreAsync(Guid supplierContractId, CancellationToken cancellationToken)
    {
        var active = await orders.ListAsync(o => o.SupplierContractId == supplierContractId && o.Status != PurchaseOrderStatus.Cancelled, cancellationToken).ConfigureAwait(false);
        if (active.Count == 0)
        {
            return [];
        }

        var ids = active.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderBy(l => l.PurchaseOrderId)
                .ThenBy(l => l.LineNumber)
                .Select(l => new ContractOrderLine(l.SupplierContractLineId, l.UnitPrice, l.QuantityOrdered, l.QuantityCancelled, l.QuantityReceived, l.QuantityReturned, l.QuantityInvoiced)),
        ];
    }
}
