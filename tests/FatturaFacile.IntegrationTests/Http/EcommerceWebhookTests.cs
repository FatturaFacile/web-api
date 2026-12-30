// <copyright file="EcommerceWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The public webhook of the shops: signature, replay protection, tenant routing and failure recovery.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class EcommerceWebhookTests(EcommerceFactory factory) : IClassFixture<EcommerceFactory>
{
    private const string Channels = "/api/v1/ecommerce/channels";
    private const string Hook = "/api/v1/webhooks/ecommerce/";

    [Fact]
    public async Task Delivery_ImportsTheOrderOnce_AndAcknowledgesItsReplay()
    {
        var (_, id) = await SeedChannelAsync("HookReplay");
        using var shop = factory.CreateHttpsClient(handleCookies: false);
        factory.Shop.Orders.Clear();
        factory.Shop.Orders.Add(ScriptedShop.Order("2001"));
        var delivery = "d-" + Guid.NewGuid().ToString("N");

        using var first = await PostAsync(shop, id, ScriptedShop.ValidSignature, delivery);
        using var replay = await PostAsync(shop, id, ScriptedShop.ValidSignature, delivery);

        // A delivery is known by its body too: a later one about the same order says something else
        using var fresh = await PostAsync(shop, id, ScriptedShop.ValidSignature, "d-" + Guid.NewGuid().ToString("N"), "order.updated");
        factory.Shop.Orders.Clear();

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var imported = await EcommerceChannelsTests.DataAsync(first);
        Assert.Equal(1, imported.GetProperty("events").GetInt32());
        Assert.Equal(1, imported.GetProperty("imported").GetInt32());
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        var replayed = await EcommerceChannelsTests.DataAsync(replay);
        Assert.True(replayed.GetProperty("replayed").GetBoolean());
        Assert.False(replayed.TryGetProperty("imported", out _));
        var updated = await EcommerceChannelsTests.DataAsync(fresh);
        Assert.Equal(0, updated.GetProperty("imported").GetInt32());
        Assert.Equal(1, updated.GetProperty("events").GetInt32());
    }

    [Fact]
    public async Task Delivery_WithABadSignature_IsRefused()
    {
        var (_, id) = await SeedChannelAsync("HookSignature");
        using var shop = factory.CreateHttpsClient(handleCookies: false);

        using var wrong = await PostAsync(shop, id, "forged", "d-1");
        using var missing = await PostAsync(shop, id, signature: null, "d-2");

        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
    }

    [Fact]
    public async Task Delivery_ForAnUnknownOrInactiveChannel_IsNotFound()
    {
        var (owner, id) = await SeedChannelAsync("HookUnknown");
        using var shop = factory.CreateHttpsClient(handleCookies: false);
        using var disabled = await owner.PutAsJsonAsync($"{Channels}/{id}", new { is_active = false });

        using var unknown = await PostAsync(shop, Guid.NewGuid().ToString(), ScriptedShop.ValidSignature, "d-3");
        using var inactive = await PostAsync(shop, id, ScriptedShop.ValidSignature, "d-4");
        using var malformed = await shop.PostAsync(new Uri(Hook + "not-a-guid", UriKind.Relative), new StringContent("{}", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.OK, disabled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
    }

    [Fact]
    public async Task Delivery_ThatFails_CanBeRetried()
    {
        var (_, id) = await SeedChannelAsync("HookRetry");
        using var shop = factory.CreateHttpsClient(handleCookies: false);
        factory.Shop.Orders.Clear();
        factory.Shop.Orders.Add(ScriptedShop.Order("3001"));
        var delivery = "d-" + Guid.NewGuid().ToString("N");

        factory.Shop.Failing = true;
        using var failed = await PostAsync(shop, id, ScriptedShop.ValidSignature, delivery);
        factory.Shop.Failing = false;
        using var retried = await PostAsync(shop, id, ScriptedShop.ValidSignature, delivery);
        factory.Shop.Orders.Clear();

        Assert.Equal(HttpStatusCode.BadGateway, failed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retried.StatusCode);
        Assert.Equal(1, (await EcommerceChannelsTests.DataAsync(retried)).GetProperty("imported").GetInt32());
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string id, string? signature, string delivery, string topic = "order.created")
    {
        var request = new HttpRequestMessage(HttpMethod.Post, new Uri(Hook + id, UriKind.Relative))
        {
            Content = new StringContent($$"""{"event":"{{topic}}"}""", Encoding.UTF8, "application/json"),
        };
        if (signature is not null)
        {
            request.Headers.Add("X-Test-Signature", signature);
        }

        request.Headers.Add("X-Test-Delivery", delivery);
        return client.SendAsync(request);
    }

    private async Task<(HttpClient Owner, string Id)> SeedChannelAsync(string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Channels, EcommerceChannelsTests.WooChannel(label));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return (owner, (await EcommerceChannelsTests.DataAsync(created)).Id());
    }
}
