// <copyright file="SiemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Api.Siem;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Siem;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The security console, the sessions, the telemetry and the hash chains of the SIEM.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SiemTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Security = "/api/v1/security";

    private const string Telemetry = "/api/v1/telemetry/errors";

    /// <summary>Sign-ins are chained and searchable; only administrators see them; tampering breaks the chain.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccessLog_IsSearchableAndVerifiable()
    {
        var world = await factory.SeedCatalogWorldAsync("SiemLog");
        using var anonymous = factory.CreateHttpsClient();
        using var wrong = await anonymous.PostJsonAsync("/api/v1/auth/login", new { email = world.OwnerEmail, password = "nope-Nope-1!" });
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var reader = await factory.CreateHttpsClient().AuthorizeAsync(world.ReaderEmail);

        using var index = await owner.GetAtAsync(Security + "/access-logs?per_page=100&event_type=LoginFailed&sysadmin_only=1");
        using var invalid = await owner.GetAtAsync(Security + "/access-logs?per_page=500&event_type=x&ip_address=y&from=2026-02-01&to=2026-01-01");
        using var forbidden = await reader.GetAtAsync(Security + "/access-logs");
        using var unsigned = await anonymous.GetAtAsync(Security + "/access-logs");
        using var verified = await owner.GetAtAsync(Security + "/access-logs/verify-chain");
        using var dashboard = await owner.GetAtAsync(Security + "/dashboard");

        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        var failed = (await index.DataAsync()).EnumerateArray().Single();
        Assert.True(failed.GetProperty("hash_verified").GetBoolean());
        Assert.Equal(world.Owner, failed.GetProperty("user_id").GetGuid());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal("valid", (await verified.DataAsync()).GetProperty("access_log").GetProperty("status").GetString());
        var kpis = (await dashboard.DataAsync()).GetProperty("kpis");
        Assert.Equal(1, kpis.GetProperty("failed_logins_24h").GetInt32());
        Assert.True(kpis.GetProperty("active_sessions").GetInt32() >= 2);

        _ = await factory.InGlobalScopeAsync(db => db.Set<UserAccessLog>()
            .IgnoreQueryFilters()
            .Where(l => l.TenantId == world.Tenant && l.ChainSequence == 1)
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.IpAddress, "203.0.113.9")));
        using var broken = await owner.GetAtAsync(Security + "/access-logs/verify-chain");

        var chain = (await broken.DataAsync()).GetProperty("access_log");
        Assert.Equal("broken", chain.GetProperty("status").GetString());
        Assert.Equal("hash_mismatch", chain.GetProperty("reason").GetString());
    }

    /// <summary>Members end their own sessions, administrators any of the tenant; a revoked session stops at once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sessions_AreListedAndRevoked()
    {
        var world = await factory.SeedCatalogWorldAsync("SiemSessions");
        using var anonymous = factory.CreateHttpsClient();
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "siem-member", TenantRoles.Member);
        var tokens = await anonymous.LoginBearerAsync(memberEmail, TestData.Password);
        using var member = factory.CreateHttpsClient();
        member.DefaultRequestHeaders.Authorization = new("Bearer", tokens.GetProperty("accessToken").GetString());
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);

        using var mine = await member.GetAtAsync(Security + "/me/sessions");
        using var all = await owner.GetAtAsync(Security + "/sessions?status=all");
        using var forbidden = await member.GetAtAsync(Security + "/sessions");
        using var invalid = await owner.GetAtAsync(Security + "/sessions?status=gone");
        var session = (await mine.DataAsync()).EnumerateArray().Single();
        var id = session.GetProperty("id").GetGuid();
        var ownerSession = (await all.DataAsync()).EnumerateArray().First(s => s.GetProperty("user_id").GetGuid() == world.Owner).GetProperty("id").GetGuid();
        using var notMine = await member.DeleteAtAsync($"{Security}/me/sessions/{ownerSession}");
        using var missing = await owner.DeleteAtAsync($"{Security}/sessions/{Guid.NewGuid()}");
        using var bulkForbidden = await member.PostJsonAsync(Security + "/sessions/revoke-all", new { });
        using var others = await member.PostJsonAsync(Security + "/me/sessions/revoke-all", new { });
        using var revoked = await owner.DeleteAtAsync($"{Security}/sessions/{id}");
        using var refused = await member.GetAtAsync(Security + "/me/sessions");
        using var refresh = await anonymous.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() });
        using var everyone = await owner.PostJsonAsync(Security + "/sessions/revoke-all", new { except_current = true });
        using var own = await owner.PostJsonAsync(Security + "/me/sessions/revoke-all", new { except_current = false });

        Assert.True(session.GetProperty("is_current").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, bulkForbidden.StatusCode);
        Assert.Equal(0, (await others.DataAsync()).GetProperty("revoked").GetInt32());
        Assert.Equal("revoked", (await revoked.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
        Assert.Equal(0, (await everyone.DataAsync()).GetProperty("revoked").GetInt32());
        Assert.Equal(1, (await own.DataAsync()).GetProperty("revoked").GetInt32());
    }

    /// <summary>Reported errors are sanitized and correlated by trace; anonymous reports only accept clients.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Telemetry_IsStoredSanitized()
    {
        var world = await factory.SeedCatalogWorldAsync("SiemTelemetry");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        const string Trace = "4bf92f3577b34da6a3ce929d0e0e4736";
        var error = new { trace_id = Trace, service_component = "AngularWeb", message = "token=supersecretvalue", http_status_code = 500 };

        using var stored = await owner.PostJsonAsync(Telemetry, new { errors = new[] { error } });
        using var publicly = await anonymous.PostJsonAsync(Telemetry + "/public", new { errors = new[] { error, error with { service_component = "QueueWorker" } } });
        using var invalid = await owner.PostJsonAsync(Telemetry, new { errors = new[] { new { service_component = "x", message = string.Empty } } });
        using var empty = await anonymous.PostJsonAsync(Telemetry + "/public", new { errors = Array.Empty<object>() });
        using var unsigned = await anonymous.PostJsonAsync(Telemetry, new { errors = new[] { error } });
        using var index = await owner.GetAtAsync(Security + "/technical-errors?severity=Error&bucket=day");
        using var badFilter = await owner.GetAtAsync(Security + "/technical-errors?trace_id=zz");
        using var trace = await owner.GetAtAsync($"{Security}/technical-errors/trace/{Trace}");
        using var unknown = await owner.GetAtAsync($"{Security}/technical-errors/trace/{new string('a', 32)}");

        Assert.Equal(HttpStatusCode.Accepted, stored.StatusCode);
        Assert.Equal(1, (await publicly.DataAsync()).GetProperty("accepted").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        var found = await index.DataAsync();
        Assert.DoesNotContain("supersecretvalue", found.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(1, found.GetProperty("series")[0].GetProperty("http_5xx").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(1, (await trace.DataAsync()).GetProperty("timeline").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>Reads of personal data are journaled and the inspection packages are signed per jurisdiction.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Journal_AndComplianceExports()
    {
        var world = await factory.SeedCatalogWorldAsync("SiemJournal");
        using var owner = await factory.CreateHttpsClient().AuthorizeAsync(world.OwnerEmail);
        using var reader = await factory.CreateHttpsClient().AuthorizeAsync(world.ReaderEmail);

        using var contacts = await owner.GetAtAsync("/api/v1/crm/contacts");
        using var journal = await owner.GetAtAsync(Security + "/personal-data-journal?entity_type=Contact&action=Read");
        using var badJournal = await owner.GetAtAsync(Security + "/personal-data-journal?actor_user_id=x");
        using var swiss = await owner.PostJsonAsync(Security + "/compliance-exports", new { jurisdiction = "CH", administrator_access_only = false });
        using var italian = await owner.PostJsonAsync(Security + "/compliance-exports", new { jurisdiction = "IT", from = "2020-01-01" });
        using var invalid = await owner.PostJsonAsync(Security + "/compliance-exports", new { jurisdiction = "FR" });
        using var forbidden = await reader.PostJsonAsync(Security + "/compliance-exports", new { jurisdiction = "CH" });

        Assert.Equal(HttpStatusCode.OK, contacts.StatusCode);
        var entry = (await journal.DataAsync()).EnumerateArray().Single();
        Assert.True(entry.GetProperty("hash_verified").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badJournal.StatusCode);
        Assert.Equal(HttpStatusCode.Created, swiss.StatusCode);
        var files = (await swiss.DataAsync()).GetProperty("files");
        Assert.True(files.TryGetProperty("personal-data-journal.json", out _));
        var package = await italian.DataAsync();
        Assert.False(package.GetProperty("files").TryGetProperty("personal-data-journal.json", out _));
        Assert.Equal("HMAC-SHA256", package.GetProperty("manifest").GetProperty("signature").GetProperty("algorithm").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A sign-in from another continent minutes later raises an alert and blocks the session.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ImpossibleTravel_BlocksTheSession()
    {
        var world = await factory.SeedCatalogWorldAsync("SiemTravel");
        await using var host = factory.WithWebHostBuilder(builder => builder.UseSetting("Siem:TrustGeoHeaders", "true"));
        using var first = host.CreateClient();
        using var second = host.CreateClient();
        using var owner = factory.CreateHttpsClient();
        first.BaseAddress = second.BaseAddress = new Uri("https://localhost");
        Locate(first, "CH", "47.3769", "8.5417");
        Locate(second, "US", "40.7128", "-74.0060");

        _ = await first.AuthorizeAsync(world.ReaderEmail);
        second.DefaultRequestHeaders.UserAgent.ParseAdd("other-device");
        _ = await second.AuthorizeAsync(world.ReaderEmail);
        using var blocked = await second.GetAtAsync(Security + "/me/sessions");

        Assert.Equal(HttpStatusCode.Unauthorized, blocked.StatusCode);
        var alerts = await factory.InGlobalScopeAsync(db => db.Set<UserAccessLog>()
            .IgnoreQueryFilters()
            .CountAsync(l => l.TenantId == world.Tenant && l.Anomaly == AccessAnomalies.ImpossibleTravel));
        Assert.Equal(1, alerts);
    }

    /// <summary>Only the routes that carry personal data are journaled, with the operation they perform.</summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">The path.</param>
    /// <param name="expected">"type/action", or nothing.</param>
    [Theory]
    [InlineData("GET", "/api/v1/crm/contacts", "Contact/Read")]
    [InlineData("PATCH", "/api/v1/hr/employees/0199c8a0-0000-7000-8000-000000000001", "Employee/Update")]
    [InlineData("DELETE", "/api/v1/admin/users/0199c8a0-0000-7000-8000-000000000001", "User/Delete")]
    [InlineData("POST", "/api/v1/payroll/exports", "Payroll/Export")]
    [InlineData("POST", "/api/v1/crm/contacts", null)]
    [InlineData("GET", "/api/v1/sales/orders", null)]
    public void Journal_ResolvesTheSubject(string method, string path, string? expected)
    {
        var access = PersonalDataJournalMiddleware.Resolve(method, path);

        Assert.Equal(expected, access is { } found ? $"{found.Type}/{found.Action}" : null);
    }

    private static void Locate(HttpClient client, string country, string latitude, string longitude)
    {
        client.DefaultRequestHeaders.Add("CF-IPCountry", country);
        client.DefaultRequestHeaders.Add("CF-IPLatitude", latitude);
        client.DefaultRequestHeaders.Add("CF-IPLongitude", longitude);
    }
}
