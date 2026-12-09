// <copyright file="AiCognitiveTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers shared by the AI cognitive HTTP tests.
/// </summary>
public static class AiCognitiveTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/ai";

    /// <summary>Seeds a company with its people and a foreign company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<AiWorld> SeedAiWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedAsync(factory, label);
    }

    /// <summary>Stores an undecided suggestion of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="payloadJson">The proposed payload.</param>
    /// <param name="status">A status other than pending to store, when the suggestion must be closed.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> AddAiSuggestionAsync(this ApiFactory factory, Guid tenantId, string kind = SuggestionKinds.Contact, string payloadJson = /*lang=json,strict*/ "{\"company_name\":\"Rossi SA\",\"country\":\"CH\"}", string? status = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async context =>
        {
            var suggestion = new CognitiveSuggestion(kind, "email", payloadJson, 0.9m) { Fingerprint = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N") };
            suggestion.AssignTenant(tenantId);
            if (status is not null)
            {
                suggestion.Reject(decidedBy: null, DateTime.UtcNow, "closed by the test");
            }

            _ = context.Add(suggestion);
            _ = await context.SaveChangesAsync();
            return suggestion.Id;
        });
    }

    private static async Task<AiWorld> SeedAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenantId, foreignId, owner, foreignOwner) = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(context, $"Foreign {label} {suffix}");
            var ownerUser = await TestData.AddUserAsync(context, $"owner-{suffix}@ai.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, ownerUser.Id, TenantRoles.Owner);
            var other = await TestData.AddUserAsync(context, $"foreign-{suffix}@ai.test", activeTenantId: foreign.Id);
            _ = await TestData.AddMembershipAsync(context, foreign.Id, other.Id, TenantRoles.Owner);
            return (tenant.Id, foreign.Id, ownerUser.Email!, other.Email!);
        });
        var (_, salesEmail) = await factory.AddMemberAsync(tenantId, "sales", "sales_manager");
        var (_, readerEmail) = await factory.AddMemberAsync(tenantId, "reader", TenantRoles.AccountantReadonly);
        var (_, memberEmail) = await factory.AddMemberAsync(tenantId, "member", TenantRoles.Member);
        var (_, deniedEmail) = await factory.AddMemberAsync(tenantId, "denied", "sales_manager", "deny:ai_review");
        return new AiWorld(tenantId, foreignId, owner, salesEmail, readerEmail, memberEmail, deniedEmail, foreignOwner);
    }
}
