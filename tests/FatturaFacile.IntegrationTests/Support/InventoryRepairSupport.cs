// <copyright file="InventoryRepairSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the stock-at-a-date, reorder rule, replenishment, repair and warranty HTTP tests.
/// </summary>
public static class InventoryRepairSupport
{
    /// <summary>
    /// Records an executed movement of an item between two bins.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="endpoints">The bin the stock left and the bin it entered (either can be <see langword="null"/>).</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="executedAt">When the movement was executed (UTC).</param>
    /// <returns>A task that completes when the movement is stored.</returns>
    public static Task AddMovementAsync(this ApiFactory factory, Guid tenantId, Guid itemId, (Guid? Source, Guid? Destination) endpoints, decimal quantity, DateTime executedAt)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var type = (endpoints.Source, endpoints.Destination) switch
            {
                (not null, not null) => StockMovement.Transfer,
                (not null, null) => StockMovement.Out,
                _ => StockMovement.In,
            };
            var movement = new StockMovement(null, type, quantity);
            movement.AssignTenant(tenantId);

            // Valued at one a unit, as the postings of the stock ledger record both the unit cost and the total
            movement.Document(1m, referenceType: null, referenceId: null, notes: null);
            movement.RecordDoubleEntry(itemId, endpoints.Source, endpoints.Destination, null, "PCE", quantity, "TEST");
            movement.Execute(null, null, null, executedAt);
            _ = ctx.StockMovements.Add(movement);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a serial number of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="serialNumber">The serial number text.</param>
    /// <param name="configure">Changes to the serial number before it is stored.</param>
    /// <returns>The serial number record.</returns>
    public static Task<Guid> AddSerialAsync(this ApiFactory factory, Guid tenantId, Guid itemId, string serialNumber, Action<StockSerialNumber>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = new StockSerialNumber(itemId, serialNumber);
            serial.AssignTenant(tenantId);
            configure?.Invoke(serial);
            _ = ctx.StockSerialNumbers.Add(serial);
            _ = await ctx.SaveChangesAsync();
            return serial.Id;
        });
    }

    /// <summary>
    /// Gets the status of a serial number.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="serialId">The serial number record.</param>
    /// <returns>The status.</returns>
    public static Task<string> SerialStatusAsync(this ApiFactory factory, Guid serialId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockSerialNumbers.IgnoreQueryFilters().FirstAsync(s => s.Id == serialId)).Status);
    }

    /// <summary>
    /// Quarantines a lot.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lotId">The lot.</param>
    /// <returns>A task that completes when the lot is stored.</returns>
    public static Task QuarantineLotAsync(this ApiFactory factory, Guid lotId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().FirstAsync(l => l.Id == lotId);
            lot.SetStatus(isQuarantined: true, StockLot.ComplianceQuarantine);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Gets how many reorder rules exist in the database for an item, including deleted ones.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The number of rows.</returns>
    public static Task<int> ReorderRuleRowsAsync(this ApiFactory factory, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.StockReorderRules.IgnoreQueryFilters().CountAsync(r => r.StockItemId == itemId));
    }

    /// <summary>
    /// Gets the on-hand quantity of an item in a bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The quantity on hand.</returns>
    public static Task<decimal> BinOnHandAsync(this ApiFactory factory, Guid binId, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.WarehouseBinId == binId && q.StockItemId == itemId).ToListAsync()).Sum(q => q.QuantityOnHand));
    }
}
