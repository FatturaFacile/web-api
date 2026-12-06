// <copyright file="CreditManagementCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CreditManagementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CreditManagementCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendEveryEndpointAsync(client, Guid.CreateVersion7());

        Assert.Equal(12, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("CmDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendEveryEndpointAsync(client, Guid.CreateVersion7());

        Assert.Equal(12, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("CmReader");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var limit = await owner.CreateLimitAsync(LimitBody(contact));
        var granted = await owner.GrantOverrideAsync(contact);
        var hold = await factory.SeedHoldAsync(owner, world.Tenant, contact);
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var profile = await client.GetAtAsync($"{CustomerCreditRoot}/{contact}");
        using var status = await client.GetAtAsync($"{ReceivablesRoot}/customers/{contact}/credit");
        using var limits = await client.GetAtAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");
        using var risk = await client.GetAtAsync($"{ReceivablesRoot}/customers/{contact}/risk");
        using var check = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={contact}");
        var writes = await SendWritesAsync(client, contact, limit.Id(), granted.Id(), hold);
        var untouched = await owner.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");

        foreach (var response in new[] { profile, status, limits, risk, check })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        Assert.Equal(7, writes.Count);
        foreach (var response in writes)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }

        Assert.Single(untouched.EnumerateArray());
    }

    [Fact]
    public async Task WriterThatIsNotACreditManager_IsForbiddenToChangeCredit()
    {
        var world = await factory.SeedCatalogWorldAsync("CmSales");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var salesEmail = await factory.AddUserWithRoleAsync(world.Tenant, "CmSales", SalesRole);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var limit = await owner.CreateLimitAsync(LimitBody(contact));
        var granted = await owner.GrantOverrideAsync(contact);
        var hold = await factory.SeedHoldAsync(owner, world.Tenant, contact);
        using var client = await factory.CreateBearerClientAsync(salesEmail);

        using var profile = await client.GetAtAsync($"{CustomerCreditRoot}/{contact}");
        using var risk = await client.GetAtAsync($"{ReceivablesRoot}/customers/{contact}/risk");
        var writes = await SendWritesAsync(client, contact, limit.Id(), granted.Id(), hold);
        var untouched = await owner.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");

        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, risk.StatusCode);
        Assert.Equal(7, writes.Count);
        foreach (var response in writes)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }

        Assert.Single(untouched.EnumerateArray());
    }

    [Fact]
    public async Task SalesManager_CanManageCredit()
    {
        var world = await factory.SeedCatalogWorldAsync("CmManager");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var managerEmail = await factory.AddUserWithRoleAsync(world.Tenant, "CmManager", SalesManagerRole);
        using var client = await factory.CreateBearerClientAsync(managerEmail);

        var limit = await client.CreateLimitAsync(LimitBody(contact, 750m));
        var granted = await client.GrantOverrideAsync(contact);
        using var setLimit = await client.PostAsJsonAsync($"{CustomerCreditRoot}/limit", new { customer_id = contact, credit_limit = 900 });

        Assert.Equal(750m, limit.GetProperty("granted_limit").AsDecimal());
        Assert.NotNull(granted.Id());
        Assert.Equal(HttpStatusCode.OK, setLimit.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var contact = Guid.CreateVersion7();
        var id = Guid.CreateVersion7();

        var writes = await SendWritesAsync(client, contact, id.ToString(), id.ToString(), id);

        Assert.Equal(7, writes.Count);
        foreach (var response in writes)
        {
            Assert.Equal(419, (int)response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task StoreLimit_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("CmIdemLimit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "cm-limit-" + Guid.NewGuid().ToString("N");
        var path = $"{ReceivablesRoot}/credit-limits";
        var body = LimitBody(contact);

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var different = await client.PostIdempotentAsync(path, LimitBody(contact, 2000m), key);
        var history = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(), (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single(history.EnumerateArray());
    }

    [Fact]
    public async Task GrantOverride_WithAnIdempotencyKey_GrantsItOnlyOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("CmIdemOverride");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "cm-override-" + Guid.NewGuid().ToString("N");
        var path = $"{ReceivablesRoot}/customers/{contact}/overrides";
        var body = new { scope = "order", reason = "Strategic customer" };

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        var status = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Single(status.GetProperty("overrides").EnumerateArray());
    }

    private static async Task<List<HttpResponseMessage>> SendEveryEndpointAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses =
        [
            await client.GetAtAsync($"{CustomerCreditRoot}/{id}"),
            await client.GetAtAsync($"{ReceivablesRoot}/customers/{id}/credit"),
            await client.GetAtAsync($"{ReceivablesRoot}/customers/{id}/credit-limits"),
            await client.GetAtAsync($"{ReceivablesRoot}/customers/{id}/risk"),
            await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={id}"),
        ];
        responses.AddRange(await SendWritesAsync(client, id, id.ToString(), id.ToString(), id));
        return responses;
    }

    private static async Task<List<HttpResponseMessage>> SendWritesAsync(HttpClient client, Guid customer, string limitId, string overrideId, Guid holdId) =>
    [
        await client.PostAsJsonAsync($"{CustomerCreditRoot}/limit", new { customer_id = customer, credit_limit = 10 }),
        await client.PostAsJsonAsync($"{CustomerCreditRoot}/holds/{holdId}/release", new { }),
        await client.PostAsJsonAsync($"{ReceivablesRoot}/credit-limits", LimitBody(customer)),
        await client.PutAsJsonAsync($"{ReceivablesRoot}/credit-limits/{limitId}", new { notes = "x" }),
        await client.DeleteAtAsync($"{ReceivablesRoot}/credit-limits/{limitId}"),
        await client.PostAsJsonAsync($"{ReceivablesRoot}/customers/{customer}/overrides", new { scope = "all", reason = "Key account" }),
        await client.PostAsJsonAsync($"{ReceivablesRoot}/overrides/{overrideId}/revoke", new { }),
    ];
}
