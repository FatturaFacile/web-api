// <copyright file="ListLedgerBudgetsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListLedgerBudgetsQueryHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_ListsByNameWithTheNewestVersionFirstAndNoLines()
    {
        _ = _harness.AddBudget("B", 1);
        _ = _harness.AddBudget("A", 1);
        _ = _harness.AddBudget("A", 2);

        var result = await Handler().Handle(new ListLedgerBudgetsQuery(GridRequest.Default, FiscalYearId: null), CancellationToken.None);

        Assert.Equal([("A", 2), ("A", 1), ("B", 1)], result.Page!.Items.Select(b => (b.Name, b.Version)));
        Assert.All(result.Page.Items, b => Assert.Null(b.Lines));
    }

    [Fact]
    public async Task Handle_FiltersByFiscalYear()
    {
        var other = Guid.NewGuid();
        _ = _harness.AddBudget("Mine");
        _ = _harness.AddBudget("Theirs", yearId: other);

        var result = await Handler().Handle(new ListLedgerBudgetsQuery(GridRequest.Default, other), CancellationToken.None);

        Assert.Equal("Theirs", Assert.Single(result.Page!.Items).Name);
    }

    [Fact]
    public async Task Handle_PagesAndReturnsTheDistinctValuesOfAColumn()
    {
        _ = _harness.AddBudget("A");
        _ = _harness.AddBudget("B");

        var page = await Handler().Handle(new ListLedgerBudgetsQuery(new GridRequest(page: 2, perPage: 1), FiscalYearId: null), CancellationToken.None);
        var values = await Handler().Handle(new ListLedgerBudgetsQuery(new GridRequest { ValuesColumn = "status" }, FiscalYearId: null), CancellationToken.None);

        Assert.Equal("B", Assert.Single(page.Page!.Items).Name);
        Assert.True(values.IsValues);
        Assert.Single(values.Values!.Values);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListLedgerBudgetsQueryHandler Handler() => new(_harness.Budgets, new GridQuery(new FakeQueryExecutor()));
}
