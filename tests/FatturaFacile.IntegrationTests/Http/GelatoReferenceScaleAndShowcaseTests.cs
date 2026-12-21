// <copyright file="GelatoReferenceScaleAndShowcaseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests for gelato reference data, scale readings, showcase publishing,
/// signed public allergen book, and seeded reference ingredients.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class GelatoReferenceScaleAndShowcaseTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = GelatoTestSupport.Root;

    /// <summary>Reference endpoint returns categories, 14 allergens in 4 locales, tempering curves and temperatures; global ingredients are seeded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReferenceAndSeededIngredients_ReturnExpectedCatalog()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoRef");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refRes = await client.GetAtAsync($"{Root}/reference");
        var refData = await refRes.GelatoDataAsync();
        Assert.Equal(6, refData.GetProperty("categories").GetArrayLength());
        Assert.Equal(14, refData.GetProperty("allergens").GetProperty("it").EnumerateObject().Count());
        Assert.True(refData.GetProperty("tempering_curves").TryGetProperty("dark", out _));
        Assert.Equal(9, refData.GetProperty("curve_temperatures").GetArrayLength());

        using var ingRes = await client.GetAtAsync($"{Root}/ingredients?q=SUCROSE");
        var ingData = await ingRes.GelatoDataAsync();
        Assert.Contains(ingData.EnumerateArray(), e => string.Equals(e.GetProperty("code").GetString(), "SUCROSE", StringComparison.Ordinal));
    }

    /// <summary>Scale readings accept manual grams and reject omitted grams when no hardware scale is connected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScaleReadings_ManualAndMissingStableReading_BehaveAsExpected()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoScale");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync($"{Root}/scale-readings", new
        {
            grams = 450.5,
            device = "BENCH-01",
        });
        var data = await created.GelatoDataAsync(HttpStatusCode.Created);
        Assert.Equal(450.5m, data.GetProperty("grams").GetDecimal());
        Assert.Equal("manual", data.GetProperty("source").GetString());

        using var missing = await client.PostJsonAsync($"{Root}/scale-readings", new { device = "BENCH-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    /// <summary>Showcase wells can be published, queried, and read via authenticated book and signed public QR URL.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Showcase_PublishBookAndSignedPublicRoute_WorkEndToEnd()
    {
        var world = await factory.SeedInvoicingWorldAsync("GelatoShowA");
        var nutId = await factory.AddGelatoIngredientAsync(world.Tenant, "SH_PISTACHIO", i =>
        {
            i.Category = "NUT_PASTE";
            i.AllergensJson = "[\"nuts\"]";
            i.IsVegan = true;
            i.IsDefrosted = true;
        });
        var recipeId = await factory.AddGelatoRecipeAsync(
            world.Tenant,
            "PISTACCHIO",
            kind: "flavor",
            lines: [(nutId, null, 1000m)]);

        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anon = factory.CreateClient();

        // Empty showcase initially, unpublished book returns 404
        using var emptyRes = await client.GetAtAsync($"{Root}/showcase/main");
        var emptyData = await emptyRes.GelatoDataAsync();
        Assert.Equal(0, emptyData.GetProperty("slots").GetArrayLength());

        using var notPublishedRes = await client.GetAtAsync($"{Root}/showcase/main/book");
        Assert.Equal(HttpStatusCode.NotFound, notPublishedRes.StatusCode);

        // Duplicate slot_number -> 422
        using var dupSlotRes = await client.PostJsonAsync($"{Root}/showcase/main/publish", new
        {
            jurisdiction = "CH",
            slots = new object[]
            {
                new { slot_number = 1, recipe_id = recipeId },
                new { slot_number = 1, recipe_id = recipeId },
            },
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dupSlotRes.StatusCode);

        // Publish showcase
        using var pubRes = await client.PostJsonAsync($"{Root}/showcase/main/publish", new
        {
            jurisdiction = "CH",
            slots = new object[]
            {
                new { slot_number = 1, recipe_id = recipeId },
            },
        });
        var pubData = await pubRes.GelatoDataAsync(HttpStatusCode.Created);
        Assert.Equal(1, pubData.GetProperty("version").GetInt32());
        Assert.Equal("CH", pubData.GetProperty("jurisdiction").GetString());

        // Current showcase now has slot 1
        using var currentRes = await client.GetAtAsync($"{Root}/showcase/main");
        var currentData = await currentRes.GelatoDataAsync();
        Assert.Equal(1, currentData.GetProperty("slots").GetArrayLength());

        // Book with locale filter + signed public URLs
        using var bookRes = await client.GetAtAsync($"{Root}/showcase/main/book?locale=it");
        var bookData = await bookRes.GelatoDataAsync();
        Assert.True(bookData.GetProperty("books").TryGetProperty("it", out _));
        Assert.False(bookData.GetProperty("books").TryGetProperty("en", out _));
        var publicUrlIt = bookData.GetProperty("public_urls").GetProperty("it").GetString()!;

        // Public signed URL succeeds anonymously
        using var pubBookRes = await anon.GetAtAsync(publicUrlIt);
        var pubBookData = await pubBookRes.GelatoDataAsync();
        Assert.Equal("CH", pubBookData.GetProperty("jurisdiction").GetString());
        Assert.True(pubBookData.GetProperty("books").TryGetProperty("it", out var itBook));
        Assert.True(itBook.GetProperty("slots")[0].GetProperty("defrosted").GetBoolean());
        Assert.Equal("Decongelato", itBook.GetProperty("slots")[0].GetProperty("defrosted_notice").GetString());

        // Tampered or missing signature returns 403
        using var tamperedRes = await anon.GetAtAsync($"{publicUrlIt}tamper");
        Assert.Equal(HttpStatusCode.Forbidden, tamperedRes.StatusCode);

        using var unsignedRes = await anon.GetAtAsync($"/api/v1/public/gelato/{world.Tenant}/showcase/main/book?locale=it");
        Assert.Equal(HttpStatusCode.Forbidden, unsignedRes.StatusCode);
    }
}
