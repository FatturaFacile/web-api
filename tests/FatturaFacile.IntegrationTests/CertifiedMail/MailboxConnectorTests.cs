// <copyright file="MailboxConnectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the handlers live as long as the test.

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Infrastructure.CertifiedMail;
using FatturaFacile.IntegrationTests.Support;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// The connector of the mailboxes: the platform APIs over a scripted handler, IMAP and SMTP against a scripted server on
/// the loopback interface, and every refusal before a connection.
/// </summary>
public sealed class MailboxConnectorTests
{
    private const string Api = "https://platform.test/api/";

    [Fact]
    public async Task Api_PingsThePlatformWithTheKey()
    {
        string? authorization = null;
        var handler = new RoutedHttpHandler(request =>
        {
            authorization = request.Headers.Authorization?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        var check = await Connector(handler).TestAsync(Platform(), default);

        Assert.Equal("api", check.Details["mode"]);
        Assert.Equal(CertifiedMailVocabulary.IncaMailCh, check.Details["platform"]);
        Assert.Equal("GET https://platform.test/api/ping", Assert.Single(handler.Requests));
        Assert.Equal("Bearer key", authorization);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "connection_refused")]
    [InlineData(HttpStatusCode.Forbidden, "connection_refused")]
    [InlineData(HttpStatusCode.InternalServerError, "connection_unreachable")]
    public async Task Api_ReportsFailedAnswers(HttpStatusCode status, string key)
    {
        var connector = Connector(new RoutedHttpHandler(_ => new HttpResponseMessage(status)));

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.TestAsync(Platform(), default));

        Assert.Equal(key, error.Message);
    }

    [Fact]
    public async Task Api_FetchesMessagesReceiptsAndTheWatermark()
    {
        var eml = Convert.ToBase64String(Encoding.UTF8.GetBytes("Subject: hi"));
        var body = $$$"""
            {"watermark":"w-2","messages":[
              {"raw_eml_base64":"{{{eml}}}","receipts":[
                {"type":"delivery_receipt","issued_at":"2026-03-04T10:00:00+01:00","token":"t","reference":"r"},
                {"issued_at":"soon"},
                5]},
              {"raw_eml_base64":"","receipts":{}},
              {}
            ]}
            """;
        var handler = new RoutedHttpHandler(_ => Json(body));
        var settings = Platform(CertifiedMailVocabulary.PrivaSphereCh);
        settings.ApiWatermark = "w 1";
        settings.LastUid = 4;
        settings.UidValidity = 9;

        var fetch = await Connector(handler).FetchAsync(settings, default);

        Assert.Equal("GET https://platform.test/api/messages?since=w%201&limit=100", Assert.Single(handler.Requests));
        Assert.Equal((4L, 9L, "w-2"), (fetch.LastUid, fetch.UidValidity, fetch.Watermark));
        Assert.Equal(3, fetch.Messages.Count);
        Assert.Equal("Subject: hi", Encoding.UTF8.GetString(fetch.Messages[0].Raw.Span));
        Assert.Null(fetch.Messages[0].Uid);
        Assert.Equal(
            [
                new PlatformReceipt("delivery_receipt", new DateTime(2026, 3, 4, 9, 0, 0, DateTimeKind.Utc), "t", "r"),
                new PlatformReceipt(string.Empty, null, null, null),
                new PlatformReceipt(string.Empty, null, null, null),
            ],
            fetch.Messages[0].Receipts);
        Assert.True(fetch.Messages[1].Raw.IsEmpty);
        Assert.Empty(fetch.Messages[1].Receipts);
        Assert.Empty(fetch.Messages[2].Receipts);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{}")]
    [InlineData("{\"messages\":5}")]
    [InlineData("{\"messages\":[{\"raw_eml_base64\":\"***\"}]}")]
    public async Task Api_UnreadableAnswers_AreReportedAsUnreachable(string body)
    {
        var connector = Connector(new RoutedHttpHandler(_ => Json(body)));

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.FetchAsync(Platform(), default));

        Assert.Equal("connection_unreachable", error.Message);
    }

