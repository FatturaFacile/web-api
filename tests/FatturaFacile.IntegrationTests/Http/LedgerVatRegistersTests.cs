// <copyright file="LedgerVatRegistersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerVatRegistersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string March = "?from=2026-03-01&to=2026-03-31";

    [Fact]
    public async Task Show_ListsTheSalesRegisterWithItsTotals()
    {
        using var world = await factory.SeedVatWorldAsync("VrSales");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostSaleAsync(world, "2026-03-20", 500m, 10m);
        _ = await factory.PostSaleAsync(world, "2026-04-02", 700m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/sales" + March);
        var json = await response.ReadJsonAsync();
        var lines = json.GetProperty("data");
        var totals = json.GetProperty("totals");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["2026-03-10", "2026-03-20"], lines.EnumerateArray().Select(l => l.GetProperty("posting_date").GetString()));
        Assert.Equal((1000d, 220d, 22d, "2200"), (lines[0].GetProperty("taxable_amount").GetDouble(), lines[0].GetProperty("vat_amount").GetDouble(), lines[0].GetProperty("vat_rate").GetDouble(), lines[0].GetProperty("account_code").GetString()));
        Assert.Equal((2, 1500d, 270d), (totals.GetProperty("count").GetInt32(), totals.GetProperty("taxable_amount").GetDouble(), totals.GetProperty("vat_amount").GetDouble()));
    }

    [Fact]
    public async Task Show_ListsThePurchasesRegister()
    {
        using var world = await factory.SeedVatWorldAsync("VrPurchases");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/purchases" + March + "&format=json");
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((500d, 110d), (json.GetProperty("data")[0].GetProperty("taxable_amount").GetDouble(), json.GetProperty("totals").GetProperty("vat_amount").GetDouble()));
    }

    [Fact]
    public async Task Show_DownloadsACsvFileWhenAsked()
    {
        using var world = await factory.SeedVatWorldAsync("VrCsv");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/sales" + March + "&format=csv");
        var text = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("text/csv", "vat-register-sales-2026-03-01-2026-03-31.csv"), (response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentDisposition?.FileName));
        Assert.StartsWith("date,entry_number,account,description,vat_rate,taxable_amount,vat_amount", text, StringComparison.Ordinal);
        Assert.Contains("total,,,,,1000.00,220.00", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Show_WithoutVatSettingsReadsTheStandardAccounts()
    {
        using var world = await factory.SeedVatWorldAsync("VrNoSettings", configureSettings: false);
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/sales" + March);
        var json = await response.ReadJsonAsync();

        Assert.Equal(1, json.GetProperty("data").GetArrayLength());
        Assert.Equal(1, json.GetProperty("totals").GetProperty("count").GetInt32());
    }

    [Fact]
    public async Task Show_AnUnknownRegisterIsNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("VrUnknown");

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/cash" + March);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("", "from,to")]
    [InlineData("?from=2026-03-01", "to")]
    [InlineData("?from=2026-03-31&to=2026-03-01", "to")]
    [InlineData("?from=01/03/2026&to=2026-03-31", "from")]
    [InlineData("?from=2026-03-01&to=2026-03-31&format=xml", "format")]
    public async Task Show_RejectsAnInvalidPeriodOrFormatWith422(string query, string fields)
    {
        using var world = await factory.SeedVatWorldAsync("VrInvalid" + fields.Replace(",", string.Empty, StringComparison.Ordinal) + query.Length.ToString(CultureInfo.InvariantCulture));

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/sales" + query);
        var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(fields.Split(','), keys);
    }

    [Fact]
    public async Task Show_OnlyListsTheLinesOfTheTenant()
    {
        using var world = await factory.SeedVatWorldAsync("VrIsolation");
        using var other = await factory.SeedVatWorldAsync("VrIsolationOther");
        _ = await factory.PostSaleAsync(other, "2026-03-10", 1000m);

        using var response = await world.Client.GetAtAsync(VatRegistersRoot + "/sales" + March);
        var json = await response.ReadJsonAsync();

        Assert.Equal(JsonValueKind.Array, json.GetProperty("data").ValueKind);
        Assert.Equal(0, json.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Show_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("VrAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const string path = VatRegistersRoot + "/sales" + March;

        using var anonymousRead = await anonymous.GetAtAsync(path);
        using var deniedRead = await denied.GetAtAsync(path);
        using var readerRead = await reader.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
    }
}
