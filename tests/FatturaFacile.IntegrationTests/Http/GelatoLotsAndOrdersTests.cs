// <copyright file="GelatoLotsAndOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for gelato production lots (HACCP, complete, genealogy, stock deduction) and pre-orders.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class GelatoLotsAndOrdersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = GelatoTestSupport.Root;

    /// <summary>Starts a base lot with inventory deduction, records HACCP, completes it, and draws a flavor lot with genealogy.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lots_TwoStageFlow_Haccp_StockDeduction_And_Genealogy()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoLots");
        var otherWorld = await factory.SeedInvoicingWorldAsync("GelatoLotsOther");
        var stockItemId = await factory.AddGelatoStockItemAsync(world.Tenant, "MILK-LOT", 20m, "RAW-MILK-01");
        var milkId = await factory.AddGelatoIngredientAsync(world.Tenant, "MILK_LOT", i =>
        {
            i.StockItemId = stockItemId;
            i.StockUnitGrams = 1000m;
        });

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(otherWorld.OwnerEmail);

        // Start base lot consuming 5,000 g (5 kg) of milk.
        using var startBaseRes = await client.PostJsonAsync($"{Root}/lots", new
        {
            kind = "base",
            method = "two_stage",
            mix_weight_grams = 5000,
            mix_volume_liters = 4.5,
            consumptions = new[]
            {
                new { ingredient_id = milkId, raw_lot_code = "RAW-MILK-01", grams = 5000 },
            },
        });
        var baseLot = await startBaseRes.GelatoDataAsync(HttpStatusCode.Created);
        var baseId = baseLot.Id();
        Assert.StartsWith("BASE-", baseLot.GetProperty("lot_code").GetString(), StringComparison.Ordinal);

        // Verify inventory was deducted by 5 kg (20 -> 15).
        var remainingStock = await factory.InGlobalScopeAsync(async ctx =>
            await ctx.Set<StockQuant>().IgnoreQueryFilters().Where(q => q.StockItemId == stockItemId).SumAsync(q => q.QuantityOnHand));
        Assert.Equal(15m, remainingStock);

        // Cannot complete before HACCP passes.
        using var completeEarly = await client.PostJsonAsync($"{Root}/lots/{baseId}/complete", new { yield_grams = 5000 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, completeEarly.StatusCode);

        // Record passing HACCP curve (+85 C -> +4 C within 60 minutes).
        using var haccpRes = await client.PostJsonAsync($"{Root}/lots/{baseId}/haccp-readings", new
        {
            readings = new[]
            {
                new { at = "2026-12-20T08:00:00Z", temperature_celsius = 86.0, phase = "heat" },
                new { at = "2026-12-20T09:00:00Z", temperature_celsius = 3.5, phase = "cool" },
            },
        });
        var haccpLot = await haccpRes.GelatoDataAsync();
        Assert.True(haccpLot.GetProperty("haccp_passed").GetBoolean());

        // Complete the base lot.
        using var completeRes = await client.PostJsonAsync($"{Root}/lots/{baseId}/complete", new
        {
            gelato_volume_liters = 6.3,
            yield_grams = 4800,
            yield_tubs = 2,
            aging_minutes = 720,
        });
        var completedBase = await completeRes.GelatoDataAsync();
        Assert.Equal("completed", completedBase.GetProperty("status").GetString());
        Assert.Equal(40.0m, completedBase.GetProperty("overrun_percent").GetDecimal());

        // Cannot add HACCP readings to a completed lot.
        using var haccpAfterComplete = await client.PostJsonAsync($"{Root}/lots/{baseId}/haccp-readings", new
        {
            readings = new[] { new { at = "2026-12-20T10:00:00Z", temperature_celsius = 4.0, phase = "age" } },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, haccpAfterComplete.StatusCode);

        // Drawing more than available yield is refused.
        using var overdrawRes = await client.PostJsonAsync($"{Root}/lots", new
        {
            kind = "flavor",
            method = "two_stage",
            parent_lot_id = baseId,
            consumptions = new[] { new { source_lot_id = baseId, grams = 5000 } },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overdrawRes.StatusCode);

        // Start a valid flavor lot drawing 2,000 g from the base lot.
        using var flavorRes = await client.PostJsonAsync($"{Root}/lots", new
        {
            kind = "flavor",
            method = "two_stage",
            parent_lot_id = baseId,
            consumptions = new[] { new { source_lot_id = baseId, grams = 2000 } },
        });
        var flavorLot = await flavorRes.GelatoDataAsync(HttpStatusCode.Created);
        var flavorId = flavorLot.Id();

        // Check genealogy of flavor lot (has base as ancestor) and base lot (has flavor as descendant).
        using var flavorGenRes = await client.GetAtAsync($"{Root}/lots/{flavorId}/genealogy");
        var flavorGen = await flavorGenRes.GelatoDataAsync();
        Assert.Single(flavorGen.GetProperty("ancestors").EnumerateArray());

        using var baseGenRes = await client.GetAtAsync($"{Root}/lots/{baseId}/genealogy");
        var baseGen = await baseGenRes.GelatoDataAsync();
        Assert.Single(baseGen.GetProperty("descendants").EnumerateArray());

        // List lots with filter.
        using var listRes = await client.GetAtAsync($"{Root}/lots?kind=flavor&status=in_progress");
        var listed = await listRes.GelatoDataAsync();
        Assert.Single(listed.EnumerateArray());

        // Cross-tenant 404.
        using var crossGen = await otherClient.GetAtAsync($"{Root}/lots/{baseId}/genealogy");
        Assert.Equal(HttpStatusCode.NotFound, crossGen.StatusCode);
    }

    /// <summary>Orders can be created, listed with status filter, and transitioned along their lifecycle.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Orders_LifecycleAndCostCalculation_Work()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoOrders");
        var otherWorld = await factory.SeedInvoicingWorldAsync("GelatoOrdersOther");
        var recipeId = await factory.AddGelatoRecipeAsync(world.Tenant, "REC_FIOR", kind: "flavor", foodCostPerKg: 8.0m);

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(otherWorld.OwnerEmail);

        using var createdRes = await client.PostJsonAsync($"{Root}/orders", new
        {
            kind = "gelato_cake",
            customer_name = "Mario Rossi",
            customer_phone = "+41 79 000 00 00",
            components = new object[]
            {
                new { recipe_id = recipeId, label = "Fior di latte", grams = 1500 },
                new { label = "Box", quantity = 1, unit_cost = 2.5 },
            },
            total_price = 45.0,
            pickup_at = "2026-12-24T15:00:00Z",
        });
        var order = await createdRes.GelatoDataAsync(HttpStatusCode.Created);
        var orderId = order.Id();
        Assert.StartsWith("GO-", order.GetProperty("order_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(14.50m, order.GetProperty("component_cost").GetDecimal());
        Assert.Equal("pre_order", order.GetProperty("status").GetString());

        // Invalid jump pre_order -> collected is refused.
        using var invalidTransition = await client.PatchJsonAsync($"{Root}/orders/{orderId}/status", new { status = "collected" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidTransition.StatusCode);

        // Valid lifecycle: pre_order -> confirmed -> ready -> collected.
        using var confirmRes = await client.PatchJsonAsync($"{Root}/orders/{orderId}/status", new { status = "confirmed" });
        Assert.Equal("confirmed", (await confirmRes.GelatoDataAsync()).GetProperty("status").GetString());

        using var listConfirmed = await client.GetAtAsync($"{Root}/orders?status=confirmed");
        Assert.Single((await listConfirmed.GelatoDataAsync()).EnumerateArray());

        using var readyRes = await client.PatchJsonAsync($"{Root}/orders/{orderId}/status", new { status = "ready" });
        Assert.Equal("ready", (await readyRes.GelatoDataAsync()).GetProperty("status").GetString());

        using var collectedRes = await client.PatchJsonAsync($"{Root}/orders/{orderId}/status", new { status = "collected" });
        Assert.Equal("collected", (await collectedRes.GelatoDataAsync()).GetProperty("status").GetString());

        // Cross-tenant 404.
        using var crossStatus = await otherClient.PatchJsonAsync($"{Root}/orders/{orderId}/status", new { status = "cancelled" });
        Assert.Equal(HttpStatusCode.NotFound, crossStatus.StatusCode);

        // Invalid payload 422.
        using var invalidOrder = await client.PostJsonAsync($"{Root}/orders", new { kind = "invalid" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidOrder.StatusCode);
    }
}
