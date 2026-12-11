// <copyright file="ReturnsClaimSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Calls and seeds what the warranty claim and supplier return tests need.
/// </summary>
public static class ReturnsClaimSupport
{
    /// <summary>
    /// Opens a warranty claim and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The claim.</returns>
    public static Task<JsonElement> OpenClaimAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, Root + "/claims", System.Net.HttpStatusCode.Created, body);
    }

    /// <summary>
    /// Posts to a warranty claim and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The claim to act on.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The claim after the action.</returns>
    public static Task<JsonElement> DoClaimAsync(this HttpClient client, string id, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, $"{Root}/claims/{id}/{action}", System.Net.HttpStatusCode.OK, body);
    }

    /// <summary>
    /// Drafts a return to a supplier and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The supplier return.</returns>
    public static Task<JsonElement> DraftSupplierReturnAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, Root + "/supplier-returns", System.Net.HttpStatusCode.Created, body);
    }

    /// <summary>
    /// Posts to a supplier return and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The supplier return to act on.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The supplier return after the action.</returns>
    public static Task<JsonElement> DoSupplierReturnAsync(this HttpClient client, string id, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, $"{Root}/supplier-returns/{id}/{action}", System.Net.HttpStatusCode.OK, body);
    }

    /// <summary>
    /// Seeds a goods receipt line of the world product.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="quantity">The quantity received.</param>
    /// <param name="otherProduct">Whether the line is not a line of the world product.</param>
    /// <returns>The goods receipt line.</returns>
    public static Task<Guid> AddReceiptLineAsync(this ApiFactory factory, ReturnsWorld world, Guid supplier, decimal quantity, bool otherProduct = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = new GoodsReceipt(supplier, "GR-" + Guid.NewGuid().ToString("N")[..8], Today);
            receipt.AssignTenant(world.Tenant);
            var line = new GoodsReceiptItem(receipt.Id, "Received router", quantity, 40m);
            line.AssignTenant(world.Tenant);
            line.SetSource(null, otherProduct ? null : world.Product);
            _ = ctx.Set<GoodsReceipt>().Add(receipt);
            _ = ctx.Set<GoodsReceiptItem>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    private static async Task<JsonElement> SendAsync(HttpClient client, string path, System.Net.HttpStatusCode expected, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
