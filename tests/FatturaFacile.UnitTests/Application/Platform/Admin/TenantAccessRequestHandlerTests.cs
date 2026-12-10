// <copyright file="TenantAccessRequestHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Admin;

public sealed class TenantAccessRequestHandlerTests
{
    private readonly AdminHarness _harness = new();

    [Fact]
    public async Task List_ReturnsThePendingRequestsOfVerifiedUsersOldestFirst()
    {
        var verified = _harness.AddAccount();
        var unverified = _harness.AddAccount(verified: false);
        var first = _harness.AddRequest(verified.Id, "First");
        _ = _harness.AddRequest(unverified.Id, "Hidden");
        var second = _harness.AddRequest(verified.Id, "Second");
        first.StampCreated(AdminHarness.Now.AddDays(-2), null);
        second.StampCreated(AdminHarness.Now.AddDays(-1), null);
        var decided = _harness.AddRequest(verified.Id, "Decided");
        decided.Reject(_harness.AdminId, "no", AdminHarness.Now);

        var result = await List().Handle(new ListTenantAccessRequestsQuery(null, null, GridRequest.Default), CancellationToken.None);
        var rejected = await List().Handle(new ListTenantAccessRequestsQuery("rejected", null, GridRequest.Default), CancellationToken.None);

        Assert.Equal(["First", "Second"], result.Page!.Items.Select(r => r.RequestedCompanyName));
        Assert.Equal(verified.Email, result.Page.Items[0].User!.Email);
        Assert.Equal("Decided", Assert.Single(rejected.Page!.Items).RequestedCompanyName);
        Assert.Equal("no", rejected.Page.Items[0].RejectionReason);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => List().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ServesTheDistinctValuesOfAColumn()
    {
        var verified = _harness.AddAccount();
        _ = _harness.AddRequest(verified.Id, "A", country: "IT");
        _ = _harness.AddRequest(verified.Id, "B", country: "CH");
        var grid = new GridRequest { ValuesColumn = "requested_country" };

        var result = await List().Handle(new ListTenantAccessRequestsQuery(null, null, grid), CancellationToken.None);

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task Assembler_JoinsTheCompanyAndToleratesMissingAccounts()
    {
        var verified = _harness.AddAccount();
        var tenant = _harness.AddTenant("Joined");
        var approved = _harness.AddRequest(verified.Id);
        approved.Approve(tenant.Id, _harness.AdminId, AdminHarness.Now);
        var orphan = _harness.AddRequest(Guid.NewGuid());
        var assembler = _harness.Assembler();

        var rows = await assembler.AssembleAsync([approved, orphan], CancellationToken.None);

        Assert.Equal("Joined", rows[0].Tenant!.Name);
        Assert.Equal(verified.Id, rows[0].User!.Id);
        Assert.Null(rows[1].User);
        Assert.Null(rows[1].Tenant);
        Assert.Empty(await assembler.AssembleAsync([], CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => assembler.AssembleAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Approve_CreatesTheRequestedCompanyAndMakesTheRequesterOwner()
    {
        var user = _harness.AddAccount();
        var request = _harness.AddRequest(user.Id, "New Srl", "IT 01234567890", "IT");

        var decided = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id), CancellationToken.None);

        var tenant = Assert.Single(_harness.Tenants.Added);
        Assert.Equal("New Srl", tenant.Name);
        Assert.Equal("IT 01234567890", tenant.VatNumber);
        Assert.Equal("EUR", tenant.DefaultCurrency);
        var membership = Assert.Single(_harness.Memberships.Added);
        Assert.Equal(TenantRoles.Owner, membership.Role);
        Assert.Equal("approved", decided.Status);
        Assert.Equal(tenant.Id, decided.Tenant!.Id);
        Assert.Equal(_harness.AdminId, decided.DecidedBy);
        _harness.Mailer.Verify(m => m.SendAsync(It.Is<AuthMail>(mail => mail.Kind == AuthMailKind.AccessApproved && mail.ToEmail == user.Email), It.IsAny<CancellationToken>()), Times.Once);
        _harness.Audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.AccessRequestApproved && r.SubjectUserId == user.Id), It.IsAny<CancellationToken>()), Times.Once);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Approve_ASwissRequestCreatesAFormattedUid()
    {
        var user = _harness.AddAccount();
        var request = _harness.AddRequest(user.Id, "Neu AG", "CHE116281710", "CH");
        var odd = _harness.AddRequest(_harness.AddAccount().Id, "Odd AG", "not-a-uid", "CH");

        _ = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id), CancellationToken.None);
        _ = await Approve().Handle(new ApproveTenantAccessRequestCommand(odd.Id), CancellationToken.None);

