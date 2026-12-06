// <copyright file="LedgerJournalBookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerJournalBookTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Export_ReturnsTheCsvOfThePostedJournals()
    {
        var world = await factory.SeedLedgerWorldAsync("JbExport");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-04-02");
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-04-03", status: "draft");

        using var response = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={accounts.Year}");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var rows = Encoding.UTF8.GetString(bytes).TrimStart((char)0xFEFF).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("libro-giornale-FY2026.csv", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        Assert.Equal(5, rows.Length);
        Assert.StartsWith("\"journal_number\";\"posting_date\"", rows[0], StringComparison.Ordinal);
        Assert.StartsWith("\"1\";\"2026-03-31\"", rows[1], StringComparison.Ordinal);
        Assert.StartsWith("\"2\";\"2026-04-02\"", rows[3], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_FiltersByDates()
    {
        var world = await factory.SeedLedgerWorldAsync("JbDates");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-04-02");

        using var response = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={accounts.Year}&from=2026-04-01&to=2026-04-30");
        var rows = (await response.Content.ReadAsStringAsync()).TrimStart((char)0xFEFF).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, rows.Length);
        Assert.Contains("2026-04-02", rows[1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_RejectsInvalidQueriesWith422AndAnUnknownYearWith404()
    {
        var world = await factory.SeedLedgerWorldAsync("JbInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);

        using var missing = await http.GetAtAsync($"{JournalBookRoot}/export");
        using var malformed = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id=nope&from=01/02/2026&to=later");
        using var backwards = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={accounts.Year}&from=2026-04-01&to=2026-03-01");
        using var unknown = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={Guid.NewGuid()}");

        Assert.All(new[] { missing, malformed, backwards }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fiscal_year_id", out _));
        Assert.Equal(["fiscal_year_id", "from", "to"], (await malformed.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await backwards.ReadJsonAsync()).GetProperty("errors").TryGetProperty("to", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Export_DoesNotShowTheYearOfAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("JbIsolation");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.SeedLedgerWorldAsync("JbIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var theirs = await LedgerJournalsTests.SeedAsync(otherHttp);

        using var response = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={theirs.Year}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Export_IsLimitedByAuthenticationAndModulePermissionButOpenToTheReadOnlyRole()
    {
        var world = await factory.SeedLedgerWorldAsync("JbAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(owner);
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var url = $"{JournalBookRoot}/export?fiscal_year_id={accounts.Year}";

        using var anonymousExport = await anonymous.GetAtAsync(url);
        using var deniedExport = await denied.GetAtAsync(url);
        using var readerExport = await reader.GetAtAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedExport.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerExport.StatusCode);
    }
}
