// <copyright file="GetLedgerBudgetVarianceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerBudgetVarianceQueryHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_DefaultsToTheWholeYear()
    {
        var budget = _harness.AddBudget();

        var report = await Handler().Handle(new GetLedgerBudgetVarianceQuery(budget.Id, PeriodFrom: null, PeriodTo: null, CostCenterId: null), CancellationToken.None);

        Assert.Equal((1, 12), (report.PeriodFrom, report.PeriodTo));
    }

    [Fact]
    public async Task Handle_ClampsThePeriodsAndPassesTheCostCenter()
    {
        var budget = _harness.AddBudget();
        var center = Guid.NewGuid();

        var report = await Handler().Handle(new GetLedgerBudgetVarianceQuery(budget.Id, 0, 99, center), CancellationToken.None);

        Assert.Equal((1, 12, center), (report.PeriodFrom, report.PeriodTo, report.CostCenterId));
    }

    [Fact]
    public async Task Handle_KeepsPeriodsInsideTheYear()
    {
        var budget = _harness.AddBudget();

        var report = await Handler().Handle(new GetLedgerBudgetVarianceQuery(budget.Id, 4, 6, CostCenterId: null), CancellationToken.None);

        Assert.Equal((4, 6), (report.PeriodFrom, report.PeriodTo));
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetLedgerBudgetVarianceQuery(Guid.NewGuid(), null, null, null), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetLedgerBudgetVarianceQueryHandler Handler() => new(_harness.Store, _harness.Variance);
}
