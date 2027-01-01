// <copyright file="SmtpMailTransportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Mail;

public sealed class SmtpMailTransportTests
{
    [Fact]
    public async Task SendAsync_DeliversTheMessageWithItsAttachment()
    {
        using var server = new FakeSmtpServer();
        var mail = new OutgoingMail("to@example.test", "Subject line", "Body text")
        {
            ToName = "Receiver",
            Attachments = [new MailAttachment("a.pdf", "application/pdf", new byte[] { 1, 2, 3 })],
        };

        await Transport(server.Port).SendAsync(mail, CancellationToken.None);
        var received = await server.Completed;

        Assert.Contains("Subject: Subject line", received, StringComparison.Ordinal);
        Assert.Contains("to@example.test", received, StringComparison.Ordinal);
        Assert.Contains("a.pdf", received, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendAsync_ReportsARefusedRecipientAsUnavailable()
    {
        using var server = new FakeSmtpServer("550 no such user");

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => Transport(server.Port).SendAsync(new OutgoingMail("to@example.test", "s", "b"), CancellationToken.None));

        Assert.Equal(SmtpMailTransport.DeliveryFailedCode, error.Code);
    }

    [Fact]
    public async Task SendAsync_RequiresAServer()
    {
        var transport = new SmtpMailTransport(Options.Create(new MailOptions()), NullLogger<SmtpMailTransport>.Instance);

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => transport.SendAsync(new OutgoingMail("to@example.test", "s", "b"), CancellationToken.None));

        Assert.False(transport.IsConfigured);
        Assert.Equal(SmtpMailTransport.NotConfiguredCode, error.Code);
    }

    [Fact]
    public async Task TrySendAsync_ReturnsFalseWhenTheServerRequiresStartTlsItDoesNotOffer()
    {
        using var server = new FakeSmtpServer();
        var transport = Transport(server.Port, MailSecurityMode.StartTls);

        Assert.False(await transport.TrySendAsync(new OutgoingMail("to@example.test", "s", "b"), CancellationToken.None));
    }

    private static SmtpMailTransport Transport(int port, MailSecurityMode security = MailSecurityMode.None) => new(
        Options.Create(new MailOptions { Host = "127.0.0.1", Port = port, Security = security, FromAddress = "from@example.test", TimeoutSeconds = 5 }),
        NullLogger<SmtpMailTransport>.Instance);
}
