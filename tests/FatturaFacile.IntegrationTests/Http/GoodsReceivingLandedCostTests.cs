// <copyright file="GoodsReceivingLandedCostTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Landed costs applied to goods that came in through the real goods receiving flow.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingLandedCostTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("GrLanded", false)]
    [InlineData("GrLandedQc", true)]
    public async Task LandedCost_ReachesTheLayersOfAPostedGoodsReceipt(string label, bool inspected)
    {
        var world = await factory.SeedGoodsReceivingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        if (inspected)
        {
            var rule = await client.CallAsync(HttpMethod.Put, $"{Root}/qc-rules", new { scope_type = "item", scope_id = world.PlainItem, is_required = true });
            Assert.Equal(HttpStatusCode.OK, rule.Status);
        }

        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 10m, destination_location_id = world.Bin });
        var posted = await client.PostReceiptAsync(draft.Id());
        if (inspected)
        {
            var line = posted.GetProperty("lines")[0].Id();
            var approved = await client.CallAsync(HttpMethod.Post, $"{Root}/{draft.Id()}/lines/{line}/quality-resolution", new { outcome = "approve" });
            Assert.Equal(HttpStatusCode.OK, approved.Status);
        }

        var purchaseReceipt = await factory.ReadAsync(async ctx => (await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().SingleAsync(r => r.PurchaseOrderId == order)).Id);
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var created = await client.PostAsJsonAsync(
            InventoryLandedCostSupport.Root,
            new { document_date = today, cost_type = "freight", allocation_key = "quantity", currency = "EUR", total_amount = 20m, receipt_ids = new[] { purchaseReceipt } });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.DataAsync()).GetProperty("id").GetString();
        using var applied = await client.PostAsJsonAsync($"{InventoryLandedCostSupport.Root}/{id}/apply", new { });
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);

        using var layers = await client.GetAtAsync($"{InventoryTestSupport.Root}/valuation/cost-layers?item_id={world.PlainItem}");
        var layer = Assert.Single((await layers.DataAsync()).EnumerateArray().ToList());
        Assert.Equal((2m, 12m), (layer.GetProperty("landed_cost_unit").GetDecimal(), layer.GetProperty("effective_unit_cost").GetDecimal()));
    }
}
