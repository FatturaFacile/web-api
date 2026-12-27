// <copyright file="DeliveryNotesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the delivery note HTTP tests; the seeding helper stores a delivery note the sales API never
/// creates: a draft (or invoiced) note of an order whose line already counts its quantity as delivered.
/// </summary>
public static class DeliveryNotesTestSupport
{
    public const string Root = "/api/v1/sales/delivery-notes";

    public static Task<JsonElement> CreateConfirmedOrderAsync(this HttpClient client, Guid contact, params decimal[] quantities)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateConfirmedOrderCoreAsync(client, contact, quantities);
    }

    public static Task<HttpResponseMessage> ShipAsync(this HttpClient client, string orderId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{orderId}/delivery-notes", body ?? new { });
    }

    public static Task<JsonElement> ShipOkAsync(this HttpClient client, string orderId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ShipOkCoreAsync(client, orderId, body);
    }

    public static Task<JsonElement> GetOrderAsync(this HttpClient client, string orderId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetOrderCoreAsync(client, orderId);
    }

    public static Task<Guid> SeedNoteAsync(this ApiFactory factory, Guid tenantId, Guid contactId, string? orderId, string? orderItemId, decimal quantity, string status = DeliveryNoteStatus.Draft)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var note = new DeliveryNote(contactId, "DDT-SEED-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 3, 1));
            note.AssignTenant(tenantId);
            var item = new DeliveryNoteItem(note.Id, "Seeded line", quantity, 50m, 22m);
            item.AssignTenant(tenantId);
            if (orderId is not null && orderItemId is not null)
            {
                var order = await ctx.SalesOrders.IgnoreQueryFilters().SingleAsync(o => o.Id == Guid.Parse(orderId));
                var line = await ctx.SalesOrderItems.IgnoreQueryFilters().SingleAsync(i => i.Id == Guid.Parse(orderItemId));
                line.SetFulfillment(quantity, 0m, 0m);
                order.RecordDelivery([line]);
                note.LinkOrder(order.Id);
                item.SetReferences(line.Id, null);
            }

            if (!string.Equals(status, DeliveryNoteStatus.Draft, StringComparison.Ordinal))
            {
                note.ChangeStatus(status);
            }

            ctx.DeliveryNotes.Add(note);
            ctx.DeliveryNoteItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            return note.Id;
        });
    }

    private static async Task<JsonElement> CreateConfirmedOrderCoreAsync(HttpClient client, Guid contact, decimal[] quantities)
    {
        var items = (quantities.Length == 0 ? [2m] : quantities)
            .Select((quantity, index) => new { description = "Line " + index.ToString(CultureInfo.InvariantCulture), quantity, unit_price = 50m, tax_rate = 22m })
            .ToArray();
        using var response = await client.PostAsJsonAsync(
            SalesOrdersTestSupport.Root,
            new { contact_id = contact, date = "2026-03-01", currency = "EUR", status = "confirmed", items });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ShipOkCoreAsync(HttpClient client, string orderId, object? body)
    {
        using var response = await client.ShipAsync(orderId, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> GetOrderCoreAsync(HttpClient client, string orderId)
    {
        using var response = await client.GetAtAsync($"{SalesOrdersTestSupport.Root}/{orderId}");
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
