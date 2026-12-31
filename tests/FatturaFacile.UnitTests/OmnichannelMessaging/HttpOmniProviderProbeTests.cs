// <copyright file="HttpOmniProviderProbeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Infrastructure.OmnichannelMessaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>The provider checks, against a handler that calls nothing.</summary>
public sealed class HttpOmniProviderProbeTests
{
    /// <summary>Every channel is checked at its provider, or for presence.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp)]
    [InlineData(OmniChannelTypes.Telegram)]
    [InlineData(OmniChannelTypes.SmsTwilio)]
    [InlineData(OmniChannelTypes.SmsSkebby)]
    [InlineData(OmniChannelTypes.SmsSwisscom)]
    public async Task Test_ChecksEveryChannel(string channel)
    {
        using var handler = new Answer(HttpStatusCode.OK, /*lang=json,strict*/ "{\"ok\":true}");
        var probe = Probe(handler);
        var credentials = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["access_token"] = "access",
            ["bot_token"] = "bot:token",
            ["account_sid"] = "AC1",
            ["auth_token"] = "auth",
            ["user_key"] = "user",
            ["api_key"] = "key",
            ["api_secret"] = "secret",
        };

        var accepted = await probe.TestAsync(new OmniProbeAccount(channel, credentials, "123"), CancellationToken.None);
        var missing = await probe.TestAsync(new OmniProbeAccount(channel, new Dictionary<string, string>(StringComparer.Ordinal), "123"), CancellationToken.None);

        Assert.True(accepted.Ok);
        Assert.Equal("missing_credentials", missing.Error);
    }

    /// <summary>A refusal is reported without the secret.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Refusal_IsScrubbed()
    {
        using var handler = new Answer(HttpStatusCode.Unauthorized, /*lang=json,strict*/ "{\"error\":{\"message\":\"bad token-abcdef\"}}");
        var account = new OmniProbeAccount(OmniChannelTypes.WhatsApp, new Dictionary<string, string>(StringComparer.Ordinal) { ["access_token"] = "token-abcdef" }, "1");

        var result = await Probe(handler).TestAsync(account, CancellationToken.None);

        Assert.Equal("HTTP 401: bad ***", result.Error);
    }

    private static HttpOmniProviderProbe Probe(HttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        _ = services.AddHttpClient(HttpOmniProviderProbe.ClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        var clients = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        return new HttpOmniProviderProbe(clients, Options.Create(new OmnichannelOptions()));
    }

    private sealed class Answer(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }
}
