// <copyright file="HttpOmniMessageSenderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Infrastructure.OmnichannelMessaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>The sends, against a handler that calls nothing.</summary>
public sealed class HttpOmniMessageSenderTests
{
    /// <summary>Every channel posts the text and reads the identifier of its provider.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="answer">The provider answer.</param>
    /// <param name="path">A part of the called address.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, /*lang=json,strict*/ "{\"messages\":[{\"id\":\"X1\"}]}", "/123/messages")]
    [InlineData(OmniChannelTypes.Telegram, /*lang=json,strict*/ "{\"ok\":true,\"result\":{\"message_id\":\"X1\"}}", "/botbot:token/sendMessage")]
    [InlineData(OmniChannelTypes.SmsTwilio, /*lang=json,strict*/ "{\"sid\":\"X1\"}", "/Accounts/AC1/Messages.json")]
    [InlineData(OmniChannelTypes.SmsSkebby, /*lang=json,strict*/ "{\"order_id\":\"X1\"}", "/sms")]
    [InlineData(OmniChannelTypes.SmsSwisscom, /*lang=json,strict*/ "{\"message_id\":\"X1\"}", "/messaging/sms")]
    public async Task Send_PostsToTheProvider(string channel, string answer, string path)
    {
        using var handler = new Answer(HttpStatusCode.OK, answer);

        var result = await Sender(handler).SendAsync(Request(channel, Credentials()), CancellationToken.None);
        var missing = await Sender(handler).SendAsync(Request(channel, new Dictionary<string, string>(StringComparer.Ordinal)), CancellationToken.None);

        Assert.True(result.Ok);
        Assert.Equal("X1", result.ExternalMessageId);
        Assert.Contains(path, handler.Called, StringComparison.Ordinal);
        Assert.Contains("Hello", handler.Sent, StringComparison.Ordinal);
        Assert.Equal("missing_credentials", missing.Error);
    }

    /// <summary>Templates, documents and buttons take the shape of each channel.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_CarriesTemplateDocumentAndButtons()
    {
        using var handler = new Answer(HttpStatusCode.OK, /*lang=json,strict*/ "{\"ok\":true}");
        var document = new Uri("https://erp.test/doc.pdf");
        OmniButton[] buttons = [new("PAY", "quick_reply", "Pay", Url: null), new(Id: null, "url", "Open", "https://erp.test/open")];

        _ = await Sender(handler).SendAsync(
            Request(OmniChannelTypes.WhatsApp, Credentials()) with { TemplateName = "welcome", TemplateParameters = ["Anna"], Buttons = buttons, DocumentUrl = document },
            CancellationToken.None);
        var template = handler.Sent;
        _ = await Sender(handler).SendAsync(Request(OmniChannelTypes.Telegram, Credentials()) with { Buttons = buttons, DocumentUrl = document }, CancellationToken.None);
        var caption = handler.Sent;
        _ = await Sender(handler).SendAsync(Request(OmniChannelTypes.Telegram, Credentials()) with { Body = new string('x', 2000), DocumentUrl = document }, CancellationToken.None);
        var followUp = handler.Called;
        _ = await Sender(handler).SendAsync(Request(OmniChannelTypes.SmsSkebby, Credentials()) with { DocumentUrl = document }, CancellationToken.None);

        Assert.Contains("\"payload\":\"PAY\"", template, StringComparison.Ordinal);
        Assert.Contains("\"name\":\"welcome\"", template, StringComparison.Ordinal);
        Assert.Contains("inline_keyboard", caption, StringComparison.Ordinal);
        Assert.Contains("sendDocument", followUp, StringComparison.Ordinal);
        Assert.Contains("https://erp.test/doc.pdf", handler.Sent, StringComparison.Ordinal);
    }

    /// <summary>A Twilio messaging service replaces the sender.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Twilio_UsesTheMessagingService()
    {
        using var handler = new Answer(HttpStatusCode.OK, "{}");
        var credentials = Credentials();
        credentials["messaging_service_sid"] = "MG1";

        _ = await Sender(handler).SendAsync(Request(OmniChannelTypes.SmsTwilio, credentials), CancellationToken.None);

        Assert.Contains("MessagingServiceSid=MG1", handler.Sent, StringComparison.Ordinal);
        Assert.DoesNotContain("From=", handler.Sent, StringComparison.Ordinal);
    }

    /// <summary>Refusals are reported without secrets.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="status">The status.</param>
    /// <param name="answer">The provider answer.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, HttpStatusCode.Unauthorized, /*lang=json,strict*/ "{\"error\":{\"message\":\"bad access-token\"}}")]
    [InlineData(OmniChannelTypes.Telegram, HttpStatusCode.OK, /*lang=json,strict*/ "{\"ok\":false,\"description\":\"blocked\"}")]
    [InlineData(OmniChannelTypes.SmsSkebby, HttpStatusCode.OK, /*lang=json,strict*/ "{\"result\":\"ERROR\"}")]
    [InlineData(OmniChannelTypes.SmsTwilio, HttpStatusCode.BadRequest, "not json")]
    public async Task Send_ReportsRefusals(string channel, HttpStatusCode status, string answer)
    {
        using var handler = new Answer(status, answer);

        var result = await Sender(handler).SendAsync(Request(channel, Credentials()), CancellationToken.None);

        Assert.False(result.Ok);
        Assert.StartsWith("HTTP ", result.Error, StringComparison.Ordinal);
        Assert.DoesNotContain("access-token", result.Error, StringComparison.Ordinal);
    }

    /// <summary>Network failures and timeouts are results.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_SurvivesNetworkFailures()
    {
        using var unreachable = new Answer(new HttpRequestException("down"));
        using var slow = new Answer(new TaskCanceledException("slow"));

        var first = await Sender(unreachable).SendAsync(Request(OmniChannelTypes.Telegram, Credentials()), CancellationToken.None);
        var second = await Sender(slow).SendAsync(Request(OmniChannelTypes.Telegram, Credentials()), CancellationToken.None);

        Assert.Equal("provider_unreachable", first.Error);
        Assert.Equal("provider_timeout", second.Error);
    }

    private static Dictionary<string, string> Credentials() => new(StringComparer.Ordinal)
    {
        ["access_token"] = "access-token",
        ["bot_token"] = "bot:token",
        ["account_sid"] = "AC1",
        ["auth_token"] = "auth",
        ["user_key"] = "user",
        ["api_key"] = "key",
        ["api_secret"] = "secret",
    };

    private static OmniSendRequest Request(string channel, IReadOnlyDictionary<string, string> credentials) =>
        new(new OmniProbeAccount(channel, credentials, "123"), "+41791234567", "Hello")
        {
            Sender = "Acme",
            StatusCallbackUrl = new Uri("https://api.example.test/callback"),
        };

    private static HttpOmniMessageSender Sender(HttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        _ = services.AddHttpClient(HttpOmniProviderProbe.ClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        var clients = services.BuildServiceProvider().GetRequiredService<IHttpClientFactory>();
        return new HttpOmniMessageSender(clients, Options.Create(new OmnichannelOptions()));
    }

    private sealed class Answer : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _body = string.Empty;
        private readonly Exception? _failure;

        public Answer(HttpStatusCode status, string body)
        {
            _status = status;
            _body = body;
        }

        public Answer(Exception failure)
        {
            _failure = failure;
        }

        public string Called { get; private set; } = string.Empty;

        public string Sent { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_failure is not null)
            {
                throw _failure;
            }

            Called = request.RequestUri!.AbsoluteUri;
            Sent = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(_status) { Content = new StringContent(_body) };
        }
    }
}