        Assert.Equal("CHE-116.281.710", _harness.Tenants.Added[0].UidNumber);
        Assert.Null(_harness.Tenants.Added[0].VatNumber);
        Assert.Equal("CHF", _harness.Tenants.Added[0].DefaultCurrency);
        Assert.Equal("not-a-uid", _harness.Tenants.Added[1].UidNumber);
    }

    [Fact]
    public async Task Approve_JoinsTheCompanyThatAlreadyCarriesTheTaxIdentifier()
    {
        var user = _harness.AddAccount();
        var existing = _harness.AddTenant("Existing", vat: "01234567890");
        var request = _harness.AddRequest(user.Id, "Whatever", "IT01234567890", "IT");

        var decided = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id) { Role = "accountant" }, CancellationToken.None);

        Assert.Empty(_harness.Tenants.Added);
        Assert.Equal(existing.Id, decided.Tenant!.Id);
        Assert.Equal("accountant", Assert.Single(_harness.Memberships.Added).Role);
    }

    [Fact]
    public async Task Approve_AnExistingCompanyDefaultsToMemberAndAnExistingMemberIsKept()
    {
        var user = _harness.AddAccount();
        var existing = _harness.AddTenant("Existing", vat: "01234567890");
        _ = _harness.AddMembership(existing.Id, user.Id, TenantRoles.Admin);
        var request = _harness.AddRequest(user.Id, "Whatever", "01234567890", "IT");
        var other = _harness.AddRequest(_harness.AddAccount().Id, "Whatever", "01234567890", "IT");

        _ = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id), CancellationToken.None);
        _ = await Approve().Handle(new ApproveTenantAccessRequestCommand(other.Id), CancellationToken.None);

        Assert.Equal(TenantRoles.Member, Assert.Single(_harness.Memberships.Added).Role);
        Assert.Equal(2, _harness.Memberships.Items.Count(m => m.TenantId == existing.Id));
    }

    [Fact]
    public async Task Approve_UsesTheTenantAlreadyOnTheRequest()
    {
        var user = _harness.AddAccount();
        var chosen = _harness.AddTenant("Chosen");
        var request = _harness.AddRequest(user.Id, "Other", "99999999999", "IT");
        var tenantField = typeof(TenantAccessRequest).GetProperty(nameof(TenantAccessRequest.TenantId))!;
        tenantField.SetValue(request, chosen.Id);

        var decided = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id), CancellationToken.None);

        Assert.Equal(chosen.Id, decided.Tenant!.Id);
        Assert.Empty(_harness.Tenants.Added);
    }

    [Fact]
    public async Task Approve_ForeignCompaniesAreMatchedByCountry()
    {
        var user = _harness.AddAccount();
        var german = _harness.AddTenant("DE GmbH", "DE", vat: "DE123456789");
        var request = _harness.AddRequest(user.Id, "DE GmbH", "123456789", "DE");

        var decided = await Approve().Handle(new ApproveTenantAccessRequestCommand(request.Id), CancellationToken.None);

        Assert.Equal(german.Id, decided.Tenant!.Id);
    }

    [Fact]
    public async Task Decisions_RefuseUnknownDecidedAndUnverifiedRequests()
    {
        var verified = _harness.AddAccount();
        var unverified = _harness.AddAccount(verified: false);
        var decided = _harness.AddRequest(verified.Id);
        decided.Reject(_harness.AdminId, null, AdminHarness.Now);
        var pendingUnverified = _harness.AddRequest(unverified.Id);
        var orphan = _harness.AddRequest(Guid.NewGuid());
        var tenant = _harness.AddTenant();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Approve().Handle(new ApproveTenantAccessRequestCommand(Guid.NewGuid()), CancellationToken.None));
        var already = await Assert.ThrowsAsync<ConflictException>(() => Approve().Handle(new ApproveTenantAccessRequestCommand(decided.Id), CancellationToken.None));
        var notVerified = await Assert.ThrowsAsync<ConflictException>(() => Reject().Handle(new RejectTenantAccessRequestCommand(pendingUnverified.Id), CancellationToken.None));
        var noAccount = await Assert.ThrowsAsync<ConflictException>(() => Move().Handle(new MoveTenantAccessRequestCommand(orphan.Id, tenant.Id), CancellationToken.None));

        Assert.Equal(AdminErrors.AccessRequestNotFound, missing.Code);
        Assert.Equal(AdminErrors.AccessRequestNotDecidable, already.Code);
        Assert.Equal(AdminErrors.AccessRequestNotDecidable, notVerified.Code);
        Assert.Equal(AdminErrors.AccessRequestNotDecidable, noAccount.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Approve().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Move_GivesAccessToTheChosenCompany()
    {
        var user = _harness.AddAccount();
        var tenant = _harness.AddTenant("Chosen");
        var request = _harness.AddRequest(user.Id);

        var decided = await Move().Handle(new MoveTenantAccessRequestCommand(request.Id, tenant.Id) { Role = "secretary" }, CancellationToken.None);
        var second = _harness.AddRequest(_harness.AddAccount().Id);
        _ = await Move().Handle(new MoveTenantAccessRequestCommand(second.Id, tenant.Id), CancellationToken.None);

        Assert.Equal(tenant.Id, decided.Tenant!.Id);
        Assert.Equal(["secretary", TenantRoles.Member], _harness.Memberships.Added.Select(m => m.Role));
        _harness.Audit.Verify(a => a.RecordAsync(It.Is<SecurityAuditRecord>(r => r.EventType == SecurityAuditEvents.AccessRequestMoved), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Move().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Move_ToAnUnknownCompanyIsAValidationError()
    {
        var request = _harness.AddRequest(_harness.AddAccount().Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Move().Handle(new MoveTenantAccessRequestCommand(request.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("tenant_id"));
        Assert.True(request.IsPending);
    }

    [Fact]
    public async Task Reject_StoresTheReasonAndNotifiesTheRequester()
    {
        var user = _harness.AddAccount();
        var request = _harness.AddRequest(user.Id);

        var decided = await Reject().Handle(new RejectTenantAccessRequestCommand(request.Id) { Reason = " duplicate " }, CancellationToken.None);

        Assert.Equal("rejected", decided.Status);
        Assert.Equal("duplicate", decided.RejectionReason);
        Assert.Null(decided.Tenant);
        _harness.Mailer.Verify(m => m.SendAsync(It.Is<AuthMail>(mail => mail.Kind == AuthMailKind.AccessRejected), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Reject().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Decider_NeedsASignedInAdministrator()
    {
        _ = _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);
        var user = _harness.AddAccount();
        var request = _harness.AddRequest(user.Id);
        var tenant = _harness.AddTenant();

        Assert.Equal(AdminHarness.Now, _harness.Decider().Now());
        _ = Assert.Throws<UnauthenticatedException>(() => _harness.Decider().Administrator());
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => _harness.Decider().GrantAccessAsync(request, tenant.Id, "member", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Decider().GrantAccessAsync(null!, tenant.Id, "member", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Outcome().CompleteAsync(null!, _harness.Accounts[0], "x", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Outcome().CompleteAsync(request, null!, "x", CancellationToken.None));
    }

    [Fact]
    public void Validators_CheckRolesProhibitedTenantsAndReason()
    {
        var approve = new ApproveTenantAccessRequestCommandValidator();
        var move = new MoveTenantAccessRequestCommandValidator();
        var reject = new RejectTenantAccessRequestCommandValidator();
        var list = new ListTenantAccessRequestsQueryValidator();
        var id = Guid.NewGuid();

        Assert.True(approve.Validate(new ApproveTenantAccessRequestCommand(id)).IsValid);
        Assert.True(approve.Validate(new ApproveTenantAccessRequestCommand(id) { Role = "owner" }).IsValid);
        Assert.False(approve.Validate(new ApproveTenantAccessRequestCommand(id) { Role = "god" }).IsValid);
        Assert.False(approve.Validate(new ApproveTenantAccessRequestCommand(id) { TenantId = new Optional<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.True(move.Validate(new MoveTenantAccessRequestCommand(id, Guid.NewGuid()) { Role = "member" }).IsValid);
        Assert.False(move.Validate(new MoveTenantAccessRequestCommand(id, null)).IsValid);
        Assert.False(move.Validate(new MoveTenantAccessRequestCommand(id, Guid.NewGuid()) { Role = "god" }).IsValid);
        Assert.True(reject.Validate(new RejectTenantAccessRequestCommand(id) { Reason = new string('a', 500), Role = "member" }).IsValid);
        Assert.False(reject.Validate(new RejectTenantAccessRequestCommand(id) { Reason = new string('a', 501) }).IsValid);
        Assert.False(reject.Validate(new RejectTenantAccessRequestCommand(id) { Role = "god" }).IsValid);
        Assert.False(reject.Validate(new RejectTenantAccessRequestCommand(id) { TenantId = new Optional<Guid?>(Guid.NewGuid()) }).IsValid);
        Assert.True(list.Validate(new ListTenantAccessRequestsQuery("approved", 5, GridRequest.Default)).IsValid);
        Assert.True(list.Validate(new ListTenantAccessRequestsQuery(null, null, GridRequest.Default)).IsValid);
        Assert.False(list.Validate(new ListTenantAccessRequestsQuery("weird", null, GridRequest.Default)).IsValid);
        Assert.False(list.Validate(new ListTenantAccessRequestsQuery(null, 4, GridRequest.Default)).IsValid);
        Assert.False(list.Validate(new ListTenantAccessRequestsQuery(null, 101, GridRequest.Default)).IsValid);
    }

    private ListTenantAccessRequestsQueryHandler List() =>
        new(_harness.Requests, _harness.Directory.Object, new GridQuery(new FakeQueryExecutor()), _harness.Assembler());

    private ApproveTenantAccessRequestCommandHandler Approve() => new(_harness.Tenants, _harness.Decider(), _harness.Outcome());

    private MoveTenantAccessRequestCommandHandler Move() => new(_harness.Tenants, _harness.Decider(), _harness.Outcome());

    private RejectTenantAccessRequestCommandHandler Reject() => new(_harness.Decider(), _harness.Outcome());
}
