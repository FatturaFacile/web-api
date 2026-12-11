// <copyright file="CreateInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="CreateInventoryCountCommand"/> (the legacy "InventoryCountService::createSession"): numbers the session from the
/// gapless "CNT-" series, snapshots the system quantity and unit cost of every quant it covers (the stock now, or at a past moment
/// for a retroactive count) and records the opening in the audit trail.
/// </summary>
/// <param name="sessions">The count sessions.</param>
/// <param name="lines">The count lines.</param>
/// <param name="events">The audit trail.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="items">The stock items.</param>
/// <param name="policies">The counting policies.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="balances">The stock balances.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="access">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateInventoryCountCommandHandler(
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryCountLine> lines,
    IRepository<InventoryCountEvent> events,
    IRepository<Warehouse> warehouses,
    IRepository<StockQuant> quants,
    IRepository<StockItem> items,
    IRepository<InventoryCountPolicy> policies,
    BinLocator locator,
    StockBalanceReader balances,
    IDocumentSequence sequence,
    InventoryManagerAccess access,
    IDateTimeProvider clock)
    : IRequestHandler<CreateInventoryCountCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(CreateInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal UnitCost(StockItem? item) => item is null ? 0m : CostOf(item);

    private static decimal CostOf(StockItem item) => item.CurrentMovingAverageCost > 0m ? item.CurrentMovingAverageCost : item.StandardCost;

    private static string ScopeOf(HashSet<Guid> binIds, Guid? zoneId) =>
        binIds.Count > 0 ? InventoryCountSession.ScopeBins : ZoneScope(zoneId);

    private static string ZoneScope(Guid? zoneId) => zoneId is null ? InventoryCountSession.ScopeWarehouse : InventoryCountSession.ScopeZone;

    private static bool IsCovered(StockQuant quant, HashSet<Guid> binIds, Guid? zoneId, IReadOnlyDictionary<Guid, BinLocation> places)
    {
        var inBins = binIds.Count == 0 || binIds.Contains(quant.WarehouseBinId);
        var inZone = zoneId is null || (places.TryGetValue(quant.WarehouseBinId, out var place) && place.ZoneId == zoneId);
        return inBins && inZone;
    }

    private async Task<List<StockQuant>> CoveredQuantsAsync(Guid warehouseId, Guid? zoneId, HashSet<Guid> binIds, HashSet<Guid>? stockItemIds, CancellationToken cancellationToken)
    {
        var warehouseBins = (await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToHashSet();
        var places = await locator.LocateAsync([.. warehouseBins], cancellationToken).ConfigureAwait(false);
        var found = await quants.ListAsync(q => warehouseBins.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .Where(q => IsCovered(q, binIds, zoneId, places) && (stockItemIds?.Contains(q.StockItemId) ?? true))
                .OrderBy(q => q.Id),
        ];
    }

    private async Task<InventoryCountSession> OpenSessionAsync(CreateInventoryCountCommand command, Warehouse warehouse, InventoryCountPolicy policy, string scope, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var effectiveAt = command.EffectiveAt.Value;
        var number = (await sequence.NextAsync(DocumentTypes.InventoryCount, now.Year, cancellationToken).ConfigureAwait(false)).Number;
        var session = new InventoryCountSession(warehouse.Id, number, command.CountType.Value!, DateOnly.FromDateTime(command.ScheduledDate.Value!.Value));
        session.AssignCompany(warehouse.CompanyId);
        session.Open(command.WarehouseZoneId.Value, command.Notes.Value, effectiveAt, effectiveAt ?? now, command.IsBlind.Value ?? policy.BlindByDefault, command.AssignedTo.Value);
        session.FromPlan(command.CycleCountPlanId.Value);
        if (command.FreezesStock.Value ?? false)
        {
            session.Freeze(scope, now);
        }
        else
        {
            session.SetScope(scope);
        }

        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        return session;
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(CreateInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var policy = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new InventoryCountPolicy();
        var zoneId = command.WarehouseZoneId.Value;
        var binIds = (command.BinIds.Value ?? []).Select(b => Guid.ParseExact(b, "D")).ToHashSet();
        var session = await OpenSessionAsync(command, warehouse, policy, ScopeOf(binIds, zoneId), cancellationToken).ConfigureAwait(false);

        var itemFilter = command.StockItemIds.Value is { } wanted ? wanted.ToHashSet() : null;
        var covered = await CoveredQuantsAsync(warehouseId, zoneId, binIds, itemFilter, cancellationToken).ConfigureAwait(false);
        var effectiveAt = command.EffectiveAt.Value;
        var atMoment = effectiveAt is null
            ? null
            : (await balances.ReadAsync(effectiveAt, cancellationToken).ConfigureAwait(false)).ToDictionary(b => (b.BinId, b.StockItemId, b.LotId), b => b.Quantity);
        var itemIds = covered.Select(q => q.StockItemId).Distinct().ToArray();
        var itemRows = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var created = new List<InventoryCountLine>(covered.Count);
        foreach (var quant in covered)
        {
            var systemQuantity = InventoryMath.Quantity(atMoment is null ? quant.QuantityOnHand : atMoment.GetValueOrDefault((quant.WarehouseBinId, quant.StockItemId, quant.LotId)));
            var unitCost = UnitCost(itemRows.GetValueOrDefault(quant.StockItemId));
            var line = new InventoryCountLine(session.Id, quant.WarehouseBinId, quant.StockItemId, quant.LotId, systemQuantity, unitCost);
            line.SetSystemValue(InventoryMath.ValueOf(systemQuantity, unitCost));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            created.Add(line);
        }

        var opened = new InventoryCountEvent(session.Id, InventoryCountEvent.SessionOpened, access.UserId);
        opened.Detail(
            lineId: null,
            JsonSerializer.Serialize(new Dictionary<string, bool>(StringComparer.Ordinal) { ["freezes_stock"] = session.FreezesStock, ["is_blind"] = session.IsBlind }));
        await events.AddAsync(opened, cancellationToken).ConfigureAwait(false);

        return InventoryCountSessionDto.From(session, warehouse, created, policy.RevealFirstCountOnRecount);
    }
}
