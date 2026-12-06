// <copyright file="VerificationHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Verification;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class VerificationHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IAuthMailer> _mailer = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<EmailVerificationToken> _tokens = new();

    public VerificationHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, confirmed: false));
    }

    [Fact]
    public async Task Issuer_SupersedesPendingTokensAndMailsTheNewOne()
    {
        var previous = new EmailVerificationToken(_userId, "old", Now.AddHours(1));
        _tokens.Items.Add(previous);
        AuthMail? sent = null;
        _ = _mailer.Setup(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>())).Callback<AuthMail, CancellationToken>((m, _) => sent = m).Returns(Task.CompletedTask);

        await Issuer().IssueAsync(IamFixtures.Account(_userId, confirmed: false), CancellationToken.None);

        var stored = Assert.Single(_tokens.Added);
        Assert.True(previous.IsUsed());
        Assert.NotNull(sent);
        Assert.Equal(AuthMailKind.EmailVerification, sent.Kind);
        Assert.Equal(OpaqueToken.Hash(sent.Token), stored.TokenHash);
        Assert.Equal(Now.Add(EmailVerificationIssuer.TokenLifetime), stored.ExpiresAt);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Issuer().IssueAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Resend_OnlyIssuesForActiveUnconfirmedAccounts()
    {
        _ = _accounts.Setup(a => a.FindByEmailAsync("new@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(confirmed: false));
        _ = _accounts.Setup(a => a.FindByEmailAsync("done@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(confirmed: true));
        _ = _accounts.Setup(a => a.FindByEmailAsync("off@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(active: false, confirmed: false));
        var handler = new ResendVerificationEmailCommandHandler(_accounts.Object, Issuer());

        Assert.True(await handler.Handle(new ResendVerificationEmailCommand(" new@example.test "), CancellationToken.None));
        Assert.True(await handler.Handle(new ResendVerificationEmailCommand("done@example.test"), CancellationToken.None));
        Assert.True(await handler.Handle(new ResendVerificationEmailCommand("off@example.test"), CancellationToken.None));
        Assert.True(await handler.Handle(new ResendVerificationEmailCommand("none@example.test"), CancellationToken.None));

        _mailer.Verify(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Verify_ConfirmsTheEmailAndConsumesTheToken()
    {
        var token = Token("good", Now.AddHours(1));

        var result = await Verify().Handle(new VerifyEmailCommand("good"), CancellationToken.None);

        Assert.True(result);
        Assert.True(token.IsUsed());
        _accounts.Verify(a => a.ConfirmEmailAsync(_userId, It.IsAny<CancellationToken>()), Times.Once);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.EmailVerified), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Verify_RejectsUnknownUsedExpiredAndOrphanedTokens()
    {
        var used = Token("used", Now.AddHours(1));
        used.MarkUsed(Now);
        _ = Token("expired", Now.AddSeconds(-1));
        var orphan = new EmailVerificationToken(Guid.NewGuid(), OpaqueToken.Hash("orphan"), Now.AddHours(1));
        _tokens.Items.Add(orphan);
        _ = _accounts.Setup(a => a.FindByIdAsync(orphan.UserId, It.IsAny<CancellationToken>())).ReturnsAsync((AccountInfo?)null);

        var unknown = await Assert.ThrowsAsync<BadRequestException>(() => Verify().Handle(new VerifyEmailCommand("nope"), CancellationToken.None));
        var consumed = await Assert.ThrowsAsync<BadRequestException>(() => Verify().Handle(new VerifyEmailCommand("used"), CancellationToken.None));
        var expired = await Assert.ThrowsAsync<GoneException>(() => Verify().Handle(new VerifyEmailCommand("expired"), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<BadRequestException>(() => Verify().Handle(new VerifyEmailCommand("orphan"), CancellationToken.None));

        Assert.Equal(VerifyEmailCommandHandler.InvalidCode, unknown.Code);
        Assert.Equal(VerifyEmailCommandHandler.InvalidCode, consumed.Code);
        Assert.Equal(VerifyEmailCommandHandler.ExpiredCode, expired.Code);
        Assert.Equal(VerifyEmailCommandHandler.InvalidCode, missing.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Verify().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validators_RequireTheirField()
    {
        Assert.True(new VerifyEmailCommandValidator().Validate(new VerifyEmailCommand("t")).IsValid);
        Assert.False(new VerifyEmailCommandValidator().Validate(new VerifyEmailCommand(null)).IsValid);
        Assert.False(new VerifyEmailCommandValidator().Validate(new VerifyEmailCommand(new string('x', 256))).IsValid);
        Assert.True(new ResendVerificationEmailCommandValidator().Validate(new ResendVerificationEmailCommand("a@b.test")).IsValid);
        Assert.False(new ResendVerificationEmailCommandValidator().Validate(new ResendVerificationEmailCommand("bad")).IsValid);
        Assert.False(new ResendVerificationEmailCommandValidator().Validate(new ResendVerificationEmailCommand(null)).IsValid);
    }

    private EmailVerificationToken Token(string value, DateTime expiresAt)
    {
        var token = new EmailVerificationToken(_userId, OpaqueToken.Hash(value), expiresAt);
        _tokens.Items.Add(token);
        return token;
    }

    private EmailVerificationIssuer Issuer() => new(_tokens, _mailer.Object, _clock.Object, _unitOfWork.Object);

    private VerifyEmailCommandHandler Verify() => new(_tokens, _accounts.Object, _audit.Object, _clock.Object, _unitOfWork.Object);
}
