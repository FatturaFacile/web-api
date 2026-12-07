// <copyright file="CatalogTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the catalog HTTP tests.
/// </summary>
public static class CatalogTestSupport
{
    public const string Root = "/api/v1/catalog";

    public static Task<CatalogWorld> SeedCatalogWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCatalogWorldCoreAsync(factory, label);
    }

    public static Task<HttpClient> CreateBearerClientAsync(this ApiFactory factory, string email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(email);
    }

    public static Task<HttpResponseMessage> GetAtAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.GetAsync(new Uri(path, UriKind.Relative));
    }

    public static Task<HttpResponseMessage> DeleteAtAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.DeleteAsync(new Uri(path, UriKind.Relative));
    }

    public static Task<HttpResponseMessage> PostIdempotentAsync(this HttpClient client, string path, object body, string key)
    {
        ArgumentNullException.ThrowIfNull(client);
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    public static Task<JsonElement> CreateAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateCoreAsync(client, path, body);
    }

    public static string Id(this JsonElement row) => row.GetProperty("id").GetString()!;

    public static string[] Strings(this JsonElement body, string property) =>
        [.. body.GetProperty("data").EnumerateArray().Select(row => row.GetProperty(property).GetString() ?? string.Empty)];

    public static decimal AsDecimal(this JsonElement value) =>
        decimal.Parse(value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture);

    public static bool HasError(this JsonElement body, string key) =>
        body.GetProperty("errors").TryGetProperty(key, out _);

    private static async Task<JsonElement> CreateCoreAsync(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<CatalogWorld> SeedCatalogWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await CreateCatalogWorldAsync(factory, label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2020, DateTime.UtcNow.Year + 2);
        return world;
    }

    private static Task<CatalogWorld> CreateCatalogWorldAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:invoicing");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new CatalogWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }
}
