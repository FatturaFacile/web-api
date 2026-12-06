// <copyright file="RegistrationHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Registration;
using FatturaFacile.Application.Iam.Verification;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class RegistrationHandlerTests
{
    private const string ValidSwissUid = "CHE-116.281.710";

    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IInvitationAccountGateway> _provisioner = new();
    private readonly Mock<IAuthMailer> _mailer = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<EmailVerificationToken> _verification = new();

    public RegistrationHandlerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(IamFixtures.Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Register_CreatesTheTenantTheOwnerAndSendsTheVerificationMessage()
    {
        var userId = Guid.NewGuid();
        NewAccountRequest? created = null;
        AuthMail? sent = null;
        _ = _provisioner
            .Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .Callback<NewAccountRequest, CancellationToken>((r, _) => created = r)
            .ReturnsAsync(new AccountCreationResult(userId, []));
        _ = _accounts.Setup(a => a.FindByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(userId, confirmed: false));
        _ = _mailer.Setup(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>())).Callback<AuthMail, CancellationToken>((m, _) => sent = m).Returns(Task.CompletedTask);

        var result = await Handler().Handle(Command(), CancellationToken.None);

        Assert.True(result);
        var tenant = Assert.Single(_tenants.Added);
        Assert.Equal("Acme", tenant.Name);
        Assert.Equal("CH", tenant.Country);
        Assert.Equal("CHF", tenant.DefaultCurrency);
        Assert.Equal(ValidSwissUid, tenant.UidNumber);
        Assert.Null(tenant.VatNumber);
        Assert.NotNull(created);
        Assert.Equal("owner@example.test", created.Email);
        Assert.Equal("Ada Lovelace", created.Name);
        Assert.Equal("Ada", created.FirstName);
        Assert.False(created.EmailConfirmed);
        Assert.Equal(tenant.Id, created.TenantId);
        var membership = Assert.Single(_memberships.Added);
        Assert.Equal((tenant.Id, userId, TenantRoles.Owner), (membership.TenantId, membership.UserId, membership.Role));
        Assert.NotNull(sent);
        Assert.Equal(AuthMailKind.EmailVerification, sent.Kind);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.TenantRegistered && r.TenantId == tenant.Id), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Register_StoresTheItalianTaxIdentifierAsTheVatNumber()
    {
        var userId = Guid.NewGuid();
        _ = _provisioner.Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(new AccountCreationResult(userId, []));

        _ = await Handler().Handle(Command() with { Country = "it", TaxId = "IT00743110157" }, CancellationToken.None);

        var tenant = Assert.Single(_tenants.Added);
        Assert.Equal("IT", tenant.Country);
        Assert.Equal("IT00743110157", tenant.VatNumber);
        Assert.Null(tenant.UidNumber);
        _mailer.Verify(m => m.SendAsync(It.IsAny<AuthMail>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_AnswersLikeSuccessWhenTheAddressIsAlreadyRegistered()
    {
        _ = _accounts.Setup(a => a.FindByEmailAsync("owner@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account());

        var result = await Handler().Handle(Command(), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_tenants.Added);
        Assert.Empty(_memberships.Added);
        _provisioner.Verify(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_RejectsAPasswordThatBreaksTheDefaultPolicy()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command() with { Password = "weak" }, CancellationToken.None));

        Assert.Contains("password", error.Errors.Keys);
        Assert.Empty(_tenants.Added);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Register_ReportsAFailedAccountCreation(bool withReason)
    {
        _ = _provisioner
            .Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountCreationResult(null, withReason ? ["Duplicate user name."] : []));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command(), CancellationToken.None));

        Assert.Equal(withReason ? "Duplicate user name." : "The account could not be created.", error.Errors["password"][0]);
    }

    [Fact]
    public void Validator_AcceptsAWellFormedRegistration() =>
        Assert.True(new RegisterTenantCommandValidator().Validate(Command()).IsValid);

    [Fact]
    public void Validator_ReportsEveryInvalidField()
    {
        var validator = new RegisterTenantCommandValidator();

        var empty = validator.Validate(new RegisterTenantCommand(null, null, null, null, null, null, null, null, null, null));
        var invalid = validator.Validate(Command() with
        {
            Email = "not-an-email",
            PasswordConfirmation = "different",
            Country = "FR",
            TaxId = "x",
            TermsAccepted = false,
            PrivacyAccepted = null,
        });
        var badTaxId = validator.Validate(Command() with { TaxId = "CHE-111.111.111" });

        var emptyFields = empty.Errors.Select(e => e.PropertyName).Distinct().ToList();
        foreach (var field in new[] { "first_name", "last_name", "email", "password", "company_name", "country", "tax_id", "terms_accepted", "privacy_accepted" })
        {
            Assert.Contains(field, emptyFields);
        }

        var invalidFields = invalid.Errors.Select(e => e.PropertyName).Distinct().ToList();
        foreach (var field in new[] { "email", "password", "country", "terms_accepted", "privacy_accepted" })
        {
            Assert.Contains(field, invalidFields);
        }

        Assert.Equal(["tax_id"], badTaxId.Errors.Select(e => e.PropertyName));
    }

    private static RegisterTenantCommand Command() => new(
        "Ada",
        "Lovelace",
        "Owner@Example.test",
        IamFixtures.StrongPassword,
        IamFixtures.StrongPassword,
        "Acme",
        "ch",
        ValidSwissUid,
        TermsAccepted: true,
        PrivacyAccepted: true);

    private RegisterTenantCommandHandler Handler() =>
        new(_accounts.Object, _provisioner.Object, _tenants, _memberships, new EmailVerificationIssuer(_verification, _mailer.Object, _clock.Object, _unitOfWork.Object), _audit.Object, _unitOfWork.Object);
}
