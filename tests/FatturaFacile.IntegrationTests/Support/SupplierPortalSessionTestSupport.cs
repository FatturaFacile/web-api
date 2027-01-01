// <copyright file="SupplierPortalSessionTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Http;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Signs a supplier into the portal.</summary>
public static class SupplierPortalSessionTestSupport
{
    /// <summary>Invites a portal user of the supplier and signs it in with a one-time code.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The company.</param>
    /// <param name="supplier">The supplier.</param>
    /// <returns>A client carrying the supplier session.</returns>
    public static Task<HttpClient> SignInSupplierAsync(this CustomerPortalTests.PortalApiFactory factory, CatalogWorld world, Guid supplier)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return SignInAsync(factory, world, supplier);
    }

    private static async Task<HttpClient> SignInAsync(CustomerPortalTests.PortalApiFactory factory, CatalogWorld world, Guid supplier)
    {
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = $"portal-{Guid.NewGuid():N}@supplier.test";
        _ = await PostCreatedAsync(staff, $"/api/v1/supplier-portal/suppliers/{supplier}/portal-users", new { name = "Pia", email, org_role = "ACCOUNTING" });
        var portal = factory.CreateHttpsClient();
        using var requested = await portal.PostJsonAsync("/api/v1/supplier-self-service/auth/login-request", new { email });
        var code = Assert.Single(factory.Mailer.Otps, o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;
        var session = await OkAsync(portal, "/api/v1/supplier-self-service/auth/verify", new { email, code });
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());
        return portal;
    }

    private static async Task<System.Text.Json.JsonElement> OkAsync(HttpClient client, string uri, object body)
    {
        using var response = await client.PostJsonAsync(uri, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
