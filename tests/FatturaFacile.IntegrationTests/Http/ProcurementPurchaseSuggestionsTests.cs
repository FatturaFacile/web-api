// <copyright file="ProcurementPurchaseSuggestionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseSuggestionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ListsTheSuggestionsOfTheTenantByRequiredDayWithTheGridProtocol()
    {
        var world = await factory.SeedProcurementWorldAsync("SgIndex");
        var late = await factory.AddSuggestionAsync(world.Tenant, description: "Late", requiredInDays: 20);
        var early = await factory.AddSuggestionAsync(world.Tenant, description: "Early", requiredInDays: 2);
        var undated = await factory.AddSuggestionAsync(world.Tenant, description: "Undated");
        var closed = await factory.AddSuggestionAsync(world.Tenant, description: "Closed", dismissed: true);
        _ = await factory.AddSuggestionAsync(world.Foreign, description: "Foreign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(SuggestionsRoot);
        var open = await http.ReadDataAsync($"{SuggestionsRoot}?status=open");
        var dismissed = await http.ReadDataAsync($"{SuggestionsRoot}?status=dismissed");
        var paged = await http.ReadDataAsync($"{SuggestionsRoot}?per_page=2&page=2");
        var filtered = await http.ReadDataAsync($"{SuggestionsRoot}?filter[description][]=Early");

        var ids = all.EnumerateArray().Select(x => x.GetProperty("id").GetString()).ToList();
        Assert.Equal([early.ToString(), late.ToString()], ids.Take(2));
        Assert.Equal(new[] { closed.ToString(), undated.ToString() }.Order(StringComparer.Ordinal), ids.Skip(2).Order(StringComparer.Ordinal));
        Assert.Equal(3, open.GetArrayLength());
        Assert.Equal(closed.ToString(), Assert.Single(dismissed.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(2, paged.GetArrayLength());
        Assert.Equal(early.ToString(), Assert.Single(filtered.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(("Early", "10.0000", "open"), (open[0].GetProperty("description").GetString(), open[0].GetProperty("quantity").GetString(), open[0].GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Generate_WithoutADemandSourceCreatesNothing()
    {
        var world = await factory.SeedProcurementWorldAsync("SgGenerate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{SuggestionsRoot}/generate", new { }, HttpStatusCode.OK);

        Assert.Equal(0, data.GetArrayLength());
    }

    [Fact]
    public async Task Generate_ReplaysAnIdempotentRequest()
    {
        var world = await factory.SeedProcurementWorldAsync("SgIdempotent");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString();

        using var first = await PostIdempotentAsync(http, $"{SuggestionsRoot}/generate", key);
        using var replay = await PostIdempotentAsync(http, $"{SuggestionsRoot}/generate", key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Fact]
    public async Task Convert_OrdersTheSuggestionsPerSupplierAndLinksThem()
    {
        var world = await factory.SeedProcurementWorldAsync("SgConvert");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        var first = await factory.AddSuggestionAsync(world.Tenant, alpha, "Bolts", 4m, requiredInDays: 9);
        var second = await factory.AddSuggestionAsync(world.Tenant, alpha, "Nuts", 6m, requiredInDays: 3);
        var third = await factory.AddSuggestionAsync(world.Tenant, beta, "Washers", 1m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{SuggestionsRoot}/convert", new { suggestion_ids = new[] { first, second, third } }, HttpStatusCode.Created);

        var orders = data.EnumerateArray().ToList();
        Assert.Equal(2, orders.Count);
        var alphaOrder = orders.Single(o => string.Equals(o.GetProperty("supplier_id").GetString(), alpha.ToString(), StringComparison.Ordinal));
        Assert.Equal(("Generated from purchase suggestions", 2), (alphaOrder.GetProperty("notes").GetString(), alphaOrder.GetProperty("lines").GetArrayLength()));
        var alphaOrderId = Guid.Parse(alphaOrder.GetProperty("id").GetString()!);
        var (firstStatus, firstOrder) = await factory.SuggestionStateAsync(first);
        Assert.Equal("converted", firstStatus);
        Assert.Equal(alphaOrderId, firstOrder);
        Assert.Equal(alphaOrderId, (await factory.SuggestionStateAsync(second)).OrderId);
        Assert.Equal("converted", (await factory.SuggestionStateAsync(third)).Status);
    }

    [Fact]
    public async Task Convert_WithoutIdsIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("SgConvert422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.PostAsJsonAsync($"{SuggestionsRoot}/convert", new { });
        using var empty = await http.PostAsJsonAsync($"{SuggestionsRoot}/convert", new { suggestion_ids = Array.Empty<Guid>() });
        using var malformed = await http.PostAsJsonAsync($"{SuggestionsRoot}/convert", new { suggestion_ids = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Contains("suggestion_ids", await missing.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task Convert_UnknownForeignSupplierlessAndClosedSuggestionsAreRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("SgConvertBad");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var foreign = await factory.AddSuggestionAsync(world.Foreign, await factory.AddSupplierAsync(world.Foreign, "F"));
        var supplierless = await factory.AddSuggestionAsync(world.Tenant);
        var closed = await factory.AddSuggestionAsync(world.Tenant, alpha, dismissed: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var id in new[] { Guid.NewGuid(), foreign, supplierless, closed })
        {
            using var response = await http.PostAsJsonAsync($"{SuggestionsRoot}/convert", new { suggestion_ids = new[] { id } });

            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Contains("suggestion_ids", await response.ErrorKeysAsync());
        }

        Assert.Equal("dismissed", (await factory.SuggestionStateAsync(closed)).Status);
    }

    [Fact]
    public async Task Dismiss_ClosesAnOpenSuggestion()
    {
        var world = await factory.SeedProcurementWorldAsync("SgDismiss");
        var suggestion = await factory.AddSuggestionAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{SuggestionsRoot}/{suggestion}/dismiss", new { }, HttpStatusCode.OK);

        Assert.Equal("dismissed", data.GetProperty("status").GetString());
        Assert.Equal("dismissed", (await factory.SuggestionStateAsync(suggestion)).Status);
    }

    [Fact]
    public async Task Dismiss_AClosedSuggestionIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("SgDismissTwice");
        var suggestion = await factory.AddSuggestionAsync(world.Tenant, dismissed: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{SuggestionsRoot}/{suggestion}/dismiss", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("status", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Dismiss_UnknownAndForeignSuggestionsAreRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("SgDismiss404");
        var foreign = await factory.AddSuggestionAsync(world.Foreign);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.PostAsJsonAsync($"{SuggestionsRoot}/{Guid.NewGuid()}/dismiss", new { });
        using var other = await http.PostAsJsonAsync($"{SuggestionsRoot}/{foreign}/dismiss", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(PurchaseSuggestionStatuses.Open, (await factory.SuggestionStateAsync(foreign)).Status);
    }

    private static Task<HttpResponseMessage> PostIdempotentAsync(HttpClient client, string path, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(new { }) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }
}
