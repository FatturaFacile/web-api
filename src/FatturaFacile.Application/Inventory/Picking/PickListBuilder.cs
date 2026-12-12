// <copyright file="PickListBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Builds a pick list (the legacy "GeneratePickListAction"): the requests take their stock in the picking strategy order and hold it,
/// then the stops are put in walking order. What the warehouse cannot cover is listed in the shortages. Phantom kits and reservations
/// are not ported, so every request is a plain item quantity.
/// </summary>
/// <param name="allocator">The stock allocation of the requests.</param>
/// <param name="sequencer">The walking order of the stops.</param>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="clock">The clock.</param>
public sealed class PickListBuilder(
    PickStopAllocator allocator,
    PickStopSequencer sequencer,
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IDocumentSequence sequence,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Builds and stores a pick list.
    /// </summary>
    /// <param name="warehouse">The warehouse to pick from.</param>
    /// <param name="requests">The requests.</param>
    /// <param name="pickerUserId">The picker, if any.</param>
    /// <param name="origin">The document the list is for: its type and its id, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list and its stops, in walking order.</returns>
    /// <exception cref="BusinessRuleViolationException">Nothing at all can be picked.</exception>
    public Task<StockPickList> BuildAsync(
        Warehouse warehouse,
        IReadOnlyList<(Guid StockItemId, decimal Quantity, Guid? LotId)> requests,
        Guid? pickerUserId,
        (string? Type, Guid? Id) origin,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(requests);
        return BuildCoreAsync(warehouse, requests, pickerUserId, origin, cancellationToken);
    }

    /// <summary>
    /// Stores the stops of an allocation that already holds the stock: on a new pick list, or after the stops of an existing one.
    /// </summary>
    /// <param name="warehouse">The warehouse to pick from.</param>
    /// <param name="allocation">The stops and the shortages.</param>
    /// <param name="existing">The list to add the stops to, or <see langword="null"/> to open a new one.</param>
    /// <param name="pickerUserId">The picker, if any, of a new list.</param>
    /// <param name="origin">The document a new list is for: its type and its id, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    /// <exception cref="BusinessRuleViolationException">There is no stop at all.</exception>
    public Task<StockPickList> StoreAsync(Warehouse warehouse, PickAllocation allocation, StockPickList? existing, Guid? pickerUserId, (string? Type, Guid? Id) origin, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(allocation);
        return StoreCoreAsync(warehouse, allocation, existing, pickerUserId, origin, cancellationToken);
    }

    private async Task<StockPickList> BuildCoreAsync(
        Warehouse warehouse,
        IReadOnlyList<(Guid StockItemId, decimal Quantity, Guid? LotId)> requests,
        Guid? pickerUserId,
        (string? Type, Guid? Id) origin,
        CancellationToken cancellationToken)
    {
        var allocation = await allocator.AllocateAsync(warehouse, requests, cancellationToken).ConfigureAwait(false);
        return await StoreCoreAsync(warehouse, allocation, existing: null, pickerUserId, origin, cancellationToken).ConfigureAwait(false);
    }

    private async Task<StockPickList> StoreCoreAsync(
        Warehouse warehouse,
        PickAllocation allocation,
        StockPickList? existing,
        Guid? pickerUserId,
        (string? Type, Guid? Id) origin,
        CancellationToken cancellationToken)
    {
        if (allocation.Stops.Count == 0)
        {
            throw InventoryErrors.NothingToPick(warehouse.Name);
        }

        var list = existing ?? await OpenListAsync(warehouse, allocation, pickerUserId, origin, cancellationToken).ConfigureAwait(false);
        var listId = list.Id;
        var position = existing is null ? 0 : (await lines.ListAsync(l => l.StockPickListId == listId, cancellationToken).ConfigureAwait(false)).Select(l => l.SequenceNumber).DefaultIfEmpty(0).Max();
        foreach (var stop in await sequencer.SequenceAsync(allocation.Stops, cancellationToken).ConfigureAwait(false))
        {
            position++;
            await lines.AddAsync(new StockPickLine(list.Id, stop.StockItemId, stop.WarehouseBinId, stop.LotId, InventoryMath.Quantity(stop.Quantity), position), cancellationToken).ConfigureAwait(false);
        }

        return list;
    }

    private async Task<StockPickList> OpenListAsync(Warehouse warehouse, PickAllocation allocation, Guid? pickerUserId, (string? Type, Guid? Id) origin, CancellationToken cancellationToken)
    {
        var number = (await sequence.NextAsync(DocumentTypes.InventoryPickList, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false)).Number;
        var list = new StockPickList(warehouse.Id, number);
        list.AssignCompany(warehouse.CompanyId);
        list.Generate(pickerUserId, origin.Type, origin.Id, allocation.Shortages.Count == 0 ? null : JsonSerializer.Serialize(allocation.Shortages));
        await lists.AddAsync(list, cancellationToken).ConfigureAwait(false);
        return list;
    }
}
