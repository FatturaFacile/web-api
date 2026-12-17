// <copyright file="QualityNcrTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the NCR and certificate tests.</summary>
public static class QualityNcrTestSupport
{
#pragma warning disable S4457 // Test helpers: the arguments come from the test itself.
    /// <summary>The root of the quality routes.</summary>
    public const string Root = "/api/v1/quality";

    /// <summary>Adds a catalogue product the quality records can name.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The product.</returns>
    public static Task<Guid> AddQualityProductAsync(this ApiFactory factory, Guid tenant) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var product = new CatalogProduct("QI-" + Guid.NewGuid().ToString("N")[..8], "Checked part");
            product.AssignTenant(tenant);
            _ = ctx.Set<CatalogProduct>().Add(product);
            _ = await ctx.SaveChangesAsync();
            return product.Id;
        });

    /// <summary>Receives a lot of five units into the storage bin.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="client">The owner.</param>
    /// <param name="world">The world.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <returns>The lot and the purchase receipt.</returns>
    public static async Task<(Guid Lot, Guid Receipt)> ReceiveLotAsync(this ApiFactory factory, HttpClient client, GoodsReceivingWorld world, string lotNumber)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year, DateTime.UtcNow.Year);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, ((Guid?)world.LotCatalog, 5m));
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 5m, destination_location_id = world.Bin, tracking = new[] { new { lot_number = lotNumber, quantity = 5m } } });
        _ = await client.PostReceiptAsync(draft.GetProperty("id").GetString()!);
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = await ctx.StockLots.IgnoreQueryFilters().SingleAsync(l => l.LotNumber == lotNumber && l.TenantId == world.Tenant);
            var receipt = await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters().SingleAsync(r => r.PurchaseOrderId == order);
            return (lot.Id, receipt.Id);
        });
    }

    /// <summary>Sends a request, asserting the status, and returns the data.</summary>
    /// <param name="client">The caller.</param>
    /// <param name="method">The method.</param>
    /// <param name="path">The path under the quality root.</param>
    /// <param name="expected">The expected status.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data of a successful answer, or an undefined element.</returns>
    public static async Task<JsonElement> QualityAsync(this HttpClient client, HttpMethod method, string path, HttpStatusCode expected, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        using var request = new HttpRequestMessage(method, new Uri($"{Root}/{path}", UriKind.Relative));
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{method} {path}: {response.StatusCode} {text}");
        if (!response.IsSuccessStatusCode || text.Length == 0)
        {
            return default;
        }

        using var document = JsonDocument.Parse(text);
        return document.RootElement.GetProperty("data").Clone();
    }

    /// <summary>Uploads a file of a check.</summary>
    /// <param name="client">The caller.</param>
    /// <param name="inspection">The inspection.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>The status.</returns>
    public static async Task<HttpStatusCode> UploadEvidenceAsync(this HttpClient client, string inspection, string parameter, string fileName, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(client);
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        using var id = new StringContent(parameter);
        form.Add(file, "file", fileName);
        form.Add(id, "parameter_id");
        using var response = await client.PostAsync(new Uri($"{Root}/inspections/{inspection}/evidence", UriKind.Relative), form);
        return response.StatusCode;
    }
#pragma warning restore S4457
}
