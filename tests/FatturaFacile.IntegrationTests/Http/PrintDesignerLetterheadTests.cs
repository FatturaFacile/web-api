// <copyright file="PrintDesignerLetterheadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PrintDesignerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The letterhead profiles of the print designer.</summary>
/// <param name="factory">The API host.</param>
public sealed class PrintDesignerLetterheadTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Profile_IsCreatedUpdatedPartiallyListedAndDeleted()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLetter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateAsync(Letterheads, new { brand_name = "Cantina", iban_chf = "ch93 0076 2011 6238 5295 7", primary_color_hex = "#112233" });
        Assert.True(first.GetProperty("is_default").GetBoolean());
        Assert.Equal("CH9300762011623852957", first.GetProperty("iban_chf").GetString());

        var second = await client.CreateAsync(Letterheads, new { brand_name = "Second" });
        Assert.False(second.GetProperty("is_default").GetBoolean());

        using var updated = await client.PutAsJsonAsync($"{Letterheads}/{second.Id()}", new { brand_name = "Second", is_default = true });
        var data = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Second", data.GetProperty("brand_name").GetString());
        Assert.True(data.GetProperty("is_default").GetBoolean());

        using var list = await client.GetAtAsync(Letterheads);
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        var template = await client.CreateAsync(Root, TemplateBody("Branded", "invoice", ValidLayout, ("letterhead_profile_id", second.Id())));
        using var deleted = await client.DeleteAtAsync($"{Letterheads}/{second.Id()}");
        using var gone = await client.DeleteAtAsync($"{Letterheads}/{second.Id()}");
        using var shown = await client.GetAtAsync($"{Root}/{template.Id()}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("letterhead_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("letterhead_profile_id").ValueKind);
    }

    [Fact]
    public async Task Profile_RefusesInvalidBodies_AndOtherTenantsAndReaders()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLetterBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var other = await factory.SeedPrintWorldAsync("PrintLetterOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Letterheads, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("brand_name"));

        using var bad = await client.PostAsJsonAsync(Letterheads, new { brand_name = "X", primary_color_hex = "red", iban_chf = "nope" });
        var body = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.True(body.HasError("primary_color_hex"));

        var id = (await client.CreateAsync(Letterheads, new { brand_name = "Mine" })).Id();
        using var foreign = await stranger.PutAsJsonAsync($"{Letterheads}/{id}", new { brand_name = "Stolen" });
        using var read = await reader.GetAtAsync(Letterheads);
        using var write = await reader.PostAsJsonAsync(Letterheads, new { brand_name = "Nope" });
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }
}
