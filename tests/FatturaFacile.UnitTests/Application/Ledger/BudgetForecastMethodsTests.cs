// <copyright file="BudgetForecastMethodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetForecastMethodsTests
{
    [Theory]
    [InlineData("run_rate", "run_rate")]
    [InlineData(" RUN_RATE ", "run_rate")]
    [InlineData("budget", "budget")]
    [InlineData("trend", "budget")]
    [InlineData("", "budget")]
    [InlineData(null, "budget")]
    public void Resolve_KnowsRunRateAndFallsBackToTheBudget(string? value, string expected) =>
        Assert.Equal(expected, BudgetForecastMethods.Resolve(value));
}
