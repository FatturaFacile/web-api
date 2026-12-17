// <copyright file="PlanningItemNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Maps planned orders and shortages with the code and name of their item.</summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PlanningItemNames(IRepository<ManufacturingItem> items, IMapper mapper)
{
    /// <summary>Describes planned orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records, in the same order.</returns>
    public Task<IReadOnlyList<MrpPlannedOrderDto>> DescribeAsync(IReadOnlyList<ManufacturingMrpPlannedOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return OrdersAsync(orders, cancellationToken);
    }

    /// <summary>Describes shortages.</summary>
    /// <param name="shortages">The shortages.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records, in the same order.</returns>
    public Task<IReadOnlyList<MrpShortageDto>> DescribeAsync(IReadOnlyList<ManufacturingMrpShortage> shortages, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shortages);
        return ShortagesAsync(shortages, cancellationToken);
    }

    private async Task<IReadOnlyList<MrpPlannedOrderDto>> OrdersAsync(IReadOnlyList<ManufacturingMrpPlannedOrder> orders, CancellationToken cancellationToken)
    {
        var names = await NamesAsync(orders.Select(o => o.ItemId), cancellationToken).ConfigureAwait(false);
        return [.. orders.Select(o => mapper.Map<MrpPlannedOrderDto>(o) with { ItemCode = names.GetValueOrDefault(o.ItemId)?.ItemCode, ItemName = names.GetValueOrDefault(o.ItemId)?.Name })];
    }

    private async Task<IReadOnlyList<MrpShortageDto>> ShortagesAsync(IReadOnlyList<ManufacturingMrpShortage> shortages, CancellationToken cancellationToken)
    {
        var names = await NamesAsync(shortages.Select(s => s.ItemId), cancellationToken).ConfigureAwait(false);
        return [.. shortages.Select(s => mapper.Map<MrpShortageDto>(s) with { ItemCode = names.GetValueOrDefault(s.ItemId)?.ItemCode, ItemName = names.GetValueOrDefault(s.ItemId)?.Name })];
    }

    private async Task<Dictionary<Guid, ManufacturingItem>> NamesAsync(IEnumerable<Guid> itemIds, CancellationToken cancellationToken)
    {
        var ids = itemIds.Distinct().ToList();
        return (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
    }
}
