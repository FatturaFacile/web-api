// <copyright file="InventoryPackShipSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and reading helpers of the packing, shipment, hand-off and repair invoice HTTP tests.
/// </summary>
public static class InventoryPackShipSupport
{
    /// <summary>
    /// The route of the pick lists.
    /// </summary>
    public const string PickLists = InventoryTestSupport.Root + "/pick-lists";

    /// <summary>
    /// The route of the packing lists.
    /// </summary>
    public const string PackingLists = InventoryTestSupport.Root + "/packing-lists";

    /// <summary>
    /// Confirms a draft sales order, as a salesperson would, so that it can be delivered.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>A task that completes when the order is confirmed.</returns>
    public static Task ConfirmOrderAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.SalesOrders.IgnoreQueryFilters().FirstAsync(o => o.Id == orderId);
            order.Confirm(DateTime.UtcNow);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Sets the packaging master data of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="unitsPerCarton">The units in a carton.</param>
    /// <param name="cartonsPerPallet">The cartons on a pallet.</param>
    /// <param name="cartonTare">The empty weight of a carton.</param>
    /// <param name="palletTare">The empty weight of a pallet.</param>
    /// <returns>A task that completes when the item is changed.</returns>
    public static Task SetPackagingAsync(this ApiFactory factory, Guid itemId, int unitsPerCarton, int cartonsPerPallet, decimal cartonTare, decimal palletTare)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.SetLogistics(new StockItemLogistics(null, null, null, null, unitsPerCarton, cartonsPerPallet, cartonTare, palletTare));
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Gets the status of a reservation.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="reservationId">The reservation.</param>
    /// <returns>The status.</returns>
    public static Task<string> ReservationStatusAsync(this ApiFactory factory, Guid reservationId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.Set<StockReservation>().IgnoreQueryFilters().FirstAsync(r => r.Id == reservationId)).Status);
    }

    /// <summary>
    /// Gets the delivery note of a shipped pick list.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="noteId">The delivery note.</param>
    /// <returns>The status, the packages and the weights of the note.</returns>
    public static Task<(string Status, int Packages, decimal? Gross, decimal? Net)> NoteOfAsync(this ApiFactory factory, Guid noteId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var note = await ctx.Set<DeliveryNote>().IgnoreQueryFilters().FirstAsync(n => n.Id == noteId);
            return (note.Status, note.PackagesCount, note.GrossWeightKg, note.NetWeightKg);
        });
    }

    /// <summary>
    /// Generates a pick list of a sales order and confirms every stop in full, staging the goods in a bin.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="orderId">The sales order.</param>
    /// <param name="stagingBinId">The bin to take the goods to, or <see langword="null"/> to take them out of stock.</param>
    /// <returns>The pick list.</returns>
    public static async Task<Guid> PickedListAsync(this HttpClient client, Guid warehouseId, Guid itemId, decimal quantity, Guid orderId, Guid? stagingBinId)
    {
        using var created = await client.PostAsJsonAsync(PickLists, new { warehouse_id = warehouseId, origin_document_type = "sales_orders", origin_document_id = orderId, items = new[] { new { stock_item_id = itemId, quantity } } });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var list = await created.DataAsync();
        var id = list.GetProperty("id").GetString()!;
        foreach (var line in list.GetProperty("lines").EnumerateArray())
        {
            using var confirmed = await client.PostAsJsonAsync($"{PickLists}/{id}/lines/{line.GetProperty("id").GetString()}/confirm", new { quantity = line.GetProperty("quantity_to_pick").GetDecimal(), destination_bin_id = stagingBinId });
            Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        }

        return Guid.Parse(id);
    }

    /// <summary>
    /// Confirms every stop of every pick list of a wave in full, without naming a destination bin.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="wave">The wave as the API answered.</param>
    /// <returns>The identifiers of the pick lists.</returns>
    public static async Task<IReadOnlyList<Guid>> PickWaveAsync(this HttpClient client, JsonElement wave)
    {
        var ids = new List<Guid>();
        foreach (var list in wave.GetProperty("pick_lists").EnumerateArray())
        {
            var id = list.GetProperty("id").GetString()!;
            foreach (var line in list.GetProperty("lines").EnumerateArray())
            {
                using var confirmed = await client.PostAsJsonAsync($"{PickLists}/{id}/lines/{line.GetProperty("id").GetString()}/confirm", new { quantity = line.GetProperty("quantity_to_pick").GetDecimal() });
                Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
            }

            ids.Add(Guid.Parse(id));
        }

        return ids;
    }
}
