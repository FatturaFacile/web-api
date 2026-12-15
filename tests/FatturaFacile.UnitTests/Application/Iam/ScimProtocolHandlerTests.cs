// <copyright file="ScimProtocolHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class ScimProtocolHandlerTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    private readonly Tenant _organization = new("Scim", "Scim SA");
    private readonly Guid _tenant;
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IScimUserDirectory> _directory = new();
    private readonly InMemoryRepository<ScimToken> _tokens = new();
    private readonly InMemoryRepository<ScimGroupMapping> _mappings = new();
    private readonly InMemoryRepository<ScimProvisioningLog> _logs = new();
    private readonly ScimRequestContext _context = new() { TokenId = Guid.NewGuid() };

    public ScimProtocolHandlerTests()
    {
        _tenant = _organization.Id;
        _tenantProvider.SetupGet(p => p.TenantId).Returns(_tenant);
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Authenticate_ResolvesTheTenantOfAnActiveTokenAndTouchesIt()
    {
        var token = new ScimToken(OpaqueToken.Hash("secret"), "hint1234", null);
        token.AssignTenant(_tenant);
        _tokens.Items.Add(token);

        var principal = await Authenticator().Handle(new AuthenticateScimTokenCommand(" secret "), CancellationToken.None);

        Assert.Equal(new ScimPrincipal(token.Id, _tenant, IsTenantActive: true), principal);
        Assert.Equal(Now, token.LastUsedAt);
    }

    [Fact]
    public async Task Authenticate_RefusesMissingUnknownRevokedAndExpiredTokens()
    {
        var revoked = new ScimToken(OpaqueToken.Hash("revoked"), "hint1234", null);
        revoked.AssignTenant(_tenant);
        revoked.Revoke(Now);
        var expired = new ScimToken(OpaqueToken.Hash("expired"), "hint1234", Now.AddMinutes(-1));
        expired.AssignTenant(_tenant);
        var detached = new ScimToken(OpaqueToken.Hash("detached"), "hint1234", null);
        _tokens.Items.Add(revoked);
        _tokens.Items.Add(expired);
        _tokens.Items.Add(detached);

        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand(null), CancellationToken.None));
        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand("  "), CancellationToken.None));
        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand("unknown"), CancellationToken.None));
        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand("revoked"), CancellationToken.None));
        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand("expired"), CancellationToken.None));
        Assert.Null(await Authenticator().Handle(new AuthenticateScimTokenCommand("detached"), CancellationToken.None));
    }

    [Fact]
    public async Task Authenticate_FlagsTheTokenOfAnOrganizationThatIsNotActiveWithoutUsingIt()
    {
        var token = new ScimToken(OpaqueToken.Hash("secret"), "hint1234", null);
        token.AssignTenant(_tenant);
        _tokens.Items.Add(token);
        _organization.Suspend();

        var principal = await Authenticator().Handle(new AuthenticateScimTokenCommand("secret"), CancellationToken.None);

        Assert.Equal(new ScimPrincipal(token.Id, _tenant, IsTenantActive: false), principal);
        Assert.Null(token.LastUsedAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Authenticate_FlagsTheTokenOfAMissingOrganization()
    {
        var token = new ScimToken(OpaqueToken.Hash("orphan"), "hint1234", null);
        token.AssignTenant(Guid.NewGuid());
        _tokens.Items.Add(token);

        var principal = await Authenticator().Handle(new AuthenticateScimTokenCommand("orphan"), CancellationToken.None);

        Assert.False(principal!.IsTenantActive);
        Assert.Null(token.LastUsedAt);
    }

    [Fact]
    public async Task ListUsers_ParsesTheFilterAndClampsTheWindow()
    {
        _directory.Setup(d => d.ListAsync(_tenant, "a@x.test", 1, 100, It.IsAny<CancellationToken>())).ReturnsAsync(new ScimUserPage([], 0, 1));
        var handler = new ScimListUsersQueryHandler(_directory.Object, _tenantProvider.Object);

        var page = await handler.Handle(new ScimListUsersQuery("userName eq \"a@x.test\"", 0, 5000), CancellationToken.None);

        Assert.Equal(1, page.StartIndex);
        _directory.Verify(d => d.ListAsync(_tenant, "a@x.test", 1, 100, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ListUsers_RejectsUnsupportedFiltersAndRequiresATenant()
    {
        var handler = new ScimListUsersQueryHandler(_directory.Object, _tenantProvider.Object);

        var error = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ScimListUsersQuery("userName co \"a\""), CancellationToken.None));
        _tenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        Assert.Equal(ScimFilter.InvalidCode, error.Code);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new ScimListUsersQuery(null), CancellationToken.None));
    }

    [Fact]
    public async Task GetUser_ReportsAnUnknownMember()
    {
        var user = User();
        _directory.Setup(d => d.FindAsync(_tenant, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var handler = new ScimGetUserQueryHandler(_directory.Object, _tenantProvider.Object);

        var found = await handler.Handle(new ScimGetUserQuery(user.Id), CancellationToken.None);

        Assert.Equal(user, found);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimGetUserQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CreateUser_LogsSuccessAndConflict()
    {
        var user = User();
        var draft = new ScimUserDraft(user.UserName, user.Email, user.DisplayName);
        _directory.SetupSequence(d => d.CreateAsync(_tenant, draft, It.IsAny<CancellationToken>())).ReturnsAsync(user).ReturnsAsync((ScimUserResource?)null);
        var handler = new ScimCreateUserCommandHandler(_directory.Object, _tenantProvider.Object, Logger(), _unitOfWork.Object);

        var created = await handler.Handle(new ScimCreateUserCommand(draft), CancellationToken.None);
        var conflict = await handler.Handle(new ScimCreateUserCommand(draft), CancellationToken.None);

        Assert.Equal(user, created.Resource);
        Assert.False(created.Conflict);
        Assert.Null(conflict.Resource);
        Assert.True(conflict.Conflict);
        Assert.Equal([ScimLogStatuses.Success, ScimLogStatuses.Failure], _logs.Added.Select(l => l.Status));
        Assert.All(_logs.Added, l => Assert.Equal(_context.TokenId, l.ScimTokenId));
        Assert.Equal(ScimCreateUserCommandHandler.AlreadyExists, _logs.Added[1].Error);
    }

    [Fact]
    public void CreateAndReplaceUser_ValidatorsCheckTheAttributes()
    {
        var invalid = new ScimUserDraft("not-an-email", "bad", new string('x', 251), true, "owner");

        var create = new ScimCreateUserCommandValidator().Validate(new ScimCreateUserCommand(invalid));
        var replace = new ScimReplaceUserCommandValidator().Validate(new ScimReplaceUserCommand(Guid.NewGuid(), new ScimUserDraft(null, null, null)));

        Assert.Equal(["userName", "emails", "displayName", "role"], create.Errors.Select(e => e.PropertyName).Distinct());
        Assert.Equal(["userName"], replace.Errors.Select(e => e.PropertyName).Distinct());
        Assert.True(new ScimCreateUserCommandValidator().Validate(new ScimCreateUserCommand(new ScimUserDraft("a@x.test", null, null))).IsValid);
    }

    [Fact]
    public async Task ReplaceUser_LogsOrReportsAnUnknownMember()
    {
        var user = User();
        var draft = new ScimUserDraft(user.UserName, user.Email, user.DisplayName, Active: false);
        _directory.Setup(d => d.ReplaceAsync(_tenant, user.Id, draft, It.IsAny<CancellationToken>())).ReturnsAsync(user with { Active = false });
        var handler = new ScimReplaceUserCommandHandler(_directory.Object, _tenantProvider.Object, Logger(), _unitOfWork.Object);

        var replaced = await handler.Handle(new ScimReplaceUserCommand(user.Id, draft), CancellationToken.None);

        Assert.False(replaced.Active);
        Assert.Equal("replace", Assert.Single(_logs.Added).Operation);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimReplaceUserCommand(Guid.NewGuid(), draft), CancellationToken.None));
    }

    [Fact]
    public async Task PatchUser_DeactivatesThroughTheActiveAttribute()
    {
        var user = User();
        _directory.Setup(d => d.FindAsync(_tenant, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _directory
            .Setup(d => d.ReplaceAsync(_tenant, user.Id, It.Is<ScimUserDraft>(x => !x.Active && x.UserName == user.UserName), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user with { Active = false });
        var handler = new ScimPatchUserCommandHandler(_directory.Object, _tenantProvider.Object, Logger(), _unitOfWork.Object);

        var patched = await handler.Handle(new ScimPatchUserCommand(user.Id, [Operation("Replace", "active", "false")]), CancellationToken.None);

        Assert.False(patched.Active);
        Assert.Equal("patch", Assert.Single(_logs.Added).Operation);
    }

    [Fact]
    public async Task PatchUser_RejectsAnUnknownMemberAnInvalidUserNameAndAVanishedUser()
    {
        var user = User();
        _directory.Setup(d => d.FindAsync(_tenant, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var handler = new ScimPatchUserCommandHandler(_directory.Object, _tenantProvider.Object, Logger(), _unitOfWork.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimPatchUserCommand(Guid.NewGuid(), []), CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ScimPatchUserCommand(user.Id, [Operation("replace", "userName", "\"nobody\"")]), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => handler.Handle(new ScimPatchUserCommand(user.Id, []), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteUser_RemovesTheMembershipOrReportsItMissing()
    {
        var id = Guid.NewGuid();
        _directory.Setup(d => d.RemoveAsync(_tenant, id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new ScimDeleteUserCommandHandler(_directory.Object, _tenantProvider.Object, Logger(), _unitOfWork.Object);

        Assert.True(await handler.Handle(new ScimDeleteUserCommand(id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimDeleteUserCommand(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal("delete", Assert.Single(_logs.Added).Operation);
    }

    [Fact]
    public async Task Groups_ListGetAndFilterByName()
    {
        var finance = Mapping("Finance", "accountant");
        var staff = Mapping("Staff", "member");
        var member = User();
        _mappings.Items.Add(staff);
        _mappings.Items.Add(finance);
        _directory.Setup(d => d.ListByRoleAsync(_tenant, "accountant", It.IsAny<CancellationToken>())).ReturnsAsync([member]);
        _directory.Setup(d => d.ListByRoleAsync(_tenant, "member", It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var list = new ScimListGroupsQueryHandler(_mappings, Assembler(), _tenantProvider.Object);
        var get = new ScimGetGroupQueryHandler(_mappings, Assembler(), _tenantProvider.Object);

        var all = await list.Handle(new ScimListGroupsQuery(null, 2, 1), CancellationToken.None);
        var byName = await list.Handle(new ScimListGroupsQuery("displayName eq \"finance\""), CancellationToken.None);
        var one = await get.Handle(new ScimGetGroupQuery(finance.Id), CancellationToken.None);

        Assert.Equal(2, all.Total);
        Assert.Equal("Staff", Assert.Single(all.Items).DisplayName);
        Assert.Equal(member.Id, Assert.Single(Assert.Single(byName.Items).Members).Id);
        Assert.Equal(member.Id, Assert.Single(one.Members).Id);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => get.Handle(new ScimGetGroupQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task CreateGroup_AddsTheMappingWithItsMembersOrReportsAConflict()
    {
        var member = User();
        _directory.Setup(d => d.SetRoleAsync(_tenant, member.Id, ProvisionableRoles.Default, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _directory.Setup(d => d.ListByRoleAsync(_tenant, ProvisionableRoles.Default, It.IsAny<CancellationToken>())).ReturnsAsync([member]);
        var handler = new ScimCreateGroupCommandHandler(_mappings, Assembler(), _tenantProvider.Object, Logger(), _unitOfWork.Object);

        var created = await handler.Handle(new ScimCreateGroupCommand(" Everyone ", [member.Id]), CancellationToken.None);
        var conflict = await handler.Handle(new ScimCreateGroupCommand("everyone", []), CancellationToken.None);

        Assert.Equal("Everyone", created.Resource!.DisplayName);
        Assert.True(conflict.Conflict);
        Assert.Equal([ScimLogStatuses.Success, ScimLogStatuses.Failure], _logs.Added.Select(l => l.Status));
        Assert.Equal(["displayName"], (await new ScimCreateGroupCommandValidator().ValidateAsync(new ScimCreateGroupCommand(null, []), CancellationToken.None)).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task ReplaceGroup_GivesTheRoleToNewMembersAndTheDefaultToThoseWhoLeft()
    {
        var mapping = Mapping("Finance", "accountant");
        _mappings.Items.Add(mapping);
        var leaving = User();
        var joining = User();
        _directory.Setup(d => d.ListByRoleAsync(_tenant, "accountant", It.IsAny<CancellationToken>())).ReturnsAsync([leaving]);
        _directory.Setup(d => d.SetRoleAsync(_tenant, joining.Id, "accountant", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _directory.Setup(d => d.SetRoleAsync(_tenant, leaving.Id, ProvisionableRoles.Default, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new ScimReplaceGroupCommandHandler(_mappings, Assembler(), _tenantProvider.Object, Logger(), _unitOfWork.Object);

        _ = await handler.Handle(new ScimReplaceGroupCommand(mapping.Id, [joining.Id]), CancellationToken.None);

        _directory.Verify(d => d.SetRoleAsync(_tenant, joining.Id, "accountant", It.IsAny<CancellationToken>()), Times.Once);
        _directory.Verify(d => d.SetRoleAsync(_tenant, leaving.Id, ProvisionableRoles.Default, It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimReplaceGroupCommand(Guid.NewGuid(), []), CancellationToken.None));
    }

    [Fact]
    public async Task PatchGroup_AddsRemovesAndReplacesMembers()
    {
        var mapping = Mapping("Finance", "accountant");
        _mappings.Items.Add(mapping);
        var stays = User();
        var goes = User();
        var arrives = User();
        _directory.Setup(d => d.ListByRoleAsync(_tenant, "accountant", It.IsAny<CancellationToken>())).ReturnsAsync([stays, goes]);
        _directory.Setup(d => d.SetRoleAsync(_tenant, It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new ScimPatchGroupCommandHandler(_mappings, Assembler(), _tenantProvider.Object, Logger(), _unitOfWork.Object);

        _ = await handler.Handle(
            new ScimPatchGroupCommand(
                mapping.Id,
                [Operation("add", "members", $"[{{\"value\":\"{arrives.Id}\"}}]"), Operation("remove", $"members[value eq \"{goes.Id}\"]", null)]),
            CancellationToken.None);
        _ = await handler.Handle(new ScimPatchGroupCommand(mapping.Id, [Operation("replace", "members", $"[{{\"value\":\"{stays.Id}\"}}]")]), CancellationToken.None);

        _directory.Verify(d => d.SetRoleAsync(_tenant, arrives.Id, "accountant", It.IsAny<CancellationToken>()), Times.Once);
        _directory.Verify(d => d.SetRoleAsync(_tenant, goes.Id, ProvisionableRoles.Default, It.IsAny<CancellationToken>()), Times.Exactly(2));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimPatchGroupCommand(Guid.NewGuid(), []), CancellationToken.None));
    }

    [Fact]
    public async Task GroupMembers_UnknownUsersAreReportedNotFound()
    {
        var mapping = Mapping("Finance", "accountant");
        _directory.Setup(d => d.ListByRoleAsync(_tenant, "accountant", It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _directory.Setup(d => d.SetRoleAsync(_tenant, It.IsAny<Guid>(), "accountant", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Assembler().ApplyMembersAsync(_tenant, mapping, [Guid.NewGuid()], [], CancellationToken.None));
    }

    [Fact]
    public async Task DeleteGroup_RemovesTheMappingOrReportsItMissing()
    {
        var mapping = Mapping("Finance", "accountant");
        _mappings.Items.Add(mapping);
        var handler = new ScimDeleteGroupCommandHandler(_mappings, Logger(), _unitOfWork.Object);

        Assert.True(await handler.Handle(new ScimDeleteGroupCommand(mapping.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ScimDeleteGroupCommand(mapping.Id), CancellationToken.None));
        Assert.Empty(_mappings.Items);
    }

    [Fact]
    public void Patcher_AppliesAttributesInBothPathAndObjectForm()
    {
        var current = new ScimUserDraft("a@x.test", "a@x.test", "A");

        var result = ScimUserPatcher.Apply(
            current,
            [
                Operation("replace", null, /*lang=json,strict*/ "{\"displayName\":\"New Name\",\"active\":\"False\",\"emails\":[{\"value\":\"b@x.test\"}],\"unknown\":1}"),
                Operation("add", "userName", "\"c@x.test\""),
                Operation("replace", "emails[type eq \"work\"].value", "\"d@x.test\""),
                Operation("remove", "displayName", null),
                Operation("replace", "title", "\"Boss\""),
                Operation("replace", "displayName", "5"),
                Operation("replace", null, "5"),
            ]);

        Assert.Equal("c@x.test", result.UserName);
        Assert.Equal("d@x.test", result.Email);
        Assert.Equal("New Name", result.DisplayName);
        Assert.False(result.Active);
    }

    [Fact]
    public void Patcher_ReadsBooleansAndEmailsOfEveryShape()
    {
        var current = new ScimUserDraft("a@x.test", "a@x.test", "A", Active: false);

        var enabled = ScimUserPatcher.Apply(current, [Operation("replace", "active", "true")]);
        var garbage = ScimUserPatcher.Apply(current, [Operation("replace", "active", "7"), Operation("replace", "emails", /*lang=json,strict*/ "{\"value\":\"o@x.test\"}"), Operation("replace", "emails", "7")]);

        Assert.True(enabled.Active);
        Assert.False(garbage.Active);
        Assert.Equal("o@x.test", garbage.Email);
    }

    [Fact]
    public void Filter_AcceptsOnlyEqualityOnAllowedAttributes()
    {
        Assert.Null(ScimFilter.ParseEquals(null, "userName"));
        Assert.Equal("a b", ScimFilter.ParseEquals("USERNAME eq \"a b\"", "userName"));
        _ = Assert.Throws<BadRequestException>(() => ScimFilter.ParseEquals("displayName eq \"x\"", "userName"));
        _ = Assert.Throws<BadRequestException>(() => ScimFilter.ParseEquals("userName pr", "userName"));
    }

    [Fact]
    public void Registration_WiresTheScimServices()
    {
        var services = new ServiceCollection();

        _ = services.AddScim();

        Assert.Contains(services, d => d.ServiceType == typeof(ScimRequestContext));
        Assert.Contains(services, d => d.ServiceType == typeof(ScimGroupAssembler));
        Assert.Contains(services, d => d.ServiceType == typeof(ScimProvisioningLogger));
    }

    private static ScimPatchOperation Operation(string op, string? path, string? json) =>
        new(op, path, json is null ? null : JsonSerializer.Deserialize<JsonElement>(json));

    private static ScimUserResource User() =>
        new(Guid.NewGuid(), "u@x.test", "u@x.test", "User", true, "member", Now);

    private ScimGroupAssembler Assembler() => new(_directory.Object);

    private ScimProvisioningLogger Logger() => new(_logs, _context);

    private ScimGroupMapping Mapping(string name, string role)
    {
        var mapping = new ScimGroupMapping(name, role);
        mapping.AssignTenant(_tenant);
        return mapping;
    }

    private AuthenticateScimTokenCommandHandler Authenticator() =>
        new(new InMemoryCrossTenantReader<ScimToken>(_tokens), _tokens, new InMemoryRepository<Tenant>(_organization), _clock.Object, _unitOfWork.Object);
}
