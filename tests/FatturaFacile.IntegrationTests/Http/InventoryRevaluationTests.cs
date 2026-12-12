// <copyright file="InventoryRevaluationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryRevaluationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/valuation/items";

    [Fact]
    public async Task UpdateItem_RevaluesTheStockOnHand_WhenTheMethodOrTheStandardCostChanges_AndBooksTheEntry()
    {
        var world = await factory.SeedInventoryWorldAsync("Reval");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year, DateTime.UtcNow.Year);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var toStandard = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { valuation_method = "STANDARD", standard_cost = 3m });
        using var sameCost = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { standard_cost = 3m });
        using var dearer = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { standard_cost = 3.5m });
        using var cheaper = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { standard_cost = 1m });

        var up = (await toStandard.DataAsync()).GetProperty("revaluation");
        Assert.Equal((500m, -500m), (up.GetProperty("total_inventory_delta").GetDecimal(), up.GetProperty("total_cogs_delta").GetDecimal()));
        Assert.Equal(JsonValueKind.String, up.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await sameCost.DataAsync()).GetProperty("revaluation").ValueKind);
        Assert.Equal(250m, (await dearer.DataAsync()).GetProperty("revaluation").GetProperty("total_inventory_delta").GetDecimal());
        Assert.Equal(-1250m, (await cheaper.DataAsync()).GetProperty("revaluation").GetProperty("total_inventory_delta").GetDecimal());
    }

    [Fact]
    public async Task UpdateItem_DoesNotRevalue_WhenAskedNotToOrWhenThereIsNoStock()
    {
        var world = await factory.SeedInventoryWorldAsync("RevalSkip");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year, DateTime.UtcNow.Year);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var skipped = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { valuation_method = "STANDARD", standard_cost = 9m, revalue_on_change = false });
        using var noStock = await owner.PutAsJsonAsync($"{Root}/{stock.ItemB}", new { valuation_method = "STANDARD", standard_cost = 9m });
        using var weightOnly = await owner.PutAsJsonAsync($"{Root}/{stock.ItemA}", new { weight_kg = 2 });

        Assert.Equal(HttpStatusCode.OK, skipped.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await skipped.DataAsync()).GetProperty("revaluation").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await noStock.DataAsync()).GetProperty("revaluation").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await weightOnly.DataAsync()).GetProperty("revaluation").ValueKind);
    }
}
