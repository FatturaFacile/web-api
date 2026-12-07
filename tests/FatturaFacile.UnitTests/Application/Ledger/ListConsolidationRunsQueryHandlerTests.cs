// <copyright file="ListConsolidationRunsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListConsolidationRunsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheRunsOfTheGroupWithoutAdjustments()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group);
        _ = _harness.AddRunAdjustment(run);
        _ = _harness.AddRun(_harness.AddGroup("Other"));

        var result = await Handler().Handle(new ListConsolidationRunsQuery(group.Id, FiscalPeriodId: null), CancellationToken.None);

        var dto = Assert.Single(result);
        Assert.Equal(run.Id, dto.Id);
        Assert.Null(dto.Adjustments);
    }

    [Fact]
    public async Task Handle_FiltersByFiscalPeriod()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddRun(group);

        var result = await Handler().Handle(new ListConsolidationRunsQuery(group.Id, Guid.NewGuid()), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownGroup() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ListConsolidationRunsQuery(Guid.NewGuid(), FiscalPeriodId: null), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListConsolidationRunsQueryHandler Handler() => new(_harness.Store, _harness.RunStore);
}
