// <copyright file="GelatoRecipesT25Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for gelato recipe CRUD, balancing, cloning, scaling and ganache spec endpoints.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class GelatoRecipesT25Tests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = GelatoTestSupport.Root;

    /// <summary>Recipe endpoints enforce authentication and artisanal_gelato module access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RecipeEndpoints_EnforceAuthAndModuleAccess()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoRecAuth");
        var deniedEmail = await factory.AddGelatoDeniedMemberAsync(world.Tenant);
        using var anon = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var anonPost = await anon.PostJsonAsync($"{Root}/recipes", new { });
        using var deniedPost = await denied.PostJsonAsync($"{Root}/recipes", new { });
        using var deniedBalance = await denied.PostJsonAsync($"{Root}/recipes/balance", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonPost.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPost.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedBalance.StatusCode);
    }

    /// <summary>Recipes can be created, retrieved, updated, cloned, scaled, balanced and linked to a ganache spec.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recipes_CrudBalanceCloneScaleAndGanacheSpec_WorkEndToEnd()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoRecA");
        var otherWorld = await factory.SeedInvoicingWorldAsync("GelatoRecB");

        var milkId = await factory.AddGelatoIngredientAsync(world.Tenant, "REC_MILK", i =>
        {
            i.Category = "DAIRY";
            i.Pod = 0.8m;
            i.Pac = 0m;
            i.MilkFatPercent = 3.6m;
            i.SlngPercent = 8.6m;
            i.TotalSolidsPercent = 12.2m;
            i.WaterPercent = 87.8m;
            i.CostPerKg = 1.3m;
            i.AllergensJson = "[\"milk\"]";
            i.IsVegan = false;
        });

        var creamId = await factory.AddGelatoIngredientAsync(world.Tenant, "REC_CREAM", i =>
        {
            i.Category = "DAIRY";
            i.Pod = 0.5m;
            i.Pac = 0m;
            i.MilkFatPercent = 35m;
            i.SlngPercent = 5.6m;
            i.TotalSolidsPercent = 40.6m;
            i.WaterPercent = 59.4m;
            i.CostPerKg = 4.2m;
            i.AllergensJson = "[\"milk\"]";
            i.IsVegan = false;
        });

        var sugarId = await factory.AddGelatoIngredientAsync(world.Tenant, "REC_SUGAR", i =>
        {
            i.Category = "SUGAR";
            i.Pod = 100m;
            i.Pac = 100m;
            i.TotalSolidsPercent = 100m;
            i.WaterPercent = 0m;
            i.SugarPercent = 100m;
            i.SoluteClass = "sucrose";
            i.CostPerKg = 1.1m;
        });

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(otherWorld.OwnerEmail);

        // 1. Preview balance
        using var previewRes = await client.PostJsonAsync($"{Root}/recipes/balance", new
        {
            category = "DAIRY_CREAM",
            lines = new object[]
            {
                new { ingredient_id = milkId, grams = 650 },
                new { ingredient_id = creamId, grams = 180 },
                new { ingredient_id = sugarId, grams = 170 },
            },
            overrun_percent = 30,
        });
        var previewData = await previewRes.GelatoDataAsync();
        Assert.Equal("preview", previewData.GetProperty("mode").GetString());
        Assert.Equal(1000m, previewData.GetProperty("metrics").GetProperty("total_grams").GetDecimal());

        // 2. Auto-balance solver
        using var autoRes = await client.PostJsonAsync($"{Root}/recipes/balance", new
        {
            category = "DAIRY_CREAM",
            targets = new
            {
                weight = 1000,
                pod = 175,
                pac = 220,
                total_fat = 8.5,
                total_solids = 36,
            },
            pool = new object[]
            {
                new { ingredient_id = milkId, min_grams = 400, max_grams = 750 },
                new { ingredient_id = creamId, min_grams = 50, max_grams = 300 },
                new { ingredient_id = sugarId, min_grams = 50, max_grams = 250 },
            },
        });
        var autoData = await autoRes.GelatoDataAsync();
        Assert.Equal("auto_balance", autoData.GetProperty("mode").GetString());
        Assert.True(autoData.TryGetProperty("weights", out _));

        // 3. Create recipe
        var createPayload = new
        {
            code = "FIOR_DI_LATTE",
            name = new { it = "Fior di latte", de = "Fior di latte", fr = "Fior di latte", en = "Fior di latte" },
            category = "DAIRY_CREAM",
            kind = "base_mix",
            overrun_percent = 30,
            lines = new object[]
            {
                new { ingredient_id = milkId, grams = 650 },
                new { ingredient_id = creamId, grams = 180 },
                new { ingredient_id = sugarId, grams = 170 },
            },
        };
        using var createdRes = await client.PostJsonAsync($"{Root}/recipes", createPayload);
        var createdData = await createdRes.GelatoDataAsync(HttpStatusCode.Created);
        var recipeId = createdData.Id();
        Assert.Equal("FIOR_DI_LATTE", createdData.GetProperty("code").GetString());
        Assert.Equal(3, createdData.GetProperty("lines").GetArrayLength());
        Assert.Contains(createdData.GetProperty("allergens").EnumerateArray(), e => string.Equals(e.GetString(), "milk", StringComparison.Ordinal));

        // Duplicate code -> 422
        using var dupRes = await client.PostJsonAsync($"{Root}/recipes", createPayload);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dupRes.StatusCode);

        // 4. Show recipe + cross-tenant 404
        using var showRes = await client.GetAtAsync($"{Root}/recipes/{recipeId}");
        var showData = await showRes.GelatoDataAsync();
        Assert.Equal(3, showData.GetProperty("lines").GetArrayLength());

        using var crossShowRes = await otherClient.GetAtAsync($"{Root}/recipes/{recipeId}");
        Assert.Equal(HttpStatusCode.NotFound, crossShowRes.StatusCode);

        // 5. Update recipe
        using var updateRes = await client.PutJsonAsync($"{Root}/recipes/{recipeId}", new
        {
            code = "FIOR_DI_LATTE",
            name = new { it = "Fior di latte 2", de = "Fior di latte 2", fr = "Fior di latte 2", en = "Fior di latte 2" },
            category = "DAIRY_CREAM",
            kind = "base_mix",
            overrun_percent = 35,
            lines = new object[]
            {
                new { ingredient_id = milkId, grams = 640 },
                new { ingredient_id = creamId, grams = 190 },
                new { ingredient_id = sugarId, grams = 170 },
            },
        });
        var updateData = await updateRes.GelatoDataAsync();
        Assert.Equal(35m, updateData.GetProperty("overrun_percent").GetDecimal());

        // Self-reference -> 422
        using var selfRefRes = await client.PutJsonAsync($"{Root}/recipes/{recipeId}", new
        {
            code = "FIOR_DI_LATTE",
            name = new { it = "X", de = "X", fr = "X", en = "X" },
            category = "DAIRY_CREAM",
            kind = "base_mix",
            lines = new object[]
            {
                new { sub_recipe_id = recipeId, grams = 1000 },
            },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, selfRefRes.StatusCode);

        // 6. Clone recipe
        using var cloneRes = await client.PostJsonAsync($"{Root}/recipes/{recipeId}/clone", new { });
        var cloneData = await cloneRes.GelatoDataAsync(HttpStatusCode.Created);
        Assert.Equal("FIOR_DI_LATTE-COPY", cloneData.GetProperty("code").GetString());
        Assert.Equal(3, cloneData.GetProperty("lines").GetArrayLength());

        // 7. Scale recipe
        using var scaleRes = await client.PostJsonAsync($"{Root}/recipes/{recipeId}/scale", new { batch_weight_grams = 2500 });
        var scaleData = await scaleRes.GelatoDataAsync();
        Assert.Equal(2500m, scaleData.GetProperty("batch_weight_grams").GetDecimal());
        Assert.Equal(2.5m, scaleData.GetProperty("factor").GetDecimal());
        Assert.Equal(3, scaleData.GetProperty("lines").GetArrayLength());

        // 8. Save ganache spec
        using var specRes = await client.PutJsonAsync($"{Root}/recipes/{recipeId}/ganache-spec", new
        {
            chocolate_type = "dark",
            cocoa_butter_percent = 35,
            cocoa_mass_percent = 55,
            tempering = new { melt = 47.0, cool = 27.5, work = 31.5 },
        });
        var specData = await specRes.GelatoDataAsync();
        Assert.Equal("dark", specData.GetProperty("spec").GetProperty("chocolate_type").GetString());
        Assert.True(specData.GetProperty("tempering").GetProperty("valid").GetBoolean());
    }
}
