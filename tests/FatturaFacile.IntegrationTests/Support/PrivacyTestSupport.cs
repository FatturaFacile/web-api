// <copyright file="PrivacyTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the privacy governance HTTP tests.
/// </summary>
public static class PrivacyTestSupport
{
    public const string Root = "/api/v1/privacy";

    public const string Breaches = Root + "/breaches";

    public const string Consents = Root + "/consents";

    public const string Dsar = Root + "/dsar";

    public const string Retention = Root + "/retention-rules";

    public const string Ropa = Root + "/ropa";

    public static Task<PrivacyWorld> SeedPrivacyWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-stranger-{suffix}@api.test", activeTenantId: foreign.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:system");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, foreign.Id, stranger.Id, TenantRoles.Owner);
            return new PrivacyWorld(tenant.Id, foreign.Id, owner.Email!, denied.Email!, reader.Email!, stranger.Email!);
        });
    }

    public static object BreachBody(string title = "Lost laptop", string severity = "high") => new
    {
        title,
        jurisdiction = BreachJurisdictions.BothChIt,
        severity,
        risk_to_rights_and_freedoms = BreachRisks.Likely,
        affected_subjects_count = 5,
        affected_data_categories = new[] { "Identity", "Contact" },
    };

    public static object DsarBody(string requestType = DsarRequestTypes.Erasure, string? entityId = null, string email = "jane@example.test") => new
    {
        subject_type = DsarSubjectTypes.CustomerContact,
        subject_entity_id = entityId,
        subject_email = email,
        subject_full_name = "Jane Doe",
        request_type = requestType,
    };

    public static object RopaBody(string code = "ROPA-100") => new
    {
        activity_code = code,
        activity_name = "Payroll",
        purpose = "Pay the employees",
        legal_basis = RopaLegalBases.Contract,
        retention_period_months = 60,
    };

    public static object ConsentBody(string identifier = "jane@example.test", string purpose = "NEWSLETTER", bool granted = true) => new
    {
        subject_type = DsarSubjectTypes.Lead,
        subject_identifier = identifier,
        purpose_code = purpose,
        consent_granted = granted,
        policy_version = "v1",
        proof_channel = ConsentProofChannels.WebForm,
    };

    public static Task<HttpResponseMessage> PutJsonAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PutAsJsonAsync(new Uri(path, UriKind.Relative), body);
    }

    public static Task<JsonElement> PostDataAsync(this HttpClient client, string path, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostDataCoreAsync(client, path, body);
    }

    public static Task<string> CreateDsarAsync(this HttpClient client, string requestType = DsarRequestTypes.Erasure, string? entityId = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateDsarCoreAsync(client, requestType, entityId);
    }

    public static Task VerifyAsync(this HttpClient client, string id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostDataAsync($"{Dsar}/{id}/verify-identity", new { method = "id card" });
    }

    public static Task<Guid> AddForeignIncidentIdAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var incident = new DataBreachIncident("BRE-2026-0001", "Foreign", DateTime.UtcNow, BreachJurisdictions.BothChIt, BreachSeverities.Low, BreachRisks.Unlikely);
            incident.AssignTenant(tenantId);
            ctx.Add(incident);
            _ = await ctx.SaveChangesAsync();
            return incident.Id;
        });
    }

    public static Task<Guid> AddForeignDsarIdAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var request = new DsarRequest("DSAR-2026-0001", DsarSubjectTypes.Lead, "foreign@example.test", "Foreign Person", DsarRequestTypes.AccessPortability, DateTime.UtcNow);
            request.AssignTenant(tenantId);
            ctx.Add(request);
            _ = await ctx.SaveChangesAsync();
            return request.Id;
        });
    }

    public static Task<Guid> AddForeignRopaIdAsync(this ApiFactory factory, Guid tenantId, string code = "ROPA-100")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var record = new RopaRecord(code, "Foreign activity", "Foreign purpose", RopaLegalBases.Contract, 12);
            record.AssignTenant(tenantId);
            ctx.Add(record);
            _ = await ctx.SaveChangesAsync();
            return record.Id;
        });
    }

    private static async Task<JsonElement> PostDataCoreAsync(HttpClient client, string path, object? body)
    {
        using var response = await client.PostAsJsonAsync(new Uri(path, UriKind.Relative), body ?? new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<string> CreateDsarCoreAsync(HttpClient client, string requestType, string? entityId) =>
        (await client.CreateAsync(Dsar, DsarBody(requestType, entityId))).Id();
}
