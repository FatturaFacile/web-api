// <copyright file="ProductionOrderReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Describes production orders.</summary>
/// <param name="items">The items.</param>
/// <param name="lines">The lines.</param>
/// <param name="operations">The operations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ProductionOrderReader(
    IRepository<ManufacturingItem> items,
    IRepository<ProductionOrderLine> lines,
    IRepository<ProductionOrderOperation> operations,
    IMapper mapper)
{
    /// <summary>Describes orders with their item, without lines and operations.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The descriptions, in the same order.</returns>
    public Task<IReadOnlyList<ProductionOrderDto>> DescribeAsync(IReadOnlyList<ManufacturingProductionOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return DescribeCoreAsync(orders, cancellationToken);
    }

    /// <summary>Describes one order with its lines and operations.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<ProductionOrderDto> DescribeAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return DescribeCoreAsync(order, cancellationToken);
    }

    private async Task<IReadOnlyList<ProductionOrderDto>> DescribeCoreAsync(IReadOnlyList<ManufacturingProductionOrder> orders, CancellationToken cancellationToken)
    {
        var ids = orders.Select(o => o.ItemId).Distinct().ToList();
        var byId = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return [.. orders.Select(o => mapper.Map<ProductionOrderDto>(o) with { ItemCode = byId.GetValueOrDefault(o.ItemId)?.ItemCode, ItemName = byId.GetValueOrDefault(o.ItemId)?.Name })];
    }

    private async Task<ProductionOrderDto> DescribeCoreAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var described = (await DescribeAsync([order], cancellationToken).ConfigureAwait(false))[0];
        var components = await lines.ListAsync(l => l.ProductionOrderId == id, cancellationToken).ConfigureAwait(false);
        var steps = await operations.ListAsync(o => o.ProductionOrderId == id, cancellationToken).ConfigureAwait(false);
        return described with
        {
            Lines = [.. components.OrderBy(l => l.Id).Select(mapper.Map<ProductionOrderLineDto>)],
            Operations = [.. steps.OrderBy(o => o.Sequence).Select(mapper.Map<ProductionOrderOperationDto>)],
        };
    }
}
