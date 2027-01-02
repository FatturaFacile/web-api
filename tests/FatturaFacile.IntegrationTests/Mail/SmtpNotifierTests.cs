// <copyright file="SmtpNotifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.ElectronicSignature;
using FatturaFacile.Infrastructure.LiquidityPlanning;
using FatturaFacile.Infrastructure.Mail;
using FatturaFacile.Infrastructure.SupplierPortals;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Mail;

public sealed class SmtpNotifierTests
{
    private readonly RecordingMailTransport _transport = new();

    [Theory]
    [InlineData("request", "Signature requested: Lease")]
    [InlineData("reminder", "Reminder, signature requested: Lease")]
    [InlineData("completed", "Signed: Lease")]
    [InlineData("declined", "Declined: Lease")]
    [InlineData("expired", "Expired: Lease")]
    [InlineData("other", "Lease")]
    public async Task Signature_WritesTheTextOfTheKind(string kind, string subject)
    {
        await Signature().SendAsync(Mail(kind) with { ToEmail = "a@example.test" }, CancellationToken.None);

        Assert.Equal(subject, Assert.Single(_transport.Sent).Subject);
    }

    [Fact]
    public async Task Signature_ASignerGetsTheSubjectAndTheMessageOfTheRequest()
    {
        await Signature().SendAsync(Mail("request") with { ToEmail = "a@example.test", Token = "t+1", Subject = "Please", Message = "Dear Ada" }, CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Equal("Please", mail.Subject);
        Assert.StartsWith("Dear Ada\n\n", mail.Body, StringComparison.Ordinal);
        Assert.Contains("/sign/t%2B1", mail.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Signature_WritesToTheOwnerAndSkipsAnUnknownRecipient()
    {
        var owner = Guid.NewGuid();
        var users = new Mock<IUserDirectory>();
        _ = users.Setup(u => u.FindAsync(owner, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserInfo { Id = owner, Name = "Olga", Email = "o@example.test", Locale = "en" });
        var notifier = new SmtpSignatureNotifier(_transport, Texts(), users.Object);

        await notifier.SendAsync(Mail("completed") with { OwnerUserId = owner, Subject = "ignored" }, CancellationToken.None);
        await notifier.SendAsync(Mail("completed") with { OwnerUserId = Guid.NewGuid() }, CancellationToken.None);
        await notifier.SendAsync(Mail("completed"), CancellationToken.None);

        var mail = Assert.Single(_transport.Sent);
        Assert.Equal(("o@example.test", "Signed: Lease"), (mail.To, mail.Subject));
        Assert.Contains("/verify-signature?code=VC1", mail.Body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(OrderCollaborationRules.Approved, "Your changes to order PO-1 were accepted")]
    [InlineData(OrderCollaborationRules.Rejected, "Your changes to order PO-1 were not accepted")]
    [InlineData(OrderCollaborationRules.Pending, "Order PO-1: changes proposed by Bolt AG")]
    public async Task OrderProposal_WritesTheTextOfTheStatus(string status, string subject)
    {
        var notifier = new SmtpOrderProposalNotifier(_transport, Texts());

        await notifier.NotifyAsync(new OrderProposalNotice("s@example.test", "Sam", "Bolt AG", "PO-1", Guid.NewGuid(), status, Reason: null, "en"), CancellationToken.None);

        Assert.Equal(subject, Assert.Single(_transport.Sent).Subject);
    }

    [Theory]
    [InlineData(SupplierBankChangeNoticeKind.Requested)]
    [InlineData(SupplierBankChangeNoticeKind.Approved)]
    [InlineData(SupplierBankChangeNoticeKind.Rejected)]
    public async Task BankChange_CarriesTheMaskedAccount(SupplierBankChangeNoticeKind kind)
    {
        var notifier = new SmtpSupplierBankChangeNotifier(_transport, Texts());

        await notifier.NotifyAsync(new SupplierBankChangeNotice(kind, Guid.NewGuid(), Guid.NewGuid(), "s@example.test", "Sam", "Acme", "****1234", "en"), CancellationToken.None);

        Assert.Contains("****1234", Assert.Single(_transport.Sent).Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AsnAndRating_FillTheMissingValuesWithADash()
    {
        var asn = new SmtpAsnNotifier(_transport, Texts());
        var rating = new SmtpVendorRatingNotifier(_transport, Texts());

        await asn.NotifyAsync(new AsnNotice("b@example.test", "Bea", "Bolt AG", Guid.NewGuid(), "A-1", "PO-1", "D-1", ExpectedArrival: null, "en"), CancellationToken.None);
        await asn.NotifyAsync(new AsnNotice("b@example.test", "Bea", "Bolt AG", Guid.NewGuid(), "A-2", "PO-1", "D-1", new DateOnly(2031, 2, 3), "en"), CancellationToken.None);
        await rating.NotifyAsync(new VendorRatingDowngradeNotice("b@example.test", "Bea", "Bolt AG", Guid.NewGuid(), PreviousTier: null, "C", Score: null, "en"), CancellationToken.None);
        await rating.NotifyAsync(new VendorRatingDowngradeNotice("b@example.test", "Bea", "Bolt AG", Guid.NewGuid(), "A", "B", "71", "en"), CancellationToken.None);

        Assert.Contains("expected -", _transport.Sent[0].Body, StringComparison.Ordinal);
        Assert.Contains("expected 2031-02-03", _transport.Sent[1].Body, StringComparison.Ordinal);
        Assert.Contains("from - to C (score -)", _transport.Sent[2].Body, StringComparison.Ordinal);
        Assert.Contains("from A to B (score 71)", _transport.Sent[3].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LiquidityAlert_WritesToTheNamedRecipientsOrElseToTheActiveAdministrators()
    {
        var tenant = Guid.NewGuid();
        var memberships = new Mock<IRepository<TenantMembership>>();
        _ = memberships.Setup(m => m.ListAsync(It.IsAny<Expression<Func<TenantMembership, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TenantMembership(tenant, Guid.NewGuid(), TenantRoles.Admin)]);
        var directory = new Mock<IMemberDirectory>();
        _ = directory.Setup(d => d.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new MemberAccount(Guid.NewGuid(), "a", "admin@example.test", IsActive: true, LockedUntil: null, 0, CreatedAt: null),
                new MemberAccount(Guid.NewGuid(), "b", "gone@example.test", IsActive: false, LockedUntil: null, 0, CreatedAt: null),
            ]);
        var notifier = new SmtpLiquidityAlertNotifier(_transport, Texts(), memberships.Object, directory.Object);
        var notice = new LiquidityAlertNotice(tenant, Guid.NewGuid(), "high", "en", "t", "Body", "Low cash", "/liquidity", EmailEnabled: true, []);

        await notifier.NotifyAsync(notice with { EmailEnabled = false }, CancellationToken.None);
        await notifier.NotifyAsync(notice, CancellationToken.None);
        await notifier.NotifyAsync(notice with { Recipients = ["x@example.test", " ", "X@example.test"] }, CancellationToken.None);
        await notifier.NotifyAsync(notice with { TenantId = null }, CancellationToken.None);

        Assert.Equal(["admin@example.test", "x@example.test"], _transport.Sent.Select(m => m.To));
    }

    private static SignatureMail Mail(string kind) =>
        new(kind, ToEmail: null, "Ada", OwnerUserId: null, "en", "Lease", Subject: null, Message: null, Token: null, "VC1", ExpiresAt: null, Reason: null);

    private static MailTexts Texts() => new(
        new Mock<ITranslator>().Object,
        Options.Create(new MailOptions { FrontendUrl = "https://app.example.test/" }));

    private SmtpSignatureNotifier Signature() => new(_transport, Texts(), new Mock<IUserDirectory>().Object);
}
