// <copyright file="LedgerBudgetStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerBudgetStoreTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task GetAsync_ReturnsTheBudget()
    {
        var budget = _harness.AddBudget();

        Assert.Same(budget, await _harness.Store.GetAsync(budget.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_AnUnknownBudgetIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.GetAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(BudgetErrors.BudgetNotFound, error.Code);
    }

    [Fact]
    public async Task LinesAsync_ReturnsTheLinesOfTheBudgetByPeriodAndAccount()
    {
        var budget = _harness.AddBudget();
        var other = _harness.AddBudget("Other");
        var late = _harness.AddLine(budget, _harness.Revenue, 5, 1m);
        var early = _harness.AddLine(budget, _harness.Expense, 2, 1m);
        _ = _harness.AddLine(other, _harness.Expense, 1, 1m);

        var lines = await _harness.Store.LinesAsync(budget.Id, CancellationToken.None);

        Assert.Equal([early, late], lines);
    }
}
