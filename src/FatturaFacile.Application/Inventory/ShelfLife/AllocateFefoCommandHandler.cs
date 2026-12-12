// <copyright file="AllocateFefoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="AllocateFefoCommand"/> (the legacy "FefoAllocationService::allocate").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock on hand.</param>
/// <param name="engine">The first-expired-first-out engine.</param>
/// <param name="releaser">The release of the holds of a sales order.</param>
/// <param name="hold">The release of the hold of a pick line.</param>
/// <param name="builder">The pick list builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one allocation: the order, the list, the stock, the engine and the pick list writer.")]
public sealed class AllocateFefoCommandHandler(
    IRepository<Warehouse> warehouses,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    FefoAllocationEngine engine,
    SalesOrderStockReleaser releaser,
    PickStockHold hold,
    PickListBuilder builder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AllocateFefoCommand, FefoAllocationDto>
{
    private static readonly string[] ClosedListStatuses = [StockPickList.Completed, StockPickList.Cancelled, StockPickList.Shipped];

    /// <inheritdoc/>
    public Task<FefoAllocationDto> Handle(AllocateFefoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsSalesOrderOrigin(StockPickList list) =>
        list.OriginDocumentId is not null && (string.Equals(list.OriginDocumentType, SalesOrderStockReserver.ReservedForType, StringComparison.Ordinal) || string.Equals(list.OriginDocumentType, "sales_order", StringComparison.Ordinal));

    private async Task<FefoAllocationDto> HandleCoreAsync(AllocateFefoCommand command, CancellationToken cancellationToken)
    {
        var execute = string.Equals(command.Mode.Value, AllocateFefoCommand.Execute, StringComparison.Ordinal);
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var customerId = command.CustomerId.Value;
        SalesOrder? order = null;
        StockPickList? pickList = null;
        IReadOnlyList<(Guid ItemId, decimal Quantity)> requests;
        if (command.SalesOrderId.Value is { } orderId)
        {
            order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SalesOrder), orderId);
            customerId ??= order.ContactId;
            requests = await OrderRequestsAsync(order, cancellationToken).ConfigureAwait(false);
            if (execute)
            {
                _ = await releaser.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
            }
        }
        else if (command.PickListId.Value is { } listId)
        {
            pickList = await lists.GetByIdAsync(listId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), listId);
            if (ClosedListStatuses.Contains(pickList.Status, StringComparer.Ordinal))
            {
                throw InventoryErrors.PickListCannotBePlanned(pickList.Status);
            }

            customerId ??= await ContactOfAsync(pickList, cancellationToken).ConfigureAwait(false);
            requests = await ListRequestsAsync(pickList, cancellationToken).ConfigureAwait(false);
            if (execute)
            {
                await FreePendingAsync(pickList, cancellationToken).ConfigureAwait(false);
            }
        }
        else
        {
            requests = [.. command.Items.Value!.Select(i => (i.StockItemId.Value!.Value, InventoryMath.Quantity(i.Quantity.Value!.Value)))];
        }

        if (execute)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await PlanAsync(command, (warehouse, order, pickList, customerId), requests, execute, cancellationToken).ConfigureAwait(false);
    }

    private async Task<FefoAllocationDto> PlanAsync(AllocateFefoCommand command, (Warehouse Warehouse, SalesOrder? Order, StockPickList? PickList, Guid? CustomerId) scope, IReadOnlyList<(Guid ItemId, decimal Quantity)> requests, bool execute, CancellationToken cancellationToken)
    {
        var results = new List<FefoItemPlanDto>();
        var warnings = new List<FefoWarningDto>();
        var stops = new List<PickStop>();
        foreach (var (itemId, quantity) in requests)
        {
            var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
            var plan = await engine.PlanAsync(item, scope.Warehouse, quantity, (scope.CustomerId, command.SalesChannel.Value), command.ReferenceDate.Value, cancellationToken).ConfigureAwait(false);
            results.Add(new FefoItemPlanDto(item.Id, item.Sku, item.Name, plan.Strategy, plan.Requirement, plan.ReferenceDate, plan.Requested, plan.Allocated, plan.Shortage, plan.Lines, plan.Shortfall));
            if (plan.Shortfall is { } shortfall)
            {
                warnings.Add(new FefoWarningDto(item.Id, shortfall.BlockedByShelfLife ? "stock_fails_shelf_life" : "insufficient_stock", shortfall.Shortage));
            }

            stops.AddRange(plan.Lines.Select(l => new PickStop(item.Id, l.WarehouseBinId, l.LotId, decimal.Parse(l.Quantity, CultureInfo.InvariantCulture))));
        }

        var listId = scope.PickList?.Id;
        if (execute)
        {
            listId = (await WriteAsync(command, scope, stops, warnings, cancellationToken).ConfigureAwait(false)).Id;
        }

        return new FefoAllocationDto(execute ? AllocateFefoCommand.Execute : AllocateFefoCommand.Simulate, scope.Warehouse.Id, scope.Order?.Id, scope.CustomerId, results, warnings, listId);
    }

    private async Task<StockPickList> WriteAsync(AllocateFefoCommand command, (Warehouse Warehouse, SalesOrder? Order, StockPickList? PickList, Guid? CustomerId) scope, List<PickStop> stops, List<FefoWarningDto> warnings, CancellationToken cancellationToken)
    {
        if (stops.Count == 0)
        {
            throw InventoryErrors.NothingToPick(scope.Warehouse.Name);
        }

        foreach (var group in stops.GroupBy(s => (s.WarehouseBinId, s.LotId, s.StockItemId)))
        {
            await HoldAsync(group.Key, group.Sum(s => s.Quantity), cancellationToken).ConfigureAwait(false);
        }

        var shortages = warnings.ConvertAll(w => new Dictionary<string, string>(StringComparer.Ordinal) { ["stock_item_id"] = w.StockItemId.ToString(), ["code"] = w.Code, ["short"] = w.Shortage });
        var origin = scope.Order is { } order ? (SalesOrderStockReserver.ReservedForType, (Guid?)order.Id) : (null, null);
        return await builder.StoreAsync(scope.Warehouse, new PickAllocation(stops, shortages), scope.PickList, command.AssignedPickerUserId.Value, origin, cancellationToken).ConfigureAwait(false);
    }

    private async Task HoldAsync((Guid BinId, Guid? LotId, Guid ItemId) key, decimal quantity, CancellationToken cancellationToken)
    {
        var (binId, lotId, itemId) = key;
        var found = (await quants.ListAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.LotId == lotId, cancellationToken).ConfigureAwait(false)).MinBy(q => q.Id);
        var quant = found is null ? null : await quants.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (quant is null || quant.QuantityAvailable < quantity)
        {
            throw InventoryErrors.PlanStockChanged();
        }

        quant.SetReserved(InventoryMath.Quantity(quant.QuantityReserved + quantity));
        quants.Update(quant);
    }

    private async Task<IReadOnlyList<(Guid ItemId, decimal Quantity)>> OrderRequestsAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var rows = (await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ThenBy(i => i.Id).ToList();
        var productIds = rows.Where(r => r.ProductId is not null).Select(r => r.ProductId!.Value).Distinct().ToArray();
        var stock = (await items.ListAsync(s => s.ProductId != null && productIds.Contains(s.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Id).First());
        var requests = new List<(Guid, decimal)>();
        foreach (var row in rows.Where(r => r.ProductId is not null && stock.ContainsKey(r.ProductId.Value)))
        {
            var open = InventoryMath.Quantity(Math.Max(0m, row.Quantity - row.QuantityDelivered));
            if (open > 0m)
            {
                requests.Add((stock[row.ProductId!.Value].Id, open));
            }
        }

        return requests;
    }

    private async Task<IReadOnlyList<(Guid ItemId, decimal Quantity)>> ListRequestsAsync(StockPickList list, CancellationToken cancellationToken)
    {
        var listId = list.Id;
        var pending = await lines.ListAsync(l => l.StockPickListId == listId && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false);
        return [.. pending.GroupBy(l => l.StockItemId).Select(g => (g.Key, InventoryMath.Quantity(g.Sum(l => l.QuantityToPick))))];
    }

    private async Task<Guid?> ContactOfAsync(StockPickList list, CancellationToken cancellationToken) =>
        IsSalesOrderOrigin(list) ? (await orders.GetByIdAsync(list.OriginDocumentId!.Value, cancellationToken).ConfigureAwait(false))?.ContactId : null;

    private async Task FreePendingAsync(StockPickList list, CancellationToken cancellationToken)
    {
        foreach (var snapshot in (await lines.ListAsync(l => l.StockPickListId == list.Id && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id))
        {
            var line = await lines.GetByIdAsync(snapshot.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickLine), snapshot.Id);
            if (line.StockReservationId is null)
            {
                _ = await hold.FreeAsync(line, cancellationToken).ConfigureAwait(false);
            }

            line.Cancel();
        }
    }
}
