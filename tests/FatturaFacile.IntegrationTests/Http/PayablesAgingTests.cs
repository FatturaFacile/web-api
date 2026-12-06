// <copyright file="PayablesAgingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PayablesAgingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Aging_BucketsTheOpenInvoicesBySupplier()
    {
        var world = await factory.SeedPayablesWorldAsync("ApgAging");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var overdue = await ReadDataAsync(http, Root + "/aging?currency=EUR&as_of=2026-12-01&detail=true");
        var early = await ReadDataAsync(http, Root + "/aging?currency=EUR&as_of=2026-03-01&detail=false");
        var bySupplier = await ReadDataAsync(http, $"{Root}/aging?currency=EUR&supplier_id={world.Supplier}&locale=de");
        var inChf = await ReadDataAsync(http, Root + "/aging");

        Assert.Equal(("EUR", 366m, 366m), (overdue.GetProperty("currency").GetString(), overdue.GetProperty("total_open").AsDecimal(), overdue.GetProperty("total_overdue").AsDecimal()));
        var supplier = Assert.Single(overdue.GetProperty("suppliers").EnumerateArray());
        Assert.Equal((world.Supplier.ToString(), 2), (supplier.GetProperty("supplier_id").GetString(), supplier.GetProperty("items").GetInt32()));
        Assert.True(overdue.GetProperty("buckets").GetArrayLength() > 0);
        Assert.Equal((366m, 0m), (early.GetProperty("total_open").AsDecimal(), early.GetProperty("total_overdue").AsDecimal()));
        Assert.Equal(366m, bySupplier.GetProperty("total_open").AsDecimal());
        Assert.Equal(("CHF", 0m), (inChf.GetProperty("currency").GetString(), inChf.GetProperty("total_open").AsDecimal()));
        Assert.Contains("EUR", inChf.GetProperty("available_currencies").EnumerateArray().Select(c => c.GetString()));
    }

    [Fact]
    public async Task Aging_RejectsInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApgAgingBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Root + "/aging?as_of=soon&supplier_id=abc&currency=EU&detail=maybe&locale=xx");
        var body = await response.ReadJsonAsync();
        using var summary = await http.GetAtAsync(Root + "/items/summary?currency=EU");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "as_of", "supplier_id", "currency", "detail", "locale" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, summary.StatusCode);
    }

    [Theory]
    [InlineData("xlsx")]
    [InlineData("pdf")]
    public async Task Export_AnswersServiceUnavailableUntilARendererIsInstalled(string format)
    {
        var world = await factory.SeedPayablesWorldAsync("ApgExport", invoices: 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{Root}/aging/export/{format}?currency=EUR&locale=it&detail=true");
        using var withUserLocale = await http.GetAtAsync($"{Root}/aging/export/{format}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, withUserLocale.StatusCode);
    }

    [Fact]
    public async Task Export_RejectsUnknownFormatsAndInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApgExportBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var csv = await http.GetAtAsync(Root + "/aging/export/csv");
        using var invalid = await http.GetAtAsync(Root + "/aging/export/pdf?as_of=soon");

        Assert.Equal(HttpStatusCode.NotFound, csv.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }
}
