// <copyright file="MaintenanceTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds the assets of the maintenance tests and posts their bodies.</summary>
public static class MaintenanceTestSupport
{
    /// <summary>The routes of the asset management module.</summary>
    public const string Root = "/api/v1/eam";

    /// <summary>The maintenance routes.</summary>
    public const string Maintenance = Root + "/maintenance";

    /// <summary>Seeds a capitalized asset with its category.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="number">The asset number, unique in the company.</param>
    /// <param name="status">The status.</param>
    /// <returns>The asset.</returns>
    public static Task<Guid> AddAssetAsync(this ApiFactory factory, Guid tenantId, string number, string status = AssetStatuses.InService)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var category = new AssetCategory { Code = "CAT-" + number, Name = "Machines " + number };
            category.AssignTenant(tenantId);
            _ = ctx.Set<AssetCategory>().Add(category);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var asset = new ManagedAsset
            {
                CategoryId = category.Id,
                AssetNumber = number,
                Name = "Asset " + number,
                Status = status,
                Currency = "CHF",
                AcquisitionDate = today,
                CapitalizationDate = today,
                InServiceDate = today,
                DepreciationStartDate = today,
                AcquisitionCost = 1000m,
                CapitalizedCost = 1000m,
                CarryingAmount = 1000m,
                DepreciableBase = 1000m,
                WarrantyExpiryDate = today.AddDays(10),
                WarrantyProvider = "Maker",
            };
            asset.AssignTenant(tenantId);
            _ = ctx.Set<ManagedAsset>().Add(asset);
            _ = await ctx.SaveChangesAsync();
            return asset.Id;
        });
    }

    /// <summary>Seeds a warehouse with one bin that holds a product.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity in the bin.</param>
    /// <returns>The warehouse.</returns>
    public static Task<Guid> AddStockAsync(this ApiFactory factory, Guid tenantId, Guid productId, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse("EAM-" + suffix, "Spare parts");
            warehouse.AssignTenant(tenantId);
            var zone = new WarehouseZone(warehouse.Id, "Z1", "Zone");
            zone.AssignTenant(tenantId);
            var aisle = new WarehouseAisle(zone.Id, "A1");
            aisle.AssignTenant(tenantId);
            var rack = new WarehouseRack(aisle.Id, "R1");
            rack.AssignTenant(tenantId);
            var bin = new WarehouseBin(rack.Id, "B1", "EAM-BIN-" + suffix);
            bin.AssignTenant(tenantId);
            var category = new StockItemCategory("EAM-" + suffix, "Spare parts");
            category.AssignTenant(tenantId);
            var item = new StockItem(category.Id, "EAM-ITEM-" + suffix, "Seal");
            item.AssignTenant(tenantId);
            item.Link(companyId: null, productId);
            var quant = new StockQuant(bin.Id, item.Id, lotId: null);
            quant.AssignTenant(tenantId);
            quant.Add(quantity);
            _ = ctx.Set<Warehouse>().Add(warehouse);
            _ = ctx.Set<WarehouseZone>().Add(zone);
            _ = ctx.Set<WarehouseAisle>().Add(aisle);
            _ = ctx.Set<WarehouseRack>().Add(rack);
            _ = ctx.Set<WarehouseBin>().Add(bin);
            _ = ctx.Set<StockItemCategory>().Add(category);
            _ = ctx.Set<StockItem>().Add(item);
            _ = ctx.Set<StockQuant>().Add(quant);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }

    /// <summary>Posts a body and returns the "data" of the expected answer.</summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> SendForDataAsync(this HttpClient client, string path, object body, HttpStatusCode expected)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendForDataCoreAsync(client, path, body, expected);
    }

    private static async Task<JsonElement> SendForDataCoreAsync(HttpClient client, string path, object body, HttpStatusCode expected)
    {
        using var response = await client.PostAtAsync(path, body);
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
