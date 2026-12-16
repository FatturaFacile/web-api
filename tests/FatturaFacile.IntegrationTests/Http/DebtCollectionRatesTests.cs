// <copyright file="DebtCollectionRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The late-payment interest rate periods: the statutory defaults, the rates of the company and the refusals.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionRatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/debt-collection/interest-rates";

    [Fact]
    public async Task Rates_ListTheStatutoryDefaults_NewestFirst()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcRateList");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var all = await reader.GetAtAsync(Root);
        using var swiss = await reader.GetAtAsync($"{Root}?jurisdiction=CH");
        using var italian = await reader.GetAtAsync($"{Root}?jurisdiction=IT");
        using var unknown = await reader.GetAtAsync($"{Root}?jurisdiction=FR");
        using var denied = await member.GetAtAsync(Root);

        var swissRows = (await swiss.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var italianRows = (await italian.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(swissRows.Count + italianRows.Count, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(swissRows.Count + italianRows.Count, (await unknown.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var statutory = Assert.Single(swissRows);
        Assert.Equal(("statutory_ch", 5m, 0m, "1912-01-01", true), (Text(statutory, "kind"), statutory.GetProperty("base_rate_percent").AsDecimal(), statutory.GetProperty("markup_percent").AsDecimal(), Text(statutory, "effective_from"), statutory.GetProperty("is_global").GetBoolean()));
        Assert.Equal("2026-01-01", Text(italianRows[0], "effective_from"));
        Assert.Equal(JsonValueKind.Null, italianRows[0].GetProperty("effective_to").ValueKind);
        Assert.Equal(8m, italianRows[0].GetProperty("markup_percent").AsDecimal());
        Assert.Equal("2025-12-31", Text(italianRows[1], "effective_to"));
        Assert.Equal("D.Lgs. 231/2002", Text(italianRows[0], "notes"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Rate_OfTheCompany_IsAddedChangedAndDeleted_WhileTheDefaultsStayReadOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcRateCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var defaults = await client.GetAtAsync($"{Root}?jurisdiction=CH");
        var global = (await defaults.ReadJsonAsync()).GetProperty("data")[0].Id();

        using var created = await client.PostAsJsonAsync(Root, new { jurisdiction = "CH", base_rate_percent = 6.5m, effective_from = "2026-01-01", notes = "Contract" });
        var rate = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{rate.Id()}";
        using var changed = await client.PutAsJsonAsync(path, new { jurisdiction = "IT", kind = "ecb_it", base_rate_percent = 1m, markup_percent = 8m, effective_from = "2026-01-01", effective_to = "2026-06-30" });
        using var listed = await client.GetAtAsync($"{Root}?jurisdiction=IT");
        using var readOnlyChange = await client.PutAsJsonAsync($"{Root}/{global}", new { jurisdiction = "CH", base_rate_percent = 9m, effective_from = "2026-01-01" });
        using var readOnlyDelete = await client.DeleteAtAsync($"{Root}/{global}");
        using var deleted = await client.DeleteAtAsync(path);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var changeMissing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { jurisdiction = "CH", base_rate_percent = 1m, effective_from = "2026-01-01" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("CH", "statutory_ch", 6.5m, 0m, false, "Contract"), (Text(rate, "jurisdiction"), Text(rate, "kind"), rate.GetProperty("base_rate_percent").AsDecimal(), rate.GetProperty("markup_percent").AsDecimal(), rate.GetProperty("is_global").GetBoolean(), Text(rate, "notes")));
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var own = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => !r.GetProperty("is_global").GetBoolean());
        Assert.Equal(("ecb_it", 1m, "2026-06-30"), (Text(own, "kind"), own.GetProperty("base_rate_percent").AsDecimal(), Text(own, "effective_to")));
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyChange.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeMissing.StatusCode);
    }

    [Fact]
    public async Task Rate_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcRateRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { jurisdiction = "FR", kind = "contractual", base_rate_percent = 101m, markup_percent = -1m, effective_from = "2026-02-01", effective_to = "2026-01-01", notes = new string('n', 501) });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { jurisdiction = "IT", base_rate_percent = "high", effective_from = "01/02/2026", effective_to = 5 });
        using var tooLow = await client.PostAsJsonAsync(Root, new { jurisdiction = "IT", base_rate_percent = -6m, effective_from = "2026-01-01" });
        using var readerWrites = await reader.PostAsJsonAsync(Root, new { jurisdiction = "IT", base_rate_percent = 1m, effective_from = "2026-01-01" });

        (await empty.ReadJsonAsync()).AssertErrors("jurisdiction", "base_rate_percent", "effective_from");
        (await invalid.ReadJsonAsync()).AssertErrors("jurisdiction", "kind", "base_rate_percent", "markup_percent", "effective_to", "notes");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("base_rate_percent", "effective_from", "effective_to");
        (await tooLow.ReadJsonAsync()).AssertErrors("base_rate_percent");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
