// <copyright file="LedgerAuditTrailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAuditTrailTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string Yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private static readonly string Tomorrow = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task Export_ReturnsTheCsvOfTheJournalEventsByDefault()
    {
        var (http, _) = await SetUpAsync("AtCsv");
        using var client = http;

        using var response = await client.GetAtAsync($"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var rows = Encoding.UTF8.GetString(bytes).TrimStart((char)0xFEFF).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.Contains($"audit-trail-{Yesterday}-{Tomorrow}.csv", response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        Assert.Equal(7, rows.Length);
        Assert.StartsWith("\"occurred_at\";\"event\";\"user_id\"", rows[0], StringComparison.Ordinal);
        // The second column is the event; the status column says "posted" on every row of a posted journal
        var events = rows.Skip(1).Select(r => r.Split(';')[1]).ToList();
        Assert.Equal((3, 3), (events.Count(e => string.Equals(e, "\"created\"", StringComparison.Ordinal)), events.Count(e => string.Equals(e, "\"posted\"", StringComparison.Ordinal))));
    }

    [Fact]
    public async Task Export_AsJsonListsTheEventsOfEveryJournal()
    {
        var (http, _) = await SetUpAsync("AtJson");
        using var client = http;

        var rows = await client.ReadDataAsync($"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}&format=json");
        var created = rows.EnumerateArray().Where(r => string.Equals(r.GetProperty("event").GetString(), "created", StringComparison.Ordinal)).ToList();
        var posted = rows.EnumerateArray().Where(r => string.Equals(r.GetProperty("event").GetString(), "posted", StringComparison.Ordinal)).ToList();
        var users = posted.Select(r => r.GetProperty("user_id").GetString()).Distinct(StringComparer.Ordinal).ToList();

        Assert.Equal(6, rows.GetArrayLength());
        Assert.Equal((3, 3), (created.Count, posted.Count));
        Assert.NotNull(Assert.Single(users));
        Assert.All(created, r => Assert.Equal(users[0], r.GetProperty("user_id").GetString()));
        Assert.All(posted, r => Assert.Equal("posted", r.GetProperty("status").GetString()));
        Assert.Equal(["100.0000", "40.0000", "50.0000"], posted.Select(r => r.GetProperty("amount").GetString()!).Order(StringComparer.Ordinal));
        Assert.All(rows.EnumerateArray(), r => Assert.NotEqual(JsonValueKind.Null, r.GetProperty("occurred_at").ValueKind));
    }

    [Fact]
    public async Task Export_OfARangeWithoutEventsIsEmpty()
    {
        var (http, _) = await SetUpAsync("AtEmpty");
        using var client = http;

        var rows = await client.ReadDataAsync($"{AuditTrailRoot}/export?from=2020-01-01&to=2020-01-02&format=json");
        using var csv = await client.GetAtAsync($"{AuditTrailRoot}/export?from=2020-01-01&to=2020-01-02&format=csv");
        var lines = (await csv.Content.ReadAsStringAsync()).TrimStart((char)0xFEFF).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(0, rows.GetArrayLength());
        Assert.Single(lines);
    }

    [Fact]
    public async Task Export_RejectsInvalidQueriesWith422()
    {
        var (http, _) = await SetUpAsync("AtInvalid");
        using var client = http;

        Assert.Equal(["from", "to"], await ErrorKeysAsync(client, $"{AuditTrailRoot}/export"));
        Assert.Equal(["to"], await ErrorKeysAsync(client, $"{AuditTrailRoot}/export?from=2026-03-31&to=2026-03-01"));
        Assert.Equal(["format"], await ErrorKeysAsync(client, $"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}&format=pdf"));
        Assert.Equal(["from", "to"], await ErrorKeysAsync(client, $"{AuditTrailRoot}/export?from=soon&to=2026-02-30"));
    }

    [Fact]
    public async Task Export_IsIsolatedBetweenTenants()
    {
        var (http, _) = await SetUpAsync("AtIsolation");
        using var client = http;
        var (otherHttp, otherActivity) = await SetUpAsync("AtIsolationOther");
        using var other = otherHttp;
        await LedgerActivity.PostAsync(
            other,
            "2026-03-15",
            [
                new { account_id = otherActivity.Accounts.Debit, debit_amount = 1000 },
                new { account_id = otherActivity.Accounts.Credit, credit_amount = 1000 },
            ]);

        var mine = await client.ReadDataAsync($"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}&format=json");
        var theirs = await other.ReadDataAsync($"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}&format=json");

        Assert.Equal((6, 8), (mine.GetArrayLength(), theirs.GetArrayLength()));
        Assert.DoesNotContain("1000.0000", mine.EnumerateArray().Select(r => r.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("AtAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{AuditTrailRoot}/export?from={Yesterday}&to={Tomorrow}";

        using var anonymousRead = await anonymous.GetAtAsync(path);
        using var deniedRead = await denied.GetAtAsync(path);
        using var readerRead = await reader.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
    }

    private static async Task<string[]> ErrorKeysAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
    }

    private async Task<(HttpClient Client, LedgerActivity Activity)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerActivity.SeedAsync(http));
    }
}
