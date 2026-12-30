// <copyright file="CommunicationTransportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Infrastructure.Communication;
using FatturaFacile.IntegrationTests.CollaborationWorkspace;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Communication;

/// <summary>The channel drivers against a scripted provider and a closed loopback mail port.</summary>
public sealed class CommunicationTransportTests
{
    private const string MailFailure = "The mail server refused the message or cannot be reached: ";

    [Theory]
    [InlineData(CommunicationDrivers.Mail, null)]
    [InlineData(CommunicationDrivers.Local, "LOCAL-")]
    public async Task Send_WithoutAProvider_IsSimulated(string driver, string? prefix)
    {
        using var provider = Answering("{}");

        var result = await Transport(provider).SendAsync(Message(driver, CommunicationChannelCodes.Sms, []), CancellationToken.None);

        Assert.Equal(DeliveryStatuses.Simulated, result.Status);
        Assert.Equal(prefix, result.Reference?[..6]);
        Assert.Empty(provider.Requests);
    }

    [Fact]
    public async Task Send_UnknownDriver_Fails()
    {
        using var provider = Answering("{}");

        var result = await Transport(provider).SendAsync(Message("pigeon", CommunicationChannelCodes.Sms, []), CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Failed, Reference: null, "The driver is not available."), result);
    }

    [Theory]
    [InlineData(CommunicationChannelCodes.WhatsApp, "whatsapp:", /*lang=json,strict*/ """{"sid":"SM1"}""", "SM1")]
    [InlineData(CommunicationChannelCodes.Sms, "", /*lang=json,strict*/ """{"sid":7}""", "7")]
    [InlineData(CommunicationChannelCodes.Sms, "", /*lang=json,strict*/ """{"sid":true}""", null)]
    [InlineData(CommunicationChannelCodes.Sms, "", "[]", null)]
    public async Task Twilio_PostsTheMessage(string channel, string prefix, string answer, string? reference)
    {
        using var provider = Answering(answer);

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Twilio, channel, TwilioCredentials()), CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Sent, reference), result);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://api.twilio.com/2010-04-01/Accounts/AC1/Messages.json", request.Address.AbsoluteUri);
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("AC1:secret-token")), request.Authorization);
        var form = request.Form();
        Assert.Equal(prefix + "+41791111111", form["To"]);
        Assert.Equal(prefix + "+41790000000", form["From"]);
        Assert.Equal("Hello", form["Body"]);
    }

    [Theory]
    [InlineData("account_sid")]
    [InlineData("auth_token")]
    [InlineData("from")]
    public async Task Twilio_WithoutCredentials_CallsNothing(string missing)
    {
        using var provider = Answering("{}");
        var credentials = TwilioCredentials();
        credentials[missing] = string.Empty;

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Twilio, CommunicationChannelCodes.Sms, credentials), CancellationToken.None);

        Assert.Equal("The Twilio credentials are not configured.", result.Error);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"message":"bad secret-token for AC1"}""", "bad *** for AC1")]
    [InlineData("{}", "Twilio refused the message.")]
    [InlineData("not json", "Twilio refused the message.")]
    public async Task Twilio_Refusal_IsReportedWithoutSecrets(string answer, string error)
    {
        using var provider = Answering(answer, HttpStatusCode.BadRequest);

        var result = await Transport(provider).SendAsync(
            Message(CommunicationDrivers.Twilio, CommunicationChannelCodes.Sms, TwilioCredentials()),
            CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Failed, Reference: null, error), result);
    }

    [Fact]
    public async Task Refusal_KeepsShortSecretsAndTruncatesLongText()
    {
        using var provider = Answering(JsonSerializer.Serialize(new { message = "abc " + new string('e', 900) }), HttpStatusCode.BadRequest);
        var credentials = TwilioCredentials();
        credentials["auth_token"] = "abc";

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Twilio, CommunicationChannelCodes.Sms, credentials), CancellationToken.None);

        Assert.Equal(300, result.Error!.Length);
        Assert.StartsWith("abc eee", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"ok":true,"result":{"message_id":42}}""", "42")]
    [InlineData(/*lang=json,strict*/ """{"ok":true}""", null)]
    public async Task Telegram_PostsTheMessageWithAnEscapedToken(string answer, string? reference)
    {
        using var provider = Answering(answer);

        var result = await Transport(provider).SendAsync(
            Message(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, TelegramCredentials("12:ab/cd")),
            CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Sent, reference), result);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://api.telegram.org/bot12:ab%2Fcd/sendMessage", request.Address.AbsoluteUri);
        Assert.Equal("Hello", request.Json().GetProperty("text").GetString());
        Assert.Equal("+41791111111", request.Json().GetProperty("chat_id").GetString());
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false,"description":"bad 12:secret-token"}""", "bad ***")]
    [InlineData(HttpStatusCode.OK, "{}", "Telegram refused the message.")]
    [InlineData(HttpStatusCode.Unauthorized, /*lang=json,strict*/ """{"ok":true}""", "Telegram refused the message.")]
    public async Task Telegram_Refusal_IsReportedWithoutSecrets(HttpStatusCode status, string answer, string error)
    {
        using var provider = Answering(answer, status);

        var result = await Transport(provider).SendAsync(
            Message(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, TelegramCredentials("12:secret-token")),
            CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Failed, Reference: null, error), result);
    }

    [Fact]
    public async Task Telegram_WithoutToken_CallsNothing()
    {
        using var provider = Answering("{}");

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, []), CancellationToken.None);

        Assert.Equal("The Telegram bot token is not configured.", result.Error);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(false, "Telegram cannot be reached.")]
    [InlineData(true, "Telegram did not answer in time.")]
    public async Task Http_NetworkFailures_AreResults(bool slow, string error)
    {
        using var provider = new ScriptedProviderHandler(_ => throw Failure(slow));

        var result = await Transport(provider).SendAsync(
            Message(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, TelegramCredentials("12:secret-token")),
            CancellationToken.None);

        Assert.Equal(new TransportResult(DeliveryStatuses.Failed, Reference: null, error), result);
    }

    [Fact]
    public async Task Http_CancelledByTheCaller_Throws()
    {
        using var provider = Answering("{}");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var message = Message(CommunicationDrivers.Twilio, CommunicationChannelCodes.Sms, TwilioCredentials());

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Transport(provider).SendAsync(message, cancellation.Token));
    }

    [Theory]
    [InlineData("host")]
    [InlineData("from_address")]
    public async Task Smtp_NotConfigured_Fails(string missing)
    {
        using var provider = Answering("{}");
        var credentials = SmtpCredentials();
        _ = credentials.Remove(missing);

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, credentials), CancellationToken.None);

        Assert.Equal("The SMTP server or the sender address is not configured.", result.Error);
    }

    [Fact]
    public async Task Smtp_PrivateHost_IsRefused()
    {
        using var provider = Answering("{}");
        var credentials = SmtpCredentials();
        credentials["host"] = "localhost";

        var result = await Transport(provider).SendAsync(Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, credentials), CancellationToken.None);

        Assert.Equal("The SMTP server must be a public host.", result.Error);
    }

    [Theory]
    [InlineData("user", "password", true)]
    [InlineData("user", null, false)]
    [InlineData(null, null, false)]
    public async Task Smtp_UnreachableServer_Fails(string? username, string? password, bool attach)
    {
        using var provider = Answering("{}");
        var credentials = SmtpCredentials();
        credentials["port"] = ClosedPort();
        credentials["from_name"] = "ERP";
        if (username is not null)
        {
            credentials["username"] = username;
        }

        if (password is not null)
        {
            credentials["password"] = password;
        }

        var message = Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, credentials) with
        {
            Recipient = "anna@example.test",
            IsHtml = attach,
            Attachment = attach ? new TransportAttachment("a.txt", "text/plain", Encoding.UTF8.GetBytes("data")) : null,
        };

        var result = await Transport(provider).SendAsync(message, CancellationToken.None);

        Assert.Equal(DeliveryStatuses.Failed, result.Status);
        Assert.StartsWith(MailFailure, result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("erp@example.test", "", "text/plain")]
    [InlineData("erp@example.test", "no address", "text/plain")]
    [InlineData("no address", "anna@example.test", "text/plain")]
    [InlineData("erp@example.test", "anna@example.test", "broken")]
    public async Task Smtp_UnbuildableMessage_Fails(string from, string recipient, string contentType)
    {
        using var provider = Answering("{}");
        var credentials = SmtpCredentials();
        credentials["from_address"] = from;
        var message = Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, credentials) with
        {
            Recipient = recipient,
            Attachment = new TransportAttachment("a.txt", contentType, Encoding.UTF8.GetBytes("data")),
        };

        var result = await Transport(provider).SendAsync(message, CancellationToken.None);

        Assert.Equal(DeliveryStatuses.Failed, result.Status);
        Assert.StartsWith(MailFailure, result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Smtp_CancelledByTheCaller_Throws()
    {
        using var provider = Answering("{}");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var message = Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, SmtpCredentials()) with { Recipient = "anna@example.test" };

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Transport(provider).SendAsync(message, cancellation.Token));
    }

    private static Exception Failure(bool slow) => slow ? new TaskCanceledException("slow") : new HttpRequestException("down");

    private static string ClosedPort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private static ScriptedProviderHandler Answering(string answer, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => ScriptedProviderHandler.Answer(answer, status));

    private static Dictionary<string, string> TwilioCredentials() => new(StringComparer.Ordinal)
    {
        ["account_sid"] = "AC1",
        ["auth_token"] = "secret-token",
        ["from"] = "+41790000000",
    };

    private static Dictionary<string, string> TelegramCredentials(string token) => new(StringComparer.Ordinal) { ["bot_token"] = token };

    private static Dictionary<string, string> SmtpCredentials() => new(StringComparer.Ordinal)
    {
        ["host"] = "127.0.0.1",
        ["from_address"] = "erp@example.test",
    };

    private static TransportMessage Message(string driver, string channel, Dictionary<string, string> credentials) =>
        new(driver, channel, "+41791111111", "Subject", "Hello", credentials);

    private static CommunicationTransport Transport(ScriptedProviderHandler provider) =>
        new(provider, new AllowAllHostChecker(), Options.Create(new CommunicationOptions()));
}
