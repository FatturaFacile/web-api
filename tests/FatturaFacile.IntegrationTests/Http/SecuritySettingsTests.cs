// <copyright file="SecuritySettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SecuritySettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> ReadPaths =>
    [
        IamTestSupport.Policy,
        "/api/v1/settings/security/two-factor",
        "/api/v1/settings/security/mfa-report",
        "/api/v1/settings/security/posture",
        "/api/v1/security/posture",
        "/api/v1/settings/security/audit",
        "/api/v1/settings/security/audit/event-types",
        IamTestSupport.Delegations,
    ];

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task Anonymous_IsUnauthorized(string path)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task MemberAndAccountant_AreForbidden(string path)
    {
        var world = await factory.SeedIamWorldAsync("sec-403");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var asMember = await member.GetAtAsync(path);
        using var asReader = await reader.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task Owner_CanRead(string path)
    {
        var world = await factory.SeedIamWorldAsync("sec-200");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Policy_StartsWithTheDefaultsAndRoundTripsAnUpdate()
    {
        var world = await factory.SeedIamWorldAsync("sec-policy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var before = await client.GetDataAsync(IamTestSupport.Policy);
        using var update = await client.PutAsJsonAsync(
            IamTestSupport.Policy,
            new
            {
                password = new { min_length = 14, history_count = 3 },
                lockout = new { max_attempts = 5 },
                two_factor = new { require_for = "roles", roles = new[] { "admin" } },
            });
        var after = await client.GetDataAsync(IamTestSupport.Policy);

        Assert.Equal(10, before.GetProperty("password").GetProperty("min_length").GetInt32());
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(14, after.GetProperty("password").GetProperty("min_length").GetInt32());
        Assert.Equal(3, after.GetProperty("password").GetProperty("history_count").GetInt32());
        Assert.Equal(5, after.GetProperty("lockout").GetProperty("max_attempts").GetInt32());
        Assert.Equal("roles", after.GetProperty("two_factor").GetProperty("require_for").GetString());
        Assert.True(before.GetProperty("password").GetProperty("require_numbers").GetBoolean());
    }

    [Fact]
    public async Task Policy_IsIsolatedPerTenant()
    {
        var world = await factory.SeedIamWorldAsync("sec-iso");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);

        using var update = await owner.PutAsJsonAsync(IamTestSupport.Policy, new { password = new { min_length = 20 } });
        var foreign = await stranger.GetDataAsync(IamTestSupport.Policy);

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(10, foreign.GetProperty("password").GetProperty("min_length").GetInt32());
    }

    [Fact]
    public async Task Policy_WithInvalidValues_ReturnsEveryError()
    {
        var world = await factory.SeedIamWorldAsync("sec-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync(
            IamTestSupport.Policy,
            new
            {
                password = new { min_length = 2, require_numbers = "yes" },
                lockout = new { max_attempts = 1 },
                two_factor = new { require_for = "nobody", allowed_methods = new[] { "carrier-pigeon" } },
                conditional_access = new { allowed_ips = new[] { "not-an-ip" }, allowed_countries = new[] { "CHE" } },
            });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var key in new[] { "password.min_length", "password.require_numbers", "lockout.max_attempts", "two_factor.require_for", "two_factor.allowed_methods", "conditional_access.allowed_ips", "conditional_access.allowed_countries" })
        {
            Assert.True(body.HasError(key), key);
        }
    }

    [Fact]
    public async Task Policy_BlockingTheCallerIp_IsRefused()
    {
        var world = await factory.SeedIamWorldAsync("sec-lockout");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync(IamTestSupport.Policy, new { conditional_access = new { allowed_ips = new[] { "203.0.113.0/24" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task TwoFactorRequirement_CannotLockOutTheCaller_AndCanBeSwitchedOff()
    {
        var world = await factory.SeedIamWorldAsync("sec-2fa");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PutAsJsonAsync("/api/v1/settings/security/two-factor", new { });
        using var on = await client.PutAsJsonAsync("/api/v1/settings/security/two-factor", new { require_two_factor = true });
        using var off = await client.PutAsJsonAsync("/api/v1/settings/security/two-factor", new { require_two_factor = false });
        var disabled = await client.GetDataAsync("/api/v1/settings/security/two-factor");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, on.StatusCode);
        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.False(disabled.GetProperty("require_two_factor").GetBoolean());
    }

    [Fact]
    public async Task MfaReport_ListsTheMembersAndValidatesTheFilters()
    {
        var world = await factory.SeedIamWorldAsync("sec-mfa");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var report = await client.GetDataAsync("/api/v1/settings/security/mfa-report?per_page=5");
        using var invalid = await client.GetAtAsync("/api/v1/settings/security/mfa-report?status=maybe&per_page=1");

        Assert.Equal(3, report.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task ResetMemberTwoFactor_ReportsUnknownMembers()
    {
        var world = await factory.SeedIamWorldAsync("sec-reset");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        // The reset ends the sessions of the member, so the member tries first
        using var denied = await member.PostAsJsonAsync($"/api/v1/settings/users/{world.OwnerId}/two-factor/reset", new { });
        using var ok = await owner.PostAsJsonAsync($"/api/v1/settings/users/{world.MemberId}/two-factor/reset", new { });
        using var foreign = await owner.PostAsJsonAsync($"/api/v1/settings/users/{world.StrangerId}/two-factor/reset", new { });

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Audit_RecordsPolicyChangesAndValidatesFilters()
    {
        var world = await factory.SeedIamWorldAsync("sec-audit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var update = await client.PutAsJsonAsync(IamTestSupport.Policy, new { password = new { min_length = 16 } });
        var page = await client.GetDataAsync("/api/v1/settings/security/audit?per_page=100");
        using var invalid = await client.GetAtAsync("/api/v1/settings/security/audit?status=maybe&per_page=1");

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.True(page.GetProperty("total").GetInt32() >= 1);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("sec-419");
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(world.OwnerEmail);

        using var withoutToken = await client.PutAsJsonAsync(IamTestSupport.Policy, new { password = new { min_length = 12 } });
        using var withToken = new HttpRequestMessage(HttpMethod.Put, IamTestSupport.Policy) { Content = JsonContent.Create(new { password = new { min_length = 12 } }) };
        withToken.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var accepted = await client.SendAsync(withToken);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
    }
}
