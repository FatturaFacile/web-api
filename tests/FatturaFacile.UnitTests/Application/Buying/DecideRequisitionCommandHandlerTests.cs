// <copyright file="DecideRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class DecideRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Approve_TheLastTierApprovesTheRequisition()
    {
        var requisition = Pending(unitPrice: 10m);
        var approver = _harness.ActAs(TenantRoles.Admin);

        var dto = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true, "Fine", Channel: "mobile", IpAddress: "10.0.0.1", UserAgent: "Agent/1"));

        Assert.Equal((RequisitionStatuses.Approved, null, false, _harness.Now), (dto.Status, dto.CurrentApprovalLevel, dto.IsLocked, dto.ApprovedAt));
        var log = Assert.Single(dto.ApprovalLogs!);
        Assert.Equal((RequisitionApprovalLog.Approved, 1, approver, "Fine", "mobile", "10.0.0.1", "Agent/1"), (log.Action, log.ApprovalStepLevel, log.ApproverUserId, log.Comment, log.Channel, log.IpAddress, log.UserAgent));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Approve_AnEarlierTierAdvancesToTheNextAndEveryApproverDecidesOnce()
    {
        var requisition = Pending(quantity: 1m, unitPrice: 20000m);
        var first = _harness.ActAs(TenantRoles.Owner);
        var afterFirst = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true));
        var again = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));
        _ = _harness.ActAs(TenantRoles.Owner);
        var afterSecond = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true));
        _ = _harness.ActAs(TenantRoles.Owner);
        var afterThird = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true));

        Assert.Equal((RequisitionStatuses.PendingApproval, 2), (afterFirst.Status, afterFirst.CurrentApprovalLevel));
        Assert.NotNull(again);
        Assert.Equal((RequisitionStatuses.PendingApproval, 3), (afterSecond.Status, afterSecond.CurrentApprovalLevel));
        Assert.Equal(RequisitionStatuses.Approved, afterThird.Status);
        Assert.Equal(3, afterThird.ApprovalLogs!.Count(l => string.Equals(l.Action, RequisitionApprovalLog.Approved, StringComparison.Ordinal)));
        Assert.Contains(afterThird.ApprovalLogs!, l => l.ApproverUserId == first);
    }

    [Fact]
    public async Task Reject_RejectsTheRequisitionWithTheReason()
    {
        var requisition = Pending(unitPrice: 10m);
        _ = _harness.ActAs(TenantRoles.Admin);

        var dto = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: false, "Too expensive"));

        Assert.Equal((RequisitionStatuses.Rejected, "Too expensive", _harness.Now, null, false), (dto.Status, dto.RejectionReason, dto.RejectedAt, dto.CurrentApprovalLevel, dto.IsLocked));
        Assert.Equal(RequisitionApprovalLog.Rejected, Assert.Single(dto.ApprovalLogs!).Action);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Decide_TheRequesterCannotDecideTheirOwnRequisition(bool approve)
    {
        var maker = _harness.ActAs(TenantRoles.Owner);
        var requisition = Pending(requester: maker);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, approve, "No")));

        Assert.NotNull(error);
        Assert.Equal(RequisitionStatuses.PendingApproval, requisition.Status);
    }

    [Fact]
    public async Task Decide_TheCreatorCannotDecideEither()
    {
        var requisition = Pending();
        var creator = _harness.ActAs(TenantRoles.Owner);
        requisition.StampCreated(_harness.Now, creator);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));
    }

    [Theory]
    [InlineData(TenantRoles.Member)]
    [InlineData(TenantRoles.Accountant)]
    public async Task Decide_ARoleThatDoesNotHoldTheTierIsForbidden(string role)
    {
        var requisition = Pending();
        _ = _harness.ActAs(role);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));
    }

    [Fact]
    public async Task Decide_ACallerWithoutAMembershipIsForbidden()
    {
        var requisition = Pending();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));
    }

    [Fact]
    public async Task Decide_AUserTierCanOnlyBeDecidedByThatUser()
    {
        var approver = Guid.NewGuid();
        var requisition = Pending(tiers: [new ApprovalTier(1, ApproverTypes.User, approver.ToString(), "Named", ThresholdMin: null)]);
        _ = _harness.ActAs(TenantRoles.Owner);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));
        _ = _harness.AddMemberWithRole(approver, TenantRoles.Member);
        _harness.ActingUser = approver;

        var dto = await _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true));

        Assert.Equal(RequisitionStatuses.Approved, dto.Status);
    }

    [Theory]
    [InlineData(RequisitionStatuses.Draft)]
    [InlineData(RequisitionStatuses.Approved)]
    [InlineData(RequisitionStatuses.Rejected)]
    public async Task Decide_ARequisitionThatIsNotPendingIsRefused(string status)
    {
        var requisition = _harness.AddRequisition(status: status);
        _ = _harness.ActAs(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));

        Assert.Equal(DecideRequisitionCommandHandler.NotPendingCode, error.Code);
    }

    [Fact]
    public async Task Decide_APendingRequisitionWithoutAnActiveStepIsRefused()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.PendingApproval);
        _ = _harness.ActAs(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new DecideRequisitionCommand(requisition.Id, Approve: true)));

        Assert.Equal(DecideRequisitionCommandHandler.NotPendingCode, error.Code);
    }

    [Fact]
    public async Task Decide_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DecideRequisitionCommand(Guid.NewGuid(), Approve: true)));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<DecideRequisitionCommand, RequisitionDto>().Handle(null!, CancellationToken.None));

    private PurchaseRequisition Pending(Guid? requester = null, decimal quantity = 1m, decimal unitPrice = 10m, IReadOnlyList<ApprovalTier>? tiers = null)
    {
        var requisition = _harness.AddRequisition(requester);
        _ = _harness.AddRequisitionLine(requisition, "Chairs", quantity, unitPrice);
        _harness.StartApproval(requisition, tiers);
        return requisition;
    }
}
