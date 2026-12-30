// <copyright file="ElectronicSignatureWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public callback of the signature providers: the HMAC credential, the events it applies and what it ignores.</summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureWebhookTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    private const string Secret = "whsec-test-secret";
    private const string Webhooks = "/api/v1/webhooks/signatures";

    [Fact]
    public async Task Completed_MovesAnOpenEnvelope_AndIsAudited()
    {
        var (client, envelopeId, externalId) = await SeedAsync("SigHookDone");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await PostAsync(anonymous, "swisscom", Body(externalId, "completed"));

        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("data").GetProperty("received").GetBoolean());
        using var show = await owner.GetAtAsync($"{Root}/envelopes/{envelopeId}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("completed_at").ValueKind);
        var events = await AuditEventsAsync(owner, envelopeId);
        Assert.Contains("provider_callback", events);
        Assert.Contains("envelope_completed", events);
    }

    [Fact]
    public async Task Declined_ClosesTheEnvelope_AndCancelsTheOpenRecipients()
    {
        var (client, envelopeId, externalId) = await SeedAsync("SigHookDecl");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await PostAsync(anonymous, "swisscom", Body(externalId, "DECLINED"), new HookOptions { HeaderName = "X-Signature", Prefix = "sha256=" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var show = await owner.GetAtAsync($"{Root}/envelopes/{envelopeId}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("declined", data.GetProperty("status").GetString());
        Assert.All(data.GetProperty("recipients").EnumerateArray(), r => Assert.Equal("cancelled", r.GetProperty("status").GetString()));
        Assert.Contains("envelope_declined", await AuditEventsAsync(owner, envelopeId));
    }

    [Theory]
    [InlineData("expired", "expired", "envelope_expired")]
    [InlineData("voided", "cancelled", "envelope_cancelled")]
    public async Task OtherClosingEvents_MoveTheEnvelope(string provider, string status, string audit)
    {
        var (client, envelopeId, externalId) = await SeedAsync("SigHook" + status);
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await PostAsync(anonymous, "swisscom", Body(externalId, provider));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var show = await owner.GetAtAsync($"{Root}/envelopes/{envelopeId}");
        Assert.Equal(status, (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Contains(audit, await AuditEventsAsync(owner, envelopeId));
    }

    [Fact]
    public async Task InformationalEvents_AndRepeatedCallbacks_ChangeNothing()
    {
        var (client, envelopeId, externalId) = await SeedAsync("SigHookInfo");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var viewed = await PostAsync(anonymous, "swisscom", Body(externalId, "viewed"));
        using var done = await PostAsync(anonymous, "swisscom", Body(externalId, "completed"));
        using var again = await PostAsync(anonymous, "swisscom", Body(externalId, "declined"));

        Assert.Equal(HttpStatusCode.OK, viewed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        using var show = await owner.GetAtAsync($"{Root}/envelopes/{envelopeId}");
        Assert.Equal("completed", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var events = await AuditEventsAsync(owner, envelopeId);
        Assert.Equal(3, events.Count(e => string.Equals(e, "provider_callback", StringComparison.Ordinal)));
        Assert.DoesNotContain("envelope_declined", events);
    }

    [Fact]
    public async Task ACallbackWithoutAValidSignature_IsRefused_AndChangesNothing()
    {
        var (client, envelopeId, externalId) = await SeedAsync("SigHookBad");
        using var owner = client;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = Body(externalId, "completed");

        using var unsigned = await PostAsync(anonymous, "swisscom", body, new HookOptions { Sign = false });
        using var wrong = await PostAsync(anonymous, "swisscom", body, new HookOptions { SecretOverride = "another-secret" });
        using var shortHex = await PostAsync(anonymous, "swisscom", body, new HookOptions { RawSignature = "abcd" });
        using var notHex = await PostAsync(anonymous, "swisscom", body, new HookOptions { RawSignature = new string('z', 64) });
        using var tampered = await PostAsync(anonymous, "swisscom", body, new HookOptions { SignedBody = Body(externalId, "declined") });

        foreach (var response in new[] { unsigned, wrong, shortHex, notHex, tampered })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal("signature_webhook_unauthorized", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }

        using var show = await owner.GetAtAsync($"{Root}/envelopes/{envelopeId}");
        Assert.Equal("pending", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task AnEnvelopeWithoutASecret_CannotBeCalledBack()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigHookNoSecret");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var config = await client.PostAsJsonAsync($"{Root}/providers", new { name = "No secret", provider = "swisscom", jurisdiction = "CH", is_sandbox = true, is_active = true, is_default = false, credentials = new { api_key = "k" } });
        var configId = (await config.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        var (_, withoutSecret) = await NewEnvelopeAsync(client, configId);
        var (_, withoutConfig) = await NewEnvelopeAsync(client, configId: null);
        var (_, withGhostConfig) = await NewEnvelopeAsync(client, Guid.NewGuid().ToString());

        using var first = await PostAsync(anonymous, "swisscom", Body(withoutSecret, "completed"));
        using var second = await PostAsync(anonymous, "swisscom", Body(withoutConfig, "completed"));
        using var third = await PostAsync(anonymous, "swisscom", Body(withGhostConfig, "completed"));

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, third.StatusCode);
    }

    [Fact]
    public async Task UnknownProviders_BadBodies_AndUnknownEnvelopes_AreAnsweredApart()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknownEnvelope = Body("no-such-envelope", "completed");

        using var nobody = await PostAsync(anonymous, "nobody", unknownEnvelope);
        using var native = await PostAsync(anonymous, "native", unknownEnvelope);
        using var notJson = await PostAsync(anonymous, "swisscom", "not json");
        using var array = await PostAsync(anonymous, "swisscom", "[1]");
        using var noId = await PostAsync(anonymous, "swisscom", /*lang=json,strict*/ """{"status":"completed"}""");
        using var ghost = await PostAsync(anonymous, "SwissCom", unknownEnvelope, new HookOptions { Sign = false });

        Assert.Equal(HttpStatusCode.NotFound, nobody.StatusCode);
        Assert.Equal("signature_webhook_provider_unknown", (await nobody.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, native.StatusCode);
        foreach (var response in new[] { notJson, array, noId })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("signature_webhook_payload_invalid", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }

        Assert.Equal(HttpStatusCode.OK, ghost.StatusCode);
        Assert.True((await ghost.ReadJsonAsync()).GetProperty("data").GetProperty("received").GetBoolean());
    }

    [Fact]
    public async Task TheCallback_IsRateLimitedPerClientAddress()
    {
        await using var throttled = new SignatureThrottledFactory();
        using var anonymous = throttled.CreateHttpsClient(handleCookies: false);

        using var first = await PostAsync(anonymous, "nobody", Body("x", "completed"), new HookOptions { Sign = false });
        using var second = await PostAsync(anonymous, "nobody", Body("x", "completed"), new HookOptions { Sign = false });
        using var third = await PostAsync(anonymous, "nobody", Body("x", "completed"), new HookOptions { Sign = false });

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }

    private static string Body(string externalId, string status) => JsonSerializer.Serialize(new { envelope_id = externalId, status });

    private static async Task<List<string>> AuditEventsAsync(HttpClient client, string envelopeId)
    {
        using var audit = await client.GetAtAsync($"{Root}/envelopes/{envelopeId}/audit");
        return [.. (await audit.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(e => e.GetProperty("event").GetString()!)];
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string provider, string body, HookOptions? options = null)
    {
        options ??= new HookOptions();
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{Webhooks}/{provider}") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        var signed = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(options.SecretOverride ?? Secret), Encoding.UTF8.GetBytes(options.SignedBody ?? body)));
        var signature = options.RawSignature ?? (options.Sign ? options.Prefix + signed : null);
        if (signature is not null)
        {
            request.Headers.Add(options.HeaderName, signature);
        }

        return await client.SendAsync(request);
    }

    private async Task<(HttpClient Client, string EnvelopeId, string ExternalId)> SeedAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var config = await client.PostAsJsonAsync($"{Root}/providers", new { name = "Callbacks", provider = "swisscom", jurisdiction = "CH", is_sandbox = true, is_active = true, is_default = false, credentials = new { webhook_secret = Secret } });
        var configId = (await config.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var (id, externalId) = await NewEnvelopeAsync(client, configId);
        return (client, id, externalId);
    }

    private async Task<(string Id, string ExternalId)> NewEnvelopeAsync(HttpClient client, string? configId)
    {
        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "First", $"first-{Guid.NewGuid():N}@sign.test", order: 1), .. Recipient(1, "Second", $"second-{Guid.NewGuid():N}@sign.test", order: 2)]);
        var id = envelope.GetProperty("id").GetString()!;
        var externalId = $"ext-{Guid.NewGuid():N}";
        var key = Guid.Parse(id);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<SignatureEnvelope>().IgnoreQueryFilters().SingleAsync(e => e.Id == key);
            row.Provider = SignatureProviders.Swisscom;
            row.ExternalId = externalId;
            row.ProviderConfigId = configId is null ? null : Guid.Parse(configId);
            return await db.SaveChangesAsync();
        });
        return (id, externalId);
    }

    private sealed class HookOptions
    {
        public bool Sign { get; init; } = true;

        public string? SecretOverride { get; init; }

        public string? RawSignature { get; init; }

        public string HeaderName { get; init; } = "X-Webhook-Signature";

        public string Prefix { get; init; } = string.Empty;

        public string? SignedBody { get; init; }
    }
}
