// <copyright file="SupportBootstrapTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.SupportBootstrap;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.SupportBootstrap;

/// <summary>
/// The bootstrap of the support account and the generator of its password.
/// </summary>
public sealed class SupportBootstrapTests
{
    private const string Secret = "s3cret-value";

    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IInvitationAccountGateway> _provisioner = new();
    private readonly Mock<IAuthMailer> _mailer = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly SupportBootstrapOptions _options = new() { Secret = Secret };

    public SupportBootstrapTests()
    {
        _ = _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("wrong")]
    public async Task Bootstrap_WithoutTheSecret_IsForbidden(string? provided)
    {
        var handler = Handler();

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new BootstrapSupportUserCommand(provided), CancellationToken.None));

        Assert.Equal(BootstrapSupportUserCommandHandler.SecretRequiredCode, exception.Code);
        _provisioner.Verify(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Bootstrap_WithoutAConfiguredSecret_StaysClosed(string? configured)
    {
        _options.Secret = configured;
        var handler = Handler();

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new BootstrapSupportUserCommand(configured ?? "anything"), CancellationToken.None));
    }

    [Fact]
    public async Task Bootstrap_OfAnExistingAccount_LeavesItAlone()
    {
        var id = Guid.NewGuid();
        _ = _accounts.Setup(a => a.FindByEmailAsync(BootstrapSupportUserCommandHandler.SupportEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountInfo { Id = id, Email = BootstrapSupportUserCommandHandler.SupportEmail, Name = "Support", Locale = "it", IsActive = true });
        var handler = Handler();

        var result = await handler.Handle(new BootstrapSupportUserCommand(Secret), CancellationToken.None);

        Assert.False(result.Created);
        Assert.False(result.EmailDispatched);
        Assert.Equal(id, result.User.Id);
        Assert.True(result.User.IsActive);
        Assert.Equal("Support user is already present.", result.Message);
        _mailer.Verify(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()), Times.Never);
        _provisioner.Verify(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bootstrap_CreatesTheAccountWithoutATenant_AndMailsTheGeneratedPassword()
    {
        var id = Guid.NewGuid();
        NewAccountRequest? created = null;
        _ = _provisioner.Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .Callback<NewAccountRequest, CancellationToken>((request, _) => created = request)
            .ReturnsAsync(new AccountCreationResult(id, []));
        AuthMail? sent = null;
        _ = _mailer.Setup(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()))
            .Callback<AuthMail, CancellationToken>((mail, _) => sent = mail)
            .Returns(Task.CompletedTask);
        var handler = Handler();

        var result = await handler.Handle(new BootstrapSupportUserCommand(Secret), CancellationToken.None);

        Assert.True(result.Created);
        Assert.True(result.EmailDispatched);
        Assert.Equal(BootstrapSupportUserCommandHandler.SupportEmail, result.Email);
        Assert.Equal(id, result.User.Id);
        Assert.Equal(BootstrapSupportUserCommandHandler.SupportName, result.User.Name);
        Assert.NotNull(created);
        Assert.Equal(Guid.Empty, created.TenantId);
        Assert.True(created.EmailConfirmed);
        Assert.Equal(SupportPasswordGenerator.Length, created.Password.Length);
        Assert.NotNull(sent);
        Assert.Equal(AuthMailKind.SupportBootstrapped, sent.Kind);
        Assert.Equal(created.Password, sent.Token);
        Assert.Equal(BootstrapSupportUserCommandHandler.SupportEmail, sent.ToEmail);
        Assert.Equal(Now, sent.ExpiresAt);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Bootstrap_ThatCannotCreateTheAccount_Fails()
    {
        _ = _provisioner.Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountCreationResult(null, ["Password too weak."]));
        var handler = Handler();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new BootstrapSupportUserCommand(Secret), CancellationToken.None));

        Assert.Contains("Password too weak.", exception.Message, StringComparison.Ordinal);
        _mailer.Verify(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bootstrap_ThatCannotMail_Fails()
    {
        _ = _provisioner.Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountCreationResult(Guid.NewGuid(), []));
        _ = _mailer.Setup(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("smtp down"));
        var handler = Handler();

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(new BootstrapSupportUserCommand(Secret), CancellationToken.None));
    }

    [Fact]
    public void Password_HasTheLength_AndEveryCharacterClass()
    {
        for (var i = 0; i < 50; i++)
        {
            var password = SupportPasswordGenerator.Generate();

            Assert.Equal(SupportPasswordGenerator.Length, password.Length);
            Assert.Contains(password, char.IsLower);
            Assert.Contains(password, char.IsUpper);
            Assert.Contains(password, char.IsDigit);
            Assert.Contains(password, c => !char.IsLetterOrDigit(c));
        }

        Assert.NotEqual(SupportPasswordGenerator.Generate(), SupportPasswordGenerator.Generate());
    }

    private BootstrapSupportUserCommandHandler Handler() =>
        new(_accounts.Object, _provisioner.Object, _mailer.Object, _clock.Object, Options.Create(_options));
}
