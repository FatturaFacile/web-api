// <copyright file="ConsolidationRunEraserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationRunEraserTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task RemoveAsync_RemovesTheRunWithItsBalancesAdjustmentsAndLinesOnly()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group);
        var kept = _harness.AddRun(group, version: 2);
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 1m);
        _ = _harness.AddRunBalance(kept, _harness.Parent, "1000", "asset", 1m);
        _ = _harness.AddRunAdjustment(run);
        _ = _harness.AddRunAdjustment(kept);

        await _harness.RunEraser.RemoveAsync(run, CancellationToken.None);

        Assert.Equal(kept, Assert.Single(_harness.Runs.Items));
        Assert.Equal(kept.Id, Assert.Single(_harness.RunBalances.Items).RunId);
        Assert.Equal(kept.Id, Assert.Single(_harness.RunAdjustments.Items).RunId);
        Assert.Equal(2, _harness.RunLines.Items.Count);
        Assert.All(_harness.RunLines.Items, l => Assert.Equal(kept.Id, l.RunId));
    }

    [Fact]
    public async Task RemoveAsync_RejectsANullRun() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RunEraser.RemoveAsync(null!, CancellationToken.None));

    [Fact]
    public async Task RemoveOfGroupAsync_RemovesEveryRunOfTheGroupOnly()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        _ = _harness.AddRunAdjustment(_harness.AddRun(group));
        _ = _harness.AddRunAdjustment(_harness.AddRun(group, version: 2));
        var kept = _harness.AddRun(other);

        await _harness.RunEraser.RemoveOfGroupAsync(group.Id, CancellationToken.None);

        Assert.Equal(kept, Assert.Single(_harness.Runs.Items));
        Assert.Empty(_harness.RunAdjustments.Items);
        Assert.Empty(_harness.RunLines.Items);
    }

    [Fact]
    public async Task HasLockedRunAsync_IsTrueOnlyWhenARunOfTheGroupIsLocked()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        _ = _harness.AddRun(group);
        _ = _harness.AddRun(other, locked: true);

        Assert.False(await _harness.RunEraser.HasLockedRunAsync(group.Id, CancellationToken.None));

        _ = _harness.AddRun(group, version: 2, locked: true);

        Assert.True(await _harness.RunEraser.HasLockedRunAsync(group.Id, CancellationToken.None));
    }
}
