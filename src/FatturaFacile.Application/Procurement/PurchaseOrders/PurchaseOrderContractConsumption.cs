// <copyright file="PurchaseOrderContractConsumption.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Gives back to a framework agreement what the lines of a purchase order consumed (Laravel
/// "ProcurementService::releaseContractConsumption"): the released quantities of the agreement lines and the consumed
/// amount of the agreement. Used before the lines of an order are replaced and when an order is cancelled.
/// </summary>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="contracts">The agreements.</param>
/// <param name="contractLines">The agreement lines.</param>
public sealed class PurchaseOrderContractConsumption(IRepository<PurchaseOrderLine> lines, IRepository<SupplierContract> contracts, IRepository<SupplierContractLine> contractLines)
{
    /// <summary>
    /// Releases the consumption of the current lines of an order; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the agreement is updated.</returns>
    public Task ReleaseAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ReleaseCoreAsync(order, cancellationToken);
    }

    private async Task ReleaseCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        if (order.SupplierContractId is not { } contractId)
        {
            return;
        }

        var current = await lines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        if (current.Count == 0)
        {
            return;
        }

        var net = 0m;
        foreach (var line in current)
        {
            net += line.LineNetAmount;
            if (line.SupplierContractLineId is { } contractLineId
                && await contractLines.GetByIdAsync(contractLineId, cancellationToken).ConfigureAwait(false) is { } contractLine)
            {
                contractLine.Unrelease(line.QuantityOrdered);
                contractLines.Update(contractLine);
            }
        }

        if (await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false) is { } contract)
        {
            contract.Unconsume(net);
            contracts.Update(contract);
        }
    }
}
