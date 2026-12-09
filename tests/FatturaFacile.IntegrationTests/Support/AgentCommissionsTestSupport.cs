// <copyright file="AgentCommissionsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the agent commissions HTTP tests.
/// </summary>
public static class AgentCommissionsTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/agent-commissions";

    /// <summary>Seeds a company with its people, its representatives and a foreign company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<AgentCommissionsWorld> SeedAgentCommissionsWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedWorldAsync(factory, label);
    }

    /// <summary>Creates an agent profile for a representative.</summary>
    /// <param name="client">The client.</param>
    /// <param name="representative">The representative.</param>
    /// <param name="overrides">Fields to add or replace.</param>
    /// <returns>The created profile.</returns>
    public static Task<JsonElement> CreateAgentAsync(this HttpClient client, Guid representative, params (string Key, object? Value)[] overrides)
    {
        ArgumentNullException.ThrowIfNull(client);
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["sales_representative_id"] = representative,
            ["agent_type"] = "direct",
            ["fiscal_regime"] = "enasarco",
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return client.CreateAsync(Root + "/agents", body);
    }

    /// <summary>Creates a commission rule.</summary>
    /// <param name="client">The client.</param>
    /// <param name="name">The name.</param>
    /// <param name="overrides">Fields to add or replace.</param>
    /// <returns>The created rule.</returns>
    public static Task<JsonElement> CreateRuleAsync(this HttpClient client, string name, params (string Key, object? Value)[] overrides)
    {
        ArgumentNullException.ThrowIfNull(client);
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = name,
            ["rate_type"] = "percentage",
            ["rate"] = 5,
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return client.CreateAsync(Root + "/rules", body);
    }

    /// <summary>Creates a customer of a country.</summary>
    /// <param name="client">The client.</param>
    /// <param name="country">The country.</param>
    /// <returns>The identifier of the customer.</returns>
    public static async Task<string> CreateCustomerAsync(this HttpClient client, string country = "CH")
    {
        var contact = await client.CreateAsync("/api/v1/crm/contacts", new { type = "customer", company_name = "Cliente " + Guid.NewGuid().ToString("N")[..6], country });
        return contact.Id();
    }

    /// <summary>Gets the data array of an answer as the identifiers it holds.</summary>
    /// <param name="body">The answer.</param>
    /// <returns>The identifiers in order.</returns>
    public static string[] Ids(this JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Select(row => row.GetProperty("id").GetString()!)];

    private static async Task<AgentCommissionsWorld> SeedWorldAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenantId, foreignId, category, owner, foreignOwner) = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(context, $"Foreign {label} {suffix}");
            var ownerUser = await TestData.AddUserAsync(context, $"owner-{suffix}@agents.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, ownerUser.Id, TenantRoles.Owner);
            var other = await TestData.AddUserAsync(context, $"foreign-{suffix}@agents.test", activeTenantId: foreign.Id);
            _ = await TestData.AddMembershipAsync(context, foreign.Id, other.Id, TenantRoles.Owner);
            var productCategory = new ProductCategory("Wine " + suffix);
            productCategory.AssignTenant(tenant.Id);
            _ = context.Add(productCategory);
            _ = await context.SaveChangesAsync();
            return (tenant.Id, foreign.Id, productCategory.Id, ownerUser.Email!, other.Email!);
        });
        var (_, salesEmail) = await factory.AddMemberAsync(tenantId, "sales", "sales_manager");
        var (_, readerEmail) = await factory.AddMemberAsync(tenantId, "reader", TenantRoles.AccountantReadonly);
        var (_, memberEmail) = await factory.AddMemberAsync(tenantId, "member", TenantRoles.Member);
        var (_, deniedEmail) = await factory.AddMemberAsync(tenantId, "denied", "sales_manager", "deny:agent_commissions");
        var (_, grantedEmail) = await factory.AddMemberAsync(tenantId, "granted", TenantRoles.Member, "agent_commissions.write");
        var anna = await factory.AddRepresentativeAsync(tenantId, rate: 7.5m, name: "Anna");
        var bruno = await factory.AddRepresentativeAsync(tenantId, rate: 7.5m, name: "Bruno");
        var carla = await factory.AddRepresentativeAsync(tenantId, rate: 3m, name: "Carla");
        var foreignRepresentative = await factory.AddRepresentativeAsync(foreignId, rate: 7.5m, name: "Zed");
        return new AgentCommissionsWorld(
            tenantId,
            foreignId,
            owner,
            salesEmail,
            readerEmail,
            memberEmail,
            deniedEmail,
            grantedEmail,
            foreignOwner,
            anna,
            bruno,
            carla,
            foreignRepresentative,
            category);
    }
}
