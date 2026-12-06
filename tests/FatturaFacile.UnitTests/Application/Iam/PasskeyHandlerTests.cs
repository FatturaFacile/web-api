// <copyright file="PasskeyHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Passkeys;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class PasskeyHandlerTests
{
    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<ITwoFactorGateway> _twoFactor = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IPasskeyService> _service = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<WebAuthnCredential> _credentials = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();

    public PasskeyHandlerTests()
    {
        _user.SetupGet(u => u.UserId).Returns(_userId);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: false, SetupPending: false, null, 0));
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId));
    }

    private static JsonElement Credential
    {
        get
        {
            using var document = JsonDocument.Parse("{\"id\":\"abc\",\"response\":{}}");
            return document.RootElement.Clone();
        }
    }

    [Fact]
    public async Task List_ReturnsOnlyTheActivePasskeysOfTheCaller()
    {
        var mine = Add(_userId, "mine");
        var revoked = Add(_userId, "gone");
        revoked.Revoke(Now);
        _ = Add(Guid.NewGuid(), "foreign");
        var handler = new ListPasskeysQueryHandler(_user.Object, _credentials, TestMapper.Create());

        var rows = await handler.Handle(new ListPasskeysQuery(), CancellationToken.None);

        Assert.Equal([mine.Id], rows.Select(r => r.Id));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_RequiresAUser()
    {
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => new ListPasskeysQueryHandler(_user.Object, _credentials, TestMapper.Create()).Handle(new ListPasskeysQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task BeginRegistration_ExcludesTheExistingCredentials()
    {
        var existing = Add(_userId, "key");
        IReadOnlyCollection<string>? excluded = null;
        var challenge = new PasskeyChallenge(Guid.NewGuid(), Credential);
        _ = _service
            .Setup(s => s.BeginRegistrationAsync(It.IsAny<PasskeyUser>(), It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
            .Callback((PasskeyUser _, IReadOnlyCollection<string> ids, CancellationToken _) => excluded = ids)
            .ReturnsAsync(challenge);

        var result = await BeginRegistration().Handle(new BeginPasskeyRegistrationCommand(), CancellationToken.None);

        Assert.Same(challenge, result);
        Assert.Equal([existing.CredentialId], excluded);
    }

    [Fact]
    public async Task BeginRegistration_RequiresAKnownUser()
    {
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((AccountInfo?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => BeginRegistration().Handle(new BeginPasskeyRegistrationCommand(), CancellationToken.None));

        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => BeginRegistration().Handle(new BeginPasskeyRegistrationCommand(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => BeginRegistration().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task BeginRegistration_FallsBackToTheEmailAsDisplayName()
    {
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId) with { Name = " " });
        PasskeyUser? seen = null;
        _ = _service
            .Setup(s => s.BeginRegistrationAsync(It.IsAny<PasskeyUser>(), It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
            .Callback((PasskeyUser u, IReadOnlyCollection<string> _, CancellationToken _) => seen = u)
            .ReturnsAsync(new PasskeyChallenge(Guid.NewGuid(), Credential));

        _ = await BeginRegistration().Handle(new BeginPasskeyRegistrationCommand(), CancellationToken.None);

        Assert.Equal("jane@example.test", seen!.DisplayName);
    }

    [Fact]
    public async Task Register_StoresThePasskeyAndIssuesRecoveryCodesForTheFirstOne()
    {
        SetupFinish(new PasskeyRegistration("cred-1", "AAAA", 3, "aaguid"));
        _ = _twoFactor.Setup(t => t.RegenerateRecoveryCodesAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(["r1", "r2"]);

        var dto = await Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Laptop", Credential), CancellationToken.None);

        Assert.Single(_credentials.Added);
        Assert.Equal("Laptop", dto.Name);
        Assert.Equal("aaguid", dto.Aaguid);
        Assert.Equal(["r1", "r2"], dto.RecoveryCodes);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasskeyRegistered), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_DoesNotIssueRecoveryCodesAgain()
    {
        _ = Add(_userId, "first");
        SetupFinish(new PasskeyRegistration("cred-2", "AAAA", 0, null));

        var second = await Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Second", Credential), CancellationToken.None);

        Assert.Null(second.RecoveryCodes);
        _twoFactor.Verify(t => t.RegenerateRecoveryCodesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_KeepsTheExistingRecoveryCodes()
    {
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: true, SetupPending: false, Now, 4));
        SetupFinish(new PasskeyRegistration("cred-3", "AAAA", 0, null));

        var dto = await Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Key", Credential), CancellationToken.None);

        Assert.Null(dto.RecoveryCodes);
    }

    [Fact]
    public async Task Register_RejectsAnUnverifiedAndADuplicateCredential()
    {
        _ = _service
            .Setup(s => s.FinishRegistrationAsync(_userId, It.IsAny<Guid>(), It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PasskeyRegistration?)null);
        var invalid = await Assert.ThrowsAsync<RequestValidationException>(() => Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Key", Credential), CancellationToken.None));

        _ = Add(_userId, "existing", "dup");
        SetupFinish(new PasskeyRegistration("dup", "AAAA", 0, null));
        var duplicate = await Assert.ThrowsAsync<RequestValidationException>(() => Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Key", Credential), CancellationToken.None));

        Assert.Contains("credential", invalid.Errors.Keys);
        Assert.Contains("credential", duplicate.Errors.Keys);
    }

    [Fact]
    public async Task Register_RequiresAUser()
    {
        _user.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Register().Handle(new RegisterPasskeyCommand(Guid.NewGuid(), "Key", Credential), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Register().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Rename_ChangesTheNameOfAnOwnedPasskey()
    {
        var passkey = Add(_userId, "old");

        var dto = await Rename().Handle(new RenamePasskeyCommand(passkey.Id, "  New name "), CancellationToken.None);

        Assert.Equal("New name", dto.Name);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasskeyRenamed), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Rename_HidesForeignRevokedAndUnknownPasskeys()
    {
        var foreign = Add(Guid.NewGuid(), "foreign");
        var revoked = Add(_userId, "revoked");
        revoked.Revoke(Now);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Rename().Handle(new RenamePasskeyCommand(foreign.Id, "x"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Rename().Handle(new RenamePasskeyCommand(revoked.Id, "x"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Rename().Handle(new RenamePasskeyCommand(Guid.NewGuid(), "x"), CancellationToken.None));

        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Rename().Handle(new RenamePasskeyCommand(foreign.Id, "x"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Rename().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_RevokesAnOwnedPasskey()
    {
        var passkey = Add(_userId, "key");

        var result = await Revoke().Handle(new RevokePasskeyCommand(passkey.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(Now, passkey.RevokedAt);
    }

    [Fact]
    public async Task Revoke_KeepsTheLastFactorWhenThePolicyRequiresTwoFactor()
    {
        var passkey = Add(_userId, "key");
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["*"] });

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Revoke().Handle(new RevokePasskeyCommand(passkey.Id), CancellationToken.None));

        Assert.Equal(DisableTwoFactorCommandHandler.RequiredCode, error.Code);
        Assert.Null(passkey.RevokedAt);
    }

    [Fact]
    public async Task Revoke_AllowsTheRemovalWhenAnotherFactorExists()
    {
        var first = Add(_userId, "one");
        _ = Add(_userId, "two");
        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { TwoFactorRoles = ["*"] });

        _ = await Revoke().Handle(new RevokePasskeyCommand(first.Id), CancellationToken.None);
        var last = _credentials.Items.First(c => !c.IsRevoked);
        _ = _twoFactor.Setup(t => t.GetStateAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(new TwoFactorState(Enabled: true, SetupPending: false, Now, 5));
        var result = await Revoke().Handle(new RevokePasskeyCommand(last.Id), CancellationToken.None);

        Assert.True(first.IsRevoked);
        Assert.True(result);
    }

    [Fact]
    public async Task Revoke_HidesForeignRevokedAndUnknownPasskeys()
    {
        var foreign = Add(Guid.NewGuid(), "foreign");
        var revoked = Add(_userId, "revoked");
        revoked.Revoke(Now);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoke().Handle(new RevokePasskeyCommand(foreign.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoke().Handle(new RevokePasskeyCommand(revoked.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoke().Handle(new RevokePasskeyCommand(Guid.NewGuid()), CancellationToken.None));

        _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Revoke().Handle(new RevokePasskeyCommand(foreign.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Revoke().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task BeginLogin_DelegatesToTheService()
    {
        var challenge = new PasskeyChallenge(Guid.NewGuid(), Credential);
        _ = _service.Setup(s => s.BeginLoginAsync(It.IsAny<CancellationToken>())).ReturnsAsync(challenge);
        var handler = new BeginPasskeyLoginCommandHandler(_service.Object);

        var result = await handler.Handle(new BeginPasskeyLoginCommand(), CancellationToken.None);

        Assert.Same(challenge, result);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Login_SignsTheOwnerInAndRecordsTheUse()
    {
        var passkey = Add(_userId, "key", "cred-login");
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        SetupAssertion("cred-login", 9);

        var result = await Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None);

        Assert.Equal(_userId, result.UserId);
        Assert.Equal(Now, passkey.LastUsedAt);
        Assert.Equal(9, passkey.SignCount);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasskeyLogin && r.Success && r.AuthMethod == "passkey"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Login_UsesTheRequestedTenantOfAMember()
    {
        _ = Add(_userId, "key", "cred-login");
        var other = Guid.NewGuid();
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        _memberships.Items.Add(new TenantMembership(other, _userId, TenantRoles.Member));
        SetupAssertion("cred-login", 1);

        var result = await Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, other), CancellationToken.None);
        var denied = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(other, result.TenantId);
        Assert.Equal(PasskeyLoginCommandHandler.DeniedCode, denied.Code);
    }

    [Fact]
    public async Task Login_FallsBackToThePreferredTenantAndLetsAPlatformAdministratorWithoutMemberships()
    {
        _ = Add(_userId, "key", "cred-login");
        SetupAssertion("cred-login", 1);
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, tenantId: _tenant) with { IsPlatformAdmin = true });

        var preferred = await Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None);
        var anyTenant = await Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(_tenant, preferred.TenantId);
        Assert.NotNull(anyTenant.TenantId);
    }

    [Fact]
    public async Task Login_UsesTheFirstMembershipWhenThereIsNoPreferredTenant()
    {
        _ = Add(_userId, "key", "cred-login");
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        SetupAssertion("cred-login", 1);

        var result = await Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None);

        Assert.Equal(_tenant, result.TenantId);
    }

    [Fact]
    public async Task Login_RefusesAccountsThatCannotSignIn()
    {
        _ = Add(_userId, "key", "cred-login");
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        SetupAssertion("cred-login", 1);
        var request = new PasskeyLoginCommand(Guid.NewGuid(), Credential, null);

        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, active: false));
        var inactive = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(request, CancellationToken.None));
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account(_userId, confirmed: false));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(request, CancellationToken.None));
        _ = _accounts.Setup(a => a.FindByIdAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((AccountInfo?)null);
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(request, CancellationToken.None));

        Assert.Equal(PasskeyLoginCommandHandler.DeniedCode, inactive.Code);
    }

    [Fact]
    public async Task Login_RefusesAnAccountWithoutAnyActiveTenant()
    {
        _ = Add(_userId, "key", "cred-login");
        var suspended = new TenantMembership(_tenant, _userId, TenantRoles.Member);
        suspended.Suspend(Now);
        _memberships.Items.Add(suspended);
        SetupAssertion("cred-login", 1);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None));
    }

    [Fact]
    public async Task Login_RefusesPasswordlessAccessToASingleSignOnOnlyTenant()
    {
        _ = Add(_userId, "key", "cred-login");
        _memberships.Items.Add(new TenantMembership(_tenant, _userId, TenantRoles.Member));
        _ = _policies.Setup(p => p.ForTenantAsync(_tenant, It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default with { SsoOnly = true });
        SetupAssertion("cred-login", 1);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, _tenant), CancellationToken.None));

        Assert.Equal(PasskeyLoginCommandHandler.SsoRequiredCode, error.Code);
    }

    [Fact]
    public async Task Login_AuditsAndRejectsAnInvalidAssertion()
    {
        _ = _service
            .Setup(s => s.FinishLoginAsync(It.IsAny<Guid>(), It.IsAny<JsonElement>(), It.IsAny<Func<string, CancellationToken, Task<PasskeyStoredCredential?>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PasskeyAssertion?)null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None));

        Assert.Contains("credential", error.Errors.Keys);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.PasskeyLogin && !r.Success), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Login().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Login_RejectsAnUnknownCredential()
    {
        SetupAssertion("never-registered", 1);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None));
    }

    [Fact]
    public async Task Login_IgnoresRevokedCredentials()
    {
        var passkey = Add(_userId, "key", "cred-login");
        passkey.Revoke(Now);
        SetupAssertion("cred-login", 1);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Login().Handle(new PasskeyLoginCommand(Guid.NewGuid(), Credential, null), CancellationToken.None));
    }

    private WebAuthnCredential Add(Guid owner, string name, string? credentialId = null)
    {
        var passkey = new WebAuthnCredential(owner, credentialId ?? ("cred-" + Guid.NewGuid().ToString("N")), "AAAA", name);
        _credentials.Items.Add(passkey);
        return passkey;
    }

    private void SetupFinish(PasskeyRegistration registration) =>
        _ = _service
            .Setup(s => s.FinishRegistrationAsync(_userId, It.IsAny<Guid>(), It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(registration);

    private void SetupAssertion(string credentialId, long signCount) =>
        _ = _service
            .Setup(s => s.FinishLoginAsync(It.IsAny<Guid>(), It.IsAny<JsonElement>(), It.IsAny<Func<string, CancellationToken, Task<PasskeyStoredCredential?>>>(), It.IsAny<CancellationToken>()))
            .Returns(async (Guid _, JsonElement _, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken token) =>
            {
                var found = await lookup(credentialId, token);
                return found is null ? null : new PasskeyAssertion(found.CredentialId, signCount);
            });

    private BeginPasskeyRegistrationCommandHandler BeginRegistration() => new(_user.Object, _accounts.Object, _credentials, _service.Object);

    private RegisterPasskeyCommandHandler Register() => new(_user.Object, _credentials, _service.Object, _twoFactor.Object, _audit.Object, _unitOfWork.Object);

    private RenamePasskeyCommandHandler Rename() => new(_user.Object, _credentials, TestMapper.Create(), _audit.Object, _unitOfWork.Object);

    private RevokePasskeyCommandHandler Revoke() => new(
        _user.Object,
        _credentials,
        _twoFactor.Object,
        new TwoFactorRequirement(_policies.Object, _memberships, _tenantProvider.Object),
        _audit.Object,
        _clock.Object,
        _unitOfWork.Object);

    private PasskeyLoginCommandHandler Login() => new(_service.Object, _credentials, _accounts.Object, _memberships, _policies.Object, _audit.Object, _clock.Object, _unitOfWork.Object);
}
