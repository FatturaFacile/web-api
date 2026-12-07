// <copyright file="ConsolidationRunStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationRunStoreTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task GetAsync_ReturnsTheRun()
    {
        var run = _harness.AddRun(_harness.AddGroup());

        Assert.Same(run, await _harness.RunStore.GetAsync(run.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_FailsForAnUnknownRun()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.RunStore.GetAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RunNotFound, error.Code);
    }

    [Fact]
    public async Task ListAsync_ReturnsTheLatestPeriodAndTheHighestVersionFirst()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        var period = Guid.NewGuid();
        var january1 = AddRun(group, period, new DateOnly(2026, 1, 31), 1);
        var january2 = AddRun(group, period, new DateOnly(2026, 1, 31), 2);
        var february = AddRun(group, Guid.NewGuid(), new DateOnly(2026, 2, 28), 1);
        _ = AddRun(other, period, new DateOnly(2026, 1, 31), 1);

        var all = await _harness.RunStore.ListAsync(group.Id, fiscalPeriodId: null, CancellationToken.None);
        var ofPeriod = await _harness.RunStore.ListAsync(group.Id, period, CancellationToken.None);

        Assert.Equal([february, january2, january1], all);
        Assert.Equal([january2, january1], ofPeriod);
    }

    [Fact]
    public async Task NextVersionAsync_IsOneMoreThanTheHighestVersionOfTheGroupAndPeriod()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        var period = Guid.NewGuid();
        Assert.Equal(1, await _harness.RunStore.NextVersionAsync(group.Id, period, CancellationToken.None));
        _ = AddRun(group, period, new DateOnly(2026, 1, 31), 1);
        _ = AddRun(group, period, new DateOnly(2026, 1, 31), 2);
        _ = AddRun(group, Guid.NewGuid(), new DateOnly(2026, 1, 31), 7);
        _ = AddRun(other, period, new DateOnly(2026, 1, 31), 9);

        Assert.Equal(3, await _harness.RunStore.NextVersionAsync(group.Id, period, CancellationToken.None));
    }

    [Fact]
    public async Task BalancesAndLinesAsync_ReturnOnlyTheRowsOfTheRun()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group);
        var other = _harness.AddRun(group, version: 2);
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 5m);
        _ = _harness.AddRunBalance(other, _harness.Parent, "1000", "asset", 6m);
        _ = _harness.AddRunAdjustment(run);
        _ = _harness.AddRunAdjustment(other);

        var balances = await _harness.RunStore.BalancesAsync(run.Id, CancellationToken.None);
        var lines = await _harness.RunStore.LinesAsync(run.Id, CancellationToken.None);

        Assert.Equal(5m, Assert.Single(balances).GroupNet);
        Assert.Equal(2, lines.Count);
        Assert.All(lines, l => Assert.Equal(run.Id, l.RunId));
    }

    [Fact]
    public async Task PresentAsync_LeavesTheAdjustmentsOutWhenNotAsked()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        _ = _harness.AddRunAdjustment(run);

        var dto = await _harness.RunStore.PresentAsync(run, withAdjustments: false, CancellationToken.None);

        Assert.Null(dto.Adjustments);
        Assert.Equal(run.Id, dto.Id);
    }

    [Fact]
    public async Task PresentAsync_OrdersTheAdjustmentsByTypeThenDescriptionWithTheirLines()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        var dividend = _harness.AddRunAdjustment(run, 10m);
        var goodwillB = new ConsolidationAdjustment(run.Id, ConsolidationVocabulary.AdjustmentGoodwill, relationId: null, memberTenantId: null, "B goodwill", 1m);
        var goodwillA = new ConsolidationAdjustment(run.Id, ConsolidationVocabulary.AdjustmentGoodwill, relationId: null, memberTenantId: null, "A goodwill", 1m);
        var balance = new ConsolidationAdjustment(run.Id, ConsolidationVocabulary.AdjustmentIntercompanyBalance, relationId: null, memberTenantId: null, "Balance", 1m);
        _harness.RunAdjustments.Items.Add(goodwillB);
        _harness.RunAdjustments.Items.Add(goodwillA);
        _harness.RunAdjustments.Items.Add(balance);
        _harness.RunLines.Items.Add(new ConsolidationAdjustmentLine(run.Id, goodwillA.Id, 1, entityTenantId: null, "1500", "Goodwill", "asset", 1m, 0m));

        var dto = await _harness.RunStore.PresentAsync(run, withAdjustments: true, CancellationToken.None);

        Assert.NotNull(dto.Adjustments);
        Assert.Equal(["Balance", "A goodwill", "B goodwill", "Elimination"], dto.Adjustments.Select(a => a.Description));
        Assert.Equal("1500", Assert.Single(dto.Adjustments[1].Lines).AccountCode);
        Assert.Equal(2, dto.Adjustments[3].Lines.Count);
        Assert.Equal(dividend.Id, dto.Adjustments[3].Id);
    }

    [Fact]
    public async Task PresentAsync_RejectsANullRun() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.RunStore.PresentAsync(null!, withAdjustments: true, CancellationToken.None));

    private ConsolidationRun AddRun(ConsolidationGroup group, Guid period, DateOnly end, int version)
    {
        var run = new ConsolidationRun(group.Id, period, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), end, version, "EUR", "fp");
        _harness.Runs.Items.Add(run);
        return run;
    }
}
