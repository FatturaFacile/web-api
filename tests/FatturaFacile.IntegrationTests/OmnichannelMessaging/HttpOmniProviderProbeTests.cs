// <copyright file="HttpOmniProviderProbeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Infrastructure.OmnichannelMessaging;
using FatturaFacile.IntegrationTests.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.OmnichannelMessaging;

/// <summary>The credential checks of every channel against a scripted provider.</summary>
public sealed class HttpOmniProviderProbeTests
{
    private static readonly Uri Callback = new("https://api.example.test/telegram");

    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, "https://graph.facebook.com/v21.0/123?fields=id,display_phone_number,verified_name", "Bearer access-token")]
    [InlineData(OmniChannelTypes.Telegram, "https://api.telegram.org/bot12:secret/getMe", null)]
    [InlineData(OmniChannelTypes.SmsTwilio, "https://api.twilio.com/2010-04-01/Accounts/AC1.json", "Basic QUMxOmF1dGg=")]
    [InlineData(OmniChannelTypes.SmsSkebby, "https://api.skebby.it/API/v1.0/REST/status", null)]
    public async Task Test_ReadsAtTheProvider(string channel, string address, string? authorization)
    {
        using var provider = Answering(/*lang=json,strict*/ """{"ok":true,"result":{"username":"erp_bot"}}""");

        var result = await Probe(provider).TestAsync(Account(channel), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: true, Error: null, "erp_bot"), result);
        var request = Assert.Single(provider.Requests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(address, request.Address.AbsoluteUri);
        Assert.Equal(authorization, request.Authorization);
        Assert.Equal(string.Equals(channel, OmniChannelTypes.SmsSkebby, StringComparison.Ordinal), request.Headers.ContainsKey("user_key"));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("not json")]
    [InlineData(/*lang=json,strict*/ """{"result":true}""")]
    [InlineData(/*lang=json,strict*/ """{"result":{"username":7}}""")]
    public async Task Test_WithoutAUsername_StillSucceeds(string answer)
    {
        using var provider = Answering(answer);

        var result = await Probe(provider).TestAsync(Account(OmniChannelTypes.SmsTwilio), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: true), result);
    }

    [Fact]
    public async Task Test_Swisscom_ChecksOnlyThePresence()
    {
        using var provider = Answering("{}");

        var result = await Probe(provider).TestAsync(Account(OmniChannelTypes.SmsSwisscom), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: true), result);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, "access_token", "123")]
    [InlineData(OmniChannelTypes.WhatsApp, null, null)]
    [InlineData(OmniChannelTypes.WhatsApp, null, "")]
    [InlineData(OmniChannelTypes.Telegram, "bot_token", "123")]
    [InlineData(OmniChannelTypes.SmsTwilio, "account_sid", "123")]
    [InlineData(OmniChannelTypes.SmsTwilio, "auth_token", "123")]
    [InlineData(OmniChannelTypes.SmsSkebby, "user_key", "123")]
    [InlineData(OmniChannelTypes.SmsSkebby, "access_token", "123")]
    [InlineData(OmniChannelTypes.SmsSwisscom, "api_key", "123")]
    [InlineData(OmniChannelTypes.SmsSwisscom, "api_secret", "123")]
    public async Task Test_WithoutCredentials_CallsNothing(string channel, string? missing, string? phone)
    {
        using var provider = Answering("{}");
        var credentials = Credentials();
        if (missing is not null)
        {
            credentials[missing] = string.Empty;
        }

        var result = await Probe(provider).TestAsync(new OmniProbeAccount(channel, credentials, phone), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: false, Error: "missing_credentials"), result);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, HttpStatusCode.Unauthorized, /*lang=json,strict*/ """{"error":{"message":"bad access-token"}}""", "HTTP 401: bad ***")]
    [InlineData(OmniChannelTypes.Telegram, HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false,"description":"revoked 12:secret"}""", "HTTP 200: revoked ***")]
    [InlineData(OmniChannelTypes.Telegram, HttpStatusCode.NotFound, /*lang=json,strict*/ """{"ok":true}""", "HTTP 404: Not Found")]
    [InlineData(OmniChannelTypes.SmsTwilio, HttpStatusCode.Forbidden, /*lang=json,strict*/ """{"error":{"message":9},"message":"denied AC1"}""", "HTTP 403: denied AC1")]
    [InlineData(OmniChannelTypes.SmsSkebby, HttpStatusCode.BadRequest, "not json", "HTTP 400: Bad Request")]
    public async Task Test_Refusal_IsReportedWithoutSecrets(string channel, HttpStatusCode status, string answer, string error)
    {
        using var provider = Answering(answer, status);

        var result = await Probe(provider).TestAsync(Account(channel), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: false, Error: error), result);
    }

    [Fact]
    public async Task Test_TruncatesALongError()
    {
        using var provider = Answering(JsonSerializer.Serialize(new { message = new string('e', 900) }), HttpStatusCode.BadRequest);

        var result = await Probe(provider).TestAsync(Account(OmniChannelTypes.SmsTwilio), CancellationToken.None);

        Assert.Equal(300, result.Error!.Length);
        Assert.StartsWith("HTTP 400: eee", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, "provider_unreachable")]
    [InlineData(true, "provider_timeout")]
    public async Task Test_NetworkFailures_AreResults(bool slow, string error)
    {
        using var provider = new ScriptedProviderHandler(_ => throw Failure(slow));

        var result = await Probe(provider).TestAsync(Account(OmniChannelTypes.Telegram), CancellationToken.None);

        Assert.Equal(new OmniProbeResult(Ok: false, Error: error), result);
    }

    [Fact]
    public async Task Test_CancelledByTheCaller_Throws()
    {
        using var provider = Answering("{}");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Probe(provider).TestAsync(Account(OmniChannelTypes.Telegram), cancellation.Token));
    }

    [Fact]
    public async Task RegisterTelegramWebhook_PostsTheCallback()
    {
        using var provider = Answering(/*lang=json,strict*/ """{"ok":true,"result":true}""");

        var result = await Probe(provider).RegisterTelegramWebhookAsync(Account(OmniChannelTypes.Telegram), Callback, "hook-secret", CancellationToken.None);

        Assert.True(result.Ok);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://api.telegram.org/bot12:secret/setWebhook", request.Address.AbsoluteUri);
        var body = request.Json();
        Assert.Equal(Callback.AbsoluteUri, body.GetProperty("url").GetString());
        Assert.Equal("hook-secret", body.GetProperty("secret_token").GetString());
        Assert.Equal(2, body.GetProperty("allowed_updates").GetArrayLength());
    }

    [Fact]
    public async Task RegisterTelegramWebhook_WithoutToken_CallsNothing()
    {
        using var provider = Answering("{}");
        var account = new OmniProbeAccount(OmniChannelTypes.Telegram, new Dictionary<string, string>(StringComparer.Ordinal), WabaPhoneNumberId: null);

        var result = await Probe(provider).RegisterTelegramWebhookAsync(account, Callback, secretToken: null, CancellationToken.None);

        Assert.Equal("missing_credentials", result.Error);
        Assert.Empty(provider.Requests);
    }

    private static Exception Failure(bool slow) => slow ? new TaskCanceledException("slow") : new HttpRequestException("down");

    private static ScriptedProviderHandler Answering(string answer, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => ScriptedProviderHandler.Answer(answer, status));

    private static Dictionary<string, string> Credentials() => new(StringComparer.Ordinal)
    {
        ["access_token"] = "access-token",
        ["bot_token"] = "12:secret",
        ["account_sid"] = "AC1",
        ["auth_token"] = "auth",
        ["user_key"] = "user",
        ["api_key"] = "key",
        ["api_secret"] = "secret",
    };

    private static OmniProbeAccount Account(string channel) => new(channel, Credentials(), "123");

    private static HttpOmniProviderProbe Probe(ScriptedProviderHandler provider) => new(provider, Options.Create(new OmnichannelOptions()));
}
