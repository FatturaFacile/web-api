// <copyright file="VatPeriodSettlementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatPeriodTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class VatPeriodSettlementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preview_CalculatesThePeriodWithoutStoringIt()
    {
        using var world = await factory.SeedVatWorldAsync("VpPreview");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);

        using var response = await world.Client.PostAsJsonAsync(VatPeriodSettlementsRoot + "/preview", new { period_type = "monthly", year = 2026, period = 3 });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var list = await world.Client.ReadDataAsync(VatPeriodSettlementsRoot);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("2026-03", 220d), (data.GetProperty("settlement_period").GetString(), data.GetProperty("output_vat_amount").GetDouble()));
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Store_LocksThePeriodWithItsCalculation()
    {
        using var world = await factory.SeedVatWorldAsync("VpStore");
        await factory.SetCountryAsync(world.World.Tenant, "IT", "EUR");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);

        using var response = await world.Client.PostAsJsonAsync(VatPeriodSettlementsRoot, new { period_type = "monthly", year = 2026, period = 3 });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("VAT period locked successfully", json.GetProperty("message").GetString());
        Assert.Equal(("IT", "monthly", "2026-03-01", "2026-03-31", "LOCKED", "220.00"), (data.GetProperty("jurisdiction").GetString(), data.GetProperty("period_type").GetString(), data.GetProperty("period_from").GetString(), data.GetProperty("period_to").GetString(), data.GetProperty("status").GetString(), data.GetProperty("payable_amount").GetString()));
        Assert.Equal(220d, data.GetProperty("calculation").GetProperty("output_vat_amount").GetDouble());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("locked_at").ValueKind);
    }

    [Fact]
    public async Task Store_LinksTheTaxSettlementOfTheSamePeriod()
    {
        using var world = await factory.SeedVatWorldAsync("VpLink");
        var settlement = await world.Client.CalculateMonthAsync(3);

        var period = await world.Client.LockMonthAsync(3);

        Assert.Equal(settlement.Id(), period.GetProperty("vat_settlement_id").GetString());
    }

    [Fact]
    public async Task Store_APeriodLockedAlreadyIsRefusedWith422()
    {
        using var world = await factory.SeedVatWorldAsync("VpTwice");
        _ = await world.Client.LockMonthAsync(3);

        using var again = await world.Client.PostAsJsonAsync(VatPeriodSettlementsRoot, new { period_type = "monthly", year = 2026, period = 3 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(["period"], await ErrorKeysAsync(again));
    }

    [Theory]
    [InlineData("")]
    [InlineData("/preview")]
    public async Task Store_AndPreview_RejectInvalidBodiesWith422(string suffix)
    {
        using var world = await factory.SeedVatWorldAsync("VpInvalid" + suffix.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
        var path = VatPeriodSettlementsRoot + suffix;

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var ranges = await world.Client.PostAsJsonAsync(path, new { period_type = "weekly", year = 1999, period = 13 });
        using var quarter = await world.Client.PostAsJsonAsync(path, new { period_type = "quarterly", year = 2026, period = 5 });
        using var types = await world.Client.PostAsJsonAsync(path, new { period_type = 1, year = "x", period = "y" });

        Assert.All(new[] { empty, ranges, quarter, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["period", "period_type", "year"], await ErrorKeysAsync(empty));
        Assert.Equal(["period", "period_type", "year"], await ErrorKeysAsync(ranges));
        Assert.Equal(["period"], await ErrorKeysAsync(quarter));
        Assert.Equal(["period", "period_type", "year"], await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Index_ListsThePeriodsLatestFirstWithoutTheCalculation()
    {
        using var world = await factory.SeedVatWorldAsync("VpIndex");
        _ = await world.Client.LockMonthAsync(3);
        _ = await world.Client.LockMonthAsync(4);

        var list = await world.Client.ReadDataAsync(VatPeriodSettlementsRoot);

        Assert.Equal(["2026-04-01", "2026-03-01"], list.EnumerateArray().Select(p => p.GetProperty("period_from").GetString()));
        Assert.All(list.EnumerateArray(), p => Assert.False(p.TryGetProperty("calculation", out _)));
    }

    [Fact]
    public async Task Show_ReturnsThePeriodWithItsCalculationAndAMissingOneIsNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("VpShow");
        var period = await world.Client.LockMonthAsync(3);

        using var show = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{period.Id()}");
        using var missing = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{Guid.NewGuid()}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal((period.Id(), JsonValueKind.Object), (data.Id(), data.GetProperty("calculation").ValueKind));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ExportPdf_DownloadsAPdf()
    {
        using var world = await factory.SeedVatWorldAsync("VpPdf");
        var period = await world.Client.LockMonthAsync(3);

        using var response = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{period.Id()}/export-pdf");
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportXml_DownloadsTheXmlOfThePeriod()
    {
        using var world = await factory.SeedVatWorldAsync("VpXml");
        var period = await world.Client.LockMonthAsync(3);

        using var response = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{period.Id()}/export-xml");
        var root = XDocument.Parse(await response.Content.ReadAsStringAsync()).Root!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("VatSettlementPeriod", "LOCKED"), (root.Name.LocalName, root.Element("Status")!.Value));
    }

    [Fact]
    public async Task Exports_OfAMissingPeriodAreNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("VpExportMissing");

        using var pdf = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{Guid.NewGuid()}/export-pdf");
        using var xml = await world.Client.GetAtAsync($"{VatPeriodSettlementsRoot}/{Guid.NewGuid()}/export-xml");

        Assert.Equal([HttpStatusCode.NotFound, HttpStatusCode.NotFound], [pdf.StatusCode, xml.StatusCode]);
    }

    private static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}