    [Fact]
    public async Task Api_SendsAMessageWithItsAttachments()
    {
        var handler = new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.Accepted));

        await Connector(handler).SendAsync(Platform(), Mail("Body"), default);

        Assert.Equal("POST https://platform.test/api/messages", Assert.Single(handler.Requests));
        Assert.Equal("Bearer", handler.LastAuthorization?.Scheme);
        using var sent = JsonDocument.Parse(handler.LastBody!);
        Assert.Equal("<m@test>", sent.RootElement.GetProperty("message_id").GetString());
        var attachment = sent.RootElement.GetProperty("attachments")[0];
        Assert.Equal("a.txt", attachment.GetProperty("name").GetString());
        Assert.Equal(Convert.ToBase64String([1, 2, 3]), attachment.GetProperty("content_base64").GetString());
    }

    [Fact]
    public async Task Api_ARefusedMessage_IsReported()
    {
        var connector = Connector(new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.BadRequest)));

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.SendAsync(Platform(), Mail("x"), default));

        Assert.Equal("connection_refused", error.Message);
    }

    [Fact]
    public async Task Api_TransportFailuresAreWrapped_OtherFailuresAreNot()
    {
        var down = Connector(new RoutedHttpHandler(_ => throw new HttpRequestException("down")));
        var slow = Connector(new RoutedHttpHandler(_ => throw new OperationCanceledException()));
        var broken = Connector(new RoutedHttpHandler(_ => throw new NotSupportedException()));
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var aborted = Connector(new RoutedHttpHandler(_ => throw new OperationCanceledException()));

        Assert.Equal("connection_unreachable", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => down.TestAsync(Platform(), default))).Message);
        Assert.Equal("connection_unreachable", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => slow.TestAsync(Platform(), default))).Message);
        _ = await Assert.ThrowsAsync<NotSupportedException>(() => broken.TestAsync(Platform(), default));
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => aborted.TestAsync(Platform(), cancelled.Token));
    }

    [Theory]
    [InlineData("http://platform.test", "connection_not_configured")]
    [InlineData("not a url", "connection_not_configured")]
    [InlineData("https://localhost", "connection_host_not_public")]
    public async Task Api_OnlyPublicHttpsAddressesAreContacted(string address, string key)
    {
        var handler = new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var settings = Platform();
        settings.ApiBaseUrl = address;

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(handler).TestAsync(settings, default));

        Assert.Equal(key, error.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData(CertifiedMailVocabulary.PecIt, Api)]
    [InlineData(CertifiedMailVocabulary.IncaMailCh, null)]
    [InlineData(CertifiedMailVocabulary.IncaMailCh, "")]
    public async Task Mail_WithoutHostOrUser_IsNotConfigured(string providerType, string? apiBaseUrl)
    {
        var connector = Connector(new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)));
        var settings = new[]
        {
            new MailboxSettings { ProviderType = providerType, ApiBaseUrl = apiBaseUrl, Username = "user" },
            new MailboxSettings { ProviderType = providerType, ApiBaseUrl = apiBaseUrl, ImapHost = "imap.test", SmtpHost = "smtp.test" },
        };

        foreach (var mailbox in settings)
        {
            Assert.Equal("connection_not_configured", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.TestAsync(mailbox, default))).Message);
            Assert.Equal("connection_not_configured", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.FetchAsync(mailbox, default))).Message);
            Assert.Equal("connection_not_configured", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.SendAsync(mailbox, Mail("x"), default))).Message);
        }
    }

    [Fact]
    public async Task Mail_PrivateHostsAreNotContacted()
    {
        var connector = Connector(new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)));
        var settings = new MailboxSettings { ProviderType = CertifiedMailVocabulary.PecIt, ImapHost = "localhost", SmtpHost = "localhost", Username = "user" };

        Assert.Equal("connection_host_not_public", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.FetchAsync(settings, default))).Message);
        Assert.Equal("connection_host_not_public", (await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => connector.SendAsync(settings, Mail("x"), default))).Message);
    }

    [Theory]
    [InlineData("A1 OK begin TLS")]
    [InlineData("A1 NO not supported")]
    public async Task Imap_WithStartTls_FailsWhenTlsCannotStart(string answer)
    {
        using var server = new ScriptedMailServer("* OK ready", answer);
        var settings = ImapSettings(server, "tls");

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(new RoutedHttpHandler(_ => new HttpResponseMessage())).TestAsync(settings, default));

        Assert.Equal("connection_unreachable", error.Message);
        Assert.StartsWith("A1 STARTTLS\r\n", await server.ReceivedAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Imap_WithImplicitTls_AgainstAPlainServer_IsUnreachable()
    {
        using var server = new ScriptedMailServer("* OK ready");

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(new RoutedHttpHandler(_ => new HttpResponseMessage())).FetchAsync(ImapSettings(server, "ssl"), default));

        Assert.Equal("connection_unreachable", error.Message);
    }

    [Fact]
    public async Task Smtp_WithStartTls_GreetsAndAsksForTls()
    {
        using var server = new ScriptedMailServer("220 ready", "250-smtp.test", "250 STARTTLS", "220 go ahead");

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(new RoutedHttpHandler(_ => new HttpResponseMessage())).SendAsync(SmtpSettings(server, "tls"), Mail("x"), default));

        Assert.Equal("connection_unreachable", error.Message);
        Assert.StartsWith("EHLO fatturafacile\r\nSTARTTLS\r\n", await server.ReceivedAsync(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("554 no service")]
    [InlineData("no")]
    public async Task Smtp_AnUnexpectedReply_IsARefusal(string greeting)
    {
        using var server = new ScriptedMailServer(greeting);

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(new RoutedHttpHandler(_ => new HttpResponseMessage())).SendAsync(SmtpSettings(server, "tls"), Mail("x"), default));

        Assert.Equal("connection_refused", error.Message);
        Assert.Empty(await server.ReceivedAsync());
    }

    [Fact]
    public async Task Smtp_WithImplicitTls_AgainstAPlainServer_IsUnreachable()
    {
        using var server = new ScriptedMailServer("220 ready");

        var error = await Assert.ThrowsAsync<CertifiedMailConnectionException>(() => Connector(new RoutedHttpHandler(_ => new HttpResponseMessage())).SendAsync(SmtpSettings(server, "ssl"), Mail("x"), default));

        Assert.Equal("connection_unreachable", error.Message);
    }

    [Fact]
    public async Task Arguments_AreRequired()
    {
        var connector = Connector(new RoutedHttpHandler(_ => new HttpResponseMessage()));

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => connector.TestAsync(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => connector.FetchAsync(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => connector.SendAsync(null!, Mail("x"), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => connector.SendAsync(Platform(), null!, default));
    }

    private static MailboxConnector Connector(HttpMessageHandler handler) => new(new AllowAllHostChecker(), new MailboxClients(handler));

    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static MailboxSettings Platform(string providerType = CertifiedMailVocabulary.IncaMailCh) =>
        new() { ProviderType = providerType, ApiBaseUrl = Api, ApiKey = "key" };

    private static MailboxSettings ImapSettings(ScriptedMailServer server, string encryption) => new()
    {
        ProviderType = CertifiedMailVocabulary.PecIt,
        ImapHost = ScriptedMailServer.Host,
        ImapPort = server.Port,
        ImapEncryption = encryption,
        Username = "user",
        Password = "secret",
    };

    private static MailboxSettings SmtpSettings(ScriptedMailServer server, string encryption) => new()
    {
        ProviderType = CertifiedMailVocabulary.PecIt,
        SmtpHost = ScriptedMailServer.Host,
        SmtpPort = server.Port,
        SmtpEncryption = encryption,
        Username = "user",
        Password = "secret",
    };

    private static OutboundMail Mail(string body) =>
        new("<m@test>", "a@pec.test", ["b@pec.test"], "Subject", body, [new OutboundAttachment("a.txt", "text/plain", new byte[] { 1, 2, 3 })], Encoding.UTF8.GetBytes("source"));
}
