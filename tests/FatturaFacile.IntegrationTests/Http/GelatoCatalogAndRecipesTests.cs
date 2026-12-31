// <copyright file="GelatoCatalogAndRecipesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for gelato ingredients, recipes list and ganache water activity calculation.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class GelatoCatalogAndRecipesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = GelatoTestSupport.Root;

    /// <summary>Unauthenticated requests return 401 and denied members return 403.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuthAndModuleAccess_AreEnforced()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoAuth");
        var deniedEmail = await factory.AddGelatoDeniedMemberAsync(world.Tenant);
        using var anon = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var anonRes = await anon.GetAtAsync($"{Root}/ingredients");
        using var deniedRes = await denied.GetAtAsync($"{Root}/ingredients");
        using var deniedPost = await denied.PostJsonAsync($"{Root}/ganache/calculate", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonRes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPost.StatusCode);
    }

    /// <summary>Ingredients can be created, listed with category/q filters, and updated; global or cross-tenant rows cannot be updated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ingredients_CrudFiltersAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoIngA");
        var otherWorld = await factory.SeedInvoicingWorldAsync("GelatoIngB");
        var globalId = await factory.AddGelatoIngredientAsync(null, "GLB_SUGAR");
        var stockItemId = await factory.AddGelatoStockItemAsync(world.Tenant, "MILK-01", 10m);

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(otherWorld.OwnerEmail);

        var payload = new
        {
            code = "TEN_CREAM",
            name = new { it = "Panna fresca", de = "Frische Sahne", fr = "Crème fraîche", en = "Fresh cream" },
            category = "DAIRY",
            pod = 1.2,
            pac = 1.5,
            milk_fat_percent = 35.0,
            slng_percent = 5.5,
            total_solids_percent = 40.5,
            sugar_percent = 3.0,
            solute_class = "none",
            allergens = new[] { "milk" },
            is_vegan = false,
            stock_item_id = stockItemId,
            stock_unit_grams = 1000,
        };

        using var created = await client.PostJsonAsync($"{Root}/ingredients", payload);
        var createdData = await created.GelatoDataAsync(HttpStatusCode.Created);
        var createdId = createdData.Id();
        Assert.Equal("TEN_CREAM", createdData.GetProperty("code").GetString());
        Assert.Equal(59.5m, createdData.GetProperty("water_percent").GetDecimal());

        using var duplicate = await client.PostJsonAsync($"{Root}/ingredients", payload);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);

        using var invalid = await client.PostJsonAsync($"{Root}/ingredients", new { code = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var byCategory = await client.GetAtAsync($"{Root}/ingredients?category=DAIRY");
        var dairyList = await byCategory.GelatoDataAsync();
        Assert.Contains(dairyList.EnumerateArray(), e => string.Equals(e.GetProperty("code").GetString(), "TEN_CREAM", StringComparison.Ordinal));

        // The seeded catalogue has creams too, so the search uses what only the new ingredient carries
        using var bySearch = await client.GetAtAsync($"{Root}/ingredients?q=ten_c");
        var searchList = await bySearch.GelatoDataAsync();
        Assert.Single(searchList.EnumerateArray());

        using var updated = await client.PutJsonAsync($"{Root}/ingredients/{createdId}", new
        {
            code = "TEN_CREAM",
            name = new { it = "Panna 35%", de = "Sahne 35%", fr = "Crème 35%", en = "Cream 35%" },
            category = "DAIRY",
            total_solids_percent = 41.0,
        });
        var updatedData = await updated.GelatoDataAsync();
        Assert.Equal("Cream 35%", updatedData.GetProperty("name").GetProperty("en").GetString());

        using var updateGlobal = await client.PutJsonAsync($"{Root}/ingredients/{globalId}", new
        {
            code = "GLB_SUGAR",
            name = new { it = "X", de = "X", fr = "X", en = "X" },
            category = "SUGAR",
        });
        Assert.Equal(HttpStatusCode.NotFound, updateGlobal.StatusCode);

        using var updateCrossTenant = await otherClient.PutJsonAsync($"{Root}/ingredients/{createdId}", new
        {
            code = "TEN_CREAM",
            name = new { it = "X", de = "X", fr = "X", en = "X" },
            category = "DAIRY",
        });
        Assert.Equal(HttpStatusCode.NotFound, updateCrossTenant.StatusCode);
    }

    /// <summary>Ganache calculate explodes sub-recipes and returns Norrish water activity and shelf life.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GanacheCalculate_And_RecipesIndex_Work()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoGanache");
        var waterIng = await factory.AddGelatoIngredientAsync(world.Tenant, "CREAM_W", i =>
        {
            i.Category = "DAIRY";
            i.WaterPercent = 60m;
            i.SugarPercent = 0m;
            i.SoluteClass = "none";
        });
        var sugarIng = await factory.AddGelatoIngredientAsync(world.Tenant, "SUCROSE", i =>
        {
            i.Category = "SUGAR";
            i.WaterPercent = 0m;
            i.SugarPercent = 100m;
            i.SoluteClass = "sucrose";
        });

        var subRecipeId = await factory.AddGelatoRecipeAsync(
            world.Tenant,
            "SUB_SYRUP",
            kind: "paste",
            lines: [(waterIng, null, 500m), (sugarIng, null, 500m)]);
        _ = await factory.AddGelatoRecipeAsync(world.Tenant, "BASE_01", kind: "base_mix");

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var ganacheRes = await client.PostJsonAsync($"{Root}/ganache/calculate", new
        {
            lines = new object[]
            {
                new { sub_recipe_id = subRecipeId, grams = 400 },
                new { ingredient_id = sugarIng, grams = 100 },
            },
        });
        var ganache = await ganacheRes.GelatoDataAsync();
        Assert.Equal(24.0m, ganache.GetProperty("water_percent").GetDecimal());
        Assert.InRange(ganache.GetProperty("water_activity").GetDecimal(), 0.70m, 0.99m);
        Assert.True(ganache.GetProperty("shelf_life_days").GetInt32() > 0);

        using var invalidGanache = await client.PostJsonAsync($"{Root}/ganache/calculate", new { lines = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidGanache.StatusCode);

        using var recipesRes = await client.GetAtAsync($"{Root}/recipes?kind=paste");
        var recipes = await recipesRes.GelatoDataAsync();
        var single = Assert.Single(recipes.EnumerateArray());
        Assert.Equal("SUB_SYRUP", single.GetProperty("code").GetString());
    }
}
