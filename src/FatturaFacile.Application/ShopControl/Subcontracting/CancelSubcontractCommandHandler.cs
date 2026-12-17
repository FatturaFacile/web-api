// <copyright file="CancelSubcontractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Brings the components back to the source warehouse and cancels the order.</summary>
/// <param name="store">The production orders.</param>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="subcontractLines">The subcontract components.</param>
/// <param name="items">The items.</param>
/// <param name="movements">The manufacturing movements.</param>
/// <param name="issuer">The production stock.</param>
/// <param name="stock">The transfers.</param>
/// <param name="reader">The view builder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CancelSubcontractCommandHandler(
    ProductionOrderStore store,
    IRepository<ManufacturingSubcontractOrder> subcontracts,
    IRepository<ManufacturingSubcontractLine> subcontractLines,
    IRepository<ManufacturingItem> items,
    IRepository<ProductionMaterialMovement> movements,
    ProductionStockIssuer issuer,
    SubcontractStock stock,
    SubcontractReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelSubcontractCommand, SubcontractOrderDto>
{
    /// <inheritdoc/>
    public Task<SubcontractOrderDto> Handle(CancelSubcontractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubcontractOrderDto> HandleCoreAsync(CancelSubcontractCommand request, CancellationToken cancellationToken)
    {
        var subcontract = await subcontracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopControlErrors.SubcontractNotFound();
        if (!string.Equals(subcontract.Status, ManufacturingSubcontractStatuses.Sent, StringComparison.Ordinal))
        {
            throw ShopControlErrors.SubcontractStatus(subcontract.SubcontractNumber, subcontract.Status);
        }

        var order = await store.RequireAsync(subcontract.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        var id = subcontract.Id;
        foreach (var row in await subcontractLines.ListAsync(l => l.SubcontractOrderId == id, cancellationToken).ConfigureAwait(false))
        {
            await ReturnAsync(order, subcontract, row, cancellationToken).ConfigureAwait(false);
        }

        subcontract.Status = ManufacturingSubcontractStatuses.Cancelled;
        subcontracts.Update(subcontract);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(subcontract, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReturnAsync(ManufacturingProductionOrder order, ManufacturingSubcontractOrder subcontract, ManufacturingSubcontractLine row, CancellationToken cancellationToken)
    {
        var quantity = row.QuantityHeld;
        if (quantity <= 0m)
        {
            return;
        }

        var item = await items.GetByIdAsync(row.ItemId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        var from = await issuer.RequireWarehouseAsync(subcontract.SubcontractWarehouseId, item, cancellationToken).ConfigureAwait(false);
        var to = await issuer.RequireWarehouseAsync(subcontract.SourceWarehouseId, item, cancellationToken).ConfigureAwait(false);
        var note = $"Returned from subcontractor for {subcontract.SubcontractNumber}";
        var (cost, movementId) = await stock.TransferAsync(stockItem, (from, to), quantity, (order.Id, note), cancellationToken).ConfigureAwait(false);
        row.QuantityReturned += quantity;
        subcontractLines.Update(row);
        await movements.AddAsync(
            new ProductionMaterialMovement
            {
                ProductionOrderId = order.Id,
                ProductionOrderLineId = row.ProductionOrderLineId,
                MovementType = ProductionMaterialMovement.SubcontractReturn,
                ItemId = item.Id,
                WarehouseId = to.Id,
                Quantity = quantity,
                UnitCost = ProductionAmounts.UnitCost(cost / quantity),
                TotalCost = cost,
                StockMovementId = movementId,
                PostingDate = DateOnly.FromDateTime(clock.UtcNow),
            },
            cancellationToken).ConfigureAwait(false);
    }
}
