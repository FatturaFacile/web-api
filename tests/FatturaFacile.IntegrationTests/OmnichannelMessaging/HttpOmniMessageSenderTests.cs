// <copyright file="HttpOmniMessageSenderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Infrastructure.OmnichannelMessaging;
using FatturaFacile.IntegrationTests.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.OmnichannelMessaging;

/// <summary>The sends of every channel against a scripted provider.</summary>
public sealed class HttpOmniMessageSenderTests
{
    private const string Recipient = "+41791234567";

    private static readonly Uri DocumentLink = new("https://erp.example.test/doc.pdf");

    private static readonly OmniButton[] AllButtons =
    [
        new("PAY", "quick_reply", "Pay", Url: null),
        new(Id: null, "url", "Open", "https://erp.example.test/open"),
        new(Id: null, "quick_reply", "No identifier", Url: null),
        new(string.Empty, "quick_reply", "Empty identifier", string.Empty),
        new("SKIP", "other", Label: null, Url: null),
        new("SKIP2", "other", string.Empty, Url: null),
        new(new string('x', 65), "other", "Too long", Url: null),
    ];

    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, /*lang=json,strict*/ """{"messages":[{"id":"X1"}]}""", "https://graph.facebook.com/v21.0/123/messages", "X1")]
    [InlineData(OmniChannelTypes.WhatsApp, "{}", "https://graph.facebook.com/v21.0/123/messages", null)]
    [InlineData(OmniChannelTypes.WhatsApp, /*lang=json,strict*/ """{"messages":[]}""", "https://graph.facebook.com/v21.0/123/messages", null)]
    [InlineData(OmniChannelTypes.WhatsApp, /*lang=json,strict*/ """{"messages":"none"}""", "https://graph.facebook.com/v21.0/123/messages", null)]
    [InlineData(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"ok":true,"result":{"message_id":42}}""", "https://api.telegram.org/bot12:secret/sendMessage", "42")]
    [InlineData(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"ok":true}""", "https://api.telegram.org/bot12:secret/sendMessage", null)]
    [InlineData(OmniChannelTypes.SmsTwilio, /*lang=json,strict*/ """{"sid":"X1"}""", "https://api.twilio.com/2010-04-01/Accounts/AC1/Messages.json", "X1")]
    [InlineData(OmniChannelTypes.SmsTwilio, /*lang=json,strict*/ """{"sid":{}}""", "https://api.twilio.com/2010-04-01/Accounts/AC1/Messages.json", null)]
    [InlineData(OmniChannelTypes.SmsSkebby, /*lang=json,strict*/ """{"result":"OK","order_id":"X1"}""", "https://api.skebby.it/API/v1.0/REST/sms", "X1")]
    [InlineData(OmniChannelTypes.SmsSkebby, /*lang=json,strict*/ """{"internal_order_id":"X2"}""", "https://api.skebby.it/API/v1.0/REST/sms", "X2")]
    [InlineData(OmniChannelTypes.SmsSwisscom, /*lang=json,strict*/ """{"id":"X1"}""", "https://api.swisscom.com/messaging/sms", "X1")]
    [InlineData(OmniChannelTypes.SmsSwisscom, /*lang=json,strict*/ """{"message_id":"X2"}""", "https://api.swisscom.com/messaging/sms", "X2")]
    [InlineData(OmniChannelTypes.SmsSwisscom, "[]", "https://api.swisscom.com/messaging/sms", null)]
    public async Task Send_ReadsTheIdentifierOfEachProvider(string channel, string answer, string address, string? identifier)
    {
        using var provider = Answering(answer);

        var result = await Sender(provider).SendAsync(Request(channel), CancellationToken.None);

        Assert.Equal(new OmniSendResult(Ok: true, identifier), result);
        var request = Assert.Single(provider.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(address, request.Address.AbsoluteUri);
        Assert.Contains("Hello", request.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Send_TruncatesALongIdentifier()
    {
        using var provider = Answering(JsonSerializer.Serialize(new { sid = new string('a', 200) }));

        var result = await Sender(provider).SendAsync(Request(OmniChannelTypes.SmsTwilio), CancellationToken.None);

        Assert.Equal(new string('a', 120), result.ExternalMessageId);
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
    [InlineData("carrier_pigeon", null, "123")]
    public async Task Send_WithoutCredentials_CallsNothing(string channel, string? missing, string? phone)
    {
        using var provider = Answering("{}");
        var credentials = Credentials();
        if (missing is not null)
        {
            credentials[missing] = string.Empty;
        }

        var result = await Sender(provider).SendAsync(new OmniSendRequest(new OmniProbeAccount(channel, credentials, phone), Recipient, "Hello"), CancellationToken.None);

        Assert.False(result.Ok);
        Assert.Equal("missing_credentials", result.Error);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Send_TelegramWithoutToken_CallsNothing(bool withDocument)
    {
        using var provider = Answering("{}");
        var credentials = Credentials();
        _ = credentials.Remove("bot_token");
        var message = new OmniSendRequest(new OmniProbeAccount(OmniChannelTypes.Telegram, credentials, WabaPhoneNumberId: null), "1", "Hello")
        {
            DocumentUrl = withDocument ? DocumentLink : null,
        };

        var result = await Sender(provider).SendAsync(message, CancellationToken.None);

        Assert.Equal("missing_credentials", result.Error);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(OmniChannelTypes.WhatsApp, HttpStatusCode.Unauthorized, /*lang=json,strict*/ """{"error":{"message":"bad access-token"}}""", "HTTP 401: bad ***")]
    [InlineData(OmniChannelTypes.Telegram, HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false,"description":"blocked 12:secret"}""", "HTTP 200: blocked ***")]
    [InlineData(OmniChannelTypes.Telegram, HttpStatusCode.OK, "{}", "HTTP 200: OK")]
    [InlineData(OmniChannelTypes.SmsSkebby, HttpStatusCode.OK, /*lang=json,strict*/ """{"result":"ERROR","message":"no credit AC1 auth"}""", "HTTP 200: no credit AC1 ***")]
    [InlineData(OmniChannelTypes.SmsTwilio, HttpStatusCode.BadRequest, "not json", "HTTP 400: Bad Request")]
    [InlineData(OmniChannelTypes.SmsSwisscom, HttpStatusCode.InternalServerError, /*lang=json,strict*/ """{"error":"plain","description":5}""", "HTTP 500: 5")]
    public async Task Send_ReportsRefusalsWithoutSecrets(string channel, HttpStatusCode status, string answer, string error)
    {
        using var provider = Answering(answer, status);

        var result = await Sender(provider).SendAsync(Request(channel), CancellationToken.None);

        Assert.False(result.Ok);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public async Task Send_TruncatesALongError()
    {
        using var provider = Answering(JsonSerializer.Serialize(new { message = new string('e', 900) }), HttpStatusCode.BadRequest);

        var result = await Sender(provider).SendAsync(Request(OmniChannelTypes.SmsTwilio), CancellationToken.None);

        Assert.Equal(500, result.Error!.Length);
        Assert.StartsWith("HTTP 400: eee", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, "provider_unreachable")]
    [InlineData(true, "provider_timeout")]
    public async Task Send_NetworkFailures_AreResults(bool slow, string error)
    {
        using var provider = new ScriptedProviderHandler(_ => throw Failure(slow));

        var result = await Sender(provider).SendAsync(Request(OmniChannelTypes.Telegram), CancellationToken.None);

        Assert.Equal(new OmniSendResult(Ok: false, Error: error), result);
    }

    [Fact]
    public async Task Send_CancelledByTheCaller_Throws()
    {
        using var provider = Answering("{}");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Sender(provider).SendAsync(Request(OmniChannelTypes.SmsTwilio), cancellation.Token));
    }

    [Fact]
    public async Task WhatsApp_SendsATextWithoutThePlus()
    {
        using var provider = Answering("{}");

        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.WhatsApp), CancellationToken.None);

        var request = provider.Requests[0];
        Assert.Equal("Bearer access-token", request.Authorization);
        var body = request.Json();
        Assert.Equal("41791234567", body.GetProperty("to").GetString());
        Assert.Equal("text", body.GetProperty("type").GetString());
        Assert.Equal("Hello", body.GetProperty("text").GetProperty("body").GetString());
    }

    [Fact]
    public async Task WhatsApp_SendsATemplateWithHeaderBodyAndQuickReplies()
    {
        using var provider = Answering("{}");
        var message = Request(OmniChannelTypes.WhatsApp) with
        {
            TemplateName = "welcome",
            LanguageCode = "it",
            TemplateParameters = ["Anna"],
            Buttons = AllButtons,
            DocumentUrl = DocumentLink,
            DocumentFilename = "doc.pdf",
        };

        _ = await Sender(provider).SendAsync(message, CancellationToken.None);
        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.WhatsApp) with { TemplateName = "bare" }, CancellationToken.None);

        var template = provider.Requests[0].Json().GetProperty("template");
        Assert.Equal("it", template.GetProperty("language").GetProperty("code").GetString());
        var components = template.GetProperty("components");
        Assert.Equal(3, components.GetArrayLength());
        Assert.Equal("doc.pdf", components[0].GetProperty("parameters")[0].GetProperty("document").GetProperty("filename").GetString());
        Assert.Equal("Anna", components[1].GetProperty("parameters")[0].GetProperty("text").GetString());
        Assert.Equal("0", components[2].GetProperty("index").GetString());
        Assert.Equal("PAY", components[2].GetProperty("parameters")[0].GetProperty("payload").GetString());
        Assert.Empty(provider.Requests[1].Json().GetProperty("template").GetProperty("components").EnumerateArray());
    }

    [Fact]
    public async Task Telegram_BuildsTheKeyboardFromUsableButtons()
    {
        using var provider = Answering(/*lang=json,strict*/ """{"ok":true}""");

        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.Telegram) with { Buttons = AllButtons }, CancellationToken.None);
        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.Telegram) with { Buttons = [AllButtons[4]] }, CancellationToken.None);

        var rows = provider.Requests[0].Json().GetProperty("reply_markup").GetProperty("inline_keyboard");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("PAY", rows[0][0].GetProperty("callback_data").GetString());
        Assert.Equal("https://erp.example.test/open", rows[1][0].GetProperty("url").GetString());
        Assert.False(provider.Requests[1].Json().TryGetProperty("reply_markup", out _));
    }

    [Fact]
    public async Task Telegram_PutsAShortTextInTheCaption()
    {
        using var provider = Answering(/*lang=json,strict*/ """{"ok":true}""");
        var message = Request(OmniChannelTypes.Telegram) with { Body = new string('x', 1024), DocumentUrl = DocumentLink, Buttons = AllButtons };

        var result = await Sender(provider).SendAsync(message, CancellationToken.None);

        Assert.True(result.Ok);
        var request = Assert.Single(provider.Requests);
        Assert.EndsWith("/sendDocument", request.Address.AbsoluteUri, StringComparison.Ordinal);
        var body = request.Json();
        Assert.Equal(1024, body.GetProperty("caption").GetString()!.Length);
        Assert.Equal(DocumentLink.AbsoluteUri, body.GetProperty("document").GetString());
        Assert.Equal(2, body.GetProperty("reply_markup").GetProperty("inline_keyboard").GetArrayLength());
    }

    [Fact]
    public async Task Telegram_SendsALongTextAndThenTheDocument()
    {
        var calls = 0;
        using var provider = new ScriptedProviderHandler(_ => ++calls == 1
            ? ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"ok":true,"result":{"message_id":7}}""")
            : ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"ok":false}""", HttpStatusCode.BadRequest));
        var message = Request(OmniChannelTypes.Telegram) with { Body = new string('x', 1025), DocumentUrl = DocumentLink, Buttons = AllButtons };

        var result = await Sender(provider).SendAsync(message, CancellationToken.None);

        Assert.Equal(new OmniSendResult(Ok: true, "7"), result);
        Assert.Equal(2, provider.Requests.Count);
        Assert.EndsWith("/sendMessage", provider.Requests[0].Address.AbsoluteUri, StringComparison.Ordinal);
        Assert.EndsWith("/sendDocument", provider.Requests[1].Address.AbsoluteUri, StringComparison.Ordinal);
        var document = provider.Requests[1].Json();
        Assert.False(document.TryGetProperty("caption", out _));
        Assert.False(document.TryGetProperty("reply_markup", out _));
    }

    [Fact]
    public async Task Telegram_RefusedText_SendsNoDocument()
    {
        using var provider = Answering(/*lang=json,strict*/ """{"ok":false}""");

        var result = await Sender(provider).SendAsync(
            Request(OmniChannelTypes.Telegram) with { Body = new string('x', 1025), DocumentUrl = DocumentLink },
            CancellationToken.None);

        Assert.False(result.Ok);
        _ = Assert.Single(provider.Requests);
    }

    [Theory]
    [InlineData(true, "MG1", "Acme")]
    [InlineData(false, null, "Acme")]
    [InlineData(false, null, null)]
    public async Task Twilio_ChoosesTheSenderAndLinksTheDocument(bool callback, string? service, string? sender)
    {
        using var provider = Answering("{}");
        var credentials = Credentials();
        if (service is not null)
        {
            credentials["messaging_service_sid"] = service;
        }

        var message = new OmniSendRequest(new OmniProbeAccount(OmniChannelTypes.SmsTwilio, credentials, WabaPhoneNumberId: null), Recipient, "Hello")
        {
            Sender = sender,
            StatusCallbackUrl = callback ? new Uri("https://api.example.test/callback") : null,
            DocumentUrl = DocumentLink,
        };

        _ = await Sender(provider).SendAsync(message, CancellationToken.None);

        var request = provider.Requests[0];
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("AC1:auth")), request.Authorization);
        var form = request.Form();
        Assert.Equal(Recipient, form["To"]);
        Assert.Equal("Hello\n" + DocumentLink.AbsoluteUri, form["Body"]);
        Assert.Equal(callback, form.ContainsKey("StatusCallback"));
        Assert.Equal(service is not null, form.ContainsKey("MessagingServiceSid"));
        Assert.Equal(service is null && sender is not null, form.ContainsKey("From"));
    }

    [Fact]
    public async Task SkebbyAndSwisscom_SendTheirHeadersAndOptionalFields()
    {
        using var provider = Answering("{}");

        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.SmsSkebby) with { Sender = null }, CancellationToken.None);
        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.SmsSwisscom), CancellationToken.None);
        _ = await Sender(provider).SendAsync(Request(OmniChannelTypes.SmsSwisscom) with { StatusCallbackUrl = null }, CancellationToken.None);

        var skebby = provider.Requests[0];
        Assert.Equal("user", skebby.Headers["user_key"]);
        Assert.Equal("access-token", skebby.Headers["Access_token"]);
        Assert.False(skebby.Json().TryGetProperty("sender", out _));
        Assert.Equal(Recipient, skebby.Json().GetProperty("recipient")[0].GetString());
        var swisscom = provider.Requests[1];
        Assert.Equal("Bearer secret", swisscom.Authorization);
        Assert.Equal("key", swisscom.Headers["client_id"]);
        Assert.Equal("2", swisscom.Headers["SCS-Version"]);
        Assert.Equal("https://api.example.test/callback", swisscom.Json().GetProperty("callback_url").GetString());
        Assert.False(provider.Requests[2].Json().TryGetProperty("callback_url", out _));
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

    private static OmniSendRequest Request(string channel) =>
        new(new OmniProbeAccount(channel, Credentials(), "123"), Recipient, "Hello")
        {
            Sender = "Acme",
            StatusCallbackUrl = new Uri("https://api.example.test/callback"),
        };

    private static HttpOmniMessageSender Sender(ScriptedProviderHandler provider) => new(provider, Options.Create(new OmnichannelOptions()));
}
