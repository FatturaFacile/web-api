// <copyright file="FiscalWorldSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and calls of the fiscal printer scenarios.</summary>
public static class FiscalWorldSupport
{
    /// <summary>The API root.</summary>
    public const string Root = "/api/v1/fiscal-printers";

    /// <summary>Seeds two tenants and their users.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The scenario.</param>
    /// <returns>The world.</returns>
    public static Task<FiscalWorld> SeedFiscalAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var other = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-foreign-{suffix}@api.test", activeTenantId: other.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:fiscal_printers");
            await TestData.AddMembershipAsync(ctx, other.Id, stranger.Id, TenantRoles.Owner);
            return new FiscalWorld(tenant.Id, owner.Email!, reader.Email!, denied.Email!, stranger.Email!);
        });
    }

    /// <summary>Posts with an "Idempotency-Key" header.</summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <param name="key">The key.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostKeyedAsync(this HttpClient client, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendKeyedAsync(client, path, body, key);
    }

    private static async Task<HttpResponseMessage> SendKeyedAsync(HttpClient client, string path, object body, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(path, UriKind.Relative)) { Content = System.Net.Http.Json.JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }
}
