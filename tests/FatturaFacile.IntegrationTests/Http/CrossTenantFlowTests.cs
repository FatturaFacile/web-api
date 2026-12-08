// <copyright file="CrossTenantFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementRfqsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Regressions of the flows that run without the tenant they work for being active, and their isolation limits.
/// </summary>
/// <param name="factory">The host.</param>
public sealed class CrossTenantFlowTests(PasskeyFactory factory) : IClassFixture<PasskeyFactory>
{
    private const string Passkeys = "/api/v1/auth/passkeys";
    private const string Rules = "/api/v1/auth/password-policy/rules";

    [Fact]
    public async Task PublicPasswordRules_ApplyThePolicyOfTheNamedTenantOnly()
    {
        var strict = await factory.SeedIamWorldAsync("x-rules-a");
        var plain = await factory.SeedIamWorldAsync("x-rules-b");
        await SeedPolicyAsync(strict.TenantId, SecurityPolicyValues.Default with { PasswordMinLength = 31 });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var named = await anonymous.GetAtAsync($"{Rules}?tenant_id={strict.TenantId}");
        using var other = await anonymous.GetAtAsync($"{Rules}?tenant_id={plain.TenantId}");

        Assert.Equal(31, (await named.ReadJsonAsync()).GetProperty("data").GetProperty("min_length").GetInt32());
        Assert.Equal(SecurityPolicyValues.Default.PasswordMinLength, (await other.ReadJsonAsync()).GetProperty("data").GetProperty("min_length").GetInt32());
    }

