// <copyright file="SubmitRequisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class SubmitRequisitionCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Submit_StartsTheDefaultChainAndLocksTheRequisition()
    {
        var requisition = Draft(unitPrice: 50m);

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id, IpAddress: "10.0.0.1", UserAgent: "Agent/1"));

        var dto = result.Requisition;
        Assert.False(result.BudgetBlocked);
        Assert.Equal((RequisitionStatuses.PendingApproval, 1, true, _harness.Now), (dto.Status, dto.CurrentApprovalLevel, dto.IsLocked, dto.SubmittedAt));
        Assert.Single(RequisitionApprovalChain.Read(requisition.ApprovalChain));
        Assert.NotNull(dto.BudgetCheckSnapshot);
        Assert.Equal([RequisitionApprovalLog.BudgetChecked, RequisitionApprovalLog.Submitted], dto.ApprovalLogs!.Select(l => l.Action).Order(StringComparer.Ordinal));
        Assert.All(dto.ApprovalLogs!, log => Assert.Equal(("web", _harness.ActingUser, "10.0.0.1", "Agent/1"), (log.Channel, log.ApproverUserId, log.IpAddress, log.UserAgent)));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Submit_AMobileSubmissionIsLoggedWithItsChannel()
    {
        var requisition = Draft();

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id, Channel: "mobile"));

        Assert.All(result.Requisition.ApprovalLogs!, log => Assert.Equal("mobile", log.Channel));
    }

    [Fact]
    public async Task Submit_TheTiersOfTheMatrixBecomeTheChain()
    {
        _ = _harness.AddMatrix("Requisitions", ApprovalMatrixTargets.PurchaseRequisition, levels: [1, 2]);
        var requisition = Draft(quantity: 10m, unitPrice: 50m);

        _ = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        Assert.Equal([1, 2], RequisitionApprovalChain.Read(requisition.ApprovalChain).Select(t => t.Level));
        Assert.Equal("admin", RequisitionApprovalChain.Read(requisition.ApprovalChain)[0].ApproverValue);
    }

    [Fact]
    public async Task Submit_WhenNoTierIsNeededTheRequisitionIsApprovedAtOnce()
    {
        _ = _harness.AddMatrix("Requisitions", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        var requisition = Draft(quantity: 1m, unitPrice: 10m);

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        var dto = result.Requisition;
        Assert.Equal((RequisitionStatuses.Approved, null, false, _harness.Now), (dto.Status, dto.CurrentApprovalLevel, dto.IsLocked, dto.ApprovedAt));
        Assert.Equal([RequisitionApprovalLog.Approved, RequisitionApprovalLog.BudgetChecked, RequisitionApprovalLog.Submitted], dto.ApprovalLogs!.Select(l => l.Action).Order(StringComparer.Ordinal));
        Assert.Contains("Auto-approved", dto.ApprovalLogs!.Single(l => string.Equals(l.Action, RequisitionApprovalLog.Approved, StringComparison.Ordinal)).Comment, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Submit_AHardBudgetBlockStopsTheSubmission()
    {
        SetBudget(overBudget: true, RequisitionBudgetCheck.HardBlock);
        var requisition = Draft();

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        var dto = result.Requisition;
        Assert.True(result.BudgetBlocked);
        Assert.Equal((RequisitionStatuses.BudgetExceededBlocked, false, null), (dto.Status, dto.IsLocked, dto.SubmittedAt));
        var log = Assert.Single(dto.ApprovalLogs!);
        Assert.Equal((RequisitionApprovalLog.BudgetChecked, "Budget exceeded."), (log.Action, log.Comment));
        Assert.Null(requisition.ApprovalChain);
    }

    [Fact]
    public async Task Submit_ABudgetWarningIsAcknowledgedAndTheSubmissionContinues()
    {
        SetBudget(overBudget: true, RequisitionBudgetCheck.Warning);
        var requisition = Draft();

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        Assert.False(result.BudgetBlocked);
        Assert.Equal((RequisitionStatuses.PendingApproval, true), (result.Requisition.Status, result.Requisition.BudgetWarningAcknowledged));
    }

    [Fact]
    public async Task Submit_TheFlagAcknowledgesTheWarningEvenWithinTheBudget()
    {
        var requisition = Draft();

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id, AcknowledgeBudgetWarning: true));

        Assert.True(result.Requisition.BudgetWarningAcknowledged);
    }

    [Fact]
    public async Task Submit_AsksTheBudgetPerCostCenterOfTheYearOfTheDeliveryDate()
    {
        var (headerCenter, lineCenter) = (Guid.NewGuid(), Guid.NewGuid());
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser, costCenter: headerCenter, configure: r => r.Revise(new RequisitionHeader("Office", null, headerCenter, null, "normal", new DateOnly(2027, 2, 1), null, "CHF", null)));
        _ = _harness.AddRequisitionLine(requisition, "A", 1m, 10m);
        _ = _harness.AddRequisitionLine(requisition, "B", 2m, 10m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", 10m, 20m, lineCenter, null)));

        _ = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        _harness.Budget.Verify(b => b.CheckAsync(It.Is<IReadOnlyDictionary<string, decimal>>(d => d.Count == 2 && d[headerCenter.ToString()] == 10m && d[lineCenter.ToString()] == 20m), "CHF", 2027, requisition.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Submit_AmountsWithoutACostCenterAreGroupedAsUnassigned_AndTheYearFallsBackToToday()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser, configure: r => r.Revise(new RequisitionHeader("Office", null, null, null, "normal", null, null, "EUR", null)));
        _ = _harness.AddRequisitionLine(requisition, "A", 1m, 10m);

        _ = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        _harness.Budget.Verify(b => b.CheckAsync(It.Is<IReadOnlyDictionary<string, decimal>>(d => d.Count == 1 && d["__UNASSIGNED__"] == 10m), "EUR", 2026, requisition.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Submit_ARequisitionWithoutLinesIsAValidationError()
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);

        var error = await Assert.ThrowsAsync<ValidationException>(() => _harness.Send(new SubmitRequisitionCommand(requisition.Id)));

        Assert.Equal("lines", Assert.Single(error.Errors).PropertyName);
    }

    [Theory]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Approved)]
    [InlineData(RequisitionStatuses.Rejected)]
    [InlineData(RequisitionStatuses.Cancelled)]
    public async Task Submit_AStatusThatIsNotSubmittableIsRefused(string status)
    {
        var requisition = Draft();
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.Status), status);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new SubmitRequisitionCommand(requisition.Id)));

        Assert.Equal(SubmitRequisitionCommandHandler.NotSubmittableCode, error.Code);
    }

    [Fact]
    public async Task Submit_ARejectedRequisitionCanBeResubmittedOnTheLegacyRoutes()
    {
        var requisition = Draft();
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.Status), RequisitionStatuses.Rejected);

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id, Legacy: true));

        Assert.Equal(RequisitionStatuses.PendingApproval, result.Requisition.Status);
    }

    [Fact]
    public async Task Submit_ALockedRequisitionIsRefusedOnTheLegacyRoutes()
    {
        var requisition = Draft();
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.IsLocked), true);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new SubmitRequisitionCommand(requisition.Id, Legacy: true)));

        Assert.Equal(SubmitRequisitionCommandHandler.NotSubmittableCode, error.Code);
    }

    [Fact]
    public async Task Submit_AnotherMemberIsForbiddenButAManagerMaySubmit()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition);
        _ = _harness.ActAs(TenantRoles.Member);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new SubmitRequisitionCommand(requisition.Id)));
        _ = _harness.ActAs(TenantRoles.Admin);

        var result = await _harness.Send(new SubmitRequisitionCommand(requisition.Id));

        Assert.Equal(RequisitionStatuses.PendingApproval, result.Requisition.Status);
    }

    [Fact]
    public async Task Submit_AnUnknownRequisitionIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SubmitRequisitionCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<SubmitRequisitionCommand, SubmitRequisitionResult>().Handle(null!, CancellationToken.None));

    private PurchaseRequisition Draft(decimal quantity = 2m, decimal unitPrice = 5m)
    {
        var requisition = _harness.AddRequisition(requester: _harness.ActingUser);
        _ = _harness.AddRequisitionLine(requisition, "Chairs", quantity, unitPrice);
        return requisition;
    }

    private void SetBudget(bool overBudget, string policy) =>
        _harness.Budget
            .Setup(b => b.CheckAsync(It.IsAny<IReadOnlyDictionary<string, decimal>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RequisitionBudgetCheck("EUR", 2026, policy, 10m, 0m, 0m, 10m, 20m, -10m, overBudget, 10m, HasConfiguredBudget: true, _harness.Now));
}
