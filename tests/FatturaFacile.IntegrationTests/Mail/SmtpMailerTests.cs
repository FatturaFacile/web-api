// <copyright file="SmtpMailerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Infrastructure.Buying;
using FatturaFacile.Infrastructure.DebtCollection;
using FatturaFacile.Infrastructure.Iam;
using FatturaFacile.Infrastructure.Mail;
using FatturaFacile.Infrastructure.Portal;
using FatturaFacile.Infrastructure.Procurement;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Mail;

public sealed class SmtpMailerTests
{
    private readonly RecordingMailTransport _transport = new();

    [Fact]
    public async Task AuthMailer_LinksThePasswordReset()
    {
        var mailer = new SmtpAuthMailer(_transport, Texts());

        await mailer.SendAsync(new AuthMail(AuthMailKind.PasswordReset, "a@example.test", "Ada", "en", "tok+1", DateTime.UtcNow), CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Equal("a@example.test", mail.To);
        Assert.Contains("https://app.example.test/reset-password?token=tok%2B1", mail.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AuthMailer_HidesAFailedResetButReportsAFailedCode()
    {
        _transport.Refuses = true;
        var mailer = new SmtpAuthMailer(_transport, Texts());

        await mailer.SendAsync(new AuthMail(AuthMailKind.PasswordReset, "a@example.test", "Ada", "en", "t", DateTime.UtcNow), CancellationToken.None);

        _ = await Assert.ThrowsAsync<ServiceUnavailableException>(() => mailer.SendAsync(new AuthMail(AuthMailKind.TwoFactorCode, "a@example.test", "Ada", "en", "123456", DateTime.UtcNow), CancellationToken.None));
    }

    [Fact]
    public async Task PortalMailer_SendsTheCodeAndItsValidity()
    {
        var mailer = new SmtpPortalMailer(_transport, Texts());

        await mailer.SendOtpAsync(new PortalOtpMail("c@example.test", "Carla", "654321", 10, "Acme"), CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Contains("654321", mail.Body, StringComparison.Ordinal);
        Assert.Contains("10 minutes", mail.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RequisitionMailer_CarriesBothLinksAndNeverFails()
    {
        var mailer = new SmtpRequisitionApprovalMailer(_transport, Texts());
        var request = new RequisitionApprovalMail("b@example.test", "Approve PR-1", "Level 1", "https://a/approve", "https://a/reject", DateTime.UtcNow);

        await mailer.SendAsync(request, CancellationToken.None);
        _transport.Refuses = true;
        await mailer.SendAsync(request, CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Contains("https://a/approve", mail.Body, StringComparison.Ordinal);
        Assert.Contains("https://a/reject", mail.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RfqNotifier_LinksTheBidPageAndSkipsASupplierWithoutAddress()
    {
        var notifier = new SmtpRfqNotifier(_transport, Texts());
        var notice = new RfqNotice
        {
            Kind = RfqNoticeKind.Invitation,
            RfqId = Guid.CreateVersion7(),
            RfqNumber = "RFQ-1",
            RfqTitle = "Bolts",
            BuyerCompany = "Acme",
            SupplierId = Guid.CreateVersion7(),
            SupplierName = "Bolt AG",
            Email = "s@example.test",
            Token = "abc",
        };

        await notifier.NotifyAsync(notice, CancellationToken.None);
        await notifier.NotifyAsync(notice with { Email = null }, CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Contains("https://app.example.test/supplier-bid/abc", mail.Body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("email", false, true)]
    [InlineData("email", true, false)]
    [InlineData("sms", false, false)]
    public async Task DunningTransport_ReportsWhetherTheNoticeLeft(string channel, bool refused, bool delivered)
    {
        _transport.Refuses = refused;
        var delivery = new DunningDelivery(Guid.CreateVersion7(), channel, "d@example.test", "s", "b", "en", "notice.pdf", new byte[] { 1 });

        var result = await new SmtpDunningNoticeTransport(_transport).DeliverAsync(delivery, CancellationToken.None);

        Assert.Equal(delivered, result.Succeeded);
    }

    private static MailTexts Texts() => new(
        new Mock<ITranslator>().Object,
        Options.Create(new MailOptions { FrontendUrl = "https://app.example.test/" }));
}
