// <copyright file="LedgerFecTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFecTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Export_ReturnsTheTabSeparatedFileOfThePostedEntries()
    {
        var (http, seed) = await SetUpAsync("FecExport");
        using var client = http;

        using var response = await client.GetAtAsync($"{FecRoot}/export?fiscal_year_id={seed.Year}");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var rows = Encoding.UTF8.GetString(bytes).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var cells = rows.Skip(1).Select(r => r.Split('\t')).ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.EndsWith("FEC20261231.txt", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
        Assert.NotEqual(0xEF, bytes[0]);
        Assert.StartsWith("JournalCode\tJournalLib\tEcritureNum\tEcritureDate\tCompteNum", rows[0], StringComparison.Ordinal);
        Assert.Equal(7, rows.Length);
        Assert.All(cells, c => Assert.Equal(18, c.Length));
        Assert.Equal(["20260105", "20260105", "20260110", "20260110", "20260115", "20260115"], cells.Select(c => c[3]));
        Assert.Equal(["1100", "3000", "1100", "4000", "6000", "1100"], cells.Select(c => c[4]));
        Assert.Equal(("1000,00", "0,00"), (cells[0][11], cells[0][12]));
        Assert.Equal(("0,00", "1000,00"), (cells[1][11], cells[1][12]));
    }

    [Fact]
    public async Task Export_OfAYearWithoutPostingsWritesOnlyTheHeader()
    {
        var world = await factory.SeedLedgerWorldAsync("FecEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await client.CreateFiscalYearAsync(2026);

        using var response = await client.GetAtAsync($"{FecRoot}/export?fiscal_year_id={year.Id()}");
        var rows = (await response.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(rows);
    }

    [Fact]
    public async Task Export_RejectsAMissingOrMalformedYearWith422AndAnUnknownYearWith404()
    {
        var (http, _) = await SetUpAsync("FecInvalid");
        using var client = http;

        using var missing = await client.GetAtAsync($"{FecRoot}/export");
        using var malformed = await client.GetAtAsync($"{FecRoot}/export?fiscal_year_id=nope");
        using var unknown = await client.GetAtAsync($"{FecRoot}/export?fiscal_year_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fiscal_year_id", out _));
        Assert.True((await malformed.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fiscal_year_id", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Export_DoesNotShowTheYearOfAnotherTenant()
    {
        var (http, seed) = await SetUpAsync("FecIsolation");
        using var client = http;
        var other = await factory.SeedLedgerWorldAsync("FecIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var foreign = await otherHttp.GetAtAsync($"{FecRoot}/export?fiscal_year_id={seed.Year}");

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsAuthenticationTheLedgerModuleAndAccountingAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("FecAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(owner);
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{FecRoot}/export?fiscal_year_id={seed.Year}";

        using var anonymousRead = await anonymous.GetAtAsync(path);
        using var deniedRead = await denied.GetAtAsync(path);
        using var readerRead = await reader.GetAtAsync(path);
        using var ownerRead = await owner.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerRead.StatusCode);
    }

    private async Task<(HttpClient Client, StatementsSeed Seed)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await StatementsSeed.SeedAsync(http));
    }
}
