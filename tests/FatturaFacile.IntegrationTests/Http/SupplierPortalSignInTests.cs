// <copyright file="SupplierPortalSignInTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the single use and the attempt limit of the supplier sign-in.</summary>
/// <param name="factory">The API factory, capturing mails and files. Its own, so the rate limit starts at zero.</param>
public sealed class SupplierPortalSignInTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";

    /// <summary>A code opens one session, even when presented twice at once, and dies after five wrong guesses.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Code_IsSingleUseAndLimited()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpOnce");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = $"bea-{Guid.NewGuid():N}@supplier.test";
        _ = await PostCreatedAsync(client, $"{Staff}/suppliers/{supplier}/portal-users", new { name = "Bea", email, org_role = "ADMIN" });

        using var portal = factory.CreateHttpsClient();
        using var requested = await portal.PostJsonAsync($"{Self}/auth/login-request", new { email });
        var code = Assert.Single(factory.Mailer.Otps, o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;
        var answers = await Task.WhenAll(
            portal.PostJsonAsync($"{Self}/auth/verify", new { email, code }),
            portal.PostJsonAsync($"{Self}/auth/verify", new { email, code }));
        Assert.Single(answers, a => a.StatusCode == HttpStatusCode.OK);
        foreach (var answer in answers)
        {
            answer.Dispose();
        }

        using var again = await portal.PostJsonAsync($"{Self}/auth/login-request", new { email });
        var next = factory.Mailer.Otps
            .Where(o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal))
            .Select(o => o.Code)
            .FirstOrDefault(c => !string.Equals(c, code, StringComparison.Ordinal)) ?? code;
        var miss = string.Equals(next, "000000", StringComparison.Ordinal) ? "111111" : "000000";
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var refused = await portal.PostJsonAsync($"{Self}/auth/verify", new { email, code = miss });
            Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        }

        using var locked = await portal.PostJsonAsync($"{Self}/auth/verify", new { email, code = next });
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
    }
}
