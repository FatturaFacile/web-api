// <copyright file="PickWaveReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Releases the picking waves (the legacy "PickWaveService::release"): one pick list per sales order, built from the open quantities of
/// its stocked lines. The pick list holds the stock (the legacy reservation step is the hold of the list), and what the warehouse
/// cannot cover is listed in the shortages of the wave.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="builder">The pick list builder.</param>
/// <param name="quantities">The open quantities of the orders.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="numbering">The wave numbering and the clock.</param>
public sealed class PickWaveReleaser(
    IRepository<PickWave> waves,
    PickListBuilder builder,
    PickWaveOpenQuantities quantities,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    PickWaveNumbering numbering)
{
    /// <summary>
    /// Releases a wave.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="stagingBinId">The staging bin.</param>
    /// <param name="orders">The sales orders, in the order to pick them.</param>
    /// <param name="picker">The picker, if any, and the active tenant.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave.</returns>
    /// <exception cref="FieldRuleViolationException">The staging bin is not a staging or shipping bin of the warehouse.</exception>
    /// <exception cref="BusinessRuleViolationException">Nothing of the orders can be picked.</exception>
    public Task<PickWave> ReleaseAsync(Warehouse warehouse, Guid stagingBinId, IReadOnlyList<SalesOrder> orders, (Guid? PickerUserId, Guid? TenantId) picker, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(orders);
        return ReleaseCoreAsync(warehouse, stagingBinId, orders, picker, notes, cancellationToken);
    }

    private static List<Dictionary<string, string>> ShortagesOf(StockPickList list, Guid orderId)
    {
        var rows = list.Shortages is { Length: > 0 } json ? JsonSerializer.Deserialize<List<Dictionary<string, string>>>(json) ?? [] : [];
        foreach (var row in rows)
        {
            row["sales_order_id"] = orderId.ToString();
        }

        return rows;
    }

    private async Task<PickWave> ReleaseCoreAsync(Warehouse warehouse, Guid stagingBinId, IReadOnlyList<SalesOrder> orders, (Guid? PickerUserId, Guid? TenantId) picker, string? notes, CancellationToken cancellationToken)
    {
        var place = (await locator.LocateAsync([stagingBinId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(stagingBinId);
        var staging = await bins.GetByIdAsync(stagingBinId, cancellationToken).ConfigureAwait(false);
        if (place is null || place.WarehouseId != warehouse.Id || staging is null || !PickWave.StagingBinTypes.Contains(staging.BinType, StringComparer.Ordinal))
        {
            throw InventoryWaveErrors.BadStagingBin();
        }

        var (number, now) = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var wave = new PickWave(warehouse.Id, number, stagingBinId);
        wave.AssignTenant(picker.TenantId);
        wave.AssignCompany(warehouse.CompanyId);
        wave.Release(picker.PickerUserId, notes, now);
        await waves.AddAsync(wave, cancellationToken).ConfigureAwait(false);

        var shortages = new List<Dictionary<string, string>>();
        var built = 0;
        foreach (var order in orders.OrderBy(o => o.Id))
        {
            var requests = await quantities.RequestsAsync(order.Id, cancellationToken).ConfigureAwait(false);
            if (requests.Count == 0)
            {
                continue;
            }

            try
            {
                var list = await builder.BuildAsync(warehouse, requests, picker.PickerUserId, (SalesOrderStockReserver.ReservedForType, order.Id), cancellationToken).ConfigureAwait(false);
                list.AssignWave(wave.Id);
                shortages.AddRange(ShortagesOf(list, order.Id));
                built++;
            }
            catch (BusinessRuleViolationException)
            {
                shortages.AddRange(requests.Select(r => new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["sales_order_id"] = order.Id.ToString(),
                    ["stock_item_id"] = r.StockItemId.ToString(),
                    ["short"] = r.Quantity.ToString("0.0000", CultureInfo.InvariantCulture),
                }));
            }
        }

        if (built == 0)
        {
            throw InventoryWaveErrors.NothingToPickForOrders(warehouse.Name);
        }

        wave.SetShortages(shortages.Count == 0 ? null : JsonSerializer.Serialize(shortages));
        return wave;
    }
}
