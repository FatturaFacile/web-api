// <copyright file="LedgerUs1099AccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.EnasarcoTestSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.Us1099TestSupport;
using static FatturaFacile.IntegrationTests.Support.UsTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUs1099AccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string AnyId = Guid.NewGuid().ToString();

    [Fact]
    public async Task RecipientCreate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("U9IdemPost");
        var key = "u9-post-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(Us1099RecipientsRoot, RecipientBody(), key);
        using var replay = await world.Client.PostIdempotentAsync(Us1099RecipientsRoot, RecipientBody(), key);
        var list = await world.Client.ReadDataAsync(Us1099RecipientsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task PaymentUpdate_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("U9IdemPut");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var payment = await world.Client.CreatePaymentAsync(PaymentBody(recipient));
        var key = "u9-put-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PutIdempotentJsonAsync($"{Us1099PaymentsRoot}/{payment.Id()}", new { amount = 5 }, key);
        using var replay = await world.Client.PutIdempotentJsonAsync($"{Us1099PaymentsRoot}/{payment.Id()}", new { amount = 5 }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task RecipientDelete_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("U9IdemDelete");
        var recipient = await world.Client.CreateRecipientAsync(RecipientBody());
        var key = "u9-delete-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.DeleteIdempotentAsync($"{Us1099RecipientsRoot}/{recipient.Id()}", key);
        using var replay = await world.Client.DeleteIdempotentAsync($"{Us1099RecipientsRoot}/{recipient.Id()}", key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task EveryEndpoint_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("U9Access");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        (HttpMethod Method, string Path, object Body)[] endpoints =
        [
            (HttpMethod.Get, Us1099PaymentsRoot, new { }),
            (HttpMethod.Post, Us1099PaymentsRoot, new { }),
            (HttpMethod.Put, $"{Us1099PaymentsRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{Us1099PaymentsRoot}/{AnyId}", new { }),
            (HttpMethod.Get, Us1099RecipientsRoot, new { }),
            (HttpMethod.Post, Us1099RecipientsRoot, new { }),
            (HttpMethod.Put, $"{Us1099RecipientsRoot}/{AnyId}", new { }),
            (HttpMethod.Delete, $"{Us1099RecipientsRoot}/{AnyId}", new { }),
            (HttpMethod.Get, Us1099SummaryRoot + "?year=2026", new { }),
            (HttpMethod.Get, Us1099SupplierPaymentsRoot, new { }),
        ];

        foreach (var (method, path, body) in endpoints)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, await StatusAsync(anonymous, method, path, body));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(denied, method, path, body));
            Assert.Equal(HttpStatusCode.Forbidden, await StatusAsync(reader, method, path, body));
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        (HttpMethod Method, string Path)[] writes =
        [
            (HttpMethod.Post, Us1099PaymentsRoot),
            (HttpMethod.Put, $"{Us1099PaymentsRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{Us1099PaymentsRoot}/{AnyId}"),
            (HttpMethod.Post, Us1099RecipientsRoot),
            (HttpMethod.Put, $"{Us1099RecipientsRoot}/{AnyId}"),
            (HttpMethod.Delete, $"{Us1099RecipientsRoot}/{AnyId}"),
        ];

        foreach (var (method, path) in writes)
        {
            Assert.Equal(419, (int)await StatusAsync(client, method, path, new { }));
        }
    }

    private static async Task<HttpStatusCode> StatusAsync(HttpClient client, HttpMethod method, string path, object body)
    {
        using var request = new HttpRequestMessage(method, path);
        if (method != HttpMethod.Get && method != HttpMethod.Delete)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }
}
