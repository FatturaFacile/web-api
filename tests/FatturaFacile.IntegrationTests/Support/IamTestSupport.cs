// <copyright file="IamTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers shared by the authentication and security HTTP tests.
/// </summary>
public static class IamTestSupport
{
    public const string Policy = "/api/v1/settings/security/policy";

    public const string Delegations = "/api/v1/settings/access/delegations";

    public static Task<IamWorld> SeedIamWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(ctx, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-stranger-{suffix}@api.test", activeTenantId: foreign.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, member.Id, TenantRoles.Member);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, foreign.Id, stranger.Id, TenantRoles.Owner);
            return new IamWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, member.Id, member.Email!, reader.Email!, stranger.Id, stranger.Email!);
        });
    }

    public static object DelegationBody(Guid delegateId, string[]? modules = null) => new
    {
        delegate_id = delegateId,
        starts_at = DateTime.UtcNow.AddHours(-1),
        ends_at = DateTime.UtcNow.AddDays(3),
        modules,
        reason = "Holiday cover",
    };
}
