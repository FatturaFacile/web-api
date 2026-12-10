// <copyright file="InventoryCountWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class InventoryCountWorkflowTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Session_AcceptsCountsOnlyWhileInProgressAndUnlocked()
    {
        var session = OpenSession();

        Assert.True(session.AcceptsCounts());
        Assert.True(session.IsOpen());

        session.Lock(locked: true);

        Assert.False(session.AcceptsCounts());
        Assert.True(session.IsOpen());

        session.Lock(locked: false);
        session.Cancel(Now);

        Assert.False(session.AcceptsCounts());
        Assert.False(session.IsOpen());
        Assert.Equal((InventoryCountSession.Cancelled, Now), (session.Status, session.CompletedAt));
    }

    [Fact]
    public void Session_AssignsAndFreezes()
    {
        var session = OpenSession();
        var counter = Guid.NewGuid();

        session.Assign(counter);
        session.FreezeNow(Now);

        Assert.Equal(counter, session.AssignedTo);
        Assert.True(session.FreezesStock);
        Assert.Equal(Now, session.FrozenAt);

        session.Assign(null);
        session.Unfreeze();

        Assert.Null(session.AssignedTo);
        Assert.False(session.FreezesStock);
    }

    [Fact]
    public void Session_SubmitsDifferences_WaitingForApprovalOrReconciled()
    {
        var waiting = OpenSession();
        var adjustment = Guid.NewGuid();
        var approver = Guid.NewGuid();

        waiting.SubmitDifferences(adjustment, InventoryCountPolicy.ModeMultiLevel, 2, pending: true, approvedBy: null, Now);

        Assert.Equal(InventoryCountSession.PendingApproval, waiting.Status);
        Assert.Equal((adjustment, 2, InventoryCountPolicy.ModeMultiLevel), (waiting.InventoryAdjustmentId, waiting.ApprovalLevelRequired, waiting.ApprovalMode));
        Assert.Null(waiting.ApprovedAt);

        waiting.Reconcile(approver, Now.AddHours(1));

        Assert.Equal(InventoryCountSession.Reconciled, waiting.Status);
        Assert.Equal((approver, Now.AddHours(1)), (waiting.ApprovedBy, waiting.ApprovedAt));

        var immediate = OpenSession();
        immediate.SubmitDifferences(adjustment, InventoryCountPolicy.ModeWorkflow, 0, pending: false, approver, Now);

        Assert.Equal(InventoryCountSession.Reconciled, immediate.Status);
        Assert.Equal(Now, immediate.ApprovedAt);
        Assert.Throws<ArgumentException>(() => immediate.SubmitDifferences(adjustment, " ", 0, pending: false, approver, Now));
    }

    [Fact]
    public void Session_ReturnsToCounting_AfterARejection()
    {
        var session = OpenSession();
        session.SubmitDifferences(Guid.NewGuid(), InventoryCountPolicy.ModeMultiLevel, 1, pending: true, approvedBy: null, Now);
        session.Lock(locked: true);

        session.ReturnToCounting();

        Assert.Equal(InventoryCountSession.InProgress, session.Status);
        Assert.False(session.IsLocked);
        Assert.Null(session.InventoryAdjustmentId);
        Assert.Null(session.CompletedAt);
        Assert.Equal(0, session.ApprovalLevelRequired);
    }

    [Fact]
    public void Line_RecountResetsTheCount_ButKeepsTheFirstOne()
    {
        var line = new InventoryCountLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), lotId: null, systemQuantity: 10m, unitCost: 2m);
        line.RecordCount(8m, 20m, Guid.NewGuid(), Now, "first");

        line.RequestRecount("supervisor", Now);
        line.RecordCount(9m, 10m, Guid.NewGuid(), Now, notes: null);
        line.RequestRecount("variance", Now);

        Assert.Equal(8m, line.FirstCountedQuantity);
        Assert.Equal(2, line.RecountCount);
        Assert.Null(line.CountedQuantity);
        Assert.Null(line.VariancePercentage);
    }

    [Fact]
    public void Entry_IsStampedWithWhoCountedAndWhere()
    {
        var entry = new InventoryCountEntry(Guid.NewGuid(), Guid.NewGuid(), round: 1, countedQuantity: 4m);
        var counter = Guid.NewGuid();
        var client = Guid.NewGuid();

        entry.Stamp(counter, Now, client, "scanner-1", "note");
        entry.AssignTenant(Guid.NewGuid());

        Assert.Equal((1, 4m, counter, Now), (entry.Round, entry.CountedQuantity, entry.CountedBy, entry.CountedAt));
        Assert.Equal((client, "scanner-1", "note"), (entry.ClientEntryId, entry.DeviceId, entry.Notes));
        Assert.NotNull(entry.TenantId);
    }

    [Fact]
    public void Approval_IsDecidedOnce()
    {
        var approval = new InventoryCountApproval(Guid.NewGuid(), Guid.NewGuid(), 2, InventoryCountApproval.FinanceRole);
        var user = Guid.NewGuid();

        Assert.Equal(InventoryCountApproval.Pending, approval.Status);

        approval.Approve(user, Now, "ok");

        Assert.Equal((InventoryCountApproval.Approved, user, Now, "ok"), (approval.Status, approval.DecidedBy, approval.DecidedAt, approval.Notes));

        approval.Reject(user, Now, "no");

        Assert.Equal((InventoryCountApproval.Rejected, "no"), (approval.Status, approval.Notes));

        approval.Cancel();
        approval.AssignTenant(Guid.NewGuid());

        Assert.Equal(InventoryCountApproval.Cancelled, approval.Status);
        Assert.Equal((2, InventoryCountApproval.FinanceRole), (approval.Level, approval.RequiredRole));
    }

    [Fact]
    public void Adjustment_KeepsWhatTheApproverSent()
    {
        var adjustment = new InventoryAdjustment(Guid.NewGuid(), "ADJ-1", "found_stock", Guid.NewGuid());
        var delegateTo = Guid.NewGuid();

        adjustment.RecordDecision("Recounted twice", "See sheet 4", delegateTo);

        Assert.Equal(("Recounted twice", "See sheet 4", delegateTo), (adjustment.DecisionReason, adjustment.DecisionNotes, adjustment.DelegatedToUserId));
    }

    [Fact]
    public void Plan_IsConfiguredAndRecordsItsRuns()
    {
        var plan = new CycleCountPlan(Guid.NewGuid(), "Class A", 30);
        var zone = Guid.NewGuid();

        plan.Configure(zone, "A", freezesStock: true, isActive: false, new DateOnly(2026, 12, 2));
        plan.RecordRun(Now, new DateOnly(2027, 1, 1));
        plan.AssignTenant(Guid.NewGuid());

        Assert.Equal((zone, "A", true, false), (plan.WarehouseZoneId, plan.AbcClass, plan.FreezesStock, plan.IsActive));
        Assert.Equal((Now, new DateOnly(2027, 1, 1)), (plan.LastRunAt, plan.NextRunOn));
        Assert.Equal(30, plan.IntervalDays);
        Assert.NotNull(plan.TenantId);
    }

    private static InventoryCountSession OpenSession()
    {
        var session = new InventoryCountSession(Guid.NewGuid(), "CNT-1", "full_physical", new DateOnly(2026, 12, 1));
        session.Open(zoneId: null, notes: null, effectiveAt: null, Now, isBlind: true, assignedTo: null);
        return session;
    }
}
