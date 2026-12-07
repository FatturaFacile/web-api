// <copyright file="RunReconciliationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RunReconciliationCommandHandlerTests
{
    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task Handle_RunsTheReconciliationAndReturnsItsRun()
    {
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 3);
        var handler = new RunReconciliationCommandHandler(_harness.Reconciliation);

        var dto = await handler.Handle(new RunReconciliationCommand(ReconciliationTypes.Inventory, period.Id.ToString("D")), CancellationToken.None);

        Assert.Equal((ReconciliationTypes.Inventory, period.Id, ReconciliationTypes.Balanced), (dto.ReconciliationType, dto.PeriodId, dto.Status));
        Assert.Single(_harness.Runs.Added);
    }

    [Fact]
    public async Task Handle_AnUnknownPeriodIsRefused()
    {
        var handler = new RunReconciliationCommandHandler(_harness.Reconciliation);

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new RunReconciliationCommand(ReconciliationTypes.Inventory, Guid.NewGuid().ToString("D")), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new RunReconciliationCommandHandler(_harness.Reconciliation).Handle(null!, CancellationToken.None));
}
