// <copyright file="ItalianVatSectionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatSectionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_CreatesTheStandardSectionalsOnceAndFiltersByRegister()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvsIndex");

        var all = await world.Client.ReadDataAsync(SectionsRoot);
        var again = await world.Client.ReadDataAsync(SectionsRoot);
        var sales = await world.Client.ReadDataAsync(SectionsRoot + "?register_type=sales");
        var unknown = await world.Client.ReadDataAsync(SectionsRoot + "?register_type=nope");

        Assert.Equal(["ACQ", "ACQ-NC", "ACQ-RC", "COR", "VEN", "VEN-AUT", "VEN-DIF", "VEN-NC", "MCT"], Codes(all));
        Assert.Equal(9, again.GetArrayLength());
        Assert.Equal(["VEN", "VEN-AUT", "VEN-DIF", "VEN-NC"], Codes(sales));
        Assert.Equal(0, unknown.GetArrayLength());
    }

    [Fact]
    public async Task Store_CreatesAnUpperCaseSectionalAndReplaysTheIdempotencyKey()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvsStore");
        var body = new { register_type = "sales", code = " exp-1 ", name = "Export", document_kind = "ordinary" };
        using var first = new HttpRequestMessage(HttpMethod.Post, SectionsRoot) { Content = JsonContent.Create(body) };
        first.Headers.Add("Idempotency-Key", "iv-section-1");
        using var second = new HttpRequestMessage(HttpMethod.Post, SectionsRoot) { Content = JsonContent.Create(body) };
        second.Headers.Add("Idempotency-Key", "iv-section-1");

        using var created = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);

        var json = await created.ReadJsonAsync();
        var data = json.GetProperty("data");
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replay.StatusCode));
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal("Section created", json.GetProperty("message").GetString());
        Assert.Equal(("EXP-1", "sales", "Export", "ordinary"), (data.Text("code"), data.Text("register_type"), data.Text("name"), data.Text("document_kind")));
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(10, (await world.Client.ReadDataAsync(SectionsRoot)).GetArrayLength());
    }

    [Fact]
    public async Task Store_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvsInvalid");

        using var empty = await world.Client.PostAsJsonAsync(SectionsRoot, new { });
        using var types = await world.Client.PostAsJsonAsync(SectionsRoot, new { register_type = 1, code = "a b", name = "x", is_active = "maybe" });
        using var taken = await world.Client.PostAsJsonAsync(SectionsRoot, new { register_type = "sales", code = "ven", name = "Again" });

        Assert.All(new[] { empty, types, taken }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var emptyKeys = await UsTaxTestSupport.UsTaxErrorKeysAsync(empty);
        Assert.Contains("register_type", emptyKeys);
        Assert.Contains("code", emptyKeys);
        Assert.Contains("name", emptyKeys);
        var typeKeys = await UsTaxTestSupport.UsTaxErrorKeysAsync(types);
        Assert.Contains("register_type", typeKeys);
        Assert.Contains("code", typeKeys);
        Assert.Contains("is_active", typeKeys);
        Assert.Equal(["code"], await UsTaxTestSupport.UsTaxErrorKeysAsync(taken));
    }

    [Fact]
    public async Task Update_RenamesAndDeactivatesOnlyInTheOwnTenant()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvsUpdate");
        using var other = await factory.SeedItalianVatWorldAsync("IvsOther");
        var id = await world.Client.SectionIdAsync("VEN");

        using var renamed = await world.Client.PutAsJsonAsync($"{SectionsRoot}/{id}", new { name = "Vendite", code = "ZZZ" });
        using var closed = await world.Client.PutAsJsonAsync($"{SectionsRoot}/{id}", new { is_active = false });
        using var invalid = await world.Client.PutAsJsonAsync($"{SectionsRoot}/{id}", new { name = (string?)null });
        using var foreign = await other.Client.PutAsJsonAsync($"{SectionsRoot}/{id}", new { name = "Stolen" });

        var first = await renamed.DataAsync();
        var second = await closed.DataAsync();
        Assert.Equal(("VEN", "Vendite", true), (first.Text("code"), first.Text("name"), first.GetProperty("is_active").GetBoolean()));
        Assert.Equal(("Vendite", false), (second.Text("name"), second.GetProperty("is_active").GetBoolean()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.NotFound), (invalid.StatusCode, foreign.StatusCode));
        Assert.Equal("italian_vat_section_not_found", (await foreign.ReadJsonAsync()).Code());
    }

    private static string[] Codes(JsonElement rows) => [.. rows.EnumerateArray().Select(r => r.GetProperty("code").GetString()!)];
}
