// <copyright file="AccountingGeneralLedgerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CountryReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountingGeneralLedgerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ListsTheLinesOfThePostedJournalsWithTotalsAndPagination()
    {
        using var world = await SeedAsync("GlIndex");

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates);
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var entries = data.GetProperty("entries");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal("General ledger retrieved successfully", json.GetProperty("message").GetString());
        Assert.Equal(6, entries.GetArrayLength());
        Assert.Equal(["2026-03-10", "2026-03-10", "2026-03-10", "2026-03-12", "2026-03-12", "2026-03-12"], entries.EnumerateArray().Select(e => e.GetProperty("date").GetString()));
        Assert.Equal(("1100", 1220d, 0d), (entries[0].GetProperty("account_code").GetString(), entries[0].GetProperty("debit").GetDouble(), entries[0].GetProperty("credit").GetDouble()));
        Assert.Equal((6, 1830d, 1830d, 0d), (data.GetProperty("totals").GetProperty("count").GetInt32(), data.GetProperty("totals").GetProperty("debit").GetDouble(), data.GetProperty("totals").GetProperty("credit").GetDouble(), data.GetProperty("totals").GetProperty("balance").GetDouble()));
        Assert.Equal((1, 50, 6, 1), (data.GetProperty("pagination").GetProperty("page").GetInt32(), data.GetProperty("pagination").GetProperty("per_page").GetInt32(), data.GetProperty("pagination").GetProperty("total_entries").GetInt32(), data.GetProperty("pagination").GetProperty("last_page").GetInt32()));
    }

    [Fact]
    public async Task Index_CutsPagesAndKeepsTheTotalsOfTheWholeListing()
    {
        using var world = await SeedAsync("GlPages");

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates + "&per_page=4&page=2");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(2, data.GetProperty("entries").GetArrayLength());
        Assert.Equal(6, data.GetProperty("totals").GetProperty("count").GetInt32());
        Assert.Equal((2, 4, 6, 2), (data.GetProperty("pagination").GetProperty("page").GetInt32(), data.GetProperty("pagination").GetProperty("per_page").GetInt32(), data.GetProperty("pagination").GetProperty("total_entries").GetInt32(), data.GetProperty("pagination").GetProperty("last_page").GetInt32()));
    }

    [Fact]
    public async Task Index_FiltersByAccountSourceAndFormatsTheDate()
    {
        using var world = await SeedAsync("GlFilters");

        using var byAccount = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates + "&account_code=4000&date_format=european");
        using var invoices = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates + "&source=invoices");
        using var all = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates + "&source=all");
        var account = (await byAccount.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(["10/03/2026"], account.GetProperty("entries").EnumerateArray().Select(e => e.GetProperty("date").GetString()));
        Assert.Equal(0, (await invoices.ReadJsonAsync()).GetProperty("data").GetProperty("entries").GetArrayLength());
        Assert.Equal(6, (await all.ReadJsonAsync()).GetProperty("data").GetProperty("entries").GetArrayLength());
    }

    [Fact]
    public async Task Index_OnlyListsTheLinesOfTheTenant()
    {
        using var world = await factory.SeedVatWorldAsync("GlIsolation");
        using var other = await SeedAsync("GlIsolationOther");

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + MarchDates);

        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("entries").GetArrayLength());
    }

    [Theory]
    [InlineData("", "from_date,to_date")]
    [InlineData("?from_date=2026-03-01", "to_date")]
    [InlineData("?from_date=2026-03-31&to_date=2026-03-01", "to_date")]
    [InlineData("?from_date=01/03/2026&to_date=2026-03-31", "from_date")]
    [InlineData(MarchDates + "&account_code=bad%20code", "account_code")]
    [InlineData(MarchDates + "&source=cash", "source")]
    [InlineData(MarchDates + "&date_format=us", "date_format")]
    [InlineData(MarchDates + "&page=0", "page")]
    [InlineData(MarchDates + "&page=abc", "page")]
    [InlineData(MarchDates + "&per_page=501", "per_page")]
    public async Task Index_RejectsInvalidInputWith422(string query, string fields)
    {
        using var world = await factory.SeedVatWorldAsync("GlInvalid" + Math.Abs(query.GetHashCode(StringComparison.Ordinal)).ToString(CultureInfo.InvariantCulture));

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + query);
        var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(fields.Split(','), keys);
    }

    [Theory]
    [InlineData("")]
    [InlineData("&format=csv")]
    public async Task Export_DownloadsACsvFileByDefault(string extra)
    {
        using var world = await SeedAsync("GlCsv" + extra.Length.ToString(CultureInfo.InvariantCulture));

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + "/export" + MarchDates + extra);
        var text = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("text/csv", "general-ledger-2026-03-01-2026-03-31.csv"), (response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentDisposition?.FileName));
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.StartsWith("date,entry_number,source,account_code,account_name,description,debit,credit", text, StringComparison.Ordinal);
        Assert.Contains("total,,,,,,1830.00,1830.00", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_ReturnsTheListingAsJsonWhenAsked()
    {
        using var world = await SeedAsync("GlJson");

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + "/export" + MarchDates + "&format=json&date_format=european&account_code=1100");
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("General ledger retrieved successfully", json.GetProperty("message").GetString());
        Assert.Equal(["10/03/2026"], data.GetProperty("entries").EnumerateArray().Select(e => e.GetProperty("date").GetString()));
        Assert.Equal((1, 1220d, 0d, 1220d), (data.GetProperty("totals").GetProperty("count").GetInt32(), data.GetProperty("totals").GetProperty("debit").GetDouble(), data.GetProperty("totals").GetProperty("credit").GetDouble(), data.GetProperty("totals").GetProperty("balance").GetDouble()));
    }

    [Theory]
    [InlineData("", "from_date,to_date")]
    [InlineData(MarchDates + "&format=xml", "format")]
    [InlineData(MarchDates + "&source=cash", "source")]
    public async Task Export_RejectsInvalidInputWith422(string query, string fields)
    {
        using var world = await factory.SeedVatWorldAsync("GlExportInvalid" + Math.Abs(query.GetHashCode(StringComparison.Ordinal)).ToString(CultureInfo.InvariantCulture));

        using var response = await world.Client.GetAtAsync(AccountingLedgerRoot + "/export" + query);
        var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(fields.Split(','), keys);
    }

    [Theory]
    [InlineData("")]
    [InlineData("/export")]
    public async Task Access_NeedsAuthenticationAndTheLedgerModule(string suffix)
    {
        var world = await factory.SeedLedgerWorldAsync("GlAccess" + suffix.Length.ToString(CultureInfo.InvariantCulture));
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = AccountingLedgerRoot + suffix + MarchDates;

        using var anonymousRead = await anonymous.GetAtAsync(path);
        using var deniedRead = await denied.GetAtAsync(path);
        using var readerRead = await reader.GetAtAsync(path);
        using var ownerRead = await owner.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerRead.StatusCode);
    }

    [Fact]
    public async Task Reads_HonourAnIdempotencyKeyHeaderLikeAnyOtherRequest()
    {
        using var world = await SeedAsync("GlIdempotency");
        using var first = new HttpRequestMessage(HttpMethod.Get, AccountingLedgerRoot + MarchDates);
        first.Headers.Add("Idempotency-Key", "gl-read-1");
        using var second = new HttpRequestMessage(HttpMethod.Get, AccountingLedgerRoot + MarchDates);
        second.Headers.Add("Idempotency-Key", "gl-read-1");

        using var one = await world.Client.SendAsync(first);
        using var two = await world.Client.SendAsync(second);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (one.StatusCode, two.StatusCode));
        Assert.Equal(6, (await two.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("count").GetInt32());
    }

    private async Task<VatWorld> SeedAsync(string label)
    {
        var world = await factory.SeedVatWorldAsync(label);
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);
        _ = await factory.PostSaleAsync(world, "2026-04-02", 700m);
        return world;
    }
}
