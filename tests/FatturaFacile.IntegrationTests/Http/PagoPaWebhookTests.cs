// <copyright file="PagoPaWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public webhook PagoPA calls with a receipt, over HTTP: who may call it, and what a call does.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaWebhookTests(ApiFactory factory) : IClassFixture<ApiFactory>, IDisposable
{
    private const string Webhooks = "/api/v1/webhooks/pagopa/";
    private const string Secret = "pagopa-webhook-secret";
    private const string SignatureHeader = "X-PagoPa-Signature";

    private readonly List<HttpClient> _clients = [];
    private readonly HttpClient _anonymous = factory.CreateHttpsClient(handleCookies: false);

    /// <inheritdoc/>
    public void Dispose()
    {
        _anonymous.Dispose();
        foreach (var client in _clients)
        {
            client.Dispose();
        }
    }

    /// <summary>A signed receipt is applied to the debt position, once, however many times it is sent.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_AppliesASignedReceiptOnce()
    {
        var setup = await ConfigureAsync("PagoPaWebhook");
        var body = Receipt(setup.Iuv, 12200);

        using var first = await PostAsync(setup.Slug, body, PagoPaWebhookSignature.Sign(Secret, body));
        using var second = await PostAsync(setup.Slug, body, "sha256=" + PagoPaWebhookSignature.Sign(Secret, body).ToUpperInvariant());
        using var shown = await setup.Client.GetAtAsync($"{PagoPaTestSupport.Root}/debt-positions/{setup.Position}");

        var receipt = await first.DataAsync();
        Assert.Equal(setup.Position, receipt.GetProperty("debt_position_id").GetString());
        Assert.Equal("matched", receipt.GetProperty("reconciliation_status").GetString());
        Assert.Equal(12200, receipt.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal(receipt.Id(), (await second.DataAsync()).Id());
        var paid = await shown.HubDataAsync();
        Assert.Equal(12200, paid.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal("paid_rt", paid.GetProperty("payment_status").GetString());
    }

    /// <summary>A call without the signature of its body, or signed with another secret, is refused and applies nothing.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RefusesACallThatIsNotSigned()
    {
        var setup = await ConfigureAsync("PagoPaWebhookSignature");
        var body = Receipt(setup.Iuv, 12200);

        using var unsigned = await PostAsync(setup.Slug, body, signature: null);
        using var wrong = await PostAsync(setup.Slug, body, PagoPaWebhookSignature.Sign("another-secret", body));
        using var otherBody = await PostAsync(setup.Slug, body, PagoPaWebhookSignature.Sign(Secret, body + " "));
        using var shown = await setup.Client.GetAtAsync($"{PagoPaTestSupport.Root}/debt-positions/{setup.Position}");

        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, otherBody.StatusCode);
        Assert.Equal("pagopa_invalid_signature", (await wrong.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(0, (await shown.HubDataAsync()).GetProperty("paid_amount_cents").GetInt64());
    }

    /// <summary>An address nobody owns, or that belongs to a configuration that is switched off or deleted, is the same 404.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_HidesWhatDoesNotExist()
    {
        var setup = await ConfigureAsync("PagoPaWebhookUnknown");
        var body = Receipt(setup.Iuv, 100);
        var signature = PagoPaWebhookSignature.Sign(Secret, body);
        using var unknown = await PostAsync(new string('a', 40), body, signature);
        using var tooShort = await PostAsync("short", body, signature);
        using var switchedOff = await setup.Client.PutJsonAsync($"{PagoPaTestSupport.Root}/configs/{setup.Config}", new { is_active = false });
        _ = await switchedOff.HubDataAsync();
        using var inactive = await PostAsync(setup.Slug, body, signature);
        using var removed = await setup.Client.DeleteAsync(new Uri($"{PagoPaTestSupport.Root}/configs/{setup.Config}", UriKind.Relative));
        using var deleted = await PostAsync(setup.Slug, body, signature);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, tooShort.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inactive.StatusCode);
        Assert.Equal("pagopa_webhook_not_found", (await inactive.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    /// <summary>A signed body that is not a receipt is refused with the reasons.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receive_RefusesABodyThatIsNotAReceipt()
    {
        var setup = await ConfigureAsync("PagoPaWebhookBody");
        const string body = /*lang=json,strict*/ """{"iuv":"I1"}""";

        using var response = await PostAsync(setup.Slug, body, PagoPaWebhookSignature.Sign(Secret, body));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("payload"));
    }

    private static string Receipt(string iuv, long cents) =>
        JsonSerializer.Serialize(new Dictionary<string, object?> { ["iuv"] = iuv, ["ccp"] = "CCP-W", ["paid_amount_cents"] = cents, ["payment_timestamp"] = "2026-05-04T10:00:00Z" });

    private async Task<HttpResponseMessage> PostAsync(string slug, string body, string? signature)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(Webhooks + slug, UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        if (signature is not null)
        {
            _ = request.Headers.TryAddWithoutValidation(SignatureHeader, signature);
        }

        return await _anonymous.SendAsync(request);
    }

    private async Task<Setup> ConfigureAsync(string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _clients.Add(client);
        var config = await client.CreateConfigAsync(body => body["webhook_secret"] = Secret);
        var position = await client.CreatePositionAsync(config);
        var slug = (await factory.ReadConfigRowsAsync(world.Tenant)).Single().WebhookSlug;
        return new(client, config, position.Id(), position.GetProperty("iuv").GetString()!, slug);
    }

    private sealed record Setup(HttpClient Client, string Config, string Position, string Iuv, string Slug);
}
