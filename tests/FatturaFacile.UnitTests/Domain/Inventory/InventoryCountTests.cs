// <copyright file="InventoryCountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class InventoryCountTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Policy_StoresIntervalsRecountApprovalAndAccounts()
    {
        var policy = new InventoryCountPolicy();

        policy.SetAbc(70m, 90m, 180, "C");
        policy.SetIntervals(7, 30, 90);
        policy.SetRecount(blindByDefault: true, revealFirstCountOnRecount: true, thresholdPercent: 2m, thresholdValue: 50m, maxRounds: 3);
        policy.SetApproval(InventoryCountPolicy.ModeMultiLevel, autoApproveWithinTolerance: true, 1m, 10m, 5m, 100m, segregationOfDuties: true);
        policy.SetAccounts("1210", "4920", "5110");

        Assert.Equal((7, 30, 90), (policy.IntervalDaysFor("A"), policy.IntervalDaysFor("B"), policy.IntervalDaysFor("C")));
        Assert.Equal(90, policy.IntervalDaysFor("unknown"));
        Assert.True(policy.IsMultiLevel);
        Assert.Equal((true, 3, 2m), (policy.BlindByDefault, policy.MaxRecountRounds, policy.RecountThresholdPercent));
        Assert.Equal(("1210", "4920", "5110"), (policy.InventoryAccountCode, policy.GainAccountCode, policy.LossAccountCode));
        Assert.Equal((5m, 100m, true), (policy.Level2ThresholdPercent, policy.Level2ThresholdValue, policy.EnforceSegregationOfDuties));
    }

    [Fact]
    public void Policy_RejectsBlankValues()
    {
        var policy = new InventoryCountPolicy();

        Assert.ThrowsAny<ArgumentException>(() => policy.SetAbc(1m, 2m, 3, " "));
        Assert.ThrowsAny<ArgumentException>(() => policy.SetApproval(" ", autoApproveWithinTolerance: false, null, null, null, null, segregationOfDuties: false));
        Assert.ThrowsAny<ArgumentException>(() => policy.SetAccounts("1", " ", "3"));
        Assert.False(policy.IsMultiLevel);
    }

    [Fact]
    public void Line_RecordsTheCount_AndTheRecountRound()
    {
        var line = new InventoryCountLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), lotId: null, systemQuantity: 10m, unitCost: 2m);
        var user = Guid.NewGuid();

        line.RecordCount(8m, -20m, user, Now, "short");
        line.RequestRecount("Large gap", Now);
        line.SetSystemValue(20m);

        Assert.Null(line.CountedQuantity);
        Assert.Null(line.CountedByUserId);
        Assert.Equal((0m, 0m), (line.DiscrepancyQuantity, line.DiscrepancyValuation));
        Assert.True(line.RecountRequired);
        Assert.Equal((1, 8m, "Large gap"), (line.RecountCount, line.FirstCountedQuantity, line.RecountReason));
        Assert.Equal(20m, line.SystemValue);

        line.RecordCount(10m, 0m, user, Now, notes: null);

        Assert.False(line.RecountRequired);
        Assert.Equal("short", line.CountNotes);
        Assert.Throws<ArgumentException>(() => line.RequestRecount(" ", Now));
    }

    [Fact]
    public void Session_MovesThroughItsStates()
    {
        var session = new InventoryCountSession(Guid.NewGuid(), "CNT-1", "full_physical", new DateOnly(2026, 12, 1));
        var user = Guid.NewGuid();

        session.Open(Guid.NewGuid(), "notes", Now.AddDays(-1), Now, isBlind: true, assignedTo: user);
        session.Freeze(InventoryCountSession.ScopeZone, Now);
        session.SetScope(InventoryCountSession.ScopeBins);
        session.FromPlan(Guid.NewGuid());
        session.Lock(locked: true);
        session.RequireApproval("multi_level", 2);

        Assert.Equal(InventoryCountSession.PendingApproval, session.Status);
        Assert.True(session.FreezesStock);
        Assert.Equal(InventoryCountSession.ScopeBins, session.FreezeScope);
        Assert.True(session.IsLocked);
        Assert.Equal(2, session.ApprovalLevelRequired);

        session.Complete(Guid.NewGuid(), user, Now);

        Assert.Equal(InventoryCountSession.Reconciled, session.Status);
        Assert.Equal(user, session.ApprovedBy);
        Assert.Throws<ArgumentException>(() => session.Freeze(" ", Now));
        Assert.Throws<ArgumentException>(() => session.SetScope(" "));
        Assert.Throws<ArgumentException>(() => session.RequireApproval(" ", 1));
    }
}
