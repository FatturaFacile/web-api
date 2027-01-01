// <copyright file="SupplierBankChangeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the bank detail changes of suppliers.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierBankChangeTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";
    private const string Iban = "CH9300762011623852957";

    /// <summary>A change needs a callback and two approvers who did not ask for it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Change_NeedsCallbackAndTwoOtherApprovers()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpBank");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-B1");
        var (_, firstEmail) = await factory.AddMemberAsync(world.Tenant, "first", TenantRoles.Admin);
        var (_, secondEmail) = await factory.AddMemberAsync(world.Tenant, "second", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "clerk", TenantRoles.Member, "supplier_portal.write");
        using var requester = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await factory.CreateBearerClientAsync(firstEmail);
        using var second = await factory.CreateBearerClientAsync(secondEmail);
        using var clerk = await factory.CreateBearerClientAsync(memberEmail);

        using var invalid = await requester.PostJsonAsync($"{Staff}/bank-changes", new { supplier_id = supplier, account_holder = "A", iban = "CH0000000000000000000" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var change = await PostCreatedAsync(requester, $"{Staff}/bank-changes", new { supplier_id = supplier, account_holder = "Supplier SA", iban = Iban });
        using var second_open = await requester.PostJsonAsync($"{Staff}/bank-changes", new { supplier_id = supplier, account_holder = "Supplier SA", iban = Iban });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second_open.StatusCode);
        var path = $"{Staff}/bank-changes/{change.Id()}";

        using var own = await requester.PostJsonAsync($"{path}/verify-callback", new { note = "called" });
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        using var unprivileged = await clerk.PostJsonAsync($"{path}/verify-callback", new { note = "called" });
        Assert.Equal(HttpStatusCode.Forbidden, unprivileged.StatusCode);
        using var early = await first.PostJsonAsync($"{path}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("pending", (await OkAsync(first, $"{path}/verify-callback", new { note = "called" })).GetProperty("status").GetString());
        Assert.Equal("pending", (await OkAsync(first, $"{path}/approve", new { })).GetProperty("status").GetString());
        using var twice = await first.PostJsonAsync($"{path}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal("applied", (await OkAsync(second, $"{path}/approve", new { comment = "ok" })).GetProperty("status").GetString());
        using var done = await requester.PostJsonAsync($"{path}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, done.StatusCode);
        using var same = await requester.PostJsonAsync($"{Staff}/bank-changes", new { supplier_id = supplier, account_holder = "Supplier SA", iban = Iban });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, same.StatusCode);
        Assert.Equal(1, (await DataAsync(requester, $"{Staff}/bank-changes?status=applied&supplier_id={supplier}")).GetArrayLength());
        _ = await DataAsync(requester, path);
        Assert.Equal(0, (await DataAsync(requester, $"{Staff}/summary")).GetProperty("bank_changes_pending").GetInt32());
    }

    /// <summary>The supplier asks from the portal, sees a hidden IBAN and only its own requests.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Portal_SeesOnlyItsOwnRequestsMasked()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpBankSelf");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-B2");
        var other = await factory.AddSupplierAsync(world.Tenant, "SP-B3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = $"bank-{Guid.NewGuid():N}@supplier.test";
        _ = await PostCreatedAsync(client, $"{Staff}/suppliers/{supplier}/portal-users", new { name = "Bea", email, org_role = "ACCOUNTING" });
        var foreign = await PostCreatedAsync(client, $"{Staff}/bank-changes", new { supplier_id = other, account_holder = "Other", iban = Iban });
        using var portal = factory.CreateHttpsClient();
        using var requested = await portal.PostJsonAsync($"{Self}/auth/login-request", new { email });
        var code = Assert.Single(factory.Mailer.Otps, o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;
        var session = await OkAsync(portal, $"{Self}/auth/verify", new { email, code });
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());

        var mine = await PostCreatedAsync(portal, $"{Self}/bank-changes", new { account_holder = "Supplier SA", iban = Iban, supplier_id = other });
        var list = await DataAsync(portal, $"{Self}/bank-changes");
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(mine.Id(), list[0].Id());
        Assert.NotEqual(foreign.Id(), list[0].Id());
        Assert.DoesNotContain(Iban, list.GetRawText(), StringComparison.Ordinal);
        using var rejected = await client.PostJsonAsync($"{Staff}/bank-changes/{mine.Id()}/reject", new { reason = "Not confirmed" });
        _ = await rejected.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal("Not confirmed", (await DataAsync(portal, $"{Self}/bank-changes"))[0].GetProperty("rejection_reason").GetString());
    }

    private static async Task<System.Text.Json.JsonElement> OkAsync(HttpClient client, string uri, object body)
    {
        using var response = await client.PostJsonAsync(uri, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
