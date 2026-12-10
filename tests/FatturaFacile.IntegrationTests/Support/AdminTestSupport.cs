// <copyright file="AdminTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the platform administration HTTP tests.
/// </summary>
public static class AdminTestSupport
{
    public const string Base = "/api/v1/admin";

    public static Task<AdminWorld> SeedAdminWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var other = await TestData.AddTenantAsync(ctx, $"Other {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(ctx, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            var requester = await TestData.AddUserAsync(ctx, $"{label}-requester-{suffix}@api.test");
            var unverified = await TestData.AddUserAsync(ctx, $"{label}-unverified-{suffix}@api.test");
            unverified.EmailConfirmed = false;
            _ = await ctx.SaveChangesAsync();
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, member.Id, TenantRoles.Member, "crm.read");
            return new AdminWorld(suffix, tenant.Id, tenant.Name, other.Id, owner.Id, owner.Email!, member.Id, member.Email!, requester.Id, requester.Email!, unverified.Id);
        });
    }

    public static Task<Guid> SeedAccessRequestAsync(this ApiFactory factory, Guid userId, string company = "Requested Srl", string taxId = "01234567891", string country = "IT")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var request = new TenantAccessRequest(userId, company, taxId, country);
            ctx.Add(request);
            _ = await ctx.SaveChangesAsync();
            return request.Id;
        });
    }

    public static Task<T> ReadAccessRequestAsync<T>(this ApiFactory factory, Guid requestId, Func<TenantAccessRequest, T> read)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(read);
        return factory.InGlobalScopeAsync(async ctx => read(await ctx.TenantAccessRequests.AsNoTracking().SingleAsync(r => r.Id == requestId)));
    }

    public static Task<IReadOnlyList<TenantMembership>> MembershipsOfAsync(this ApiFactory factory, Guid userId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<TenantMembership>>(async ctx =>
            await ctx.TenantMemberships.AsNoTracking().Where(m => m.UserId == userId).ToListAsync());
    }

    public static Task<Tenant> ReadTenantAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Tenants.AsNoTracking().SingleAsync(t => t.Id == tenantId));
    }

    public static Task<Tenant?> FindTenantByNameAsync(this ApiFactory factory, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Name == name));
    }

    public static Task<HttpResponseMessage> SendIdempotentAsync(this HttpClient client, HttpMethod method, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }
}
