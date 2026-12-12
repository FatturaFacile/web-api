// <copyright file="WmsTaskEntityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Domain.Wms;

/// <summary>
/// Tests of the task workflow of <see cref="WmsTask"/>.
/// </summary>
public sealed class WmsTaskEntityTests
{
    private static readonly DateTime At = new(2030, 1, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void AssignStartConfirm_CompletesTheTask()
    {
        var task = New();
        var user = Guid.NewGuid();

        task.Assign(user);
        Assert.Equal(WmsTaskStatuses.Assigned, task.Status);
        task.Assign(null);
        Assert.Equal(WmsTaskStatuses.Open, task.Status);
        task.Start(user, At);
        task.Confirm(At);

        Assert.Equal((WmsTaskStatuses.Completed, 5m, 0m), (task.Status, task.ConfirmedQuantity, task.RemainingQuantity));
        _ = Assert.Throws<InvalidOperationException>(() => task.Cancel(At));
        _ = Assert.Throws<InvalidOperationException>(() => task.Assign(user));
        _ = Assert.Throws<InvalidOperationException>(() => task.Start(user, At));
    }

    [Fact]
    public void CompleteShort_KeepsTheRemainder()
    {
        var task = New();
        _ = Assert.Throws<InvalidOperationException>(() => task.CompleteShort(1m, "x", At));
        task.Start(Guid.NewGuid(), At);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => task.CompleteShort(5m, "x", At));

        task.CompleteShort(2m, "Damaged", At);

        Assert.Equal((WmsTaskStatuses.ShortCompleted, 3m, "Damaged"), (task.Status, task.RemainingQuantity, task.ShortReason));
    }

    [Fact]
    public void Skip_ParksTheTaskAfterTheThirdSkip()
    {
        var task = New();
        task.Skip("a", At);
        task.Skip("b", At);
        Assert.Equal((WmsTaskStatuses.Open, 30), (task.Status, task.Priority));

        task.Skip("c", At);

        Assert.Equal((WmsTaskStatuses.Skipped, 20, 3), (task.Status, task.Priority, task.SkipCount));
        Assert.Equal(At, task.CompletedAt);
    }

    [Fact]
    public void PlanAndPosting_AreRecorded()
    {
        var task = New();
        var movement = Guid.NewGuid();

        task.Plan(9m);
        task.RecordStockPosting("key", movement, At);

        Assert.Equal((9m, "key", movement), (task.PlannedQuantity, task.StockPostingKey, task.StockMovementId));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => task.Plan(-1m));
    }

    private static WmsTask New() => new(Guid.NewGuid(), WmsTaskTypes.Pick, 5m);
}
