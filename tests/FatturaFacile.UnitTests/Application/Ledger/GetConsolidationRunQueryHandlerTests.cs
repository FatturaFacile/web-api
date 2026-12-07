// <copyright file="GetConsolidationRunQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidationRunQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheRunWithItsAdjustments()
    {
        var run = _harness.AddRun(_harness.AddGroup());
        var adjustment = _harness.AddRunAdjustment(run);

        var dto = await Handler().Handle(new GetConsolidationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal(run.Id, dto.Id);
        Assert.Equal(adjustment.Id, Assert.Single(dto.Adjustments!).Id);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRun()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetConsolidationRunQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RunNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidationRunQueryHandler Handler() => new(_harness.RunStore);
}
