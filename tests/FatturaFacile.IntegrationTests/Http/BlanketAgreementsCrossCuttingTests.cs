// <copyright file="BlanketAgreementsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BlanketAgreementsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BlanketAgreementsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        var responses = await SendEveryEndpointAsync(client, id, Root);

        Assert.Equal(9, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("BaDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendEveryEndpointAsync(client, Guid.CreateVersion7(), Root);

        Assert.Equal(9, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("BaReader");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await owner.CreateActiveAgreementAsync(Body(contact));
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{Root}/{agreement.Id()}";

        using var index = await client.GetAtAsync(Root);
        using var show = await client.GetAtAsync(path);
        using var store = await client.PostAsJsonAsync(Root, Body(contact));
        using var put = await client.PutAsJsonAsync(path, new { notes = "x" });
        using var suspend = await client.PostActionAsync(path + "/suspend");
        using var activate = await client.PostActionAsync(path + "/activate");
        using var close = await client.PostActionAsync(path + "/close");
        using var renew = await client.PostActionAsync(path + "/renew");
        using var callOff = await client.PostActionAsync(path + "/call-off", CallOffBody(Release(agreement.LineIds()[0], quantity: 1m)));
        var untouched = await owner.GetAgreementAsync(agreement.Id());

        Assert.Equal(HttpStatusCode.OK, index.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        foreach (var response in new[] { store, put, suspend, activate, close, renew, callOff })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(("active", 0m), (untouched.GetProperty("status").GetString(), untouched.GetProperty("total_called_off_amount").AsDecimal()));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var path = $"{Root}/{Guid.CreateVersion7()}";

        using var store = await client.PostAsJsonAsync(Root, new { });
        using var put = await client.PutAsJsonAsync(path, new { });
        using var activate = await client.PostActionAsync(path + "/activate");
        using var suspend = await client.PostActionAsync(path + "/suspend");
        using var close = await client.PostActionAsync(path + "/close");
        using var renew = await client.PostActionAsync(path + "/renew");
        using var callOff = await client.PostActionAsync(path + "/call-off");

        foreach (var response in new[] { store, put, activate, suspend, close, renew, callOff })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("BaIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ba-" + Guid.NewGuid().ToString("N");
        var body = Body(contact);

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var different = await client.PostIdempotentAsync(Root, Body(contact, validToOffset: 100), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task CallOff_WithAnIdempotencyKey_CreatesTheOrderOnlyOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("BaIdemCallOff");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync(Body(contact));
        var line = agreement.LineIds()[0];
        var path = $"{Root}/{agreement.Id()}/call-off";
        var key = "ba-call-off-" + Guid.NewGuid().ToString("N");
        var body = CallOffBody(Release(line, quantity: 10m));

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var different = await client.PostIdempotentAsync(path, CallOffBody(Release(line, quantity: 11m)), key);
        var afterReplay = await client.GetAgreementAsync(agreement.Id());
        using var otherKey = await client.PostIdempotentAsync(path, body, key + "-other");
        var afterOtherKey = await client.GetAgreementAsync(agreement.Id());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(10m, afterReplay.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal());
        Assert.Equal(HttpStatusCode.Created, otherKey.StatusCode);
        Assert.Equal(20m, afterOtherKey.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal());
    }

    private static async Task<List<HttpResponseMessage>> SendEveryEndpointAsync(HttpClient client, Guid id, string root)
    {
        var path = $"{root}/{id}";
        return
        [
            await client.GetAtAsync(root),
            await client.PostAsJsonAsync(root, new { }),
            await client.GetAtAsync(path),
            await client.PutAsJsonAsync(path, new { }),
            await client.PostActionAsync(path + "/activate"),
            await client.PostActionAsync(path + "/suspend"),
            await client.PostActionAsync(path + "/close"),
            await client.PostActionAsync(path + "/renew"),
            await client.PostActionAsync(path + "/call-off"),
        ];
    }
}
