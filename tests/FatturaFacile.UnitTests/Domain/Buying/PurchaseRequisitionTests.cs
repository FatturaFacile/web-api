// <copyright file="PurchaseRequisitionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Domain.Buying;

public sealed class PurchaseRequisitionTests
{
    private static readonly DateTime Moment = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsAsAnUnlockedDraft()
    {
        var requester = Guid.NewGuid();

        var requisition = new PurchaseRequisition("PR-1", requester);

        Assert.Equal(("PR-1", requester, RequisitionStatuses.Draft, false), (requisition.RequisitionNumber, requisition.RequesterUserId, requisition.Status, requisition.IsLocked));
        Assert.Equal(("normal", "EUR", 0m), (requisition.Urgency, requisition.Currency, requisition.TotalEstimatedAmount));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.AssignTenant(tenant);

        Assert.Equal(tenant, requisition.TenantId);
    }

    [Fact]
    public void Revise_WritesTheHeaderAndUppercasesTheCurrency()
    {
        var (department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.Revise(new RequisitionHeader("  Laptops ", department, costCenter, project, "high", new DateOnly(2027, 1, 31), "Needed", "chf", "Careful"));

        Assert.Equal(("Laptops", "high", "CHF", "Needed", "Careful"), (requisition.Title, requisition.Urgency, requisition.Currency, requisition.EconomicJustification, requisition.Notes));
        Assert.Equal((department, costCenter, project, new DateOnly(2027, 1, 31)), (requisition.DepartmentId, requisition.CostCenterId, requisition.ProjectId, requisition.RequestedDeliveryDate));
    }

    [Fact]
    public void Revise_ABlankTitleFallsBackToTheJustificationThenToTheNumber()
    {
        var withJustification = new PurchaseRequisition("PR-1", Guid.NewGuid());
        var without = new PurchaseRequisition("PR-2", Guid.NewGuid());
        var longText = new string('x', 200);

        withJustification.Revise(new RequisitionHeader(" ", null, null, null, "normal", null, longText, "EUR", null));
        without.Revise(new RequisitionHeader(null, null, null, null, "normal", null, null, "EUR", null));

        Assert.Equal(120, withJustification.Title.Length);
        Assert.Equal("PR-2", without.Title);
    }

    [Theory]
    [InlineData(RequisitionStatuses.BudgetExceededBlocked)]
    [InlineData(RequisitionStatuses.Rejected)]
    public void Revise_ReopensABlockedOrRejectedRequisitionAsDraft(string status)
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());
        requisition.RecordBudgetCheck("{}");
        requisition.AcknowledgeBudgetWarning();
        requisition.Reject(Moment, "no");
        if (string.Equals(status, RequisitionStatuses.BudgetExceededBlocked, StringComparison.Ordinal))
        {
            requisition.BlockForBudget();
        }

        requisition.Revise(new RequisitionHeader("Title", null, null, null, "normal", null, null, "EUR", null));

        Assert.Equal((RequisitionStatuses.Draft, null, false), (requisition.Status, requisition.BudgetCheckSnapshot, requisition.BudgetWarningAcknowledged));
    }

    [Fact]
    public void Revise_KeepsTheStatusOfAnApprovedRequisition()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());
        requisition.Approve(Moment);

        requisition.Revise(new RequisitionHeader("Title", null, null, null, "normal", null, null, "EUR", null));

        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
    }

    [Fact]
    public void Revise_NullHeader_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new PurchaseRequisition("PR-1", Guid.NewGuid()).Revise(null!));

    [Fact]
    public void SetTotal_RecordBudgetCheck_AndAcknowledge_StoreTheirValues()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.SetTotal(125.5m);
        requisition.RecordBudgetCheck(/*lang=json,strict*/ "{\"a\":1}");
        requisition.AcknowledgeBudgetWarning();

        Assert.Equal((125.5m, /*lang=json,strict*/ "{\"a\":1}", true), (requisition.TotalEstimatedAmount, requisition.BudgetCheckSnapshot, requisition.BudgetWarningAcknowledged));
    }

    [Fact]
    public void BlockForBudget_StopsTheSubmission()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.BlockForBudget();

        Assert.Equal((RequisitionStatuses.BudgetExceededBlocked, false), (requisition.Status, requisition.IsLocked));
    }

    [Fact]
    public void AutoApprove_ApprovesWithoutAnApprover()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.AutoApprove(Moment);

        Assert.Equal((RequisitionStatuses.Approved, Moment, Moment, null, false), (requisition.Status, requisition.SubmittedAt, requisition.ApprovedAt, requisition.CurrentApprovalLevel, requisition.IsLocked));
    }

    [Fact]
    public void ApprovalFlow_StartsAdvancesAndApproves()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.StartApproval("[]", 1, Moment);
        var started = (requisition.Status, requisition.CurrentApprovalLevel, requisition.IsLocked, requisition.ApprovalChain);
        requisition.AdvanceTo(2);
        var advanced = requisition.CurrentApprovalLevel;
        requisition.Approve(Moment.AddHours(1));

        Assert.Equal((RequisitionStatuses.PendingApproval, 1, true, "[]"), started);
        Assert.Equal(2, advanced);
        Assert.Equal((RequisitionStatuses.Approved, Moment.AddHours(1), null, false), (requisition.Status, requisition.ApprovedAt, requisition.CurrentApprovalLevel, requisition.IsLocked));
    }

    [Fact]
    public void Reject_RecordsTheReasonAndUnlocks()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());
        requisition.StartApproval("[]", 1, Moment);

        requisition.Reject(Moment, "Too expensive");

        Assert.Equal((RequisitionStatuses.Rejected, Moment, "Too expensive", null, false), (requisition.Status, requisition.RejectedAt, requisition.RejectionReason, requisition.CurrentApprovalLevel, requisition.IsLocked));
    }

    [Fact]
    public void Cancel_RecordsTheInstantAndUnlocks()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());
        requisition.StartApproval("[]", 1, Moment);

        requisition.Cancel(Moment);

        Assert.Equal((RequisitionStatuses.Cancelled, Moment, false), (requisition.Status, requisition.CancelledAt, requisition.IsLocked));
    }

    [Fact]
    public void SetFlowStatus_StoresTheConversionInstantOnlyWhenConverted()
    {
        var requisition = new PurchaseRequisition("PR-1", Guid.NewGuid());

        requisition.SetFlowStatus(RequisitionStatuses.PartiallyConverted, Moment, locked: true);
        var partial = (requisition.Status, requisition.IsLocked, requisition.ConvertedAt);
        requisition.SetFlowStatus(RequisitionStatuses.Converted, Moment, locked: true);

        Assert.Equal((RequisitionStatuses.PartiallyConverted, true, null), partial);
        Assert.Equal((RequisitionStatuses.Converted, Moment), (requisition.Status, requisition.ConvertedAt));
    }
}
