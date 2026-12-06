// <copyright file="InvoicingQuotesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingQuotesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicingDocumentsTestSupport.QuotesRoot;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        using var index = await anonymous.GetAtAsync(Root);
        using var show = await anonymous.GetAtAsync($"{Root}/{id}");
        using var store = await anonymous.PostAsJsonAsync(Root, new { });
        using var submit = await anonymous.PostAsJsonAsync($"{Root}/{id}/submit-for-approval", new { });
        using var approve = await anonymous.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var reject = await anonymous.PostAsJsonAsync($"{Root}/{id}/reject", new { });
        using var accept = await anonymous.PostAsJsonAsync($"{Root}/{id}/accept", new { });
        using var convert = await anonymous.PostAsJsonAsync($"{Root}/{id}/convert", new { });

        foreach (var response in new[] { index, show, store, submit, approve, reject, accept, convert })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        using var index = await denied.GetAtAsync(Root);
        using var show = await denied.GetAtAsync($"{Root}/{id}");
        using var submit = await denied.PostAsJsonAsync($"{Root}/{id}/submit-for-approval", new { });

        Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, submit.StatusCode);
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await owner.CreateQuoteAsync(contact)).Id();

        using var index = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{id}");
        using var store = await reader.PostAsJsonAsync(Root, QuotesTestSupport.Body(contact));
        using var submit = await reader.PostAsJsonAsync($"{Root}/{id}/submit-for-approval", new { });
        using var approve = await reader.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var reject = await reader.PostAsJsonAsync($"{Root}/{id}/reject", new { });
        using var accept = await reader.PostAsJsonAsync($"{Root}/{id}/accept", new { });
        using var convert = await reader.PostAsJsonAsync($"{Root}/{id}/convert", new { });

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        foreach (var response in new[] { store, submit, approve, reject, accept, convert })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}/submit-for-approval";

        using var withoutToken = await client.PostAsJsonAsync(path, new { });
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.NotEqual(419, (int)withToken.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "invquote-" + Guid.NewGuid().ToString("N");
        var body = QuotesTestSupport.Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").Id(),
            (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task SubmitForApproval_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();
        var key = "submit-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/{id}/submit-for-approval", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{id}/submit-for-approval", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrDecideOnTheQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesOwner");
        var other = await factory.SeedCatalogWorldAsync("InvQuotesOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await owner.SubmittedQuoteAsync(contact);

        using var show = await intruder.GetAtAsync($"{Root}/{id}");
        using var approve = await intruder.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        using var reject = await intruder.PostAsJsonAsync($"{Root}/{id}/reject", new { });
        using var accept = await intruder.PostAsJsonAsync($"{Root}/{id}/accept", new { });
        using var list = await intruder.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, accept.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }
}
