// <copyright file="GetLedgerBudgetQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerBudgetQueryHandlerTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheBudgetWithItsLinesInOrder()
    {
        var budget = _harness.AddBudget();
        _ = _harness.AddLine(budget, _harness.Revenue, 3, 30m);
        _ = _harness.AddLine(budget, _harness.Revenue, 1, 10m);

        var dto = await Handler().Handle(new GetLedgerBudgetQuery(budget.Id), CancellationToken.None);

        Assert.Equal(budget.Id, dto.Id);
        Assert.Equal([1, 3], dto.Lines!.Select(l => l.PeriodNumber));
    }

    [Fact]
    public async Task Handle_AnUnknownBudgetIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetLedgerBudgetQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(BudgetErrors.BudgetNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetLedgerBudgetQueryHandler Handler() => new(_harness.Store);
}
