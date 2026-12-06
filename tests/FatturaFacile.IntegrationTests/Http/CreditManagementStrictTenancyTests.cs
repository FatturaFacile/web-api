// <copyright file="CreditManagementStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CreditManagementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CreditManagementStrictTenancyTests(ApiFactory factory, TenantContextTests.StrictFactory strict)
    : IClassFixture<ApiFactory>, IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await strict.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var profile = await client.GetAtAsync($"{CustomerCreditRoot}/{id}");
        using var status = await client.GetAtAsync($"{ReceivablesRoot}/customers/{id}/credit");
        using var check = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={id}");
        using var store = await client.PostAsJsonAsync($"{ReceivablesRoot}/credit-limits", new { });
        using var release = await client.PostAsJsonAsync($"{CustomerCreditRoot}/holds/{id}/release", new { });

        foreach (var response in new[] { profile, status, check, store, release })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("missing_request_context", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task AnotherTenantsCreditData_IsHiddenAndNeverChanged()
    {
        var world = await factory.SeedCatalogWorldAsync("CmTenancy");
        var other = await factory.SeedCatalogWorldAsync("CmTenancyOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignLimit = await otherClient.CreateLimitAsync(LimitBody(foreignContact, 777m));
        var foreignOverride = await otherClient.GrantOverrideAsync(foreignContact);
        var foreignHold = await factory.SeedHoldAsync(otherClient, other.Tenant, foreignContact);
        var limitPath = $"{ReceivablesRoot}/credit-limits/{foreignLimit.Id()}";

        using var profile = await client.GetAtAsync($"{CustomerCreditRoot}/{foreignContact}");
        using var status = await client.GetAtAsync($"{ReceivablesRoot}/customers/{foreignContact}/credit");
        using var limits = await client.GetAtAsync($"{ReceivablesRoot}/customers/{foreignContact}/credit-limits");
        using var risk = await client.GetAtAsync($"{ReceivablesRoot}/customers/{foreignContact}/risk");
        using var put = await client.PutAsJsonAsync(limitPath, new { granted_limit = 1 });
        using var delete = await client.DeleteAtAsync(limitPath);
        using var grant = await client.PostAsJsonAsync($"{ReceivablesRoot}/customers/{foreignContact}/overrides", new { scope = "all", reason = "Key account" });
        using var revoke = await client.PostActionAsync($"{ReceivablesRoot}/overrides/{foreignOverride.Id()}/revoke");
        using var release = await client.PostActionAsync($"{CustomerCreditRoot}/holds/{foreignHold}/release");
        using var store = await client.PostAsJsonAsync($"{ReceivablesRoot}/credit-limits", LimitBody(foreignContact));
        using var setLimit = await client.PostAsJsonAsync($"{CustomerCreditRoot}/limit", new { customer_id = foreignContact, credit_limit = 5 });
        using var check = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={foreignContact}");
        var foreignLimits = await otherClient.GetCreditDataAsync($"{ReceivablesRoot}/customers/{foreignContact}/credit-limits");
        var foreignStatus = await otherClient.GetCreditDataAsync($"{ReceivablesRoot}/customers/{foreignContact}/credit");
        var ownLimits = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");

        foreach (var response in new[] { profile, status, limits, risk, put, delete, grant, revoke, release })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        foreach (var response in new[] { store, setLimit, check })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("customer_id"));
        }

        var kept = Assert.Single(foreignLimits.EnumerateArray());
        Assert.Equal((777m, foreignLimit.Id()), (kept.GetProperty("granted_limit").AsDecimal(), kept.Id()));
        Assert.Equal([foreignOverride.Id()], foreignStatus.GetProperty("overrides").EnumerateArray().Select(row => row.Id()));
        Assert.Empty(ownLimits.EnumerateArray());
    }

    [Fact]
    public async Task EachTenantKeepsItsOwnLimitsForTheSameKindOfCustomer()
    {
        var world = await factory.SeedCatalogWorldAsync("CmTenancyOwn");
        var other = await factory.SeedCatalogWorldAsync("CmTenancyOwnOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);

        _ = await client.CreateLimitAsync(LimitBody(contact, 111m));
        _ = await otherClient.CreateLimitAsync(LimitBody(foreignContact, 222m));
        var own = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");
        var foreign = await otherClient.GetCreditDataAsync($"{CustomerCreditRoot}/{foreignContact}");

        Assert.Equal(111m, own.GetProperty("credit_limit").AsDecimal());
        Assert.Equal(222m, foreign.GetProperty("credit_limit").AsDecimal());
    }
}
