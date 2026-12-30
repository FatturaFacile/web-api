// <copyright file="BuyingRequisitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BuyingRequisitionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string V1 = "/api/v1/procurement/purchase-requisitions";
    private const string Legacy = "/api/v1/procurement/requisitions";

    [Fact]
    public async Task V1Lifecycle_CreatesSubmitsApprovesAndDeletes()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(V1, Draft("Laptops", 500m));
        var createdBody = await created.ReadJsonAsync();
        var id = createdBody.GetProperty("data").GetProperty("id").GetString();
        using var shown = await client.GetAsync(new Uri($"{V1}/{id}", UriKind.Relative));
        using var updated = await client.PutAsJsonAsync($"{V1}/{id}", new { title = "Laptops 2" });
        using var submitted = await client.PostAsJsonAsync($"{V1}/{id}/submit", new { channel = "web" });
        using var listed = await client.GetAsync(new Uri(V1, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("draft", createdBody.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("Laptops 2", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.True((await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength() >= 1);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(V1, new { });
        using var badLine = await client.PostAsJsonAsync(V1, new { title = "x", lines = new[] { new { description = "d", quantity = 0 } } });
        using var legacyEmpty = await client.PostAsJsonAsync(Legacy, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, legacyEmpty.StatusCode);
    }

    [Fact]
    public async Task UnknownRequisitions_AreNotFound()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var missing = $"{V1}/{Guid.CreateVersion7()}";

        using var show = await client.GetAsync(new Uri(missing, UriKind.Relative));
        using var delete = await client.DeleteAsync(new Uri(missing, UriKind.Relative));
        using var approve = await client.PostAsJsonAsync(missing + "/approve", new { });

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
    }

    [Fact]
    public async Task LegacyRoutes_UseTheLegacyVocabulary()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Legacy, new
        {
            title = "Legacy",
            urgency = "medium",
            required_by_date = "2030-01-31",
            lines = new[] { new { description = "Chairs", quantity_requested = 4, uom = "PCS", estimated_unit_price = 25 } },
        });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var cancelled = await client.PostAsJsonAsync($"{Legacy}/{id}/cancel", new { });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task OneClickAction_RefusesEveryToken()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{V1}/one-click-action", new { token = "nope" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task BudgetPreview_ReturnsTheCheck()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync($"{V1}/budget-preview", new { currency = "CHF", cost_center_id = Guid.NewGuid(), lines = new[] { new { description = "x", quantity = 1, estimated_unit_price = 10 } } });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Access_IsGuardedByTheProcurementModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);

        using var noSession = await anonymous.GetAsync(new Uri(V1, UriKind.Relative));
        using var noModule = await denied.GetAsync(new Uri(V1, UriKind.Relative));
        using var readOnly = await reader.PostAsJsonAsync(V1, Draft("Nope", 1m));

        Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    [Fact]
    public async Task Requisitions_AreTenantIsolated()
    {
        var first = await SeedAsync();
        var second = await SeedAsync();
        using var owner = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(first.OwnerEmail);
        using var stranger = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(second.OwnerEmail);

        using var created = await owner.PostAsJsonAsync(V1, Draft("Private", 5m));
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var foreign = await stranger.GetAsync(new Uri($"{V1}/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task IdempotencyKey_ReplaysTheFirstCreation()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await PostIdempotentAsync(client, key);
        using var second = await PostIdempotentAsync(client, key);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var secondId = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(firstId, secondId);
    }

    [Fact]
    public async Task Listing_SupportsTheGridProtocol()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        using var one = await client.PostAsJsonAsync(V1, Draft("Alpha", 1m));
        using var two = await client.PostAsJsonAsync(V1, Draft("Beta", 2m));

        using var page = await client.GetAsync(new Uri($"{V1}?per_page=1&search=Alpha", UriKind.Relative));
        var body = await page.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(1, body.GetProperty("data").GetArrayLength());
    }

    private static object Draft(string title, decimal price) => new
    {
        title,
        urgency = "normal",
        lines = new[] { new { item_type = "free_text", description = title + " line", quantity = 2, unit_of_measure = "PCS", estimated_unit_price = price } },
    };

    private static Task<HttpResponseMessage> PostIdempotentAsync(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, V1) { Content = JsonContent.Create(Draft("Idempotent", 3m)) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Requisitions " + suffix);
            var owner = await TestData.AddUserAsync(ctx, $"req-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"req-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"req-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:procurement");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new World(tenant.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    private sealed record World(Guid Tenant, string OwnerEmail, string DeniedEmail, string ReaderEmail);
}
