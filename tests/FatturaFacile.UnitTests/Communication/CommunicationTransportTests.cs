// <copyright file="CommunicationTransportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Infrastructure.Communication;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Communication;

/// <summary>The drivers, against a handler that calls nothing.</summary>
public sealed class CommunicationTransportTests
{
    /// <summary>The providers receive the message and give their reference.</summary>
    /// <param name="driver">The driver.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="answer">The provider answer.</param>
    /// <param name="path">A part of the called address.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(CommunicationDrivers.Twilio, CommunicationChannelCodes.WhatsApp, /*lang=json,strict*/ "{\"sid\":\"X1\"}", "/Accounts/AC1/Messages.json")]
    [InlineData(CommunicationDrivers.Telegram, CommunicationChannelCodes.Telegram, /*lang=json,strict*/ "{\"ok\":true,\"result\":{\"message_id\":\"X1\"}}", "/bot12:secret-token/sendMessage")]
    public async Task Send_PostsToTheProvider(string driver, string channel, string answer, string path)
    {
        using var handler = new Handler(HttpStatusCode.OK, answer);

        var result = await Transport(handler).SendAsync(Message(driver, channel, Credentials()), CancellationToken.None);
        var missing = await Transport(handler).SendAsync(Message(driver, channel, []), CancellationToken.None);

        Assert.Equal(DeliveryStatuses.Sent, result.Status);
        Assert.Equal("X1", result.Reference);
        Assert.Contains(path, handler.Called, StringComparison.Ordinal);
        Assert.Contains("Hello", handler.Sent, StringComparison.Ordinal);
        Assert.Equal(DeliveryStatuses.Failed, missing.Status);
    }

    /// <summary>Refusals, network failures and timeouts are results without secrets.</summary>
    /// <param name="driver">The driver.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(CommunicationDrivers.Twilio)]
    [InlineData(CommunicationDrivers.Telegram)]
    public async Task Send_ReportsFailures(string driver)
    {
        using var refusing = new Handler(HttpStatusCode.BadRequest, /*lang=json,strict*/ "{\"message\":\"bad secret-token\",\"description\":\"bad 12:secret-token\"}");
        using var garbled = new Handler(HttpStatusCode.BadRequest, "not json");
        using var down = new Handler(new HttpRequestException("down"));
        using var slow = new Handler(new TaskCanceledException("slow"));
        var message = Message(driver, CommunicationChannelCodes.Sms, Credentials());

        foreach (var handler in new[] { refusing, garbled, down, slow })
        {
            var result = await Transport(handler).SendAsync(message, CancellationToken.None);

            Assert.Equal(DeliveryStatuses.Failed, result.Status);
            Assert.DoesNotContain("secret-token", result.Error, StringComparison.Ordinal);
        }
    }

    /// <summary>The local driver and the missing installation mailer send nothing; the rest is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_WithoutProvider()
    {
        using var handler = new Handler(HttpStatusCode.OK, "{}");
        var transport = Transport(handler);

        var local = await transport.SendAsync(Message(CommunicationDrivers.Local, CommunicationChannelCodes.Sms, []), CancellationToken.None);
        var mail = await transport.SendAsync(Message(CommunicationDrivers.Mail, CommunicationChannelCodes.Email, []), CancellationToken.None);
        var unknown = await transport.SendAsync(Message("pigeon", CommunicationChannelCodes.Email, []), CancellationToken.None);
        var unconfigured = await transport.SendAsync(Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, []), CancellationToken.None);
        var forbidden = await Transport(handler, allowed: false).SendAsync(Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, Credentials()), CancellationToken.None);
        var unbuildable = await transport.SendAsync(
            Message(CommunicationDrivers.Smtp, CommunicationChannelCodes.Email, Credentials()) with { Recipient = "no address" },
            CancellationToken.None);

        Assert.Equal(DeliveryStatuses.Simulated, local.Status);
        Assert.StartsWith("LOCAL-", local.Reference, StringComparison.Ordinal);
        Assert.Equal(DeliveryStatuses.Simulated, mail.Status);
        Assert.Equal(DeliveryStatuses.Failed, unknown.Status);
        Assert.Equal(DeliveryStatuses.Failed, unconfigured.Status);
        Assert.Equal(DeliveryStatuses.Failed, forbidden.Status);
        Assert.Equal(DeliveryStatuses.Failed, unbuildable.Status);
        Assert.Empty(handler.Called);
    }

    private static Dictionary<string, string> Credentials() => new(StringComparer.Ordinal)
    {
        ["account_sid"] = "AC1",
        ["auth_token"] = "secret-token",
        ["from"] = "+41790000000",
        ["bot_token"] = "12:secret-token",
        ["host"] = "mail.example",
        ["from_address"] = "erp@example.com",
    };

    private static TransportMessage Message(string driver, string channel, Dictionary<string, string> credentials) =>
        new(driver, channel, "+41791111111", "Subject", "Hello", credentials);

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP014:Use a single instance of HttpClient", Justification = "A test double without sockets.")]
    private static CommunicationTransport Transport(Handler handler, bool allowed = true)
    {
        var clients = new Mock<IHttpClientFactory>();
        _ = clients.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(handler, disposeHandler: false));
        var hosts = new Mock<IPublicHostChecker>();
        _ = hosts.Setup(h => h.IsAllowedAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(allowed);
        return new CommunicationTransport(clients.Object, hosts.Object, Options.Create(new CommunicationOptions()));
    }

    private sealed class Handler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;

        private readonly string _answer = string.Empty;

        private readonly Exception? _failure;

        public Handler(HttpStatusCode status, string answer)
        {
            _status = status;
            _answer = answer;
        }

        public Handler(Exception failure)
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
            Sent = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(_status) { Content = new StringContent(_answer) };
        }
    }
}