    [Fact]
    public async Task PasswordReset_EnforcesThePolicyOfThePreferredTenant()
    {
        var world = await factory.SeedIamWorldAsync("x-reset");
        var userId = await PreferAsync(world.MemberEmail, world.TenantId);
        await SeedPolicyAsync(world.TenantId, SecurityPolicyValues.Default with { PasswordMinLength = 31 });
        var token = await factory.SeedResetTokenAsync(userId, DateTime.UtcNow.AddHours(1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync(
            "/api/v1/auth/reset-password",
            new { token, password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task PasskeyLogin_IsRefusedWhenTheTenantOnlyAcceptsSingleSignOn()
    {
        var world = await factory.SeedIamWorldAsync("x-passkey");
        _ = await PreferAsync(world.MemberEmail, world.TenantId);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var options = await member.PostAsJsonAsync(Passkeys + "/options", new { });
        var registration = (await options.ReadJsonAsync()).GetProperty("data").GetProperty("ceremony_id").GetGuid();
        var credentialId = "cred-" + Guid.NewGuid().ToString("N");
        using var registered = await member.PostAsJsonAsync(Passkeys, new { ceremony_id = registration, name = "Key", credential = new { id = credentialId, response = new { } } });
        await SeedPolicyAsync(world.TenantId, SecurityPolicyValues.Default with { SsoOnly = true });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var begin = await anonymous.PostAsJsonAsync(Passkeys + "/login/options", new { });
        var ceremony = (await begin.ReadJsonAsync()).GetProperty("data").GetProperty("ceremony_id").GetGuid();

        using var login = await anonymous.PostAsJsonAsync(Passkeys + "/login", new { ceremony_id = ceremony, credential = new { id = credentialId, response = new { } } });

        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, login.StatusCode);
    }

    [Fact]
    public async Task IdleSession_IsEndedByThePolicyOfItsTenant()
    {
        var world = await factory.SeedIamWorldAsync("x-idle");
        _ = await PreferAsync(world.MemberEmail, world.TenantId);
        await SeedPolicyAsync(world.TenantId, SecurityPolicyValues.Default with { SessionIdleTimeoutMinutes = 5 });
        var agent = "idle-" + Guid.NewGuid().ToString("N");
        using var client = await factory.CreateAgentClientAsync(world.MemberEmail, agent);
        var longAgo = DateTime.UtcNow.AddHours(-1);
        var backdated = await factory.InGlobalScopeAsync(ctx => ctx.Set<UserSession>()
            .Where(s => s.UserAgent == agent)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastActivityAt, longAgo)));

        using var response = await client.GetAtAsync("/api/v1/auth/profile");

        Assert.Equal(1, backdated);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Scim_StaysInsideTheTenantOfItsTokenAndRefusesAnInactiveOrganization()
    {
        var own = await factory.SeedIamWorldAsync("x-scim-a");
        var foreign = await factory.SeedIamWorldAsync("x-scim-b");
        var token = await factory.IssueScimTokenAsync(own.OwnerEmail);
        var foreignId = await factory.InGlobalScopeAsync(ctx => ctx.Users.Where(u => u.Email == foreign.MemberEmail).Select(u => u.Id).SingleAsync());
        using var scim = factory.CreateScimClient(token);

        using var list = await scim.GetAtAsync(ScimTestSupport.Root + "/Users");
        var filtered = await scim.GetJsonAtAsync($"{ScimTestSupport.Root}/Users?filter=userName%20eq%20%22{foreign.MemberEmail}%22");
        using var direct = await scim.GetAtAsync($"{ScimTestSupport.Root}/Users/{foreignId}");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            (await ctx.Set<Tenant>().SingleAsync(t => t.Id == own.TenantId)).Suspend();
            return await ctx.SaveChangesAsync();
        });
        using var suspended = await scim.GetAtAsync(ScimTestSupport.Root + "/Users");

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(0, filtered.GetProperty("totalResults").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, direct.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, suspended.StatusCode);
    }

    [Fact]
    public async Task SoftDeletedInvitation_IsNotFound()
    {
        var world = await factory.SeedIamWorldAsync("x-inv");
        var token = await factory.SeedInvitationAsync(world.TenantId, $"gone-{Guid.NewGuid():N}@api.test");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.Remove(await ctx.Set<TenantInvitation>().IgnoreQueryFilters().SingleAsync(i => i.TenantId == world.TenantId));
            return await ctx.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{IamAccessSupport.Invitations}/{token}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RfqPortal_NeverReachesTheRfqOfAnotherTenant()
    {
        var (token, invitationRfq) = await PublishRfqAsync("x-rfq-a");
        var (_, foreignRfq) = await PublishRfqAsync("x-rfq-b");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var invitation = await ctx.Set<RfqInvitation>().IgnoreQueryFilters().SingleAsync(i => i.RfqId == invitationRfq);
            ctx.Entry(invitation).Property(i => i.RfqId).CurrentValue = foreignRfq;
            return await ctx.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{token}");

        Assert.Equal(HttpStatusCode.Gone, response.StatusCode);
    }

    [Fact]
    public async Task RfqPortal_RejectsASoftDeletedInvitation()
    {
        var (token, rfq) = await PublishRfqAsync("x-rfq-deleted");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.Remove(await ctx.Set<RfqInvitation>().IgnoreQueryFilters().SingleAsync(i => i.RfqId == rfq));
            return await ctx.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Portal}/{token}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<(string Token, Guid Rfq)> PublishRfqAsync(string label)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rfq = await owner.CreateRfqAsync([supplier]);
        await owner.PublishRfqAsync(rfq);
        return (await factory.OpenInvitationAsync(rfq, supplier), rfq);
    }

    private Task<Guid> PreferAsync(string email, Guid tenantId) => factory.InGlobalScopeAsync(async ctx =>
    {
        var user = await ctx.Users.SingleAsync(u => u.Email == email);
        user.ActiveTenantId = tenantId;
        _ = await ctx.SaveChangesAsync();
        return user.Id;
    });

    private Task<int> SeedPolicyAsync(Guid tenantId, SecurityPolicyValues values) => factory.InGlobalScopeAsync(ctx =>
    {
        var policy = new TenantSecurityPolicy();
        policy.AssignTenant(tenantId);
        policy.Apply(values);
        ctx.Add(policy);
        return ctx.SaveChangesAsync();
    });
}
