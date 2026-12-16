// <copyright file="CreditMonitoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Dashboard;
using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.CreditManagement.LimitRequests;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CreditManagement;

/// <summary>The ageing buckets, the limit request rules, the approval permission and the forms of the credit monitoring.</summary>
public sealed class CreditMonitoringTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid User = Guid.NewGuid();

    [Theory]
    [InlineData(-5, "current")]
    [InlineData(0, "current")]
    [InlineData(1, "d1_30")]
    [InlineData(30, "d1_30")]
    [InlineData(31, "d31_60")]
    [InlineData(60, "d31_60")]
    [InlineData(61, "d61_90")]
    [InlineData(90, "d61_90")]
    [InlineData(91, "d90_plus")]
    [InlineData(400, "d90_plus")]
    public void Buckets_SplitTheDaysPastDue(int days, string expected) => Assert.Equal(expected, CreditAgingBuckets.KeyFor(days));

    [Fact]
    public void Buckets_ListTheFiveKeysYoungestFirst() =>
        Assert.Equal(["current", "d1_30", "d31_60", "d61_90", "d90_plus"], CreditAgingBuckets.Keys);

    [Fact]
    public void DaysOverdue_IsNeverNegative()
    {
        var today = new DateOnly(2026, 6, 30);

        Assert.Equal(10, CreditAgingBuckets.DaysOverdue(new DateOnly(2026, 6, 20), today));
        Assert.Equal(0, CreditAgingBuckets.DaysOverdue(today, today));
        Assert.Equal(0, CreditAgingBuckets.DaysOverdue(new DateOnly(2026, 7, 15), today));
    }

    [Fact]
    public void MappingProfile_MapsALimitRequest()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var request = new CreditLimitRequest { CustomerId = Guid.NewGuid(), RequestedLimit = 500m, ProposedLimit = 400m, ValidUntil = new DateOnly(2027, 1, 1), Status = CreditLimitRequestStatuses.Approved };

        var dto = mapper.Map<LimitRequestDto>(request);

        Assert.Equal((request.CustomerId, 500m, 400m, "approved", new DateOnly(2027, 1, 1)), (dto.CustomerId, dto.RequestedLimit, dto.ProposedLimit, dto.Status, dto.ValidUntil));
        Assert.Null(dto.CustomerName);
    }

    [Fact]
    public void LimitRequest_StartsPending()
    {
        var request = new CreditLimitRequest();
        var tenant = Guid.NewGuid();
        request.AssignTenant(tenant);

        Assert.Equal((CreditLimitRequestStatuses.Pending, "EUR", tenant), (request.Status, request.Currency, request.TenantId));
        Assert.Equal(["pending", "approved", "rejected", "cancelled"], CreditLimitRequestStatuses.All);
    }

    [Fact]
    public void Rules_RefuseARequestThatIsNotPending()
    {
        var decided = new CreditLimitRequest { Status = CreditLimitRequestStatuses.Rejected };

        Assert.Equal("credit_management_limit_not_pending", Assert.Throws<FieldRuleViolationException>(() => LimitRequestRules.EnsurePending(decided)).Code);
        Assert.Equal("credit_management_limit_not_pending", Assert.Throws<FieldRuleViolationException>(() => LimitRequestRules.EnsureDecidable(decided, Guid.NewGuid())).Code);
        Assert.Throws<ArgumentNullException>(() => LimitRequestRules.EnsurePending(null!));
    }

    [Fact]
    public void Rules_RefuseTheRequesterAsDecider()
    {
        var author = Guid.NewGuid();
        var request = new CreditLimitRequest { RequestedBy = author };
        var anonymous = new CreditLimitRequest();

        Assert.Equal("credit_management_limit_same_user", Assert.Throws<FieldRuleViolationException>(() => LimitRequestRules.EnsureDecidable(request, author)).Code);
        LimitRequestRules.EnsureDecidable(request, Guid.NewGuid());
        LimitRequestRules.EnsureDecidable(request, userId: null);
        LimitRequestRules.EnsureDecidable(anonymous, Guid.NewGuid());
    }

    [Fact]
    public void LimitErrors_CarryTheirCodesAndValues()
    {
        var note = CreditManagementErrors.LimitNoteRequired("3600.00");

        Assert.Equal("credit_management_limit_note_required", note.Code);
        Assert.Equal("3600.00", note.Parameters["proposed"]);
        Assert.Equal(
            [
                "credit_management_limit_pending_exists",
                "credit_management_limit_amount_missing",
                "credit_management_limit_not_pending",
                "credit_management_limit_same_user",
                "credit_management_limit_valid_until_past",
            ],
            new[]
            {
                CreditManagementErrors.LimitRequestPending(),
                CreditManagementErrors.LimitAmountMissing(),
                CreditManagementErrors.LimitNotPending(),
                CreditManagementErrors.LimitSameUser(),
                CreditManagementErrors.LimitValidUntilPast(),
            }.Select(e => e.Code));
        Assert.Equal("credit_management_limit_request_not_found", CreditManagementErrors.LimitRequestNotFound().Code);
        Assert.Equal("credit_management_customer_not_found", CreditManagementErrors.CustomerNotFound().Code);
    }

    [Fact]
    public void RequestForm_IsChecked()
    {
        var validator = new CreateLimitRequestCommandValidator();

        var empty = validator.Validate(new CreateLimitRequestCommand());
        var invalid = validator.Validate(new CreateLimitRequestCommand
        {
            CustomerId = new Optional<Guid?>(Guid.NewGuid()),
            RequestedLimit = new Optional<decimal?>(-1m),
            Currency = new Optional<string?>("EU"),
            Reason = new Optional<string?>(new string('r', 2001)),
        });
        var tooLong = validator.Validate(new CreateLimitRequestCommand { CustomerId = new Optional<Guid?>(Guid.NewGuid()), Currency = new Optional<string?>("EURO") });
        var valid = validator.Validate(new CreateLimitRequestCommand { CustomerId = new Optional<Guid?>(Guid.NewGuid()), RequestedLimit = new Optional<decimal?>(1000m), Currency = new Optional<string?>("CHF") });

        Assert.Equal("customer_id", Assert.Single(empty.Errors).PropertyName);
        Assert.Equal(["requested_limit", "currency", "reason"], invalid.Errors.Select(e => e.PropertyName));
        Assert.Equal("currency", Assert.Single(tooLong.Errors).PropertyName);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void ApprovalForm_IsChecked()
    {
        var validator = new ApproveLimitRequestCommandValidator();

        var invalid = validator.Validate(new ApproveLimitRequestCommand
        {
            ApprovedLimit = new Optional<decimal?>(CreateLimitRequestCommandValidator.MaxLimit + 1m),
            DecisionNote = new Optional<string?>(new string('n', 2001)),
        });

        Assert.Equal(["approved_limit", "decision_note"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new ApproveLimitRequestCommand()).IsValid);
    }

    [Fact]
    public void RejectionForm_NeedsANote()
    {
        var validator = new RejectLimitRequestCommandValidator();

        var empty = validator.Validate(new RejectLimitRequestCommand());
        var overlong = validator.Validate(new RejectLimitRequestCommand { DecisionNote = new Optional<string?>(new string('n', 2001)) });

        Assert.Equal("decision_note", Assert.Single(empty.Errors).PropertyName);
        Assert.Equal("decision_note", Assert.Single(overlong.Errors).PropertyName);
        Assert.True(validator.Validate(new RejectLimitRequestCommand { DecisionNote = new Optional<string?>("No") }).IsValid);
    }

    [Fact]
    public void ListFilters_AreChecked()
    {
        var validator = new ListLimitRequestsQueryValidator();
        var grid = new GridRequest();

        var invalid = validator.Validate(new ListLimitRequestsQuery(grid, "nope", "done"));

        Assert.Equal(["customer_id", "status"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(new ListLimitRequestsQuery(grid, Guid.NewGuid().ToString(), "pending")).IsValid);
        Assert.True(validator.Validate(new ListLimitRequestsQuery(grid, null, null)).IsValid);
        Assert.True(validator.Validate(new ListLimitRequestsQuery(grid, string.Empty, string.Empty)).IsValid);
    }

    [Fact]
    public void CustomerFilters_MustBeIdentifiers()
    {
        var aging = new GetAgingQueryValidator();
        var worklist = new GetWorklistQueryValidator();

        Assert.Equal("customer_id", Assert.Single(aging.Validate(new GetAgingQuery("nope")).Errors).PropertyName);
        Assert.True(aging.Validate(new GetAgingQuery(Guid.NewGuid().ToString())).IsValid);
        Assert.True(aging.Validate(new GetAgingQuery(null)).IsValid);
        Assert.Equal("collector_id", Assert.Single(worklist.Validate(new GetWorklistQuery(false, "nope", false)).Errors).PropertyName);
        Assert.True(worklist.Validate(new GetWorklistQuery(true, null, true)).IsValid);
    }

    [Fact]
    public async Task EmptyCollection_HoldsNothing()
    {
        var activity = new EmptyCreditCollectionActivity();

        var snapshot = await activity.SnapshotAsync(new DateOnly(2026, 6, 30), CancellationToken.None);
        var worklist = await activity.WorklistAsync(new DateOnly(2026, 6, 30), Guid.NewGuid(), dueOnly: true, CancellationToken.None);

        Assert.Equal((0, 0m), (snapshot.Cases.OpenCount, snapshot.Cases.OutstandingAmount));
        Assert.Equal(7, snapshot.Cases.ByStatus.Count);
        Assert.All(snapshot.Cases.ByStatus.Values, count => Assert.Equal(0, count));
        Assert.Equal((0, 0), (snapshot.Promises.PendingCount, snapshot.Disputes.OpenCount));
        Assert.Equal(0, snapshot.Insurance.ActivePolicies);
        Assert.Empty(worklist);
    }

    [Fact]
    public void Registration_AddsTheMonitoringServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddCreditMonitoring();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(ICreditCollectionActivity) && d.ImplementationType == typeof(EmptyCreditCollectionActivity));
        Assert.Contains(services, d => d.ServiceType == typeof(CreditExposureReader));
        Assert.Throws<ArgumentNullException>(() => CreditMonitoringRegistration.AddCreditMonitoring(null!));
    }

    [Fact]
    public async Task Approval_IsGrantedToOwnersAdminsAndGrantedMembers()
    {
        Assert.True(await AccessFor(TenantRoles.Owner).IsApproverAsync(CancellationToken.None));
        Assert.True(await AccessFor(TenantRoles.Admin).IsApproverAsync(CancellationToken.None));
        Assert.True(await AccessFor(TenantRoles.Member, "credit-management.approve").IsApproverAsync(CancellationToken.None));
        Assert.True(await AccessFor(TenantRoles.Member, "credit-management.*").IsApproverAsync(CancellationToken.None));
        Assert.True(await AccessFor(TenantRoles.Member, "*").IsApproverAsync(CancellationToken.None));
        Assert.False(await AccessFor(TenantRoles.Accountant, "credit-management.read").IsApproverAsync(CancellationToken.None));
        Assert.False(await AccessFor(TenantRoles.Member).IsApproverAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Approval_IsRefusedToSuspendedMembersAndStrangers()
    {
        var suspended = new TenantMembership(Tenant, User, TenantRoles.Owner);
        suspended.Suspend(DateTime.UtcNow);

        var owner = new TenantMembership(Tenant, User, TenantRoles.Owner);

        Assert.False(await Build(suspended, hasUser: true, hasTenant: true).IsApproverAsync(CancellationToken.None));
        Assert.False(await Build(owner, hasUser: false, hasTenant: true).IsApproverAsync(CancellationToken.None));
        Assert.False(await Build(owner, hasUser: true, hasTenant: false).IsApproverAsync(CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => AccessFor(TenantRoles.Member).EnsureApproverAsync(CancellationToken.None));
        await AccessFor(TenantRoles.Admin).EnsureApproverAsync(CancellationToken.None);
    }

    private static CreditApprovalAccess AccessFor(string role, params string[] permissions)
    {
        var membership = new TenantMembership(Tenant, User, role);
        membership.ReplacePermissions(permissions);
        return Build(membership, hasUser: true, hasTenant: true);
    }

    private static CreditApprovalAccess Build(TenantMembership membership, bool hasUser, bool hasTenant)
    {
        var repository = new Mock<IRepository<TenantMembership>>();
        _ = repository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<TenantMembership, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([membership]);
        var current = new Mock<ICurrentUserService>();
        _ = current.SetupGet(c => c.UserId).Returns(hasUser ? User : null);
        var tenants = new Mock<ITenantProvider>();
        _ = tenants.SetupGet(t => t.TenantId).Returns(hasTenant ? Tenant : null);
        return new CreditApprovalAccess(repository.Object, current.Object, tenants.Object);
    }
}
