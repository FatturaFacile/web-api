// <copyright file="RunConsolidationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RunConsolidationCommandHandlerTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();
    private readonly ConsolidationGroup _group;

    public RunConsolidationCommandHandlerTests()
    {
        _group = Harness.AddGroup();
        _group.SetMappingRequired(false);
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        _fixtures.SetLedger(Harness.Parent, "EUR", ConsolidationRunFixtures.Balance("1000", "asset", 100m), ConsolidationRunFixtures.Balance("3000", "equity", -100m));
        _fixtures.SetLedger(Harness.Subsidiary, "EUR", ConsolidationRunFixtures.Balance("1000", "asset", 20m), ConsolidationRunFixtures.Balance("3000", "equity", -20m));
        _ = Harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    private ConsolidationHarness Harness => _fixtures.Harness;

    [Fact]
    public async Task Handle_StoresTheRunWithItsBalancesAndSavesOnce()
    {
        var dto = await Handler().Handle(Command(), CancellationToken.None);

        var run = Assert.Single(Harness.Runs.Items);
        Assert.Equal((run.Id, _group.Id, _fixtures.Period.Id, 1, "completed", "EUR"), (dto.Id, dto.GroupId, dto.FiscalPeriodId, dto.Version, dto.Status, dto.GroupCurrency));
        Assert.Equal(("2026-01-01", "2026-01-01", "2026-01-31"), (dto.YearStart, dto.PeriodStart, dto.PeriodEnd));
        Assert.False(string.IsNullOrEmpty(run.InputFingerprint));
        Assert.Equal(run.InputFingerprint, dto.InputFingerprint);
        Assert.Equal(4, Harness.RunBalances.Items.Count);
        Assert.All(Harness.RunBalances.Items, b => Assert.Equal(run.Id, b.RunId));
        Assert.NotNull(dto.Adjustments);
        Harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_StoresTheAdjustmentsWithTheirLines()
    {
        var dto = await Handler().Handle(Command(), CancellationToken.None);

        Assert.Equal(Harness.RunAdjustments.Items.Count, dto.Adjustments!.Count);
        Assert.Equal(Harness.RunLines.Items.Count, dto.Adjustments.Sum(a => a.Lines.Count));
        Assert.All(Harness.RunAdjustments.Items, a => Assert.Equal(dto.Id, a.RunId));
    }

    [Fact]
    public async Task Handle_NumbersTheRunsOfTheSamePeriod()
    {
        var first = await Handler().Handle(Command(), CancellationToken.None);
        var second = await Handler().Handle(Command(), CancellationToken.None);

        Assert.Equal((1, 2), (first.Version, second.Version));
        Assert.Equal(first.InputFingerprint, second.InputFingerprint);
        Assert.Equal(2, Harness.Runs.Items.Count);
    }

    [Fact]
    public async Task Handle_RefusesAnInactiveGroup()
    {
        _group.SetActive(active: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command(), CancellationToken.None));

        Assert.Equal([ConsolidationErrors.GroupInactiveMessage], error.Errors["group_id"]);
        Assert.Empty(Harness.Runs.Items);
    }

    [Fact]
    public async Task Handle_RefusesAGroupWithoutMembers()
    {
        Harness.Members.Items.Clear();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command(), CancellationToken.None));

        Assert.Equal([ConsolidationErrors.GroupEmptyMessage], error.Errors["group_id"]);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownGroup() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new RunConsolidationCommand(Guid.NewGuid()) { FiscalPeriodId = _fixtures.Period.Id }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private RunConsolidationCommand Command() => new(_group.Id) { FiscalPeriodId = _fixtures.Period.Id };

    private RunConsolidationCommandHandler Handler() => new(
        Harness.Store,
        _fixtures.Loader,
        Harness.RunStore,
        Harness.Runs,
        Harness.RunBalances,
        Harness.RunAdjustments,
        Harness.RunLines,
        Harness.UnitOfWork.Object);
}
