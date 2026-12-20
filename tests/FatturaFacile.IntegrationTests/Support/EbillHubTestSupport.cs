// <copyright file="EbillHubTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the eBill hub HTTP tests.</summary>
public static class EbillHubTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/fiscal/ebill";

    /// <summary>A valid Biller ID.</summary>
    public const string BillerId = SwissEbillTestSupport.BillerId;

    /// <summary>Creates a biller profile through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="configure">Changes the body.</param>
    /// <returns>The identifier of the profile.</returns>
    public static Task<string> CreateBillerAsync(this HttpClient client, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateBillerCoreAsync(client, configure);
    }

    /// <summary>Adds a member of the company who is denied the eBill hub module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddHubDeniedMemberAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDeniedCoreAsync(factory, tenant);
    }

    /// <summary>Stores a biller profile of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddBillerRowAsync(this ApiFactory factory, Guid tenant, Action<EbillBillerProfile>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var profile = new EbillBillerProfile { BillerId = BillerId, BillerName = "Seeded biller", WebhookSlug = Guid.NewGuid().ToString("N") };
            configure?.Invoke(profile);
            profile.AssignTenant(tenant);
            ctx.Set<EbillBillerProfile>().Add(profile);
            _ = await ctx.SaveChangesAsync();
            return profile.Id;
        });
    }

    /// <summary>Stores a transmission of a biller profile that the network accepted and nobody answered yet.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="billerProfile">The biller profile that sends it.</param>
    /// <param name="transactionId">The transaction identifier of the network.</param>
    /// <returns>The identifier of the transmission.</returns>
    public static Task<Guid> AddOpenTransmissionAsync(this ApiFactory factory, Guid tenant, Guid invoice, Guid billerProfile, string transactionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var now = DateTime.UtcNow;
            var transmission = new EbillTransmission(invoice, issuerSettingId: null, "seed-" + Guid.NewGuid().ToString("N"), BillerId, BillerId, 100m, "CHF");
            _ = transmission.TransitionTo(EbillTransmissionStatuses.Queued, EbillEventSources.System, now);
            _ = transmission.TransitionTo(EbillTransmissionStatuses.Transmitted, EbillEventSources.System, now);
            transmission.RecordReceipt(transactionId, now);
            transmission.AssignBillerProfile(billerProfile);
            transmission.AssignTenant(tenant);
            ctx.Set<EbillTransmission>().Add(transmission);
            _ = await ctx.SaveChangesAsync();
            return transmission.Id;
        });
    }

    /// <summary>Stores a transmission that went through the given statuses, one after the other, starting from the draft.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="billerProfile">The biller profile that sends it; none for a transmission of Swiss eBill.</param>
    /// <param name="statuses">The statuses it moved through.</param>
    /// <returns>The identifier of the transmission.</returns>
    public static Task<Guid> AddTransmissionAsync(this ApiFactory factory, Guid tenant, Guid invoice, Guid? billerProfile, params string[] statuses)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var now = DateTime.UtcNow;
            var transmission = new EbillTransmission(invoice, issuerSettingId: null, "seed-" + Guid.NewGuid().ToString("N"), BillerId, BillerId, 100m, "CHF");
            foreach (var status in statuses)
            {
                _ = transmission.TransitionTo(status, EbillEventSources.System, now);
            }

            if (billerProfile is { } profile)
            {
                transmission.AssignBillerProfile(profile);
            }

            transmission.AssignTenant(tenant);
            ctx.Set<EbillTransmission>().Add(transmission);
            _ = await ctx.SaveChangesAsync();
            return transmission.Id;
        });
    }

    /// <summary>Stores a company of a tenant.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="legalName">The legal name.</param>
    /// <returns>The identifier of the company.</returns>
    public static Task<Guid> AddCompanyRowAsync(this ApiFactory factory, Guid tenant, string legalName)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var company = new Company("HUB" + Guid.NewGuid().ToString("N")[..6], legalName);
            company.AssignTenant(tenant);
            ctx.Set<Company>().Add(company);
            _ = await ctx.SaveChangesAsync();
            return company.Id;
        });
    }

    /// <summary>Reads the stored biller profiles of a tenant, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The rows, deleted ones included.</returns>
    public static Task<IReadOnlyList<EbillBillerProfile>> ReadBillerRowsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<EbillBillerProfile>>(async ctx =>
            await ctx.Set<EbillBillerProfile>().IgnoreQueryFilters().AsNoTracking().Where(b => b.TenantId == tenant).ToListAsync());
    }

    /// <summary>Reads the data of a response and checks its status.</summary>
    /// <param name="response">The response.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data member of the response.</returns>
    public static Task<JsonElement> HubDataAsync(this HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(response);
        return response.DataAsync(expected);
    }

    private static async Task<string> CreateBillerCoreAsync(HttpClient client, Action<Dictionary<string, object?>>? configure)
    {
        var body = new Dictionary<string, object?>
        {
            ["biller_id"] = BillerId,
            ["biller_name"] = "Swiss Biller AG",
            ["default_iban"] = "CH9300762011623852957",
        };
        configure?.Invoke(body);
        using var response = await client.PostAsJsonAsync(new Uri(Root + "/billers", UriKind.Relative), body);
        return (await response.DataAsync(HttpStatusCode.Created)).Id();
    }

    private static async Task<string> AddDeniedCoreAsync(ApiFactory factory, Guid tenant)
    {
        var (_, email) = await factory.AddMemberAsync(tenant, "EbillHubDenied", TenantRoles.Member, "deny:pagopa_ebill");
        return email;
    }
}
