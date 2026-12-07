// <copyright file="GetLedgerBudgetRollingForecastQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerBudgetRollingForecastQueryHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_DefaultsTheAsOfPeriodToTheCurrentMonth()
    {
        var budget = _harness.AddBudget();
        _harness.Ledger.Now = new DateTime(2026, 7, 9, 10, 0, 0, DateTimeKind.Utc);

        var report = await Handler().Handle(new GetLedgerBudgetRollingForecastQuery(budget.Id, AsOfPeriod: null, Method: null), CancellationToken.None);

        Assert.Equal((7, "budget"), (report.AsOfPeriod, report.Method));
    }

    [Theory]
    [InlineData(-3, 0)]
    [InlineData(40, 12)]
    [InlineData(5, 5)]
    public async Task Handle_ClampsTheAsOfPeriod(int requested, int expected)
    {
        var budget = _harness.AddBudget();

        var report = await Handler().Handle(new GetLedgerBudgetRollingForecastQuery(budget.Id, requested, BudgetForecastMethods.RunRate), CancellationToken.None);

        Assert.Equal((expected, "run_rate"), (report.AsOfPeriod, report.Method));
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetLedgerBudgetRollingForecastQuery(Guid.NewGuid(), null, null), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetLedgerBudgetRollingForecastQueryHandler Handler() => new(_harness.Store, _harness.Forecast, _harness.Ledger.Clock.Object);
}
