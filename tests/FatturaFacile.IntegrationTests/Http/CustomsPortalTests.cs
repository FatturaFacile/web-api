// <copyright file="CustomsPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the shipments in the customer portal.</summary>
/// <param name="factory">The application factory.</param>
public sealed class CustomsPortalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A customer asks for a shipment and sees its own requests and dossiers only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Customer_AsksForAShipment_AndSeesItsRecords()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsPortal");
        var root = await LinkAsync(world.Tenant, world.Customer, PortalAccessToken.DashboardType, scoped: false);
        using var client = factory.CreateClient();
        var body = new { service_type = "forwarding", direction = "import", origin_country = "IT", destination_country = "CH", gross_weight_kg = 12.5, packages = 2 };

        using var created = await client.PostJsonAsync(root + "/shipment-requests", body);
        using var invalid = await client.PostJsonAsync(root + "/shipment-requests", new { service_type = "forwarding" });
        using var requests = await client.GetAtAsync(root + "/shipment-requests");
        using var dossiers = await client.GetAtAsync(root + "/dossiers");

        Assert.Equal("pending", (await created.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await requests.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await dossiers.DataAsync()).GetArrayLength());
    }

    /// <summary>A link of another purpose, a limited one and an unknown one do not open the shipments.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OtherLinks_AreRefused()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsPortalRefused");
        var other = await LinkAsync(world.Tenant, world.Customer, PortalAccessToken.SessionTokenType, scoped: false);
        var limited = await LinkAsync(world.Tenant, world.Customer, PortalAccessToken.DashboardType, scoped: true);
        using var client = factory.CreateClient();

        using var session = await client.GetAtAsync(other + "/dossiers");
        using var scoped = await client.GetAtAsync(limited + "/shipment-requests");
        using var unknown = await client.GetAtAsync("/api/v1/portal/customs/unknown/dossiers");

        Assert.Equal(HttpStatusCode.Forbidden, session.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, scoped.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private async Task<string> LinkAsync(Guid tenant, Guid contact, string type, bool scoped)
    {
        var plain = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        var token = new PortalAccessToken(contact, PortalTokenService.HashToken(plain), type, DateTime.UtcNow.AddDays(7), false);
        token.AssignTenant(tenant);
        if (scoped)
        {
            token.LimitTo("Quote", Guid.NewGuid());
        }

        _ = await factory.InGlobalScopeAsync(async context =>
        {
            _ = context.Add(token);
            return await context.SaveChangesAsync();
        });
        return "/api/v1/portal/customs/" + plain;
    }
}
