// <copyright file="SendSubcontractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Handles <see cref="SendSubcontractCommand"/>.</summary>
/// <param name="store">The production orders.</param>
/// <param name="operations">The operations of the orders.</param>
/// <param name="orderLines">The components of the orders.</param>
/// <param name="items">The items.</param>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="subcontractLines">The subcontract components.</param>
/// <param name="movements">The manufacturing movements.</param>
/// <param name="issuer">The production stock.</param>
/// <param name="stock">The transfers.</param>
/// <param name="ledger">The production ledger.</param>
/// <param name="reader">The view builder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SendSubcontractCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOrderLine> orderLines,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingSubcontractOrder> subcontracts,
    IRepository<ManufacturingSubcontractLine> subcontractLines,
    IRepository<ProductionMaterialMovement> movements,
    ProductionStockIssuer issuer,
    SubcontractStock stock,
    ProductionLedger ledger,
    SubcontractReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SendSubcontractCommand, SubcontractOrderDto>
{
    /// <inheritdoc/>
    public Task<SubcontractOrderDto> Handle(SendSubcontractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (ProductionOrderLine Line, decimal Quantity) Requested(IReadOnlyList<ProductionOrderLine> rows, SubcontractComponentInput wanted) => (
        rows.FirstOrDefault(l => l.Id == wanted.LineId.Value) ?? throw ProductionOrderErrors.ForeignLine(),
        ProductionAmounts.Quantity(wanted.Quantity.Value!.Value));

    private async Task<SubcontractOrderDto> HandleCoreAsync(SendSubcontractCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var operation = await operations.GetByIdAsync(request.ProductionOrderOperationId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (operation is null || operation.ProductionOrderId != order.Id || !operation.IsSubcontracted)
        {
            throw ShopControlErrors.NotSubcontracted();
        }

        var quantity = ProductionAmounts.Quantity(request.Quantity.Value!.Value);
        await CheckQuantityAsync(order, operation, quantity, cancellationToken).ConfigureAwait(false);
        var chosen = await ComponentsAsync(order, operation, quantity, request.Components.Value, cancellationToken).ConfigureAwait(false);
        var route = await RouteAsync(order, request, chosen, cancellationToken).ConfigureAwait(false);
        var subcontract = new ManufacturingSubcontractOrder
        {
            SubcontractNumber = ProductionAmounts.Number("SUB", clock.UtcNow),
            ProductionOrderId = order.Id,
            ProductionOrderOperationId = operation.Id,
            SubcontractorContactId = request.SubcontractorContactId.Value!.Value,
            SourceWarehouseId = route.From.Id,
            SubcontractWarehouseId = route.To.Id,
            Quantity = quantity,
            UnitCost = ProductionAmounts.UnitCost(request.UnitCost.Value ?? operation.SubcontractUnitCost),
            SentAt = clock.UtcNow,
            Notes = request.Notes.Value,
        };
        await subcontracts.AddAsync(subcontract, cancellationToken).ConfigureAwait(false);
        foreach (var (line, componentQuantity) in chosen)
        {
            await SendComponentAsync(order, subcontract, (line, componentQuantity), route, date, cancellationToken).ConfigureAwait(false);
        }

        store.Touch(order);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(subcontract, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckQuantityAsync(ManufacturingProductionOrder order, ProductionOrderOperation operation, decimal quantity, CancellationToken cancellationToken)
    {
        var operationId = operation.Id;
        var pending = (await subcontracts.ListAsync(s => s.ProductionOrderOperationId == operationId, cancellationToken).ConfigureAwait(false))
            .Where(s => s.IsOpen)
            .Sum(s => s.HeldQuantity);
        var open = order.TargetQuantity - operation.CompletedQuantity - operation.ScrappedQuantity - pending;
        if (quantity > open)
        {
            throw ShopControlErrors.SubcontractQuantity(Math.Max(0m, open));
        }
    }

    private async Task<List<(ProductionOrderLine Line, decimal Quantity)>> ComponentsAsync(
        ManufacturingProductionOrder order,
        ProductionOrderOperation operation,
        decimal quantity,
        IReadOnlyList<SubcontractComponentInput>? requested,
        CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var rows = await orderLines.ListAsync(l => l.ProductionOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var chosen = requested?.Count > 0
            ? requested.Select(r => Requested(rows, r))
            : rows.Where(l => l.OperationSequence == operation.Sequence)
                .OrderBy(l => l.Id)
                .Select(l => (Line: l, Quantity: ProductionAmounts.Quantity(Math.Min(l.QuantityPerUnit * quantity, l.OpenQuantity))))
                .Where(c => c.Quantity > 0m);
        return [.. chosen];
    }

    private async Task<(Warehouse From, Warehouse To)> RouteAsync(
        ManufacturingProductionOrder order,
        SendSubcontractCommand request,
        List<(ProductionOrderLine Line, decimal Quantity)> chosen,
        CancellationToken cancellationToken)
    {
        var itemId = chosen.Count > 0 ? chosen[0].Line.ItemId : order.ItemId;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
        var from = await issuer.RequireWarehouseAsync(request.SourceWarehouseId.Value ?? order.WarehouseId, item, cancellationToken).ConfigureAwait(false);
        var to = await issuer.RequireWarehouseAsync(request.SubcontractWarehouseId.Value, item, cancellationToken).ConfigureAwait(false);
        return from.Id == to.Id ? throw ShopControlErrors.SameWarehouse() : (from, to);
    }

    private async Task SendComponentAsync(
        ManufacturingProductionOrder order,
        ManufacturingSubcontractOrder subcontract,
        (ProductionOrderLine Line, decimal Quantity) component,
        (Warehouse From, Warehouse To) route,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var (line, quantity) = component;
        var item = await items.GetByIdAsync(line.ItemId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        await issuer.ReleaseAsync(line.ReservationId, cancellationToken).ConfigureAwait(false);
        line.ReservationId = null;
        line.AllocatedQuantity = 0m;
        orderLines.Update(line);
        var note = $"Sent to subcontractor for {subcontract.SubcontractNumber}";
        var (cost, movementId) = await stock.TransferAsync(stockItem, route, quantity, (order.Id, note), cancellationToken).ConfigureAwait(false);
        await subcontractLines.AddAsync(
            new ManufacturingSubcontractLine { SubcontractOrderId = subcontract.Id, ProductionOrderLineId = line.Id, ItemId = item.Id, QuantitySent = quantity },
            cancellationToken).ConfigureAwait(false);
        await movements.AddAsync(
            new ProductionMaterialMovement
            {
                ProductionOrderId = order.Id,
                ProductionOrderLineId = line.Id,
                MovementType = ProductionMaterialMovement.SubcontractSend,
                ItemId = item.Id,
                WarehouseId = route.To.Id,
                Quantity = quantity,
                UnitCost = ProductionAmounts.UnitCost(cost / quantity),
                TotalCost = cost,
                StockMovementId = movementId,
                PostingDate = date,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
