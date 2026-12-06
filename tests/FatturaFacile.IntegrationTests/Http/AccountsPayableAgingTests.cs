// <copyright file="AccountsPayableAgingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayableAgingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ap = "/api/v1/accounts-payable";

    [Fact]
    public async Task Aging_ReportsTheBucketsTheTotalsAndTheDetailByDefault()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiAgAging");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var overdue = await ReadDataAsync(http, Ap + "/aging?currency=EUR&as_of=2026-12-01");

        Assert.Equal(("2026-12-01", "EUR"), (overdue.GetProperty("as_of").GetString(), overdue.GetProperty("currency").GetString()));
        Assert.Contains("EUR", overdue.GetProperty("available_currencies").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(5, overdue.GetProperty("buckets").GetArrayLength());
        var summary = overdue.GetProperty("summary");
        Assert.Equal(("366.00", "366.00", "0.00", "0.00"), (summary.GetProperty("total_open").GetString(), summary.GetProperty("total_overdue").GetString(), summary.GetProperty("credit_notes").GetString(), summary.GetProperty("held_total").GetString()));
        Assert.Equal((2, "366.00", "366.00", 1), (summary.GetProperty("items_count").GetInt32(), summary.GetProperty("net_total").GetString(), summary.GetProperty("over_90").GetString(), summary.GetProperty("suppliers_count").GetInt32()));
        Assert.Equal("366.00", summary.GetProperty("buckets").GetProperty("over_90").GetString());
        var supplier = Assert.Single(overdue.GetProperty("suppliers").EnumerateArray());
        Assert.Equal(world.Supplier.ToString(), supplier.GetProperty("supplier_id").GetString());
        Assert.StartsWith("Supplier ", supplier.GetProperty("supplier_name").GetString(), StringComparison.Ordinal);
        Assert.Equal(2, supplier.GetProperty("items_count").GetInt32());
        var line = supplier.GetProperty("items")[0];
        Assert.Equal(("invoice", "over_90", "122.00", "open", false), (line.GetProperty("kind").GetString(), line.GetProperty("bucket").GetString(), line.GetProperty("amount").GetString(), line.GetProperty("status").GetString(), line.GetProperty("on_hold").GetBoolean()));
    }

    [Fact]
    public async Task Aging_HonoursTheDetailAsOfSupplierAndCurrencyFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiAgFilters");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await ReadDataAsync(http, Ap + "/open-items")).EnumerateArray().First().Id();
        using var held = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/block", new { reason = "Missing documents" });

        var withoutDetail = await ReadDataAsync(http, Ap + "/aging?currency=EUR&detail=false");
        var early = await ReadDataAsync(http, Ap + "/aging?currency=EUR&as_of=2026-03-01");
        var bySupplier = await ReadDataAsync(http, $"{Ap}/aging?currency=EUR&supplier_id={world.Supplier}");
        var inChf = await ReadDataAsync(http, Ap + "/aging?currency=chf");

        Assert.Equal(HttpStatusCode.OK, held.StatusCode);
        Assert.Equal(0, Assert.Single(withoutDetail.GetProperty("suppliers").EnumerateArray()).GetProperty("items").GetArrayLength());
        Assert.Equal("122.00", withoutDetail.GetProperty("summary").GetProperty("held_total").GetString());
        Assert.Equal(("366.00", "0.00"), (early.GetProperty("summary").GetProperty("total_open").GetString(), early.GetProperty("summary").GetProperty("total_overdue").GetString()));
        Assert.Equal(2, Assert.Single(bySupplier.GetProperty("suppliers").EnumerateArray()).GetProperty("items").GetArrayLength());
        Assert.Equal(("CHF", "0.00", JsonValueKind.Array), (inChf.GetProperty("currency").GetString(), inChf.GetProperty("summary").GetProperty("total_open").GetString(), inChf.GetProperty("suppliers").ValueKind));
        Assert.Equal(0, inChf.GetProperty("suppliers").GetArrayLength());
    }

    [Fact]
    public async Task Aging_RejectsInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiAgBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Ap + "/aging?as_of=soon&supplier_id=abc&currency=EU&detail=maybe&locale=xx");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "as_of", "supplier_id", "currency", "detail", "locale" })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Theory]
    [InlineData("xlsx")]
    [InlineData("pdf")]
    public async Task Export_AnswersServiceUnavailableUntilARendererIsInstalled(string format)
    {
        var world = await factory.SeedPayablesWorldAsync("ApiAgExport", invoices: 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{Ap}/aging/export/{format}?currency=EUR&locale=it&detail=true");
        using var withUserLocale = await http.GetAtAsync($"{Ap}/aging/export/{format}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, withUserLocale.StatusCode);
    }

    [Theory]
    [InlineData("xlsx")]
    [InlineData("pdf")]
    public async Task Export_RejectsInvalidFilters(string format)
    {
        var world = await factory.SeedPayablesWorldAsync("ApiAgExportBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await http.GetAtAsync($"{Ap}/aging/export/{format}?as_of=soon");
        using var csv = await http.GetAtAsync(Ap + "/aging/export/csv");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, csv.StatusCode);
    }
}
