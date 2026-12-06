// <copyright file="TenantContextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TenantContextTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var response = await client.GetAsync(new Uri("/api/v1/companies", UriKind.Relative));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "missing_request_context");
    }

    [Fact]
    public async Task ContextFromHeadersOrQuery_ResolvesTheTenant()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.MemberEmail);

        using var viaHeaders = await GetAsync(client, "/api/v1/branches", world.Tenant, world.Member);
        using var viaQuery = await client.GetAsync(new Uri($"/api/v1/branches?tenant_id={world.Tenant}&user_id={world.Member}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, viaHeaders.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viaQuery.StatusCode);
    }

    [Fact]
    public async Task ContextErrors_MapToTheLaravelCodes()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.MemberEmail);

        using var mismatch = await GetAsync(client, "/api/v1/branches", world.Tenant, Guid.CreateVersion7());
        using var unknown = await GetAsync(client, "/api/v1/branches", Guid.CreateVersion7(), world.Member);
        using var malformed = await GetAsync(client, "/api/v1/branches", "not-a-guid", world.Member.ToString());
        using var foreign = await GetAsync(client, "/api/v1/branches", world.Foreign, world.Member);
        using var suspended = await GetAsync(client, "/api/v1/branches", world.Suspended, world.Member);
        using var badCompany = await SendAsync(client, HttpMethod.Get, "/api/v1/branches", world.Tenant.ToString(), world.Member.ToString(), company: "not-a-guid");

        await AssertProblemAsync(mismatch, HttpStatusCode.Forbidden, "user_mismatch");
        await AssertProblemAsync(unknown, HttpStatusCode.NotFound, "tenant_not_found");
        await AssertProblemAsync(malformed, HttpStatusCode.NotFound, "tenant_not_found");
        await AssertProblemAsync(foreign, HttpStatusCode.Forbidden, "tenant_access_denied");
        await AssertProblemAsync(suspended, HttpStatusCode.Forbidden, "tenant_suspended");
        Assert.Equal("invalid_company_id", (await badCompany.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task MaintenanceAndReadOnlyRoles_BlockWrites()
    {
        var world = await SeedAsync();
        using var member = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.MemberEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);
        var company = new { code = "MAINT", legal_name = "Maint SA" };

        using var maintenanceRead = await GetAsync(member, "/api/v1/branches", world.Maintenance, world.Member);
        using var maintenanceWrite = await SendAsync(member, HttpMethod.Post, "/api/v1/companies", world.Maintenance.ToString(), world.Member.ToString(), body: company);
        using var readOnlyWrite = await SendAsync(reader, HttpMethod.Post, "/api/v1/companies", world.Tenant.ToString(), world.Reader.ToString(), body: company);

        Assert.Equal(HttpStatusCode.OK, maintenanceRead.StatusCode);
        await AssertProblemAsync(maintenanceWrite, HttpStatusCode.ServiceUnavailable, "tenant_maintenance");
        Assert.Equal("60", maintenanceWrite.Headers.GetValues("Retry-After").Single());
        await AssertProblemAsync(readOnlyWrite, HttpStatusCode.Forbidden, "read_only_access");
    }

    [Fact]
    public async Task DeniedModules_AreForbiddenWithTheModuleAndAccess()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.MemberEmail);

        using var response = await GetAsync(client, "/api/v1/companies", world.Tenant, world.Member);
        var problem = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("module_access_denied", problem.GetProperty("code").GetString());
        Assert.Contains("platform_scale", problem.GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    private static Task<HttpResponseMessage> GetAsync(HttpClient client, string path, Guid tenant, Guid user) =>
        SendAsync(client, HttpMethod.Get, path, tenant.ToString(), user.ToString());

    private static Task<HttpResponseMessage> GetAsync(HttpClient client, string path, string tenant, string user) =>
        SendAsync(client, HttpMethod.Get, path, tenant, user);

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path, string tenant, string user, string? company = null, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Add("X-Tenant-Id", tenant);
        request.Headers.Add("X-User-Id", user);
        if (company is not null)
        {
            request.Headers.Add("X-Company-Id", company);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return client.SendAsync(request);
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Main " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Foreign " + suffix);
            var suspended = await TestData.AddTenantAsync(ctx, "Suspended " + suffix);
            var maintenance = await TestData.AddTenantAsync(ctx, "Maintenance " + suffix);
            suspended.Suspend();
            maintenance.SetMaintenance(enabled: true);
            await ctx.SaveChangesAsync();

            var company = await TestData.AddCompanyAsync(ctx, tenant.Id, "C" + suffix);
            await TestData.AddBranchAsync(ctx, tenant.Id, company.Id, "B" + suffix);

            var member = await TestData.AddUserAsync(ctx, $"member-{suffix}@api.test");
            var reader = await TestData.AddUserAsync(ctx, $"reader-{suffix}@api.test");
            await TestData.AddMembershipAsync(ctx, tenant.Id, member.Id, TenantRoles.Member, "deny:platform_scale");
            await TestData.AddMembershipAsync(ctx, suspended.Id, member.Id, TenantRoles.Member);
            await TestData.AddMembershipAsync(ctx, maintenance.Id, member.Id, TenantRoles.Admin);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new World(tenant.Id, foreign.Id, suspended.Id, maintenance.Id, member.Id, member.Email!, reader.Id, reader.Email!);
        });
    }

    public sealed class StrictFactory : ApiFactory
    {
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["Tenancy:RequireRequestContext"] = "true";
        }
    }

    private sealed record World(Guid Tenant, Guid Foreign, Guid Suspended, Guid Maintenance, Guid Member, string MemberEmail, Guid Reader, string ReaderEmail);
}
