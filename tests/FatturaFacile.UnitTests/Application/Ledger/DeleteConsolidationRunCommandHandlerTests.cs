// <copyright file="DeleteConsolidationRunCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteConsolidationRunCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheRunWithItsRows()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group);
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 1m);
        _ = _harness.AddRunAdjustment(run);

        var result = await Handler().Handle(new DeleteConsolidationRunCommand(run.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_harness.Runs.Items);
        Assert.Empty(_harness.RunBalances.Items);
        Assert.Empty(_harness.RunAdjustments.Items);
        Assert.Empty(_harness.RunLines.Items);
    }

    [Fact]
    public async Task Handle_RefusesALockedRun()
    {
        var run = _harness.AddRun(_harness.AddGroup(), locked: true);

        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new DeleteConsolidationRunCommand(run.Id), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RunLocked, error.Code);
        Assert.Single(_harness.Runs.Items);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRun() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteConsolidationRunCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteConsolidationRunCommandHandler Handler() => new(_harness.RunStore, _harness.RunEraser);
}
