// <copyright file="GoodsReceivingFlowSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the goods receiving workflow tests: a second buyer, receipts created and posted over HTTP, and stock read back
/// from the database.
/// </summary>
public static class GoodsReceivingFlowSupport
{
    /// <summary>
    /// Adds an administrator (a buyer) who did not create the receipts of the world.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <returns>The e-mail of the buyer.</returns>
    public static async Task<string> AddBuyerAsync(this ApiFactory factory, GoodsReceivingWorld world)
    {
        var email = $"buyer-{Guid.NewGuid():N}@api.test";
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Admin);
            return user.Id;
        });
        return email;
    }

    /// <summary>
    /// Creates a draft receipt over HTTP.
    /// </summary>
    /// <param name="client">The caller.</param>
    /// <param name="world">The world.</param>
    /// <param name="order">The order.</param>
    /// <param name="lines">The lines of the body.</param>
    /// <returns>The created receipt.</returns>
    public static async Task<JsonElement> DraftAsync(this HttpClient client, GoodsReceivingWorld world, Guid order, params object[] lines)
    {
        using var response = await client.PostAsJsonAsync(Root, ReceiptBody(world, order, lines));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    /// <summary>
    /// Sends a request and reads the answer.
    /// </summary>
    /// <param name="client">The caller.</param>
    /// <param name="method">The method.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The JSON body, if any.</param>
    /// <returns>The answer.</returns>
    public static async Task<GoodsReceivingReply> CallAsync(this HttpClient client, HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            return new GoodsReceivingReply(response.StatusCode, CodeOf(await response.Content.ReadAsStringAsync()), default);
        }

        var isJson = string.Equals(response.Content.Headers.ContentType?.MediaType, "application/json", StringComparison.Ordinal);
        return new GoodsReceivingReply(response.StatusCode, "ok", isJson ? (await response.ReadJsonAsync()).GetProperty("data") : default);
    }

    /// <summary>
    /// Posts a receipt over HTTP.
    /// </summary>
    /// <param name="client">The caller.</param>
    /// <param name="id">The receipt.</param>
    /// <returns>The receipt after the posting.</returns>
    public static async Task<JsonElement> PostReceiptAsync(this HttpClient client, string id)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/{id}/post", new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    /// <summary>
    /// Adds a bin in a new zone of a warehouse.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="zoneType">The type of the zone.</param>
    /// <returns>The bin.</returns>
    public static Task<Guid> AddExtraBinAsync(this ApiFactory factory, GoodsReceivingWorld world, string zoneType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var zone = new WarehouseZone(world.Warehouse, "X" + suffix, "Extra zone");
            zone.AssignTenant(world.Tenant);
            zone.SetType(zoneType);
            _ = ctx.Set<WarehouseZone>().Add(zone);
            _ = await ctx.SaveChangesAsync();
            var aisle = new WarehouseAisle(zone.Id, "A1");
            aisle.AssignTenant(world.Tenant);
            _ = ctx.Set<WarehouseAisle>().Add(aisle);
            _ = await ctx.SaveChangesAsync();
            var rack = new WarehouseRack(aisle.Id, "R1");
            rack.AssignTenant(world.Tenant);
            _ = ctx.Set<WarehouseRack>().Add(rack);
            _ = await ctx.SaveChangesAsync();
            var bin = new WarehouseBin(rack.Id, "X1", $"BIN-{suffix}-X1");
            bin.AssignTenant(world.Tenant);
            _ = ctx.Set<WarehouseBin>().Add(bin);
            _ = await ctx.SaveChangesAsync();
            return bin.Id;
        });
    }

    /// <summary>
    /// Adds a warehouse without any bin.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The world.</param>
    /// <returns>The warehouse.</returns>
    public static Task<Guid> AddEmptyWarehouseAsync(this ApiFactory factory, GoodsReceivingWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse("EW-" + Guid.NewGuid().ToString("N")[..6], "Empty warehouse");
            warehouse.AssignTenant(world.Tenant);
            _ = ctx.Set<Warehouse>().Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
    }

    /// <summary>
    /// Reads the quantity on hand of an item in a bin.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="item">The item.</param>
    /// <param name="bin">The bin.</param>
    /// <returns>The quantity on hand, zero when the bin holds none.</returns>
    public static Task<decimal> OnHandAsync(this ApiFactory factory, Guid item, Guid bin)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            await ctx.Set<StockQuant>().IgnoreQueryFilters().AsNoTracking().Where(q => q.StockItemId == item && q.WarehouseBinId == bin).Select(q => q.QuantityOnHand).SumAsync());
    }

    /// <summary>
    /// Reads a record back from the database.
    /// </summary>
    /// <typeparam name="TResult">The type of the answer.</typeparam>
    /// <param name="factory">The API factory.</param>
    /// <param name="read">Reads what is wanted.</param>
    /// <returns>The answer.</returns>
    public static Task<TResult> ReadAsync<TResult>(this ApiFactory factory, Func<ApplicationDbContext, Task<TResult>> read)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(read);
    }

    private static string CodeOf(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("code", out var code) ? code.GetString() ?? string.Empty : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }
}
