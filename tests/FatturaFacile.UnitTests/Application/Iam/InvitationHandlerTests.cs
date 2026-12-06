// <copyright file="InvitationHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class InvitationHandlerTests
{
    private const string Token = "invitation-token";

    private static readonly DateTime Now = IamFixtures.Now;

    private readonly Tenant _tenant = new("Acme", "Acme SA", "CH", "CHF");
    private readonly Mock<IAccountGateway> _accounts = new();
    private readonly Mock<IInvitationAccountGateway> _provisioner = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly Mock<ISecurityPolicyProvider> _policies = new();
    private readonly Mock<ISecurityAuditWriter> _audit = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly InMemoryRepository<TenantInvitation> _invitations = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly InMemoryRepository<Tenant> _tenants;
    private readonly TenantInvitation _invitation;

    public InvitationHandlerTests()
    {
        _tenants = new InMemoryRepository<Tenant>(_tenant);
        _invitation = new TenantInvitation("Invitee@Example.test", TenantRoles.Member, OpaqueToken.Hash(Token), Now.AddDays(2));
        _invitation.AssignTenant(_tenant.Id);
        _invitation.Describe(Guid.NewGuid(), ["sales"]);
        _invitations.Items.Add(_invitation);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _tenantProvider.Setup(t => t.BeginGlobalScope()).Returns(Mock.Of<IDisposable>());
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = _policies.Setup(p => p.ForTenantAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(SecurityPolicyValues.Default);
    }

    [Fact]
    public async Task Preview_ShowsTheInvitationAndPinsTheTenant()
    {
        var handler = new PreviewInvitationQueryHandler(Lookup());

        var preview = await handler.Handle(new PreviewInvitationQuery(Token), CancellationToken.None);

        Assert.Equal("invitee@example.test", preview.Email);
        Assert.Equal(TenantRoles.Member, preview.Role);
        Assert.Equal(_tenant.Id, preview.TenantId);
        Assert.Equal("Acme", preview.TenantName);
        Assert.Equal(["sales"], preview.Modules);
        Assert.Equal(Now.AddDays(2), preview.ExpiresAt);
        Assert.False(preview.HasAccount);
        _tenantProvider.Verify(t => t.SetTenant(_tenant.Id), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Preview_ReportsAnExistingAccount()
    {
        _ = _accounts.Setup(a => a.FindByEmailAsync("invitee@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(IamFixtures.Account());

        var preview = await new PreviewInvitationQueryHandler(Lookup()).Handle(new PreviewInvitationQuery(Token), CancellationToken.None);

        Assert.True(preview.HasAccount);
    }

    [Fact]
    public async Task Preview_RefusesUnknownRevokedAcceptedExpiredAndTenantlessInvitations()
    {
        var handler = new PreviewInvitationQueryHandler(Lookup());
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PreviewInvitationQuery("nope"), CancellationToken.None));

        _invitation.Revoke(Now);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PreviewInvitationQuery(Token), CancellationToken.None));

        var expired = new TenantInvitation("late@example.test", TenantRoles.Member, OpaqueToken.Hash("late"), Now.AddDays(-1));
        expired.AssignTenant(_tenant.Id);
        _invitations.Items.Add(expired);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PreviewInvitationQuery("late"), CancellationToken.None));

        var orphan = new TenantInvitation("orphan@example.test", TenantRoles.Member, OpaqueToken.Hash("orphan"), null);
        _invitations.Items.Add(orphan);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PreviewInvitationQuery("orphan"), CancellationToken.None));

        var ghost = new TenantInvitation("ghost@example.test", TenantRoles.Member, OpaqueToken.Hash("ghost"), null);
        ghost.AssignTenant(Guid.NewGuid());
        _invitations.Items.Add(ghost);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new PreviewInvitationQuery("ghost"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Lookup().RequirePendingAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Accept_CreatesTheAccountOfANewInvitee()
    {
        var userId = Guid.NewGuid();
        NewAccountRequest? created = null;
        _ = _provisioner
            .Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .Callback<NewAccountRequest, CancellationToken>((r, _) => created = r)
            .ReturnsAsync(new AccountCreationResult(userId, []));

        var result = await Accept().Handle(new AcceptInvitationCommand(Token, " Ada Lovelace ", IamFixtures.StrongPassword, IamFixtures.StrongPassword), CancellationToken.None);

        Assert.Equal(new InvitationAcceptedDto(_tenant.Id, userId, TenantRoles.Member, AccountCreated: true), result);
        Assert.NotNull(created);
        Assert.Equal("invitee@example.test", created.Email);
        Assert.Equal("Ada Lovelace", created.Name);
        Assert.True(created.EmailConfirmed);
        Assert.Equal(_tenant.Id, created.TenantId);
        var membership = Assert.Single(_memberships.Added);
        Assert.Equal((_tenant.Id, userId, TenantRoles.Member), (membership.TenantId, membership.UserId, membership.Role));
        Assert.Equal(TenantInvitation.Accepted, _invitation.Status);
        Assert.Equal(Now, _invitation.AcceptedAt);
        _audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.InvitationAccepted && r.TenantId == _tenant.Id && r.SubjectUserId == userId), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Accept().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Accept_RequiresTheAccountDataOfANewInvitee()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Accept().Handle(new AcceptInvitationCommand(Token, null, null, null), CancellationToken.None));

        Assert.Contains("name", error.Errors.Keys);
        Assert.Contains("password", error.Errors.Keys);
        Assert.Empty(_memberships.Added);
        Assert.Equal(TenantInvitation.Pending, _invitation.Status);
    }

    [Fact]
    public async Task Accept_AppliesThePasswordPolicyOfTheInvitingTenant()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Accept().Handle(new AcceptInvitationCommand(Token, "Ada", "weak", "weak"), CancellationToken.None));

        Assert.Contains("password", error.Errors.Keys);
        Assert.DoesNotContain("name", error.Errors.Keys);
        _policies.Verify(p => p.ForTenantAsync(_tenant.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Accept_ReportsAFailedAccountCreation(bool withReason)
    {
        _ = _provisioner
            .Setup(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountCreationResult(null, withReason ? ["Duplicate user name."] : []));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Accept().Handle(new AcceptInvitationCommand(Token, "Ada", IamFixtures.StrongPassword, IamFixtures.StrongPassword), CancellationToken.None));

        Assert.Equal(withReason ? "Duplicate user name." : "The account could not be created.", error.Errors["password"][0]);
    }

    [Fact]
    public async Task Accept_LetsAnExistingInviteeJoinWhenSignedIn()
    {
        var account = IamFixtures.Account();
        _ = _accounts.Setup(a => a.FindByEmailAsync("invitee@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(account);
        _currentUser.SetupGet(u => u.UserId).Returns(account.Id);

        var result = await Accept().Handle(new AcceptInvitationCommand(Token, null, null, null), CancellationToken.None);

        Assert.False(result.AccountCreated);
        Assert.Equal(account.Id, result.UserId);
        Assert.Single(_memberships.Added);
        _provisioner.Verify(p => p.AdoptTenantIfNoneAsync(account.Id, _tenant.Id, It.IsAny<CancellationToken>()), Times.Once);
        _provisioner.Verify(p => p.CreateAsync(It.IsAny<NewAccountRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Accept_RefusesAnExistingInviteeWhoIsNotSignedInWithTheAccount()
    {
        var account = IamFixtures.Account();
        _ = _accounts.Setup(a => a.FindByEmailAsync("invitee@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(account);

        var anonymous = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Accept().Handle(new AcceptInvitationCommand(Token, null, null, null), CancellationToken.None));
        _currentUser.SetupGet(u => u.UserId).Returns(Guid.NewGuid());
        var other = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Accept().Handle(new AcceptInvitationCommand(Token, null, null, null), CancellationToken.None));

        Assert.Equal(AcceptInvitationCommandHandler.SignInRequiredCode, anonymous.Code);
        Assert.Equal(AcceptInvitationCommandHandler.SignInRequiredCode, other.Code);
        Assert.Empty(_memberships.Added);
    }

    [Fact]
    public async Task Accept_RefusesAnInviteeWhoAlreadyBelongsToTheTenant()
    {
        var account = IamFixtures.Account();
        _ = _accounts.Setup(a => a.FindByEmailAsync("invitee@example.test", It.IsAny<CancellationToken>())).ReturnsAsync(account);
        _currentUser.SetupGet(u => u.UserId).Returns(account.Id);
        _memberships.Items.Add(new TenantMembership(_tenant.Id, account.Id, TenantRoles.Member));

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Accept().Handle(new AcceptInvitationCommand(Token, null, null, null), CancellationToken.None));

        Assert.Equal(AcceptInvitationCommandHandler.AlreadyMemberCode, error.Code);
    }

    [Fact]
    public async Task Accept_ReportsAnUnknownInvitation() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Accept().Handle(new AcceptInvitationCommand("nope", null, null, null), CancellationToken.None));

    [Fact]
    public void Validators_CheckTheTokenAndTheOptionalFields()
    {
        var preview = new PreviewInvitationQueryValidator();
        var accept = new AcceptInvitationCommandValidator();

        Assert.False(preview.Validate(new PreviewInvitationQuery(string.Empty)).IsValid);
        Assert.False(preview.Validate(new PreviewInvitationQuery(new string('x', 256))).IsValid);
        Assert.True(preview.Validate(new PreviewInvitationQuery(Token)).IsValid);
        Assert.True(accept.Validate(new AcceptInvitationCommand(Token, null, null, null)).IsValid);
        Assert.True(accept.Validate(new AcceptInvitationCommand(Token, "Ada", "secret", "secret")).IsValid);
        Assert.Equal(["token"], accept.Validate(new AcceptInvitationCommand(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["name"], accept.Validate(new AcceptInvitationCommand(Token, "A", null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["password"], accept.Validate(new AcceptInvitationCommand(Token, null, "secret", "other")).Errors.Select(e => e.PropertyName));
        Assert.Equal(["password"], accept.Validate(new AcceptInvitationCommand(Token, null, string.Empty, string.Empty)).Errors.Select(e => e.PropertyName));
    }

    private InvitationLookup Lookup() => new(_invitations, _tenants, _accounts.Object, _tenantProvider.Object, _clock.Object);

    private AcceptInvitationCommandHandler Accept() =>
        new(Lookup(), _currentUser.Object, _policies.Object, _provisioner.Object, _invitations, _memberships, _audit.Object, _clock.Object, _unitOfWork.Object);
}
